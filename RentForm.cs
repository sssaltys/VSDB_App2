using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class RentForm : Form
    {
        private static readonly Regex EmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private readonly string connectionString;
        private readonly string userEmail;
        private readonly int tariffId;
        private readonly int maxCores;
        private readonly int maxRam;
        private readonly int maxDisk;

        private MachineOption selectedMachine;

        public string ResultMessage { get; private set; }

        public RentForm(string connectionString, int tariffId, int cores, int ram, int disk, string userEmail)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.userEmail = (userEmail ?? "").Trim();
            this.tariffId = tariffId;
            maxCores = cores;
            maxRam = ram;
            maxDisk = disk;
        }

        private void RentForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTariff();
                SelectMachine();

                osComboBox.Items.AddRange(new object[]
                {
                    "Ubuntu 22.04",
                    "Ubuntu 24.04",
                    "Debian 12",
                    "Windows Server 2022"
                });
                osComboBox.SelectedIndex = 0;

                coresInput.Minimum = 1;
                coresInput.Maximum = maxCores;
                coresInput.Value = maxCores;

                ramInput.Minimum = 1;
                ramInput.Maximum = maxRam;
                ramInput.Value = maxRam;

                diskInput.Minimum = 1;
                diskInput.Maximum = maxDisk;
                diskInput.Value = maxDisk;

                dnsTextBox.Text = "srv-" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".corp.local";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подготовить форму аренды.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadTariff()
        {
            const string query = @"
SELECT name, [plan], price, date_start, date_end
FROM dbo.fn_tariffcheckout(@id_tariff, GETDATE());";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@id_tariff", SqlDbType.Int).Value = tariffId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Тариф не найден.");
                    }

                    string name = Convert.ToString(reader["name"]);
                    string plan = Convert.ToString(reader["plan"]);
                    decimal price = Convert.ToDecimal(reader["price"]);
                    DateTime start = Convert.ToDateTime(reader["date_start"]);
                    DateTime end = Convert.ToDateTime(reader["date_end"]);

                    tariffLabel.Text = name + ", " + plan;
                    periodLabel.Text = string.Format("{0:dd.MM.yyyy} — {1:dd.MM.yyyy}, {2:0.##} р.", start, end, price);
                }
            }
        }

        private void SelectMachine()
        {
            const string query = @"
SELECT
    m.id_machine,
    m.model,
    c.cores - ISNULL((SELECT SUM(s.allocated_cores) FROM Server s
                      WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_cores,
    rk.amount * r.capacity - ISNULL((SELECT SUM(s.allocated_ram) FROM Server s
                                     WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_ram,
    mem.capacity - ISNULL((SELECT SUM(s.allocated_memory) FROM Server s
                           WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_disk
FROM Machine m
JOIN MachineConfig mc ON mc.id_machine = m.id_machine
JOIN CPU c ON c.id_cpu = mc.id_cpu
JOIN RamKit rk ON rk.id_ramkit = mc.id_ramkit
JOIN Ram r ON r.id_ram = rk.id_ram
JOIN Memory mem ON mem.id_memory = mc.id_memory
WHERE m.status = N'Активен'
ORDER BY m.id_machine;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_machine"]);
                        string model = Convert.ToString(reader["model"]);
                        int freeCores = Convert.ToInt32(reader["free_cores"]);
                        int freeRam = Convert.ToInt32(reader["free_ram"]);
                        int freeDisk = Convert.ToInt32(reader["free_disk"]);

                        if (freeCores >= maxCores && freeRam >= maxRam && freeDisk >= maxDisk)
                        {
                            selectedMachine = new MachineOption(id, model, freeCores, freeRam, freeDisk);
                            break;
                        }
                    }
                }
            }

            if (selectedMachine == null)
            {
                throw new InvalidOperationException(
                    "Нет активной машины со свободными ресурсами под этот тариф.");
            }

        }

        private static bool IsValidEmail(string email)
        {
            return !string.IsNullOrEmpty(email)
                && email.Length <= 100
                && EmailRegex.IsMatch(email);
        }

        private void rentButton_Click(object sender, EventArgs e)
        {
            string email = userEmail;

            if (!IsValidEmail(email))
            {
                MessageBox.Show(this, "Не удалось определить почту пользователя. Войдите в систему заново.",
                    "Аренда сервера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dns = dnsTextBox.Text.Trim();
            string os = osComboBox.SelectedItem == null ? "" : osComboBox.SelectedItem.ToString();

            if (dns.Length == 0 || os.Length == 0)
            {
                MessageBox.Show(this, "Укажите DNS-имя и операционную систему.", "Аренда сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cores = (int)coresInput.Value;
            int ram = (int)ramInput.Value;
            int disk = (int)diskInput.Value;

            if (cores > maxCores || ram > maxRam || disk > maxDisk)
            {
                MessageBox.Show(this,
                    string.Format("Тариф допускает не более {0} ядер, {1} ГБ ОЗУ и {2} ГБ диска.",
                        maxCores, maxRam, maxDisk),
                    "Аренда сервера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedMachine == null)
            {
                MessageBox.Show(this, "Не удалось подобрать машину для аренды.", "Аренда сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    int idUser;
                    bool isCreated;

                    using (var userCommand = new SqlCommand("dbo.sp_get_or_create_user_by_mail", connection))
                    {
                        userCommand.CommandType = CommandType.StoredProcedure;
                        userCommand.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = email;

                        using (SqlDataReader reader = userCommand.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException("Не удалось определить пользователя по почте.");
                            }

                            idUser = Convert.ToInt32(reader["id_user"]);
                            isCreated = Convert.ToBoolean(reader["is_created"]);
                        }
                    }

                    using (var rentCommand = new SqlCommand("dbo.sp_checkouttariff", connection))
                    {
                        rentCommand.CommandType = CommandType.StoredProcedure;
                        rentCommand.Parameters.Add("@id_user", SqlDbType.Int).Value = idUser;
                        rentCommand.Parameters.Add("@id_machine", SqlDbType.Int).Value = selectedMachine.Id;
                        rentCommand.Parameters.Add("@id_tariff", SqlDbType.Int).Value = tariffId;
                        rentCommand.Parameters.Add("@dns", SqlDbType.NVarChar, 100).Value = dns;
                        rentCommand.Parameters.Add("@os", SqlDbType.NVarChar, 100).Value = os;
                        rentCommand.Parameters.Add("@cores", SqlDbType.Int).Value = cores;
                        rentCommand.Parameters.Add("@ram", SqlDbType.Int).Value = ram;
                        rentCommand.Parameters.Add("@memory", SqlDbType.Int).Value = disk;

                        using (SqlDataReader reader = rentCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string tariffName = Convert.ToString(reader["tariff"]) + ", "
                                    + Convert.ToString(reader["plan"]);

                                ResultMessage = string.Format(
                                    "Сервер {0} арендован.\nКлиент: {1}{2}\nТариф: {3}\nПериод: {4:dd.MM.yyyy} — {5:dd.MM.yyyy}\nСтоимость: {6:0.##} р.",
                                    Convert.ToString(reader["dns"]),
                                    email,
                                    isCreated ? " (создан новый пользователь)" : "",
                                    tariffName,
                                    Convert.ToDateTime(reader["date_start"]),
                                    Convert.ToDateTime(reader["date_end"]),
                                    Convert.ToDecimal(reader["price"]));
                            }
                            else
                            {
                                ResultMessage = "Сервер арендован.";
                            }
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось арендовать сервер",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при аренде сервера.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class MachineOption
        {
            public readonly int Id;
            public readonly string Model;
            public readonly int FreeCores;
            public readonly int FreeRam;
            public readonly int FreeDisk;

            public MachineOption(int id, string model, int freeCores, int freeRam, int freeDisk)
            {
                Id = id;
                Model = model;
                FreeCores = freeCores;
                FreeRam = freeRam;
                FreeDisk = freeDisk;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class MachineEditForm : Form
    {
        private readonly string connectionString;
        private readonly int idMachine;

        public string ResultMessage { get; private set; }

        public MachineEditForm(string connectionString, int idMachine)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.idMachine = idMachine;
        }

        private void MachineEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadMachine();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось загрузить данные ЭВМ.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подготовить форму изменения ЭВМ.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadMachine()
        {
            const string machineQuery = @"
SELECT id_machine, id_stand, model, serial, position, date_manufacture, status
FROM dbo.Machine
WHERE id_machine = @id_machine;";

            const string standsQuery = @"
SELECT st.id_stand, st.id_room, st.[row], r.floor
FROM dbo.Stand st
JOIN dbo.Room r ON r.id_room = st.id_room
ORDER BY st.id_stand;";

            int currentStandId;
            string model;
            string serial;
            int position;
            DateTime dateManufacture;
            string status;

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(machineQuery, connection))
                {
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("ЭВМ не найдена.");
                        }

                        currentStandId = Convert.ToInt32(reader["id_stand"]);
                        model = Convert.ToString(reader["model"]);
                        serial = Convert.ToString(reader["serial"]);
                        position = Convert.ToInt32(reader["position"]);
                        dateManufacture = Convert.ToDateTime(reader["date_manufacture"]);
                        status = Convert.ToString(reader["status"]);
                    }
                }

                standComboBox.BeginUpdate();
                try
                {
                    standComboBox.Items.Clear();
                    using (var command = new SqlCommand(standsQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            standComboBox.Items.Add(new StandChoice(
                                Convert.ToInt32(reader["id_stand"]),
                                Convert.ToInt32(reader["id_room"]),
                                Convert.ToInt32(reader["floor"]),
                                Convert.ToInt32(reader["row"])));
                        }
                    }
                }
                finally
                {
                    standComboBox.EndUpdate();
                }
            }

            standComboBox.SelectedIndex = -1;
            for (int i = 0; i < standComboBox.Items.Count; i++)
            {
                var item = (StandChoice)standComboBox.Items[i];
                if (item.Id == currentStandId)
                {
                    standComboBox.SelectedIndex = i;
                    break;
                }
            }
            if (standComboBox.SelectedIndex < 0 && standComboBox.Items.Count > 0)
            {
                standComboBox.SelectedIndex = 0;
            }

            modelTextBox.Text = model;
            serialTextBox.Text = serial;
            positionInput.Maximum = Math.Max(positionInput.Maximum, position);
            positionInput.Value = Math.Max(positionInput.Minimum, position);
            dateManufacturePicker.MaxDate = DateTime.Today;
            dateManufacturePicker.Value = dateManufacture <= DateTime.Today
                ? dateManufacture
                : DateTime.Today;

            statusComboBox.BeginUpdate();
            try
            {
                statusComboBox.Items.Clear();
                statusComboBox.Items.AddRange(new object[] { "Активен", "Неактивен" });
                if (!string.IsNullOrEmpty(status) && !statusComboBox.Items.Contains(status))
                {
                    statusComboBox.Items.Add(status);
                }
            }
            finally
            {
                statusComboBox.EndUpdate();
            }
            int statusIndex = statusComboBox.Items.IndexOf(status);
            statusComboBox.SelectedIndex = statusIndex >= 0 ? statusIndex : 0;

            machineTitleLabel.Text = "Изменение ЭВМ #" + idMachine;
            machineSubtitleLabel.Text = string.Format("Текущая стойка: {0}, позиция: {1}, дата производства: {2:dd.MM.yyyy}",
                standComboBox.SelectedItem == null ? "-" : standComboBox.SelectedItem.ToString(),
                position, dateManufacture);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            var stand = standComboBox.SelectedItem as StandChoice;
            string model = modelTextBox.Text.Trim();
            string serial = serialTextBox.Text.Trim();
            string status = statusComboBox.SelectedItem == null ? "" : statusComboBox.SelectedItem.ToString();
            int position = (int)positionInput.Value;
            DateTime dateManufacture = dateManufacturePicker.Value.Date;

            if (stand == null)
            {
                MessageBox.Show(this, "Выберите стойку.", "Изменение ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (model.Length == 0 || serial.Length == 0 || status.Length == 0)
            {
                MessageBox.Show(this, "Укажите модель, серийный номер и статус ЭВМ.", "Изменение ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateManufacture > DateTime.Today)
            {
                MessageBox.Show(this, "Дата производства не может быть в будущем.", "Изменение ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_update_machine", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;
                    command.Parameters.Add("@id_stand", SqlDbType.Int).Value = stand.Id;
                    command.Parameters.Add("@model", SqlDbType.NVarChar, 200).Value = model;
                    command.Parameters.Add("@serial", SqlDbType.NVarChar, 200).Value = serial;
                    command.Parameters.Add("@position", SqlDbType.Int).Value = position;
                    command.Parameters.Add("@date_manufacture", SqlDbType.Date).Value = dateManufacture;
                    command.Parameters.Add("@status", SqlDbType.NVarChar, 100).Value = status;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ResultMessage = string.Format(
                                "ЭВМ #{0} изменена.\nМодель: {1}\nСерийный номер: {2}\nСтойка: {3}\nПозиция: {4}\nДата производства: {5:dd.MM.yyyy}\nСтатус: {6}",
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToString(reader["model"]),
                                Convert.ToString(reader["serial"]),
                                stand,
                                Convert.ToInt32(reader["position"]),
                                Convert.ToDateTime(reader["date_manufacture"]),
                                Convert.ToString(reader["status"]));
                        }
                        else
                        {
                            ResultMessage = "ЭВМ изменена.";
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось изменить ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при изменении ЭВМ.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class StandChoice
        {
            public readonly int Id;
            public readonly int IdRoom;
            public readonly int Floor;
            public readonly int Row;

            public StandChoice(int id, int idRoom, int floor, int row)
            {
                Id = id;
                IdRoom = idRoom;
                Floor = floor;
                Row = row;
            }

            public override string ToString()
            {
                return string.Format("Стойка #{0} (помещение {1}, этаж {2}, ряд {3})",
                    Id, IdRoom, Floor, Row);
            }
        }
    }
}

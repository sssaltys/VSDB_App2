using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class MachineDeleteForm : Form
    {
        private readonly string connectionString;
        private readonly int idMachine;

        private string sourceModel;
        private string sourceSerial;
        private int sourceStandId;
        private int sourcePosition;
        private string sourceStatus;

        public string ResultMessage { get; private set; }

        public MachineDeleteForm(string connectionString, int idMachine)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.idMachine = idMachine;
        }

        private void MachineDeleteForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSource();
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
                MessageBox.Show(this, "Не удалось подготовить форму удаления ЭВМ.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadSource()
        {
            const string sourceQuery = @"
SELECT id_machine, id_stand, model, serial, position, status
FROM dbo.Machine
WHERE id_machine = @id_machine;";

            const string serverStatsQuery = @"
SELECT
    COUNT(*) AS total_servers,
    ISNULL(SUM(CASE WHEN date_deleted IS NULL THEN 1 ELSE 0 END), 0) AS active_servers,
    ISNULL(SUM(CASE WHEN date_deleted IS NULL THEN allocated_cores ELSE 0 END), 0) AS req_cores,
    ISNULL(SUM(CASE WHEN date_deleted IS NULL THEN allocated_ram ELSE 0 END), 0) AS req_ram,
    ISNULL(SUM(CASE WHEN date_deleted IS NULL THEN allocated_memory ELSE 0 END), 0) AS req_memory
FROM dbo.Server
WHERE id_machine = @id_machine;";

            const string targetsQuery = @"
SELECT
    m.id_machine,
    m.model,
    m.serial,
    m.status,
    cpu.cores - ISNULL((SELECT SUM(s.allocated_cores) FROM dbo.Server s
                        WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_cores,
    rk.amount * ram.capacity - ISNULL((SELECT SUM(s.allocated_ram) FROM dbo.Server s
                                       WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_ram,
    mem.capacity - ISNULL((SELECT SUM(s.allocated_memory) FROM dbo.Server s
                           WHERE s.id_machine = m.id_machine AND s.date_deleted IS NULL), 0) AS free_memory
FROM dbo.Machine m
JOIN dbo.MachineConfig mc ON mc.id_machine = m.id_machine
JOIN dbo.CPU cpu ON cpu.id_cpu = mc.id_cpu
JOIN dbo.RamKit rk ON rk.id_ramkit = mc.id_ramkit
JOIN dbo.Ram ram ON ram.id_ram = rk.id_ram
JOIN dbo.Memory mem ON mem.id_memory = mc.id_memory
WHERE m.id_machine <> @id_machine
  AND m.status = N'Активен'
ORDER BY m.id_machine;";

            int totalServers;
            int activeServers;
            int reqCores;
            int reqRam;
            int reqMemory;
            var targets = new List<TargetMachineChoice>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(sourceQuery, connection))
                {
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("ЭВМ не найдена.");
                        }

                        sourceStandId = Convert.ToInt32(reader["id_stand"]);
                        sourceModel = Convert.ToString(reader["model"]);
                        sourceSerial = Convert.ToString(reader["serial"]);
                        sourcePosition = Convert.ToInt32(reader["position"]);
                        sourceStatus = Convert.ToString(reader["status"]);
                    }
                }

                using (var command = new SqlCommand(serverStatsQuery, connection))
                {
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Не удалось получить сведения о серверах ЭВМ.");
                        }

                        totalServers = Convert.ToInt32(reader["total_servers"]);
                        activeServers = Convert.ToInt32(reader["active_servers"]);
                        reqCores = Convert.ToInt32(reader["req_cores"]);
                        reqRam = Convert.ToInt32(reader["req_ram"]);
                        reqMemory = Convert.ToInt32(reader["req_memory"]);
                    }
                }

                using (var command = new SqlCommand(targetsQuery, connection))
                {
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var target = new TargetMachineChoice(
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToString(reader["model"]),
                                Convert.ToString(reader["serial"]),
                                Convert.ToString(reader["status"]),
                                Convert.ToInt32(reader["free_cores"]),
                                Convert.ToInt32(reader["free_ram"]),
                                Convert.ToInt32(reader["free_memory"]));

                            if (activeServers == 0
                                || (target.FreeCores >= reqCores
                                    && target.FreeRam >= reqRam
                                    && target.FreeMemory >= reqMemory))
                            {
                                targets.Add(target);
                            }
                        }
                    }
                }
            }

            sourceTitleLabel.Text = string.Format("Удаление ЭВМ #{0}", idMachine);
            sourceInfoLabel.Text = string.Format(
                "Модель: {0}\nСерийный номер: {1}\nСтойка: #{2}, позиция: {3}, статус: {4}\nСерверов на ЭВМ: {5} (активных: {6})",
                sourceModel, sourceSerial, sourceStandId, sourcePosition, sourceStatus,
                totalServers, activeServers);

            if (activeServers > 0)
            {
                sourceInfoLabel.Text += string.Format(
                    "\nДля переноса требуется: {0} ЦП, {1} ГБ ОЗУ, {2} ГБ памяти",
                    reqCores, reqRam, reqMemory);
            }

            targetComboBox.BeginUpdate();
            try
            {
                targetComboBox.Items.Clear();
                foreach (TargetMachineChoice target in targets)
                {
                    targetComboBox.Items.Add(target);
                }
            }
            finally
            {
                targetComboBox.EndUpdate();
            }

            if (targetComboBox.Items.Count > 0)
            {
                targetComboBox.SelectedIndex = 0;
                deleteButton.Enabled = true;
                UpdateTargetInfo();
            }
            else
            {
                targetComboBox.SelectedIndex = -1;
                deleteButton.Enabled = false;
                targetInfoLabel.Text = activeServers == 0
                    ? "Нет доступных активных ЭВМ с настроенной конфигурацией для переноса."
                    : "Нет активных ЭВМ с достаточным количеством свободных ресурсов для переноса всех серверов.";
                warningLabel.Text = "Удаление невозможно: нет подходящей целевой ЭВМ.";
            }
        }

        private void targetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTargetInfo();
        }

        private void UpdateTargetInfo()
        {
            var target = targetComboBox.SelectedItem as TargetMachineChoice;
            if (target == null)
            {
                targetInfoLabel.Text = "Выберите целевую ЭВМ.";
                deleteButton.Enabled = false;
                return;
            }

            targetInfoLabel.Text = string.Format(
                "ЭВМ #{0} {1} ({2}), статус: {3}\nСвободно: {4} ЦП, {5} ГБ ОЗУ, {6} ГБ памяти. Все серверы, заявки и связи будут перенесены на неё.",
                target.Id, target.Model, target.Serial, target.Status,
                target.FreeCores, target.FreeRam, target.FreeMemory);
            warningLabel.Text = "Будут удалены запись ЭВМ, её конфигурация и связи с сотрудниками. Действие необратимо.";
            deleteButton.Enabled = true;
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            var target = targetComboBox.SelectedItem as TargetMachineChoice;
            if (target == null)
            {
                MessageBox.Show(this, "Выберите целевую ЭВМ для переноса серверов.", "Удаление ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                string.Format(
                    "Удалить ЭВМ #{0} ({1}, {2})?\n\nВсе серверы этой ЭВМ будут перенесены на ЭВМ #{3} ({4}, {5}).\nСама ЭВМ и её конфигурация будут удалены без возможности восстановления.",
                    idMachine, sourceModel, sourceSerial,
                    target.Id, target.Model, target.Serial),
                "Удаление ЭВМ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_delete_machine", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = idMachine;
                    command.Parameters.Add("@target_machine", SqlDbType.Int).Value = target.Id;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ResultMessage = string.Format(
                                "ЭВМ #{0} удалена.\nСерверы перенесены на ЭВМ #{1}.\nВсего перенесено серверов: {2} (активных: {3}).\nПеренесено заявок: {4}.\nОтвязано записей журнала: {5}.",
                                Convert.ToInt32(reader["deleted_machine"]),
                                Convert.ToInt32(reader["target_machine"]),
                                Convert.ToInt32(reader["migrated_servers"]),
                                Convert.ToInt32(reader["migrated_active_servers"]),
                                Convert.ToInt32(reader["migrated_tickets"]),
                                Convert.ToInt32(reader["detached_logs"]));
                        }
                        else
                        {
                            ResultMessage = string.Format("ЭВМ #{0} удалена, серверы перенесены на ЭВМ #{1}.", idMachine, target.Id);
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось удалить ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении ЭВМ.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class TargetMachineChoice
        {
            public readonly int Id;
            public readonly string Model;
            public readonly string Serial;
            public readonly string Status;
            public readonly int FreeCores;
            public readonly int FreeRam;
            public readonly int FreeMemory;

            public TargetMachineChoice(int id, string model, string serial, string status,
                int freeCores, int freeRam, int freeMemory)
            {
                Id = id;
                Model = model;
                Serial = serial;
                Status = status;
                FreeCores = freeCores;
                FreeRam = freeRam;
                FreeMemory = freeMemory;
            }

            public override string ToString()
            {
                return string.Format("#{0} {1} ({2}) — свободно: {3} ЦП, {4} ГБ ОЗУ, {5} ГБ памяти",
                    Id, Model, Serial, FreeCores, FreeRam, FreeMemory);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class MainForm : Form
    {
        private readonly string connectionString;
        private readonly string displayLogin;

        private string loginName;
        private string roleName;

        private bool canUseAdminPanel;
        private bool canSelectServer;
        private bool canInsertServer;
        private bool canUpdateServer;
        private bool canRentServer;
        private bool canUpdateTariff;
        private bool canSelectTicket;
        private bool canInsertTicket;
        private bool canUpdateTicket;
        private bool canDeleteTicket;
        private bool canSelectLog;
        private bool canSelectComponents;
        private bool suppressManagedServerEvents;

        private bool canInsertTariff;
        private bool canDeleteTariff;
        private bool canInsertComponents;
        private bool canUpdateComponents;
        private bool canDeleteComponents;
        private bool canInsertLog;
        private bool canUpdateLog;
        private bool canDeleteLog;

        private bool suppressTariffEvents;
        private bool suppressComponentEvents;
        private bool suppressLogEvents;
        private bool suppressTicketEvents;
        private bool ticketPanelInitialized;
        private bool componentsPanelInitialized;
        private readonly List<TariffRow> tariffRows = new List<TariffRow>();
        private readonly List<ComponentCategory> componentCategories = new List<ComponentCategory>();
        private readonly List<LogDeviceFilter> logDeviceFilters = new List<LogDeviceFilter>();

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(string connectionString, string displayLogin = null)
            : this()
        {
            this.connectionString = connectionString;
            this.displayLogin = displayLogin;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            try
            {
                LoadPermissions();
                ApplyPermissions();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось получить права пользователя.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            LoadTariffs();
            LoadUserServers();
            if (canSelectServer && (canInsertServer || canUpdateServer))
            {
                LoadManageServers();
            }
            if (canUseAdminPanel)
            {
                InitializeTariffPanel();
                LoadManageTariffs();
                InitializeComponentsPanel();
                LoadComponentGrid();
                InitializeLogPanel();
                LoadLogDeviceFilters();
                if (canSelectTicket)
                {
                    InitializeTicketPanel();
                    LoadTickets();
                }
            }
        }

        private void LoadPermissions()
        {
            const string query = @"
                SELECT
                SUSER_SNAME() AS login_name,
                IS_SRVROLEMEMBER('sysadmin') AS is_sysadmin,
                IS_ROLEMEMBER('role_admin') AS is_admin,
                IS_ROLEMEMBER('role_operator') AS is_operator,
                IS_ROLEMEMBER('role_viewer') AS is_viewer,
                HAS_PERMS_BY_NAME('dbo.Server', 'OBJECT', 'SELECT') AS can_select_server,
                HAS_PERMS_BY_NAME('dbo.Server', 'OBJECT', 'INSERT') AS can_insert_server,
                HAS_PERMS_BY_NAME('dbo.Server', 'OBJECT', 'UPDATE') AS can_update_server,
                HAS_PERMS_BY_NAME('dbo.sp_checkouttariff', 'OBJECT', 'EXECUTE') AS can_rent_server,
                HAS_PERMS_BY_NAME('dbo.Tariff', 'OBJECT', 'INSERT') AS can_insert_tariff,
                HAS_PERMS_BY_NAME('dbo.Tariff', 'OBJECT', 'UPDATE') AS can_update_tariff,
                HAS_PERMS_BY_NAME('dbo.Tariff', 'OBJECT', 'DELETE') AS can_delete_tariff,
                HAS_PERMS_BY_NAME('dbo.Ticket', 'OBJECT', 'SELECT') AS can_select_ticket,
                HAS_PERMS_BY_NAME('dbo.Ticket', 'OBJECT', 'INSERT') AS can_insert_ticket,
                HAS_PERMS_BY_NAME('dbo.Ticket', 'OBJECT', 'UPDATE') AS can_update_ticket,
                HAS_PERMS_BY_NAME('dbo.Ticket', 'OBJECT', 'DELETE') AS can_delete_ticket,
                HAS_PERMS_BY_NAME('dbo.Log', 'OBJECT', 'SELECT') AS can_select_log,
                HAS_PERMS_BY_NAME('dbo.Log', 'OBJECT', 'INSERT') AS can_insert_log,
                HAS_PERMS_BY_NAME('dbo.Log', 'OBJECT', 'UPDATE') AS can_update_log,
                HAS_PERMS_BY_NAME('dbo.Log', 'OBJECT', 'DELETE') AS can_delete_log,
                HAS_PERMS_BY_NAME('dbo.CPU', 'OBJECT', 'SELECT') AS can_select_components,
                HAS_PERMS_BY_NAME('dbo.CPU', 'OBJECT', 'INSERT') AS can_insert_components,
                HAS_PERMS_BY_NAME('dbo.CPU', 'OBJECT', 'UPDATE') AS can_update_components,
                HAS_PERMS_BY_NAME('dbo.CPU', 'OBJECT', 'DELETE') AS can_delete_components;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Не удалось определить права пользователя.");
                    }

                    loginName = Convert.ToString(reader["login_name"]);
                    if (!string.IsNullOrEmpty(displayLogin))
                    {
                        loginName = displayLogin;
                    }

                    bool isSysadmin = GetBool(reader, "is_sysadmin");
                    bool isAdmin = GetBool(reader, "is_admin");
                    bool isOperator = GetBool(reader, "is_operator");
                    bool isViewer = GetBool(reader, "is_viewer");

                    canSelectServer = GetBool(reader, "can_select_server");
                    canInsertServer = GetBool(reader, "can_insert_server");
                    canUpdateServer = GetBool(reader, "can_update_server");
                    canRentServer = GetBool(reader, "can_rent_server");
                    canInsertTariff = GetBool(reader, "can_insert_tariff");
                    canUpdateTariff = GetBool(reader, "can_update_tariff");
                    canDeleteTariff = GetBool(reader, "can_delete_tariff");
                    canSelectTicket = GetBool(reader, "can_select_ticket");
                    canInsertTicket = GetBool(reader, "can_insert_ticket");
                    canUpdateTicket = GetBool(reader, "can_update_ticket");
                    canDeleteTicket = GetBool(reader, "can_delete_ticket");
                    canSelectLog = GetBool(reader, "can_select_log");
                    canInsertLog = GetBool(reader, "can_insert_log");
                    canUpdateLog = GetBool(reader, "can_update_log");
                    canDeleteLog = GetBool(reader, "can_delete_log");
                    canSelectComponents = GetBool(reader, "can_select_components");
                    canInsertComponents = GetBool(reader, "can_insert_components");
                    canUpdateComponents = GetBool(reader, "can_update_components");
                    canDeleteComponents = GetBool(reader, "can_delete_components");

                    if (isSysadmin)
                    {
                        roleName = "суперпользователь";
                    }
                    else if (isAdmin)
                    {
                        roleName = "администратор";
                    }
                    else if (isOperator)
                    {
                        roleName = "инженер";
                    }
                    else if (isViewer)
                    {
                        roleName = "клиент";
                    }
                    else
                    {
                        roleName = "без роли";
                    }

                    if (isSysadmin || isAdmin)
                    {
                        canSelectServer = true;
                        canInsertServer = true;
                        canUpdateServer = true;
                        canRentServer = true;
                        canInsertTariff = true;
                        canUpdateTariff = true;
                        canDeleteTariff = true;
                        canSelectTicket = true;
                        canInsertTicket = true;
                        canUpdateTicket = true;
                        canDeleteTicket = true;
                        canSelectLog = true;
                        canInsertLog = true;
                        canUpdateLog = true;
                        canDeleteLog = true;
                        canSelectComponents = true;
                        canInsertComponents = true;
                        canUpdateComponents = true;
                        canDeleteComponents = true;
                    }
                }
            }
        }

        private static bool GetBool(SqlDataReader reader, string columnName)
        {
            object value = reader[columnName];
            return value != DBNull.Value && Convert.ToBoolean(value);
        }

        private void ApplyPermissions()
        {
            canUseAdminPanel = roleName == "суперпользователь" || roleName == "администратор" || roleName == "инженер";

            adminBottomPanel.Visible = canUseAdminPanel;
            clientBottomPanel.Visible = !canUseAdminPanel;
            // adminBuyServerLinkLabel.Visible = canRentServer;
            manageServerLinkLabel.Visible = canSelectServer && (canInsertServer || canUpdateServer);
            manageTariffLinkLabel.Visible = canUpdateTariff;
            ticketLinkLabel.Visible = canSelectTicket;
            logLinkLabel.Visible = canSelectLog;
            componentsListLinkLabel.Visible = canSelectComponents;

            // Навигация клиента
            BuyServerLinkLabel.Visible = canRentServer;
            userServersLinkLabel.Visible = canSelectServer;
            helpLinkLabel.Visible = true;

            Text = "Виртуальные сервера - " + loginName + " (" + roleName + ")";

            if (canUseAdminPanel)
            {
                if (manageServerLinkLabel.Visible)
                {
                    ShowPanel(manageServerPanel);
                }
                else if (ticketLinkLabel.Visible)
                {
                    ShowPanel(ticketPanel);
                }
                else if (logLinkLabel.Visible)
                {
                    ShowPanel(logPanel);
                }
                else if (componentsListLinkLabel.Visible)
                {
                    ShowPanel(componentsPanel);
                }
                else
                {
                    ShowPanel(helpPanel);
                }
            }
            else
            {
                ShowPanel(userServersLinkLabel.Visible ? userServersPanel : helpPanel);
            }
        }

        private void ShowPanel(Panel panel)
        {
            foreach (Control control in adminMainPanel.Controls)
            {
                if (control is Panel contentPanel)
                {
                    contentPanel.Visible = ReferenceEquals(contentPanel, panel);
                }
            }
        }

        private void BuyServerLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoadTariffs();
            ShowPanel(buyServerPanel);
        }

        private void LoadTariffs()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            try
            {
                var tariffs = new Dictionary<int, TariffRow>();

                const string query = @"
SELECT id_tariff, name, [plan], price
FROM dbo.Tariff
ORDER BY id_tariff;";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tariff = new TariffRow(
                                Convert.ToInt32(reader["id_tariff"]),
                                Convert.ToString(reader["name"]),
                                Convert.ToString(reader["plan"]),
                                Convert.ToDecimal(reader["price"]));
                            tariffs[tariff.Id] = tariff;
                        }
                    }
                }

                BindTariffCard(tariffs, label3,
                    1, payWeekButton1, 2, payMonthButton1, 3, payYearButton1);
                BindTariffCard(tariffs, label10,
                    4, payWeekButton2, 5, payMonthButton2, 6, payYearButton2);
                BindTariffCard(tariffs, label14,
                    7, button3, 8, button2, 9, button1);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось загрузить тарифы из базы данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при загрузке тарифов.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void BindTariffCard(Dictionary<int, TariffRow> tariffs, Label nameLabel,
            int firstId, Button firstButton,
            int secondId, Button secondButton,
            int thirdId, Button thirdButton)
        {
            TariffRow first = GetTariff(tariffs, firstId);
            TariffRow second = GetTariff(tariffs, secondId);
            TariffRow third = GetTariff(tariffs, thirdId);
            TariffRow nameRow = first ?? second ?? third;

            nameLabel.Text = nameRow == null ? "Тариф не найден" : nameRow.Name;

            BindTariffButton(firstButton, first);
            BindTariffButton(secondButton, second);
            BindTariffButton(thirdButton, third);
        }

        private static TariffRow GetTariff(Dictionary<int, TariffRow> tariffs, int idTariff)
        {
            TariffRow tariff;
            return tariffs.TryGetValue(idTariff, out tariff) ? tariff : null;
        }

        private static void BindTariffButton(Button button, TariffRow tariff)
        {
            if (tariff == null)
            {
                button.Tag = null;
                button.Text = "Недоступно";
                button.Enabled = false;
                return;
            }

            button.Tag = tariff.Id;
            button.Text = string.Format("{0} - {1:0.##} р.", tariff.Plan, tariff.Price);
            button.Enabled = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void userServersLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoadUserServers();
            ShowPanel(userServersPanel);
        }

        private void LoadUserServers()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            string email = (displayLogin ?? "").Trim();
            if (email.Length == 0)
            {
                ClearServerCombos();
                ClearUserServerDetails();
                return;
            }

            UserServerItem previouslySelected = userServerListComboBox.SelectedItem as UserServerItem;
            UserServerItem previouslySelectedHelp = userServerListComboBox2.SelectedItem as UserServerItem;

            try
            {
                var items = new List<UserServerItem>();

                const string query = @"
SELECT
    su.id_server,
    s.dns,
    s.os,
    s.allocated_cores,
    s.allocated_ram,
    s.allocated_memory,
    s.status,
    s.date_created,
    s.date_deleted,
    t.name AS tariff_name,
    t.[plan] AS tariff_plan
FROM dbo.ServerUser su
JOIN dbo.Server s ON s.id_server = su.id_server
JOIN dbo.[User] u ON u.id_user = su.id_user
JOIN dbo.Tariff t ON t.id_tariff = s.id_tariff
WHERE u.mail = @mail
  AND u.is_deleted = 0
ORDER BY s.date_created DESC, s.id_server DESC;";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = email;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new UserServerItem(
                                Convert.ToInt32(reader["id_server"]),
                                Convert.ToString(reader["dns"]),
                                Convert.ToString(reader["os"]),
                                Convert.ToInt32(reader["allocated_cores"]),
                                Convert.ToInt32(reader["allocated_ram"]),
                                Convert.ToInt32(reader["allocated_memory"]),
                                Convert.ToString(reader["status"]),
                                Convert.ToDateTime(reader["date_created"]),
                                reader["date_deleted"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["date_deleted"]),
                                Convert.ToString(reader["tariff_name"]),
                                Convert.ToString(reader["tariff_plan"])));
                        }
                    }
                }

                FillServerComboBox(userServerListComboBox, items, previouslySelected);
                FillServerComboBox(userServerListComboBox2, items, previouslySelectedHelp);

                if (userServerListComboBox.Items.Count == 0)
                {
                    ClearUserServerDetails();
                    return;
                }

                ShowUserServerDetails(userServerListComboBox.SelectedItem as UserServerItem);
            }
            catch (SqlException ex)
            {
                ClearServerCombos();
                ClearUserServerDetails();
                MessageBox.Show(this, "Не удалось загрузить сервера клиента.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ClearServerCombos();
                ClearUserServerDetails();
                MessageBox.Show(this, "Ошибка при загрузке серверов клиента.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void FillServerComboBox(ComboBox comboBox, List<UserServerItem> items,
            UserServerItem previouslySelected)
        {
            comboBox.BeginUpdate();
            try
            {
                comboBox.Items.Clear();
                foreach (UserServerItem item in items)
                {
                    comboBox.Items.Add(item);
                }
            }
            finally
            {
                comboBox.EndUpdate();
            }

            if (comboBox.Items.Count == 0)
            {
                comboBox.SelectedIndex = -1;
                return;
            }

            int selectedIndex = 0;
            if (previouslySelected != null)
            {
                for (int i = 0; i < comboBox.Items.Count; i++)
                {
                    var item = (UserServerItem)comboBox.Items[i];
                    if (item.IdServer == previouslySelected.IdServer)
                    {
                        selectedIndex = i;
                        break;
                    }
                }
            }

            comboBox.SelectedIndex = selectedIndex;
        }

        private void ClearServerCombos()
        {
            userServerListComboBox.Items.Clear();
            userServerListComboBox2.Items.Clear();
        }

        private void userServerListComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowUserServerDetails(userServerListComboBox.SelectedItem as UserServerItem);
        }

        private void ShowUserServerDetails(UserServerItem item)
        {
            if (item == null)
            {
                ClearUserServerDetails();
                return;
            }

            dnsServerLabel.Text = item.DateDeleted.HasValue
                ? "Доменное имя - " + item.Dns + " (удален)"
                : "Доменное имя - " + item.Dns;
            label4.Text = "Операционная система - " + item.Os;
            label5.Text = "Кол-во ядер - " + item.Cores + " шт.";
            label6.Text = "Выделенное ОЗУ - " + item.Ram + " ГБ";
            label7.Text = "Выделенная память - " + item.Memory + " ГБ";
            label8.Text = "Дата создания - " + item.DateCreated.ToString("dd.MM.yyyy HH:mm");
            label9.Text = "Тариф - " + item.TariffName + ", " + item.TariffPlan;
            button4.Enabled = !item.DateDeleted.HasValue;
        }

        private void ClearUserServerDetails()
        {
            dnsServerLabel.Text = "Доменное имя - нет данных";
            label4.Text = "Операционная система - нет данных";
            label5.Text = "Кол-во ядер - нет данных";
            label6.Text = "Выделенное ОЗУ - нет данных";
            label7.Text = "Выделенная память - нет данных";
            label8.Text = "Дата создания - нет данных";
            label9.Text = "Тариф - нет данных";
            button4.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var item = userServerListComboBox.SelectedItem as UserServerItem;
            if (item == null)
            {
                return;
            }

            if (item.DateDeleted.HasValue)
            {
                MessageBox.Show(this, "Сервер уже удален.", "Удаление сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                string.Format("Удалить сервер {0}?", item.Dns),
                "Удаление сервера", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_delete_user_server", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = displayLogin.Trim();
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = item.IdServer;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadUserServers();
                MessageBox.Show(this, "Сервер удален.", "Удаление сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось удалить сервер",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении сервера.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void helpLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoadUserServers();
            ShowPanel(helpPanel);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var item = userServerListComboBox2.SelectedItem as UserServerItem;
            if (item == null)
            {
                MessageBox.Show(this, "Выберите сервер.", "Заявка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (item.DateDeleted.HasValue)
            {
                MessageBox.Show(this, "Выбранный сервер удален. Заявку нельзя создать.", "Заявка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(connectionString) || string.IsNullOrEmpty(displayLogin))
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_create_ticket", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = displayLogin.Trim();
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = item.IdServer;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show(this, "Заявка не была создана.", "Заявка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show(this,
                            string.Format(
                                "Заявка №{0} создана.\nСервер: {1}\nМашина: {2}\nПриоритет: {3}\nСтатус: {4}\nАдминистратор: {5} ({6})",
                                Convert.ToInt32(reader["id_ticket"]),
                                item.Dns,
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToString(reader["priority"]),
                                Convert.ToString(reader["status"]),
                                Convert.ToString(reader["employee_name"]),
                                Convert.ToString(reader["employee_mail"])),
                            "Заявка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось создать заявку",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при создании заявки.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void manageServerLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoadManageServers();
            ShowPanel(manageServerPanel);
        }

        private void LoadManageServers()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            string preferredMail = null;
            int? preferredServerId = null;
            var selectedUser = usersManageServersComboBox.SelectedItem as ManagedUserItem;
            if (selectedUser != null)
            {
                preferredMail = selectedUser.Mail;
            }
            var selectedServer = serversManageServersComboBox.SelectedItem as ManagedServerItem;
            if (selectedServer != null)
            {
                preferredServerId = selectedServer.IdServer;
            }

            try
            {
                var users = new List<ManagedUserItem>();
                const string usersQuery = @"
SELECT DISTINCT u.id_user, u.mail
FROM dbo.[User] u
WHERE u.is_deleted = 0
ORDER BY u.mail;";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(usersQuery, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new ManagedUserItem(
                                Convert.ToInt32(reader["id_user"]),
                                Convert.ToString(reader["mail"])));
                        }
                    }
                }

                suppressManagedServerEvents = true;
                try
                {
                    usersManageServersComboBox.BeginUpdate();
                    try
                    {
                        usersManageServersComboBox.Items.Clear();
                        foreach (ManagedUserItem managedUser in users)
                        {
                            usersManageServersComboBox.Items.Add(managedUser);
                        }
                    }
                    finally
                    {
                        usersManageServersComboBox.EndUpdate();
                    }

                    int selectedIndex = 0;
                    if (preferredMail != null)
                    {
                        for (int i = 0; i < usersManageServersComboBox.Items.Count; i++)
                        {
                            var item = (ManagedUserItem)usersManageServersComboBox.Items[i];
                            if (string.Equals(item.Mail, preferredMail, StringComparison.OrdinalIgnoreCase))
                            {
                                selectedIndex = i;
                                break;
                            }
                        }
                    }

                    usersManageServersComboBox.SelectedIndex = usersManageServersComboBox.Items.Count > 0
                        ? selectedIndex
                        : -1;
                }
                finally
                {
                    suppressManagedServerEvents = false;
                }

                var user = usersManageServersComboBox.SelectedItem as ManagedUserItem;
                if (user == null)
                {
                    SetManagedServers(new List<ManagedServerItem>(), null);
                }
                else
                {
                    LoadManagedServersForUser(user.Mail, preferredServerId);
                }
            }
            catch (SqlException ex)
            {
                SetManagedUsersEmpty();
                MessageBox.Show(this, "Не удалось загрузить пользователей для управления серверами.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetManagedUsersEmpty();
                MessageBox.Show(this, "Ошибка при загрузке пользователей для управления серверами.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetManagedUsersEmpty()
        {
            suppressManagedServerEvents = true;
            try
            {
                usersManageServersComboBox.Items.Clear();
                usersManageServersComboBox.SelectedIndex = -1;
            }
            finally
            {
                suppressManagedServerEvents = false;
            }
            SetManagedServers(new List<ManagedServerItem>(), null);
        }

        private void LoadManagedServersForUser(string mail, int? preferredServerId)
        {
            try
            {
                var items = new List<ManagedServerItem>();
                const string serversQuery = @"
SELECT
    s.id_server,
    s.id_machine,
    s.id_tariff,
    s.dns,
    s.os,
    s.allocated_cores,
    s.allocated_ram,
    s.allocated_memory,
    s.status AS server_status,
    s.date_created,
    s.date_deleted,
    m.model AS machine_model,
    m.serial AS machine_serial,
    m.status AS machine_status,
    m.position AS machine_position,
    m.date_manufacture,
    m.id_stand,
    st.id_room,
    st.[row] AS stand_row,
    t.name AS tariff_name,
    t.[plan] AS tariff_plan,
    u.mail AS owner_mail
FROM dbo.Server s
JOIN dbo.ServerUser su ON su.id_server = s.id_server
JOIN dbo.[User] u ON u.id_user = su.id_user
JOIN dbo.Machine m ON m.id_machine = s.id_machine
JOIN dbo.Stand st ON st.id_stand = m.id_stand
JOIN dbo.Tariff t ON t.id_tariff = s.id_tariff
WHERE u.mail = @mail
  AND u.is_deleted = 0
ORDER BY s.dns, s.id_server;";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(serversQuery, connection))
                {
                    command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = mail;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new ManagedServerItem(
                                Convert.ToInt32(reader["id_server"]),
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToInt32(reader["id_tariff"]),
                                Convert.ToString(reader["owner_mail"]),
                                Convert.ToString(reader["dns"]),
                                Convert.ToString(reader["os"]),
                                Convert.ToInt32(reader["allocated_cores"]),
                                Convert.ToInt32(reader["allocated_ram"]),
                                Convert.ToInt32(reader["allocated_memory"]),
                                Convert.ToString(reader["server_status"]),
                                Convert.ToDateTime(reader["date_created"]),
                                reader["date_deleted"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["date_deleted"]),
                                Convert.ToString(reader["machine_model"]),
                                Convert.ToString(reader["machine_serial"]),
                                Convert.ToString(reader["machine_status"]),
                                Convert.ToInt32(reader["machine_position"]),
                                Convert.ToDateTime(reader["date_manufacture"]),
                                string.Format("№{0} (помещение {1}, ряд {2})",
                                    Convert.ToInt32(reader["id_stand"]),
                                    Convert.ToInt32(reader["id_room"]),
                                    Convert.ToInt32(reader["stand_row"])),
                                Convert.ToString(reader["tariff_name"]),
                                Convert.ToString(reader["tariff_plan"])));
                        }
                    }
                }

                SetManagedServers(items, preferredServerId);
            }
            catch (SqlException ex)
            {
                SetManagedServers(new List<ManagedServerItem>(), null);
                MessageBox.Show(this, "Не удалось загрузить серверы выбранного пользователя.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetManagedServers(new List<ManagedServerItem>(), null);
                MessageBox.Show(this, "Ошибка при загрузке серверов выбранного пользователя.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetManagedServers(List<ManagedServerItem> items, int? preferredServerId)
        {
            suppressManagedServerEvents = true;
            try
            {
                serversManageServersComboBox.BeginUpdate();
                try
                {
                    serversManageServersComboBox.Items.Clear();
                    foreach (ManagedServerItem item in items)
                    {
                        serversManageServersComboBox.Items.Add(item);
                    }
                }
                finally
                {
                    serversManageServersComboBox.EndUpdate();
                }

                int selectedIndex = -1;
                if (items.Count > 0)
                {
                    selectedIndex = 0;
                    if (preferredServerId.HasValue)
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            if (items[i].IdServer == preferredServerId.Value)
                            {
                                selectedIndex = i;
                                break;
                            }
                        }
                    }
                }

                serversManageServersComboBox.SelectedIndex = selectedIndex;
            }
            finally
            {
                suppressManagedServerEvents = false;
            }

            UpdateManagedServerDetails(serversManageServersComboBox.SelectedItem as ManagedServerItem);
        }

        private void usersManageServersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressManagedServerEvents)
            {
                return;
            }

            var user = usersManageServersComboBox.SelectedItem as ManagedUserItem;
            if (user == null)
            {
                SetManagedServers(new List<ManagedServerItem>(), null);
                return;
            }

            LoadManagedServersForUser(user.Mail, null);
        }

        private void serversManageServersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressManagedServerEvents)
            {
                return;
            }

            UpdateManagedServerDetails(serversManageServersComboBox.SelectedItem as ManagedServerItem);
        }

        private void UpdateManagedServerDetails(ManagedServerItem item)
        {
            machine_desc.Text = BuildMachineDescription(item);

            bool hasServer = item != null;
            bool canModifyServer = hasServer && !item.DateDeleted.HasValue;
            button6.Enabled = hasServer;
            button7.Enabled = hasServer;
            button8.Enabled = canModifyServer;
            button9.Enabled = hasServer;
        }

        private static string BuildMachineDescription(ManagedServerItem item)
        {
            if (item == null)
            {
                return string.Format(MachineDescriptionTemplate,
                    "нет данных", "нет данных", "нет данных", "нет данных", "нет данных", "нет данных",
                    "нет данных", "нет данных", "нет данных", "нет данных", "нет данных", "нет данных",
                    "нет данных", "нет данных", "нет данных");
            }

            return string.Format(MachineDescriptionTemplate,
                item.MachineModel,
                item.MachineStatus,
                item.MachineSerial,
                item.StandDisplay,
                item.MachinePosition,
                item.MachineDateManufacture.ToString("dd.MM.yyyy"),
                item.Dns,
                item.ServerStatus,
                item.Os,
                item.Cores + " шт.",
                item.Ram + " ГБ",
                item.Memory + " ГБ",
                item.DateCreated.ToString("dd.MM.yyyy HH:mm"),
                item.DateDeleted.HasValue
                    ? item.DateDeleted.Value.ToString("dd.MM.yyyy HH:mm")
                    : "—",
                item.TariffName + ", " + item.TariffPlan);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var item = serversManageServersComboBox.SelectedItem as ManagedServerItem;
            if (item == null)
            {
                MessageBox.Show(this, "Выберите сервер.", "Изменение ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new MachineEditForm(connectionString, item.IdMachine))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadManageServers();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Изменение ЭВМ",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var item = serversManageServersComboBox.SelectedItem as ManagedServerItem;
            if (item == null)
            {
                MessageBox.Show(this, "Выберите сервер.", "Изменение сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new ServerEditForm(connectionString, item.IdServer))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadManageServers();
                    LoadUserServers();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Изменение сервера",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var item = serversManageServersComboBox.SelectedItem as ManagedServerItem;
            if (item == null)
            {
                MessageBox.Show(this, "Выберите сервер.", "Удаление сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (item.DateDeleted.HasValue)
            {
                MessageBox.Show(this, "Сервер уже удален.", "Удаление сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                string.Format("Удалить сервер {0}?\nЗапись сервера будет помечена как удаленная.", item.Dns),
                "Удаление сервера", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_delete_user_server", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = item.OwnerMail;
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = item.IdServer;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadManageServers();
                LoadUserServers();
                MessageBox.Show(this, "Сервер удален.", "Удаление сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось удалить сервер",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении сервера.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            var item = serversManageServersComboBox.SelectedItem as ManagedServerItem;
            if (item == null)
            {
                MessageBox.Show(this, "Выберите сервер.", "Удаление ЭВМ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new MachineDeleteForm(connectionString, item.IdMachine))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadManageServers();
                    LoadUserServers();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Удаление ЭВМ",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private const string MachineDescriptionTemplate =
            "=== Машина ===\r\n\r\n" +
            "Модель - {0}\r\n" +
            "Статус - {1}\r\n" +
            "Серийный номер - {2}\r\n" +
            "Стойка - {3}\r\n" +
            "Позиция - {4}\r\n" +
            "Дата производства - {5}\r\n\r\n" +
            "=== Сервер ===\r\n\r\n" +
            "Доменное имя - {6}\r\n" +
            "Статус - {7}\r\n" +
            "Операционная система - {8}\r\n" +
            "ЦП - {9}\r\n" +
            "ОЗУ - {10}\r\n" +
            "Память - {11}\r\n" +
            "Дата создания - {12}\r\n" +
            "Дата закрытия - {13}\r\n" +
            "Тариф - {14}";

        private void manageTariffLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InitializeTariffPanel();
            LoadManageTariffs();
            ShowPanel(manageTariffPanel);
        }

        private void ticketLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InitializeTicketPanel();
            LoadTickets();
            ShowPanel(ticketPanel);
        }

        private void logLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InitializeLogPanel();
            LoadLogDeviceFilters();
            ShowPanel(logPanel);
        }

        private void componentsListLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InitializeComponentsPanel();
            LoadComponentGrid();
            ShowPanel(componentsPanel);
        }

        // === Управление тарифами ===

        private void InitializeTariffPanel()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DropDownWidth = Math.Max(comboBox2.Width, 420);
            comboBox2.DropDownWidth = Math.Max(comboBox2.Width, 420);
        }

        private static int GetPlanSortOrder(string plan)
        {
            switch (plan)
            {
                case "Еженедельно":
                    return 0;
                case "Ежемесячно":
                    return 1;
                case "Ежегодно":
                    return 2;
                default:
                    return 3;
            }
        }

        private void LoadManageTariffs(int? preferredTariffId = null)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            string currentName = comboBox1.SelectedItem as string;
            string currentPlan = comboBox2.SelectedItem as string;

            try
            {
                var rows = new List<TariffRow>();
                const string query = @"
SELECT id_tariff, name, [plan], price
FROM dbo.Tariff
ORDER BY id_tariff;";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rows.Add(new TariffRow(
                                Convert.ToInt32(reader["id_tariff"]),
                                Convert.ToString(reader["name"]),
                                Convert.ToString(reader["plan"]),
                                Convert.ToDecimal(reader["price"])));
                        }
                    }
                }

                tariffRows.Clear();
                tariffRows.AddRange(rows);

                var names = new List<string>();
                foreach (TariffRow row in tariffRows)
                {
                    bool exists = false;
                    foreach (string existingName in names)
                    {
                        if (string.Equals(existingName, row.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            exists = true;
                            break;
                        }
                    }
                    if (!exists)
                    {
                        names.Add(row.Name);
                    }
                }

                string desiredName = currentName;
                string desiredPlan = currentPlan;
                if (preferredTariffId.HasValue)
                {
                    foreach (TariffRow row in tariffRows)
                    {
                        if (row.Id == preferredTariffId.Value)
                        {
                            desiredName = row.Name;
                            desiredPlan = row.Plan;
                            break;
                        }
                    }
                }

                suppressTariffEvents = true;
                try
                {
                    comboBox1.BeginUpdate();
                    try
                    {
                        comboBox1.Items.Clear();
                        foreach (string name in names)
                        {
                            comboBox1.Items.Add(name);
                        }
                    }
                    finally
                    {
                        comboBox1.EndUpdate();
                    }

                    if (names.Count == 0)
                    {
                        comboBox1.SelectedIndex = -1;
                        comboBox2.Items.Clear();
                        comboBox2.SelectedIndex = -1;
                    }
                    else
                    {
                        int nameIndex = 0;
                        if (!string.IsNullOrEmpty(desiredName))
                        {
                            for (int i = 0; i < names.Count; i++)
                            {
                                if (string.Equals(names[i], desiredName, StringComparison.OrdinalIgnoreCase))
                                {
                                    nameIndex = i;
                                    break;
                                }
                            }
                        }
                        comboBox1.SelectedIndex = nameIndex;
                        PopulateTariffPlans(names[nameIndex], desiredPlan);
                    }
                }
                finally
                {
                    suppressTariffEvents = false;
                }

                UpdateTariffDetails();
            }
            catch (SqlException ex)
            {
                ClearTariffControls();
                MessageBox.Show(this, "Не удалось загрузить тарифы.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ClearTariffControls();
                MessageBox.Show(this, "Ошибка при загрузке тарифов.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateTariffPlans(string tariffName, string preferredPlan)
        {
            var plans = new List<string>();
            foreach (TariffRow row in tariffRows)
            {
                if (!string.Equals(row.Name, tariffName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                bool exists = false;
                foreach (string existingPlan in plans)
                {
                    if (string.Equals(existingPlan, row.Plan, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    plans.Add(row.Plan);
                }
            }

            plans.Sort(delegate(string left, string right)
            {
                int order = GetPlanSortOrder(left).CompareTo(GetPlanSortOrder(right));
                if (order != 0)
                {
                    return order;
                }
                return string.Compare(left, right, StringComparison.OrdinalIgnoreCase);
            });

            comboBox2.BeginUpdate();
            try
            {
                comboBox2.Items.Clear();
                foreach (string plan in plans)
                {
                    comboBox2.Items.Add(plan);
                }
            }
            finally
            {
                comboBox2.EndUpdate();
            }

            if (plans.Count == 0)
            {
                comboBox2.SelectedIndex = -1;
                return;
            }

            int selectedIndex = 0;
            if (!string.IsNullOrEmpty(preferredPlan))
            {
                for (int i = 0; i < plans.Count; i++)
                {
                    if (string.Equals(plans[i], preferredPlan, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIndex = i;
                        break;
                    }
                }
            }
            comboBox2.SelectedIndex = selectedIndex;
        }

        private void ClearTariffControls()
        {
            tariffRows.Clear();
            suppressTariffEvents = true;
            try
            {
                comboBox1.Items.Clear();
                comboBox2.Items.Clear();
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
            }
            finally
            {
                suppressTariffEvents = false;
            }
            UpdateTariffDetails();
        }

        private TariffRow GetSelectedTariff()
        {
            string name = comboBox1.SelectedItem as string;
            string plan = comboBox2.SelectedItem as string;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(plan))
            {
                return null;
            }

            foreach (TariffRow row in tariffRows)
            {
                if (string.Equals(row.Name, name, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(row.Plan, plan, StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }
            return null;
        }

        private void UpdateTariffDetails()
        {
            TariffRow tariff = GetSelectedTariff();
            if (tariff == null)
            {
                label15.Text = "=== Тариф ===\r\n\r\nНазвание - нет данных\r\nПлан - нет данных\r\nЦена - нет данных";
            }
            else
            {
                label15.Text = string.Format(
                    "=== Тариф ===\r\n\r\nНазвание - {0}\r\nПлан - {1}\r\nЦена - {2} р.",
                    tariff.Name, tariff.Plan, tariff.Price.ToString("0.00"));
            }

            button11.Enabled = canUpdateTariff && tariff != null;
            button10.Enabled = canDeleteTariff && tariff != null;
            addTariffButton.Enabled = canInsertTariff;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressTariffEvents)
            {
                return;
            }

            string name = comboBox1.SelectedItem as string;
            suppressTariffEvents = true;
            try
            {
                if (string.IsNullOrEmpty(name))
                {
                    comboBox2.Items.Clear();
                    comboBox2.SelectedIndex = -1;
                }
                else
                {
                    PopulateTariffPlans(name, null);
                }
            }
            finally
            {
                suppressTariffEvents = false;
            }
            UpdateTariffDetails();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressTariffEvents)
            {
                return;
            }
            UpdateTariffDetails();
        }

        private void addTariffButton_Click(object sender, EventArgs e)
        {
            if (!canInsertTariff)
            {
                MessageBox.Show(this, "Недостаточно прав для добавления тарифов.",
                    "Управление тарифами", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "tariff", null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadManageTariffs(form.ResultId);
                    LoadTariffs();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Управление тарифами",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (!canUpdateTariff)
            {
                MessageBox.Show(this, "Недостаточно прав для изменения тарифов.",
                    "Управление тарифами", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TariffRow tariff = GetSelectedTariff();
            if (tariff == null)
            {
                MessageBox.Show(this, "Выберите тариф.", "Управление тарифами",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "tariff", tariff.Id))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadManageTariffs(form.ResultId);
                    LoadTariffs();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Управление тарифами",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (!canDeleteTariff)
            {
                MessageBox.Show(this, "Недостаточно прав для удаления тарифов.",
                    "Управление тарифами", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TariffRow tariff = GetSelectedTariff();
            if (tariff == null)
            {
                MessageBox.Show(this, "Выберите тариф.", "Управление тарифами",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                string.Format("Удалить тариф «{0}» ({1})?", tariff.Name, tariff.Plan),
                "Удаление тарифа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int usedCount;
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Server WHERE id_tariff = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = tariff.Id;
                    connection.Open();
                    usedCount = Convert.ToInt32(command.ExecuteScalar());
                }

                if (usedCount > 0)
                {
                    MessageBox.Show(this,
                        string.Format("Нельзя удалить тариф: он используется серверами ({0}).", usedCount),
                        "Удаление тарифа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "DELETE FROM dbo.Tariff WHERE id_tariff = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = tariff.Id;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadManageTariffs();
                LoadTariffs();
                MessageBox.Show(this, "Тариф удален.", "Управление тарифами",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось удалить тариф.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении тарифа.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === Комплектующие ===

        private static void ConfigureDataGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static DataGridViewTextBoxColumn AddGridColumn(DataGridView grid,
            string propertyName, string headerText, float fillWeight)
        {
            var column = new DataGridViewTextBoxColumn();
            column.Name = propertyName;
            column.DataPropertyName = propertyName;
            column.HeaderText = headerText;
            column.FillWeight = fillWeight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(column);
            return column;
        }

        private static void SelectGridRow(DataGridView grid, int? preferredId)
        {
            grid.ClearSelection();
            if (grid.Rows.Count == 0)
            {
                grid.CurrentCell = null;
                return;
            }

            int targetIndex = 0;
            if (preferredId.HasValue)
            {
                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    object value = grid.Rows[i].Cells[0].Value;
                    if (value != null && value != DBNull.Value
                        && Convert.ToInt32(value) == preferredId.Value)
                    {
                        targetIndex = i;
                        break;
                    }
                }
            }

            grid.CurrentCell = grid.Rows[targetIndex].Cells[0];
            grid.Rows[targetIndex].Selected = true;
        }

        private static int? GetSelectedGridId(DataGridView grid)
        {
            DataGridViewRow row = null;
            if (grid.SelectedRows.Count > 0)
            {
                row = grid.SelectedRows[0];
            }
            else if (grid.CurrentRow != null && grid.CurrentRow.Selected)
            {
                row = grid.CurrentRow;
            }

            if (row == null || row.Cells.Count == 0)
            {
                return null;
            }

            object value = row.Cells[0].Value;
            if (value == null || value == DBNull.Value)
            {
                return null;
            }

            int id;
            if (!int.TryParse(Convert.ToString(value), out id))
            {
                return null;
            }
            return id;
        }

        private static void ClearDataGrid(DataGridView grid)
        {
            grid.DataSource = null;
            grid.Columns.Clear();
        }

        private void InitializeComponentsPanel()
        {
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox4.DropDownWidth = Math.Max(comboBox4.Width, 380);
            ConfigureDataGrid(dataGridView2);

            if (componentsPanelInitialized)
            {
                return;
            }

            componentCategories.Clear();
            componentCategories.Add(new ComponentCategory("cpu", "Процессоры"));
            componentCategories.Add(new ComponentCategory("ram", "Оперативная память"));
            componentCategories.Add(new ComponentCategory("ramkit", "Комплекты ОЗУ"));
            componentCategories.Add(new ComponentCategory("memory", "Накопители"));
            componentCategories.Add(new ComponentCategory("psu", "Блоки питания"));

            suppressComponentEvents = true;
            try
            {
                comboBox4.BeginUpdate();
                try
                {
                    comboBox4.Items.Clear();
                    foreach (ComponentCategory category in componentCategories)
                    {
                        comboBox4.Items.Add(category);
                    }
                }
                finally
                {
                    comboBox4.EndUpdate();
                }
                comboBox4.SelectedIndex = comboBox4.Items.Count > 0 ? 0 : -1;
            }
            finally
            {
                suppressComponentEvents = false;
            }
            componentsPanelInitialized = true;
            UpdateComponentButtons();
        }

        private static string GetComponentQuery(string key)
        {
            switch (key)
            {
                case "cpu":
                    return "SELECT id_cpu, model, freq, cores, tdp FROM dbo.CPU ORDER BY id_cpu;";
                case "ram":
                    return "SELECT id_ram, model, type, capacity, freq, tdp FROM dbo.Ram ORDER BY id_ram;";
                case "ramkit":
                    return @"SELECT rk.id_ramkit, rk.id_ram, r.model AS ram_model,
                                   r.type AS ram_type, r.capacity AS ram_capacity, rk.amount
                            FROM dbo.RamKit rk
                            JOIN dbo.Ram r ON r.id_ram = rk.id_ram
                            ORDER BY rk.id_ramkit;";
                case "memory":
                    return "SELECT id_memory, model, type, capacity FROM dbo.Memory ORDER BY id_memory;";
                case "psu":
                    return "SELECT id_psu, model, power FROM dbo.PSU ORDER BY id_psu;";
                default:
                    throw new InvalidOperationException("Неизвестный тип комплектующего: " + key);
            }
        }

        private static string GetComponentTableName(string key)
        {
            switch (key)
            {
                case "cpu":
                    return "dbo.CPU";
                case "ram":
                    return "dbo.Ram";
                case "ramkit":
                    return "dbo.RamKit";
                case "memory":
                    return "dbo.Memory";
                case "psu":
                    return "dbo.PSU";
                default:
                    throw new InvalidOperationException("Неизвестный тип комплектующего: " + key);
            }
        }

        private static string GetComponentIdColumn(string key)
        {
            switch (key)
            {
                case "cpu":
                    return "id_cpu";
                case "ram":
                    return "id_ram";
                case "ramkit":
                    return "id_ramkit";
                case "memory":
                    return "id_memory";
                case "psu":
                    return "id_psu";
                default:
                    throw new InvalidOperationException("Неизвестный тип комплектующего: " + key);
            }
        }

        private void ConfigureComponentGridColumns(string key)
        {
            dataGridView2.Columns.Clear();
            switch (key)
            {
                case "cpu":
                    AddGridColumn(dataGridView2, "id_cpu", "ID", 45F);
                    AddGridColumn(dataGridView2, "model", "Модель", 260F);
                    AddGridColumn(dataGridView2, "freq", "Частота, МГц", 100F);
                    AddGridColumn(dataGridView2, "cores", "Ядра", 70F);
                    AddGridColumn(dataGridView2, "tdp", "TDP, Вт", 80F);
                    break;
                case "ram":
                    AddGridColumn(dataGridView2, "id_ram", "ID", 45F);
                    AddGridColumn(dataGridView2, "model", "Модель", 240F);
                    AddGridColumn(dataGridView2, "type", "Тип", 70F);
                    AddGridColumn(dataGridView2, "capacity", "Объём, ГБ", 90F);
                    AddGridColumn(dataGridView2, "freq", "Частота, МГц", 100F);
                    AddGridColumn(dataGridView2, "tdp", "TDP, Вт", 80F);
                    break;
                case "ramkit":
                    AddGridColumn(dataGridView2, "id_ramkit", "ID", 45F);
                    AddGridColumn(dataGridView2, "id_ram", "ID ОЗУ", 65F);
                    AddGridColumn(dataGridView2, "ram_model", "Модуль ОЗУ", 220F);
                    AddGridColumn(dataGridView2, "ram_type", "Тип", 70F);
                    AddGridColumn(dataGridView2, "ram_capacity", "Объём модуля, ГБ", 110F);
                    AddGridColumn(dataGridView2, "amount", "Количество", 90F);
                    break;
                case "memory":
                    AddGridColumn(dataGridView2, "id_memory", "ID", 45F);
                    AddGridColumn(dataGridView2, "model", "Модель", 260F);
                    AddGridColumn(dataGridView2, "type", "Тип", 80F);
                    AddGridColumn(dataGridView2, "capacity", "Объём, ГБ", 100F);
                    break;
                case "psu":
                    AddGridColumn(dataGridView2, "id_psu", "ID", 45F);
                    AddGridColumn(dataGridView2, "model", "Модель", 260F);
                    AddGridColumn(dataGridView2, "power", "Мощность, Вт", 110F);
                    break;
            }
        }

        private void LoadComponentGrid(int? preferredId = null)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            var category = comboBox4.SelectedItem as ComponentCategory;
            if (category == null)
            {
                ClearDataGrid(dataGridView2);
                UpdateComponentButtons();
                return;
            }

            try
            {
                var table = new DataTable();
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(GetComponentQuery(category.Key), connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    connection.Open();
                    adapter.Fill(table);
                }

                suppressComponentEvents = true;
                try
                {
                    dataGridView2.DataSource = null;
                    ConfigureComponentGridColumns(category.Key);
                    dataGridView2.DataSource = table;
                    SelectGridRow(dataGridView2, preferredId);
                }
                finally
                {
                    suppressComponentEvents = false;
                }
                UpdateComponentButtons();
            }
            catch (SqlException ex)
            {
                suppressComponentEvents = true;
                try
                {
                    ClearDataGrid(dataGridView2);
                }
                finally
                {
                    suppressComponentEvents = false;
                }
                UpdateComponentButtons();
                MessageBox.Show(this, "Не удалось загрузить комплектующие.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                suppressComponentEvents = true;
                try
                {
                    ClearDataGrid(dataGridView2);
                }
                finally
                {
                    suppressComponentEvents = false;
                }
                UpdateComponentButtons();
                MessageBox.Show(this, "Ошибка при загрузке комплектующих.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateComponentButtons()
        {
            bool hasSelected = GetSelectedGridId(dataGridView2).HasValue;
            button15.Enabled = canInsertComponents;
            editComponentButton.Enabled = canUpdateComponents && hasSelected;
            button14.Enabled = canDeleteComponents && hasSelected;
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressComponentEvents)
            {
                return;
            }
            LoadComponentGrid();
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressComponentEvents)
            {
                return;
            }
            UpdateComponentButtons();
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || suppressComponentEvents)
            {
                return;
            }
            EditSelectedComponent();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!canInsertComponents)
            {
                MessageBox.Show(this, "Недостаточно прав для добавления комплектующих.",
                    "Комплектующие", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var category = comboBox4.SelectedItem as ComponentCategory;
            if (category == null)
            {
                MessageBox.Show(this, "Выберите тип комплектующего.", "Комплектующие",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, category.Key, null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadComponentGrid(form.ResultId);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Комплектующие",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void editComponentButton_Click(object sender, EventArgs e)
        {
            EditSelectedComponent();
        }

        private void EditSelectedComponent()
        {
            if (!canUpdateComponents)
            {
                MessageBox.Show(this, "Недостаточно прав для изменения комплектующих.",
                    "Комплектующие", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var category = comboBox4.SelectedItem as ComponentCategory;
            if (category == null)
            {
                return;
            }

            int? id = GetSelectedGridId(dataGridView2);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите строку комплектующего.", "Комплектующие",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, category.Key, id.Value))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadComponentGrid(form.ResultId ?? id.Value);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Комплектующие",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (!canDeleteComponents)
            {
                MessageBox.Show(this, "Недостаточно прав для удаления комплектующих.",
                    "Комплектующие", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var category = comboBox4.SelectedItem as ComponentCategory;
            if (category == null)
            {
                return;
            }

            int? id = GetSelectedGridId(dataGridView2);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите строку комплектующего.", "Комплектующие",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                string.Format("Удалить выбранное комплектующее (ID {0})?", id.Value),
                "Удаление комплектующего", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string tableName = GetComponentTableName(category.Key);
                string idColumn = GetComponentIdColumn(category.Key);
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    string.Format("DELETE FROM {0} WHERE {1} = @id", tableName, idColumn), connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadComponentGrid();
                MessageBox.Show(this, "Комплектующее удалено.", "Комплектующие",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(this,
                        "Нельзя удалить комплектующее: оно используется в конфигурациях ЭВМ или других записях.",
                        "Удаление комплектующего", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(this, "Не удалось удалить комплектующее.\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении комплектующего.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === Журнал ===

        private void InitializeLogPanel()
        {
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.DropDownWidth = Math.Max(comboBox3.Width, 520);
            ConfigureDataGrid(dataGridView1);
        }

        private void LoadLogDeviceFilters()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            var currentFilter = comboBox3.SelectedItem as LogDeviceFilter;
            string preferredKind = currentFilter != null ? currentFilter.Kind : null;
            int preferredId = currentFilter != null ? currentFilter.Id : 0;

            try
            {
                var filters = new List<LogDeviceFilter>();
                filters.Add(new LogDeviceFilter("all", 0, "Все устройства"));

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand(
                        "SELECT id_machine, model, serial FROM dbo.Machine ORDER BY id_machine", connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["id_machine"]);
                            filters.Add(new LogDeviceFilter("machine", id,
                                string.Format("ЭВМ #{0}: {1} ({2})",
                                    id,
                                    Convert.ToString(reader["model"]),
                                    Convert.ToString(reader["serial"]))));
                        }
                    }

                    using (var command = new SqlCommand(
                        @"SELECT id_networkdevice, type, model, serial
                          FROM dbo.NetworkDevice ORDER BY id_networkdevice", connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["id_networkdevice"]);
                            filters.Add(new LogDeviceFilter("network", id,
                                string.Format("Сетевое устр. #{0}: {1} {2} ({3})",
                                    id,
                                    Convert.ToString(reader["type"]),
                                    Convert.ToString(reader["model"]),
                                    Convert.ToString(reader["serial"]))));
                        }
                    }
                }

                logDeviceFilters.Clear();
                logDeviceFilters.AddRange(filters);

                suppressLogEvents = true;
                try
                {
                    comboBox3.BeginUpdate();
                    try
                    {
                        comboBox3.Items.Clear();
                        foreach (LogDeviceFilter filter in logDeviceFilters)
                        {
                            comboBox3.Items.Add(filter);
                        }
                    }
                    finally
                    {
                        comboBox3.EndUpdate();
                    }

                    int selectedIndex = 0;
                    if (!string.IsNullOrEmpty(preferredKind))
                    {
                        for (int i = 0; i < logDeviceFilters.Count; i++)
                        {
                            if (logDeviceFilters[i].Kind == preferredKind
                                && logDeviceFilters[i].Id == preferredId)
                            {
                                selectedIndex = i;
                                break;
                            }
                        }
                    }
                    comboBox3.SelectedIndex = logDeviceFilters.Count > 0 ? selectedIndex : -1;
                }
                finally
                {
                    suppressLogEvents = false;
                }

                LoadLogGrid();
            }
            catch (SqlException ex)
            {
                logDeviceFilters.Clear();
                suppressLogEvents = true;
                try
                {
                    comboBox3.Items.Clear();
                    comboBox3.SelectedIndex = -1;
                    ClearDataGrid(dataGridView1);
                }
                finally
                {
                    suppressLogEvents = false;
                }
                UpdateLogButtons();
                MessageBox.Show(this, "Не удалось загрузить устройства журнала.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                logDeviceFilters.Clear();
                suppressLogEvents = true;
                try
                {
                    comboBox3.Items.Clear();
                    comboBox3.SelectedIndex = -1;
                    ClearDataGrid(dataGridView1);
                }
                finally
                {
                    suppressLogEvents = false;
                }
                UpdateLogButtons();
                MessageBox.Show(this, "Ошибка при загрузке устройств журнала.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLogGrid(int? preferredLogId = null)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            var filter = comboBox3.SelectedItem as LogDeviceFilter;
            string kind = filter != null ? filter.Kind : "all";
            int filterId = filter != null ? filter.Id : 0;

            const string query = @"
SELECT
    l.id_log,
    N'№' + CAST(l.id_stand AS nvarchar(10))
        + N' (помещение ' + CAST(r.id_room AS nvarchar(10))
        + N', ряд ' + CAST(s.[row] AS nvarchar(10)) + N')' AS stand_display,
    CASE
        WHEN l.id_machine IS NOT NULL AND l.id_networkdevice IS NOT NULL THEN
            N'ЭВМ #' + CAST(l.id_machine AS nvarchar(10)) + N': ' + ISNULL(m.model, N'')
            + N' (' + ISNULL(m.serial, N'') + N'); Сетевое устр. #'
            + CAST(l.id_networkdevice AS nvarchar(10)) + N': ' + ISNULL(nd.type, N'')
            + N' ' + ISNULL(nd.model, N'') + N' (' + ISNULL(nd.serial, N'') + N')'
        WHEN l.id_machine IS NOT NULL THEN
            N'ЭВМ #' + CAST(l.id_machine AS nvarchar(10)) + N': ' + ISNULL(m.model, N'')
            + N' (' + ISNULL(m.serial, N'') + N')'
        WHEN l.id_networkdevice IS NOT NULL THEN
            N'Сетевое устр. #' + CAST(l.id_networkdevice AS nvarchar(10)) + N': '
            + ISNULL(nd.type, N'') + N' ' + ISNULL(nd.model, N'')
            + N' (' + ISNULL(nd.serial, N'') + N')'
        ELSE N'—'
    END AS device_display,
    l.last_pos,
    l.current_pos,
    l.date_remove,
    l.date_install
FROM dbo.Log l
JOIN dbo.Stand s ON s.id_stand = l.id_stand
JOIN dbo.Room r ON r.id_room = s.id_room
LEFT JOIN dbo.Machine m ON m.id_machine = l.id_machine
LEFT JOIN dbo.NetworkDevice nd ON nd.id_networkdevice = l.id_networkdevice
WHERE (@kind = N'all'
       OR (@kind = N'machine' AND l.id_machine = @id)
       OR (@kind = N'network' AND l.id_networkdevice = @id))
ORDER BY l.id_log;";

            try
            {
                var table = new DataTable();
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@kind", SqlDbType.NVarChar, 20).Value = kind;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = filterId;
                    connection.Open();
                    adapter.Fill(table);
                }

                suppressLogEvents = true;
                try
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.Columns.Clear();

                    AddGridColumn(dataGridView1, "id_log", "ID", 40F);
                    AddGridColumn(dataGridView1, "stand_display", "Стойка", 130F);
                    AddGridColumn(dataGridView1, "device_display", "Устройство", 300F);

                    var lastPosColumn = AddGridColumn(dataGridView1, "last_pos", "Последняя позиция", 90F);
                    lastPosColumn.DefaultCellStyle.NullValue = "—";
                    lastPosColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    var currentPosColumn = AddGridColumn(dataGridView1, "current_pos", "Текущая позиция", 95F);
                    currentPosColumn.DefaultCellStyle.NullValue = "—";
                    currentPosColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    var dateRemoveColumn = AddGridColumn(dataGridView1, "date_remove", "Дата снятия", 110F);
                    dateRemoveColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dateRemoveColumn.DefaultCellStyle.NullValue = "—";

                    var dateInstallColumn = AddGridColumn(dataGridView1, "date_install", "Дата установки", 110F);
                    dateInstallColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dateInstallColumn.DefaultCellStyle.NullValue = "—";

                    dataGridView1.DataSource = table;
                    SelectGridRow(dataGridView1, preferredLogId);
                }
                finally
                {
                    suppressLogEvents = false;
                }
                UpdateLogButtons();
            }
            catch (SqlException ex)
            {
                suppressLogEvents = true;
                try
                {
                    ClearDataGrid(dataGridView1);
                }
                finally
                {
                    suppressLogEvents = false;
                }
                UpdateLogButtons();
                MessageBox.Show(this, "Не удалось загрузить журнал.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                suppressLogEvents = true;
                try
                {
                    ClearDataGrid(dataGridView1);
                }
                finally
                {
                    suppressLogEvents = false;
                }
                UpdateLogButtons();
                MessageBox.Show(this, "Ошибка при загрузке журнала.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLogButtons()
        {
            bool hasSelected = GetSelectedGridId(dataGridView1).HasValue;
            addLogButton.Enabled = canInsertLog;
            button13.Enabled = canUpdateLog && hasSelected;
            button12.Enabled = canDeleteLog && hasSelected;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressLogEvents)
            {
                return;
            }
            LoadLogGrid();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressLogEvents)
            {
                return;
            }
            UpdateLogButtons();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || suppressLogEvents)
            {
                return;
            }
            EditSelectedLog();
        }

        private void addLogButton_Click(object sender, EventArgs e)
        {
            if (!canInsertLog)
            {
                MessageBox.Show(this, "Недостаточно прав для добавления записей журнала.",
                    "Журнал", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "log", null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    suppressLogEvents = true;
                    try
                    {
                        if (comboBox3.Items.Count > 0)
                        {
                            comboBox3.SelectedIndex = 0;
                        }
                    }
                    finally
                    {
                        suppressLogEvents = false;
                    }
                    LoadLogGrid(form.ResultId);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Журнал",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            EditSelectedLog();
        }

        private void EditSelectedLog()
        {
            if (!canUpdateLog)
            {
                MessageBox.Show(this, "Недостаточно прав для изменения журнала.",
                    "Журнал", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedGridId(dataGridView1);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите запись журнала.", "Журнал",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "log", id.Value))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadLogGrid(form.ResultId ?? id.Value);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Журнал",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (!canDeleteLog)
            {
                MessageBox.Show(this, "Недостаточно прав для удаления записей журнала.",
                    "Журнал", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedGridId(dataGridView1);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите запись журнала.", "Журнал",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                string.Format("Удалить запись журнала №{0}?", id.Value),
                "Удаление записи журнала", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "DELETE FROM dbo.Log WHERE id_log = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadLogGrid();
                MessageBox.Show(this, "Запись журнала удалена.", "Журнал",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось удалить запись журнала.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении записи журнала.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === Заявки ===

        private void InitializeTicketPanel()
        {
            ticketStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            ticketStatusComboBox.DropDownWidth = Math.Max(ticketStatusComboBox.Width, 300);
            ConfigureDataGrid(dataGridView3);

            if (ticketPanelInitialized)
            {
                return;
            }

            suppressTicketEvents = true;
            try
            {
                ticketStatusComboBox.Items.Clear();
                ticketStatusComboBox.Items.Add("Все заявки");
                ticketStatusComboBox.Items.Add("Открыта");
                ticketStatusComboBox.Items.Add("В работе");
                ticketStatusComboBox.Items.Add("Закрыта");
                ticketStatusComboBox.SelectedIndex = 0;
            }
            finally
            {
                suppressTicketEvents = false;
            }

            ticketPanelInitialized = true;
            UpdateTicketButtons();
        }

        private void LoadTickets(int? preferredTicketId = null)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            string filter = ticketStatusComboBox.SelectedItem as string;
            if (string.IsNullOrEmpty(filter))
            {
                filter = "Все заявки";
            }
            object statusFilter = filter == "Все заявки" ? (object)DBNull.Value : filter;

            const string query = @"
SELECT
    t.id_ticket,
    N'#' + CAST(t.id_machine AS nvarchar(10)) + N' ' + ISNULL(m.model, N'')
        + N' (' + ISNULL(m.serial, N'') + N')' AS machine_display,
    ISNULL(s.dns, N'—') AS server_display,
    ISNULL(e.second_name + N' ' + e.first_name, N'—') AS employee_display,
    CASE WHEN t.is_executor = 1 THEN N'Да' ELSE N'Нет' END AS executor_display,
    t.date_created,
    t.date_closed,
    t.status,
    t.priority
FROM dbo.Ticket t
LEFT JOIN dbo.Machine m ON m.id_machine = t.id_machine
LEFT JOIN dbo.Server s ON s.id_server = t.id_server
LEFT JOIN dbo.Employee e ON e.id_employee = t.id_employee
WHERE (@status IS NULL OR t.status = @status)
ORDER BY t.id_ticket;";

            try
            {
                var table = new DataTable();
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@status", SqlDbType.NVarChar, 100).Value = statusFilter;
                    connection.Open();
                    adapter.Fill(table);
                }

                suppressTicketEvents = true;
                try
                {
                    dataGridView3.DataSource = null;
                    dataGridView3.Columns.Clear();

                    AddGridColumn(dataGridView3, "id_ticket", "ID", 40F);
                    AddGridColumn(dataGridView3, "machine_display", "ЭВМ", 175F);
                    AddGridColumn(dataGridView3, "server_display", "Сервер", 115F);
                    AddGridColumn(dataGridView3, "employee_display", "Сотрудник", 145F);
                    AddGridColumn(dataGridView3, "executor_display", "Исполнитель", 75F);

                    var createdColumn = AddGridColumn(dataGridView3, "date_created", "Создана", 105F);
                    createdColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                    var closedColumn = AddGridColumn(dataGridView3, "date_closed", "Закрыта", 105F);
                    closedColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    closedColumn.DefaultCellStyle.NullValue = "—";

                    AddGridColumn(dataGridView3, "status", "Статус", 80F);
                    AddGridColumn(dataGridView3, "priority", "Приоритет", 80F);

                    dataGridView3.DataSource = table;
                    SelectGridRow(dataGridView3, preferredTicketId);
                }
                finally
                {
                    suppressTicketEvents = false;
                }
                UpdateTicketButtons();
            }
            catch (SqlException ex)
            {
                suppressTicketEvents = true;
                try
                {
                    ClearDataGrid(dataGridView3);
                }
                finally
                {
                    suppressTicketEvents = false;
                }
                UpdateTicketButtons();
                MessageBox.Show(this, "Не удалось загрузить заявки.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                suppressTicketEvents = true;
                try
                {
                    ClearDataGrid(dataGridView3);
                }
                finally
                {
                    suppressTicketEvents = false;
                }
                UpdateTicketButtons();
                MessageBox.Show(this, "Ошибка при загрузке заявок.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTicketButtons()
        {
            bool hasSelected = GetSelectedGridId(dataGridView3).HasValue;
            addTicketButton.Enabled = canInsertTicket;
            editTicketButton.Enabled = canUpdateTicket && hasSelected;
            deleteTicketButton.Enabled = canDeleteTicket && hasSelected;
        }

        private void ticketStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressTicketEvents)
            {
                return;
            }
            LoadTickets();
        }

        private void dataGridView3_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressTicketEvents)
            {
                return;
            }
            UpdateTicketButtons();
        }

        private void dataGridView3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || suppressTicketEvents)
            {
                return;
            }
            EditSelectedTicket();
        }

        private void addTicketButton_Click(object sender, EventArgs e)
        {
            if (!canInsertTicket)
            {
                MessageBox.Show(this, "Недостаточно прав для добавления заявок.",
                    "Заявки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "ticket", null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    suppressTicketEvents = true;
                    try
                    {
                        if (ticketStatusComboBox.Items.Count > 0)
                        {
                            ticketStatusComboBox.SelectedIndex = 0;
                        }
                    }
                    finally
                    {
                        suppressTicketEvents = false;
                    }
                    LoadTickets(form.ResultId);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Заявки",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void editTicketButton_Click(object sender, EventArgs e)
        {
            EditSelectedTicket();
        }

        private void EditSelectedTicket()
        {
            if (!canUpdateTicket)
            {
                MessageBox.Show(this, "Недостаточно прав для изменения заявок.",
                    "Заявки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedGridId(dataGridView3);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите заявку.", "Заявки",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new UniversalEditForm(connectionString, "ticket", id.Value))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadTickets(form.ResultId ?? id.Value);
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Заявки",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void deleteTicketButton_Click(object sender, EventArgs e)
        {
            if (!canDeleteTicket)
            {
                MessageBox.Show(this, "Недостаточно прав для удаления заявок.",
                    "Заявки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedGridId(dataGridView3);
            if (!id.HasValue)
            {
                MessageBox.Show(this, "Выберите заявку.", "Заявки",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                string.Format("Удалить заявку №{0}?", id.Value),
                "Удаление заявки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "DELETE FROM dbo.Ticket WHERE id_ticket = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadTickets();
                MessageBox.Show(this, "Заявка удалена.", "Заявки",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось удалить заявку.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при удалении заявки.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void payWeekButton1_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payWeekButton1, 2, 4, 50);
        }

        private void payMonthButton1_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payMonthButton1, 2, 4, 50);
        }

        private void payYearButton1_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payYearButton1, 2, 4, 50);
        }

        private void payWeekButton2_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payWeekButton2, 4, 8, 200);
        }

        private void payMonthButton2_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payMonthButton2, 4, 8, 200);
        }

        private void payYearButton2_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(payYearButton2, 4, 8, 200);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(button3, 8, 16, 500);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(button2, 8, 16, 500);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RentFromTariffButton(button1, 8, 16, 500);
        }

        private void RentFromTariffButton(Button button, int cores, int ram, int disk)
        {
            if (button == null || !(button.Tag is int))
            {
                return;
            }

            RentServer((int)button.Tag, cores, ram, disk);
        }

        private void RentServer(int tariffId, int cores, int ram, int disk)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (var form = new RentForm(connectionString, tariffId, cores, ram, disk, displayLogin ?? ""))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadUserServers();
                    if (!string.IsNullOrEmpty(form.ResultMessage))
                    {
                        MessageBox.Show(this, form.ResultMessage, "Аренда сервера",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private sealed class TariffRow
        {
            public readonly int Id;
            public readonly string Name;
            public readonly string Plan;
            public readonly decimal Price;

            public TariffRow(int id, string name, string plan, decimal price)
            {
                Id = id;
                Name = name;
                Plan = plan;
                Price = price;
            }
        }

        private sealed class UserServerItem
        {
            public readonly int IdServer;
            public readonly string Dns;
            public readonly string Os;
            public readonly int Cores;
            public readonly int Ram;
            public readonly int Memory;
            public readonly string Status;
            public readonly DateTime DateCreated;
            public readonly DateTime? DateDeleted;
            public readonly string TariffName;
            public readonly string TariffPlan;

            public UserServerItem(int idServer, string dns, string os, int cores, int ram,
                int memory, string status, DateTime dateCreated, DateTime? dateDeleted,
                string tariffName, string tariffPlan)
            {
                IdServer = idServer;
                Dns = dns;
                Os = os;
                Cores = cores;
                Ram = ram;
                Memory = memory;
                Status = status;
                DateCreated = dateCreated;
                DateDeleted = dateDeleted;
                TariffName = tariffName;
                TariffPlan = tariffPlan;
            }

            public override string ToString()
            {
                return Dns;
            }
        }

        private sealed class ManagedUserItem
        {
            public readonly int IdUser;
            public readonly string Mail;

            public ManagedUserItem(int idUser, string mail)
            {
                IdUser = idUser;
                Mail = mail;
            }

            public override string ToString()
            {
                return Mail;
            }
        }

        private sealed class ManagedServerItem
        {
            public readonly int IdServer;
            public readonly int IdMachine;
            public readonly int IdTariff;
            public readonly string OwnerMail;
            public readonly string Dns;
            public readonly string Os;
            public readonly int Cores;
            public readonly int Ram;
            public readonly int Memory;
            public readonly string ServerStatus;
            public readonly DateTime DateCreated;
            public readonly DateTime? DateDeleted;
            public readonly string MachineModel;
            public readonly string MachineSerial;
            public readonly string MachineStatus;
            public readonly int MachinePosition;
            public readonly DateTime MachineDateManufacture;
            public readonly string StandDisplay;
            public readonly string TariffName;
            public readonly string TariffPlan;

            public ManagedServerItem(int idServer, int idMachine, int idTariff, string ownerMail,
                string dns, string os, int cores, int ram, int memory, string serverStatus,
                DateTime dateCreated, DateTime? dateDeleted, string machineModel, string machineSerial,
                string machineStatus, int machinePosition, DateTime machineDateManufacture,
                string standDisplay, string tariffName, string tariffPlan)
            {
                IdServer = idServer;
                IdMachine = idMachine;
                IdTariff = idTariff;
                OwnerMail = ownerMail;
                Dns = dns;
                Os = os;
                Cores = cores;
                Ram = ram;
                Memory = memory;
                ServerStatus = serverStatus;
                DateCreated = dateCreated;
                DateDeleted = dateDeleted;
                MachineModel = machineModel;
                MachineSerial = machineSerial;
                MachineStatus = machineStatus;
                MachinePosition = machinePosition;
                MachineDateManufacture = machineDateManufacture;
                StandDisplay = standDisplay;
                TariffName = tariffName;
                TariffPlan = tariffPlan;
            }

            public override string ToString()
            {
                return Dns;
            }
        }

        private sealed class ComponentCategory
        {
            public readonly string Key;
            public readonly string DisplayName;

            public ComponentCategory(string key, string displayName)
            {
                Key = key;
                DisplayName = displayName;
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private sealed class LogDeviceFilter
        {
            public readonly string Kind;
            public readonly int Id;
            public readonly string Display;

            public LogDeviceFilter(string kind, int id, string display)
            {
                Kind = kind;
                Id = id;
                Display = display;
            }

            public override string ToString()
            {
                return Display;
            }
        }
    }
}

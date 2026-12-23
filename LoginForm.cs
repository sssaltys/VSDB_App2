using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class LoginForm : Form
    {
        private static readonly Regex EmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private static readonly LoginCandidate[] LoginCandidates =
        {
            new LoginCandidate(
                "admin_login",
                @"SELECT COUNT(*) FROM dbo.Employee
                  WHERE mail = @mail AND post = N'Администратор'"),
            new LoginCandidate(
                "operator_login",
                @"SELECT COUNT(*) FROM dbo.Employee
                  WHERE mail = @mail AND post = N'Инженер'"),
            new LoginCandidate(
                "viewer_login",
                @"SELECT COUNT(*) FROM dbo.[User]
                  WHERE mail = @mail AND is_deleted = 0")
        };

        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void loginButton_Click(object sender, EventArgs e)
        {
            string email = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (email.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(this, "Введите почту и пароль.", "Вход в систему",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (email.Length == 0 ? loginTextBox : passwordTextBox).Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(this, "Введите корректный адрес электронной почты.", "Вход в систему",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginTextBox.Focus();
                loginTextBox.SelectAll();
                return;
            }

            loginButton.Enabled = false;
            try
            {
                string connectionString = await TryAuthenticateAsync(email, password);

                if (connectionString == null)
                {
                    MessageBox.Show(this, "Неверная почта или пароль.", "Вход в систему",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    passwordTextBox.SelectAll();
                    passwordTextBox.Focus();
                    return;
                }

                Hide();
                using (var mainForm = new MainForm(connectionString, email))
                {
                    mainForm.ShowDialog();
                }
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Ошибка подключения к серверу баз данных.\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                passwordTextBox.SelectAll();
                passwordTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось выполнить вход.\n" + ex.Message,
                    "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    loginButton.Enabled = true;
                }
            }
        }

        private static async Task<string> TryAuthenticateAsync(string email, string password)
        {
            // Пароль остаётся паролем пользователя БД: для каждой роли берётся
            // свой SQL-логин, а почта проверяется в Employee или [User].
            foreach (LoginCandidate candidate in LoginCandidates)
            {
                string connectionString = BuildConnectionString(candidate.DatabaseLogin, password);
                SqlConnection connection = null;

                try
                {
                    connection = new SqlConnection(connectionString);
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(candidate.CheckQuery, connection))
                    {
                        command.Parameters.Add("@mail", SqlDbType.NVarChar, 100).Value = email;
                        object result = await command.ExecuteScalarAsync();
                        bool found = result != null && result != DBNull.Value
                            && Convert.ToInt32(result) > 0;

                        if (found)
                        {
                            return connectionString;
                        }
                    }
                }
                catch (SqlException ex) when (IsLoginFailed(ex))
                {
                    // Пароль не подходит к этому SQL-логину — пробуем следующий.
                }
                finally
                {
                    if (connection != null)
                    {
                        connection.Dispose();
                    }
                }
            }

            return null;
        }

        private static bool IsLoginFailed(SqlException ex)
        {
            return ex.Number == 18456 || ex.Number == 18452 || ex.Number == 18470;
        }

        private static bool IsValidEmail(string email)
        {
            return !string.IsNullOrEmpty(email)
                && email.Length <= 100
                && EmailRegex.IsMatch(email);
        }

        private static string BuildConnectionString(string login, string password)
        {
            string baseConnectionString = ConfigurationManager.ConnectionStrings["VirtualServerDb"].ConnectionString;

            // Учётные данные не склеиваются в строку вручную: SqlConnectionStringBuilder
            // сам экранирует спецсимволы, а SQL-запрос с почтой параметризован.
            var builder = new SqlConnectionStringBuilder(baseConnectionString)
            {
                IntegratedSecurity = false,
                UserID = login,
                Password = password
            };
            return builder.ConnectionString;
        }

        private sealed class LoginCandidate
        {
            public readonly string DatabaseLogin;
            public readonly string CheckQuery;

            public LoginCandidate(string databaseLogin, string checkQuery)
            {
                DatabaseLogin = databaseLogin;
                CheckQuery = checkQuery;
            }
        }
    }
}

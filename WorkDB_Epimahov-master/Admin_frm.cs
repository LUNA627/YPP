using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WorkDB_Epimahov
{
    public partial class Admin_frm : Form
    {
        // Подключение к базе данных SQL Server
        SqlConnection connect = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SecurityDB_Epimakhov;Integrated Security=True;");

        public Admin_frm()
        {
            InitializeComponent(); // Инициализация элементов формы
        }

        // Обновляет таблицу пользователей без фильтрации (выводит всех)
        private void UpdateTable()
        {
            var adptr = new SqlDataAdapter("select * from User_tbl", connect);
            var table = new DataTable();
            adptr.Fill(table);
            user_tblDataGridView.DataSource = table;
        }

        // Обновляет таблицу на основе произвольного SQL-запроса
        private void UpdateTable(string query)
        {
            var adptr = new SqlDataAdapter(query, connect);
            var table = new DataTable();
            adptr.Fill(table);
            user_tblDataGridView.DataSource = table;
        }

        // Закрывает приложение при закрытии формы
        private void Admin_frm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // Сохраняет изменения в БД при нажатии кнопки Save
        private void user_tblBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.user_tblBindingSource.EndEdit();
        }

        // При загрузке формы подключается к БД и выводит всю таблицу пользователей
        private void Admin_frm_Load(object sender, EventArgs e)
        {
            connect.Open();
            UpdateTable();
            connect.Close();
        }

        // Добавление нового пользователя
        private void Add_Click(object sender, EventArgs e)
        {
            string login = Login.Text;
            string password = Pass.Text;
            string role = Role.Text;

            if (login == "" || password == "" || role == "")
            {
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                connect.Open();

                // Проверяем, существует ли уже такой логин
                string query1 = "select count(*) from User_tbl where Login = @login";
                SqlCommand command1 = new SqlCommand(query1, connect);
                command1.Parameters.AddWithValue("@login", login);

                if ((int)command1.ExecuteScalar() == 0)
                {
                    // Если логина нет — добавляем нового пользователя
                    string query2 = "INSERT INTO dbo.User_tbl(login, password, Count, date, active, role) VALUES(@login, @password ,0 ,getdate() ,'True', @role)";
                    SqlCommand command2 = new SqlCommand(query2, connect);
                    command2.Parameters.AddWithValue("@login", login);
                    command2.Parameters.AddWithValue("@password", password);
                    command2.Parameters.AddWithValue("@role", role);

                    if (command2.ExecuteNonQuery() > 0)
                        MessageBox.Show("Добавлен");

                    UpdateTable(); // Обновляем таблицу
                }
                else
                {
                    MessageBox.Show("Такой пользователь уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                connect.Close();
            }
        }

        // Сохранение изменений выбранного пользователя
        private void Save_Click(object sender, EventArgs e)
        {
            if (user_tblDataGridView.SelectedRows.Count > 0)
            {
                string login = Login.Text;
                string password = Pass.Text;
                string role = Role.Text;

                if (login == "" || password == "" || role == "")
                {
                    MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    connect.Open();
                    DataGridViewRow selRow = user_tblDataGridView.SelectedRows[0];
                    int id = (int)selRow.Cells[0].Value;

                    // Обновляем данные пользователя в БД
                    string query = "update User_tbl set Login = @login, Password = @password, Role = @role where id = @id";
                    SqlCommand command2 = new SqlCommand(query, connect);
                    command2.Parameters.AddWithValue("@login", login);
                    command2.Parameters.AddWithValue("@password", password);
                    command2.Parameters.AddWithValue("@role", role);
                    command2.Parameters.AddWithValue("@id", id);
                    command2.ExecuteNonQuery();
                    UpdateTable();
                    connect.Close();
                    MessageBox.Show("Изменения сохранены");
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для изменения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Отображает только заблокированных пользователей
        private void AllBlocks_Click(object sender, EventArgs e)
        {
            connect.Open();
            string query = "select * from User_tbl where Active = 'False'";
            UpdateTable(query);
            connect.Close();
        }

        // Возвращает отображение всех пользователей
        private void CheckAll_Click(object sender, EventArgs e)
        {
            connect.Open();
            UpdateTable();
            connect.Close();
        }

        // Блокировка/разблокировка выбранного пользователя
        private void Block_Click(object sender, EventArgs e)
        {
            if (user_tblDataGridView.SelectedRows.Count > 0)
            {
                connect.Open();
                DataGridViewRow selRow = user_tblDataGridView.SelectedRows[0];
                DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)selRow.Cells[5]; // ячейка "Active"
                int id = (int)selRow.Cells[0].Value;

                string query;
                if (!(bool)check.Value)
                {
                    // Разблокируем: устанавливаем Active = True, сбрасываем счетчик блокировок и обновляем дату
                    query = "update User_tbl set Active = 'True', Count = 0, date = getdate() where id = @id";
                }
                else
                {
                    // Блокируем: устанавливаем Active = False
                    query = "update User_tbl set Active = 'False' where id = @id";
                }

                SqlCommand command2 = new SqlCommand(query, connect);
                command2.Parameters.AddWithValue("@id", id);
                command2.ExecuteNonQuery();
                UpdateTable();
                connect.Close();
            }
            else
            {
                MessageBox.Show("Выберите пользователя для изменения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Разблокирует всех заблокированных пользователей
        private void RemoveAllBlocks_Click(object sender, EventArgs e)
        {
            connect.Open();
            string query = "update User_tbl set Active = 'True', Count = 0, date = getdate() where Active = 'False'";
            SqlCommand command = new SqlCommand(query, connect);
            command.ExecuteNonQuery();
            UpdateTable();
            connect.Close();
        }

        // Блокирует пользователей, которые были заблокированы в определённый период времени
        private void BlockOnPeriod_Click(object sender, EventArgs e)
        {
            DateTime date1 = dateTimePicker1.Value;
            DateTime date2 = dateTimePicker2.Value;

            connect.Open();
            string query = "update User_tbl set Active = 'False' where Date between @date1 and @date2";
            SqlCommand command = new SqlCommand(query, connect);
            command.Parameters.AddWithValue("@date1", date1);
            command.Parameters.AddWithValue("@date2", date2);
            command.ExecuteNonQuery();
            UpdateTable();
            connect.Close();
        }

        // Показывает пользователей, заблокированных сегодня
        private void TodayGates_Click(object sender, EventArgs e)
        {
            connect.Open();
            string query = "select * from User_tbl where convert(date, date) = convert(date, getdate())";
            SqlCommand command = new SqlCommand(query, connect);
            UpdateTable(query);
            connect.Close();
        }

        private void user_tblDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

using System;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace WorkDB_Epimahov
{
    public partial class Authorization_frm : Form
    {
        int id;
        SqlConnection connect = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SecurityDB_Epimakhov;Integrated Security=True;");
        public Authorization_frm()
        {
            InitializeComponent();
        }

        private void Input_btn_Click(object sender, EventArgs e)
        {
            string login = Log_txt.Text;
            string password = PassTxt.Text;
            try
            {
                CheckEmptyEntries(login, password);
                Gate(login, password);
            }
            catch (Exception ex) 
            { 
                connect.Close();
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Gate(string login, string password)
        {
            connect.Open();

          
            string query = "select id " +
                "from User_tbl " +
                $"where login = '{login}' and  password = @password";
           
            SqlCommand command = new SqlCommand(query, connect);
           
            command.Parameters.AddWithValue("@password", password);
            if (command.ExecuteScalar() == null)
            {
               
                string query6 = "select id " +
                    "from dbo.User_tbl " +
                    $"where Login = '{login}'";
                SqlCommand command6 = new SqlCommand(query6, connect);
                if (command6.ExecuteScalar() != null)
                { 
                  
                    id = (int)command6.ExecuteScalar();
                  
                    string query3 = "update User_tbl " +
                            "set Count = (Count + 1) " +
                            $"where ID = {id}";
                    SqlCommand command3 = new SqlCommand(query3, connect);
                    command3.ExecuteNonQuery();
                   
                    string query4 = "select Count " +
                        "from User_tbl " +
                        $"where ID = {id}";
                    SqlCommand command4 = new SqlCommand(query4, connect);
                   
                    if ((int)command4.ExecuteScalar() == 3)
                    {
                        
                        string query5 = "update User_tbl " +
                            "set Active = 'False' " +
                            $"where ID = {id}";
                        SqlCommand command5 = new SqlCommand(query5, connect);
                        command5.ExecuteNonQuery();
                        connect.Close();
                        throw new Exception("Вы заблокированы. Обратитесь к администратору");
                    }
                }
                connect.Close();
                throw new Exception("Неправильный логин или пароль");
            }
           
            id = (int)command.ExecuteScalar();
            string query1 = "select Active " +
                "from User_tbl " +
                $"where ID = {id}";
            SqlCommand command1 = new SqlCommand(query1, connect);
           
            if (!(bool)command1.ExecuteScalar())
            {
                connect.Close();
                throw new Exception("Вы заблокированы. Обратитесь к администратору");
            }
           
            string query2 = "select role " +
                "from dbo.User_tbl " +
                "where ID = @id";
            SqlCommand command2 = new SqlCommand(query2, connect);
            command2.Parameters.AddWithValue("@id", id);
            string role = (string)command2.ExecuteScalar();

            string query7 = "update User_tbl " +
                "set date = getdate() " +
                "where ID = @id";
            SqlCommand command7 = new SqlCommand(query7, connect);
            command7.Parameters.AddWithValue("@id", id);
            command7.ExecuteNonQuery();
            connect.Close();
                CheckDate(id);
                    if (role.ToString() == "Admin")
                    {
                        Admin_frm admin = new Admin_frm();
                        admin.ShowDialog();
                    }
                    else
                    {
                        Root_frm root = new Root_frm();
                        root.ShowDialog();
                    }
            
            
        }
        private void Reg(string login, string password, string confirm)
        {
            connect.Open();
            string query1 = "select count(*) " +
                "from User_tbl " +
                "where Login = @login";
            SqlCommand command = new SqlCommand(query1, connect);
            command.Parameters.AddWithValue("@login", login);
            int count = (int)command.ExecuteScalar();
            if (count > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (password != confirm)
                    MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    string query2 = "INSERT INTO dbo.User_tbl(login, password, Count, date, active, role) VALUES(@login, @password ,0 ,getdate() ,'True', 'User')";
                    SqlCommand command2 = new SqlCommand(query2, connect);
                    command2.Parameters.AddWithValue("@login", login);
                    command2.Parameters.AddWithValue("@password", password);
                    if (command2.ExecuteNonQuery() > 0)
                        MessageBox.Show("Добавлен");
                }
            }
            connect.Close();
        }
        private void CheckEmptyEntries(string login, string password)
        {
            if (login == "")
                throw new Exception("Поле логин должно быть заполнено");
            if (password == "")
                throw new Exception("Поле пароль должно быть заполнено");
        }
        private void CheckEmptyEntries(string login, string password, string confirm)
        {
            CheckEmptyEntries(login, password);
            if (confirm == "")
                throw new Exception("Поле подтверждение должно быть заполнено");
        }
        private void reg_btn_Click(object sender, EventArgs e)
        {
            string login = Login.Text;
            string password = Pass.Text;
            string confirm = PassConfirm.Text;
            try
            {
                CheckEmptyEntries(login, password, confirm);
                Reg(login, password, confirm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CheckDate(int id)
        {
            connect.Open();
            string query1 = "select date " +
                "from User_tbl " +
                "where ID = @id";
            SqlCommand command1 = new SqlCommand(query1, connect);
            command1.Parameters.AddWithValue("@id", id);
            DateTime date = (DateTime)command1.ExecuteScalar();
            TimeSpan dif = DateTime.Now - date;
            if (dif.Days > 30)
            {
                string query2 = "update User_tbl " +
                    "set Active = 'False' " +
                    "where ID = @id";
                SqlCommand command2 = new SqlCommand(query2, connect);
                command2.Parameters.AddWithValue("@id", id);
                command2.ExecuteNonQuery();
                connect.Close();
                throw new Exception("Вы не заходили более месяца и были заблокированы. Обратитесь к администратору системы");
            }
            else if (dif.Days > 14)
            {
                UpdatePass updatePass = new UpdatePass(id);
                updatePass.ShowDialog();
            }
            connect.Close();
        }

        private void Authorization_frm_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            comboBox1.Items.Add("пользователь");
            comboBox1.Items.Add("бухгалтерия");

            comboBox1.SelectedIndex = 0;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            label4.Visible = true;
            textname.Visible = true;
            label3.Visible = false;
            button1.Visible = false;
            button2.Visible = true;
            label5.Visible = true;
            comboBox1.Visible = true;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            label4.Visible = false;
            textname.Visible = false;
            label3.Visible = true;
            button1.Visible = true;
            button2.Visible = false;
            label5.Visible = false;
            comboBox1.Visible = false;

        }
        public class User
        {
            public string Byh { get; set; }
            public string Name { get; set;}
            public string Login {get; set;}
            public string Password {get; set;}
        }
        public static class UserStore
        {
            private const string FileName = "users.json";
            private static List<User> _users;

            public static List<User> Users
            {
                get
                {
                    if (_users == null)
                        Load();
                    return _users;
                }
            }

            public static void Load()
            {
                try
                {
                    if (File.Exists(FileName))
                    {
                        string json = File.ReadAllText(FileName);
                        _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                    }
                    else
                    {
                        _users = new List<User>();
                    }
                }
                catch
                {
                    _users = new List<User>();
                }
            }
            public static void Save()
            {
                string json = JsonSerializer.Serialize(Users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FileName, json);
            }

            public static bool UserExists(string login)
            {
                return Users.Exists(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            }

            public static void AddUser(User user)
            {
                Users.Add(user);
                Save();
            }

            public static User GetUserByLogin(string login)
            {
                return Users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            }
        }

        private void buttonRegistr(object sender, EventArgs e)
        {
            string byhid = comboBox1.SelectedIndex.ToString();
            string name = textname.Text.Trim();
            string login = textLogin.Text.Trim();
            string password = textPassword.Text;
            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(name))
            {
                Mess.Text = "Все поля обязательны для заполнения.";
                return;
            }
            // Минимальная длина пароля 6
            if (password.Length < 6)
            {
                Mess.Text = "Пароль должен содержать не менее 6 символов.";
                return;
            }
            if (UserStore.UserExists(login))
            {
                Mess.Text = "Пользователь с таким логином уже существует.";
                return;
            }
            User newUser = new User
            {
                Byh = byhid,
                Name = name,
                Login = login,
                Password = password 
            };
            UserStore.AddUser(newUser);
            MessageBox.Show("Регистрация прошла успешно", "Успех",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
            textPassword.Text = "";
            label5_Click(sender, e);
        }

        private void buttonIn(object sender, EventArgs e)
        {
            string login = textLogin.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                Mess.Text = "Введите логин и пароль.";
                return;
            }
            User user = UserStore.GetUserByLogin(login);
            if (user == null)
            {
                Mess.Text = "Пользователь с таким логином не найден.";
                return;
            }
            
            if (user.Password != password)
            {
                Mess.Text = "Неверный пароль.";
                return;

            }
            else
            {
                Form1.byh = user.Byh;
                Form1.Username = user.Name;
                Form1.Userlogin = user.Login;
                Form1 form = new Form1();
                this.Hide();
                form.ShowDialog();
                this.Close();
                MessageBox.Show($"Добро пожаловать, {user.Login}!", "Успешный вход",
                MessageBoxButtons.OK, MessageBoxIcon.Information);   
                this.DialogResult = DialogResult.OK;



            }
            }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void textPassword_TextChanged(object sender, EventArgs e)
        {

        }


    }
}

// Подключение библиотеки Newtonsoft.Json для работы с JSON
using Newtonsoft.Json;

// Подключение стандартных библиотек C#
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

// Подключение статических полей из Form2
using static WindowsFormsApp2.Form2;

namespace WindowsFormsApp2
{
    // Главная форма приложения
    public partial class Form1 : Form
    {

        // Имя текущего пользователя
        public static string Username;

        // Логин текущего пользователя
        public static string Userlogin;

        // Роль пользователя
        // "0" = пользователь
        // "1" = бухгалтерия
        public static string byh;

        // Список всех заявок
        private List<Zapros> items = new List<Zapros>();

        // Путь к JSON файлу
        private string filePath = "zapros.json";

        // Переменная для режима редактирования
        private Zapros editItem = null;
        // Переменная для выбора даты
        private DateTime? selectedDate = null;
        // Конструктор формы
        public Form1()
        {
            // Инициализация компонентов формы
            InitializeComponent();

            // Добавляем варианты запросов
            comboBox1.Items.Add("2-НДФЛ");
            comboBox1.Items.Add("О месте работы ");
            comboBox1.Items.Add("О стаже");
            comboBox1.Items.Add("О среднем заработке");
            comboBox1.Items.Add("Справка произвольного типа");

            // Выбираем первый элемент
            comboBox1.SelectedIndex = 0;

            // Загружаем данные
            LoadData();
        }

        // Класс заявки
        public class Zapros
        {
            internal string responsetime;

            // Имя пользователя
            public string Name { get; set; }

            // Логин пользователя
            public string login { get; set; }

            // Имя бухгалтера
            public string NameBuh { get; set; }

            // Тип запроса
            public string Zap { get; set; }

            // Количество
            public string Quantity { get; set; }

            // Комментарий
            public string Comment { get; set; }

            // Время создания заявки
            public string Time { get; set; }

            // Путь к прикрепленному файлу
            public string file { get; set; }

            // Статус заявки
            // 0 - непрочитано
            // 1 - прочитано
            // 2 - готово
            public string status { get; set; }
        }

        // Кнопка выхода
        private void buttonOpenForm(object sender, EventArgs e)
        {
            // Создаем форму авторизации
            Form2 form = new Form2();

            // Скрываем текущую форму
            this.Hide();

            // Показываем форму авторизации
            form.ShowDialog();

            // Закрываем текущую форму
            this.Close();
        }

        // Событие загрузки формы
        private void Form1_Load(object sender, EventArgs e)
        {
            // Показываем логин пользователя
            label1.Text = Userlogin;
            quantityBox.KeyPress += quantityBox_KeyPress;
            // Если вошел бухгалтер
            if (byh == "1")
            {
                // Скрываем элементы создания заявки
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = false;

                comboBox1.Visible = false;
                quantityBox.Visible = false;
                textBoxComment.Visible = false;

                button1.Visible = false;
            }
        }

        // Кнопка создания заявки
        public void button1_Click(object sender, EventArgs e)
        {
                 // Проверка на одинаковый запрос
            bool exists = items.Any(x =>
            x.login == Userlogin &&
            x.Zap == comboBox1.SelectedItem?.ToString());

            if (exists)
            {
                MessageBox.Show(
                    "Вы уже отправили такой запрос");

                return;
            }
            // Проверяем режим редактирования
            if (editItem != null)
            {
                // Изменяем комментарий
                editItem.Comment = textBoxComment.Text;

                // Изменяем тип запроса
                editItem.Zap = comboBox1.SelectedItem?.ToString();

                // Сохраняем данные
                SaveData();

                // Перерисовываем список
                DrawItems();

                // Очищаем поле комментария
                textBoxComment.Clear();

                // Сбрасываем режим редактирования
                editItem = null;

                // Возвращаем текст кнопки
                button1.Text = "Сохранить";

                return;
            }

            // Создаем новую заявку
            Zapros item = new Zapros()
            {
                // Логин пользователя
                login = Userlogin,

                // Имя пользователя
                Name = Username,

                // Статус заявки
                status = "0",

                // Тип заявки
                Zap = comboBox1.SelectedItem?.ToString(),

                // Количество
                Quantity = quantityBox.Text,

                // Комментарий
                Comment = textBoxComment.Text,

                // Время создания
                Time = DateTime.Now.ToString("dd.MM.yyyy"),
            };

            // Добавляем заявку в начало списка
            items.Insert(0, item);

            // Сохраняем данные
            SaveData();

            // Обновляем интерфейс
            DrawItems();

            // Очищаем поля
            textBoxComment.Clear();
            quantityBox.Clear();
        }
        private void quantityBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Проверка чтобы в количество экземпляров вставлялиь только цыфры
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
        // Метод отрисовки заявок
        private void DrawItems()
        {
            // Очищаем panel2
            panel2.Controls.Clear();

            // Отступ сверху
            int top = 10;

            // Перебираем все заявки
            foreach (var item in items)
            {
                // Проверяем права доступа
                if (item.Name == Username || byh == "1")
                {
  

                    // Создаем карточку заявки
                    Panel card = new Panel();

                    // Настройки панели
                    card.Width = panel2.Width - 30;
                    card.Height = 120;
                    card.Left = 10;
                    card.Top = top;

                    // Рамка панели
                    card.BorderStyle = BorderStyle.FixedSingle;

                    // Цвет фона
                    card.BackColor = Color.WhiteSmoke;

                    // Метка статуса
                    Label status = new Label();

                    // Проверяем статус заявки
                    if (item.status == "1")
                    {
                        status.Text = "Прочитано";
                        status.ForeColor = Color.Black;
                    }
                    else if (item.status == "2")
                    {
                        status.Text = "Готово";
                        status.ForeColor = Color.Green;
                    }
                    else
                    {
                        status.Text = "Непрочитано";
                        status.ForeColor = Color.DarkGray;
                    }

                    // Позиция статуса
                    status.Left = 115;
                    status.Top = 10;
                    status.AutoSize = true;

                    // Время заявки
                    Label time = new Label();

                    time.Text = item.Time;
                    time.Left = 10;
                    time.Top = 10;
                    time.AutoSize = true;

                    // Имя пользователя
                    Label fio = new Label();

                    fio.Text = item.Name;
                    fio.Left = 10;
                    fio.Top = 30;
                    fio.AutoSize = true;

                    // Вид запроса
                    Label comment = new Label();

                    comment.Text = item.Zap;
                    comment.Left = 10;
                    comment.Top = 50;
                    comment.AutoSize = true;

                    // Кнопка открытия
                    Button openButton = new Button();

                    openButton.Text = "Открыть";
                    openButton.Width = 110;
                    openButton.Height = 30;
                    openButton.Left = card.Width - 210;
                    openButton.Top = 80;

                    // Кнопка удаления
                    Button deleteButton = new Button();

                    deleteButton.Text = "Удалить";
                    deleteButton.Width = 80;
                    deleteButton.Height = 30;
                    deleteButton.Left = card.Width - 100;
                    deleteButton.Top = 80;

                    // Сохраняем текущую заявку
                    Zapros currentItem = item;

                    // Событие удаления заявки
                    deleteButton.Click += (s, e) =>
                    {
                        // Удаляем заявку
                        items.Remove(currentItem);

                        // Сохраняем изменения
                        SaveData();

                        // Обновляем интерфейс
                        DrawItems();
                    };

                    // Событие открытия заявки
                    openButton.Click += (s, e) =>
                    {
                    // Очищаем panel3
                    panel3.Controls.Clear();

                    // Показываем panel3
                    panel3.Visible = true;

                    // Если заявку открыл бухгалтер
                    if (byh == "1")
                    {
                        // Сохраняем имя бухгалтера
                        item.NameBuh = Username;

                        // Сохраняем время просмотра
                        item.responsetime =DateTime.Now.ToString("dd.MM.yyyy");

                        // Меняем статус
                        item.status = "1";

                        // Сохраняем данные
                        SaveData();

                        // Обновляем интерфейс
                        DrawItems();
                    }

                    // Кнопка назад
                    Button backButton = new Button();

                    backButton.Text = "<-";
                    backButton.Width = 40;
                    backButton.Height = 40;
                    backButton.Left = 20;
                    backButton.Top = 20;

                    // Закрытие panel3
                    backButton.Click += (q, w) =>
                    {
                        panel3.Visible = false;
                    };

                    // Время заявки
                    Label time3 = new Label();
                    time3.Text = item.Time;
                    time3.Left = 20;
                    time3.Top = 80;
                    time3.Font =
                        new Font(time3.Font.FontFamily, 12);

                    time3.AutoSize = true;

                    // Заголовок ФИО
                    Label labelname3 = new Label();
                    labelname3.Text = "ФИО пользователя";
                    labelname3.Left = 20;
                    labelname3.Top = 120;
                    labelname3.Font =
                        new Font(labelname3.Font.FontFamily, 12);

                    labelname3.AutoSize = true;

                    // Имя пользователя
                    Label name3 = new Label();
                    name3.Text = item.Name;
                    name3.Left = 20;
                    name3.Top = 150;

                    name3.Font =
                        new Font(name3.Font.FontFamily, 16);

                    name3.AutoSize = true;

                    // Заголовок типа справки
                    Label labelzap3 = new Label();

                    labelzap3.Text = "Вид справки";
                    labelzap3.Left = 20;
                    labelzap3.Top = 190;

                    labelzap3.Font =
                        new Font(labelzap3.Font.FontFamily, 12);

                    labelzap3.AutoSize = true;

                    // Тип справки
                    Label zap3 = new Label();

                    zap3.Text = item.Zap;
                    zap3.Left = 20;
                    zap3.Top = 220;

                    zap3.Font =
                        new Font(zap3.Font.FontFamily, 16);

                    zap3.AutoSize = true;

                    // Заголовок количества
                    Label labelquantity = new Label();

                    labelquantity.Text = "Количество";
                    labelquantity.Left = 20;
                    labelquantity.Top = 260;

                    labelquantity.Font =
                        new Font(labelquantity.Font.FontFamily, 12);

                    labelquantity.AutoSize = true;

                    // Количество
                    Label quantity = new Label();

                    quantity.Text = item.Quantity;
                    quantity.Left = 20;
                    quantity.Top = 290;

                    quantity.Font =
                        new Font(quantity.Font.FontFamily, 16);

                    quantity.AutoSize = true;

                    // Заголовок комментария
                    Label labelcomment3 = new Label();

                    labelcomment3.Text = "Причина запроса";
                    labelcomment3.Left = 20;
                    labelcomment3.Top = 330;

                    labelcomment3.Font =
                        new Font(labelcomment3.Font.FontFamily, 12);

                    labelcomment3.AutoSize = true;

                    // Комментарий
                    Label comment3 = new Label();

                    comment3.Text = item.Comment;
                    comment3.Left = 20;
                    comment3.Top = 360;

                    comment3.Font =
                        new Font(comment3.Font.FontFamily, 16);

                    comment3.AutoSize = true;

                    // Заголовок времени просмотра
                    Label labelresponsetime3 = new Label();

                    labelresponsetime3.Text =
                        "Время последнего просмотра";

                    labelresponsetime3.Left = 20;
                    labelresponsetime3.Top = 400;

                    labelresponsetime3.Font =
                        new Font(labelresponsetime3.Font.FontFamily, 12);

                    labelresponsetime3.AutoSize = true;

                    // Время просмотра
                    Label responsetime3 = new Label();

                    responsetime3.Text = item.responsetime;
                    responsetime3.Left = 20;
                    responsetime3.Top = 430;

                    responsetime3.Font =
                        new Font(responsetime3.Font.FontFamily, 16);

                    responsetime3.AutoSize = true;

                    // Заголовок бухгалтера
                    Label labelbyhname3 = new Label();

                    labelbyhname3.Text = "ФИО бухгалтера";
                    labelbyhname3.Left = 20;
                    labelbyhname3.Top = 470;

                    labelbyhname3.Font =
                        new Font(labelbyhname3.Font.FontFamily, 12 );

                    labelbyhname3.AutoSize = true;

                    // Имя бухгалтера
                    Label byhname3 = new Label();

                    byhname3.Text = item.NameBuh;
                    byhname3.Left = 20;
                    byhname3.Top = 500;

                    byhname3.Font =
                        new Font(byhname3.Font.FontFamily, 16);

                    byhname3.AutoSize = true;
                        // Кнопка прикрепления файла
                        Button attachButton = new Button();

                        // Текст кнопки
                        attachButton.Text = "Прикрепить файл";

                        // Размер кнопки
                        attachButton.Width = 150;
                        attachButton.Height = 30;

                        // Позиция кнопки
                        attachButton.Left = 20;
                        attachButton.Top = 550;

                        // Кнопка открытия файла
                        Button openFileButton = new Button();

                        // Текст кнопки
                        openFileButton.Text = "Открыть файл";

                        // Размер кнопки
                        openFileButton.Width = 150;
                        openFileButton.Height = 30;

                        // Позиция кнопки
                        openFileButton.Left = 200;
                        openFileButton.Top = 550;

                        // Кнопка завершения заявки
                        Button complete = new Button();

                        // Текст кнопки
                        complete.Text = "Справка готова";

                        // Размер кнопки
                        complete.Width = 150;
                        complete.Height = 30;

                        // Позиция кнопки
                        complete.Left = 380;
                        complete.Top = 550;

                        // Событие завершения заявки
                        complete.Click += (a, b) =>
                        {
                            // Меняем статус заявки
                            item.status = "2";

                            // Сохраняем изменения
                            SaveData();

                            // Обновляем интерфейс
                            DrawItems();

                            // Закрываем panel3
                            panel3.Visible = false;

                            // Сообщение об успешном обновлении
                            MessageBox.Show("Статус обновлен");
                        };

                        // Событие прикрепления файла
                        attachButton.Click += (a, b) =>
                        {
                            // Создаем окно выбора файла
                            OpenFileDialog dialog =
                                new OpenFileDialog();

                            // Заголовок окна
                            dialog.Title = "Выберите файл";

                            // Если файл выбран
                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                // Папка для хранения файлов
                                string folder = "Files";

                                // Проверяем существование папки
                                if (!Directory.Exists(folder))
                                {
                                    // Создаем папку
                                    Directory.CreateDirectory(folder);
                                }

                                // Получаем имя файла
                                string fileName =
                                    Path.GetFileName(dialog.FileName);

                                // Новый путь файла
                                string newPath =
                                    Path.Combine(folder, fileName);

                                // Копируем файл
                                File.Copy(dialog.FileName, newPath, true);

                                // Сохраняем путь к файлу
                                item.file = newPath;

                                // Сохраняем изменения
                                SaveData();

                                // Сообщение об успешном прикреплении
                                MessageBox.Show("Файл прикреплен");
                            }
                        };

                        // Проверяем наличие файла
                        if (!string.IsNullOrEmpty(item.file))
                        {
                            // Событие открытия файла
                            openFileButton.Click += (a, b) =>
                            {
                                // Проверяем существование файла
                                if (!File.Exists(item.file))
                                {
                                    // Сообщение об ошибке
                                    MessageBox.Show("Файл не найден");

                                    return;
                                }

                                try
                                {
                                    // Открываем файл
                                    System.Diagnostics.Process.Start(
                                        new System.Diagnostics.ProcessStartInfo()
                                        {
                                            FileName = item.file,
                                            UseShellExecute = true
                                        });
                                }
                                catch (Exception ex)
                                {
                                    // Показываем ошибку
                                    MessageBox.Show(ex.Message);
                                }
                            };
                        }

                        // Добавляем кнопку назад
                        panel3.Controls.Add(backButton);

                        // Добавляем время заявки
                        panel3.Controls.Add(time3);

                        // Добавляем заголовок ФИО
                        panel3.Controls.Add(labelname3);

                        // Добавляем имя пользователя
                        panel3.Controls.Add(name3);

                        // Добавляем заголовок типа справки
                        panel3.Controls.Add(labelzap3);

                        // Добавляем тип справки
                        panel3.Controls.Add(zap3);

                        // Добавляем заголовок количества
                        panel3.Controls.Add(labelquantity);

                        // Добавляем количество
                        panel3.Controls.Add(quantity);

                        // Добавляем заголовок комментария
                        panel3.Controls.Add(labelcomment3);

                        // Добавляем комментарий
                        panel3.Controls.Add(comment3);

                        // Если заявку уже открывали
                        if (item.status != "0")
                        {
                            // Добавляем заголовок времени просмотра
                            panel3.Controls.Add(labelresponsetime3);

                            // Добавляем время просмотра
                            panel3.Controls.Add(responsetime3);

                            // Добавляем заголовок бухгалтера
                            panel3.Controls.Add(labelbyhname3);

                            // Добавляем имя бухгалтера
                            panel3.Controls.Add(byhname3);
                        }

                        // Если вошел бухгалтер
                        if (byh == "1")
                        {
                            // Добавляем кнопку завершения
                            panel3.Controls.Add(complete);

                            // Добавляем кнопку прикрепления файла
                            panel3.Controls.Add(attachButton);
                        }

                        // Если файл существует
                        if (!string.IsNullOrEmpty(item.file))
                        {
                            // Добавляем кнопку открытия файла
                            panel3.Controls.Add(openFileButton);
                        }
                    };

                    // Добавляем время заявки
                    card.Controls.Add(time);

                    // Добавляем имя пользователя
                    card.Controls.Add(fio);

                    // Добавляем статус
                    card.Controls.Add(status);

                    // Добавляем тип заявки
                    card.Controls.Add(comment);

                    // Добавляем кнопку открытия
                    card.Controls.Add(openButton);

                    // Если вошел обычный пользователь
                    if (byh != "1")
                    {
                        // Добавляем кнопку удаления
                        card.Controls.Add(deleteButton);
                    }

                    // Добавляем карточку в panel2
                    panel2.Controls.Add(card);

                    // Увеличиваем отступ
                    top += 130;
                }
            }
        }

        // Метод сохранения данных
        private void SaveData()
        {
            // Преобразуем список заявок в JSON
            string json =
                JsonConvert.SerializeObject(items, Formatting.Indented);

            // Сохраняем JSON в файл
            File.WriteAllText(filePath, json);
        }

        // Метод загрузки данных
        private void LoadData()
        {
            // Проверяем существование файла
            if (File.Exists(filePath))
            {
                // Читаем JSON из файла
                string json = File.ReadAllText(filePath);

                // Преобразуем JSON в список объектов
                items =
                    JsonConvert.DeserializeObject<List<Zapros>>(json);

                // Если список пустv
                if (items == null)
                {
                    // Создаем новый список
                    items = new List<Zapros>();
                }
            }
            // Отрисовываем заявки
            DrawItems();
        }

    }
}
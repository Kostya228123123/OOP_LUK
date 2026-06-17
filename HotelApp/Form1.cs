using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace HotelApp
{
    public partial class Form1 : Form
    {
        private Hotel hotel;
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
            hotel = new Hotel(20);
            LoadRooms();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "Програма «Готель» - Лук'янов К.С.";
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(800, 550);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 245);

            // MenuStrip
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Зберегти", null, mnuSave_Click);
            fileMenu.DropDownItems.Add("Відкрити", null, mnuOpen_Click);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Вихід", null, (s,e) => Close());
            menu.Items.Add(fileMenu);

            // View Menu
            ToolStripMenuItem viewMenu = new ToolStripMenuItem("Вид");
            viewMenu.DropDownItems.Add("Всі номери", null, (s, e) => LoadRooms("Всі"));
            viewMenu.DropDownItems.Add("Перегляд вільних номерів", null, (s, e) => LoadRooms("Вільні"));
            viewMenu.DropDownItems.Add("Перегляд зайнятих номерів", null, (s, e) => LoadRooms("Зайняті"));
            menu.Items.Add(viewMenu);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);

            // Title
            Label lblTitle = new Label
            {
                Text = "Система управління готелем",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 30),
                AutoSize = true,
                ForeColor = Color.DarkBlue
            };

            // Filter ComboBox
            Label lblFilter = new Label { Text = "Фільтр:", Location = new Point(20, 80), AutoSize = true };
            ComboBox cmbFilter = new ComboBox { Name = "cmbFilter", Location = new Point(80, 78), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilter.Items.AddRange(new string[] { "Всі", "Стандарт", "Напівлюкс", "Люкс", "Вільні", "Зайняті" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;

            // DataGridView
            DataGridView dgv = new DataGridView
            {
                Name = "dataGridViewRooms",
                Location = new Point(20, 120),
                Size = new Size(940, 380),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                GridColor = Color.LightGray
            };

            dgv.Columns.Add("RoomNumber", "Номер");
            dgv.Columns.Add("RoomType", "Тип");
            dgv.Columns.Add("Price", "Ціна за ніч");
            dgv.Columns.Add("Status", "Статус");
            dgv.Columns.Add("Guest", "Гість");

            // Controls for CheckIn
            Button btnCheckIn = new Button { Text = "Заселити", Location = new Point(20, 520), Size = new Size(120, 40), BackColor = Color.LimeGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnCheckIn.Click += btnCheckIn_Click;

            Button btnCheckOut = new Button { Text = "Виселити", Location = new Point(160, 520), Size = new Size(120, 40), BackColor = Color.Red, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnCheckOut.Click += btnCheckOut_Click;

            Button btnRefresh = new Button { Text = "Оновити", Location = new Point(300, 520), Size = new Size(120, 40) };
            btnRefresh.Click += (s, e) => LoadRooms();

            // Statistics
            Label lblStats = new Label { Name = "lblStats", Location = new Point(20, 580), AutoSize = true, Font = new Font("Segoe UI", 10) };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblFilter);
            this.Controls.Add(cmbFilter);
            this.Controls.Add(dgv);
            this.Controls.Add(btnCheckIn);
            this.Controls.Add(btnCheckOut);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lblStats);

            this.ResumeLayout(false);
        }

        private void LoadRooms(string filter = "Всі")
        {
            var dgv = (DataGridView)this.Controls["dataGridViewRooms"];
            dgv.Rows.Clear();

            List<Room> rooms;

            if (filter == "Вільні")
            {
                rooms = hotel.GetFreeRooms();
            }
            else if (filter == "Зайняті")
            {
                rooms = hotel.GetOccupiedRooms();
            }
            else
            {
                rooms = hotel.GetRoomsByType(filter);
            }

            foreach (var room in rooms)
            {
                string status = room.IsOccupied ? "Зайнятий" : "Вільний";
                string guest = room.CurrentGuest?.FullName ?? "-";
                dgv.Rows.Add(room.RoomNumber, room.RoomType, room.PricePerNight, status, guest);
            }

            UpdateStats();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cmb = (ComboBox)sender;
            LoadRooms(cmb.SelectedItem.ToString());
        }

        private void UpdateStats()
        {
            var lblStats = (Label)this.Controls["lblStats"];
            int total = hotel.GetAllRooms().Count;
            int occupied = hotel.GetOccupiedRooms().Count;
            int free = total - occupied;
            lblStats.Text = $"Всього номерів: {total} | Зайнято: {occupied} | Вільних: {free}";
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            CheckInForm form = new CheckInForm(hotel);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadRooms();
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            var dgv = (DataGridView)this.Controls["dataGridViewRooms"];
            if (dgv.CurrentRow != null)
            {
                int roomNum = Convert.ToInt32(dgv.CurrentRow.Cells[0].Value);
                var room = hotel.GetAllRooms().Find(r => r.RoomNumber == roomNum);
                if (room != null && room.IsOccupied)
                {
                    room.CheckOut();
                    MessageBox.Show($"Номер {roomNum} звільнено!", "Успішно");
                    LoadRooms();
                }
            }
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog { Filter = "JSON файли|*.json" };
            if (save.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = save.FileName;
                var data = hotel.GetAllRooms().Select(r => new { r.RoomNumber, r.RoomType, r.PricePerNight, r.IsOccupied, Guest = r.CurrentGuest?.FullName }).ToList();
                File.WriteAllText(currentFilePath, System.Text.Json.JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
                MessageBox.Show("Збережено!", "Успішно");
            }
        }

        private void mnuOpen_Click(object sender, EventArgs e)
        {
            // Simplified for now
            MessageBox.Show("Функція відкриття в розробці.", "Інформація");
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace HotelApp
{
    public partial class CheckInForm : Form
    {
        private Hotel hotel;

        public CheckInForm(Hotel h)
        {
            hotel = h;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Заселення гостя";
            this.Size = new Size(450, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblRoom = new Label { Text = "Номер:", Location = new Point(20, 30), AutoSize = true };
            ComboBox cmbRooms = new ComboBox { Name = "cmbRooms", Location = new Point(120, 28), Width = 280 };
            cmbRooms.Items.AddRange(hotel.GetFreeRooms().Select(r => $"{r.RoomNumber} - {r.RoomType} ({r.PricePerNight} грн)").ToArray());

            Label lblName = new Label { Text = "ПІБ гостя:", Location = new Point(20, 80), AutoSize = true };
            TextBox txtName = new TextBox { Location = new Point(120, 78), Width = 280 };

            Label lblPassport = new Label { Text = "Паспорт:", Location = new Point(20, 130), AutoSize = true };
            TextBox txtPassport = new TextBox { Location = new Point(120, 128), Width = 280 };

            Button btnOk = new Button { Text = "Заселити", Location = new Point(120, 200), Size = new Size(120, 40), BackColor = Color.LimeGreen, ForeColor = Color.White };
            btnOk.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введіть ПІБ!", "Помилка");
                    return;
                }
                if (cmbRooms.SelectedIndex == -1)
                {
                    MessageBox.Show("Оберіть номер!", "Помилка");
                    return;
                }

                int roomNum = int.Parse(cmbRooms.SelectedItem.ToString().Split('-')[0].Trim());
                var room = hotel.GetAllRooms().Find(r => r.RoomNumber == roomNum);
                if (room != null)
                {
                    var guest = new Guest(txtName.Text, txtPassport.Text);
                    room.CheckIn(guest);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };

            Button btnCancel = new Button { Text = "Скасувати", Location = new Point(260, 200), Size = new Size(120, 40) };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(lblRoom);
            this.Controls.Add(cmbRooms);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblPassport);
            this.Controls.Add(txtPassport);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }
    }
}
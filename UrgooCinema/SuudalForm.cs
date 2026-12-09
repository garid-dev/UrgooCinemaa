using System;
using System.Text.Json;
using System.Windows.Forms;

namespace UrgooCinema
{
    public partial class SuudalForm : Form
    {
        int tasalbarUne = 15000;   // нэг тасалбарын үнэ
        int songosonToo = 0;       // сонгосон суудлын тоо
        string kinoNer;
        string salbarNer;
        string tanhimNer;
        string tsagNer;

        public SuudalForm(string kinoNer, string salbar, string tanhim, string tsag, Image delgets)
        {
            InitializeComponent();

            this.kinoNer = kinoNer;
            this.salbarNer = salbar;
            this.tanhimNer = tanhim;
            this.tsagNer = tsag;

            lblZam.Text = kinoNer + "   ›   Суудал сонгох";
            lblSalbar.Text = salbar;
            lblTanhim.Text = tanhim.ToUpper();
            lblTanhim2.Text = tanhim;
            lblTsag.Text = tsag;
            picDelgets.Image = delgets;
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Suudal_Click(object sender, EventArgs e)
        {
            Button suudal = (Button)sender;

            if (suudal.BackColor == Color.White)            // сул суудал -> сонгоно
            {
                suudal.BackColor = Color.DodgerBlue;
                suudal.ForeColor = Color.White;
                lstSongoson.Items.Add(suudal.Tag);
                songosonToo++;
            }
            else if (suudal.BackColor == Color.DodgerBlue)  // сонгосон -> болиулна
            {
                suudal.BackColor = Color.White;
                suudal.ForeColor = Color.Black;
                lstSongoson.Items.Remove(suudal.Tag);
                songosonToo--;
            }

            lblHooson.Visible = (songosonToo == 0);
            lblToo.Text = "Тасалбарын тоо: " + songosonToo;
            lblNiit.Text = "Нийт дүн: " + (songosonToo * tasalbarUne).ToString("N0") + "₮";
        }

        private void btnTolboh_Click(object sender, EventArgs e)
        {
            if (songosonToo == 0)
            {
                MessageBox.Show("Эхлээд суудлаа сонгоно уу!", "Анхааруулга");
                return;
            }

            // Сонгосон суудлуудыг JSON хэлбэрээр бэлтгэнэ
            string[] seats = new string[lstSongoson.Items.Count];
            for (int i = 0; i < lstSongoson.Items.Count; i++)
            {
                seats[i] = lstSongoson.Items[i].ToString();
            }
            string seatsJson = JsonSerializer.Serialize(seats);

            decimal totalAmount = songosonToo * tasalbarUne;

            // Хэрэглэгч нэвтэрсэн бол баазруу хадгалах
            if (CurrentUser.IsLoggedIn)
            {
                bool saved = DatabaseHelper.SaveOrder(
                    CurrentUser.User.UserId,
                    kinoNer,
                    salbarNer,
                    tanhimNer,
                    tsagNer,
                    seatsJson,
                    songosonToo,
                    totalAmount
                );

                if (saved)
                {
                    MessageBox.Show("Захиалга амжилттай хадгалагдлаа!\n\n" +
                                    "Кино: " + kinoNer + "\n" +
                                    lblSalbar.Text + ", " + lblTanhim2.Text + "\n" +
                                    "Цаг: " + lblTsag.Text + "\n" +
                                    "Тасалбар: " + songosonToo + " ширхэг\n" +
                                    "Нийт: " + totalAmount.ToString("N0") + "₮\n\n" +
                                    "Захиалга таны профайлд хадгалагдлаа.",
                                    "Urgoo Cinemas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Захиалга хадгалах үед алдаа гарлаа.", "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Захиалга амжилттай!\n\n" +
                                "Кино: " + kinoNer + "\n" +
                                lblSalbar.Text + ", " + lblTanhim2.Text + "\n" +
                                "Цаг: " + lblTsag.Text + "\n" +
                                "Тасалбар: " + songosonToo + " ширхэг\n" +
                                "Нийт: " + totalAmount.ToString("N0") + "₮\n\n" +
                                "Нэвтрэхээр захиалгаа хадгалах боломжтой.",
                                "Urgoo Cinemas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Close();
        }
    }
}
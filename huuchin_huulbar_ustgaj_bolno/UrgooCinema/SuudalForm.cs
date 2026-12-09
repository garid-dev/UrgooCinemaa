namespace UrgooCinema
{
    // Суудал сонгох хуудас
    //   Цагаан  = сул суудал
    //   Цэнхэр  = миний сонгосон суудал
    //   Саарал  = захиалагдсан суудал (дарахад юу ч болохгүй)
    public partial class SuudalForm : Form
    {
        int tasalbarUne = 15000;   // нэг тасалбарын үнэ
        int songosonToo = 0;       // сонгосон суудлын тоо
        string kinoNer;

        public SuudalForm(string kinoNer, string salbar, string tanhim, string tsag, Image delgets)
        {
            InitializeComponent();

            this.kinoNer = kinoNer;
            lblZam.Text = kinoNer + "   ›   Суудал сонгох";
            lblSalbar.Text = salbar;
            lblTanhim.Text = tanhim.ToUpper();
            lblTanhim2.Text = tanhim;
            lblTsag.Text = tsag;
            picDelgets.Image = delgets;
        }

        // Лого дээр дарахад буцна
        private void picLogo_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Бүх суудлын товч энэ нэг функцийг ашиглана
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

            MessageBox.Show("Захиалга амжилттай!\n\n" +
                            "Кино: " + kinoNer + "\n" +
                            lblSalbar.Text + ", " + lblTanhim2.Text + "\n" +
                            "Цаг: " + lblTsag.Text + "\n" +
                            "Тасалбар: " + songosonToo + " ширхэг\n" +
                            "Нийт: " + (songosonToo * tasalbarUne).ToString("N0") + "₮",
                            "Urgoo Cinemas");
            Close();
        }
    }
}

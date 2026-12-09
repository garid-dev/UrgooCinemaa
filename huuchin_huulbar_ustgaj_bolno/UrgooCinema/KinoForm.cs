namespace UrgooCinema
{
    // Киноны дэлгэрэнгүй хуудас: баннер, мэдээлэл, цагийн хуваарь
    public partial class KinoForm : Form
    {
        string kinoNer;   // киноны нэр
        Image banner;     // киноны том зураг

        public KinoForm(string ner, string hugatsaa, string neelt, string nas, string turul, string tailbar, Image banner, Image garchig)
        {
            InitializeComponent();

            kinoNer = ner;
            this.banner = banner;

            Text = ner + " - Urgoo Cinemas";
            pnlBanner.BackgroundImage = banner;
            picGarchig.Image = garchig;
            lblHugatsaa.Text = hugatsaa;
            lblNeelt.Text = neelt;
            lblNas.Text = nas;
            lblTurul.Text = turul;
            lblTailbar.Text = tailbar;

            // Насны ангиллын тайлбар
            if (nas == "G")
                lblNasTailbar.Text = "Бүх насныханд зориулагдсан";
            else if (nas == "PG")
                lblNasTailbar.Text = "Эцэг эхийн зөвшөөрөлтэйгээр үзэхийг зөвлөнө";
            else if (nas == "PG13")
                lblNasTailbar.Text = "13-с дээш насныханд, 13-с доош бол эцэг эхийн хяналттайгаар";
            else
                lblNasTailbar.Text = "Хязгаарлагдмал — зөвхөн насанд хүрэгчдэд";
        }

        // Лого дээр дарахад нүүр хуудас руу буцна
        private void picLogo_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnTrailer_Click(object sender, EventArgs e)
        {
            MessageBox.Show(kinoNer + " киноны трэйлер", "Трэйлер");
        }

        // ---------------- Өдөр сонгох ----------------

        private void btnOnoodor_Click(object sender, EventArgs e)
        {
            btnOnoodor.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnOnoodor.ForeColor = Color.FromArgb(80, 170, 255);
            btnMargaash.FlatAppearance.BorderColor = Color.FromArgb(50, 50, 55);
            btnMargaash.ForeColor = Color.FromArgb(150, 150, 158);
        }

        private void btnMargaash_Click(object sender, EventArgs e)
        {
            btnMargaash.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnMargaash.ForeColor = Color.FromArgb(80, 170, 255);
            btnOnoodor.FlatAppearance.BorderColor = Color.FromArgb(50, 50, 55);
            btnOnoodor.ForeColor = Color.FromArgb(150, 150, 158);
        }

        // Салбар сонгоход зөвхөн тэр салбарын цагийг харуулна (0 = Бүх салбар)
        private void cmbSalbar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = cmbSalbar.SelectedIndex;
            pnlSalbar1.Visible = (i == 0 || i == 1);
            pnlSalbar2.Visible = (i == 0 || i == 2);
            pnlSalbar3.Visible = (i == 0 || i == 3);
        }

        // ---------------- Цаг сонгоход суудал сонгох хуудас нээгдэнэ ----------------

        private void Tsag1_Click(object sender, EventArgs e)
        {
            SuudalNeeh(lblSalbar1.Text, lblTanhim1.Text, lblTsag1.Text + "  " + lblDuusah1.Text);
        }

        private void Tsag2_Click(object sender, EventArgs e)
        {
            SuudalNeeh(lblSalbar2.Text, lblTanhim2.Text, lblTsag2.Text + "  " + lblDuusah2.Text);
        }

        private void Tsag3_Click(object sender, EventArgs e)
        {
            SuudalNeeh(lblSalbar3.Text, lblTanhim3.Text, lblTsag3.Text + "  " + lblDuusah3.Text);
        }

        private void SuudalNeeh(string salbar, string tanhim, string tsag)
        {
            SuudalForm form = new SuudalForm(kinoNer, salbar, tanhim, tsag, banner);
            form.ShowDialog();
        }
    }
}

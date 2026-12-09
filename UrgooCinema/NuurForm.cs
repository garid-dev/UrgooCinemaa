namespace UrgooCinema
{
    // Нүүр хуудас: баннер + "Яг одоо дэлгэцнээ" + "Тун удахгүй"
    public partial class NuurForm : Form
    {
        public NuurForm()
        {
            InitializeComponent();
        }

        // Баннер дээрх "Тасалбар авах" товч -> Ebenezer кино нээгдэнэ
        private void btnTasalbarAvah_Click(object sender, EventArgs e)
        {
            picKino5_Click(sender, e);
        }

        // ---------------- Постер дээр дарахад киноны хуудас нээгдэнэ ----------------

        private void picKino1_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Focker-In-Law", "1 цаг 45 мин", "2026/11/27", "PG13", "Comedy, Drama",
                "Greg, Pam хоёрын хүү Henry өөртэй нь огт нийцэхгүй мэт хүчирхэг зан ааштай бүсгүйтэй гэрлэхээр шийдэж, гэр бүлийн эмх замбараагүй байдалд орно.",
                Properties.Resources.banner_focker, Properties.Resources.title_focker);
            form.ShowDialog();
        }

        private void picKino2_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("The Further Mis-Adventures of Cliff Booth", "2 цаг 11 мин", "2026/11/27", "PG13", "Drama, Comedy, Thriller",
                "Найман жилийн дараа Cliff Booth өөрчлөгдсөн Los Angeles-д эргэн ирж, Hollywood-ийн сүүдэрт ажиллахдаа гэмт хэрэг, нууц, урвалтын аюулт сүлжээнд орно.",
                Properties.Resources.banner_cliff, Properties.Resources.title_cliff);
            form.ShowDialog();
        }

        private void picKino3_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Hexed", "1 цаг 49 мин", "2026/11/25", "PG", "Animation, Adventure, Fantasy",
                "Billie нууц ид шидийн чадвараа нээснээр Hexe хэмээх асар том шуламын ертөнцөд орж, ер бусын адал явдалд татагдана.",
                Properties.Resources.banner_hexed, Properties.Resources.title_hexed);
            form.ShowDialog();
        }

        private void picKino4_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("The Hunger Games: Sunrise on the Reaping", "2 цаг 38 мин", "2026/11/20", "PG13", "Science Fiction, Action, Adventure",
                "The Hunger Games-ээс 24 жилийн өмнө Panem-д 50 дахь Hunger Games буюу Second Quarter Quell-ийн сугалааны өглөө эхэлнэ.",
                Properties.Resources.banner_hunger, Properties.Resources.title_hunger);
            form.ShowDialog();
        }

        private void picKino5_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Ebenezer", "1 цаг 56 мин", "2026/11/13", "PG13", "Fantasy, Comedy",
                "Харамч Sonny O’Dell гурван сүнстэй учирснаар өнгөрсөнтэйгөө нүүр тулж, аз жаргалтай амьдрах хоёр дахь боломжийн төлөө тэмцэнэ.",
                Properties.Resources.banner_ebenezer, Properties.Resources.title_ebenezer);
            form.ShowDialog();
        }

        private void picKino6_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Godzilla Minus Zero", "2 цаг 15 мин", "2026/11/07", "PG13", "Action, Science Fiction, Thriller",
                "War reduced Japan to zero, and Godzilla plunged it into minus. Two years have passed since then, and the country has faced agonizing struggles to achieve recovery and finally reclaim its daily life.",
                Properties.Resources.banner_godzilla, Properties.Resources.title_godzilla);
            form.ShowDialog();
        }

        private void picKino7_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Shaun the Sheep: The Beast of Mossy Bottom", "1 цаг 20 мин", "2026/10/30", "PG", "Animation, Comedy, Family",
                "On Halloween Eve at Mossy Bottom Farm, excitement turns to dismay when the clumsy Farmer ruins the pumpkin patch. Shaun tries fixing it with science experiments, but things go wrong when a wild beast appears in the woods.",
                Properties.Resources.banner_shaun, Properties.Resources.title_shaun);
            form.ShowDialog();
        }

        private void picKino8_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Сайн уу, амьдрал минь: Зүрх уучил", "1 цаг 50 мин", "2026/10/23", "PG13", "Drama, Family",
                "Сансар, Нандиа хоёр өнгөрсөн шарх, алдаа оноотойгоо нүүр тулж, бие биеэ уучлан, хайр итгэлээ эргүүлэн олох хүндхэн сонголттой тулгарна.",
                Properties.Resources.banner_sainuu, Properties.Resources.title_sainuu);
            form.ShowDialog();
        }

        private void picKino9_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Овгор", "2 цаг", "2026/10/08", "PG", "Action, Crime, Adventure",
                "1980-аад оны Сэлэнгийн модны үйлдвэрт өрнөх тулаан, гэмт хэрэг дунд нөхөрлөл, хүн чанар, хүч чадал, хариуцлагаа сорих эрчүүдийн түүх.",
                Properties.Resources.banner_ovgor, Properties.Resources.title_ovgor);
            form.ShowDialog();
        }

        private void picKino10_Click(object sender, EventArgs e)
        {
            KinoForm form = new KinoForm("Баян Аниа", "1 цаг 30 мин", "2026/09/25", "G", "Comedy",
                "Хэрлэн гэнэт асар их хөрөнгийн эзэн болсноор амьдрал нь орвонгоороо өөрчлөгдөнө. Эд баялаг, эрх мэдэл түүнийг санаанд оромгүй адал явдалд хөтөлнө.",
                Properties.Resources.banner_bayan, Properties.Resources.title_bayan);
            form.ShowDialog();
        }

        // "Тун удахгүй" хэсгийн постерууд
        private void Tun_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Энэ кино тун удахгүй дэлгэцнээ гарна!", "Тун удахгүй");
        }
    }
}

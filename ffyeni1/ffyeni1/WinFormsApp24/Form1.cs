namespace WinFormsApp24
{

    public partial class Form1 : Form
    {
        List<MetroXetti> butunXetler = new List<MetroXetti>();
        int stansiyaIndeksi = 0;
        List<string> gedilecekStansiyalar = new List<string>();
        string hereketEdenQatar = "";
        public Form1()
        {
            InitializeComponent();
        }

        private MetroXetti XettiTap(string xettAdi)
        {
            foreach (MetroXetti xett in butunXetler)
            {
                if (xett.Ad == xettAdi)
                {
                    return xett; // Tapdıq!
                }
            }
            return null; // Tapılmadı
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string yeniXettAdi = textBox3.Text.Trim();

            if (yeniXettAdi != "" && XettiTap(yeniXettAdi) == null)
            {
                MetroXetti yeniXett = new MetroXetti();
                yeniXett.Ad = yeniXettAdi;

                butunXetler.Add(yeniXett);

                comboBox2.Items.Add(yeniXettAdi);
                comboBox3.Items.Add(yeniXettAdi);

                textBox3.Clear();
                MessageBox.Show(yeniXettAdi + " uğurla yaradıldı.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string secilenXettAdi = "";
            if (comboBox2.SelectedItem != null) secilenXettAdi = comboBox2.SelectedItem.ToString();

            string yeniStansiyaAdi = textBox1.Text.Trim();

            if (secilenXettAdi != "" && yeniStansiyaAdi != "")
            {
                MetroXetti xett = XettiTap(secilenXettAdi);

                bool stansiyaVar = false;
                foreach (Stansiya s in xett.Stansiyalar)
                {
                    if (s.Ad == yeniStansiyaAdi) stansiyaVar = true;
                }

                if (stansiyaVar == false)
                {
                    Stansiya stansiya = new Stansiya();
                    stansiya.Ad = yeniStansiyaAdi;

                    xett.Stansiyalar.Add(stansiya);

                    textBox1.Clear();
                    MessageBox.Show(yeniStansiyaAdi + " stansiyası əlavə edildi.");
                }
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenXettAdi = "";
            if (comboBox3.SelectedItem != null) secilenXettAdi = comboBox3.SelectedItem.ToString();

            comboBox1.Items.Clear();

            MetroXetti xett = XettiTap(secilenXettAdi);

            if (xett != null)
            {
                foreach (Stansiya s in xett.Stansiyalar)
                {
                    comboBox1.Items.Add(s.Ad);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string secilenXettAdi = "";
            if (comboBox3.SelectedItem != null) secilenXettAdi = comboBox3.SelectedItem.ToString();

            string secilenStansiyaAdi = "";
            if (comboBox1.SelectedItem != null) secilenStansiyaAdi = comboBox1.SelectedItem.ToString();

            string qatarAdi = textBox2.Text.Trim();

            if (secilenXettAdi != "" && secilenStansiyaAdi != "" && qatarAdi != "")
            {
                MetroXetti xett = XettiTap(secilenXettAdi);

                foreach (Stansiya s in xett.Stansiyalar)
                {
                    if (s.Ad == secilenStansiyaAdi)
                    {

                        s.Qatarlar.Add(qatarAdi);

                        textBox2.Clear();
                        MessageBox.Show(qatarAdi + " qatarı əlavə edildi.");
                        break;
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (MetroXetti xett in butunXetler)
            {

                listBox1.Items.Add("╔═════════════════════════════╗");
                listBox1.Items.Add("║    " + xett.Ad.ToUpper() + "    ║");
                listBox1.Items.Add("╚═════════════════════════════╝");

                int saygac = 0;
                foreach (Stansiya s in xett.Stansiyalar)
                {
                    saygac++;
                    string qatarMelumati = "";

                    if (s.Qatarlar.Count > 0)
                    {
                        qatarMelumati = " [Qatar: " + string.Join(", ", s.Qatarlar) + "]";
                    }

                    listBox1.Items.Add("   ● " + s.Ad + qatarMelumati);


                    if (saygac < xett.Stansiyalar.Count)
                    {
                        listBox1.Items.Add("   ║ ");
                        listBox1.Items.Add("   ▼ ");
                    }
                }
                listBox1.Items.Add("");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string secilenXettAdi = "";
            if (comboBox3.SelectedItem != null) secilenXettAdi = comboBox3.SelectedItem.ToString();

            hereketEdenQatar = textBox2.Text.Trim();

            if (secilenXettAdi != "" && hereketEdenQatar != "")
            {
                MetroXetti xett = XettiTap(secilenXettAdi);

                if (xett != null && xett.Stansiyalar.Count > 0)
                {
                    gedilecekStansiyalar.Clear();
                    foreach (Stansiya s in xett.Stansiyalar)
                    {
                        gedilecekStansiyalar.Add(s.Ad);
                    }

                    stansiyaIndeksi = 0;
                    MessageBox.Show(hereketEdenQatar + " qatarı " + secilenXettAdi + " üzrə yola düşməyə hazırdır!");
                    timer1.Start();
                }
                else
                {
                    MessageBox.Show("Bu xəttdə hərəkət etmək üçün stansiya yoxdur!");
                }
            }
            else
            {
                MessageBox.Show("Zəhmət olmasa yola salmaq üçün Xətt və Qatar seçin.");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            timer1.Stop();

            if (stansiyaIndeksi < gedilecekStansiyalar.Count)
            {
                string stansiya = gedilecekStansiyalar[stansiyaIndeksi];

                MessageBox.Show("Hörmətli sərnişinlər, " + hereketEdenQatar + " qatarı " +
                               stansiya + " stansiyasına daxil olur.");

                stansiyaIndeksi++;

                if (stansiyaIndeksi < gedilecekStansiyalar.Count)
                {
                    timer1.Start();
                }
                else
                {
                    MessageBox.Show("Sonuncu stansiya: " + stansiya + ". Qatar depoya gedir, zəhmət olmasa qatarı tərk edin.");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    public class MetroXetti
    {
        public string Ad;
        public List<Stansiya> Stansiyalar = new List<Stansiya>();
    }

    public class Stansiya
    {
        public string Ad;
        public List<string> Qatarlar = new List<string>();
    }
}

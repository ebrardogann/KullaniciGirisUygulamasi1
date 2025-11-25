using System;
using System.Drawing;
using System.Windows.Forms;
using KullaniciGirisUygulamasi;


namespace KullaniciGirisUygulamasi
{
    public partial class Form2 : Form
    {
        private Button btnForm3Ac;
        private Label lblBilgi;

        public Form2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnForm3Ac = new Button();
            this.lblBilgi = new Label();

            this.Text = "Form2 - Ana Form";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            this.lblBilgi.Text = "Form2'nin textini değiştirmek için\naşağıdaki butona tıklayın";
            this.lblBilgi.Font = new Font("Arial", 12);
            this.lblBilgi.Location = new Point(80, 50);
            this.lblBilgi.Size = new Size(340, 60);
            this.lblBilgi.TextAlign = ContentAlignment.MiddleCenter;

            this.btnForm3Ac.Text = "Form3'ü Aç";
            this.btnForm3Ac.Location = new Point(150, 150);
            this.btnForm3Ac.Size = new Size(180, 50);
            this.btnForm3Ac.Font = new Font("Arial", 12, FontStyle.Bold);
            this.btnForm3Ac.BackColor = Color.LightBlue;
            this.btnForm3Ac.Click += BtnForm3Ac_Click;

            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnForm3Ac);
        }

        private void BtnForm3Ac_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(this);
            form3.ShowDialog();
        }

        public void TextGuncelle(string ad, string soyad)
        {
            this.Text = $"Hoş Geldiniz: {ad} {soyad}";
        }
    }
}

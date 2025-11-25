using System;
using System.Drawing;
using System.Windows.Forms;

namespace KullaniciGirisUygulamasi
{
    public partial class Form3 : Form
    {
        private Form2 anaForm;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private Button btnGonder;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblBaslik;

        public Form3(Form2 form2)
        {
            this.anaForm = form2;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtAd = new TextBox();
            this.txtSoyad = new TextBox();
            this.btnGonder = new Button();
            this.lblAd = new Label();
            this.lblSoyad = new Label();
            this.lblBaslik = new Label();

            this.Text = "Form3 - Veri Giriş Formu";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.lblBaslik.Text = "Form2'nin textini değiştir";
            this.lblBaslik.Font = new Font("Arial", 12, FontStyle.Bold);
            this.lblBaslik.Location = new Point(70, 20);
            this.lblBaslik.Size = new Size(250, 30);
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            this.lblAd.Text = "Ad:";
            this.lblAd.Location = new Point(50, 80);
            this.lblAd.Size = new Size(80, 20);

            this.txtAd.Location = new Point(140, 78);
            this.txtAd.Size = new Size(200, 25);
            this.txtAd.Name = "txtAd";

            this.lblSoyad.Text = "Soyad:";
            this.lblSoyad.Location = new Point(50, 120);
            this.lblSoyad.Size = new Size(80, 20);

            this.txtSoyad.Location = new Point(140, 118);
            this.txtSoyad.Size = new Size(200, 25);
            this.txtSoyad.Name = "txtSoyad";

            this.btnGonder.Text = "Form2'yi Güncelle";
            this.btnGonder.Location = new Point(110, 170);
            this.btnGonder.Size = new Size(160, 40);
            this.btnGonder.BackColor = Color.LightGreen;
            this.btnGonder.Click += BtnGonder_Click;

            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.btnGonder);
        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            TextBox[] textBoxlar = { txtAd, txtSoyad };
            bool bosAlanVar = false;
            string bosAlanMesaj = "Lütfen aşağıdaki alanları doldurunuz:\n\n";

            foreach (TextBox textBox in textBoxlar)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    bosAlanVar = true;

                    if (textBox.Name == "txtAd")
                        bosAlanMesaj += "• Ad\n";
                    else if (textBox.Name == "txtSoyad")
                        bosAlanMesaj += "• Soyad\n";

                    textBox.BackColor = Color.LightCoral;
                }
                else
                {
                    textBox.BackColor = Color.White;
                }
            }

            if (bosAlanVar)
            {
                MessageBox.Show(bosAlanMesaj, "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                anaForm.TextGuncelle(txtAd.Text.Trim(), txtSoyad.Text.Trim());
                MessageBox.Show("Form2'nin Text'i güncellendi!\n\nForm3 kapanacak.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}

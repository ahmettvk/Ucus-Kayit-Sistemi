using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ödev_görsel
{

  
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e){}
        

        private void Form1_Load(object sender, EventArgs e)
        {
            //önce şehirleri yazdım
            string[] sehirler = { "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya",
                "Artvin", "Aydın", "Balıkesir", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur",
                "Bursa", "Canakkale", "Cankırı", "Corum", "Denizli", "Diyarbakır", "Edirne",                                       
                "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane",
                "Hakkâri", "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu",
                "Kayseri", "Kırklareli", "Kırşehir", "Kocaeli", "Konya", "Kütahya", "Malatya",
                "Manisa", "Kahramanmaras", "Mardin", "Mugla", "Mus", "Nevşehir", "Nigde", "Ordu",
                "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat",
                "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray",
                "Bayburt", "Karaman", "Kırıkkale", "Batman", "Sırnak", "Bartın", "Ardahan", "Iğdır",
                "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce"  };
            

            comboBoxNereden.Items.AddRange(sehirler); //sonra comboboxnereden kutusuna atadım

            comboBoxNereye.Items.AddRange(sehirler); //sonra comboboxnereye kutusuna atadım
 
            maskedTextBoxSaat.Mask = "00:00";       //saat dilimi atadım        
            maskedTextBoxSaat.ValidatingType = typeof(System.DateTime);
            maskedTextBoxTC.Mask = "00000000000";          //tc 11 haneli olarak atadım
            maskedTextBoxTelNo.Mask = "(000) 000-0000"; //tel no 11 haneli atadım, uygun işaret kullanarak
        }
        

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e){}

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e){}

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e){}

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e){}

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e){
        
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e){}

        private void textBox1_TextChanged(object sender, EventArgs e){}

        private void label1_Click(object sender, EventArgs e){}

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e){}


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e){}

        private void label2_Click(object sender, EventArgs e){}

        private void label6_Click(object sender, EventArgs e){}

        private void label8_Click(object sender, EventArgs e){}

        private void label5_Click(object sender, EventArgs e){}

        private void groupBox1_Enter(object sender, EventArgs e){}
        private void label7_Click(object sender, EventArgs e){}


        private void button1_Click(object sender, EventArgs e)  // butona basılınca olması gerekenleri yazdım
        {
            if (string.IsNullOrWhiteSpace(comboBoxNereden.Text) ||
                string.IsNullOrWhiteSpace(comboBoxNereye.Text) ||
                string.IsNullOrWhiteSpace(textBoxAdSoyad.Text) ||
                !maskedTextBoxSaat.MaskCompleted ||  // Saat tam girilmediyse
                !maskedTextBoxTC.MaskCompleted ||    // TC 11 hane değilse
                !maskedTextBoxTelNo.MaskCompleted)   // Telefon tam doldurulmadıysa
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurunuz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Alttaki kodların çalışmasını engeller, metottan çıkar
            }



           


            KayıtDefteri.Items.Add("\n");
            KayıtDefteri.Items.Add("Sıradaki Uçuş:");
            KayıtDefteri.Items.Add("\n");

            

            string nereden = comboBoxNereden.Text;
            string nereye = comboBoxNereye.Text;
            string tarih = dateTimePickerTarih.Text;
            string saat = maskedTextBoxSaat.Text;
            string adSoyad = textBoxAdSoyad.Text;
            string tc = maskedTextBoxTC.Text;
            string telNo = maskedTextBoxTelNo.Text;

            
            string Yolculuk = $"Yolculuk:{nereden}-{nereye}";
            string tarihSaat = $"Tarih:{tarih} Saat:{saat}";
            string yolcuBilgisi = $"Yolcu Bilgileri:  adıSoyadı: {adSoyad} TC:{tc} Telefon:{telNo}";

             
            KayıtDefteri.Items.Add(Yolculuk);
            KayıtDefteri.Items.Add(tarihSaat);
            KayıtDefteri.Items.Add(yolcuBilgisi);
            


            MessageBox.Show("Yolcu Bilgileri Kaydedildi");
            
        }
        

        private void maskedTextBox1_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e){

        }

        private void button2_Click(object sender, EventArgs e)
        {    // şekil 4te  gösterildiği gibi giriş alanlarını temizleme
        
            
            comboBoxNereden.Text = "";
            comboBoxNereye.Text = "";
            dateTimePickerTarih.Value = DateTime.Now; //bugunun tarihine geri gelir
            maskedTextBoxSaat.Clear();
            textBoxAdSoyad.Clear();
            maskedTextBoxTC.Clear();
            maskedTextBoxTelNo.Clear();
            KayıtDefteri.Items.Clear();
        }

        private void maskedTextBoxTC_KeyPress(object sender, KeyPressEventArgs e) {

            // Eğer basılan tuş bir kontrol karakteri (örn: Backspace/Silme) değilse VE sayı değilse
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuşu iptal et, kutuya yazdırma
            }




        }

        private void maskedTextBoxSaat_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            // Eğer girilen saat 00:00 - 23:59 arasında geçerli bir zaman dilimi değilse
            if (!e.IsValidInput)
            {
                MessageBox.Show("Lütfen 00:00 ile 23:59 arasında geçerli bir saat giriniz!", "Hatalı Saat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBoxSaat.Clear(); // Hatalıysa kutuyu temizle
            }
        }
    }
}

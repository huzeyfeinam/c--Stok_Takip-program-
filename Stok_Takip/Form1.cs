using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;

namespace Stok_Takip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OleDbConnection bagla = new OleDbConnection
            ("provider=microsoft.ace.oledb.12.0;data source=kayitlar.accdb");


        public static Int32 yonetici;
     
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("Lütfen kullanıcı adınızı giriniz!!!!");
                return;
            }
            if (textBox2.Text=="")
            {
                MessageBox.Show("Lütfen şifrenizi giriniz!!!");
                return;
            }
            if (comboBox1.SelectedIndex==-1)
            {
                MessageBox.Show("Lütfen rolunuzu seçiniz!!!");
                return;
            }

            if (comboBox1.SelectedIndex == 0)
            {
                yonetici = 1;
                OleDbCommand kontrol1 = new OleDbCommand
           ("select count(*) from tablo1 where y_adi='"+textBox1.Text+"' and y_sifre='"+textBox2.Text+"'",bagla);
                bagla.Open();
                int y_mevcut = Convert.ToInt32(kontrol1.ExecuteScalar());
                if (y_mevcut == 1)
                {
                    MessageBox.Show("Kullanıcı adı Sifre onaylandı.");
                    Form2 goster = new Form2();
                    this.Hide();
                    goster.ShowDialog();
                    this.Close();
                   
                }
                else
                {
                    MessageBox.Show("Yanlis kullanncı adı veya sifre lütfen tekrar deneyiniz!!");
                    textBox1.Clear();
                    textBox2.Clear();
                    comboBox1.SelectedIndex = -1;
                }
                bagla.Close();
            }
            else
            {
            yonetici=0;
            OleDbCommand kontrol2 = new OleDbCommand
                ("select count(*) from tablo2 where p_adi='"+textBox1.Text+"' and p_sifre='"+textBox2.Text+"'", bagla);
            bagla.Open();
            int p_mevcut = Convert.ToInt32(kontrol2.ExecuteScalar());
            if (p_mevcut == 1)
            {
                MessageBox.Show("Kullanıcı adı Sifre onaylandı.");
                Form2 goster = new Form2();
                this.Hide();
                goster.ShowDialog();
                this.Close();

            }
            else
            {
                MessageBox.Show("Yanlis kullanncı adı veya sifre lütfen tekrar deneyiniz!!");
                textBox1.Clear();
                textBox2.Clear();
                comboBox1.SelectedIndex = -1;
            }
            bagla.Close();


            }
           
          
       

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}

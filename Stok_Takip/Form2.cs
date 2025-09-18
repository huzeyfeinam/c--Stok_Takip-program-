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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        OleDbConnection bagla = new OleDbConnection("provider=microsoft.ace.oledb.12.0;data source=urunler.accdb");
        void guncelle()
        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adaptor = new OleDbDataAdapter("select * from tablo1", bagla);
            adaptor.Fill(tablo);
            dataGridView1.DataSource = tablo;
        
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            guncelle();
            if (Form1.yonetici == 0)
            {
                textBox7.Focus();
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                textBox1.ReadOnly = true;
                textBox2.ReadOnly = true;
                textBox3.ReadOnly = true;
                textBox4.ReadOnly = true;
                textBox5.ReadOnly = true;
                textBox6.ReadOnly = true;

            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        DialogResult soru;
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count>0)
            {
                soru = MessageBox.Show(dataGridView1.CurrentRow.Cells["Urun_Adı"].Value.ToString() +" "+ dataGridView1.CurrentRow.Cells["Beden"].Value.ToString() +
                    " Beden "+ dataGridView1.CurrentRow.Cells["Renk"].Value +" renkli ürünü silmek istediğinize emin misiniz ?","KAYIT SİLME",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                if (soru==DialogResult.Yes)
                {

                    OleDbCommand kayitsil = new OleDbCommand("delete from tablo1 where Urun_Adı='" + dataGridView1.CurrentRow.Cells["Urun_Adı"].Value + "'", bagla);
                    bagla.Open();
                    kayitsil.ExecuteNonQuery();
                    bagla.Close();
                    guncelle();
                    
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("Lütfen ürün adını giriniz!!");
                return;
            }
            if (textBox2.Text=="")
            {
                MessageBox.Show("Lütfen ürünün bedenini giriniz!!");
                return;
            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("Lütfen ürünün rengini giriniz!!");
                return;
            }
            if (textBox4.Text == "")
            {
                MessageBox.Show("Lütfen ürünün adetini giriniz!!");
                return;
            }
            if (textBox5.Text == "")
            {
                MessageBox.Show("Lütfen ürünün fiyatını giriniz!!");
                return;
            }
     
            OleDbCommand kayit = new OleDbCommand
    ("INSERT INTO TABLO1(Urun_Adı,Beden,Renk,Adet,Fiyat)values(@u,@b,@r,@a,@f)",bagla);
            kayit.Parameters.AddWithValue("@u", textBox1.Text);
            kayit.Parameters.AddWithValue("@B", textBox2.Text);
            kayit.Parameters.AddWithValue("@R", textBox3.Text);
            kayit.Parameters.AddWithValue("@A", textBox4.Text);
            kayit.Parameters.AddWithValue("@F", textBox5.Text);
            bagla.Open();
            kayit.ExecuteNonQuery();
            bagla.Close();
            guncelle();
            MessageBox.Show("Kayit basariyla yapılmıstır.");
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
          
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
              OleDbCommand update = new OleDbCommand( "UPDATE tablo1 SET Urun_Adı=@urunAdi, Beden=@beden, Renk=@renk, Adet=@adet, Fiyat=@fiyat WHERE Kimlik=@kimlik",bagla);
            update.Parameters.AddWithValue("@urunAdi", textBox1.Text.Trim());
            update.Parameters.AddWithValue("@beden", textBox2.Text.Trim());
            update.Parameters.AddWithValue("@renk", textBox3.Text.Trim());
            update.Parameters.AddWithValue("@adet", Convert.ToInt32(textBox4.Text.Trim())); 
            update.Parameters.AddWithValue("@fiyat", Convert.ToDouble(textBox5.Text.Trim())); 
            update.Parameters.AddWithValue("@kimlik", Convert.ToInt32(textBox6.Text.Trim())); 
            bagla.Open();
            update.ExecuteNonQuery();
            bagla.Close();
            MessageBox.Show("Ürün bilgileri Güncellenmistir!");
            guncelle();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells["Urun_Adı"].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["Beden"].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells["Renk"].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells["Adet"].Value.ToString();
            textBox5.Text = dataGridView1.CurrentRow.Cells["Fiyat"].Value.ToString();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            DataTable tablo1 = new DataTable();
            OleDbDataAdapter filtre = new OleDbDataAdapter("select * from tablo1 where Urun_Adı+Beden+Renk like'%"+textBox7.Text.Trim()+"%'",bagla);
            filtre.Fill(tablo1);
            dataGridView1.DataSource = tablo1;
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = char.IsLetter(e.KeyChar);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = char.IsLetter(e.KeyChar);
        }
    }
}

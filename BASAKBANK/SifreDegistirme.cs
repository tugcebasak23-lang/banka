using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BASAKBANK
{
    public partial class SifreDegistirme : Form
    {
        public SifreDegistirme()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(" server=  LAPTOP-REQ6M417\\SQLEXPRESS02 ; initial catalog=BASAKBANK; integrated security= sspi ");
        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txtEski.Text==""||txtYeni.Text=="")
            {
                MessageBox.Show("Lütfen Alanları Giriniz.", "Şifre Değiştirme İşlemi");

            }
            else if(txtYeni.Text.Length < 5)
            {
                MessageBox.Show("En az 5 karakter uzunluğunda şifre belirleyiniz.", "Şifre Değiştirme İşlemi");
            }
            else
            {
                SqlCommand komut = new SqlCommand("update musteriler set sifre=@p1 where sifre=@p2", con);


                komut.Parameters.AddWithValue("@p1", txtYeni.Text);
                komut.Parameters.AddWithValue("@p2", txtEski.Text);
                con.Open();

                int sonuc = komut.ExecuteNonQuery();

                if (sonuc == 1)
                {
                    MessageBox.Show("Şifre değiştirme işlemi yapıldı ", "Şifre Değiştirme İşlemi", MessageBoxButtons.OK);
                    HareketKaydet.kaydet(Form1.mID, "şifre değiştirildi");
                }
                else
                {
                    MessageBox.Show("Şifre değiştirme işlemi başarısız!", "Şifre Değiştirme İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);




                }
                con.Close();
                txtEski.Text = "";
                txtYeni.Text = "";
            }
        }
    }
}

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
    public partial class SifreUret : Form
    {
        public SifreUret()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(" server=  LAPTOP-REQ6M417\\SQLEXPRESS02 ; initial catalog=BASAKBANK; integrated security= sspi ");
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtTc.Text == "" || txtTel.Text == "" || txtSifre.Text=="")
            {
                MessageBox.Show("Lütfen Alanları Giriniz.", "Şifre Üretme İşlemi");

            }
            else if (txtSifre.Text.Length < 5)
            {
                MessageBox.Show("En az 5 karakter uzunluğunda şifre belirleyiniz.", "Şifre Üretme İşlemi");
            }
            else
            {
                SqlCommand komut = new SqlCommand("update musteriler set sifre=@p1 where tcNo=@p2 and telefon=@p3 ", con);


                komut.Parameters.AddWithValue("@p1", txtSifre.Text);
                komut.Parameters.AddWithValue("@p2", txtTc.Text);
                komut.Parameters.AddWithValue("@p3", txtTel.Text);
                con.Open();

                int sonuc = komut.ExecuteNonQuery();

                if (sonuc == 1)
                {
                    MessageBox.Show("Şifre üretme işlemi yapıldı ", "Şifre Üretme İşlemi", MessageBoxButtons.OK);
                    //HareketKaydet.kaydet(Form1.mID, "şifre üretildi");
                }
                else
                {
                    MessageBox.Show("Şifre üretme işlemi başarısız!", "Şifre Üretme İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);




                }
                con.Close();
                txtSifre.Text = "";
                txtTc.Text = "";
                txtTel.Text = "";
            }
        }

        private void SifreUret_Load(object sender, EventArgs e)
        {

        }
    }
}

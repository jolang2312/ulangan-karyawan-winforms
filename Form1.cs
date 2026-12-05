using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ulangan11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNama.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Nama Tidak Boleh Kosong",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNama.Focus();
                return;
            }
            if (txtAlamat.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Alamat Wajib Di Isi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAlamat.Focus(); 
                return;
            }
            string email = txtAlamat.Text.Trim();
            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Email Wajib Di isi");
                txtEmail.Focus();
                return;
            }
            if (!email.EndsWith("@gmail.com") || email.Length <= "@gmail.com".Length) 
            {
                MessageBox.Show("Masukkan email yang falid \n Contoh (nama2312@gmail.com)");
                txtEmail.Focus();
                return;
            }
            Karyawan karyawan = new Karyawan(
                txtNama.Text.Trim(),
                txtAlamat.Text.Trim(),
                txtEmail.Text.Trim());
            MessageBox.Show(
                "Nama : "+karyawan.Nama + "\n"+
                "Alamat : "+karyawan.Alamat + "\n"+
                "Email  : "+karyawan.Email);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNama.Clear();
            txtAlamat.Clear();
            txtEmail.Clear();
            txtNama.Focus();


        }
    }
}

using Kitap.CRUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kitap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetListe();


        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            GetListe();
        }
        public void GetListe()
        {
            grid_Liste.Rows.Clear();
            Kitap_CRUD crud = new Kitap_CRUD();
            List<Kitap> kitaps = crud.GetKitapListe();
            foreach (Kitap kitap in kitaps)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["ID"].Value = kitap.ID;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Ad"].Value = kitap.Ad;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["SayfaSayisi"].Value = kitap.SayfaSayisi;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Fiyat"].Value = kitap.Fiyat;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Tur"].Value = kitap.Tur;




            }
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            Kitap kitap = new Kitap();
            kitap.Ad = txt_Ad.Text;
            kitap.SayfaSayisi = Convert.ToInt32(txt_SayfaSayisi.Text);
            kitap.Fiyat = Convert.ToInt32(txt_Fiyat.Text);
            kitap.Tur = cmb_Tur.Text;

            Kitap_CRUD crud = new Kitap_CRUD();
            crud.KitapEkle(kitap);
            GetListe();
        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Kitap kitap = new Kitap();
            txt_Ad.Text=grid_Liste.CurrentRow.Cells["Ad"].Value.ToString();
            var Fiyat= grid_Liste.CurrentRow.Cells["Fiyat"].Value.ToString();
            if(Convert.ToInt32(Fiyat)==0 || Fiyat ==null)
            {
                txt_Fiyat.Text = "";
            }
            else
            {
              txt_Fiyat.Text = Fiyat.ToString();
            }

            txt_SayfaSayisi.Text= grid_Liste.CurrentRow.Cells["SayfaSayisi"].Value.ToString();
            cmb_Tur.Text= grid_Liste.CurrentRow.Cells["Tur"].Value.ToString();
        }

        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            Kitap kitap = new Kitap();
            Kitap_CRUD crud = new Kitap_CRUD();

            int id= Convert.ToInt32( grid_Liste.CurrentRow.Cells["ID"].Value);
            kitap.ID = id;
            kitap.Ad = txt_Ad.Text.ToString();
            kitap.SayfaSayisi = Convert.ToInt32(txt_SayfaSayisi.Text);
            kitap.Fiyat = Convert.ToInt32(txt_Fiyat.Text);
            kitap.Tur = cmb_Tur.Text.ToString();

            crud.KitapGuncelle(kitap);
            GetListe();
        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(grid_Liste.CurrentRow.Cells["ID"].Value);
            Kitap kitap = new Kitap();
            Kitap_CRUD crud = new Kitap_CRUD();
            crud.KitapSil(id);
            GetListe(); 
        }
    }
}

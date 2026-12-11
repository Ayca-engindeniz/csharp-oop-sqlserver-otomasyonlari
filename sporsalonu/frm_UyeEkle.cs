using sporsalonu.CRUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sporsalonu
{
    public partial class frm_UyeEkle : Form
    {
        private int ID = 0;
        SporSalonu_CRUD crud = new CRUD.SporSalonu_CRUD();
        public frm_UyeEkle()
        {
            InitializeComponent();
        }
        public frm_UyeEkle(int ID_)
        {
            this.ID = ID_;
            InitializeComponent();
        }
        private void frm_UyeEkle_Load(object sender, EventArgs e)
        {
            if(ID>0) /*güncelle*/
            {
               SporSalonu spr= crud.GetSporSalonu(ID);
                if (spr!=null)
                {
                    txt_Ad.Text = spr.Ad;
                    txt_Soyad.Text = spr.Soyad;
                    txt_Fiyat.Text = spr.Fiyat.ToString();
                    date_KayitTarihi.Value = spr.KayitTarihi;
                }

            }
            else
            {
                /*yeni kayıt*/
            }
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            SporSalonu sporSalonu = new SporSalonu();
            sporSalonu.Ad = txt_Ad.Text;
            sporSalonu.Soyad = txt_Soyad.Text;
            sporSalonu.Fiyat = Convert.ToInt32(txt_Fiyat.Text);
            sporSalonu.KayitTarihi = date_KayitTarihi.Value;
            sporSalonu.ID = ID;


            SporSalonu_CRUD crud = new CRUD.SporSalonu_CRUD();
            if(ID==0)
            crud.SporSalonuEkle(sporSalonu);
            else
                crud.SporSalonuGuncelle(sporSalonu);
            this.Close();

        }

        
    }
}

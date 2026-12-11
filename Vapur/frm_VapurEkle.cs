using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vapur.CRUD;

namespace Vapur
{
    public partial class frm_VapurEkle : Form
    {
        Vapur_CRUD crud = new Vapur_CRUD();

        private int ID = 0;
        public frm_VapurEkle()
        {
            InitializeComponent();
        }
        public frm_VapurEkle(int ID_)
        {
            this.ID = ID_;
            InitializeComponent();
        }
        private void frm_VapurEkle_Load(object sender, EventArgs e)
        {
            if(ID>0) /*güncelle*/
            {
                Vapur vpr = crud.GetVapur(ID);
                if (vpr!=null)
                {
                    txt_Marka.Text = vpr.Marka;
                    txt_Renk.Text = vpr.Renk;
                    txt_Fiyat.Text = vpr.Fiyat.ToString();
                    date_UretimYili.Value = vpr.UretimYili;

                }
            }
            else /*yeni kayıt*/
            {
                
            }
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Vapur vapur = new Vapur();
            vapur.Marka = txt_Marka.Text;
            vapur.Renk = txt_Renk.Text;
            vapur.Fiyat = Convert.ToInt32(txt_Fiyat.Text);
            vapur.UretimYili = date_UretimYili.Value;
            vapur.ID = ID;

            Vapur_CRUD crud = new Vapur_CRUD();
            if(ID==0)
            crud.VapurEkle(vapur);
            else
           crud.VapurGuncelle(vapur);


            this.Close();


        }

        
    }
}

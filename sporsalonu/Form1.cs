using sporsalonu.CRUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sporsalonu
{
    public partial class Form1 : Form
    {
        SporSalonu_CRUD crud = new SporSalonu_CRUD();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetListe();

        }
        public void GetListe()
        {
            grid_Liste.Rows.Clear();
            SporSalonu_CRUD crud = new SporSalonu_CRUD();
            List<SporSalonu> sporSalonus = crud.GetSporSalonuListele();
            foreach (SporSalonu sporSalonu in sporSalonus)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["ID"].Value = sporSalonu.ID;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Ad"].Value = sporSalonu.Ad;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Soyad"].Value = sporSalonu.Soyad;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["Fiyat"].Value = sporSalonu.Fiyat;
                grid_Liste.Rows[grid_Liste.RowCount - 1].Cells["KayitTarihi"].Value = sporSalonu.KayitTarihi;




            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetListe();
        }

        private void btn_UyeEkle_Click(object sender, EventArgs e)
        {
            frm_UyeEkle uyeEkle = new frm_UyeEkle();
            uyeEkle.ShowDialog();
            GetListe();
        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 5 && e.ColumnIndex!=6)
                return;
            if (e.RowIndex == -1)
                return;
            int ID= Convert.ToInt32(grid_Liste.Rows[e.RowIndex].Cells["ID"].Value);
            label2.Text = ID.ToString();
            if(e.ColumnIndex==5)
            {
                frm_UyeEkle frm = new frm_UyeEkle(ID);
                frm.ShowDialog();
                GetListe();

            }
            else
            {
                //Veri silme işlemi
               crud.SporSalonuSil(ID);
                GetListe();

            }

        }
    }
}

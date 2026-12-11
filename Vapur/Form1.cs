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
    public partial class Form1 : Form
    {
        Vapur_CRUD crud = new Vapur_CRUD();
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
            Vapur_CRUD crud = new Vapur_CRUD();
            List<Vapur> vapurs = crud.GetVapurListe();
            foreach (Vapur vapur in vapurs)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["ID"].Value = vapur.ID;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Marka"].Value = vapur.Marka;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Renk"].Value = vapur.Renk;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Fiyat"].Value = vapur.Fiyat;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["UretimYili"].Value = vapur.UretimYili;




            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetListe();
        }

        private void btn_VapurEkle_Click(object sender, EventArgs e)
        {
            frm_VapurEkle frm = new frm_VapurEkle();
            frm.ShowDialog();
            GetListe();
        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 5 && e.ColumnIndex != 6)
                return;
            if(e.RowIndex==-1)
                return;
            int ID = Convert.ToInt32(grid_Liste.Rows[e.RowIndex].Cells["ID"].Value);
            label2.Text = ID.ToString();
            if(e.ColumnIndex==5)
            {
                frm_VapurEkle frm = new frm_VapurEkle(ID);
                frm.ShowDialog();
                GetListe();
            }
            else
            {
                //veri silme işlemi
                crud.VapurSil(ID);
                GetListe();

            }
            
        }
    }
}

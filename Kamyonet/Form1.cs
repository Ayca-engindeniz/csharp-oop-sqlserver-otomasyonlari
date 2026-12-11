using Kamyonet.CRUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kamyonet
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
        public void GetListe()
        {
            grid_Liste.Rows.Clear();
            Kamyonet_CRUD crud = new Kamyonet_CRUD();
            List<Kamyonet> kamyonets = crud.GelKamyonetListe();
            foreach (Kamyonet kamyonet in kamyonets)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["ID"].Value = kamyonet.ID;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Marka"].Value = kamyonet.Marka;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Renk"].Value = kamyonet.Renk;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Fiyat"].Value = kamyonet.Fiyat;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Tur"].Value = kamyonet.Tur;



            }
        }

        private void btn_Listele_Click(object sender, EventArgs e)
        {
            GetListe();
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            Kamyonet kamyonet= new Kamyonet();
            kamyonet.Marka = txt_Marka.Text;
            kamyonet.Renk = txt_Renk.Text;
            kamyonet.Fiyat = Convert.ToInt32(txt_Fiyat.Text);
            kamyonet.Tur=cmb_Tur.Text;

            Kamyonet_CRUD crud = new Kamyonet_CRUD();
            crud.KomyonetEkle(kamyonet);
            GetListe();

        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Kamyonet kamyonet = new Kamyonet();
            txt_Marka.Text = grid_Liste.CurrentRow.Cells["Marka"].Value.ToString();
            var Fiyat=grid_Liste.CurrentRow.Cells["Fiyat"].Value.ToString();
            if(Convert.ToInt32(Fiyat)==0 || Fiyat==null)
            {
                txt_Fiyat.Text = "";

            }
            else
            {
                txt_Fiyat.Text = Fiyat.ToString();

            }
            txt_Renk.Text = grid_Liste.CurrentRow.Cells["Renk"].Value.ToString();
            cmb_Tur.Text = grid_Liste.CurrentRow.Cells["Tur"].Value.ToString();


        }

        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            Kamyonet kamyonet =new Kamyonet();
            Kamyonet_CRUD crud = new Kamyonet_CRUD();

            int id = Convert.ToInt32(grid_Liste.CurrentRow.Cells["ID"].Value);
            kamyonet.ID = id;
            kamyonet.Marka=txt_Marka.Text.ToString();
            kamyonet.Renk = txt_Renk.Text.ToString();
            kamyonet.Fiyat = Convert.ToInt32(txt_Fiyat.Text.ToString());
            kamyonet.Tur = cmb_Tur.Text.ToString();

            crud.KomyonetGuncelle(kamyonet);
            GetListe();


        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(grid_Liste.CurrentRow.Cells["ID"].Value);
            Kamyonet kamyonet = new Kamyonet();
            Kamyonet_CRUD crud=new Kamyonet_CRUD();

            crud.KomyonetSil(id);
            GetListe();
        }
    }
}

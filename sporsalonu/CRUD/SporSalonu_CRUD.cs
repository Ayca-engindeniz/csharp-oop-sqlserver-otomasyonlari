using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sporsalonu.CRUD
{
    public class SporSalonu_CRUD
    {
        //uye listele
        public List<SporSalonu> GetSporSalonuListele()
        {
            List<SporSalonu> sporsalonus = new List<SporSalonu>();
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM SporSalonu", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    sporsalonus.Add(
                        new SporSalonu
                        {
                            ID = Convert.ToInt32(dr["ID"]),
                            Ad = dr["Ad"].ToString(),
                            Soyad = dr["Soyad"].ToString(),
                            Fiyat = Convert.ToInt32(dr["Fiyat"]),
                            KayitTarihi = Convert.ToDateTime(dr["KayitTarihi"]),    
                        });
                }
            }
            return sporsalonus;

        }
        //tek uye listele
        public SporSalonu GetSporSalonu(int ID)
        {
            SporSalonu sporsalonu = new SporSalonu();
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM SporSalonu WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {


                    sporsalonu.ID = Convert.ToInt32(dr["ID"]);
                    sporsalonu.Ad = dr["Ad"].ToString();
                    sporsalonu.Soyad = dr["Soyad"].ToString();
                    sporsalonu.Fiyat = Convert.ToInt32(dr["Fiyat"]);
                    sporsalonu.KayitTarihi = Convert.ToDateTime(dr["KayitTarihi"]);
                        
                }
            }
            return sporsalonu;

        }
        //uye ekle
        public void SporSalonuEkle(SporSalonu sporSalonu)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO SporSalonu (Ad,Soyad,Fiyat,KayitTarihi) VALUES (@Ad,@Soyad,@Fiyat,@KayitTarihi)", con);
                cmd.Parameters.AddWithValue("@Ad", sporSalonu.Ad);
                cmd.Parameters.AddWithValue("@Soyad", sporSalonu.Soyad);
                cmd.Parameters.AddWithValue("@Fiyat", sporSalonu.Fiyat);
                cmd.Parameters.AddWithValue("@KayitTarihi", sporSalonu.KayitTarihi);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        //uye güncelle
        public void SporSalonuGuncelle(SporSalonu sporSalonu)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE SporSalonu SET Ad=@Ad,Soyad=@Soyad,Fiyat=@Fiyat,KayitTarihi=@KayitTarihi WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", sporSalonu.ID);
                cmd.Parameters.AddWithValue("@Ad", sporSalonu.Ad);
                cmd.Parameters.AddWithValue("@Soyad", sporSalonu.Soyad);
                cmd.Parameters.AddWithValue("@Fiyat", sporSalonu.Fiyat);
                cmd.Parameters.AddWithValue("@KayitTarihi", sporSalonu.KayitTarihi);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        //uye sil

        public void SporSalonuSil(int ID)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE SporSalonu WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);
                
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }
}

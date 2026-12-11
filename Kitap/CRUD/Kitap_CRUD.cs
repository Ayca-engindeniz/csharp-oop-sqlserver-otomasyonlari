using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitap.CRUD
{
    public class Kitap_CRUD
    {
        //Kitap listele
        public List<Kitap>GetKitapListe()
        {
            List<Kitap> kitaps = new List<Kitap>();
            using(SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM kitap", con);
                con.Open();
                SqlDataReader dr=cmd.ExecuteReader();
                while(dr.Read())
                {
                    kitaps.Add(
                        new Kitap
                        {
                            ID=Convert.ToInt32(dr["ID"]),
                            Ad = dr["Ad"].ToString(),
                            SayfaSayisi = Convert.ToInt32(dr["SayfaSayisi"]),
                            Fiyat = Convert.ToInt32(dr["Fiyat"]),
                            Tur= dr["Tur"].ToString(),

                        });
                }
            }
            return kitaps;
        }
        //Kitap ekle
        public void KitapEkle(Kitap kitap)
        {
            using(SqlConnection con=Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Kitap(Ad,SayfaSayisi,Fiyat,Tur) VALUES (@Ad,@SayfaSayisi,@Fiyat,@Tur)", con);
                cmd.Parameters.AddWithValue("@Ad", kitap.Ad);
                cmd.Parameters.AddWithValue("@SayfaSayisi", kitap.SayfaSayisi);
                cmd.Parameters.AddWithValue("@Fiyat", kitap.Fiyat);
                cmd.Parameters.AddWithValue("@Tur", kitap.Tur);
                con.Open();
                cmd.ExecuteNonQuery();



            }
        }

        //Kitap güncelle
        public void KitapGuncelle(Kitap kitap)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Kitap SET Ad=@Ad,SayfaSayisi=@SayfaSayisi,Fiyat=@Fiyat,Tur=@Tur WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", kitap.ID);
                cmd.Parameters.AddWithValue("@Ad", kitap.Ad);
                cmd.Parameters.AddWithValue("@SayfaSayisi", kitap.SayfaSayisi);
                cmd.Parameters.AddWithValue("@Fiyat", kitap.Fiyat);
                cmd.Parameters.AddWithValue("@Tur", kitap.Tur);
                con.Open();
                cmd.ExecuteNonQuery();



            }
        }

        //Kitap sil
        public void KitapSil(int ID)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE Kitap WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);
                
                con.Open();
                cmd.ExecuteNonQuery();



            }
        }




    }
}

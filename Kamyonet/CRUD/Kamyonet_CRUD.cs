using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kamyonet.CRUD
{
    public class Kamyonet_CRUD
    {
        //Kamyonet Listele
        public List<Kamyonet> GelKamyonetListe()
        {
            List<Kamyonet> kamyonets =new List<Kamyonet> ();
            using(SqlConnection con=Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Kamyonet",con);
                con.Open();
                SqlDataReader dr=cmd.ExecuteReader();   
                while(dr.Read())
                {
                    kamyonets.Add(
                        new Kamyonet
                        {
                            ID = Convert.ToInt32(dr["ID"]),
                            Marka = dr["Marka"].ToString(),
                            Renk = dr["Renk"].ToString(),
                            Fiyat = Convert.ToInt32(dr["Fiyat"]),
                            Tur = dr["Tur"].ToString(),



                        });
                }

            }
            return kamyonets;
        }

        //Kamyonet Ekle
        public void KomyonetEkle(Kamyonet kamyonet)
        {
            using(SqlConnection con=Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Kamyonet(Marka,Renk,Fiyat,Tur) VALUES(@Marka,@Renk,@Fiyat,@Tur)", con);
                cmd.Parameters.AddWithValue("@Marka", kamyonet.Marka);
                cmd.Parameters.AddWithValue("@Renk", kamyonet.Renk);
                cmd.Parameters.AddWithValue("@Fiyat", kamyonet.Fiyat);
                cmd.Parameters.AddWithValue("@Tur", kamyonet.Tur);

                con.Open();
                cmd.ExecuteNonQuery();


            }
        }

        //Kamyonet güncelle
        public void KomyonetGuncelle(Kamyonet kamyonet)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Kamyonet SET Marka=@Marka,Renk=@Renk,Fiyat=@Fiyat,Tur=@Tur WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", kamyonet.ID);
                cmd.Parameters.AddWithValue("@Marka", kamyonet.Marka);
                cmd.Parameters.AddWithValue("@Renk", kamyonet.Renk);
                cmd.Parameters.AddWithValue("@Fiyat", kamyonet.Fiyat);
                cmd.Parameters.AddWithValue("@Tur", kamyonet.Tur);

                con.Open();
                cmd.ExecuteNonQuery();


            }
        }
        //Kamyonet sil

        public void KomyonetSil(int ID)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE Kamyonet WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);
               
                con.Open();
                cmd.ExecuteNonQuery();


            }
        }



    }
}

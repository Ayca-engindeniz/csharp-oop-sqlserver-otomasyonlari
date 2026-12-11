using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sporsalonu.CRUD
{
    public class Baglanti
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Server=.\\SQLEXPRESS;Database=SPORSALONU_DB;Trusted_Connection=True;");
        }
    }
}

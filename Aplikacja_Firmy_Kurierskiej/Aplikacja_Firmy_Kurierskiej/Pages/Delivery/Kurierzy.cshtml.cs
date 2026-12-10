using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages
{
    public class KurierzyModel : PageModel
    {
        public List<KurierzyInfo> listKurierzy = new List<KurierzyInfo>();
        public string SearchTerm { get; set; }
        public void OnGet(string search)
        {
            SearchTerm = search;
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT Kurierzy.*, COUNT(CASE WHEN Przesy³ki.Status = 'W dorêczeniu' THEN 1 END) AS Liczba_zleceñ,COUNT(Zlecenia.ID_kuriera) as Wszystkie_zlecenia FROM Kurierzy LEFT JOIN Zlecenia ON Kurierzy.ID_kuriera = Zlecenia.ID_kuriera LEFT JOIN Przesy³ki ON Zlecenia.ID_przesy³ki = Przesy³ki.ID_przesy³ki ";

                    if (!string.IsNullOrEmpty(search))
                    {
                        SQL += " WHERE Kurierzy.Imiê + ' ' + Kurierzy.Nazwisko LIKE @SearchTerm";
                        SQL += " OR Kurierzy.Telefon LIKE @SearchTerm";
                        SQL += " OR Kurierzy.E_mail LIKE @SearchTerm";
                    }
                    SQL += " GROUP BY Kurierzy.ID_kuriera, Kurierzy.Imiê, Kurierzy.Nazwisko, Kurierzy.Telefon, Kurierzy.E_mail;";

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        if (!string.IsNullOrEmpty(search))
                        {
                            command.Parameters.AddWithValue("@SearchTerm", "%" + search + "%");
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                KurierzyInfo kurier = new KurierzyInfo();
                                kurier.ID_kuriera = "" + reader.GetInt32(0);
                                kurier.Imiê = reader.GetString(1);
                                kurier.Nazwisko = reader.GetString(2);
                                kurier.Telefon = reader.GetString(3);
                                kurier.E_mail = reader.GetString(4);
                                if (!reader.IsDBNull(5))
                                {
                                    kurier.Liczba_zleceñ = "" + reader.GetInt32(5);
                                }
                                if (!reader.IsDBNull(6))
                                {
                                    kurier.wszystkie_zlecenia = "" + reader.GetInt32(6);
                                }
                                listKurierzy.Add(kurier);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }
    }
    public class KurierzyInfo
    {
        public string ID_kuriera;
        public string Imiê;
        public string Nazwisko;
        public string Telefon;
        public string E_mail;
        public string Liczba_zleceñ;
        public string wszystkie_zlecenia;
    
    
    
    }
}

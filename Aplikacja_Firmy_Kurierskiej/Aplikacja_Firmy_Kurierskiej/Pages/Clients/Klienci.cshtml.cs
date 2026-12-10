using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages
{
    public class KlienciModel : PageModel
    {
        public List<KlientInfo> listKlienci = new List<KlientInfo>();
       // public List<KlienciModel> listKlienci { get; set; }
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
                    string SQL = "SELECT Klienci.* , COUNT(Przesy³ki.ID_klienta) FROM Klienci LEFT JOIN Przesy³ki ON Klienci.ID_klienta=Przesy³ki.ID_klienta ";

                    if (!string.IsNullOrEmpty(search))
                    {
                        SQL += " WHERE Klienci.Imiê + ' ' + Klienci.Nazwisko LIKE @SearchTerm ";
                        SQL += " OR Adres LIKE @SearchTerm ";
                        SQL += " OR Miasto LIKE @SearchTerm ";
                        SQL += " OR Telefon LIKE @SearchTerm ";
                        SQL += " OR E_mail LIKE @SearchTerm ";
                    }
                    SQL += "GROUP BY Klienci.ID_klienta,Klienci.Imiê,Klienci.Nazwisko,Klienci.Adres,Klienci.Kod_pocztowy,Klienci.Miasto,Klienci.Telefon,Klienci.E_mail";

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
                                KlientInfo klient = new KlientInfo();
                                klient.ID_klienta = "" + reader.GetInt32(0);
                                klient.Imiê = reader.GetString(1);
                                klient.Nazwisko = reader.GetString(2);
                                klient.Adres = reader.GetString(3);
                                klient.Kod_pocztowy = reader.GetString(4);
                                klient.Miasto = reader.GetString(5);
                                klient.Telefon = reader.GetString(6);
                                klient.E_mail = reader.GetString(7);
                                klient.liczba_przesy³ek = "" + reader.GetInt32(8);
                                listKlienci.Add(klient);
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

    public class KlientInfo
    { 
        public string  ID_klienta;
        public string Imiê;
        public string Nazwisko;
        public string Adres;
        public string Kod_pocztowy;
        public string Miasto;
        public string Telefon;
        public string E_mail;
        public string liczba_przesy³ek;
    }
}

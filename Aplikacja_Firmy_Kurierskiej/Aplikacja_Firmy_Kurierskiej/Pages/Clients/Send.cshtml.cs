using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Clients
{
    public class SendModel : PageModel
    {
        public Przesy³kiInfo przesy³kainfo = new Przesy³kiInfo();
        public KlientInfo klientinfo = new KlientInfo();
        public string SearchTerm { get; set; } // Dodane pole do przechowywania wprowadzonego przez u¿ytkownika zapytania
        public void OnGet(string search)
        {
            SearchTerm = search;
            string ID_klienta = Request.Query["ID_klienta"];
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Przesy³ki.*  FROM Przesy³ki WHERE ID_klienta=@ID_klienta";


                    if (!string.IsNullOrEmpty(search))
                    {
                        // SQL += " WHERE Klienci.Imiê + ' ' + Klienci.Nazwisko LIKE @SearchTerm";

                       
                        SQL += " WHERE Przesy³ki.Miasto_odbiorcy LIKE @SearchTerm";
                        SQL += " OR Przesy³ki.ID_Przesy³ki LIKE @SearchTerm ";
                        SQL += " OR Przesy³ki.Status LIKE @SearchTerm ";
                        SQL += " OR Przesy³ki.Adres_odbiorcy LIKE @SearchTerm";

                    }

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_klienta", ID_klienta);
                        if (!string.IsNullOrEmpty(search))
                        {
                            command.Parameters.AddWithValue("@SearchTerm", "%" + search + "%");
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Przesy³kiInfo paczka = new Przesy³kiInfo();
                                paczka.ID_przesy³ki = "" + reader.GetInt32(0);
                                paczka.ID_klienta = "" + reader.GetInt32(1);
                                if (!reader.IsDBNull(2))
                                    paczka.Data_nadania = string_data(reader.GetDateTime(2));

                                if (!reader.IsDBNull(3))
                                    paczka.Data_dostarczenia = string_data(reader.GetDateTime(3));
                                if (!reader.IsDBNull(4))
                                {
                                    paczka.Status = reader.GetString(4);
                                }
                                paczka.Waga = reader.GetDecimal(5);
                                paczka.Wymiary = reader.GetString(6);
                                paczka.Adres_odbiorcy = reader.GetString(7);
                                paczka.Kod_pocztowy_odbiorcy = reader.GetString(8);
                                paczka.Miasto_odbiorcy = reader.GetString(9);
                                if (!reader.IsDBNull(10))
                                {
                                    paczka.Cena = reader.IsDBNull(10) ? 0.0m : reader.GetDecimal(10);
                                }
                            
                            }

                            reader.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Obs³uga b³êdów
            }
        }
        public string string_data(DateTime? DATY)
        {
            string data_odbioru = "N/A";
            if (DATY.HasValue)
            {
                data_odbioru = DATY.Value.ToString("dd/MM/yyyy");
            }
            return data_odbioru;
        }

    }


}

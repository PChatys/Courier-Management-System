using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Clients
{
    public class View_SendModel : PageModel
    {
        public List<Przesy³kiInfo> przesy³kainfo = new List<Przesy³kiInfo>();
        public KlientInfo klientinfo = new KlientInfo();
        
        public void OnGet()
        {
           
            string ID_klienta = Request.Query["ID_klienta"];
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Przesy³ki.*  FROM Przesy³ki WHERE ID_klienta=@ID_klienta";


                   

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_klienta", ID_klienta);
                        

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Przesy³kiInfo paczka = new Przesy³kiInfo();
                                paczka.ID_przesy³ki = "" + reader.GetInt32(0);
                                paczka.ID_nadawcy = "" + reader.GetInt32(1);
                                paczka.ID_klienta = "" + reader.GetInt32(2);
                                if (!reader.IsDBNull(3))
                                    paczka.Data_nadania = string_data(reader.GetDateTime(3));

                                if (!reader.IsDBNull(4))
                                    paczka.Data_dostarczenia = string_data(reader.GetDateTime(4));
                                if (!reader.IsDBNull(5))
                                {
                                    paczka.Status = reader.GetString(5);
                                }
                                paczka.Waga = reader.GetDecimal(6);
                                paczka.Wymiary = reader.GetString(7);
                                paczka.Adres_odbiorcy = reader.GetString(8);
                                paczka.Kod_pocztowy_odbiorcy = reader.GetString(9);
                                paczka.Miasto_odbiorcy = reader.GetString(10);
                                if (!reader.IsDBNull(11))
                                {
                                    paczka.Cena = reader.IsDBNull(11) ? 0.0m : reader.GetDecimal(11);
                                }

                                przesy³kainfo.Add(paczka);
                            }

                            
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Orders
{
    public class CreateModel : PageModel
    {
        public List<Przesy³kiInfo> listpaczka = new List<Przesy³kiInfo>();
        public List<KurierzyInfo> listKurierzy = new List<KurierzyInfo>();
        public ZleceniaInfo zlecenieinfo = new ZleceniaInfo();
        public string errorMessage = "";
        public string successMessage = "";
        public void OnGet()
        {

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Przesy³ki.*, Klienci.Nazwisko FROM Przesy³ki JOIN Klienci ON Przesy³ki.ID_klienta = Klienci.ID_klienta WHERE Status='W trakcie dostawy';";


                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Przesy³kiInfo paczka = new Przesy³kiInfo();
                                paczka.ID_przesy³ki = "" + reader.GetInt32(0);
                                paczka.ID_klienta = "" + reader.GetInt32(2);
                                paczka.Waga = reader.GetDecimal(6);
                                paczka.Wymiary = reader.GetString(7);
                                paczka.Adres_odbiorcy = reader.GetString(8);
                                paczka.Kod_pocztowy_odbiorcy = reader.GetString(9);
                                paczka.Miasto_odbiorcy = reader.GetString(10);
                                if (!reader.IsDBNull(11))
                                {
                                    paczka.Cena = reader.IsDBNull(11) ? 0.0m : reader.GetDecimal(11);
                                }
                                paczka.Nazwisko = reader.GetString(12);

                                listpaczka.Add(paczka);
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


            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT * FROM Kurierzy";

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                KurierzyInfo kurier = new KurierzyInfo();
                                kurier.ID_kuriera = "" + reader.GetInt32(0);
                                kurier.Imiê = reader.GetString(1);
                                kurier.Nazwisko = reader.GetString(2);
                                kurier.Telefon = reader.GetString(3);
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
        public void OnPost()
        {
            OnGet();
            zlecenieinfo.ID_przesy³ki = Request.Form["ID_przesy³ki"];
            zlecenieinfo.ID_kuriera = Request.Form["ID_kuriera"];

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "INSERT INTO Zlecenia (ID_przesy³ki, ID_kuriera) VALUES (@ID_przesy³ki, @ID_kuriera);";

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_przesy³ki", zlecenieinfo.ID_przesy³ki);
                        command.Parameters.AddWithValue("@ID_kuriera", zlecenieinfo.ID_kuriera);

                        command.ExecuteNonQuery();
                    }

                    string SQL_update = "UPDATE Przesy³ki SET Data_nadania = (SELECT Data_nadania FROM Przesy³ki WHERE ID_przesy³ki = @ID_przesy³ki) WHERE ID_przesy³ki = @ID_przesy³ki; ";
                    using (SqlCommand command = new SqlCommand(SQL_update, connection))
                    {
                        command.Parameters.AddWithValue("@ID_przesy³ki", zlecenieinfo.ID_przesy³ki);
                        command.ExecuteNonQuery();
                    }
                }
                zlecenieinfo.ID_przesy³ki = "";
                zlecenieinfo.ID_kuriera = "";

                successMessage = "Dodano nowe zlecenie";
                Response.Redirect("/Orders/Zlecenia");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }
        }
    }
}

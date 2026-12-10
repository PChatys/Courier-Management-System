using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Box
{
    public class EditModel : PageModel
    {
        public Przesy³kiInfo przesy³kainfo = new Przesy³kiInfo();
        public List<KlientInfo> listKlienci = new List<KlientInfo>();
        public string errorMessage = "";
        public string successMessage = "";
        public void OnGet()
        {
            string ID_przesy³ki = Request.Query["ID_przesy³ki"];
            Console.WriteLine("ID_przesy³ki: " + ID_przesy³ki);
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT * FROM Przesy³ki WHERE ID_przesy³ki = @ID_przesy³ki";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_przesy³ki", ID_przesy³ki);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                przesy³kainfo.ID_przesy³ki = "" + reader.GetInt32(0);
                                przesy³kainfo.ID_nadawcy = "" + reader.GetInt32(1);
                                przesy³kainfo.ID_klienta = "" + reader.GetInt32(2);
                                if (!reader.IsDBNull(6))
                                {
                                    przesy³kainfo.Waga = reader.GetDecimal(6);
                                }
                                przesy³kainfo.Wymiary = reader.GetString(7);
                                przesy³kainfo.Adres_odbiorcy = reader.GetString(8);
                                przesy³kainfo.Kod_pocztowy_odbiorcy = reader.GetString(9);
                                przesy³kainfo.Miasto_odbiorcy = reader.GetString(10);
                                if (!reader.IsDBNull(11))
                                {
                                    przesy³kainfo.Cena = reader.GetDecimal(11);
                                }
                               
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }





            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT * FROM Klienci";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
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

        public void OnPost()
        {
            OnGet();
            przesy³kainfo.ID_przesy³ki = Request.Form["ID_przesy³ki"];
            przesy³kainfo.ID_nadawcy = Request.Form["ID_nadawcy"];
            przesy³kainfo.ID_klienta = Request.Form["ID_klienta"];

            przesy³kainfo.Wymiary = Request.Form["Wymiary"];
            przesy³kainfo.Adres_odbiorcy = Request.Form["Adres_odbiorcy"];
            przesy³kainfo.Kod_pocztowy_odbiorcy = Request.Form["Kod_pocztowy_odbiorcy"];
            przesy³kainfo.Miasto_odbiorcy = Request.Form["Miasto_odbiorcy"];
            //przesy³kainfo.Cena = decimal.Parse(Request.Form["Cena"]);
            if (!decimal.TryParse(Request.Form["Waga"], out decimal Waga))
            {
                errorMessage = "Nieprawid³owa wartoœæ wagi paczki!";
                return;
            }
            przesy³kainfo.Waga = Waga;

            // Other code...

            if (!decimal.TryParse(Request.Form["Cena"], out decimal Cena))
            {
                errorMessage = "Nieprawid³owa wartoœæ ceny paczki!";
                return;
            }
            przesy³kainfo.Cena = Cena;

            if (przesy³kainfo.Waga == 0.0m)
            {
                errorMessage = "Podaj wagê paczki!";
                return;
            }
            else if (przesy³kainfo.Wymiary.Length == 0)
            {
                errorMessage = "Podaj wymiary paczki!";
                return;
            }
            else if (przesy³kainfo.Adres_odbiorcy.Length == 0)
            {
                errorMessage = "Uzupe³nij adres odbiorcy";
                return;
            }
            else if (przesy³kainfo.Kod_pocztowy_odbiorcy.Length == 0)
            {
                errorMessage = "Uzupe³nij kod pocztowy odbiorcy";
                return;
            }
            else if (przesy³kainfo.Miasto_odbiorcy.Length == 0)
            {
                errorMessage = "Uzupe³nij miasto docelowe paczki";
                return;
            }


            //Zapisanie nowego klienta do bazy
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "UPDATE Przesy³ki SET [ID_klienta] = @ID_klienta,[ID_nadawcy]=@ID_nadawcy, [Waga] = @Waga, [Wymiary] = @Wymiary, [Adres_odbiorcy] = @Adres_odbiorcy, [Kod_pocztowy_odbiorcy] = @Kod_pocztowy_odbiorcy, [Miasto_odbiorcy] = @Miasto_odbiorcy, [Cena] = @Cena WHERE [ID_przesy³ki] = @ID_przesy³ki";

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_klienta",przesy³kainfo.ID_klienta);
                        command.Parameters.AddWithValue("@ID_nadawcy", przesy³kainfo.ID_nadawcy);
                        command.Parameters.AddWithValue("@Waga", przesy³kainfo.Waga);
                        command.Parameters.AddWithValue("@Wymiary", przesy³kainfo.Wymiary);
                        command.Parameters.AddWithValue("@Adres_odbiorcy", przesy³kainfo.Adres_odbiorcy);
                        command.Parameters.AddWithValue("@Kod_pocztowy_odbiorcy", przesy³kainfo.Kod_pocztowy_odbiorcy);
                        command.Parameters.AddWithValue("@Miasto_odbiorcy", przesy³kainfo.Miasto_odbiorcy);
                        command.Parameters.AddWithValue("@Cena", przesy³kainfo.Cena);
                        command.Parameters.AddWithValue("@ID_przesy³ki", przesy³kainfo.ID_przesy³ki);

                        command.ExecuteNonQuery();
                    }
                }
                przesy³kainfo.ID_klienta = "";
                przesy³kainfo.ID_nadawcy = "";
                przesy³kainfo.Waga = 0.0m;
                przesy³kainfo.Wymiary = "";
                przesy³kainfo.Adres_odbiorcy = "";
                przesy³kainfo.Kod_pocztowy_odbiorcy = "";
                przesy³kainfo.Miasto_odbiorcy = "";
                przesy³kainfo.Cena = 0.0m;
                successMessage = "Dodano Now¹ Paczkê Poprawnie";
                Response.Redirect("/Box/Przesy³ki");

            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }













        }
    }
}

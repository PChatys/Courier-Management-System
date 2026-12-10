using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages
{
    public class PrzesyłkiModel : PageModel
    {
        public List<PrzesyłkiInfo> listPrzesyłek = new List<PrzesyłkiInfo>();
        public string SearchTerm { get; set; } // Dodane pole do przechowywania wprowadzonego przez użytkownika zapytania
        public void OnGet(string search)
        {
            SearchTerm = search;

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Przesyłki.*, Klienci.Nazwisko FROM Przesyłki JOIN Klienci ON Przesyłki.ID_klienta = Klienci.ID_klienta";


                    if (!string.IsNullOrEmpty(search))
                    {
                        // SQL += " WHERE Klienci.Imię + ' ' + Klienci.Nazwisko LIKE @SearchTerm";

                        SQL +=" WHERE Klienci.Imię + ' ' + Klienci.Nazwisko LIKE @SearchTerm";
                        SQL +=" OR Przesyłki.Miasto_odbiorcy LIKE @SearchTerm";
                        SQL +=" OR Przesyłki.ID_Klienta LIKE @SearchTerm ";
                        SQL += " OR Przesyłki.Status LIKE @SearchTerm "; 
                        SQL +=" OR Przesyłki.Adres_odbiorcy LIKE @SearchTerm";
                        
                    }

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
                                PrzesyłkiInfo paczka = new PrzesyłkiInfo();
                                paczka.ID_przesyłki = ""+ reader.GetInt32(0);
                                paczka.ID_nadawcy = "" + reader.GetInt32(1);
                                paczka.ID_klienta =""+ reader.GetInt32(2);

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
                                paczka.Nazwisko = reader.GetString(12);

                                listPrzesyłek.Add(paczka);
                            }

                            reader.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Obsługa błędów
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
    public class PrzesyłkiInfo
    {
        public string ID_przesyłki;
        public string ID_nadawcy;
        public string ID_klienta;
        public string Data_nadania;
        public string Data_dostarczenia;
        public string Status;
        public decimal Waga;
        public string Wymiary;
        public string Adres_odbiorcy;
        public string Kod_pocztowy_odbiorcy;
        public string Miasto_odbiorcy;
        public decimal Cena;
        public string Nazwisko;


    
    }
}



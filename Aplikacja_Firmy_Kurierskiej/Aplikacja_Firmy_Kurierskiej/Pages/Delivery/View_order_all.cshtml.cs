using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Delivery
{
    public class View_order_allModel : PageModel
    {
        public List<PaczkaInfo> PaczkaInfoList { get; set; }
        public KurierzyInfo kurierinfo = new KurierzyInfo();

        public void OnGet(string ID_kuriera)
        {
            PaczkaInfoList = new List<PaczkaInfo>();

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Przesy³ki.ID_przesy³ki, Klienci.Imiê, Klienci.Nazwisko, Przesy³ki.Adres_odbiorcy, Przesy³ki.Kod_pocztowy_odbiorcy, Przesy³ki.Miasto_odbiorcy, Przesy³ki.Waga, Przesy³ki.Wymiary,Przesy³ki.Status FROM Klienci INNER JOIN Przesy³ki ON Klienci.ID_klienta = Przesy³ki.ID_klienta INNER JOIN Zlecenia ON Przesy³ki.ID_przesy³ki = Zlecenia.ID_przesy³ki WHERE Zlecenia.ID_kuriera = @ID_kuriera";

                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_kuriera", ID_kuriera);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                PaczkaInfo paczka = new PaczkaInfo();
                                paczka.ID_przesy³ki = reader["ID_przesy³ki"].ToString();
                                paczka.Imiê_odbiorcy = reader["Imiê"].ToString();
                                paczka.Nazwisko_odbiorcy = reader["Nazwisko"].ToString();
                                paczka.Adres_odbiorcy = reader["Adres_odbiorcy"].ToString();
                                paczka.Kod_pocztowy_odbiorcy = reader["Kod_pocztowy_odbiorcy"].ToString();
                                paczka.Miasto_odbiorcy = reader["Miasto_odbiorcy"].ToString();
                                paczka.Waga = reader["Waga"].ToString();
                                paczka.Wymiary = reader["Wymiary"].ToString();
                                paczka.Status = reader["Status"].ToString();

                                PaczkaInfoList.Add(paczka);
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

        public class PaczkaInfo
        {
            public string ID_przesy³ki { get; set; }
            public string Imiê_odbiorcy { get; set; }
            public string Nazwisko_odbiorcy { get; set; }
            public string Adres_odbiorcy { get; set; }
            public string Kod_pocztowy_odbiorcy { get; set; }
            public string Miasto_odbiorcy { get; set; }
            public string Waga { get; set; }
            public string Wymiary { get; set; }
            public string Status { get; set; }
        }
    }
}

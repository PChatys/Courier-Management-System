using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Orders
{
    public class ZleceniaModel : PageModel
    {
        public List<ZleceniaInfo> listzlecenie = new List<ZleceniaInfo>();
        public string SearchTerm { get; set; } // Dodane pole do przechowywania wprowadzonego przez u¿ytkownika zapytania
        public string SortOption { get; set; }

        public void OnGet(string search, string sortuj)
        {
            SearchTerm = search;
            SortOption = sortuj;

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string SQL = "SELECT Zlecenia.ID_zlecenia, Zlecenia.ID_przesy³ki, Przesy³ki.Data_nadania, Przesy³ki.Data_dostarczenia, Przesy³ki.Status, Przesy³ki.Adres_odbiorcy, Przesy³ki.Kod_pocztowy_odbiorcy, Przesy³ki.Miasto_odbiorcy, Kurierzy.Imiê, Kurierzy.Nazwisko, Kurierzy.Telefon FROM Przesy³ki INNER JOIN Zlecenia ON Przesy³ki.ID_przesy³ki = Zlecenia.ID_przesy³ki INNER JOIN Kurierzy ON Kurierzy.ID_kuriera = Zlecenia.ID_kuriera";

                    if (!string.IsNullOrEmpty(search))
                    {
                        SQL += " WHERE Kurierzy.Imiê + ' ' + Kurierzy.Nazwisko LIKE @SearchTerm";
                        SQL += " OR Przesy³ki.Miasto_odbiorcy LIKE @SearchTerm";
                        SQL += " OR Przesy³ki.Adres_odbiorcy LIKE @SearchTerm";
                        SQL += " OR Przesy³ki.Status LIKE @SearchTerm";
                        SQL += " OR Przesy³ki.ID_Przesy³ki LIKE @SearchTerm";
                        SQL += " OR Kurierzy.Telefon LIKE @SearchTerm";
                    }

                    if (!string.IsNullOrEmpty(sortuj))
                    {
                        if (sortuj == "AlfabetycznieMiasta")
                        {
                            SQL += " ORDER BY Przesy³ki.Miasto_odbiorcy ASC";
                        }
                        else if (sortuj == "AlfabetycznieStatus")
                        {
                            SQL += " ORDER BY Przesy³ki.Status ASC";
                        }
                        else if (sortuj == "AlfabetycznieKurierzy")
                        {
                            SQL += " ORDER BY Kurierzy.Imiê ASC, Kurierzy.Nazwisko ASC";
                        }
                        else if (sortuj == "Rosn¹coIDPrzesy³ki")
                        {
                            SQL += " ORDER BY Zlecenia.ID_przesy³ki ASC";
                        }
                        else if (sortuj == "Malej¹coIDPrzesy³ki")
                        {
                            SQL += " ORDER BY Zlecenia.ID_przesy³ki DESC";
                        }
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
                                ZleceniaInfo zlecenie = new ZleceniaInfo();
                                zlecenie.ID_zlecenia = "" + reader.GetInt32(0);
                                zlecenie.ID_przesy³ki = "" + reader.GetInt32(1);
                                if (!reader.IsDBNull(2))
                                    zlecenie.Data_nadania = string_data(reader.GetDateTime(2));

                                if (!reader.IsDBNull(3))
                                    zlecenie.Data_dostarczenia = string_data(reader.GetDateTime(3));
                                if (!reader.IsDBNull(4))
                                {
                                    zlecenie.Status = reader.GetString(4);
                                }
                                zlecenie.Adres_odbiorcy = reader.GetString(5);
                                zlecenie.Kod_pocztowy_odbiorcy = reader.GetString(6);
                                zlecenie.Miasto_odbiorcy = reader.GetString(7);
                                zlecenie.Imie_kuriera = reader.GetString(8);
                                zlecenie.Nazwisko_kuriera = reader.GetString(9);
                                zlecenie.Telefon_kuriera = reader.GetString(10);

                                listzlecenie.Add(zlecenie);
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

    public class ZleceniaInfo
    {
        public string ID_zlecenia;
        public string ID_przesy³ki;
        public string Data_nadania;
        public string Data_dostarczenia;
        public string Status;
        public string Adres_odbiorcy;
        public string Kod_pocztowy_odbiorcy;
        public string Miasto_odbiorcy;
        public string Imie_kuriera;
        public string Nazwisko_kuriera;
        public string Telefon_kuriera;
        public string ID_kuriera;



    }
}

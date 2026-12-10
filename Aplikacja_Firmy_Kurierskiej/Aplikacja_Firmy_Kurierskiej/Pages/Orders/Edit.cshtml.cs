using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Orders
{
    public class EditModel : PageModel
    {
        public ZleceniaInfo zlecenie = new ZleceniaInfo();
        public List<KurierzyInfo> listKurierzy = new List<KurierzyInfo>();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string ID_zlecenia = Request.Query["ID_zlecenia"];

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT Zlecenia.ID_zlecenia, Zlecenia.ID_przesy³ki, Przesy³ki.Data_nadania, Przesy³ki.Data_dostarczenia, Przesy³ki.Status, Przesy³ki.Adres_odbiorcy, Przesy³ki.Kod_pocztowy_odbiorcy, Przesy³ki.Miasto_odbiorcy, Kurierzy.Imiê, Kurierzy.Nazwisko, Kurierzy.Telefon,Kurierzy.ID_kuriera FROM Przesy³ki INNER JOIN Zlecenia ON Przesy³ki.ID_przesy³ki = Zlecenia.ID_przesy³ki INNER JOIN Kurierzy ON Kurierzy.ID_kuriera = Zlecenia.ID_kuriera WHERE ID_zlecenia=@ID_zlecenia";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_zlecenia", ID_zlecenia);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                zlecenie.ID_zlecenia = "" + reader.GetInt32(0);
                                zlecenie.ID_przesy³ki = "" + reader.GetInt32(1);
                                if (!reader.IsDBNull(2))
                                    zlecenie.Data_nadania = reader.GetDateTime(2).ToString("dd/MM/yyyy");

                                if (!reader.IsDBNull(3))
                                    zlecenie.Data_dostarczenia = reader.GetDateTime(3).ToString("dd/MM/yyyy");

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
                                zlecenie.ID_kuriera = "" + reader.GetInt32(11);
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
    zlecenie.ID_przesy³ki = Request.Form["ID_zlecenia"];
    zlecenie.ID_kuriera = Request.Form["ID_kuriera"];

    try
    {
        string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string SQL = "UPDATE Zlecenia SET ID_Kuriera=@ID_kuriera WHERE ID_zlecenia = @ID_zlecenia";

            using (SqlCommand command = new SqlCommand(SQL, connection))
            {
                command.Parameters.AddWithValue("@ID_zlecenia", zlecenie.ID_zlecenia);
                command.Parameters.AddWithValue("@ID_kuriera", zlecenie.ID_kuriera);

                command.ExecuteNonQuery();
            }
        }

        zlecenie.ID_zlecenia = "";
        zlecenie.ID_kuriera = "";

        successMessage = "Edytowano zlecenie poprawnie";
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
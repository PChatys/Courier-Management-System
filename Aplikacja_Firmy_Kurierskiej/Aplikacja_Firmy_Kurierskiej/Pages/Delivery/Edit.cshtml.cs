using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Delivery
{
    public class EditModel : PageModel
    {
        public KurierzyInfo kurierinfo = new KurierzyInfo();
        public string errorMessage = "";
        public string successMessage = "";
        public void OnGet()
        {
            string ID_kuriera = Request.Query["ID_kuriera"];
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT * FROM Kurierzy WHERE ID_kuriera = @ID_kuriera";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_kuriera", ID_kuriera);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                kurierinfo.ID_kuriera = reader.GetInt32(0).ToString();
                                kurierinfo.Imiê = reader.GetString(1);
                                kurierinfo.Nazwisko = reader.GetString(2);
                                kurierinfo.Telefon = reader.GetString(3);
                                kurierinfo.E_mail = reader.GetString(4);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public void OnPost()
        {
            kurierinfo.ID_kuriera = Request.Form["ID_kuriera"];
            kurierinfo.Imiê = Request.Form["Imie"];
            kurierinfo.Nazwisko = Request.Form["Nazwisko"];
            kurierinfo.Telefon = Request.Form["Telefon"];
            kurierinfo.E_mail = Request.Form["Email"];

            if (kurierinfo.Imiê.Length == 0 || kurierinfo.Nazwisko.Length == 0 || kurierinfo.Telefon.Length == 0)
            {
                errorMessage = "Wszystkie pola s¹ wymagane!";
                return;
            }

            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "UPDATE Kurierzy SET Imiê = @Imie, Nazwisko = @Nazwisko, Telefon = @Telefon, E_mail = @Email WHERE ID_kuriera = @ID_kuriera";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@Imie", kurierinfo.Imiê);
                        command.Parameters.AddWithValue("@Nazwisko", kurierinfo.Nazwisko);
                        command.Parameters.AddWithValue("@Telefon", kurierinfo.Telefon);
                        command.Parameters.AddWithValue("@Email", kurierinfo.E_mail);
                        command.Parameters.AddWithValue("@ID_kuriera", kurierinfo.ID_kuriera);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }
            Response.Redirect("/Delivery/Kurierzy");
        }
    }
}

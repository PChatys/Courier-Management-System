using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Clients
{
    public class EditModel : PageModel
    {
        public KlientInfo klientinfo = new KlientInfo();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string ID_klienta = Request.Query["ID_klienta"];
            try
            {
                string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string SQL = "SELECT * FROM Klienci WHERE ID_klienta = @ID_klienta";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@ID_klienta", ID_klienta);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                klientinfo.ID_klienta = "" + reader.GetInt32(0);
                                klientinfo.Imiê = reader.GetString(1);
                                klientinfo.Nazwisko = reader.GetString(2);
                                klientinfo.Adres = reader.GetString(3);
                                klientinfo.Kod_pocztowy = reader.GetString(4);
                                klientinfo.Miasto = reader.GetString(5);
                                klientinfo.Telefon = reader.GetString(6);
                                klientinfo.E_mail = reader.GetString(7);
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

            klientinfo.ID_klienta = Request.Form["ID_klienta"];
            klientinfo.Imiê = Request.Form["Imie"];
            klientinfo.Nazwisko = Request.Form["Nazwisko"];
            klientinfo.Adres = Request.Form["Adres"];
            klientinfo.Kod_pocztowy = Request.Form["Kod_pocztowy"];
            klientinfo.Miasto = Request.Form["Miasto"];
            klientinfo.Telefon = Request.Form["Telefon"];
            klientinfo.E_mail = Request.Form["Email"];

            if (klientinfo.Imiê.Length == 0 || klientinfo.Nazwisko.Length == 0 || klientinfo.Adres.Length == 0 || klientinfo.Kod_pocztowy.Length == 0 || klientinfo.Miasto.Length == 0 || klientinfo.Telefon.Length == 0)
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
                    String SQL = "UPDATE Klienci SET Imiê = @Imie, Nazwisko = @Nazwisko, Adres = @Adres, Kod_pocztowy = @Kod_pocztowy, Miasto = @Miasto, Telefon = @Telefon, E_mail = @Email WHERE ID_klienta = @ID_klienta";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@Imie", klientinfo.Imiê);
                        command.Parameters.AddWithValue("@Nazwisko", klientinfo.Nazwisko);
                        command.Parameters.AddWithValue("@Adres", klientinfo.Adres);
                        command.Parameters.AddWithValue("@Kod_pocztowy", klientinfo.Kod_pocztowy);
                        command.Parameters.AddWithValue("@Miasto", klientinfo.Miasto);
                        command.Parameters.AddWithValue("@Telefon", klientinfo.Telefon);
                        command.Parameters.AddWithValue("@Email", klientinfo.E_mail);
                        command.Parameters.AddWithValue("@ID_klienta", klientinfo.ID_klienta);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }
            Response.Redirect("/Clients/Klienci");
        }
    }
}
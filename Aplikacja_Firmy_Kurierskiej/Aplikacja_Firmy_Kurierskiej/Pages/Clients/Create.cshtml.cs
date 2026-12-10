using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Aplikacja_Firmy_Kurierskiej.Pages.Clients
{
    public class CreateModel : PageModel
    {
        public KlientInfo klientinfo = new KlientInfo();
        public string errorMessage = "";
        public string successMessage = "";
       

        public void OnGet()
        {
        }
        public void OnPost()
        {
            klientinfo.Imiê = Request.Form["Imie"];
            klientinfo.Nazwisko = Request.Form["Nazwisko"];
            klientinfo.Adres = Request.Form["Adres"];
            klientinfo.Kod_pocztowy = Request.Form["Kod_pocztowy"];
            klientinfo.Miasto = Request.Form["Miasto"];
            klientinfo.Telefon = Request.Form["Telefon"];
            klientinfo.E_mail = Request.Form["Email"];

            if (klientinfo.Imiê.Length == 0 || klientinfo.Nazwisko.Length == 0 || klientinfo.Adres.Length == 0 || klientinfo.Kod_pocztowy.Length == 0 || klientinfo.Miasto.Length == 0||klientinfo.Telefon.Length==0 )
            {
                errorMessage = "Wszystkie pola s¹ wymagane!";
                return;
            }

            //Zapisanie nowego klienta do bazy
            try
            {
                 string connectionString = "Data Source=STUDENTPATRYK;Initial Catalog=FIRMA_KURIERSKA_DPD_DHL;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    String SQL = "INSERT INTO Klienci " + "( Imiê, Nazwisko, Adres, Kod_pocztowy, Miasto, Telefon, E_mail)VALUES" + "(@Imie,@Nazwisko,@Adres,@Kod_pocztowy,@Miasto,@Telefon,@Email);";
                    using (SqlCommand command = new SqlCommand(SQL, connection))
                    {
                        command.Parameters.AddWithValue("@Imie", klientinfo.Imiê);
                        command.Parameters.AddWithValue("@Nazwisko", klientinfo.Nazwisko);
                        command.Parameters.AddWithValue("@Adres", klientinfo.Adres);
                        command.Parameters.AddWithValue("@Kod_pocztowy", klientinfo.Kod_pocztowy);
                        command.Parameters.AddWithValue("@Miasto", klientinfo.Miasto);
                        command.Parameters.AddWithValue("@Telefon", klientinfo.Telefon);
                        command.Parameters.AddWithValue("@Email", klientinfo.E_mail);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }



            klientinfo.Imiê = "";
            klientinfo.Nazwisko = "";
            klientinfo.Adres = "";
            klientinfo.Kod_pocztowy = "";
            klientinfo.Miasto = "";
            klientinfo.Telefon = "";
            klientinfo.E_mail = "";
            successMessage = "Dodano Nowego Klienta Poprawnie";
            Response.Redirect("/Clients/Klienci");

            
        }
    }
}

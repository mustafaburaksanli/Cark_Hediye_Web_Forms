using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net.NetworkInformation;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnGonder_Click(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            HttpCookie userRewardCookie = Request.Cookies["userReward"];
            if (userRewardCookie != null)
            {
                string selectedReward = userRewardCookie.Value;
                selectedReward = selectedReward.Replace("%20", " ")
                                               .Replace("%C3%87", "Ç")
                                               .Replace("%C5%9E", "Ş")
                                               .Replace("%C4%9E", "Ğ")
                                               .Replace("%C4%B0", "İ")
                                               .Replace("%C3%96", "Ö")
                                               .Replace("%C3%9C", "Ü")
                                               .Replace("%C3%A7", "ç")
                                               .Replace("%C5%9F", "ş")
                                               .Replace("%C4%9F", "ğ")
                                               .Replace("%C4%B1", "ı")
                                               .Replace("%C3%B6", "ö")
                                               .Replace("%C3%BC", "ü")
                                               .Replace("%26", "&")
                                               .Replace("%3F", "?")
                                               .Replace("%3D", "=")
                                               .Replace("%2B", "+")
                                               .Replace("%23", "#")
                                               .Replace("%25", "%");

                string ad = txtAD.Text;
                string soyad = txtSoyad.Text;
                string telefon = txtTelefon.Text;
                //string userIPAddress = Request.UserHostAddress;
                string connectionString = "server=LAPTOP-9088VNNE; Initial Catalog=OdulDBO;User Id=sa;Password=1;Integrated Security=True";
                string insertQuery = "INSERT INTO Oduller (Ad, Soyad, Telefon, Odul) VALUES (@Ad, @Soyad, @Telefon, @Odul)";
                string checkQuery = "SELECT COUNT(*) FROM Oduller WHERE Telefon = @Telefon";
                if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(selectedReward))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "showErrorMessage", "alert('Lütfen tüm alanları doldurun.');", true);
                }
                else
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand(checkQuery, connection))
                        {
                            command.Parameters.AddWithValue("@Telefon", telefon);
                            int existingCount = (int)command.ExecuteScalar();

                            if (existingCount == 0)
                            {
                                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@Ad", ad);
                                    insertCommand.Parameters.AddWithValue("@Soyad", soyad);
                                    insertCommand.Parameters.AddWithValue("@Telefon", telefon);
                                    insertCommand.Parameters.AddWithValue("@Odul", selectedReward);
                                    insertCommand.ExecuteNonQuery();
                                }
                                connection.Close();
                                userRewardCookie.Expires = DateTime.Now.AddDays(-1);
                                Response.Cookies.Add(userRewardCookie);
                                ClientScript.RegisterStartupScript(this.GetType(), "showErrorMessage", "alert('Ödülünüz Tanımlanmıştır.');", true);
                            }
                            else
                            {
                                connection.Close();
                                ClientScript.RegisterStartupScript(this.GetType(), "showErrorMessage", "alert('Numara Zaten Kayıtlı!');", true);
                            }
                        }
                    }
                }
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "showErrorMessage", "alert('Hata');", true);
            }
        }
        else {
            ClientScript.RegisterStartupScript(this.GetType(), "showErrorMessage", "alert('Hata');", true);
        }
    }

}

    



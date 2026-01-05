using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;

namespace myProject2
{
    public partial class login : System.Web.UI.Page
    {
        String conn = "server=localhost; user id=root; password=;database=vehicle_registration_db";

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || password == "")
            {
                Label1.Text = "Fadlan geli Username iyo password!";
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(conn))
                {
                    con.Open();
                    string query = "SELECT * FROM users WHERE username=@username AND password=@password LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", email);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // User found, redirect to dashboard
                                Session["user_id"] = dr["user_id"].ToString();
                                Session["username"] = dr["username"].ToString();
                                Response.Redirect("index.aspx");
                            }
                            else
                            {
                                Label1.Text = "userName ama password sax ma aha!";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
        }
    }
}
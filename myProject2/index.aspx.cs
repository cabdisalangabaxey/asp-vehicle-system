using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace myProject2
{
    public partial class index : System.Web.UI.Page
    {
        String conn = "server=localhost; user id=root; password=;database=vehicle_registration_db";

        protected void Page_Load(object sender, EventArgs e)
        {
           
            userGDV();
            // 1. Hubi Session-ka (marka hore)
            if (Session["user_id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // 2. Marka page-ku first load yahay
            if (!IsPostBack)
            {
                LoadVehicles();
                LoadUserProfile();
            }
        }
        private void LoadUserProfile()
        {
            lblUsername.Text = Session["Username"]?.ToString() ?? "";
            // Haddii aad leedahay profile image
            if (Session["ProfileImage"] != null)
                imgProfile.ImageUrl = Session["ProfileImage"].ToString();
            else
                imgProfile.ImageUrl = "imageses/IMG-20240412-WA0059.jpg";
        }
        void LoadVehicles()
            {
                using (MySqlConnection con = new MySqlConnection(conn))
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM vehicles"; // ama users
                    MySqlCommand cmd = new MySqlCommand(query, con);

                    int totalVisitors = Convert.ToInt32(cmd.ExecuteScalar());
                    lblVisitors.Text = totalVisitors.ToString("N0"); // 1,294 style
                }
            
        }

        


        public void userGDV()
        {
            MySqlConnection co = new MySqlConnection(conn);

            string query = @"SELECT v.vehicle_id , v.plate_number , o.full_name , vt.type_name , vb.brand_name , vm.model_name , vc.color_name , v.manufacture_year from vehicles v , owners o, vehicle_types  vt , vehicle_brands vb , vehicle_models vm , vehicle_colors vc where o.owner_id=v.owner_id and vt.type_id=v.type_id and vb.brand_id=v.brand_id and vm.model_id=v.model_id and vc.color_id=v.color_id  ORDER BY v.vehicle_id DESC";

            MySqlCommand cmd = new MySqlCommand(query, co);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView2.DataSource = dt;
            GridView2.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Logout
            Session.Clear();
            Session.Abandon();
            Response.Redirect("login.aspx");
        }
    }
}
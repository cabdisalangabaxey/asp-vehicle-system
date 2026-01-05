using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;

namespace myProject2
{
    public partial class user : System.Web.UI.Page
    {
        String con = "server=localhost; user id=root; password=;database=vehicle_registration_db";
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
                
                LoadUserProfile();
            }
        }
        private void LoadUserProfile()
        {
            lblUsername.Text = Session["Username"]?.ToString() ?? "";
            lblEmail.Text = Session["Email"]?.ToString() ?? "";
            lblFullname.Text = Session["Fullname"]?.ToString() ?? "";

            // Haddii aad leedahay profile image
            if (Session["ProfileImage"] != null)
                imgProfile.ImageUrl = Session["ProfileImage"].ToString();
            else
                imgProfile.ImageUrl = "imageses/IMG-20240412-WA0059.jpg";
        }
        private void fillComboBox()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT role_id , role_name FROM roles";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl.DataSource = cmd.ExecuteReader();
                ddl.DataTextField = "role_name";
                ddl.DataValueField = "role_id";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("Select Role", ""));
            }
        }

        public void insertDate()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String insertQyery = "insert users values(null,'" + txtfullname.Text + "','" + txtuser.Text + "','" + txtpassword.Text + "','" + txtdate.Text + "','" + ddl.SelectedValue
 + "')";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            msc.ExecuteNonQuery();
            co.Close();

            Label1.Text = "Xogtan Si guul leh Ayaa Loo Keediyay";
        }
        public void updateData()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String updateQyery = "update users set full_Name='" + txtfullname.Text + "', username='" + txtuser.Text + "', password='" + txtpassword.Text + "', Date='" + txtdate.Text + "', role_id='" + ddl.SelectedValue
 + "' where user_id='" + txtuserID.Text + "'";
            MySqlCommand msc = new MySqlCommand(updateQyery, co);
            msc.ExecuteNonQuery();
            co.Close();
            Label1.Text = "Xogtan Si guul leh Ayaa Loo Cusbooneysiiyay";
        }
        void LoadUser(int id)
        {
            MySqlConnection co = new MySqlConnection(con);
            string q = "SELECT * FROM users WHERE user_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtfullname.Text = dr["full_Name"].ToString();
                txtuser.Text = dr["username"].ToString();
                txtpassword.Attributes["value"] = dr["password"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["Date"]).ToString("yyyy-MM-dd");
                ddl.SelectedValue = dr["role_id"].ToString();

                // user_id ku kaydi (Update awgiis)
                txtuserID.Text = id.ToString();
            }

            co.Close();

            btn_register.Visible = false;
            btn_update.Visible = true;
        }

        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditUser")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                LoadUser(id);

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "Pop",
                    "var myModal = new bootstrap.Modal(document.getElementById('addUserModal')); myModal.show();",
                    true);
            }
            else if (e.CommandName == "DeleteUser")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                DeleteUser(id);
                userGDV();
            }
        }

        void DeleteUser(int id)
        {
            MySqlConnection co = new MySqlConnection(con);
            string q = "DELETE FROM users WHERE user_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            cmd.ExecuteNonQuery();
            co.Close();
        }

        public void userGDV()
        {
            MySqlConnection co = new MySqlConnection(con);

            string query = @"SELECT 
                        s.user_id,
                        s.full_Name,
                        s.username,
                        s.password,
                        s.Date,
                        s.role_id,
                        r.role_name
                     FROM users s
                     INNER JOIN roles r ON r.role_id = s.role_id";

            MySqlCommand cmd = new MySqlCommand(query, co);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView2.DataSource = dt;
            GridView2.DataBind();
        }

        public void searchData()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String insertQyery = "Select * from users where user_id='" + txtuserID.Text + "'";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            MySqlDataReader dr;
            dr = msc.ExecuteReader();
            if (dr.Read())
            {
                txtfullname.Text = dr["full_Name"].ToString();
                txtuser.Text = dr["username"].ToString();
                txtpassword.Attributes["value"] = dr["password"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["Date"]).ToString("yyyy-MM-dd");
                ddl.SelectedValue = dr["role_id"].ToString();


            }
            else
            {
                Label1.Text = "Lama Soo helin Qofkaan";
            }
            co.Close();
            btn_update.Visible = true;
            btn_delete.Visible = true;
            btn_register.Visible = false;

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop",
       "$('#addUserModal').modal('show');", true);

        }
        protected void btn_register_Click(object sender, EventArgs e)
        {
            insertDate();
            Response.Redirect(Request.RawUrl);
            ClearForm();
        }



        protected void btn_delete_Click(object sender, EventArgs e)
        {

        }



        protected void btn_serch_Click1(object sender, EventArgs e)
        {
            searchData();
        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void btn_update_Click(object sender, EventArgs e)
        {
            updateData();
            userGDV(); // refresh GridView
            Label1.Text = "Xogta waa la cusbooneysiiyay";
            ClearForm();
        }
        void ClearForm()
        {
            txtuserID.Text = "";
            txtfullname.Text = "";
            txtuser.Text = ""; txtpassword.Attributes["value"] = "";
            txtpassword.Text = "";
            txtdate.Text = "";
            ddl.SelectedIndex = 0;

            btn_register.Visible = true;
            btn_update.Visible = false;
            btn_delete.Visible = false;

            Label1.Text = "";
        }

    }
}
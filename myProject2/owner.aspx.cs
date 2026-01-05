using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;

namespace myProject2
{
    public partial class owner : System.Web.UI.Page
    {
        String con = "server=localhost; user id=root; password=;database=vehicle_registration_db";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user_id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                userGDV();
                fillComboBox();
                LoadUserProfile();

                btn_delete.Visible = false;
                btn_update.Visible = false;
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

                string sql = "SELECT address_id, Distract FROM addresses";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddl.DataSource = dt;
                ddl.DataTextField = "Distract";      // Waxa la arkayo
                ddl.DataValueField = "address_id";   // FK-ga la dirayo
                ddl.DataBind();

                ddl.Items.Insert(0, new ListItem("Select Address", "0"));
            }
        }

        public void insertDate()
        {
            if (ddl.SelectedValue == "0")
            {
                Label1.Text = "Fadlan dooro Address sax ah";
                return;
            }

            using (MySqlConnection co = new MySqlConnection(con))
            {
                co.Open();

                string query = @"INSERT INTO owners
        (full_name, phone, owner_Red_date, address_id)
        VALUES (@fullname, @phone, @date, @address_id)";

                MySqlCommand cmd = new MySqlCommand(query, co);
                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtphone.Text.Trim());
                cmd.Parameters.AddWithValue("@date", DateTime.Parse(txtdate.Text));
                cmd.Parameters.AddWithValue("@address_id", int.Parse(ddl.SelectedValue));

                cmd.ExecuteNonQuery();
            }

            Label1.Text = "Xogta si guul leh ayaa loo keydiyay ✅";
        }

        public void updateData()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String updateQyery = "update owners set full_name='" + txtfullname.Text + "', phone='" + txtphone.Text + "', owner_Red_date='" + txtdate.Text + "', address_id='" + ddl.SelectedValue
 + "' where owner_id='" + txtuserID.Text + "'";
            MySqlCommand msc = new MySqlCommand(updateQyery, co);
            msc.ExecuteNonQuery();
            co.Close();
            Label1.Text = "Xogtan Si guul leh Ayaa Loo Cusbooneysiiyay";
        }
        void LoadUser(int id)
        {
            MySqlConnection co = new MySqlConnection(con);
            string q = "SELECT * FROM owners WHERE owner_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtfullname.Text = dr["full_Name"].ToString();
                txtphone.Text = dr["phone"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["owner_Red_date"]).ToString("yyyy-MM-dd");
                ddl.SelectedValue = dr["address_id"].ToString();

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
                searchData(id);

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
            string q = "DELETE FROM owners WHERE owner_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            cmd.ExecuteNonQuery();
            co.Close();
        }
        public void userGDV()
        {
            MySqlConnection co = new MySqlConnection(con);

            string query = @"SELECT o.owner_id,o.full_name,o.phone,o.owner_Red_date, ad.Distract FROM owners o , addresses ad WHERE ad.address_id=o.address_id";

            MySqlCommand cmd = new MySqlCommand(query, co);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView2.DataSource = dt;
            GridView2.DataBind();
        }
        public void searchData(int id)
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String insertQyery = "Select * from owners where owner_id=@id";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            msc.Parameters.AddWithValue("@id", id);
            MySqlDataReader dr;
            dr = msc.ExecuteReader();
            if (dr.Read())
            {
                txtfullname.Text = dr["full_Name"].ToString();
                txtphone.Text = dr["phone"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["owner_Red_date"]).ToString("yyyy-MM-dd");
                ddl.SelectedValue = dr["address_id"].ToString();

                txtuserID.Text = id.ToString();
            }
            else
            {
                Label1.Text = "Lama Soo helin Qofkaan";
            }
            co.Close();
            btn_update.Visible = true;
            btn_register.Visible = false;

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop",
       "$('#addUserModal').modal('show');", true);

        }
        protected void btn_register_Click(object sender, EventArgs e)
        {
            insertDate();
            userGDV();
            Response.Redirect(Request.RawUrl);
            ClearForm();
        }
        protected void btn_serch_Click1(object sender, EventArgs e)
        {
            //searchData(int id);
        }
        protected void btn_update_Click(object sender, EventArgs e)
        {
            updateData();
            userGDV(); // refresh GridView
            Label1.Text = "Xogta waa la cusbooneysiiyay";
            ClearForm();
        }
        protected void btn_delete_Click(object sender, EventArgs e)
        {

        }
        void ClearForm()
        {
            txtuserID.Text = "";
            txtfullname.Text = "";
            txtdate.Text = "";
            ddl.SelectedIndex = 0;

            btn_register.Visible = true;
            btn_update.Visible = false;
            btn_delete.Visible = false;

            Label1.Text = "";
        }
    }
}
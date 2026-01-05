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
    public partial class regis : System.Web.UI.Page
    {
        String con = "server=localhost; user id=root; password=;database=vehicle_registration_db";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                fillComboBox1();
                fillComboBox2();
                fillComboBox3();
                userGDV();
                btn_delete.Visible = false;
                btn_update.Visible = false;
            }    // 1. Hubi Session-ka (marka hore)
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
        private void fillComboBox1()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT vehicle_id , plate_number FROM vehicles";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl1.DataSource = cmd.ExecuteReader();
                ddl1.DataTextField = "plate_number";
                ddl1.DataValueField = "vehicle_id";
                ddl1.DataBind();
                ddl1.Items.Insert(0, new ListItem("Select Vehicle Number", ""));
            }
        }
        private void fillComboBox2()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT office_id , office_name FROM offices";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl2.DataSource = cmd.ExecuteReader();
                ddl2.DataTextField = "office_name";
                ddl2.DataValueField = "office_id";
                ddl2.DataBind();
                ddl2.Items.Insert(0, new ListItem("Select Office Name", ""));
            }
        }
        private void fillComboBox3()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT status_id , status_name FROM registration_status";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl3.DataSource = cmd.ExecuteReader();
                ddl3.DataTextField = "status_name";
                ddl3.DataValueField = "status_id";
                ddl3.DataBind();
                ddl3.Items.Insert(0, new ListItem("Select Status Name", ""));
            }
        }
        public void insertDate()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String insertQyery = "insert registrations values(null,'" + ddl1.SelectedValue + "', '" + ddl2.SelectedValue + "', '" + txtdate1.Text + "', '" + txtdate1.Text + "','" + ddl3.SelectedValue + "')";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            msc.ExecuteNonQuery();
            co.Close();

            Label1.Text = "Xogtan Si guul leh Ayaa Loo Keediyay";
        }

        public void updateData()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String updateQyery = "update registrations set vehicle_id='" + ddl1.SelectedValue + "', office_id='" + ddl2.SelectedValue + "', registration_date='" + txtdate1.Text + "', expiry_date='" + txtdate1.Text + "',status_id='" + ddl3.SelectedValue + "' where registration_id='" + txtuserID.Text + "'";
            MySqlCommand msc = new MySqlCommand(updateQyery, co);
            msc.ExecuteNonQuery();
            co.Close();
            Label1.Text = "Xogtan Si guul leh Ayaa Loo Cusbooneysiiyay";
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
            string q = "DELETE FROM registrations WHERE registration_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            cmd.ExecuteNonQuery();
            co.Close();
        }
        public void userGDV()
        {
            MySqlConnection co = new MySqlConnection(con);

            string query = @"SELECT r.registration_id , v.plate_number , o.office_name , registration_date , expiry_date , rs.status_name from registrations r , vehicles v , offices o , registration_status rs WHERE v.vehicle_id=r.vehicle_id and o.office_id=r.office_id and rs.status_id=r.status_id ORDER BY r.registration_id DESC";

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
            String insertQyery = "Select * from registrations where registration_id='" + id + "'";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);

            msc.Parameters.AddWithValue("@id", id);


            MySqlDataReader dr;
            dr = msc.ExecuteReader();
            if (dr.Read())
            {

                ddl1.SelectedValue = dr["vehicle_id"].ToString();
                ddl2.SelectedValue = dr["office_id"].ToString();
                txtdate1.Text = Convert.ToDateTime(dr["registration_date"]).ToString("yyyy-MM-dd");
                txtdate2.Text = Convert.ToDateTime(dr["expiry_date"]).ToString("yyyy-MM-dd");
                ddl3.SelectedValue = dr["status_id"].ToString();

                txtuserID.Text = id.ToString();



            }
            else
            {
                Label1.Text = "Lama Soo helin Qofkaan";
            }
            co.Close();
            btn_update.Visible = true;
            btn_delete.Visible = false;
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
        protected void btn_serch_Click1(object sender, EventArgs e)
        {

        }
        protected void btn_update_Click(object sender, EventArgs e)
        {
            updateData();
            Label1.Text = "Xogta waa la cusbooneysiiyay";
            userGDV(); // refresh GridView
            ClearForm();
        }
        protected void btn_delete_Click(object sender, EventArgs e)
        {

        }
        void ClearForm()
        {
            txtuserID.Text = "";
            ddl1.SelectedIndex = 0;
            ddl2.SelectedIndex = 0;
            ddl3.SelectedIndex = 0;


            btn_register.Visible = true;
            btn_update.Visible = false;
            btn_delete.Visible = false;

            Label1.Text = "";
        }
    }
}
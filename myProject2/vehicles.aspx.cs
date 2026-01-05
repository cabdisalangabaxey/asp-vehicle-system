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
    public partial class vehicles : System.Web.UI.Page
    {
        String con = "server=localhost; user id=root; password=;database=vehicle_registration_db";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillComboBox1();
                fillComboBox2();
                fillComboBox3();
                fillComboBox4();
                fillComboBox5();

                userGDV();
                btn_delete.Visible = false;
                btn_update.Visible = false;
            }
            if (Session["user_id"] == null)
            {
                Response.Redirect("login.aspx");
            }

            if (!IsPostBack)
            {
                // Hubi haddii session jiro
                if (!IsPostBack)
                {
                    if (Session["Username"] != null)
                    {
                        lblUsername.Text = Session["Username"].ToString();
                        lblEmail.Text = Session["Email"]?.ToString() ?? "";
                        lblFullname.Text = Session["Fullname"]?.ToString() ?? "";
                    }
                    else
                    {
                        // Haddii session-ka maqan yahay → redirect login
                        Response.Redirect("login.aspx");
                    }
                }
            }
        }
        private void fillComboBox1()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT owner_id , full_name FROM owners";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl1.DataSource = cmd.ExecuteReader();
                ddl1.DataTextField = "full_name";
                ddl1.DataValueField = "owner_id";
                ddl1.DataBind();
                ddl1.Items.Insert(0, new ListItem("Select Owner", ""));
            }
        }
        private void fillComboBox2()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT type_id , type_name FROM vehicle_types";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl2.DataSource = cmd.ExecuteReader();
                ddl2.DataTextField = "type_name";
                ddl2.DataValueField = "type_id";
                ddl2.DataBind();
                ddl2.Items.Insert(0, new ListItem("Select vehicle_types", ""));
            }
        }
        private void fillComboBox3()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT brand_id , brand_name FROM vehicle_brands";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl3.DataSource = cmd.ExecuteReader();
                ddl3.DataTextField = "brand_name";
                ddl3.DataValueField = "brand_id";
                ddl3.DataBind();
                ddl3.Items.Insert(0, new ListItem("Select vehicle_brands", ""));
            }
        }
        private void fillComboBox4()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT model_id , model_name FROM vehicle_models";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl4.DataSource = cmd.ExecuteReader();
                ddl4.DataTextField = "model_name";
                ddl4.DataValueField = "model_id";
                ddl4.DataBind();
                ddl4.Items.Insert(0, new ListItem("Select vehicle_models", ""));
            }
        }
        private void fillComboBox5()
        {
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string sql = "SELECT color_id , color_name FROM vehicle_colors";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                ddl5.DataSource = cmd.ExecuteReader();
                ddl5.DataTextField = "color_name";
                ddl5.DataValueField = "color_id";
                ddl5.DataBind();
                ddl5.Items.Insert(0, new ListItem("Select vehicle_colors", ""));
            }
        }
        public void insertDate()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String insertQyery = "insert vehicles values(null,'" + txtplatenum.Text + "','" + ddl1.SelectedValue + "','" + ddl2.SelectedValue + "','" + ddl3.SelectedValue + "','" + ddl4.SelectedValue + "','" + ddl5.SelectedValue + "','" + txtdate.Text + "')";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            msc.ExecuteNonQuery();
            co.Close();

            Label1.Text = "Xogtan Si guul leh Ayaa Loo Keediyay";
        }

        public void updateData()
        {
            MySqlConnection co = new MySqlConnection(con);
            co.Open();
            String updateQyery =
     "UPDATE vehicles SET " +
     "plate_number='" + txtplatenum.Text + "', " +
     "owner_id='" + ddl1.SelectedValue + "', " +
     "brand_id='" + ddl3.SelectedValue + "', " +
     "model_id='" + ddl4.SelectedValue + "', " +
     "color_id='" + ddl5.SelectedValue + "', " +
     "color_id='" + ddl1.SelectedValue + "', " +
     "manufacture_year='" + txtdate.Text + "' " +
     "WHERE vehicle_id='" + txtuserID.Text + "'";

            MySqlCommand msc = new MySqlCommand(updateQyery, co);
            msc.ExecuteNonQuery();
            co.Close();
            Label1.Text = "Xogtan Si guul leh Ayaa Loo Cusbooneysiiyay";
        }
        void LoadUser(int id)
        {
            MySqlConnection co = new MySqlConnection(con);
            string q = "SELECT * FROM vehicles WHERE vehicle_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtplatenum.Text = dr["plate_number"].ToString();
                ddl1.SelectedValue = dr["owner_id"].ToString();
                ddl2.SelectedValue = dr["type_id"].ToString();
                ddl3.SelectedValue = dr["brand_id"].ToString();
                ddl4.SelectedValue = dr["model_id"].ToString();
                ddl5.SelectedValue = dr["color_id"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["manufacture_year"]).ToString("yyyy-MM-dd");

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
            string q = "DELETE FROM vehicles WHERE vehicle_id=@id";

            MySqlCommand cmd = new MySqlCommand(q, co);
            cmd.Parameters.AddWithValue("@id", id);

            co.Open();
            cmd.ExecuteNonQuery();
            co.Close();
        }
        public void userGDV()
        {
            MySqlConnection co = new MySqlConnection(con);

            string query = @"SELECT v.vehicle_id , v.plate_number , o.full_name , vt.type_name , vb.brand_name , vm.model_name , vc.color_name , v.manufacture_year from vehicles v , owners o, vehicle_types  vt , vehicle_brands vb , vehicle_models vm , vehicle_colors vc where o.owner_id=v.owner_id and vt.type_id=v.type_id and vb.brand_id=v.brand_id and vm.model_id=v.model_id and vc.color_id=v.color_id  ORDER BY v.vehicle_id DESC";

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
            String insertQyery = "Select * from vehicles where vehicle_id='" + txtuserID.Text + "'";
            MySqlCommand msc = new MySqlCommand(insertQyery, co);
            MySqlDataReader dr;
            dr = msc.ExecuteReader();
            if (dr.Read())
            {
                txtplatenum.Text = dr["full_Name"].ToString();
                ddl1.SelectedValue = dr["address_id"].ToString();
                ddl2.SelectedValue = dr["address_id"].ToString();
                ddl3.SelectedValue = dr["address_id"].ToString();
                ddl4.SelectedValue = dr["address_id"].ToString();
                ddl5.SelectedValue = dr["address_id"].ToString();
                txtdate.Text = Convert.ToDateTime(dr["owner_Red_date"]).ToString("yyyy-MM-dd");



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
        protected void btn_serch_Click1(object sender, EventArgs e)
        {
            searchData();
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
            txtplatenum.Text = "";
            txtdate.Text = "";
            ddl1.SelectedIndex = 0;
            ddl2.SelectedIndex = 0;
            ddl3.SelectedIndex = 0;
            ddl4.SelectedIndex = 0;
            ddl5.SelectedIndex = 0;


            btn_register.Visible = true;
            btn_update.Visible = false;
            btn_delete.Visible = false;

            Label1.Text = "";
        }
    }

}
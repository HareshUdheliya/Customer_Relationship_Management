using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.Design;


namespace CRM_PROJECT
{
    public partial class Leads : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;

        string conStr = ConfigurationManager.ConnectionStrings["dbConStr"].ConnectionString;
        private CrystalDecisions.CrystalReports.Engine.ReportDocument cr = new LeadsReport();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                fillDropdowns();

                if (!isAdmin())
                {
                    setDropdown(ddlAssignedTo, Session["UserId"].ToString());
                    ddlAssignedTo.Enabled = false;
                }

                fillGrid();
            }
        }

        void getcon()
        {
            con = new SqlConnection(conStr);
            con.Open();
        }
        string fix(string s)
        {
            return s.Trim().Replace("'", "''");
        }

        bool isAdmin()
        {
            if (Session["Role"] == null) return false;
            return Session["Role"].ToString().ToLower() == "admin";
        }

        void runQuery(string query)
        {
            con = new SqlConnection(conStr);
            cmd = new SqlCommand(query, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        int getCount(string query)
        {
            con = new SqlConnection(conStr);
            cmd = new SqlCommand(query, con);
            con.Open();
            int n = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return n;
        }

        void showMsg(string msg, string type)
        {
            litMsg.Text = "<div class='alert alert-" + type + " alert-dismissible' role='alert'>" + msg
                + "<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }

        void logActivity(string text)
        {
            string user = "System";
            if (Session["UserName"] != null) user = Session["UserName"].ToString();
            runQuery("insert into ActivityLog (UserName, Action) values ('" + fix(user) + "', '" + fix(text) + "')");
        }

        bool canAccess(int id)
        {
            if (isAdmin()) return true;
            string uid = Session["UserId"].ToString();
            int n = getCount("select count(*) from Leads l where l.Id = " + id + " and l.AssignedTo = " + uid + "");
            return n > 0;
        }

        string ownerId(DropDownList ddl)
        {
            if (isAdmin()) return ddl.SelectedValue;
            return Session["UserId"].ToString();
        }

        string num(string s)
        {
            if (s.Trim() == "") return "0";
            return s.Trim();
        }

        bool isNum(string s)
        {
            decimal d;
            if (s.Trim() == "") return true;
            return decimal.TryParse(s.Trim(), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out d);
        }

        void setDropdown(DropDownList ddl, string value)
        {
            ddl.ClearSelection();
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null) item.Selected = true;
        }


        void fillDropdowns()
        {
            string sql;

            sql = "select Id, FullName from Users order by FullName";
            if (!isAdmin())
                sql = "select Id, FullName from Users where Id = " + Session["UserId"].ToString();

            con = new SqlConnection(conStr);
            da = new SqlDataAdapter(sql, con);
            ds = new DataSet();
            da.Fill(ds);
            ddlAssignedTo.DataSource = ds;
            ddlAssignedTo.DataTextField = "FullName";
            ddlAssignedTo.DataValueField = "Id";
            ddlAssignedTo.DataBind();
            ddlAssignedTo.Items.Insert(0, new ListItem("-- Unassigned --", "0"));

        }

        void fieldClear()
        {
            txtLeadName.Text = "";
            txtCompany.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            ddlSource.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtValue.Text = "";
            if (isAdmin())
                ddlAssignedTo.SelectedIndex = 0;
            else
                setDropdown(ddlAssignedTo, Session["UserId"].ToString());

            ViewState["id"] = null;
            lblFormTitle.Text = "Add New Lead";
            btnSave.Text = "<i class='bx bx-save me-1'></i>Save Lead";
        }

        void fillGrid()
        {
            string search = fix(txtSearch.Text);
            string uid = Session["UserId"].ToString();
            string where = "";
            if (!isAdmin())
                where = "(l.AssignedTo = " + uid + ")";

            string query = "select l.*, u.FullName as AssignedName from Leads l left join Users u on l.AssignedTo = u.Id";

            if (search != "")
            {
                if (where != "")
                    where += " and ";
                where += "(l.LeadName like '%" + search + "%' or l.Company like '%" + search + "%' or l.Email like '%" + search + "%' or l.Phone like '%" + search + "%' or l.Source like '%" + search + "%' or l.Status like '%" + search + "%')";
            }

            if (where != "")
                query += " where " + where;

            query += " order by l.Id desc";

            con = new SqlConnection(conStr);
            da = new SqlDataAdapter(query, con);
            ds = new DataSet();
            da.Fill(ds);

            gv.DataSource = ds;
            gv.DataBind();

            litTotal.Text = ds.Tables[0].Rows.Count.ToString();
        }

        void fillData(int id)
        {
            con = new SqlConnection(conStr);
            da = new SqlDataAdapter("select * from Leads where Id = " + id, con);
            ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                txtLeadName.Text = row["LeadName"].ToString();
                txtCompany.Text = row["Company"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtPhone.Text = row["Phone"].ToString();
                setDropdown(ddlSource, row["Source"].ToString());
                setDropdown(ddlStatus, row["Status"].ToString());
                txtValue.Text = row["Value"].ToString();
                setDropdown(ddlAssignedTo, row["AssignedTo"].ToString());
            }
        }


        bool validateForm()
        {
            if (txtLeadName.Text.Trim() == "")
            {
                showMsg("Lead Name is required.", "warning");
                return false;
            }
            if (!isNum(txtValue.Text))
            {
                showMsg("Expected Value (Rs.) must be a valid number.", "warning");
                return false;
            }

            return true;
        }

        void insertData()
        {
            string query = "insert into Leads (LeadName, Company, Email, Phone, Source, Status, Value, AssignedTo) values ("
                + "'" + fix(txtLeadName.Text) + "'" + ", "
                + "'" + fix(txtCompany.Text) + "'" + ", "
                + "'" + fix(txtEmail.Text) + "'" + ", "
                + "'" + fix(txtPhone.Text) + "'" + ", "
                + "'" + fix(ddlSource.SelectedValue) + "'" + ", "
                + "'" + fix(ddlStatus.SelectedValue) + "'" + ", "
                + num(txtValue.Text) + ", "
                + ownerId(ddlAssignedTo)
                + ")";

            runQuery(query);
            logActivity("Added lead: " + txtLeadName.Text);
        }

        void updateData()
        {
            string query = "update Leads set "
                + "LeadName='" + fix(txtLeadName.Text) + "'" + ", "
                + "Company='" + fix(txtCompany.Text) + "'" + ", "
                + "Email='" + fix(txtEmail.Text) + "'" + ", "
                + "Phone='" + fix(txtPhone.Text) + "'" + ", "
                + "Source='" + fix(ddlSource.SelectedValue) + "'" + ", "
                + "Status='" + fix(ddlStatus.SelectedValue) + "'" + ", "
                + "Value=" + num(txtValue.Text) + ", "
                + "AssignedTo=" + ownerId(ddlAssignedTo)
                + " where Id = " + ViewState["id"];

            runQuery(query);
            logActivity("Updated lead: " + txtLeadName.Text);
        }

        void deleteData(int id)
        {
            runQuery("delete from Leads where Id = " + id);
            logActivity("Deleted lead ID " + id);

            if (ViewState["id"] != null && ViewState["id"].ToString() == id.ToString())
                fieldClear();

            fillGrid();
            showMsg("Lead deleted successfully.", "success");
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validateForm())
                    return;

                if (ViewState["id"] == null)
                {
                    insertData();
                    showMsg("Lead added successfully.", "success");
                }
                else
                {
                    updateData();
                    showMsg("Lead updated successfully.", "success");
                }

                fieldClear();
                fillGrid();
            }
            catch (Exception ex)
            {
                showMsg("Error: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            fieldClear();
            litMsg.Text = "";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            fillGrid();
        }

        protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                if (!canAccess(id))
                {
                    showMsg("You can only manage your own records.", "warning");
                    return;
                }

                if (e.CommandName == "cmd_edt")
                {
                    ViewState["id"] = id;
                    fillData(id);
                    lblFormTitle.Text = "Edit Lead (ID " + id + ")";
                    btnSave.Text = "<i class='bx bx-save me-1'></i>Update Lead";
                    litMsg.Text = "";
                }
                else if (e.CommandName == "cmd_dlt")
                {
                    deleteData(id);
                }
                else if (e.CommandName == "cmd_convert")
                {
                    runQuery("insert into Customers (FullName, Company, Email, Phone, City, Status, AssignedTo) select LeadName, Company, Email, Phone, '', 'Active', AssignedTo from Leads where Id = " + id + "");
                    runQuery("update Leads set Status = 'Won' where Id = " + id + "");
                    logActivity("Converted lead to customer, lead ID " + id);
                    fillGrid();
                    showMsg("Lead converted to customer successfully.", "success");
                }
            }
            catch (Exception ex)
            {
                showMsg("Error: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }


        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            getcon();

            da = new SqlDataAdapter("select * from Leads", con);
            ds = new DataSet();

            da.Fill(ds);

            string s = Server.MapPath("~/Leads_Report.xml");

            ds.WriteXmlSchema(s);



            string path = Server.MapPath("~/LeadsReport.rpt");
            cr.Load(path);
            cr.SetDataSource(ds.Tables[0]);
            cr.Refresh();
            CrystalReportViewer1.ReportSource = cr;
            cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat,
            Response, true, "Leads_Report");

            con.Close();
        }
    }
}
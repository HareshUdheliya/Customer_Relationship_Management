using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CRM_PROJECT
{
    public partial class Pipeline : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;

        string conStr = ConfigurationManager.ConnectionStrings["dbConStr"].ConnectionString;

        // the stages in order (left to right on the board)
        string[] stages = { "New", "Contacted", "Qualified", "Proposal", "Won", "Lost" };
        string[] icons = { "bx-star", "bx-phone-call", "bx-check-shield", "bx-file", "bx-trophy", "bx-x-circle" };
        string[] colors = { "#696cff", "#ff9f43", "#00bad1", "#9b59b6", "#28c76f", "#ea5455" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // the arrows on the cards are links like  Pipeline.aspx?move=5&to=Qualified
            if (Request.QueryString["move"] != null)
            {
                doMove();
                return;
            }

            if (Request.QueryString["convert"] != null)
            {
                doConvert();
                return;
            }

            // message saved by doMove / doConvert before the redirect
            if (Session["PipeMsg"] != null)
            {
                litMsg.Text = Session["PipeMsg"].ToString();
                Session["PipeMsg"] = null;
            }

            loadBoard();
        }

        // ---------------------------------------------------------------
        // helper methods
        // ---------------------------------------------------------------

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

        void logActivity(string text)
        {
            string user = "System";
            if (Session["UserName"] != null) user = Session["UserName"].ToString();
            runQuery("insert into ActivityLog (UserName, Action) values ('" + fix(user) + "', '" + fix(text) + "')");
        }

        // is this lead allowed for the logged in user?
        bool canAccess(int id)
        {
            if (isAdmin()) return true;
            string uid = Session["UserId"].ToString();
            return getCount("select count(*) from Leads where Id = " + id + " and AssignedTo = " + uid) > 0;
        }

        void goBack(string msg, string type)
        {
            Session["PipeMsg"] = "<div class='alert alert-" + type + " alert-dismissible' role='alert'>" + msg
                + "<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";

            // redirect to the clean address so refresh (F5) does not repeat the action
            Response.Redirect("Pipeline.aspx");
        }

        // ---------------------------------------------------------------
        // move lead to another stage
        // ---------------------------------------------------------------

        void doMove()
        {
            int id;
            string to = Request.QueryString["to"];

            if (!int.TryParse(Request.QueryString["move"], out id) || to == null)
            {
                goBack("Invalid request.", "danger");
                return;
            }

            // only allow real stage names (this also keeps the query safe)
            if (Array.IndexOf(stages, to) < 0)
            {
                goBack("Invalid stage.", "danger");
                return;
            }

            if (!canAccess(id))
            {
                goBack("You can only move your own leads.", "warning");
                return;
            }

            runQuery("update Leads set Status = '" + to + "' where Id = " + id);
            logActivity("Moved lead ID " + id + " to " + to);
            goBack("Lead moved to <strong>" + to + "</strong>.", "success");
        }

        // ---------------------------------------------------------------
        // convert a won lead into a customer
        // ---------------------------------------------------------------

        void doConvert()
        {
            int id;

            if (!int.TryParse(Request.QueryString["convert"], out id))
            {
                goBack("Invalid request.", "danger");
                return;
            }

            if (!canAccess(id))
            {
                goBack("You can only convert your own leads.", "warning");
                return;
            }

            // do not create the same customer twice
            int exists = getCount("select count(*) from Customers c, Leads l where l.Id = " + id
                + " and c.FullName = l.LeadName and isnull(c.Company, '') = isnull(l.Company, '')");

            if (exists > 0)
            {
                goBack("This lead is already a customer.", "warning");
                return;
            }

            runQuery("insert into Customers (FullName, Company, Email, Phone, City, Status, AssignedTo) "
                + "select LeadName, Company, Email, Phone, '', 'Active', AssignedTo from Leads where Id = " + id);

            logActivity("Converted lead ID " + id + " to customer (pipeline)");
            goBack("Lead converted to customer. See it in the Customers page.", "success");
        }

        // ---------------------------------------------------------------
        // build the board
        // ---------------------------------------------------------------

        void loadBoard()
        {
            string query = "select l.*, u.FullName as OwnerName from Leads l left join Users u on l.AssignedTo = u.Id";

            if (!isAdmin())
                query += " where l.AssignedTo = " + Session["UserId"].ToString();

            query += " order by l.Id desc";

            con = new SqlConnection(conStr);
            da = new SqlDataAdapter(query, con);
            ds = new DataSet();
            da.Fill(ds);

            DataTable dt = ds.Tables[0];
            decimal openValue = 0;

            // one row per stage = one column of the board
            DataTable board = new DataTable();
            board.Columns.Add("Stage");
            board.Columns.Add("Icon");
            board.Columns.Add("Color");
            board.Columns.Add("Count", typeof(int));
            board.Columns.Add("SumText");

            for (int i = 0; i < stages.Length; i++)
            {
                DataRow[] rows = dt.Select("Status = '" + stages[i] + "'");

                decimal sum = 0;
                foreach (DataRow r in rows)
                    sum += Convert.ToDecimal(r["Value"]);

                // value of leads that are still open (not Won / Lost)
                if (stages[i] != "Won" && stages[i] != "Lost")
                    openValue += sum;

                board.Rows.Add(stages[i], icons[i], colors[i], rows.Length, sum.ToString("N0"));
            }

            // extra display columns used by the card template
            dt.Columns.Add("Color");
            dt.Columns.Add("ValueText");
            dt.Columns.Add("OwnerText");
            foreach (DataRow r in dt.Rows)
            {
                int idx = Array.IndexOf(stages, r["Status"].ToString());
                r["Color"] = idx >= 0 ? colors[idx] : colors[0];
                r["ValueText"] = Convert.ToDecimal(r["Value"]).ToString("N0");
                string owner = r["OwnerName"].ToString();
                r["OwnerText"] = owner == "" ? "Unassigned" : owner;
            }
            boardData = dt;

            rptBoard.DataSource = board;
            rptBoard.DataBind();

            litTotalValue.Text = openValue.ToString("N0");
        }

        DataTable boardData;

        // fills the lead cards of one stage column
        protected void rptBoard_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != System.Web.UI.WebControls.ListItemType.Item &&
                e.Item.ItemType != System.Web.UI.WebControls.ListItemType.AlternatingItem)
                return;

            int index = e.Item.ItemIndex;   // position of this stage in the stages array

            DataView dv = new DataView(boardData, "Status = '" + stages[index] + "'", "", DataViewRowState.CurrentRows);

            System.Web.UI.WebControls.Repeater rptCards = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptCards");
            rptCards.DataSource = dv;
            rptCards.DataBind();

            e.Item.FindControl("phEmpty").Visible = (dv.Count == 0);

            for (int n = 0; n < rptCards.Items.Count; n++)
            {
                System.Web.UI.WebControls.RepeaterItem card = rptCards.Items[n];
                DataRowView row = dv[n];
                string id = row["Id"].ToString();

                card.FindControl("phCompany").Visible = row["Company"].ToString() != "";
                card.FindControl("phSource").Visible = row["Source"].ToString() != "";

                // action row : previous stage, next stage, won, lost, convert, re-open
                System.Web.UI.WebControls.HyperLink prev = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlPrev");
                System.Web.UI.WebControls.HyperLink next = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlNext");
                System.Web.UI.WebControls.HyperLink won = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlWon");
                System.Web.UI.WebControls.HyperLink lost = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlLost");
                System.Web.UI.WebControls.HyperLink convert = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlConvert");
                System.Web.UI.WebControls.HyperLink reopen = (System.Web.UI.WebControls.HyperLink)card.FindControl("hlReopen");

                prev.Visible = (index > 0 && index <= 4);
                if (prev.Visible)
                {
                    prev.NavigateUrl = "~/Pipeline.aspx?move=" + id + "&to=" + stages[index - 1];
                    prev.ToolTip = "Move to " + stages[index - 1];
                }

                next.Visible = (index < 3);
                if (next.Visible)
                {
                    next.NavigateUrl = "~/Pipeline.aspx?move=" + id + "&to=" + stages[index + 1];
                    next.ToolTip = "Move to " + stages[index + 1];
                }

                won.Visible = (index == 3);
                won.NavigateUrl = "~/Pipeline.aspx?move=" + id + "&to=Won";

                lost.Visible = (index <= 3);
                lost.NavigateUrl = "~/Pipeline.aspx?move=" + id + "&to=Lost";

                convert.Visible = (index == 4);
                convert.NavigateUrl = "~/Pipeline.aspx?convert=" + id;
                convert.Attributes["onclick"] = "return confirm('Convert this lead into a customer?');";

                reopen.Visible = (index == 5);
                reopen.NavigateUrl = "~/Pipeline.aspx?move=" + id + "&to=New";
            }
        }
    }
}
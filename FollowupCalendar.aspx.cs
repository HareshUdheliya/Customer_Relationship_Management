using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM_PROJECT
{
    public partial class FollowupCalendar : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;

        string conStr = ConfigurationManager.ConnectionStrings["dbConStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // start with the current month
                ViewState["month"] = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                drawAll();
            }
        }

        // ---------------------------------------------------------------
        // helper methods
        // ---------------------------------------------------------------

        bool isAdmin()
        {
            if (Session["Role"] == null) return false;
            return Session["Role"].ToString().ToLower() == "admin";
        }

        DataSet getData(string query)
        {
            con = new SqlConnection(conStr);
            da = new SqlDataAdapter(query, con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        // extra condition so a normal user sees only his own customers' follow-ups
        string scope()
        {
            if (isAdmin()) return "";
            return " and f.CustomerId in (select Id from Customers where AssignedTo = " + Session["UserId"].ToString() + ")";
        }

        string modeIcon(string mode)
        {
            if (mode == "Call") return "bx-phone";
            if (mode == "Email") return "bx-envelope";
            if (mode == "Meeting") return "bx-group";
            return "bx-chat";
        }

        string sqlDate(DateTime d)
        {
            return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // ---------------------------------------------------------------
        // draw everything
        // ---------------------------------------------------------------

        void drawAll()
        {
            drawCalendar();
            drawToday();
            drawOverdue();
        }

        void drawCalendar()
        {
            DateTime first = (DateTime)ViewState["month"];
            DateTime next = first.AddMonths(1);
            int daysInMonth = DateTime.DaysInMonth(first.Year, first.Month);
            int startColumn = (int)first.DayOfWeek;   // Sunday = 0 ... Saturday = 6

            litMonth.Text = first.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

            DataSet d = getData("select f.Id, f.CustomerId, f.FollowupDate, f.Mode, f.Status, c.FullName "
                + "from Followups f left join Customers c on f.CustomerId = c.Id "
                + "where f.FollowupDate >= '" + sqlDate(first) + "' and f.FollowupDate < '" + sqlDate(next) + "'"
                + scope() + " order by f.Id");

            // follow-ups of every day (index 1 to 31)
            System.Collections.Generic.List<DataRow>[] dayRows = new System.Collections.Generic.List<DataRow>[32];
            for (int i = 0; i < 32; i++) dayRows[i] = new System.Collections.Generic.List<DataRow>();

            foreach (DataRow r in d.Tables[0].Rows)
                dayRows[Convert.ToDateTime(r["FollowupDate"]).Day].Add(r);

            Table tbl = new Table();
            tbl.CssClass = "cal-table";

            // header row : Sun ... Sat  (rendered inside <thead>)
            TableHeaderRow head = new TableHeaderRow();
            head.TableSection = TableRowSection.TableHeader;
            foreach (string dn in new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" })
            {
                TableHeaderCell th = new TableHeaderCell();
                th.Text = dn;
                head.Cells.Add(th);
            }
            tbl.Rows.Add(head);

            TableRow row = new TableRow();
            row.TableSection = TableRowSection.TableBody;
            tbl.Rows.Add(row);

            int cell = 0;

            // empty boxes before day 1
            for (int i = 0; i < startColumn; i++)
            {
                TableCell empty = new TableCell();
                empty.CssClass = "cal-empty";
                row.Cells.Add(empty);
                cell++;
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                if (cell % 7 == 0 && cell > 0)
                {
                    row = new TableRow();
                    row.TableSection = TableRowSection.TableBody;
                    tbl.Rows.Add(row);
                }

                TableCell td = new TableCell();
                td.CssClass = "cal-cell";
                if (first.AddDays(day - 1).Date == DateTime.Today)
                    td.CssClass += " cal-today";

                Panel num = new Panel();
                num.CssClass = "cal-num";
                num.Controls.Add(new LiteralControl(day.ToString()));
                td.Controls.Add(num);

                // show only 3 items per day, the rest as "+ more"
                for (int k = 0; k < dayRows[day].Count && k < 3; k++)
                {
                    DataRow r = dayRows[day][k];
                    string status = r["Status"].ToString();
                    string name = r["FullName"].ToString();
                    if (name == "") name = "Customer";

                    HyperLink chip = new HyperLink();
                    chip.CssClass = "cal-chip cal-" + status;
                    chip.NavigateUrl = "~/CustomerDetails.aspx?id=" + r["CustomerId"];
                    chip.ToolTip = r["Mode"] + " - " + name + " (" + status + ")";
                    chip.Controls.Add(new LiteralControl("<i class='bx " + modeIcon(r["Mode"].ToString()) + "'></i> " + Server.HtmlEncode(name)));
                    td.Controls.Add(chip);
                }

                if (dayRows[day].Count > 3)
                {
                    Panel more = new Panel();
                    more.CssClass = "cal-more";
                    more.Controls.Add(new LiteralControl("+ " + (dayRows[day].Count - 3) + " more"));
                    td.Controls.Add(more);
                }

                row.Cells.Add(td);
                cell++;
            }

            // empty boxes after the last day
            while (cell % 7 != 0)
            {
                TableCell empty = new TableCell();
                empty.CssClass = "cal-empty";
                row.Cells.Add(empty);
                cell++;
            }

            phCalendar.Controls.Clear();
            phCalendar.Controls.Add(tbl);
        }

        // small list used by "Today" and "Overdue" boxes
        void bindList(Repeater rpt, Panel emptyPanel, DataTable dt, bool showDate)
        {
            DataTable list = new DataTable();
            list.Columns.Add("CustomerId");
            list.Columns.Add("FullName");
            list.Columns.Add("Icon");
            list.Columns.Add("Sub");

            foreach (DataRow r in dt.Rows)
            {
                string sub = r["Mode"].ToString();
                if (showDate)
                {
                    int late = (DateTime.Today - Convert.ToDateTime(r["FollowupDate"]).Date).Days;
                    sub += " - " + late + " day(s) late";
                }
                list.Rows.Add(r["CustomerId"].ToString(), r["FullName"].ToString(), modeIcon(r["Mode"].ToString()), sub);
            }

            rpt.DataSource = list;
            rpt.DataBind();
            rpt.Visible = list.Rows.Count > 0;
            emptyPanel.Visible = list.Rows.Count == 0;
        }

        void drawToday()
        {
            DataSet d = getData("select f.CustomerId, f.FollowupDate, f.Mode, c.FullName "
                + "from Followups f inner join Customers c on f.CustomerId = c.Id "
                + "where f.Status = 'Pending' and f.FollowupDate = cast(GETDATE() as date)" + scope());

            bindList(rptToday, pnlTodayEmpty, d.Tables[0], false);
        }

        void drawOverdue()
        {
            DataSet d = getData("select top 8 f.CustomerId, f.FollowupDate, f.Mode, c.FullName "
                + "from Followups f inner join Customers c on f.CustomerId = c.Id "
                + "where f.Status = 'Pending' and f.FollowupDate < cast(GETDATE() as date)" + scope()
                + " order by f.FollowupDate");

            bindList(rptOverdue, pnlOverdueEmpty, d.Tables[0], true);
        }

        // ---------------------------------------------------------------
        // button events
        // ---------------------------------------------------------------

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            ViewState["month"] = ((DateTime)ViewState["month"]).AddMonths(-1);
            drawCalendar();
            drawToday();
            drawOverdue();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            ViewState["month"] = ((DateTime)ViewState["month"]).AddMonths(1);
            drawCalendar();
            drawToday();
            drawOverdue();
        }

        protected void btnToday_Click(object sender, EventArgs e)
        {
            ViewState["month"] = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            drawCalendar();
            drawToday();
            drawOverdue();
        }
    }
}
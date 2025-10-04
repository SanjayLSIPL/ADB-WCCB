using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Admin_FIPS_AdminDashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == null || Session["USERID"] == null)
        {
            Session.RemoveAll();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("../error.htm");
        }
        else
        {
            if (!Page.IsPostBack)
            {
                SaveCrawlingHistroy();
                BindDashboard();
            }
        }
    }
    private string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];
        return strIpAddress;
    }
    private void SaveCrawlingHistroy()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            System.Web.HttpBrowserCapabilities browser = Request.Browser;
            string UserID = Session["UserID"].ToString();
            string UserType = Session["USERTYPE"].ToString();
            string PageName = Page.AppRelativeVirtualPath;

            string hostName = System.Net.Dns.GetHostName();
            string clientIPAddress = IpAddress();
            string user_ipaddress = Request.ServerVariables["LOCAL_ADDR"];
            string browser_Type = browser.Type.ToString();
            string browser_name = browser.Browser.ToString();
            string browser_version = browser.Version.ToString();
            string is_win16 = browser.Win16.ToString();
            string is_win32 = browser.Win32.ToString();
            string Platform = browser.Platform.ToString();
            string supports = "Frames = " + browser.Frames + ",  "
             + "Tables = " + browser.Tables + ",  "
             + "Cookies = " + browser.Cookies + ",  "
             + "VBScript = " + browser.VBScript + ",  "
             + "JavaScript Version = " + browser.EcmaScriptVersion.ToString() + ",  "
             + "Java Applets = " + browser.JavaApplets + ",   "
             + "ActiveX Controls = " + browser.ActiveXControls + ". ";

            //------------Save Crawling History in DataBase----------------------------

            Client.Open();
            string RetVal = Client.InsertUpdateDetails(new Dictionary<string, string>() { 
                    { "Qtype", "1" },
                    { "UserID", UserID },
                    { "UserType", UserType },
                    { "PageName", PageName },
                    { "Hostname", hostName },
                    { "clientIpaddress", clientIPAddress },
                    { "ipconfig", user_ipaddress },
                    { "browser_Type", browser_Type },
                    { "browser_name", browser_name },
                    { "browser_version", browser_version },                    
                    { "is_win16", is_win16 },
                    { "is_win32", is_win32 },
                    { "Platform", Platform },
                    { "supports", supports },
            });
            Client.Close();
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private void BindDashboard()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "12" },
                { "UserID", Session["UserID"].ToString() },
                { "UserType", "ADMFIPS" } //Session["USERTYPE"].ToString() // Temp basis
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                //Bind Pie Chart
                string BindPieChart = getJson(dsdata.Tables[0]);

                string TotalRecommndation = "0";
                if (dsdata.Tables[0].Rows.Count > 0)
                {
                    TotalRecommndation = dsdata.Tables[0].Rows.Cast<DataRow>().Select(query => int.Parse(query[1].ToString())).Aggregate((a, b) => a + b).ToString();
                }
                ltPieHead.Text = "Total Products Analysed - " + TotalRecommndation;

                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Pie Chart", "GeneratePieChart('" + BindPieChart + "');", true);

                MakePieChartJS(dsdata.Tables[0]);

                //Bind HSCODE Table
                Grd_HSCODE.DataSource = dsdata.Tables[1];
                Grd_HSCODE.DataBind();

                //Bind 2nd Table
                Grd_PARAMETERS.DataSource = dsdata.Tables[2];
                Grd_PARAMETERS.DataBind();

                //Bind 3rd Table
                Grd_SAMLINGLOGIC.DataSource = dsdata.Tables[3];
                Grd_SAMLINGLOGIC.DataBind();

                //Bind 4th Table
                Grd_Alerts.DataSource = dsdata.Tables[4];
                Grd_Alerts.DataBind();
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private void MakePieChartJS(DataTable dtFIPS_REC_LOG)
    {
try
        {
        string ArrayofColors = dtFIPS_REC_LOG.Rows.Cast<DataRow>().Select(query => query[3].ToString()).Aggregate((a, b) => a + "," + b).ToString();

        //string ArrayofColors = "'#ff3333','#00cc00'";

        if (dtFIPS_REC_LOG.Rows.Count == 1 && dtFIPS_REC_LOG.Rows[0]["FIPS_RCMDN"].ToString() == "Y")
        {
            ArrayofColors = "'#ff3333'";
        }
        else if (dtFIPS_REC_LOG.Rows.Count == 1 && dtFIPS_REC_LOG.Rows[0]["FIPS_RCMDN"].ToString() == "N")
        {
            ArrayofColors = "'#00cc00'";
        }
        System.Text.StringBuilder strScript = new System.Text.StringBuilder();
        strScript.Append(@"<script src='../JS/canvasjs.min.js'/></script><script type='text/javascript'>
        window.onload = function () {
            CanvasJS.addColorSet('greenShades',
                [");
        strScript.Append(ArrayofColors + @"
                ]);

//DTA All CTM Holder Breakup
            var CanvasDivPieChart = new CanvasJS.Chart('DivPieChart',
            {
                colorSet: 'greenShades', 
                //height: 260,                            
                //width: 320,
                zoomEnabled: true,
                animationEnabled: true,
                legend: {
                    verticalAlign: 'middle', //center
                    horizontalAlign: 'right',
                    fontSize: 1,
                    fontFamily: 'calibri'
                },
                theme: 'theme1',
                data: [
                {
                    indexLabelFontSize: 14,
                    indexLabelFontFamily: 'calibri',
                    indexLabelFontColor: '#660033',
                    indexLabelLineColor: '#660033',
                    indexLabelPlacement: 'outside',
                    indexLabel: '{legendText} ({y})',
                    type: 'pie',
                    showInLegend: true,
                    toolTipContent: '{legendText} <br/> {y} <strong>(#percent%)</strong>',
                    dataPoints: [");

        for (int index = 0; index <= dtFIPS_REC_LOG.Rows.Count - 1; index++)
        {
            strScript.Append("{ y: " + dtFIPS_REC_LOG.Rows[index]["value"].ToString() + ", legendText: '" + dtFIPS_REC_LOG.Rows[index]["Name"].ToString() + "', exploded: true },");
        }
        strScript.Append(@" ]
                    }
                ]
            });
            CanvasDivPieChart.render();
            CanvasDivPieChart = {};
        }
    </script>");

        ltNewJS.Text = strScript.ToString().TrimEnd(',').Replace('*', '"');
}
catch (Exception)
        {
        }
    }
    public string getJson(DataTable dtRecord)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new
        System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row = null;
        foreach (DataRow dr in dtRecord.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtRecord.Columns)
            {
                row.Add(col.ColumnName.Trim(), dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }
    protected void Grd_Alerts_DataBound(object sender, EventArgs e)
    {
        GridView gvDocument = (GridView)sender;

        #region Merge Cell

        for (int rowIndex = gvDocument.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvDocument.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvDocument.Rows[rowIndex + 1];

            String Alertmsg = gvRow.Cells[1].Text;
            String AlertmsgPrev = gvPreviousRow.Cells[1].Text;

            if (Alertmsg == AlertmsgPrev)
            {
                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[1].RowSpan = 2;
                    gvRow.Cells[0].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                }
                gvPreviousRow.Cells[1].Visible = false;
                gvPreviousRow.Cells[0].Visible = false;
            }
        }

        int count = 1;
        for (int rowIndex = 0; rowIndex < gvDocument.Rows.Count; rowIndex++)
        {
            GridViewRow gvRow = gvDocument.Rows[rowIndex];
            if (gvRow.Cells[0].Visible == true)
            {
                gvRow.Cells[0].Text = count.ToString();
                count++;
            }
        }
        #endregion
    }
}
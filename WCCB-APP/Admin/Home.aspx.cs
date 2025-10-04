using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using FSSAI_ImportLogin;
using FSSAI_AdminRole;
//using System.Web.UI.DataVisualization.Charting;
using System.IO;
using System.Web.Script.Services;
using System.Web.Services;
using System.Collections.Generic;

public partial class Admin_Home : System.Web.UI.Page
{
    //AddNew prop = new AddNew();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindYearMonthPort();
            BindChart();
        }
    }
    [WebMethod]
   public static object[] GetChartData(string year, string month, string port, string Monthtext)// 
    {
        AddNew prop = new AddNew();

        prop.Year = year;
        prop.Months = month;
        prop.Port = port;

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //List<GoogleChartData> data = new List<GoogleChartData>();
        //Here MyDatabaseEntities  is our dbContext
        //using (MyDatabaseEntities dc = new MyDatabaseEntities())
        //{
        //    data = dc.GoogleChartDatas.ToList();
        //}
        DataSet DS = client.BindAPPStatus(prop)
            ;
        client.Close();

        GoogleData data = new GoogleData();
        data.SLID = 1;
        data.Year = Monthtext + " " + year;
        data.RegistrationApproved = Convert.ToInt32(DS.Tables[0].Rows[0][1].ToString());
        data.NewApplicationApproved = Convert.ToInt32(DS.Tables[0].Rows[1][1].ToString());
        data.SamplesPassed =Convert.ToInt32( DS.Tables[0].Rows[2][1].ToString());
        data.NOCGenerated = Convert.ToInt32( DS.Tables[0].Rows[3][1].ToString());
        //data.HomeAndKitchen = 677;

        var chartData = new object[2];
        chartData[0] = new object[]{
              
                "Year",
               
                "NewApplication Approved",
                "Samples Passed",
                "NOC Generated",
                 "Registration Approved"
            };

        //int j = 0;
        //foreach (var i in data)
        //{
        //j++;
        chartData[1] = new object[] { data.Year.ToString(), data.NewApplicationApproved, data.SamplesPassed, data.NOCGenerated, data.RegistrationApproved};
        //}
        return chartData;
    }


     [WebMethod]
    public static object[] GetChartDataNCC(string year, string month, string port, string Monthtext)// 
    {
        AddNew prop = new AddNew();

        prop.Year = year;
        prop.Months = month;
        prop.Port = port;

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //List<GoogleChartData> data = new List<GoogleChartData>();
        //Here MyDatabaseEntities  is our dbContext
        //using (MyDatabaseEntities dc = new MyDatabaseEntities())
        //{
        //    data = dc.GoogleChartDatas.ToList();
        //}
        DataSet DS = client.BindAPPStatus(prop);
        client.Close();

        GoogleDataNcc data = new GoogleDataNcc();
        data.SLID = 1;

        data.Year = Monthtext + " " + year;
        data.RegistrationApproved = Convert.ToInt32(DS.Tables[1].Rows[0][1].ToString());
        data.NewApplicationApproved = Convert.ToInt32(DS.Tables[1].Rows[1][1].ToString());
        data.SamplesPassed = Convert.ToInt32(DS.Tables[1].Rows[2][1].ToString());
        data.NOCGenerated = Convert.ToInt32(DS.Tables[1].Rows[3][1].ToString());
        //data.HomeAndKitchen = 677;

        var chartData = new object[2];
        chartData[0] = new object[]{
              
                "Year",
                
                "New Application Rejected",
                "Samples Rejected",
                "NOC Rejected",
                "Registration Rejected"
            };

        //int j = 0;
        //foreach (var i in data)
        //{
        //j++;
        chartData[1] = new object[] { data.Year.ToString(), data.NewApplicationApproved, data.SamplesPassed, data.NOCGenerated, data.RegistrationApproved };
        //}
        return chartData;
    }

    void BindChart()
    {
        AddNew prop = new AddNew();
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            prop.Year = DDL_Year.SelectedValue.Trim();
            prop.Months = DDL_Month.SelectedValue.Trim();
            prop.Port = DDL_Port.SelectedValue.Trim();

            DataSet DS = client.BindAPPStatus(prop);
            client.Close();

            //Chart1.ChartAreas["ChartArea1"].AxisX.Title = "Application Type";
            //Chart1.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            //Chart1.ChartAreas["ChartArea1"].AxisY.Title = "Consignment(s)";
            //Chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            //Chart1.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            //Chart1.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            //Chart1.DataSource = DS.Tables[0];
            //Chart1.Series["Categories"].IsValueShownAsLabel = true;
            //Chart1.Series["Categories"].IsVisibleInLegend = true;
            //Chart1.Series["Categories"].XValueMember = "NAME";
            //Chart1.Series["Categories"].YValueMembers = "NUMBER";
            //Chart1.DataBind();

            lnk_RegApps.Text = DS.Tables[0].Rows[0]["NUMBER"].ToString();
            lnk_NOCApps.Text = DS.Tables[0].Rows[1]["NUMBER"].ToString();
            lnk_NoSmpls.Text = DS.Tables[0].Rows[2]["NUMBER"].ToString();
            lnk_NOC.Text = DS.Tables[0].Rows[3]["NUMBER"].ToString();

            //Chart2.ChartAreas["ChartArea1"].AxisX.Title = "Application Type";
            //Chart2.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            //Chart2.ChartAreas["ChartArea1"].AxisY.Title = "Consignment(s)";
            //Chart2.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            //Chart2.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            //Chart2.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            //Chart2.DataSource = DS.Tables[1];
            //Chart2.Series["Categories"].IsValueShownAsLabel = true;
            //Chart2.Series["Categories"].IsVisibleInLegend = true;
            //Chart2.Series["Categories"].XValueMember = "NAME";
            //Chart2.Series["Categories"].YValueMembers = "NUMBER";
            //Chart2.DataBind();

            Lnk_RegRegApps.Text = DS.Tables[1].Rows[0]["NUMBER"].ToString();
            Lnk_RegNOCApps.Text = DS.Tables[1].Rows[1]["NUMBER"].ToString();
            lnk_RegNoSmpls.Text = DS.Tables[1].Rows[2]["NUMBER"].ToString();
            Lnk_RegNOC.Text = DS.Tables[1].Rows[3]["NUMBER"].ToString();

            LinkButton[] LNK = { lnk_RegApps, lnk_NOCApps, lnk_NoSmpls, lnk_NOC, Lnk_RegRegApps, Lnk_RegNOCApps, lnk_RegNoSmpls, Lnk_RegNOC };
            foreach (LinkButton L in LNK)
            {
                
                if (L.Text.Length < 2)
                {
                    L.Text = "0" + L.Text;
                }
            }

            foreach (LinkButton L in LNK)
            {
                if (int.Parse(L.Text) > 0)
                {
                    L.Enabled = true;
                }
                else
                {
                    L.Enabled = false;
                }
            }

        }

        catch (Exception Ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    private void BindYearMonthPort()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindYear();
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DDL_Year.DataSource = ds.Tables[0];
                    DDL_Year.DataTextField = "YEARS";
                    DDL_Year.DataValueField = "YEARS";
                    DDL_Year.DataBind();
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    DDL_Month.DataSource = ds.Tables[1];
                    DDL_Month.DataTextField = "Months";
                    DDL_Month.DataValueField = "MonthID";
                    DDL_Month.DataBind();
                    DDL_Month.Items.Insert(0, new ListItem("-ALL-", "0"));
                    //DDL_Month.SelectedValue = System.DateTime.Now.Month.ToString();
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    DDL_Port.DataSource = ds.Tables[2];
                    DDL_Port.DataTextField = "port_name";
                    DDL_Port.DataValueField = "port_id";
                    DDL_Port.DataBind();
                    DDL_Port.Items.Insert(0, new ListItem("-ALL-", "0"));
                }
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        BindChart();
    }
    protected void lnk_RegApps_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Approved_CHA_Reg.aspx");
    }
    protected void lnk_NOCApps_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Accepted_Apps.aspx");
    }
    protected void lnk_NoSmpls_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Passed_Samples.aspx");
    }
    protected void lnk_NOC_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_NOC.aspx");
    }
    protected void Lnk_RegRegApps_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Rejected_CHA_Reg.aspx");
    }
    protected void Lnk_RegNOCApps_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Rejected_Apps.aspx");
    }
    protected void lnk_RegNoSmpls_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_Failed_Samples.aspx");
    }
    protected void Lnk_RegNOC_Click(object sender, EventArgs e)
    {
        Session["Year"] = DDL_Year.SelectedValue;
        Session["Month"] = DDL_Month.SelectedValue;
        Session["Port"] = DDL_Port.SelectedValue;
        Response.Redirect("List_REJNOC.aspx");
    }
   
}

public class GoogleData
{
    public int SLID { get; set; }
    public string Year { get; set; }
    
    public int RegistrationApproved { get; set; }
    public int NewApplicationApproved { get; set; }
    public int SamplesPassed { get; set; }
    public int NOCGenerated { get; set; }
}

public class GoogleDataNcc
{
    public int SLID { get; set; }
    public string Year { get; set; }

    public int RegistrationApproved { get; set; }
    public int NewApplicationApproved { get; set; }
    public int SamplesPassed { get; set; }
    public int NOCGenerated { get; set; }
}

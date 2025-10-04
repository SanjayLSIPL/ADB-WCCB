using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Admin_FIPS_Alerts_Master : System.Web.UI.Page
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
                BindAlerts("22");
                ShowHideControls(false, true, "Search", "Search Alerts", "Load");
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
    private void BindAlerts(string Qtype)
    {
        if (Qtype == "22")
        {
            //dsfsdfsadfsad
        }
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype",Qtype },
                { "UserID", Session["UserID"].ToString() },
                { "ConsignmentCode", ddlAlert.SelectedValue=="0" ?"": ddlAlert.SelectedValue},
                { "HSCODE", txtHSCode.Text },
                { "DateFrom", txtAlertFrom.Text },
                { "DateTo", txtAlertTo.Text },
                { "Category",ddlCountry.SelectedValue=="0" ?"": ddlCountry.SelectedValue},
                { "Active", ddlStatus.SelectedValue=="0"?"": ddlStatus.SelectedValue},
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                Grd_Alerts.DataSource = dsdata.Tables[0];
                Grd_Alerts.DataBind();
            }
            if (dsdata != null && dsdata.Tables.Count > 1)
            {
                //Bind Alerts
                ddlAlert.DataSource = dsdata.Tables[1];
                ddlAlert.DataTextField = "AlertMsg";
                ddlAlert.DataValueField = "AlertType";
                ddlAlert.DataBind();

                //Bind Countries
                ddlCountry.DataSource = dsdata.Tables[2];
                ddlCountry.DataTextField = "Country_Name";
                ddlCountry.DataValueField = "Country_Code";
                ddlCountry.DataBind();

                //Bind HSCODES
                Session["HSCodeResult"] = dsdata.Tables[3];
                //ddlHSCode.DataSource = dsdata.Tables[3];
                //ddlHSCode.DataTextField = "HSCODE";
                //ddlHSCode.DataValueField = "HSCODE";
                //ddlHSCode.DataBind();

                ddlAlert.Items.Insert(0, new ListItem("Select Alert", "0"));
                ddlCountry.Items.Insert(0, new ListItem("All", "0"));
                //ddlHSCode.Items.Insert(0, new ListItem("Select HSCode", "0"));
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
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
    protected void LinkToggleStatus_Click(object sender, EventArgs e)
    {
        LinkButton LinkToggleStatus = (LinkButton)sender;
        string RetVal = "";

        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            RetVal = Client.InsertUpdateDetails(new Dictionary<string, string>() { 
                { "Qtype", "19" },
                { "UserID", Session["UserID"].ToString() },
                { "CategoryID", LinkToggleStatus.CommandArgument},
                { "Active", LinkToggleStatus.CommandName=="True"?"False": "True" },
            });
            Client.Close();
        }
        catch (Exception Ex)
        {
            RetVal = Ex.Message;
            Response.Write(Ex.Message);
        }

        if (RetVal == "1")
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Update Active Status", "alert('Alert updated successfully.');", true);
            ShowHideControls(false, true, "Search", "Search Alerts", "Load");
            BindAlerts("18");
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of an Alert!');", true);
        }
        UpdatePnlSelect.Update();
    }

    protected void LinkAddNewAlert_Click(object sender, EventArgs e)
    {
        Reset();
        lblID.Text = "";
        ShowHideControls(true, false, "Submit", "Add New Alert", "Insert");
        UpdatePnlSelect.Update();
    }
    private void Reset()
    {
        lblPresetMain.Text = "";
        lblPresetAll.Text = "";
        ddlAlert.ClearSelection();
        txtHSCode.Text = "";
        txtAlertFrom.Text = "";
        txtAlertTo.Text = "";
        ddlCountry.ClearSelection();
        ddlStatus.ClearSelection();
    }
    private void ShowHideControls(bool AddDetails, bool ShowGrid, string btnText, string HeadText, string Mode)
    {
        //tr_AddEditAlert.Visible = AddDetails;
        tr_Grd_Result.Visible = ShowGrid;
        UpdatePnlSelect.Update();

        lblMode.Text = Mode;
        btnSubmit.Text = btnText;
        btnClose.Text = btnText == "Submit" ? "Close" : "Show All";
        lblHead.Text = HeadText;
    }
    protected void LinkEditAlert_Click(object sender, EventArgs e)
    {
        Reset();
        ShowHideControls(true, false, "Submit", "Edit Alert Details", "Update");
        LinkButton LinkEditLogic = (LinkButton)sender;
        lblID.Text = LinkEditLogic.CommandArgument;

        ddlAlert.SelectedValue = LinkEditLogic.Attributes["data-AlertType"].ToString();
        ddlCountry.SelectedValue = LinkEditLogic.Attributes["data-Country_Code"].ToString();
        ddlStatus.SelectedValue = LinkEditLogic.Attributes["data-IsActive"].ToString();

        DateTime AlertFrom = Convert.ToDateTime(LinkEditLogic.Attributes["data-AlertFrom"].ToString());
        DateTime AlertTo = Convert.ToDateTime(LinkEditLogic.Attributes["data-AlertTo"].ToString());

        txtHSCode.Text = LinkEditLogic.Attributes["data-HSCode"].ToString().Trim();
        txtAlertFrom.Text = String.Format("{0:dd/MMM/yyyy}", AlertFrom).Replace("-", "/");
        txtAlertTo.Text = String.Format("{0:dd/MMM/yyyy}", AlertTo).Replace("-", "/");

        lblPresetMain.Text = ddlAlert.SelectedValue + txtHSCode.Text + ddlCountry.SelectedValue;
        lblPresetAll.Text = ddlAlert.SelectedValue + txtHSCode.Text + ddlCountry.SelectedValue + ddlStatus.SelectedValue + txtAlertFrom.Text + txtAlertTo.Text;

        UpdatePnlSelect.Update();
    }

    private bool CheckHSCodeExist()
    {
        bool Flag = false;
        DataTable HSCodeResult = (DataTable)HttpContext.Current.Session["HSCodeResult"];
        if (HSCodeResult.Rows.Count > 0)
        {
            DataRow[] RowArray = HSCodeResult.Select("HSCODE ='" + txtHSCode.Text.Trim() + "'", "HSCODE ASC");
            if (RowArray.Length > 0)
            {
                Flag = true;
            }
        }
        return Flag;
    }
    private bool ValidatePage(String Mode, String LogicID)
    {
        bool Flag = true;

        if (ddlAlert.SelectedValue == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Alert First!');", true);
        }
        else if (txtHSCode.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter HS Code First!');", true);
        }
        else if (CheckHSCodeExist() == false)
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Entered HS Code does not Exist!');", true);
        }
        else if (txtAlertFrom.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Date for Alert Duration From!');", true);
        }
        else if (txtAlertTo.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Date for Alert Duration To!');", true);
        }
        else if (Convert.ToDateTime(txtAlertFrom.Text) > Convert.ToDateTime(txtAlertTo.Text))
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Alert Duration From can not be greater than Alert Duration To!');", true);
        }
        else if (ddlStatus.SelectedValue == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Active Status!');", true);
        }
        else if (Mode == "Update" && lblID.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('First Click on Edit link to change the details of an Alert!');", true);
        }
        else if (Mode == "Update" && CheckIfNoChange() == true)
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('You have not made any changes!');", true);
        }
        return Flag;
    }
    private bool CheckIfNoChange()
    {
        bool Flag = false;

        string str = ddlAlert.SelectedValue + txtHSCode.Text + ddlCountry.SelectedValue + ddlStatus.SelectedValue + txtAlertFrom.Text + txtAlertTo.Text;
        if (lblPresetAll.Text == str)
        {
            Flag = true;
        }
        return Flag;
    }
    private string CheckIfMinorChange()
    {
        string Flag = "0";
        string str = ddlAlert.SelectedValue + txtHSCode.Text + ddlCountry.SelectedValue;
        if (lblPresetMain.Text == str)
        {
            Flag = "1";
        }
        return Flag;
    }
    private void INsertUpdate()
    {
        try
        {
            if (ValidatePage(lblMode.Text, lblID.Text))
            {
                if (lblMode.Text == "Insert")
                {
                    string RetVal = InsertUpdateNewLogic("20", "");
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Alert saved successfully.');", true);
                        ShowHideControls(false, true, "Search", "Search Alerts", "Load");
                        Reset();
                        BindAlerts("18");
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('An Alert is already exist with these details!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding Alert details!');", true);
                    }
                }
                else if (lblMode.Text == "Update")
                {
                    string RetVal = InsertUpdateNewLogic("21", lblID.Text);
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Update", "alert('Alert updated successfully.');", true);
                        ShowHideControls(false, true, "Search", "Search Alerts", "Load");
                        Reset();
                        BindAlerts("18");
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('An Alert is already exist with these details!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding Alert details!');", true);
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (lblMode.Text != "Load" && btnSubmit.Text != "Search")
        {
            INsertUpdate();
        }
        else
        {
            BindAlerts("18");
        }
    }
    private string InsertUpdateNewLogic(String Qtype, String RuleNo)
    {
        string RetVal = "";

        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            Dictionary<string, string> ParameterList = new Dictionary<string, string>() { 
                { "Qtype", Qtype },
                { "UserID", Session["UserID"].ToString() },
                { "ConsignmentCode", ddlAlert.SelectedValue },
                { "Active", ddlStatus.SelectedValue },
                { "HSCODE", txtHSCode.Text },
                { "DateFrom", txtAlertFrom.Text },
                { "DateTo", txtAlertTo.Text },
                { "Category",ddlCountry.SelectedValue=="0" ?"": ddlCountry.SelectedValue},
                {"ID" , RuleNo},
                { "Minor",CheckIfMinorChange()},
            };

            RetVal = Client.InsertUpdateDetails(ParameterList);
            Client.Close();
        }
        catch (Exception Ex)
        {
            RetVal = Ex.Message;
            Response.Write(Ex.Message);
        }
        return RetVal;
    }
    protected void btnClose_Click(object sender, EventArgs e)
    {
        if (lblMode.Text != "Load" && btnSubmit.Text != "Search")
        {
            lblID.Text = "";
            ShowHideControls(false, true, "Search", "Search Alerts", "Load");
        }
        Reset();
        BindAlerts("18");
    }

    [WebMethod]
    public static List<string> GetAutoCompleteData(string HSCode)
    {
        List<string> CollHSCode = new List<string>();
        DataTable HSCodeResult = (DataTable)HttpContext.Current.Session["HSCodeResult"];
        if (HSCodeResult.Rows.Count > 0)
        {
            DataRow[] RowArray = HSCodeResult.Select("HSCODE LIKE'" + HSCode + "%'", "HSCODE ASC");
            if (RowArray.Length > 0)
            {
                foreach (DataRow row in RowArray)
                {
                    CollHSCode.Add(row["HSCODE"].ToString());
                }
            }
        }
        return CollHSCode;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Admin_FIPS_CategoryVsHSCode : System.Web.UI.Page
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
                lblMode.Text = "Load";
                LinkAddNewHSCode.Attributes["data-CategoryID"] = "";
                SaveCrawlingHistroy();
                BindCategoryVSHSCode();
                BindCategoryVSHSCodeMaster();
                ShowHideControls(false, true, "HScode Details of All Categories");
            }
        }
    }
    private void ShowHideControls(bool ShowGrd_HSCODEResult, bool ShowGrd_Result, string HeadText)
    {
        tr_Grd_HSCODEResult.Visible = ShowGrd_HSCODEResult;
        btnHSCODEHide.Visible = ShowGrd_HSCODEResult;
        LinkAddNewHSCode.Visible = ShowGrd_HSCODEResult;
        tr_AddEditHSCode.Visible = false;
        lblMode.Text = "Load";
        tr_Grd_Result.Visible = ShowGrd_Result;

        lblHead.Text = HeadText;
        UpdatePnlSelect.Update();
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

    private void BindCategoryVSHSCodeMaster()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "23" },
                { "UserID", Session["UserID"].ToString() }                
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                //Bind Category Master
                ddlCategory.DataSource = dsdata.Tables[0];
                ddlCategory.DataTextField = "Category";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();

                //Bind HSCode Master
                //ddlHSCode.DataSource = dsdata.Tables[1];
                //ddlHSCode.DataTextField = "HSCODE";
                //ddlHSCode.DataValueField = "HSCODE";
                //ddlHSCode.DataBind();
                Session["HSCodeResult"] = dsdata.Tables[1];
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", "0"));
            //ddlHSCode.Items.Insert(0, new ListItem("Select HSCode", "0"));
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private void BindCategoryVSHSCode()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "14" },
                { "UserID", Session["UserID"].ToString() }                
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                //Bind Category VS HSCode
                Grd_Result.DataSource = dsdata.Tables[0];
                Grd_Result.DataBind();
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }

    private void BindAllHSCODES(string CategoryID)
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();

        Client.Open();
        System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "16" },
                { "UserID", Session["UserID"].ToString() },
                { "CategoryID", CategoryID},                
            });
        Client.Close();

        if (dsdata != null && dsdata.Tables.Count > 0)
        {
            //Bind All HSCode under the Category
            Grd_HSCODEResult.DataSource = dsdata.Tables[0];
            Grd_HSCODEResult.DataBind();
        }
    }
    protected void LinkTotalHSCodes_Click(object sender, EventArgs e)
    {
        LinkButton LinkTotalHSCodes = (LinkButton)sender;
        try
        {
            BindAllHSCODES(LinkTotalHSCodes.CommandArgument);
            LinkAddNewHSCode.Attributes["data-CategoryID"] = LinkTotalHSCodes.CommandArgument;
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
        ShowHideControls(true, false, "HScode Details of Category - " + LinkTotalHSCodes.CommandName);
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
                { "Qtype", "15" },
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
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('All HSCode under this Category Updated successfully.');", true);
            BindCategoryVSHSCode();
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a Category!');", true);
        }
        UpdatePnlSelect.Update();
    }
    protected void LinkToggleStatusHSCODE_Click(object sender, EventArgs e)
    {
        LinkButton LinkToggleStatusHSCODE = (LinkButton)sender;
        string RetVal = "";

        string CategoryID = LinkToggleStatusHSCODE.Attributes["data-CategoryID"].ToString();

        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            RetVal = Client.InsertUpdateDetails(new Dictionary<string, string>() { 
                { "Qtype", "17" },
                { "UserID", Session["UserID"].ToString() },
                { "CategoryID", CategoryID},
                { "HSCODE", LinkToggleStatusHSCODE.CommandArgument},
                { "Active", LinkToggleStatusHSCODE.CommandName=="True"?"False": "True" },
            });
            Client.Close();

            BindAllHSCODES(LinkToggleStatusHSCODE.Attributes["data-CategoryID"].ToString());
        }
        catch (Exception Ex)
        {
            RetVal = Ex.Message;
            Response.Write(Ex.Message);
        }

        if (RetVal == "1")
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('HSCode Updated successfully.');", true);
            BindCategoryVSHSCode();
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a HSCODE!');", true);
        }
        UpdatePnlSelect.Update();
    }
    protected void LinkEditHSCODE_Click(object sender, EventArgs e)
    {
        lbladdEditHSCode.Text = "Edit HSCode";
        lblMode.Text = "Update";
        LinkButton lnkHSCodeEdit = (LinkButton)sender;
        lblID.Text = lnkHSCodeEdit.Attributes["data-ID"];

        ddlCategory.SelectedValue = lnkHSCodeEdit.Attributes["data-CategoryID"].ToString();
        txtHSCode.Text = lnkHSCodeEdit.Attributes["data-HSCode"].ToString();
        ddlStatus.SelectedValue = lnkHSCodeEdit.Attributes["data-IsActive"].ToString();

        tr_AddEditHSCode.Visible = true;
        UpdatePnlSelect.Update();
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a HSCODE!');", true);
    }
    protected void btnHSCODEHide_Click(object sender, EventArgs e)
    {
        lblMode.Text = "Load";
        lblID.Text = "";
        LinkAddNewHSCode.Attributes["data-CategoryID"] = "";
        ShowHideControls(false, true, "HScode Details of All Categories");
        BindCategoryVSHSCode();
    }
    protected void LinkAddNewHSCode_Click(object sender, EventArgs e)
    {
        lbladdEditHSCode.Text = "Add New HSCode";
        //string cat = LinkAddNewHSCode.Attributes["data-CategoryID"];
        Reset();
        ddlCategory.SelectedValue = LinkAddNewHSCode.Attributes["data-CategoryID"];
        lblMode.Text = "Insert";
        lblID.Text = "";
        tr_AddEditHSCode.Visible = true;
        UpdatePnlSelect.Update();
    }
    private void Reset()
    {
        ddlCategory.ClearSelection();
        //ddlHSCode.ClearSelection();
        txtHSCode.Text = "";
        ddlStatus.ClearSelection();
    }
    protected void btnClose_Click(object sender, EventArgs e)
    {
        tr_AddEditHSCode.Visible = false;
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

        if (ddlCategory.SelectedValue == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Category First!');", true);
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
        else if (Mode == "Update" && lblID.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('First Click on Edit link to change the details of an HSCode!');", true);
        }
        return Flag;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidatePage(lblMode.Text, lblID.Text))
            {
                if (lblMode.Text == "Insert")
                {
                    string RetVal = InsertUpdateNewLogic("24", "");
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('HSCode saved successfully.');", true);
                        BindAllHSCODES(ddlCategory.SelectedValue);
                        LinkAddNewHSCode.Attributes["data-CategoryID"] = ddlCategory.SelectedValue;
                        ShowHideControls(true, false, "HScode Details of Category - " + ddlCategory.SelectedItem.Text);
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('HSCode is already exist!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding HSCode details!');", true);
                    }
                }
                else if (lblMode.Text == "Update")
                {
                    string RetVal = InsertUpdateNewLogic("25", lblID.Text);
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Update", "alert('HSCode updated successfully.');", true);
                        BindAllHSCODES(ddlCategory.SelectedValue);
                        LinkAddNewHSCode.Attributes["data-CategoryID"] = ddlCategory.SelectedValue;
                        ShowHideControls(true, false, "HScode Details of Category - " + ddlCategory.SelectedItem.Text);
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('A HSCode is already exist with these details!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding HSCode details!');", true);
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private string InsertUpdateNewLogic(String Qtype, String HSCodeID)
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
                { "CategoryID", ddlCategory.SelectedValue },
                { "Active", ddlStatus.SelectedValue },
                { "HSCODE", txtHSCode.Text },
                {"ID" , HSCodeID}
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
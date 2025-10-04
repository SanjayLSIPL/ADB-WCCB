using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Admin_FIPS_CategoryMaster : System.Web.UI.Page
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
                BindCategory();
                BindStatus();                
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
    private void BindCategory()
    {
        lblMode.Text = "Load";
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "2" },
                { "UserID", Session["UserID"].ToString() },
                { "Category", txtCategory.Text },
                { "Active", ddlStatus.SelectedValue=="0"?"": ddlStatus.SelectedValue},
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                Grd_Result.DataSource = dsdata.Tables[0];
                Grd_Result.DataBind();
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    protected void linkAddNewCategory_Click(object sender, EventArgs e)
    {
        ShowHideControls(false, "Submit", "Add New Category", "", "Insert");
        UpdatePnlSelect.Update();
    }
    protected void LinkEditCat_Click(object sender, EventArgs e)
    {
        LinkButton LinkEditCat = (LinkButton)sender;
        ShowHideControls(false, "Update", "Update Category", LinkEditCat.CommandArgument, "Update");
        ddlStatus.SelectedValue = LinkEditCat.CommandName;
        txtCategory.Text = LinkEditCat.Attributes["data-CategoryName"].ToString();
        UpdatePnlSelect.Update();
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
                { "Qtype", "5" },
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
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Category Updated successfully.');", true);
            ShowHideControls(true, "Search", "Search Category", "", "Load");
            BindCategory();
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a Category!');", true);
        }
        UpdatePnlSelect.Update();
    }
    private string InsertUpdateNewCategory(String Qtype, String CategoryID)
    {
        string RetVal = "";

        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            RetVal = Client.InsertUpdateDetails(new Dictionary<string, string>() { 
                { "Qtype", Qtype },
                { "UserID", Session["UserID"].ToString() },
                { "Category", txtCategory.Text },
                { "Active", ddlStatus.SelectedValue },
                { "CategoryID", CategoryID },
            });
            Client.Close();
        }
        catch (Exception Ex)
        {
            RetVal = Ex.Message;
            Response.Write(Ex.Message);
        }
        return RetVal;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        txtCategory.Text = txtCategory.Text.Trim().Replace(Char.ConvertFromUtf32(13), "").Replace(Char.ConvertFromUtf32(10), " ").Replace(Char.ConvertFromUtf32(9), " ");
        if (lblMode.Text == "Load")
        {
            BindCategory();
        }
        else if (lblMode.Text == "Insert")
        {
            if (ValidatePage())
            {
                string RetVal = InsertUpdateNewCategory("3", "");
                if (RetVal == "1")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Category saved successfully.');", true);
                    ShowHideControls(true, "Search", "Search Category", "", "Load");
                    BindCategory();
                }
                else if (RetVal == "2")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('Category Name is already exist!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding Category details!');", true);
                }
            }
        }
        else if (lblMode.Text == "Update")
        {
            if (ValidatePage())
            {
                string RetVal = InsertUpdateNewCategory("4", lblCategoryID.Text);
                if (RetVal == "1")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Update", "alert('Category updated successfully.');", true);
                    ShowHideControls(true, "Search", "Search Category", "", "Load");
                    BindCategory();
                }
                else if (RetVal == "2")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate data", "alert('Category Name is already exist!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Update", "alert('Error occurred while updating Category details!');", true);
                }
            }
        }
        UpdatePnlSelect.Update();
    }
    private bool ValidatePage()
    {
        bool Flag = true;

        if (txtCategory.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter Category Name First!');", true);
        }
        else if (ddlStatus.SelectedValue == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Active Status First!');", true);
        }
        else if (lblMode.Text == "Update" && lblCategoryID.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('First Click on Edit link to change the details of a Category!');", true);
        }
        return Flag;
    }
    private void ShowHideControls(bool Flag, String BtnText, String HeadText, String CategoryID, String Mode)
    {
        tr_Grd_Result.Visible = Flag;
        linkAddNewCategory.Visible = Flag;
        btnSearch.Text = BtnText;
        lblHead.Text = HeadText;
        lblCategoryID.Text = CategoryID;
        lblMode.Text = Mode;
        txtCategory.Text = "";
        if (!Flag)
        {
            btncancel.Text = "Cancel";
            ddlStatus.Items.Clear();            
            ddlStatus.Items.Insert(0, new ListItem("True", "True"));            
        }
        else
        {
            BindStatus();
            ddlStatus.ClearSelection();
            btncancel.Text = "Reset";
        }
    }
    protected void btncancel_Click(object sender, EventArgs e)
    {
        ShowHideControls(true, "Search", "Search Category", "", "Load");
        BindCategory();
    }
    private void BindStatus()
    {
        ddlStatus.Items.Clear();
        ddlStatus.Items.Insert(0, new ListItem("False", "False"));
        ddlStatus.Items.Insert(0, new ListItem("True", "True"));
        ddlStatus.Items.Insert(0, new ListItem("All", "0"));
    }
}
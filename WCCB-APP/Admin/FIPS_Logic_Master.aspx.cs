using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FIPS_Logic_Master : System.Web.UI.Page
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
                BindLogics();
                ShowHideControls(false, true);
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
    private void BindLogics()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "8" },
                { "UserID", Session["UserID"].ToString() }                
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                //Bind Logics
                Grd_Result.DataSource = dsdata.Tables[0];
                Grd_Result.DataBind();

                //Bind Categories
                ddlCategory.DataSource = dsdata.Tables[1];
                ddlCategory.DataTextField = "Category";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();

                ////Bind ddlFailedSlotNo
                //ddlFailedSlotNo.DataSource = dsdata.Tables[2];
                //ddlFailedSlotNo.DataTextField = "SlotNo";
                //ddlFailedSlotNo.DataValueField = "SlotNo";
                //ddlFailedSlotNo.DataBind();

                ////Bind ddlPassedSlotNo
                //ddlPassedSlotNo.DataSource = dsdata.Tables[2];
                //ddlPassedSlotNo.DataTextField = "SlotNo";
                //ddlPassedSlotNo.DataValueField = "SlotNo";
                //ddlPassedSlotNo.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select", "0"));
            ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
            ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "0"));

            //if (dsdata.Tables[2].Rows.Count > 0)
            //{
            //    ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
            //    ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
            //}
            //else
            //{
            //    ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "Select"));
            //    ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "Select"));
            //}
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private void ShowHideControls(bool AddDetails, bool ShowGrid)
    {
        tr_AddEditLogic.Visible = AddDetails;
        tr_Grd_Result.Visible = ShowGrid;

        //BindLogics();
        UpdatePnlSelect.Update();
    }
    private void Reset()
    {
        ddlCategory.ClearSelection();
        txtSlotNo.Text = "";
        txtSlotSize.Text = "";
        txtNoofSamples.Text = "";
        txtGroupSize.Text = "";
        ddlStatus.ClearSelection();
        lblHead.Text = "Add New Logic";

        ddlFailedSlotNo.Items.Clear(); ddlPassedSlotNo.Items.Clear();
        ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
        ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
    }
    protected void LinkAddNewLogic_Click(object sender, EventArgs e)
    {
        Reset();
        lblMode.Text = "Insert";
        lblID.Text = "";
        ShowHideControls(true, false);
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
                { "Qtype", "9" },
                { "UserID", Session["UserID"].ToString() },
                { "ID", LinkToggleStatus.CommandArgument},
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
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Logic Updated successfully.');", true);
            BindLogics();
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a Logic!');", true);
        }
        UpdatePnlSelect.Update();
    }
    protected void LinkEditLogic_Click(object sender, EventArgs e)
    {
        Reset();
        lblHead.Text = "Edit Logic Details";
        ShowHideControls(true, false);
        LinkButton LinkEditLogic = (LinkButton)sender;
        lblMode.Text = "Update";
        lblID.Text = LinkEditLogic.CommandArgument;
        ddlCategory.SelectedValue = LinkEditLogic.Attributes["data-CategoryID"].ToString();

        ddlFailedSlotNo.Items.Clear(); ddlPassedSlotNo.Items.Clear();
        System.Data.DataSet dsdata = GetCategorySlotNo(LinkEditLogic.Attributes["data-CategoryID"].ToString());
        if (dsdata != null && dsdata.Tables.Count > 0)
        {
            //Bind ddlFailedSlotNo
            ddlFailedSlotNo.DataSource = dsdata.Tables[0];
            ddlFailedSlotNo.DataTextField = "SlotNo";
            ddlFailedSlotNo.DataValueField = "SlotNo";
            ddlFailedSlotNo.DataBind();

            //Bind ddlPassedSlotNo
            ddlPassedSlotNo.DataSource = dsdata.Tables[0];
            ddlPassedSlotNo.DataTextField = "SlotNo";
            ddlPassedSlotNo.DataValueField = "SlotNo";
            ddlPassedSlotNo.DataBind();
        }
        ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
        ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
        dsdata.Dispose();


        string FailedSlotNo = LinkEditLogic.Attributes["data-FailedSlotNo"].ToString();
        string PassedSlotNo = LinkEditLogic.Attributes["data-PassedSlotNo"].ToString();
        if (ddlFailedSlotNo.Items.Count > 1 && FailedSlotNo != "")
        {
            ddlFailedSlotNo.SelectedValue = FailedSlotNo;
        }
        if (ddlFailedSlotNo.Items.Count > 1 && PassedSlotNo != "")
        {
            ddlPassedSlotNo.SelectedValue = PassedSlotNo;
        }
        //ddlStatus.SelectedValue = LinkEditLogic.Attributes["data-IsActive"].ToString();

        txtSlotNo.Text = LinkEditLogic.Attributes["data-SlotNo"].ToString();
        txtSlotSize.Text = LinkEditLogic.Attributes["data-SlotSize"].ToString();
        txtNoofSamples.Text = LinkEditLogic.Attributes["data-NoofSamples"].ToString();
        txtGroupSize.Text = LinkEditLogic.Attributes["data-GroupSize"].ToString();
        UpdatePnlSelect.Update();
    }
    private bool ValidatePage(String Mode, String LogicID)
    {
        bool Flag = true;

        Page.Validate("VG");
        if (!Page.IsValid)
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Check again the detials which you entered!');", true);
        }
        else if (txtSlotNo.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter Slot No. First!');", true);
        }
        else if (txtSlotNo.Text == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter Valid Slot No. First!');", true);
        }
        else if (txtSlotSize.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter Slot Size First!');", true);
        }
        else if (txtNoofSamples.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter No. of Samples First!');", true);
        }
        else if (txtGroupSize.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Enter Group Size First!');", true);
        }
        else if (ddlCategory.SelectedValue == "0")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('Select Category Name First!');", true);
        }
        else if (Mode == "Update" && lblID.Text == "")
        {
            Flag = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Show Validation", "alert('First Click on Edit link to change the details of a Logic!');", true);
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
                    string RetVal = InsertUpdateNewLogic("10", "");
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Logic saved successfully.');", true);
                        BindLogics();
                        ShowHideControls(false, true);
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate", "alert('Logic Name is already exist!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while adding Logic details!');", true);
                    }
                }
                else if (lblMode.Text == "Update")
                {
                    string RetVal = InsertUpdateNewLogic("11", lblID.Text);
                    if (RetVal == "1")
                    {
                        lblID.Text = "";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Update", "alert('Logic updated successfully.');", true);
                        BindLogics();
                        ShowHideControls(false, true);
                    }
                    else if (RetVal == "2")
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicate data", "alert('Logic Name is already exist!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Update", "alert('Error occurred while updating Logic details!');", true);
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    protected void btnClose_Click(object sender, EventArgs e)
    {
        lblMode.Text = "Load";
        lblID.Text = "";
        BindLogics();
        ShowHideControls(false, true);
    }
    private string InsertUpdateNewLogic(String Qtype, String LogicID)
    {
        string RetVal = "";

        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            String ActiveStatus = ddlStatus.SelectedValue;
            if (ddlFailedSlotNo.SelectedValue == "0" || ddlPassedSlotNo.SelectedValue == "0")
            {
                ActiveStatus = "False";
            }
            Client.Open();
            Dictionary<string, string> ParameterList = new Dictionary<string, string>() { 
                { "Qtype", Qtype },
                { "UserID", Session["UserID"].ToString() },
                { "CategoryID", ddlCategory.SelectedValue },
                { "Active", ActiveStatus },
                { "SlotNo", txtSlotNo.Text },
                { "SlotSize", txtSlotSize.Text },
                { "NoofSamples", txtNoofSamples.Text },
                { "GroupSize", txtGroupSize.Text },
                { "FailedSlotNo",ddlFailedSlotNo.SelectedValue=="0" ?"": ddlFailedSlotNo.SelectedValue},
                { "PassedSlotNo",ddlPassedSlotNo.SelectedValue=="0" ?"": ddlPassedSlotNo.SelectedValue},
                {"ID" , LogicID}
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
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlCategory.SelectedValue == "0")
        {
            string str = lblHead.Text;
            Reset();
            lblHead.Text = str;
        }
        else
        {
            ddlFailedSlotNo.Items.Clear(); ddlPassedSlotNo.Items.Clear();
            try
            {
                System.Data.DataSet dsdata = GetCategorySlotNo(ddlCategory.SelectedValue);
                if (dsdata != null && dsdata.Tables.Count > 0)
                {
                    int RowsCnt = dsdata.Tables[0].Rows.Count;
                    if (RowsCnt < 1)
                    {
                        txtSlotNo.Text = "1";
                    }
                    else
                    {
                        txtSlotNo.Text = dsdata.Tables[0].Rows[RowsCnt - 1]["NextSlotNo"].ToString();
                    }
                    //Bind ddlFailedSlotNo
                    ddlFailedSlotNo.DataSource = dsdata.Tables[0];
                    ddlFailedSlotNo.DataTextField = "SlotNo";
                    ddlFailedSlotNo.DataValueField = "SlotNo";
                    ddlFailedSlotNo.DataBind();

                    //Bind ddlPassedSlotNo
                    ddlPassedSlotNo.DataSource = dsdata.Tables[0];
                    ddlPassedSlotNo.DataTextField = "SlotNo";
                    ddlPassedSlotNo.DataValueField = "SlotNo";
                    ddlPassedSlotNo.DataBind();
                }
                ddlFailedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
                ddlPassedSlotNo.Items.Insert(0, new ListItem("Select", "0"));
                dsdata.Dispose();
            }
            catch (Exception Ex)
            {
                Response.Write(Ex.Message);
            }
            //finally
            //{
            //    dsdata.Dispose();
            //}
        }
        UpdatePnlSelect.Update();
    }
    private System.Data.DataSet GetCategorySlotNo(string CategoryID)
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();

        Client.Open();
        System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "26" },
                { "UserID", Session["UserID"].ToString() },
                { "CategoryID", CategoryID }   
            });
        Client.Close();
        return dsdata;
    }
}
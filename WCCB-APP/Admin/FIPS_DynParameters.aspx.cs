using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Admin_FIPS_DynParameters : System.Web.UI.Page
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
                BindParameters();
            }
        }
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Set Parameters ID", "SetParametersID();", true);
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
    private void BindParameters()
    {
        FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            System.Data.DataSet dsdata = Client.GetDataset(new Dictionary<string, string>() { 
                { "Qtype", "6" },
                { "UserID", Session["UserID"].ToString() }                
            });
            Client.Close();

            if (dsdata != null && dsdata.Tables.Count > 0)
            {
                //Grd_Result.DataSource = dsdata.Tables[0];
                //Grd_Result.DataBind();

                Grd_PARAMETERS.DataSource = dsdata.Tables[0];
                Grd_PARAMETERS.DataBind();
            }
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }
    }
    private string GetCheckedValue(HtmlInputCheckBox ChkHSCODE)
    {
        return ChkHSCODE.Checked == true ? "1" : "0";
    }
    protected void LinkToggleStatus_Click(object sender, EventArgs e)
    {
        LinkButton LinkToggleStatus = (LinkButton)sender;
        string DBRowState = LinkToggleStatus.Attributes["data-RowState"].ToString();
        string DBParamState = LinkToggleStatus.Attributes["data-ParamState"].ToString();

        GridViewRow gvr = (GridViewRow)LinkToggleStatus.NamingContainer;
        HtmlInputCheckBox ChkHSCODE = (System.Web.UI.HtmlControls.HtmlInputCheckBox)gvr.FindControl("ChkHSCODE");
        HtmlInputCheckBox ChkIECODE = (System.Web.UI.HtmlControls.HtmlInputCheckBox)gvr.FindControl("ChkIECODE");
        HtmlInputCheckBox ChkMName = (System.Web.UI.HtmlControls.HtmlInputCheckBox)gvr.FindControl("ChkMName");
        HtmlInputCheckBox ChkCoO = (System.Web.UI.HtmlControls.HtmlInputCheckBox)gvr.FindControl("ChkCoO");

        string GridRowState = GetCheckedValue(ChkHSCODE) + "," + GetCheckedValue(ChkIECODE) + "," + GetCheckedValue(ChkMName) + "," + GetCheckedValue(ChkCoO);

        if (GridRowState == DBRowState)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "get value", "alert('You have not made any changes!');", true);
        }
        else
        {
            string[] ArrDBRowState = DBRowState.Split(',');
            string[] ArrGridRowState = GridRowState.Split(',');
            string[] ArrDBParamState = DBParamState.Split(',');

            string RetVal = "";
            for (int index = 0; index < ArrDBRowState.Length; index++)
            {
                if (ArrDBRowState[index] != ArrGridRowState[index])
                {
                    FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
                    CommonFunctions CF = new CommonFunctions();
                    try
                    {
                        Dictionary<string, string> DictOptions = new Dictionary<string, string>() { 
                            { "Qtype", "7" },
                            { "UserID", Session["UserID"].ToString() },
                            { "ConsignmentCode", LinkToggleStatus.CommandArgument},
                            { "Category", ArrDBParamState[index]},
                            { "Active", ArrGridRowState[index]=="1"?"True": "False" },
                        };

                        Client.Open();
                        RetVal = RetVal + Client.InsertUpdateDetails(DictOptions) + ",";
                        Client.Close();
                    }
                    catch (Exception Ex)
                    {
                        RetVal = Ex.Message;
                        Response.Write(Ex.Message);
                    }

                }
            }
            Int32 val = 0;
            if (Int32.TryParse(RetVal.Replace(",", ""), out val) == true && Convert.ToInt32(RetVal.Replace(",", "")) > 0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Parameter Updated successfully.');", true);
                BindParameters();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of Parameter(s)!');", true);
            }
        }





        //if()


        //FIPS_Admin.FIPS_AdminClient Client = new FIPS_Admin.FIPS_AdminClient();
        //CommonFunctions CF = new CommonFunctions();
        //try
        //{
        //    Client.Open();
        //    RetVal = Client.InsertUpdateDetails(new Dictionary<string, string>() { 
        //        { "Qtype", "7" },
        //        { "UserID", Session["UserID"].ToString() },
        //        { "ID", LinkToggleStatus.CommandArgument},
        //        { "Active", LinkToggleStatus.CommandName=="True"?"False": "True" },
        //    });
        //    Client.Close();
        //}
        //catch (Exception Ex)
        //{
        //    RetVal = Ex.Message;
        //    Response.Write(Ex.Message);
        //}

        //if (RetVal == "1")
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Insert", "alert('Parameter Updated successfully.');", true);
        //    BindParameters();
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error Insert", "alert('Error occurred while updating the Active status of a Parameter!');", true);
        //}
        UpdatePnlSelect.Update();
    }
    protected void linkbtntoggle_Click(object sender, EventArgs e)
    {
        LinkButton linkbtntoggle = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)linkbtntoggle.NamingContainer;
        System.Web.UI.HtmlControls.HtmlInputCheckBox chk1 = (System.Web.UI.HtmlControls.HtmlInputCheckBox)gvr.FindControl("ChkActiveInactive");

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "get value", "alert('" + chk1.Checked.ToString() + "');", true);
    }
}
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

public partial class Admin_FIPS_Set_Alerts : System.Web.UI.Page
{
    static int dir;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAlertData();
            BindCountry();
            dir = 1;
        }
    }

    void BindAlertData()
    {
        Div1.Visible = false;
        lbl_Div1.Text = "";
        //Fieldset2.Visible = true;
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.Fetch_alrets_inFIPS(txtSrchHSCodeID.Text, txtSrchIECODS.Text, ddlSrchCntry.SelectedValue.ToString(), txtSADFrmDate.Text, txtSADToDate.Text);
            client.Close();


            Session["MainDs"] = ds.Tables[0];
            GV_Alerts.DataSource = ds.Tables[0];
            GV_Alerts.DataBind();
        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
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

    void BindCountry()
    {
        Div1.Visible = false;
        lbl_Div1.Text = "";
        //Fieldset2.Visible = true;
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.Fetch_CountryList();
            client.Close();


            ddlCntry.DataSource = ds.Tables[0];
            ddlCntry.DataTextField = "CN";
            ddlCntry.DataValueField = "CD";
            ddlCntry.DataBind();
            ddlCntry.Items.Insert(0, new ListItem("SELECT", "0"));


            ddlSrchCntry.DataSource = ds.Tables[0];
            ddlSrchCntry.DataTextField = "CN";
            ddlSrchCntry.DataValueField = "CD";
            ddlSrchCntry.DataBind();
            ddlSrchCntry.Items.Insert(0, new ListItem("SELECT", "0"));
        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindAlertData();
    }

    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        txtSrchHSCodeID.Text = "";
        txtSrchIECODS.Text="";
        ddlSrchCntry.SelectedIndex = 0;
        txtSADFrmDate.Text = "";
        txtSADToDate.Text = "";
        BindAlertData();
    }

    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Alerts.PageIndex = e.NewPageIndex;
        BindAlertData();
    }

    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnActFlag = (HiddenField)e.Row.FindControl("hdnActFlag");
            LinkButton lnkAlerts = (LinkButton)e.Row.FindControl("lnkAlerts");
            if (hdnActFlag.Value == "Y")
                lnkAlerts.Text = "Deactivate";
            else
                lnkAlerts.Text = "Activate";
        }
    }
    protected void lnkAlerts_Click(object sender, EventArgs e)
    {
        LinkButton lnkAlerts = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAlerts.NamingContainer;
        HiddenField hdnID = (HiddenField)row.FindControl("hdnID");
        HiddenField hdnActFlag = (HiddenField)row.FindControl("hdnActFlag");
        Div1.Visible = false;
        lbl_Div1.Text = "";
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        string Result = "";
        try
        {
            string Status = "";
            if (hdnActFlag.Value == "Y")
                Status = "N";
            else
                Status = "Y";
            client.Open();
            Result = client.Update_alrets_inFIPS(hdnID.Value, Status);
            client.Close();

            BindAlertData();
        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while updating the data, Please try again later.".ToUpper();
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
    protected void grd_AllNew_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindAlertData();
        DataTable ds = (DataTable)GV_Alerts.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            GV_Alerts.DataSource = dvSortedView;
            GV_Alerts.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }

    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }

    protected void btn_SetAlert_Click(object sender, EventArgs e)
    {
        string result = InsertAlert();
        BindAlertData();
        if (result == "1")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "Alert has been set successfully";
        }
        else if (result == "2")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "HS Code is not correct.";
        }
        else if (result == "3")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "IE Code is not correct.";
        }
        else if (result == "4")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "Alert is already set for given criteria.";
        }
        else if (result == "5")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "Please enter either HS Code or IE Code or Importing Country.";
        }
    }

    string InsertAlert()
    {
        Div1.Visible = false;
        lbl_Div1.Text = "";
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        string Result = "";
        try
        {
            client.Open();
            Result = client.Insert_alrets_inFIPS(txtHSCode.Text, txtIECode.Text, ddlCntry.SelectedValue.ToString(), rdlAlertType.SelectedValue.ToString(), txtADFrmDate.Text, txtADToDate.Text);
            client.Close();
            txtHSCode.Text = "";
            txtIECode.Text = "";
            ddlCntry.SelectedIndex = 0;
            txtADFrmDate.Text = "";
            txtADToDate.Text = "";
            rdlAlertType.SelectedValue = "M";
            return Result;

        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while inserting the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Result;

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
       
    }

}

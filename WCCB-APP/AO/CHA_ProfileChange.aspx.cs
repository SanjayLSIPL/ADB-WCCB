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
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class AO_CHA_ProfileChange : System.Web.UI.Page
{
    static int dir;
    string ChaLicenSeNo = "", ChaAppliedfrmDate = "", ChaAppliedToDate = "", DateOfIssueFrmDate = "", DateOfIssueToDate = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindRcacAppForApproval();
            dir = 1;
        }
        else
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
        }
    }

    void BindRcacAppForApproval()
    {
        /// <summary>
        /// Purpose                     : To get the application detail for update the cha profile.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on July 2014.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindChaProfileUpdateForApproval(Session["PortID"].ToString(), ChaLicenSeNo, ChaAppliedfrmDate, ChaAppliedToDate, DateOfIssueFrmDate, DateOfIssueToDate);
            client.Close();

            GVAppDetailOnline.DataSource = ds;
            GVAppDetailOnline.DataBind();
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
            ds.Dispose();
            ds = null;
        }

    }
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        HiddenField hdnLicenceNo = (HiddenField)lnkProcess.FindControl("hdnLicenceNo");
        HiddenField hdnID = (HiddenField)lnkProcess.FindControl("hdnID");
        Session["CHA_LicenceNo"] = hdnLicenceNo.Value;
        Session["CHA_id"] = hdnID.Value;
        Response.Redirect("Process_CHA_ProfileUpdate.aspx");
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindRcacAppForApproval();
        ResetSearch();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To search the application detail for update the cha profile.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on July 2014.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        if (txtChaLicenseNo.Text == "AAACL1251FCHXXX")
        {
            ChaLicenSeNo = "";
        }
        else
        {
            ChaLicenSeNo = txtChaLicenseNo.Text;
        }

        if (txtDateOfIssueFrmDate.Text == "DD/MM/DDDD")
        {
            DateOfIssueFrmDate = "";
        }
        else
        {
            DateOfIssueFrmDate = txtDateOfIssueFrmDate.Text;
        }

        if (txtDateOfIssueToDate.Text == "DD/MM/DDDD")
        {
            DateOfIssueToDate = "";
        }
        else
        {
            DateOfIssueToDate = txtDateOfIssueToDate.Text;
        }
        if (txtAppliedFrmDate.Text == "DD/MM/DDDD")
        {
            ChaAppliedfrmDate = "";

        }
        else
        {
            ChaAppliedfrmDate = txtAppliedFrmDate.Text;
        }
        if (txtAppliedToDate.Text == "DD/MM/DDDD")
        {
            ChaAppliedToDate = "";
        }
        else
        {
            ChaAppliedToDate = txtAppliedToDate.Text;
        }

        try
        {
            client.Open();
            ds = client.BindChaProfileUpdateForApproval(Session["PortID"].ToString(), ChaLicenSeNo, ChaAppliedfrmDate, ChaAppliedToDate, DateOfIssueFrmDate, DateOfIssueToDate);
            client.Close();

            GVAppDetailOnline.DataSource = ds;
            GVAppDetailOnline.DataBind();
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
            ds.Dispose();
            ds = null;
        }

    }

    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all searching control.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on July 2014.

        /// </summary>
        txtAppliedFrmDate.Text = "";
        txtAppliedToDate.Text = "";
        txtChaLicenseNo.Text = "";
        txtDateOfIssueFrmDate.Text = "";
        txtDateOfIssueToDate.Text = "";
    }
    protected void GVAppDetailOnline_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindRcacAppForApproval();
        DataTable ds = (DataTable)GVAppDetailOnline.DataSource;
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

            GVAppDetailOnline.DataSource = dvSortedView;
            GVAppDetailOnline.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        /// <summary>
        /// Purpose                     : This function used to shorting data.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on July 2014.

        /// </summary>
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
}


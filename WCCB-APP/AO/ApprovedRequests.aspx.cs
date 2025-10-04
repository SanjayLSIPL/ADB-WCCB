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

public partial class AO_ApprovedRequests : System.Web.UI.Page
{
    static int dir;
    string ChaLicenSeNo = "", CHAName = "", ChaAppliedfrmDate = "", ChaAppliedToDate = "", DateOfIssueFrmDate = "", DateOfIssueToDate = "";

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
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            ApprovedCHA();
            dir = 1;
        }
    }
    void ApprovedCHA()
    {
        /// <summary>
        /// Purpose                     : TO APPROVED THE CHA REQUEST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.ApprovedCHAView(Session["PortID"].ToString(), ChaLicenSeNo, CHAName, ChaAppliedfrmDate, ChaAppliedToDate, DateOfIssueFrmDate, DateOfIssueToDate);
            client.Close();

            GV_Approved.DataSource = ds;
            GV_Approved.DataBind();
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

    protected void GV_Approved_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Approved.PageIndex = e.NewPageIndex;
        ApprovedCHA();
    }
    protected void lnkView_Click(object sender, EventArgs e)
    {
        LinkButton lnkView = (LinkButton)sender;
        HiddenField hdnLicNo = (HiddenField)lnkView.FindControl("hdnLicNo");
        Label lblStatus = (Label)lnkView.FindControl("lblStatus");
        Session["CHALicenseNo"] = hdnLicNo.Value;
        Session["Status"] = lblStatus.Text;
        Response.Redirect("ApprovedCHAFullDetails.aspx");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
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

        if (txtCHACompName.Text == "For Ex. XYZ PVT LTD")
        {
            CHAName = "";
        }
        else
        {
            CHAName = txtCHACompName.Text;
        }



        try
        {
            client.Open();
            ds = client.ApprovedCHAView(Session["PortID"].ToString(), ChaLicenSeNo, CHAName, ChaAppliedfrmDate, ChaAppliedToDate, DateOfIssueFrmDate, DateOfIssueToDate);
            client.Close();

            GV_Approved.DataSource = ds;
            GV_Approved.DataBind();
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        ApprovedCHA();
        ResetSearch();
    }
    void ResetSearch()
    {
        txtAppliedFrmDate.Text = "";
        txtAppliedToDate.Text = "";
        txtCHACompName.Text = "";
        txtChaLicenseNo.Text = "";
        txtDateOfIssueFrmDate.Text = "";
        txtDateOfIssueToDate.Text = "";

    }
    protected void GV_Approved_Sorting(object sender, GridViewSortEventArgs e)
    {
        ApprovedCHA();
        //DataTable ds = (DataTable)GV_Approved.DataSource;
        DataSet ds = (DataSet)GV_Approved.DataSource;
        DataTable dtSortTable = ds.Tables[0];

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

            GV_Approved.DataSource = dvSortedView;
            GV_Approved.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        /// <summary>
        /// Purpose                     : This function used to shorting data.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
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
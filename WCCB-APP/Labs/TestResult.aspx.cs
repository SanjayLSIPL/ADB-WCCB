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
using Laboratory;
using System.Data.SqlClient;
using FSSAI_ImportLogin;

public partial class Labs_TestResult : System.Web.UI.Page
{
    bool flag = false;
    string LabID;
    string SampleID = "", HSCode = "", SampleReceiptFromDate = "", SampleReceiptToDate = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            LabID = Session["LabID"].ToString();
	    if(!IsPostBack){
	     BindPendingResult();
	    }
            
        }
    }


    void BindPendingResult()
    {

        /// <summary>
        /// Purpose                     : List of Application(s) Pending for Test Result(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindPendingResults(LabID);
            gv_Appication.DataSource = ds;
            gv_Appication.DataBind();

            Client.Close();
            Sflag = true;
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    protected void lnk_ResultUpdate_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To process the application for update the test report.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LinkButton lnk = (LinkButton)sender;
        Label lbl = (Label)lnk.FindControl("lbl_SampleID");
        Session["SampleID1"] = lbl.Text;
        Response.Redirect("~/Labs/ResultUpdate.aspx");
    }

    //
    protected void lnkViewPrm_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        Label lbl = (Label)lnk.FindControl("lbl_SampleID");
        Session["SampleID1"] = lbl.Text;
        Response.Redirect("~/Labs/ParameterstoTest.aspx");
    }
    protected void gv_Appication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To indicate the sample which pending for test result from 10 or more days.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hid = (HiddenField)e.Row.FindControl("hid_Diff");
            Image img = (Image)e.Row.FindControl("AlertRed");
            if (int.Parse(hid.Value) > 10)
            {
                img.Visible = true;
                flag = true;
            }
            else
            {
                img.Visible = false;

            }
        }
        if (flag == true)
        {
            R_Indicater.Visible = true;
        }
    }


    protected void gv_Appication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Appication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {

            BindPendingResult();
        }
        else
        {
            Search();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindPendingResult();
        ResetSearch();
    }

    void Search()
    {


        /// <summary>
        /// Purpose                     :  This function is used for search the List of Application(s) Pending for Test Result(s) update by the lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        MyProperties MyProp = new MyProperties();

        DataSet ds = new DataSet();

        if (txtSrchSampleID.Text == "6090220134DVXXX" || txtSrchSampleID.Text == "")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSrchSampleID.Text.Trim();
        }
        if (txtSrchHSCode.Text == "02021xxx" || txtSrchHSCode.Text == "")
        {
            HSCode = "";
        }
        else
        {
            HSCode = txtSrchHSCode.Text.Trim();
        }

        if (txtSampleReceiptFromDate.Text == "DD/MM/YYYY" || txtSampleReceiptFromDate.Text == "")
        {
            SampleReceiptFromDate = "";
        }
        else
        {
            SampleReceiptFromDate = txtSampleReceiptFromDate.Text;
        }
        if (txtSampleReceiptToDate.Text == "DD/MM/YYYY" || txtSampleReceiptToDate.Text == "")
        {
            SampleReceiptToDate = "";
        }
        else
        {
            SampleReceiptToDate = txtSampleReceiptToDate.Text;
        }

        MyProp.SampleID = SampleID;
        MyProp.HSCode = HSCode;
        MyProp.SampleReceiptFromDate = SampleReceiptFromDate;
        MyProp.SampleReceiptToDate = SampleReceiptToDate; ;
        MyProp.LabID = Session["LabID"].ToString();

        DataSet DS = new DataSet();

        try
        {
            Sflag = false;
            Client.Open();
            DS = Client.BindPendingResultsSearch(MyProp);
            gv_Appication.DataSource = DS;
            gv_Appication.DataBind();
            Sflag = false;
            Client.Close();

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     :  This function is used for reset the controls on the page .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        txtSampleReceiptFromDate.Text = "";
        txtSampleReceiptToDate.Text = "";
        txtSrchHSCode.Text = "";
        txtSrchSampleID.Text = "";
    }
}

using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.IO;
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using Laboratory;
using System.Globalization;

public partial class Labs_ViewPDFReport : System.Web.UI.Page
{
    string LabID;
    string SampleID = "", Result = "", ResultDeclaredfrmDate = "", ResultDeclaredToDate = "", PortID = "", LabCode = "";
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
            if (!IsPostBack)
            {
                BindAllTested();
            }
        }
        
    }

    void BindAllTested()
    {
        /// <summary>
        /// Purpose                     : To bind the List and Summary of Tested Sample(s).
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
            ds = Client.BindAllTested(LabID);
            Client.Close();
            grd_Summary.DataSource = ds;
            grd_Summary.DataBind();

            drpPortName.DataSource = ds.Tables[1];
            drpPortName.DataTextField = "port_name";
            drpPortName.DataValueField = "port_id";
            drpPortName.DataBind();

            drpPortName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-Select-", "0"));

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
    protected void grd_Summary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_RowDataBound event of the grd_Summary to bind the row with some spacific condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_Report = (Label)e.Row.FindControl("lbl_Report");
                HyperLink ReportPDF = (HyperLink)e.Row.FindControl("ReportPDF");
                LinkButton ReportHTMT = (LinkButton)e.Row.FindControl("ReportHTMT");
            }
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
        }
    }

    protected void grd_Summary_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_PageIndexChanging used to cange the Page Index.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        grd_Summary.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindAllTested();
        }
        else
        {
            Search();
        }
    }

    protected void ReportHTMT_Click(object sender, EventArgs e)
    {
        LinkButton ReportHTMT = (LinkButton)sender;
        HiddenField hdnSID = (HiddenField)ReportHTMT.FindControl("hdnSID");
        HiddenField hdn_resultdeclared = (HiddenField)ReportHTMT.FindControl("hdn_resultdeclared");

        Session["SID"] = hdnSID.Value;
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        DateTime dtt = Convert.ToDateTime(hdn_resultdeclared.Value, format);
        DateTime dtt1 = Convert.ToDateTime("06/2/2015", format);
        if (dtt >= dtt1)
        {
            Response.Redirect("LabTestedReportBformat.aspx", false);
        }
        else
        {
            Response.Redirect("LabTestedReport.aspx", false);
        }
    }

  protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindAllTested();
        ResetSearch();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : this Function is used  to search the List of Summary of Tested Sample(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        MyProperties MyProp = new MyProperties();

        DataSet DS = new DataSet();

        if (txtSrchSampleID.Text == "6090220134DVXXX" || txtSrchSampleID.Text == "")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSrchSampleID.Text.Trim();
        }
        if (txtResult.Text == "Pass Or Fail" || txtResult.Text == "")
        {
            Result = "";
        }
        else
        {
            Result = txtResult.Text.Trim();
        }

        if (txtResultDeclaredfrmDate.Text == "DD/MM/YYYY" || txtResultDeclaredfrmDate.Text == "")
        {
            ResultDeclaredfrmDate = "";
        }
        else
        {
            ResultDeclaredfrmDate = txtResultDeclaredfrmDate.Text;
        }
        if (txtResultDeclaredToDate.Text == "DD/MM/YYYY" || txtResultDeclaredToDate.Text == "")
        {
            ResultDeclaredToDate = "";
        }
        else
        {
            ResultDeclaredToDate = txtResultDeclaredToDate.Text;
        }

        if (drpPortName.SelectedIndex == 0)
        {
            PortID = "";

        }
        else
        {
            PortID = drpPortName.SelectedValue;
        }

        if (txtLabCodeNo.Text == "")
        {
            LabCode = "";

        }
        else
        {
            LabCode = txtLabCodeNo.Text.Trim();
        }

        MyProp.SampleID = SampleID;
        MyProp.Result = Result;
        MyProp.ResultDeclaredfrmDate = ResultDeclaredfrmDate;
        MyProp.ResultDeclaredToDate = ResultDeclaredToDate;
        MyProp.LabID = Session["LabID"].ToString();
        MyProp.LabCodeNo = LabCode;
        MyProp.PortId = PortID;


        try
        {
            Client.Open();
            DS = Client.BindAllTestedSearch(MyProp);
            Client.Close();
            grd_Summary.DataSource = DS;
            grd_Summary.DataBind();

            Sflag = false;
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
        txtSrchSampleID.Text = "";
        txtResult.Text = "";
        txtResultDeclaredfrmDate.Text = "";
        txtResultDeclaredToDate.Text = "";
    }
}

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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using System.IO;

public partial class TEST_NOC : System.Web.UI.Page
{
    string App_ID, HS, BOE, Item;
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
           

            if (!IsPostBack)
            {
                
                App_ID=Session["App_ID"].ToString();
                HS= Session["HS"].ToString();
                BOE= Session["BOE"].ToString();
                Item= Session["Item"].ToString();
                GetDetails();
                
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

    void GetDetails()
    {
        /// <summary>
        /// Purpose                     : To bind the application details for NOC certificate.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
       /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindNOCCerificate(App_ID, HS, BOE, Item);
            client.Close();

          if (ds.Tables[0].Rows.Count > 0)
            {
             lblNocNumber.Text = ds.Tables[0].Rows[0]["NOCNo"].ToString();//;
             lblIGMNo.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
             lblBENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lblBEDt.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lblImpCode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lblCHANm.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            lblPortEntry.Text = ds.Tables[0].Rows[0]["PLoc"].ToString();
            Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
            lblRemark.Text = ds.Tables[0].Rows[0]["Rem"].ToString();
            lblFdImpby.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            gridProductDtls.DataSource = ds.Tables[3];
            gridProductDtls.DataBind();
            lbl_DT.Text = ds.Tables[0].Rows[0]["NOCDt"].ToString();
            ImporterLicenseStatus objlic = new ImporterLicenseStatus();           
            lblImpLicenseNo.Text = objlic.CheckImporterLicenseStatus(ds.Tables[0].Rows[0]["IEC"].ToString());
           }
          else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "here is some problem in showing NOC certificate. Please contact system administrator for the details."), true);
            }
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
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

    protected void btn_ListNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListIssuedNOC.aspx");
    }
    protected void btn_ListGenNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Issuenoc.aspx");
    }
    protected void btn_ListRecommNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/SamplesFor_NOC_Approval.aspx");
    }

    protected void gridProductDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 16.11.2015
            e.Row.Cells[5].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 16.11.2015
        }
    }
    
}

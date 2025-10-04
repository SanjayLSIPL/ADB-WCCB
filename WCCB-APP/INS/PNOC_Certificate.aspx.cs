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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using System.IO;
using INS_PNOC;
using FSSAI_ImportLogin;
using InspectionOfficer;

public partial class PNOC_Certificate : System.Web.UI.Page
{
    string App_ID, HS, BOE, Item;
    protected void Page_Load(object sender, EventArgs e)
    {
       

        if (!IsPostBack)
        {
            App_ID = this.Context.Items["App_ID"].ToString();
            HS = this.Context.Items["HS"].ToString();
            BOE = this.Context.Items["BOE"].ToString();
            Item = this.Context.Items["Item"].ToString();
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
        /// Purpose                     : To get the application details for bind PNOC certificate .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        INS_PNOCClient client = new INS_PNOCClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindPNOCCerificate(App_ID, HS, BOE, Item);
            client.Close();

          if (ds.Tables[0].Rows.Count > 0)
            {

                lblNocNumber.Text = ds.Tables[0].Rows[0]["PNOCNo"].ToString();//;
                lblBENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lblBEDt.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
               // lblComName.Text = ds.Tables[0].Rows[0]["ComName"].ToString();
               // lblCompanyAddess.Text = ds.Tables[0].Rows[0]["ComAdd"].ToString();
                lblPortAdd.Text = ds.Tables[1].Rows[0]["AO_Details"].ToString();
                lblPNOCDate.Text = ds.Tables[0].Rows[0]["PNOCDate"].ToString();
                lblPrdDesc.Text = ds.Tables[0].Rows[0]["DESC"].ToString();
                Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["Port"].ToString();
           }

           else

            {
               // ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "here is some problem in showing P-NOC certificate. Please contact system administrator for the details.;window.location='AOLogin.aspx';"), true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('here is some problem in showing P-NOC certificate. Please contact system administrator for the details.');window.location ='INSPHome.aspx';", true);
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
        Response.Redirect("../INS/ListIssued_TONOC.aspx");
    }
    protected void btn_ListGenPNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("PrintPNOC.aspx");
    }

    protected void btn_ListGenNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/Issuenoc_TO.aspx");
    }
    protected void btn_ListVI_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/updateVisualInsp.aspx");
    }
}

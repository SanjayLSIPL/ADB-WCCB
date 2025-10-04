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
//using iTextSharp.text.log;
//using iTextSharp.text.pdf.draw;
//using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using System.IO;

public partial class AO_Retest_NOC_Certificate : System.Web.UI.Page
{
    string App_ID, HS, BOE, Item;
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            BOE = Session["BOE"].ToString();
            HS = Session["HS"].ToString();
            App_ID = Session["App_ID"].ToString();
            Item = Session["Item"].ToString();

            if (!IsPostBack)
            {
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
        //App_ID = "ICA20121000005592";// Session["App_ID"].ToString();
        //HS = "08081000";//Session["HS"].ToString();
        //BOE = "0567567";//Session["BOE"].ToString();
        //Item = "1";//Session["Item"].ToString();

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Retest_BindNOCCerificate(App_ID, HS, BOE, Item);
            client.Close();


            //lblDate.Text = ds.Tables[0].Rows[0]["CrrDate"].ToString();//
            lblNocNumber.Text = ds.Tables[0].Rows[0]["NOCNo"].ToString();//;
            //lblImportedBy.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            //lblAppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
            //lblAppDt.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
            lblIGMNo.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
            //lblIGMDt.Text = "";
            lblBENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lblBEDt.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lblImpCode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lblCHANm.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            //lblInspectedOn.Text = ds.Tables[3].Rows[0]["VIDATE"].ToString();
            //lblPortEntry.Text = ds.Tables[0].Rows[0]["Port"].ToString();
            //Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["Port"].ToString();
            //lblSeal.Text = ""; //"Seal";  
        lblPortEntry.Text = ds.Tables[0].Rows[0]["PLoc"].ToString();
            Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
            lblRemak.Text = ds.Tables[0].Rows[0]["Rem"].ToString();

            lblFdImpby.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();

            gridProductDtls.DataSource = ds.Tables[3];
            gridProductDtls.DataBind();
           // lbl_DT.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
            lbl_DT.Text = ds.Tables[0].Rows[0]["NOCDt"].ToString();

            ImporterLicenseStatus objlic = new ImporterLicenseStatus();

            lblImpLicenseNo.Text = objlic.CheckImporterLicenseStatus(ds.Tables[0].Rows[0]["IEC"].ToString());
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
        Response.Redirect("../AO/ReTest_ListIssuedNOC.aspx");
    }
    protected void btn_ListGenNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ReTest_ListPendingNOC.aspx");
    }
}

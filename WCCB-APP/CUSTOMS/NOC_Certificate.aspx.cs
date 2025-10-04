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

public partial class TEST_NOC : System.Web.UI.Page
{
    string App_ID, HS, BOE, Item;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CST")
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

    }

    void GetDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used to Get application details.
        /// Created by                  : FICS Dovelopment Team
        /// Created on                  : FEB 2011
        /// Modification History        : Comments Added by Nandan on 14-06-2016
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
            lblNocNumber.Text = ds.Tables[0].Rows[0]["NOCNo"].ToString();//;
            lblIGMNo.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
            //lblIGMDt.Text = "";
            lblBENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lblBEDt.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lblImpCode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lblCHANm.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            //lblInspectedOn.Text = ds.Tables[3].Rows[0]["VIDATE"].ToString();
            lblPortEntry.Text = ds.Tables[0].Rows[0]["PLoc"].ToString();
            Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
            lblFdImpby.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            gridProductDtls.DataSource = ds.Tables[3];
            gridProductDtls.DataBind();
            //lbl_DT.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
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

  
}

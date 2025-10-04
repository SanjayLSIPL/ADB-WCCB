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
using System.IO;
using FSSAI_Officer;
using FSSAI_ImportLogin;


public partial class TEST_RejectionReport : System.Web.UI.Page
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
            BindProductDetails();
        }
    }
  



    private void BindProductDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used To bind the Product Details.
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
            ds = client.BindNONConCerificate(App_ID, HS, BOE, Item);
            client.Close();

            lblBEDt.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString(); //"Nov 23 2012";
            lblBENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();// "ICA20120500002943";
            lblCHANm.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            lblFdImpby.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();//"MARICO LIMITED-FORMERLY KNOWN AS MARICO INDS. LTD.";
            lblIGMNo.Text = ds.Tables[0].Rows[0]["IGM"].ToString();//"ICA20120500002943";
            lblImpLicenseNo.Text = ds.Tables[0].Rows[0]["IEC"].ToString();//"ICA20120500002943";
            lblPortEntry.Text = ds.Tables[0].Rows[0]["PLoc"].ToString();
            Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
            lblRemark.Text = ds.Tables[0].Rows[0]["Rem"].ToString();
            lblNocNumber.Text = ds.Tables[0].Rows[0]["NOCNum"].ToString();//;
            gridProductDtls.DataSource = ds.Tables[3];
            gridProductDtls.DataBind();
            lbl_DT.Text = ds.Tables[0].Rows[0]["NOCDt"].ToString();
            ImporterLicenseStatus objlic = new ImporterLicenseStatus();

            lblLicenseNo.Text = objlic.CheckImporterLicenseStatus(ds.Tables[0].Rows[0]["IEC"].ToString());
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMO";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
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

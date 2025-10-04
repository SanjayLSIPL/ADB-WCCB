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


public partial class AO_NotInScope_NCC_Certificate : System.Web.UI.Page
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
                App_ID = Session["App_ID"].ToString();
                HS = Session["HS"].ToString();
                BOE = Session["BOE"].ToString();
                Item = Session["Item"].ToString();
                BindProductDetails();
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
    /// <summary>
    /// Purpose                     : To bind the Product Details
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : 
    /// Modification History        : Comments Added by Saroj on 30-11-2012
    /// </summary>

    private void BindProductDetails()
    {
        //App_ID = "ICA20120800005348";
        //BOE = "7695329";
        //HS = "08051000";
        //Item = "1";

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNONConCerificate(App_ID, HS, BOE, Item);
            client.Close();

       if (ds.Tables[5].Rows.Count > 0)

          {

            lblBEDt.Text = ds.Tables[5].Rows[0]["BOEDt"].ToString(); //"Nov 23 2012";
            lblBENo.Text = ds.Tables[5].Rows[0]["BOE"].ToString();// "ICA20120500002943";
            lblCHANm.Text = ds.Tables[5].Rows[0]["CHA"].ToString();
            //if (lblCHANm.Text.Contains("Applied"))
            //{
            //    lblChaLNo.Text = "NA";
            //}
            //else
            //{
            //    lblChaLNo.Text = ds.Tables[0].Rows[0]["CHALCNCE"].ToString();//"ICA20120500002943";
            //}

            lblFdImpby.Text = ds.Tables[5].Rows[0]["IMPCo"].ToString();//"MARICO LIMITED-FORMERLY KNOWN AS MARICO INDS. LTD.";
            //lblIGMDt.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();//"Nov 23 2012";
            lblIGMNo.Text = ds.Tables[5].Rows[0]["IGM"].ToString();//"ICA20120500002943";
            //lblImoportedBy.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();//"MARICO LIMITED-FORMERLY KNOWN AS MARICO INDS. LTD.";
            lblImpLicenseNo.Text = ds.Tables[5].Rows[0]["IEC"].ToString();//"ICA20120500002943";
            //lblInspectedOn.Text = ds.Tables[0].Rows[0]["VIDATE"].ToString();
            //lblRemark.Text = ds.Tables[0].Rows[0]["Rem"].ToString(); "Remark by the AO";
            //lblSubject.Text = "XXXXXXXX"; //ds.Tables[0].Rows[0]["Rem"].ToString();"for the rejection of consignment";
            //lblVesselNm.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();//"Vessel 001"; 


            //lblPortEntry.Text = ds.Tables[0].Rows[0]["Port"].ToString();
            //Lbl_PortEntry.Text = ds.Tables[0].Rows[0]["Port"].ToString();
            lblPortEntry.Text = ds.Tables[5].Rows[0]["PLoc"].ToString();
            Lbl_PortEntry.Text = ds.Tables[5].Rows[0]["StateName"].ToString();
            lblRemark.Text = ds.Tables[5].Rows[0]["Rem"].ToString();
            lblNocNumber.Text = ds.Tables[5].Rows[0]["NOCNum"].ToString();//;
          
             gridProductDtls.DataSource = ds.Tables[3];
             gridProductDtls.DataBind();
             //***********Added By Jitendra as on 26.05.2015******************//
             if (ds.Tables[4].Rows.Count > 0)
             {
                 if (ds.Tables[4].Rows[0]["Status"].ToString() == "Not In Scope")
                 {
                     btn_ListGenNCC.Visible = true;
                     btn_ListGenNOC.Visible = false;

                 }
                 else
                 {
                     btn_ListGenNCC.Visible = false;
                     btn_ListGenNOC.Visible = true;

                 }
             }
           //******************End*********************************************//
                
            
        
            // lbl_DT.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
            lbl_DT.Text = ds.Tables[5].Rows[0]["NOCDt"].ToString();

            //lblLicenseNo.Text=ds.Tables[0].Rows[0]["IEC"].ToString();
            ImporterLicenseStatus objlic = new ImporterLicenseStatus();

            lblLicenseNo.Text = objlic.CheckImporterLicenseStatus(ds.Tables[5].Rows[0]["IEC"].ToString());
            if (lblLicenseNo.Text == "NA")
                lblLicenseNo.Text = "N/A";

            if (ds.Tables[2].Rows.Count > 0 && ds.Tables[2].Rows[0]["LabName"].ToString() != "" && ds.Tables[0].Rows[0]["ApplyRetest"].ToString() == "")
            {
                btn_Confirm.Visible = true;
            }
            else
            {
                btn_Confirm.Visible = false;
            }

         
          }

         else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "here is some problem in showing NCC certificate. Please contact system administrator for the details."), true);
            }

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
    protected void btn_ListNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListNOC_FIPS.aspx");
    }
    protected void btn_ListGenNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListNOC_FIPS.aspx");
    }
    protected void btn_Confirm_Click(object sender, EventArgs e)
    {
        //BOE = Session["BOE"].ToString();
        //HS = Session["HS"].ToString();
        //App_ID = Session["App_ID"].ToString();
        //Item = Session["Item"].ToString();
        Session["NCCtoNOC"] = "NCCtoNOC";
        Response.Redirect("../AO/NOC.aspx");
    }


    protected void btn_ListGenNCC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/RejRecommAfterScr.aspx");
    }
}

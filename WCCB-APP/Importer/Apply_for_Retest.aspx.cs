using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using ReTest;
using FSSAI_ImportLogin;

public partial class CHA_Apply_for_Retest : System.Web.UI.Page
{

    string App_ID, BOE, HS, ITEM, IECODE, SampleID, MassageST;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        App_ID = Session["App_ID"].ToString();
        BOE = Session["BOE"].ToString();
        HS = Session["HS"].ToString();
        ITEM = Session["ITEM"].ToString();
        IECODE = Session["IECODE"].ToString();
        SampleID = Session["SampleID"].ToString();


        if (!IsPostBack)
        {
            BindNOCForm();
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

    void BindNOCForm()
    {
        /// <summary>
        /// Purpose                 : This function is used  to Retrive the Details of Applications of issued NCC. 
        /// Created by              : FICS Development Team
        /// Created on              : July, 2011
        /// Modification History    : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindNOCCerificate(App_ID, HS, BOE, ITEM);
            client.Close();
            lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
            lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
            lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
            lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();
            gvDetails.DataSource = ds.Tables[2];
            gvDetails.DataBind();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
    /// <summary>
    /// Purpose                 : Function to apply rejected NOC application for ReTest case. 
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    protected void btnReTest_Click(object sender, EventArgs e)
    {
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (txtRemarks.Text.Trim() != "")
            {
                string I = string.Empty;
                client.Open();
                I = client.ApplyForReTest(App_ID, BOE, HS, ITEM, SampleID, txtRemarks.Text,IECODE);
                
                client.Close();
                if (I == "1")
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Application has been submitted successfully for re-testing.";
                    btnReTest.Visible = false;
                    Btn_Back.Visible = true;
                }
                else
                {
                    Div7.Visible = true;
                    lblMessage.Text = I;
                }
            }
            else
            {
                lblMessage.Text = "Enter Remark";
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Importer/RejectedNOC.aspx");
    }
    protected void Btn_Back_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Importer/RejectedNOC.aspx");
    }
}

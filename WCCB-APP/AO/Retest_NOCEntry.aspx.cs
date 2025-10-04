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
using ReTest;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class AO_Retest_NOCEntry : System.Web.UI.Page
{
    string CID_A, HS, BOE, item, AOID, SamID;
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            CID_A = Session["App_ID"].ToString();
            HS = Session["HS"].ToString();
            BOE = Session["BOE"].ToString();
            item = Session["item"].ToString();
            AOID = Session["AOID"].ToString();
            SamID = Session["SampleID"].ToString();
            BindNOCForm();
        if(IsPostBack)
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
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();


        try
        {
            client.Open();
            DataSet ds = client.BindNOCForm(CID_A, HS, BOE, item);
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

            gvDetails.DataSource = ds.Tables[1];
            gvDetails.DataBind();

            BindSampleResult(ds.Tables[2]);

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
        }


    }
    private void BindSampleResult(DataTable dt)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {

                GV_Result.Visible = true;
                GV_Result.DataSource = dt;
                GV_Result.DataBind();
            }
            else
            {
                GV_Result.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            //ErrMsg = Ex.Message.ToString();
        }
    }

    protected void btn_Approve_Click(object sender, EventArgs e)
    {
        ProcessNOC("APP");
        Response.Redirect("Retest_NOC_Certificate.aspx");
    }
    protected void btn_Reject_Click(object sender, EventArgs e)
    {
        ProcessNOC("REJ");
        Response.Redirect("Retest_NCC_Certificate.aspx");
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReTest_ListPendingNOC.aspx");
    }
    void ProcessNOC(string Status)
    {
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();


        try
        {
            client.Open();
            client.IssueNOC(lbl_AppNo.Text, HS, BOE, DateTime.Today.ToString(), Status, txt_Remarks.Text, AOID, item, SamID);
            client.Close();

            string sts;
            if (Status.Trim() == "APP")
            {
                sts = "Approved";
            }
            else
            {
                sts = "Rejected";
            }
            BindUserDetailsForMailMsg("You applied for NOC Certificate has been " + sts);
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
        }


    }

    void BindUserDetailsForMailMsg(string Msg)
    {
        /// <summary>
        /// Purpose                     : TO SENT MAIL AND MESSAGE TO THE USER.
        /// Created by                  : BHANU PRATAP
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By BHANU on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
//CID_A
//Session["CID_A"].ToString()
            client.Open();

            
        if (!string.IsNullOrEmpty(Convert.ToString(Session["CID_A"])))//line added by manzoor
          {

            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
          }
            client.Close();
            if (DSUserDetails.Tables.Count > 0)// created by nandan rai(10/08/2015) only if condition if(DSUserDetails.Tables.Count>0)
            {
                string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(),
                DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(),
                DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
            }//end nandan rai
        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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

        }
    }
}

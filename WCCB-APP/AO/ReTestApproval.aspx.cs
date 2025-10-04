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
using System.Text;
using FSSAI_ImportLogin;
using ReTest;

public partial class AO_ReTestApproval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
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
        /// Purpose                     : Function to bind the COMMODITY details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Mukesh on 18-10-2012
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNOCForm(Session["CID_A"].ToString(), Session["HS_RET"].ToString(), Session["BOE_RET"].ToString(), Session["ITEM__RET"].ToString(),"");
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
                lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
                lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
                lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
                lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
                lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
                //Session["ImpEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                //Session["ImpMobile"] = ds.Tables[0].Rows[0]["ImpMob"].ToString();
                //Session["CHAEmail"] = ds.Tables[0].Rows[0]["CHAEmail"].ToString();
                //Session["CHAMobile"] = ds.Tables[0].Rows[0]["CHAMob"].ToString();
                lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
                lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();
                lbluserRmarks.Text = ds.Tables[11].Rows[0]["Remarks"].ToString();
            }


        }

        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred : Please try again later.";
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
            ds.Dispose();
            ds = null;
        }
    }
    private void UpdateRetestStatus(string Decision)
    {
        /// <summary>
        /// Purpose : Functions TO update AO's decision on retest request. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = true;
        lbl_Success.Text = "";

        try
        {
            client.Open();
            client.UpdateAO_Approval(Session["CID_A"].ToString(), Session["BOE_RET"].ToString(), Session["HS_RET"].ToString(), Decision, txt_Remarks.Text, Session["ITEM__RET"].ToString(), Session["AOID"].ToString());
            client.Close();

            if (Decision == "A")
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Retest Approval GRANTED SUCCESSFULLY For Consignment ID " + Session["CID_A"].ToString();
                btn_Approve.Enabled = false;
                btn_reject.Enabled = false;
                btn_Cancel.Text = "Go Back";
            }
            else if (Decision == "R")
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Retest Approval REJECTED SUCCESSFULLY For Consignment ID " + Session["CID_A"].ToString();
                btn_Approve.Enabled = false;
                btn_reject.Enabled = false;
                btn_Cancel.Text = "Go Back";
            }

        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "An Error Occurred : Details NOT Saved, Please relogin and try again later.";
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
    protected void btn_Approve_Click(object sender, EventArgs e)
    {
        UpdateRetestStatus("A");
    }
    protected void btn_reject_Click(object sender, EventArgs e)
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        if (txt_Remarks.Text.Length <= 0)
        {
            ER.Visible = true;
            lbl_ER.Text = "Please enter Reason/Remarks For Rejection";
        }
        else
        {
            UpdateRetestStatus("R");
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListRetest.aspx");
    }
}

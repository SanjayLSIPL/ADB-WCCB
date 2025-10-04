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
using ReTest;
using FSSAI_ImportLogin;

public partial class CHA_Module_ApplyForReTest : System.Web.UI.Page
{
    string App_ID, BOE, HS, ITEM, LicenseNo, MassageST;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            App_ID = Session["App_ID"].ToString();
            BOE = Session["BOE"].ToString();
            HS = Session["HS"].ToString();
            ITEM = Session["ITEM"].ToString();
            LicenseNo = Session["LicenseNo"].ToString();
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
    /// <summary>
    /// Purpose                 : Function to Retrive the Details of Applications of issued NOC. 
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    void BindNOCForm()
    {
        //FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //CommonFunctions CF = new CommonFunctions();
        //DataSet ds = new DataSet();
        //try
        //{
        //    client.Open();
        //    ds = client.BindNOCCerificate(App_ID, HS, BOE, ITEM);
        //    client.Close();
        //    lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
        //    lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
        //    lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
        //    lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
        //    lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
        //    lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
        //    lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
        //    lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
        //    gvDetails.DataSource = ds.Tables[3];
        //    gvDetails.DataBind();
        //}
        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    LGN.Open();
        //    MassageST = Ex.Message + " On " + Ex.StackTrace;
        //    int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
        //    LGN.Close();
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C701')", true);
        //}
        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref client);
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //    ds.Dispose();
        //    ds = null;
        //}
    }
    /// <summary>
    /// Purpose                 : Function to apply rejected NOC application for ReTest case. 
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    protected void btnReTest_Click(object sender, EventArgs e)
    {
        //ReTestClient client = new ReTestClient();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //CommonFunctions CF = new CommonFunctions();
        //try
        //{
        //    if (txtRemarks.Text.Trim() != "")
        //    {
        //        client.Open();
        //        client.ApplyForReTest(App_ID, BOE, HS, ITEM, txtRemarks.Text, LicenseNo);
        //        client.Close();
        //        tblMain.Visible = false;
        //        tblMsg.Visible = true;
        //    }
        //    else
        //    {
        //        lblMessage.Text = "Enter Remark";
        //    }
        //}
        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    LGN.Open();
        //    MassageST = Ex.Message + " On " + Ex.StackTrace;
        //    int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
        //    LGN.Close();
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed.Error Code : C702')", true);
        //}
        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref client);
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //}
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //Response.Redirect("ListRejNOC.aspx");
    }
}

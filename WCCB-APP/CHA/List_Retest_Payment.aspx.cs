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


public partial class CHA_List_Retest_Payment : System.Web.UI.Page
{

    string LicenseNo = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        LicenseNo = Session["LicenseNo"].ToString();
        BtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnClose.UniqueID, "");
        HypOnline.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypOnline.UniqueID, "");
        HypDemand.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypDemand.UniqueID, "");

        if (!IsPostBack)
        {
            BindAppForPayment();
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


    void BindAppForPayment()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the list of Retest Application(s) which payment is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ReTestClient client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindReTestCase_forPayment(LicenseNo);
            client.Close();
            Session["dtGrid"] = ds.Tables[1];
            grid1.DataSource = ds.Tables[0];
            grid1.DataBind();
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
            ds.Dispose();
            ds = null;
        }
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField hdnAppID = (HiddenField)Row.FindControl("hdnAppID");
        HiddenField hdnAMT = (HiddenField)Row.FindControl("hdnAMT");
        HiddenField hdnHS = (HiddenField)Row.FindControl("hdnHS");
        HiddenField hdnItem = (HiddenField)Row.FindControl("hdnItem");

        Session["CID_A"] = hdnAppID.Value;
        Session["Amount"] = hdnAMT.Value;
        Session["Pay"] = hdnAMT.Value;
        Session["Tax"] = "0";
        Session["Sample"] = "1";
        Session["HSCODE"] = hdnHS.Value;
        Session["Item"] = hdnItem.Value;

        //this.MPE1.Show();

        //Added By Jitendra as on 25-04-2014
        HiddenField hdnTransId = (HiddenField)Row.FindControl("hdnTransId");
        Session["TxnRefID"] = hdnTransId.Value;
        
        if (lnkProcess.Text == "Pay")
        {
            Session["ReTest"] = "Y";
            Session["PaymentType"] = "Online";//Added by jitendra as on 25-04-2014
            Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
        }
        else
        {
            Session["ReTest"] = "Y";
            Session["PaymentType"] = "Online";//Added by jitendra as on 25-04-2014
            Response.Redirect("~/CHA/VerifyPayment.aspx");
        }
    }

    protected void HypOnline_Click(object sender, EventArgs e)
    {
        Session["ReTest"] = "Y";
        Session["PaymentType"] = "Online";//Added by jitendra as on 02-04-2014
        //Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
    }

    protected void HypDemand_Click(object sender, EventArgs e)
    {
        Session["PaymentType"] = "Draft";//Added by jitendra as on 02-04-2014
        Response.Redirect("~/CHA/Retest_DDPayment.aspx");
    }

    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MPE1.Hide();
    }

    //*******************Added by jitendra as on 25/04/2014***********************//
    protected void grid1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // added by Jitendra as on 25-04-2014
            LinkButton lnkProcess1 = (LinkButton)e.Row.FindControl("lnkProcess");
            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnstatus");
            HiddenField hdnTransId = (HiddenField)e.Row.FindControl("hdnTransId");
            LinkButton lnkVerify = (LinkButton)e.Row.FindControl("lnkVerify");
            HiddenField hdnResponseCode = (HiddenField)e.Row.FindControl("hdnResponseCode");
            HiddenField hdnItemCode = (HiddenField)e.Row.FindControl("hdnItem");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            ViewState["Item"] = hdnItemCode.Value;
            CheckPaymentTimeSatus(hdnAppID.Value);
            if (!string.IsNullOrEmpty(hdnTransId.Value) && string.IsNullOrEmpty(hdnResponseCode.Value))// Condition added by jitendra as on 20.11.2014
            {

                lnkVerify.Visible = true;
                lnkProcess1.Visible = false;
            }
            else if (!string.IsNullOrEmpty(hdnTransId.Value) && !string.IsNullOrEmpty(hdnStatus.Value) && hdnResponseCode.Value.Trim() == "4") // Condition added by jitendra as on 20.12.2014
            {
                if (Convert.ToInt32(ViewState["VerifyCount"].ToString().Trim()) <= 1)
                {
                    lnkVerify.Visible = true;
                    lnkProcess1.Visible = false;

                }

                else
                {
                    lnkVerify.Visible = false;
                    lnkProcess1.Visible = true;
                }
            }
         
            else
            {
                lnkVerify.Visible = false;
                lnkProcess1.Visible = true;
            }
        }

        //
    }
    //***************************************************************************//

    #region//******CheckPaymentTimeSatus******ADDED BY JITENDRA AS ON 20.12.2014**************************//

    void CheckPaymentTimeSatus(string ConsID)
    {
        /// <summary>
        /// Purpose                     : This function is used to check the verification count in case of forwarded transaction to enable/disable payment link.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ReTestClient Client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.CheckPaymentTimeStatus(ConsID.ToString(), ViewState["Item"] == null ? "" : ViewState["Item"].ToString(), Session["ReTest"] == null ? "" : Session["ReTest"].ToString());
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["VerifyCount"] = ds.Tables[1].Rows[0]["VerifyCount"].ToString();
            }
            else
                ViewState["VerifyCount"] = "0";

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    #endregion//END
}

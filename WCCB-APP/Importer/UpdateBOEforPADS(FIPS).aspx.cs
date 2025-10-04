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
using System.Data.SqlClient;
using CHA;
using FSSAI_ImportLogin;
using System.Collections.Generic;

public partial class CHA_List_Payment : System.Web.UI.Page
{
    DataSet ds;
    double Total = 0;
    double TotalPayment = 00;
    int NoofSample = 0;
    string ServiceTax = "";
    string LicenseNo;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["IECODE"] != null)
        {
            LicenseNo = Session["IECODE"].ToString();
        }

        if (!IsPostBack)
        {
            if (Session["IECODE"] == null)
            {
            }
            else
            {
                BindAppForPayment();
            }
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
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.BOEUpdateFIPS("11",LicenseNo, "");
            client.Close();
            if (ds.Tables.Count > 0) 
            {
                Session["dtGrid"] = ds.Tables[1];
                GV_Payment.DataSource = ds.Tables[0];
                GV_Payment.DataBind();
                if (ds.Tables.Count > 2)
                {
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        Cost.Value = ds.Tables[2].Rows[0][0].ToString();
                        Tax.Value = ds.Tables[2].Rows[0][1].ToString();
                    }
                }
            }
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

    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int TS = 0;
        double TC = 0;
        double STX = 0;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvSampleDetails = (GridView)e.Row.FindControl("gvSampleDetails");
            HiddenField AppType = (HiddenField)e.Row.FindControl("AppType");
            HiddenField AOflag = (HiddenField)e.Row.FindControl("hdnAOflag");
            HiddenField Createdby = (HiddenField)e.Row.FindControl("hdn_by");
            HiddenField hdnSTax = (HiddenField)e.Row.FindControl("hdnSTax");
            Label lblAppNum = (Label)e.Row.FindControl("lblAppNum");
            HiddenField hdnAOflagPay1 = (HiddenField)e.Row.FindControl("hdnAOflagPay");
            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnstatus");
            HiddenField hdnTransId = (HiddenField)e.Row.FindControl("hdnTransId");
            HiddenField hdnResponseCode = (HiddenField)e.Row.FindControl("hdnResponseCode");
            HiddenField VerifyMinute = (HiddenField)e.Row.FindControl("hdnVerifyMinute");
            LinkButton lnkEnterBOE = (LinkButton)e.Row.FindControl("lnkEnterBOE");
            HiddenField hdnPADR = (HiddenField)e.Row.FindControl("hdnPADR");
            HiddenField hdnPADR_Status = (HiddenField)e.Row.FindControl("hdnPADR_Status");
            Label lblBoeBrk = (Label)e.Row.FindControl("lblBoEBrk");
            Label lblBrk = (Label)e.Row.FindControl("lblBrk");
            HiddenField hdn_Noofsmpls = (HiddenField)e.Row.FindControl("hdn_Noofsmpls");
            lnkEnterBOE.Enabled = true;
            CheckPaymentTimeSatus(lblAppNum.Text);
            DataTable dtGrid = (DataTable)Session["dtGrid"];
           IEnumerable<DataRow> row=from datable in dtGrid.AsEnumerable() where datable.Field<string>("ConsignmentID")== lblAppNum.Text.ToString() select  datable;
           if(row.Any())
           {
               dtGrid = row.CopyToDataTable();
               gvSampleDetails.DataSource = dtGrid;
               gvSampleDetails.DataBind();
           }  
        }
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField hdnAppID = (HiddenField)Row.FindControl("hdnAppID");
        HiddenField hdn_Noofsmpls = (HiddenField)Row.FindControl("hdn_Noofsmpls");
        HiddenField hdnSTax = (HiddenField)Row.FindControl("hdnSTax");
        HiddenField hdnTransId = (HiddenField)Row.FindControl("hdnTransId");
        Session["TxnRefID"] = hdnTransId.Value;
        HiddenField HdnPort = (HiddenField)Row.FindControl("HdnPort");
        Session["Port"] = HdnPort.Value;
        HiddenField hdnPADR_Status = (HiddenField)Row.FindControl("hdnPADR_Status");
        Session["PADR_Status"] = hdnPADR_Status.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["Sample"] = hdn_Noofsmpls.Value.ToString();
        Session["ReTest"] = null;
        Session["Item"] = null;
        Response.Redirect("~/Importer/UpdateBOE_PADR.aspx");
        
    }

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        BindAppForPayment();
    }

    


   

    protected void GV_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Payment.PageIndex = e.NewPageIndex;
        BindAppForPayment();
    }

    #region//******CheckPaymentTimeSatus******ADDED BY JITENDRA AS ON 20.12.2014**************************//

    void CheckPaymentTimeSatus(string ConsID)
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.CheckPaymentTimeStatus(ConsID.ToString(), Session["Item"] == null ? "" : Session["Item"].ToString(), Session["ReTest"] == null ? "" : Session["ReTest"].ToString());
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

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
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_SampleReturnProcess : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetData();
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
    protected void btnRequest_Click(object sender, EventArgs e)
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            Client.Open();
            int i = Client.UpdateSampeCollect(Session["SampleReturn"].ToString(), txtRemarks.Text.Replace("'",""));
            Client.Close();
            if (i == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Your request for second sample collecting for SampleID " + Session["SampleReturn"].ToString() + " has been sent.";
                btnRequest.Enabled = false;
                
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("SampleReturn.aspx", false);
    }

    private void GetData()
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) for return sample process which is taken in scrutiny by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 13/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.ReturnSampleProcess(Session["SampleReturn"].ToString());
            Client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblBOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lblBOEDate.Text = ds.Tables[0].Rows[0]["BOEDATE"].ToString();
                lblInspectedby.Text = ds.Tables[0].Rows[0]["INSP"].ToString();
                lblInspecteddate.Text = ds.Tables[0].Rows[0]["SAMPLECDATE"].ToString();
                lblNocDate.Text = ds.Tables[0].Rows[0]["NOCDATE"].ToString();
                lblNocRmks.Text = ds.Tables[0].Rows[0]["NOCREMARKS"].ToString();
                lblProduct.Text = ds.Tables[0].Rows[0]["PRD"].ToString();
                lblSampleID.Text = ds.Tables[0].Rows[0]["SampleID"].ToString();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
}

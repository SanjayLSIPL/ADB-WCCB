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

public partial class CUSTOMS_NOC : System.Web.UI.Page
{
    string App_ID;
    string HS;
    string BOE;
    string Item;
    static string prevPage = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CST")
        {
            Response.Redirect("~/error.htm");
        }
        App_ID = Session["App_ID"].ToString();
        HS = Session["HS"].ToString();
        BOE = Session["BOE"].ToString();
        Item = Session["Item"].ToString();

        if (!IsPostBack)
        {
            prevPage = Request.UrlReferrer.ToString();
            BindNOCForm();
        }
        
    }
  

    void BindNOCForm()
    {  
       
        /// <summary>
        /// Purpose                     : This function is used To Bind THE NOC.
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

            lbl_AOName.Text = ds.Tables[0].Rows[0]["AO"].ToString();//Session["AO_Name"].ToString();
            lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
            lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
            lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
            lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();
            lbl_SamplNos.Text = ds.Tables[1].Rows[0]["SID"].ToString();
            lbl_CurrentDT.Text = ds.Tables[0].Rows[0]["NOCDt"].ToString();
            Session["PortName"] = ds.Tables[0].Rows[0]["Port"].ToString();
            if (ds.Tables[2].Rows.Count > 0)
            {
                WithSample.Visible = true;
                WithOutSample.Visible = false;
                //lbl_LabName.Text = ds.Tables[2].Rows[0]["LabName"].ToString();
            }
            else
            {
                WithOutSample.Visible = true;
                WithSample.Visible = false;
            }
            if (ds.Tables[0].Rows[0]["Rem"].ToString() != "")
            {
                lbl_Remark.Text = ds.Tables[0].Rows[0]["Rem"].ToString();
            }


            lbl_ReportDate.Text = ds.Tables[0].Rows[0]["RepDt"].ToString();

            lblPort.Text = Session["PortName"].ToString();
            Session.Remove("PortName");
            gvDetails.DataSource = ds.Tables[3];
            gvDetails.DataBind();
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
    protected void btn_back_Click(object sender, EventArgs e)
    {
        
        Response.Redirect(prevPage);
    }
}

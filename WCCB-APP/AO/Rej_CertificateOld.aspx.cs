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


public partial class FSSAI_AO_Rej_CertificateOld : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            if (Session["USERTYPE"] == null)
                Response.Redirect("~/Default.aspx");
            BindNOCForm();
            lbl_CurrentDT.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
    }

    void BindNOCForm()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which NOC has to be generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on Aug 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
       try
        {
            client.Open();
            DataSet ds = client.BindNOCCerificate(Session["App_ID"].ToString(), Session["HS"].ToString(), Session["BOE"].ToString(), Session["Item"].ToString());
            //Session["MainDS"] = ds;
            client.Close();

            lbl_AOName.Text = Session["AO_Name"].ToString();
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
            if (ds.Tables[2].Rows.Count > 0)
            {
                WithSample.Visible = true;
                WithOutSample.Visible = false;
               
            }
            else
            {
                WithOutSample.Visible = true;
                WithSample.Visible = false;
            }
            lbl_Remark.Text = ds.Tables[0].Rows[0]["Rem"].ToString();

            lbl_ReportDate.Text = ds.Tables[0].Rows[0]["RepDt"].ToString();

            lblPort.Text = Session["port_name"].ToString();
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
            //CF.WCFProxyHandlingContracts(client);
            //CF.WCFProxyHandlingContracts(LGN);
        }
    }

    protected void btn_back_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("ListRejNOC.aspx");
    }
    protected void btnNCCToNOC_Click(object sender, EventArgs e)
    {

        Session["NCCVInotDone"] = "NCCToNOC";
        Response.Redirect("NOC.aspx");


    }
}

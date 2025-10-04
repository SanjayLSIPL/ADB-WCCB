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

public partial class Importer_NOC : System.Web.UI.Page
{
    string CID_A;
    string HS;
    string BOE;
    string Item;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        CID_A = Session["CID_A"].ToString();
        HS = Session["HS"].ToString();
        BOE = Session["BOE"].ToString();
        Item = Session["Item"].ToString();
        //Session["USERTYPE"] = "G";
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
        //lbl_CurrentDT.lbl_CurrentDT.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
    }
    /// <summary>
    /// Purpose                     : To bind the details of the application . 
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void BindNOCForm()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNOCCerificate(CID_A, HS, BOE, Item);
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
            lbl_CurrentDT.Text = ds.Tables[0].Rows[0]["NOCDt"].ToString(); ;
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
            else
            {
                lbl_Remark.Text = "Not Available.";
                //lbl_Remark.Attributes.Add("Align", "Center");
                lbl_Remark.Style.Add("align", "center");

            }

            lbl_ReportDate.Text = ds.Tables[0].Rows[0]["RepDt"].ToString();

            //lblPort.Text = Session["port_name"].ToString();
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
        if (Session["USERTYPE"].ToString() == "IMP")
        {
            Response.Redirect("../Importer/IssuedNOC.aspx");
        }
        else if (Session["USERTYPE"].ToString() == "CHA")
        {
            Response.Redirect("../CHA/MyIssuedNOC.aspx");
        }
    }
}

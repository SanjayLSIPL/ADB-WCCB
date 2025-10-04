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
using System.IO;
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class AO_ApprovedCHAFullDetails : System.Web.UI.Page
{

    DataTable dt = new DataTable();
    DataTable dtLogin = new DataTable();
    string CHALicenseNo;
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
        
       CHALicenseNo = Session["CHALicenseNo"].ToString();
        if (!IsPostBack)
        {
            if (Session["AOID"] != null)
            {
                BlockCSRF obj = new BlockCSRF();
                bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

                if (!ValidFlag)
                {
                    Session.Abandon();
                    Response.Redirect("../csrfattack.htm");
                }
                URLRandomNumber randomnumber = new URLRandomNumber();
                Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();

                BindApplication();
            }
            else
            {
                Response.Redirect("~/Default.aspx");
            }
        }
        
    }
    /// <summary>
    /// Purpose                     : To get the details of the perculler CHA .
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void BindApplication()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.CHAApplicationForApprovalRejection(CHALicenseNo, Session["Status"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblCHALicNo.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
                lblDtofIssue.Text = ds.Tables[0].Rows[0]["DateofIssue"].ToString();
                lblValUpto.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                lblLocation.Text = ds.Tables[0].Rows[0]["IssueLocation"].ToString();
                //lblCHAName.Text = ds.Tables[0].Rows[0]["CHAName"].ToString();
                lblCompName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                lblCHAAdd1.Text = ds.Tables[0].Rows[0]["CHAAddress"].ToString();

                lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                lblState.Text = ds.Tables[0].Rows[0]["State_Name"].ToString();
                lblPIN.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                lblRemark.Text = ds.Tables[0].Rows[0]["AORemark"].ToString();
                if (ds.Tables[0].Rows[0]["TelSTDoff"].ToString() != "" || ds.Tables[0].Rows[0]["TelNoOff"].ToString() != "")
                {
                    lblTeliPhone.Text = "(" + ds.Tables[0].Rows[0]["TelSTDoff"].ToString() + ")" + ds.Tables[0].Rows[0]["TelNoOff"].ToString();
                }
                else
                {
                    lblTeliPhone.Text = "-N/A-";
                }
                if ((ds.Tables[0].Rows[0]["VatNo"].ToString() == "") || (ds.Tables[0].Rows[0]["VatNo"] == DBNull.Value))
                {
                    lblVatNo.Text = "-N/A-";
                }
                else
                {
                    lblVatNo.Text = ds.Tables[0].Rows[0]["VatNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["CSTNo"].ToString() == "") || (ds.Tables[0].Rows[0]["CSTNo"] == DBNull.Value))
                {
                    lblCSTNo.Text = "-N/A-";
                }
                else
                {
                    lblCSTNo.Text = ds.Tables[0].Rows[0]["CSTNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["PANNo"].ToString() == "") || (ds.Tables[0].Rows[0]["PANNo"] == DBNull.Value))
                {
                    lblPANNo.Text = "-N/A-";
                }
                else
                {
                    lblPANNo.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["AlternatePort"].ToString() == "") || (ds.Tables[0].Rows[0]["AlternatePort"] == DBNull.Value))
                {
                    lblAlternateport.Text = "-N/A-";
                }
                else
                {
                    lblAlternateport.Text = ds.Tables[0].Rows[0]["AlternatePort"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["Upload"].ToString() == "") || (ds.Tables[0].Rows[0]["Upload"] == DBNull.Value))
                {
                    lblNotAvailable.Visible = true;
                    lnkView.Visible = false;
                }
                else
                {
                    lblNotAvailable.Visible = false;
                    lnkView.Visible = true;

                    //by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //End

                    if (File.Exists(mpath))
                    {

                        lnkView.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        lnkView.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }

                if ((ds.Tables[0].Rows[0]["ScanCopy"].ToString() == "") || (ds.Tables[0].Rows[0]["ScanCopy"] == DBNull.Value))
                {
                    lblNotAvailable1.Visible = true;
                    lnkView1.Visible = false;
                }
                else
                {
                    lblNotAvailable1.Visible = false;
                    lnkView1.Visible = true;

                    //by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //End


                    if (File.Exists(mpath))
                    {

                        lnkView1.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        lnkView1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }

                GVAuthorizedPersons.DataSource = ds.Tables[1];
                GVAuthorizedPersons.DataBind();


                dt = ds.Tables[1];
                dt.Rows.Add(lblCompName.Text, lblCHALicNo.Text, "", "", "", "");

                Session["Data"] = dt;
            }
            else
            {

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
            ds.Dispose();
            ds = null;
        }

    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("ApprovedRequests.aspx");
    }
}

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
using System.Globalization;
using FSSAI_ImportLogin;

public partial class UserControl_CHADetails : System.Web.UI.UserControl
{
    string ErrMsg = "";
    string AppID;
    /// <summary>
    /// Purpose                     : To Bind the Details of CHA.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        AppID = Session["CID_A"].ToString();
        if (!IsPostBack)
        {
            Bind_CHA_Details();
        }
    }

    private void Bind_CHA_Details()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHA(AppID, "");
            client.Close();
            if (ds.Tables.Count > 0)
            {

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //Session["ChkCHA"] = "Y";
                    lblCHACoName.Text = ds.Tables[0].Rows[0]["Comp"].ToString();
                    Session["CHACompany"] = ds.Tables[0].Rows[0]["Comp"].ToString();
                    lblIssueLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
                    lblValidFrom.Text = ds.Tables[0].Rows[0]["ValidFrom"].ToString();
                    lblValidUpto.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                    lblAdd.Text = ds.Tables[0].Rows[0]["Add"].ToString();
                    lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                    lblState.Text = ds.Tables[0].Rows[0]["State"].ToString();
                    lblPin.Text = ds.Tables[0].Rows[0]["PINCODE"].ToString();
                    lblTel.Text = ds.Tables[0].Rows[0]["Tel"].ToString();
                    lblFax.Text = ds.Tables[0].Rows[0]["Fax"].ToString();

                    if (ds.Tables[0].Rows[0]["Mobile"].ToString() == "")
                    {
                        lblMobile.Text = "Not Available";
                    }
                    else
                    {
                        lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                    }
                   

                    Session["CHAMobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();
                    lblCHAEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                    Session["CHAEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                    lblPrimary.Text = ds.Tables[0].Rows[0]["Port"].ToString();
                    lblAlter.Text = ds.Tables[0].Rows[0]["AlternatePort"].ToString();
                }
                else
                {
                    tbl_Details.Visible = false;
                    Tbl_Empty.Visible = true;
                    //Session["ChkCHA"] = "N";
                }
            }

        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
}

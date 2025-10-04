using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using IMPORTER;
using FSSAI_ImportLogin;

public partial class Importer_ImpProfile : System.Web.UI.Page
{

    string ErrMsg = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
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
            BindProfile();
        }
        
    }

    private void BindProfile()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Importer Details .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindImporterProfile(Session["IECode"].ToString());
            client.Close();
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblDGFTLicences.Text = ds.Tables[0].Rows[0][0].ToString();
                    lblValid.Text = ds.Tables[0].Rows[0][1].ToString();
                    lblIssue.Text = ds.Tables[0].Rows[0][2].ToString();
                    lblLocation.Text = ds.Tables[0].Rows[0][3].ToString();
                }
                else
                {
                    lblDGFTLicences.Text = "-N/A-";
                    lblValid.Text = "-N/A-";
                    lblIssue.Text = "-N/A-";
                    lblLocation.Text = "-N/A-";
                }

                if (ds.Tables[1].Rows.Count > 0)
                {
                    //lblImporterName.Text = ds.Tables[1].Rows[0][0].ToString();
                    lblCompanyName.Text = ds.Tables[1].Rows[0][1].ToString();
                    lblAddress.Text = ds.Tables[1].Rows[0][2].ToString();
                    lblTelephone.Text = ds.Tables[1].Rows[0][7].ToString();
                    lblCity.Text = ds.Tables[1].Rows[0][3].ToString();
                    lblState.Text = ds.Tables[1].Rows[0][4].ToString();
                    lblPin.Text = ds.Tables[1].Rows[0][5].ToString();
                    lblPanCard.Text = ds.Tables[1].Rows[0][11].ToString();
                    lblEmail.Text = ds.Tables[1].Rows[0][6].ToString();
                    lblMobile.Text = ds.Tables[1].Rows[0][8].ToString();
                    lblVat.Text = ds.Tables[1].Rows[0][9].ToString();
                    lblCST.Text = ds.Tables[1].Rows[0][10].ToString();
                    lblEstd.Text = ds.Tables[1].Rows[0][12].ToString();
                }
                else
                {
                    //lblImporterName.Text = "-N/A-";
                    lblCompanyName.Text = "-N/A-";
                    lblAddress.Text = "-N/A-";
                    lblTelephone.Text = "-N/A-";
                    lblCity.Text = "-N/A-";
                    lblState.Text = "-N/A-";
                    lblPin.Text = "-N/A-";
                    lblPanCard.Text = "-N/A-";
                    lblEmail.Text = "-N/A-";
                    lblMobile.Text = "-N/A-";
                    lblVat.Text = "-N/A-";
                    lblCST.Text = "-N/A-";
                    lblEstd.Text = "-N/A-";
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    GV_AuthPerson.Visible = true;
                    GV_AuthPerson.DataSource = ds.Tables[2];
                    GV_AuthPerson.DataBind();
                    lblAuthorized.Visible = false;
                }
                else
                {
                    GV_AuthPerson.Visible = false;
                    GV_AuthPerson.DataSource = null;
                    GV_AuthPerson.DataBind();
                    lblAuthorized.Visible = true;
                    lblAuthorized.Text = "There is no Authorized Person for this Importer";
                }

                if (ds.Tables[3].Rows.Count > 0)
                {
                    GV_ImportDetails.Visible = true;
                    GV_ImportDetails.DataSource = ds.Tables[3];
                    GV_ImportDetails.DataBind();
                    lblImporterDetails.Visible = false;
                }
                else
                {
                    GV_ImportDetails.Visible = false;
                   lblImporterDetails.Visible = true;
                    lblImporterDetails.Text = "There is no Import Details of Last 3 Years";
                }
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


    protected void BtnHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/Imp_Home.aspx");
    }

    protected void lnk_ViewApp_Click(object sender, EventArgs e)
    {
        LinkButton linkBtn = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)linkBtn.NamingContainer;
        HiddenField hdnAppId = (HiddenField)gvr.FindControl("hdnAppId");
        Session["CID_A"] = hdnAppId.Value;
        Response.Redirect("../CHA/AppView.aspx", false);

    }
}

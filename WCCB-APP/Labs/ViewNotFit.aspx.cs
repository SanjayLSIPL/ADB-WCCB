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
using Laboratory;
using FSSAI_ImportLogin;

public partial class Labs_ViewNotFit : System.Web.UI.Page
{
    string SampleID, Mode, LabID, RCDT, UserType;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        SampleID = Session["SampleID"].ToString();
        Mode = Session["Mode"].ToString();
        LabID = Session["LabID"].ToString();
        RCDT = Session["RCDT"].ToString();

        if (!IsPostBack)
        {
            lbl_SampleID.Text = SampleID;
            lbl_ModeTransportation.Text = Mode;
            BindTests();
            BindSampleDetails();
        }
    }



    void BindTests()
    {
        /// <summary>
        /// Purpose                     : This function is used to view the Sample Receipt Detail(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindTestToPerform(SampleID,null,null);
            rep_TestToPerform.DataSource = ds;
            rep_TestToPerform.DataBind();
            lbl_Products.Text = ds.Tables[0].Rows[0]["PRDCT"].ToString();
            hdnDSDate.Value = ds.Tables[1].Rows[0]["DSDT"].ToString();
            Client.Close();

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
          
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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



    void BindSampleDetails()
    {
        /// <summary>
        /// Purpose                     : To Bind the sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {

            Client.Open();
            ds = Client.BindSampleNotFitDetails(LabID, RCDT, SampleID);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_Products.Text = ds.Tables[0].Rows[0]["ITEM"].ToString();
                lblExpEndDT.Text = ds.Tables[0].Rows[0]["ENDT"].ToString();
                lblExpStDT.Text = ds.Tables[0].Rows[0]["STDT"].ToString();
                lblLabCodeNo.Text = ds.Tables[0].Rows[0]["LCNO"].ToString();
                lblPackType.Text = ds.Tables[0].Rows[0]["PCTP"].ToString();
                lblPC.Text = ds.Tables[0].Rows[0]["PC"].ToString();
                lblRemPC.Text = ds.Tables[0].Rows[0]["RMPC"].ToString();
                lblRemSC.Text = ds.Tables[0].Rows[0]["RMSC"].ToString();
                lblSamRCDT.Text = ds.Tables[0].Rows[0]["RCDT"].ToString();
                lblSamRCTM.Text = ds.Tables[0].Rows[0]["RCTM"].ToString();
                lblSC.Text = ds.Tables[0].Rows[0]["SC"].ToString();
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
           
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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

    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/ListNotFit.aspx");
    }
}

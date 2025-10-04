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

public partial class Labs_LstClar : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        if (!IsPostBack)
        { 
           BindClarificationDtls();
        }                
       
    }
    protected void gvLabClarification_RowDataBound(object sender, GridViewRowEventArgs e)
    { 
        
    }
    protected void gvLabClarification_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvLabClarification.PageIndex = e.NewPageIndex;
        BindClarificationDtls();

       
    }
    private void BindClarificationDtls()
    {
        /// <summary>
        /// Purpose                     : List of Application(s) Pending for Test Result(s)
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
            MyProperties myProp = new MyProperties();
            myProp.QType = "1";
            myProp.LabID = Session["LabID"].ToString();
            Client.Open();
            ds = Client.GetLabClarificationDtls(myProp);
            Client.Close();
            gvLabClarification.DataSource = ds;
            gvLabClarification.DataBind();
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

    protected void lnkResultUpdate_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        Label lblSampId = (Label)lnk.FindControl("lbl_SampleID");
        Session["SampleID1"] = lblSampId.Text;
        Response.Redirect("AmendTestResult.aspx", false);
    }
}

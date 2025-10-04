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
using System.Globalization;
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_InsVINotdone : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDetails();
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

     private void BindDetails()
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "4";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            Client.Open();
            DS = Client.GetAcknowledgeAppointments(myProp);
            Client.Close();
            
            if (DS.Tables[2].Rows.Count > 0)
            {
                GvVinotdone.DataSource = DS.Tables[2];
                GvVinotdone.DataBind();
            }
            else
            {
                GvVinotdone.DataSource = null;
                GvVinotdone.DataBind();
            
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
            DS.Dispose();
            DS = null;
        }

    }

    protected void Process_Click(object sender, EventArgs e)
    {
        LinkButton linkAcknowledge = (LinkButton)sender;
        Label lblConsignId = (Label)linkAcknowledge.FindControl("lblConsignId");
        Label CfsLoc = (Label)linkAcknowledge.FindControl("CfsLoc");
        Label AOReamrk = (Label)linkAcknowledge.FindControl("AO_Remark");
       
        Session["VIConsID"]=lblConsignId.Text;
        Session["VICfsLoc"]=CfsLoc.Text;

        if (AOReamrk.Text == "N/A")
        {
            Response.Redirect("SupportingDoc.aspx");
        }
        else
        {
            Response.Redirect("SupportingDocClr.aspx");
        }
       
    }
}
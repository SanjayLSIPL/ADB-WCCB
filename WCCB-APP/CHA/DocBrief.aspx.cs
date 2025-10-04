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
using IMPORTER;
using FSSAI_ImportLogin;

public partial class CHA_DocBrief : System.Web.UI.Page
{
    string IECODE = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null)
        {
            Response.Redirect("~/error.htm");
        }

        Page.MaintainScrollPositionOnPostBack = true;
        Page.Validate();
        if (Session["LicenseNo"] != null)
        {
            // IECODE = Session["IECODE"].ToString();
        }
        else
        {
            Response.Redirect("../logout.aspx");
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
            BindUploadedDocuments();

        }

    }


    ///  /// <summary>
    /// Function Name  : BindUploadedDocuments
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the number of  Document details to the gridview and Document Name and document Id to dropdownlist
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 05/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>

    private void BindUploadedDocuments()
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        try
        {
            //Session["USERID"]
            DataSet ds = client.GetDocumentDetails(Session["LicenseNo"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gridDocDtl.DataSource = ds.Tables[0];
                gridDocDtl.DataBind();
            }
            else
            {

                gridDocDtl.DataSource = null;
                gridDocDtl.DataBind();
            
            }
            if (ds.Tables[1].Rows.Count > 0)
            {

                drpDocument.DataSource = ds.Tables[1];
                drpDocument.DataTextField = "DocName";
                drpDocument.DataValueField = "DocID";
                drpDocument.DataBind();
                drpDocument.Items.Insert(0, "Select Document Type");
            
            
            }


        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref client);
            cf.WCFProxyHandlingContracts(ref lgn);


        }




    }

    protected void linkView_Click(object sender, EventArgs e)
    {
        LinkButton linkFileNo = (LinkButton)sender;
        HiddenField hdnBOE = (HiddenField)linkFileNo.FindControl("hdnDocID");
        Session["docId"] = hdnBOE.Value;
        Response.Redirect("DocumentDetails.aspx", true);


    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        Session["docId"] = drpDocument.SelectedValue;
        Response.Redirect("DocumentDetails.aspx", false);
    }

}

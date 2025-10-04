using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;
using System.Configuration;
using System.IO;
public partial class UserControl_LabClarification : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        GetLabDetails();
    }
    void GetLabDetails()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetLabClarification(CID);
            client.Close();
            gridlabClarify.DataSource = ds;
            gridlabClarify.DataBind();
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
        }
    }

    protected void gridlabClarify_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            // HiddenField hdnDocFileClar = (HiddenField)e.Row.FindControl("hdnDocFileClar");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypViewRpt");

            if (hypDoc.NavigateUrl != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hypDoc.NavigateUrl;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                if (File.Exists(myDocURL))
                {

                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
    }
}
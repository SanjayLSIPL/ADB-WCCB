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


public partial class UserControl_RejRecommClarification : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDetails();
        }
    }

   public void  BindDetails()
    {
       
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindClarificationDetails(Session["App_ID"].ToString(), Session["ItemCdRej"].ToString());
            client.Close();
            grd_Clarification.DataSource = ds;
            grd_Clarification.DataBind();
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

   protected void grd_Clarification_RowDataBound(object sender, GridViewRowEventArgs e)
   {
       if (e.Row.RowType == DataControlRowType.DataRow)
       {
           HyperLink hypDoc = (HyperLink)e.Row.FindControl("hlnk_prddocview");
           if (hypDoc.NavigateUrl == "")
           {
               hypDoc.NavigateUrl = "";
               hypDoc.Text = "N/A";
           }
           else
           {
               hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
           }



       }

   }
}
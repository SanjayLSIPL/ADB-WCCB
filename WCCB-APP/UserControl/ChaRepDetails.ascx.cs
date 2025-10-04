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
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.IO;

public partial class UserControl_ChaRepDetails : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetCHAREP();
        }
    }
    void GetCHAREP()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetCHA_REP(CID);
            client.Close();
            grd_ChaRep.DataSource = ds;
            grd_ChaRep.DataBind();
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


    //protected void btnView_Click(object sender, EventArgs e)
    //{
    //    //hypDoc.ToolTip = "Clicke here to view the uploaded file";
    //    //hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;
    //}
    protected void grd_ChaRep_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnhdn_ID = (HiddenField)e.Row.FindControl("hdn_ID");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
            if (hdnhdn_ID.Value != "")
            {
                hypDoc.ToolTip = "Click here to view the document.";
              

                
               string URL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnhdn_ID.Value;

               string Exten = Path.GetExtension(URL);
               if (Exten.ToLower() == ".gif" || Exten.ToLower() == ".png" || Exten.ToLower() == ".jpg" || Exten.ToLower() == ".jpeg" || Exten.ToLower() == ".pdf" || Exten.ToLower() == ".bmp")
               {
                   hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnhdn_ID.Value;
               }

               else
               {
                   hypDoc.Attributes.Add("onClick", "alert('Document has been Moved.');");
               }
                //hypDoc.NavigateUrl = "../writereaddata/" + hdnhdn_ID.Value;
                //End
                
            }
        }
    }
}

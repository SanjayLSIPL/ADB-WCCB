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
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Net;

public partial class UserControl_ConsignmentDocs : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ConsignmentDocs();
        }
    }
    void ConsignmentDocs()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            string CID = Session["CID_A"].ToString();
            client.Open();
            DataSet ds = client.GetConsignmentDocs(CID);
            client.Close();
            grd_Docs.DataSource = ds;
            grd_Docs.DataBind();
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
    protected void grd_Docs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbl_URL = (Label)e.Row.FindControl("lbl_URL");
            if (lbl_URL.Text == "Y")
            {
                lbl_URL.Text = "Common Document";
            }
            else if (lbl_URL.Text == "")
            {
                lbl_URL.Text = "Mandatory Document";
            }
            else
            {
                lbl_URL.Text = "Consignment Specific Document";
            }

            //HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdn_DocName");
            //LinkButton hypDoc = (LinkButton)e.Row.FindControl("lnk_DOCURL");



            //if (hdnDocFile.Value != "")
            //{

            //    //by vaseem on 23-12-2013
            //    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                
            //}
        }
    }

    protected void lnk_DOCURL_Click(object sender, EventArgs e)
    {
        LinkButton lnk_DOCURL = (LinkButton)sender;
        HiddenField hdnDocFile = (HiddenField)lnk_DOCURL.FindControl("hdn_DocName");
        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }

    }

    void ViewDocument(string FileNamewithextension)
    {

        WebClient client = new WebClient();
        string path = FileNamewithextension;

        WebClient req = new WebClient();
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;
        response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileNamewithextension + "\"");
        byte[] data = req.DownloadData(path);
        response.BinaryWrite(data);
        response.End();
    }
}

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

public partial class UserControl_ConsignmentDocLab : System.Web.UI.UserControl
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
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetConsignmentDocsForLab(CID);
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

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdn_DocName");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_DOCURL");
            //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
            //hypDoc.Attributes.Add("href", "javascript:void(0);");
            //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
            //hypDoc.NavigateUrl = myDocURL;

	    if (hdnDocFile.Value != "")
            {

                //By vaseem on 26-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + fileName;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;

                if (myDocURL !="")
                {

                    hypDoc.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

            HiddenField hdn_VL = (HiddenField)e.Row.FindControl("hdn_VL");
            CheckBox chk = (CheckBox)e.Row.FindControl("chk_DocID");
            if (hdn_VL.Value.ToString() == "Y")
            {
                chk.Checked = true;
            }
            else
            {
                chk.Checked = false;
            }

        }
    }
    protected void chk_DocID_OnCheckedChanged(object sender, EventArgs e)
    { 
        CheckBox chk = (CheckBox)sender;
        GridViewRow Grow = (GridViewRow)chk.NamingContainer;
        HiddenField hdnCID = (HiddenField)Grow.FindControl("hdn_CID");
        HiddenField hdnDocID = (HiddenField)Grow.FindControl("hdn_DocID");
        string ConID = hdnCID.Value.ToString();
        if (chk.Checked == true)
        {
            FWDLabCheck(ConID, hdnDocID.Value, 'T');
        }
        else
        {
            FWDLabCheck(ConID, hdnDocID.Value, 'N');
        }  
    }

    void FWDLabCheck(string ConID, string DocID, char Flag)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        client.Open();
        int a = client.VisibleToLab_YN(ConID, DocID, Flag);
        client.Close();

    }
}

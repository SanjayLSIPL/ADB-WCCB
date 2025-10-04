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
public partial class UserControl_LabDeatial : System.Web.UI.UserControl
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
            DataSet ds = client.GetLabDetails(CID);
            client.Close();
            GV_Result.DataSource = ds;
            GV_Result.DataBind();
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

    protected void LinkViewParam_Click(object sender, EventArgs e)
    {
        LinkButton lnkViewParam = (LinkButton)sender;
        Label SampId = (Label)lnkViewParam.FindControl("lblSampId");
        LinkButton linkParam = (LinkButton)lnkViewParam.FindControl("LinkViewParam");
        Session["SampIDforViewParam"] = SampId.Text;
        Response.Redirect("~/AO/ParameterList.aspx", false);
       
    }

    protected void GV_Result_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_Report");
            LinkButton LinkViewParam = (LinkButton)e.Row.FindControl("LinkViewParam");//******Added by jitendra as 16.05.2016

            if (hdnDocFile.Value != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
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
            else
                LinkViewParam.Enabled = false;//******Added by jitendra as 16.05.2016

        }
    }
}
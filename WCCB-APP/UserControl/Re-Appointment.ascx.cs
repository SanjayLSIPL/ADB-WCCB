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
using FSSAI_Support;

public partial class UserControl_Re_Appointment : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ConsignmentDetails();
        }
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "click", "ReAppointment();", true);
    }


    public void ConsignmentDetails()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHAConsignment(CID);
            client.Close();

          
            if (ds.Tables.Count > 1)
            {

                GvResign.DataSource = ds.Tables[1];
                GvResign.DataBind();
                if (ds.Tables[1].Rows.Count > 0)
                {
                    BtnUpdate.Visible = true;
                }
                else
                {
                    BtnUpdate.Visible = false;

                }
            }
        


            //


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
            ds.Dispose();
            ds = null;
        }

    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
          //  ds = client.Re_Assign(CID);
            client.Close();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", "alert('Re-Appointment Update successfully');", true);
            ConsignmentDetails();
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
            ds.Dispose();
            ds = null;
        }
    }

    protected void BtnReassign_Click(object sender, EventArgs e)
    {
        LinkButton Reappoment = (LinkButton)sender;
        HiddenField Lblcfslocation = (HiddenField)Reappoment.FindControl("hdcfsLocation");
        string CID = Session["CID_A"].ToString();

        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Re_Assign(CID, Lblcfslocation.Value);
            client.Close();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", "alert('Re-Appointment Update successfully');", true);
            ConsignmentDetails();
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
            ds.Dispose();
            ds = null;
        }
        
    }
    protected void GvResign_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           
            Label LblApprovalReq = (Label)e.Row.FindControl("LblApprovalReq");
            LinkButton BtnReassign = (LinkButton)e.Row.FindControl("BtnReassign");
            if (LblApprovalReq.Text == "N/A")
            {
                BtnReassign.Visible = false;
            }
            else
            {
                BtnReassign.Visible = true;
            }
        }
    }
}
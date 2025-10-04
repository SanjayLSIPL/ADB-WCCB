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
public partial class UserControl_DuplicateBOE : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            BindDuplicateBOE();
        }
       
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "click", "DuplicateBOE();", true);
    }
    void BindDuplicateBOE()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds=client.BindDuplicateBoe(CID);
            client.Close();
            if(ds.Tables.Count>0)
            {
                lbl_CID.Text = ds.Tables[0].Rows[0]["ConsignmentID"].ToString();
                lbl_BoeD.Text = ds.Tables[0].Rows[0]["BillofEntryDate"].ToString();
                lbl_IGM.Text = ds.Tables[0].Rows[0]["IGMNumber"].ToString();
                lbl_IsDead.Text = ds.Tables[0].Rows[0]["IsDead"].ToString();
                lbl_PortE.Text = ds.Tables[0].Rows[0]["PortofEntry"].ToString();
                lbl_Boe.Text = ds.Tables[0].Rows[0]["BillofEntry"].ToString();
            }
        }
        catch(Exception Ex)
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
    
}
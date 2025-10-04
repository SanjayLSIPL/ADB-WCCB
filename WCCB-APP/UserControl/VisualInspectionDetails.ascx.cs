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
public partial class UserControl_VisualInspectionDetails : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindVisualInspection();
        }
    }
    void BindVisualInspection()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            string CID = Session["CID_A"].ToString();
            client.Open();
            DataSet ds = client.BindVisualInsPection(CID);
            client.Close();
            lbl_Damage.Text = ds.Tables[0].Rows[0]["DAM"].ToString();
            lbl_FinalRemask.Text = ds.Tables[0].Rows[0]["REMF"].ToString();
            lbl_InspectedAt.Text = ds.Tables[0].Rows[0]["TM"].ToString();
            lbl_InspectedOn.Text = ds.Tables[0].Rows[0]["INSDT"].ToString();
            lbl_Inspector.Text = ds.Tables[0].Rows[0]["INSP"].ToString();
            lbl_Label.Text = ds.Tables[0].Rows[0]["LBL"].ToString();
            lbl_PackingCond.Text = ds.Tables[0].Rows[0]["PCKC"].ToString();
            lbl_PackType.Text = ds.Tables[0].Rows[0]["PCK"].ToString();
            lbl_PhyCond.Text = ds.Tables[0].Rows[0]["PHY"].ToString();
            lbl_RemDamage.Text = ds.Tables[0].Rows[0]["REMDAM"].ToString();
            lbl_RemLabel.Text = ds.Tables[0].Rows[0]["REMLBL"].ToString();
            lbl_RemPhy.Text = ds.Tables[0].Rows[0]["REMPHY"].ToString();
            lbl_RemSpcl.Text = ds.Tables[0].Rows[0]["REMSPCL"].ToString();
            lbl_SpecialCond.Text = ds.Tables[0].Rows[0]["SPCL"].ToString();
            lbl_VIUpdatedon.Text = ds.Tables[0].Rows[0]["UPDT"].ToString();
            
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
}

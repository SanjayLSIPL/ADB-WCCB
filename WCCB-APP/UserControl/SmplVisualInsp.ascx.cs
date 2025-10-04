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
public partial class UserControl_SmplVisualInsp : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetDetails();
        }
    }
    void GetDetails()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.GetSamplingDetails(CID);
            client.Close();
            lbl_Damages.Text = ds.Tables[0].Rows[0]["DMG"].ToString();
            lbl_IndDT.Text = ds.Tables[0].Rows[0]["DT"].ToString();
            lbl_InsName.Text = ds.Tables[0].Rows[0]["INS"].ToString();
            lbl_Labelling.Text = ds.Tables[0].Rows[0]["LBL"].ToString();
            lbl_PckCond.Text = ds.Tables[0].Rows[0]["PCK"].ToString();
            lbl_PckType.Text = ds.Tables[0].Rows[0]["PCKT"].ToString();
            lbl_RemDmgs.Text = ds.Tables[0].Rows[0]["REMDMG"].ToString();
            lbl_RemLabel.Text = ds.Tables[0].Rows[0]["LBLREM"].ToString();
            lbl_RemSPCL.Text = ds.Tables[0].Rows[0]["SPLREM"].ToString();
            lbl_SpclCond.Text = ds.Tables[0].Rows[0]["SPCL"].ToString();

            lblContnrNo.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
            lblContnrNoRmrk.Text = ds.Tables[0].Rows[0]["ContNoRmrk"].ToString();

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
}

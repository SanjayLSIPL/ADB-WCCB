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

public partial class UserControl_ConsignmentDetails : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ConsignmentDetails();
        }
    }
    void ConsignmentDetails()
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
            lbl_Boe.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            Session["BOE"]= ds.Tables[0].Rows[0]["BOE"].ToString();
            lbl_BoeD.Text = ds.Tables[0].Rows[0]["BOED"].ToString();
            lbl_CID.Text = ds.Tables[0].Rows[0]["CID"].ToString();
            lbl_ConsD.Text = ds.Tables[0].Rows[0]["DESCR"].ToString();
            lbl_IGM.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
            lbl_ImpIE.Text = ds.Tables[0].Rows[0]["IECODE"].ToString();
            lbl_ImpName.Text = ds.Tables[0].Rows[0]["IMP"].ToString();
            lbl_ImpPur.Text = ds.Tables[0].Rows[0]["PUR"].ToString();
            lbl_ModeE.Text = ds.Tables[0].Rows[0]["MODE"].ToString();
            lbl_PortE.Text = ds.Tables[0].Rows[0]["PORT"].ToString();
            lbl_TransitC.Text = ds.Tables[0].Rows[0]["TRSCNT"].ToString();
            lbl_SourceC.Text = ds.Tables[0].Rows[0]["CNT"].ToString();
            lblIGMDATE.Text = ds.Tables[0].Rows[0]["IGMDATE"].ToString();

            lblPrpseReImport.Text = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
            lblRsionReImport.Text = ds.Tables[0].Rows[0]["ReImpReason"].ToString();

            string AppType = ds.Tables[0].Rows[0]["AppType"].ToString();

            //Added By vaseem Ahamad On 01-01-2014
            if (Convert.ToString(ds.Tables[0].Rows[0]["IsKachaBOE"]) == "Y")
            {
                lblKachaBI.Text = "Kacha Bill Of Entry";
            }
            //End

            //Added By Vishwa For Without BOE

            if (Convert.ToString(ds.Tables[0].Rows[0]["IsWithoutBOE"]) == "Y")
            {
                lblWithoutBOE.Text = "Bulk Import (Without Bill Of Entry)";
                
            }
            //End

            if (AppType == "R")
            {
                lblAppType.Text = "Re-Import";
                TR_ReImport.Visible = true;
            }
            else if (AppType == "G")
            {
                lblAppType.Text = "General Import";
            }
            else if (AppType == "P")
            {
                lblAppType.Text = "Partial Import";
            }
            else if (AppType == "B")
            {
                lblAppType.Text = "Bulk Import";
            }

            //Added by jitendra as on 05.06.2014
            Session["IGMNo"] = ds.Tables[0].Rows[0]["IGM"].ToString();
            Session["PortID"] = ds.Tables[0].Rows[0]["PortID"].ToString();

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
}

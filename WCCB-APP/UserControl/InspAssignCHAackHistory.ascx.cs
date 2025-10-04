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
using CHA;

public partial class UserControl_InspAssignCHAackHistory : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetInpAssignCHA_AckDetails();
        }

    }


    void GetInpAssignCHA_AckDetails()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.ConsignmentID = Session["CID_A"].ToString(); ;
            myProp.QType = "11";
            myProp.AOID = string.Empty;
            //Session["AOID"].ToString();
            myProp.CfsLocation = string.Empty;
            client.Open();
            //DataSet ds = client.BindAppListForAppointinInspOfficer(Session["AOID"].ToString(), consignmentID, SourceC, FromDate, Todate);
            ds = client.GetAppointmentRequests(myProp);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                grdGetInpAssCHA_AckDEtails.DataSource = ds.Tables[0];
                grdGetInpAssCHA_AckDEtails.DataBind();

            }
            else
            { grdGetInpAssCHA_AckDEtails.DataBind(); }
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
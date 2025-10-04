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
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class UserControl_SampDtlCFSLocWise : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindSampleDtls();
        }

    }

    private void BindSampleDtls()
    {
        string CID = Session["CID_A"].ToString();
        //FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        InspectionOfficerClient Client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            //FSSAIProperty MyProp = new FSSAIProperty();
            CompositeDataTypes1 MyProp = new CompositeDataTypes1();
            MyProp.QType = "1";
            MyProp.ConsignmentID = Session["CID_A"].ToString();
            MyProp.CfsLocation = Session["VICFSLoc"].ToString();
            Client.Open();
            DataSet ds = Client.GetSampDtlsCFSLocWise(MyProp);
            Client.Close();
            gvSampleDetails.DataSource = ds;
            gvSampleDetails.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    
    }
}

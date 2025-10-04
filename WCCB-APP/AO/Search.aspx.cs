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

public partial class AO_Search : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }

    }
    void Clear()
    {
        txt_BOE.Text = "";
        //txt_BOED.Text = "";
        txt_CHALicense.Text = "";
        txt_CHAName.Text = "";
        txt_ConID.Text = "";
        txt_Country.Text = "";
        txt_DD.Text = "";
        txt_HS.Text = "";
        txt_IEC.Text = "";
        txt_IGM.Text = "";
        txt_IMPName.Text = "";
        txt_Inspector.Text = "";
        txt_Lab.Text = "";
        txt_NOCSTT.Text = "";
        txt_SampleID.Text = "";
       
    }
    void SearchEngin()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty MyProp = new FSSAIProperty();
            MyProp.ConsignmentID = txt_ConID.Text.Replace("'", "");
            MyProp.IECode = txt_IEC.Text.Replace("'", "");
            MyProp.Importer = txt_IMPName.Text.Replace("'", "");
            MyProp.BOE = txt_BOE.Text.Replace("'", "");
            MyProp.BOED = null;//txt_BOED.Text.Replace("'", "");
            MyProp.CHACompany = txt_CHAName.Text.Replace("'", "");
            MyProp.CHALicNo = txt_CHALicense.Text.Replace("'", "");
            MyProp.Country = txt_Country.Text.Replace("'", "");
            MyProp.HSCode1 = txt_HS.Text.Replace("'", "");
            MyProp.DDNumber = txt_DD.Text.Replace("'", "");
            MyProp.IGM = txt_IGM.Text.Replace("'", "");
            MyProp.Inspector = txt_Inspector.Text.Replace("'", "");
            MyProp.LabName = txt_Lab.Text.Replace("'", "");
            MyProp.NOCStatus = txt_NOCSTT.Text.Replace("'", "");
            MyProp.ScrutinyStatus = null;//txt_Scrutiny.Text.Replace("'", "");
            MyProp.ScrutinyDate = null;// txt_ScrDate.Text.Replace("'", "");
            MyProp.AOID = Session["AOID"].ToString();
            client.Open();
            DataSet ds = client.SearchEngin(MyProp);
            client.Close();
            grd_Search.DataSource = ds;
            grd_Search.DataBind();
          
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
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        SearchEngin();
    }
    protected void btn_Reset_Click(object sender, EventArgs e)
    {
        Clear();
    }
}

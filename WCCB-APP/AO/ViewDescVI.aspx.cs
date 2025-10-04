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
using InspectionOfficer;

public partial class AO_ViewDescVI : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }

        if (!IsPostBack)
        {
            ViewDescripencyDetail();
        }
        else
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
        }
    }

    void ViewDescripencyDetail()
    {
        /// <summary>
        /// Purpose                     : To View the Descripency Detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ViewDescVI.aspx
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {           
            CompositeDataTypes1 objProp = new CompositeDataTypes1();
            objProp.PortId = Session["PortID"].ToString();
            objProp.ConsignmentID = Session["CID_A"].ToString();//line added by manzoor on 30/09/2014

            client.Open();
            DataSet ds = client.ViewDescripencyDetail(objProp);
            client.Close();     
            
            lbl_DiscDetail.Text = ds.Tables[0].Rows[0]["RemDisc"].ToString();
            lbl_SpCondtn.Text = ds.Tables[0].Rows[0]["SpecialCondition"].ToString();
            lbl_Damages.Text = ds.Tables[0].Rows[0]["Damage"].ToString();
            lbl_PhysCond.Text = ds.Tables[0].Rows[0]["PhysicalItemFound"].ToString();
            lbl_PackingType.Text = ds.Tables[0].Rows[0]["PackagingType"].ToString();
            lbl_PackCondtn.Text = ds.Tables[0].Rows[0]["PackagingConditions"].ToString();
            lbl_SampColDate.Text = ds.Tables[0].Rows[0]["SampleCollectionDate"].ToString();           
                  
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

using System;
using System.Data;
using Laboratory;
using FSSAI_ImportLogin;
public partial class AO_ParameterList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            if (!IsPostBack)
            {
                GetParameters();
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

    void GetParameters()
    {
        /// <summary>
        /// Purpose                     : To get the parameter(s) list detail. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            string sampleId = null;
            if (Session["SampIDforViewParam"] != null)
            {
                 sampleId = Session["SampIDforViewParam"].ToString();
            }            
            Client.Open();
            DataSet Ds = Client.GetTestedPara_Old(sampleId);
            Client.Close();
            if ( Ds.Tables[0].Rows.Count > 0)
            {
                GV_LabPARA.DataSource = Ds.Tables[0];
                GV_LabPARA.DataBind();               
               
            }
           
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

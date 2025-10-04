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
using Laboratory;
using FSSAI_ImportLogin;

public partial class Labs_ListNotFit : System.Web.UI.Page
{
    
    string LabID;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        LabID = Session["LabID"].ToString();
        if (!IsPostBack)
        {
            BindSampleForSumissionToLab();
        }
        
    }



    void BindSampleForSumissionToLab()
    {
        /// <summary>
        /// Purpose                     : To Bind The List of Sample(s) Not Fit For Analysis 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindSampleNotFit(LabID);
            client.Close();

            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;           
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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



    protected void LnkProcess_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Process the application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkprocess = (LinkButton)sender;
            HiddenField hidSamID = (HiddenField)lnkprocess.FindControl("hidSamID");
            HiddenField hidRCDDT = (HiddenField)lnkprocess.FindControl("hidRCDDT");
            HiddenField hidMode = (HiddenField)lnkprocess.FindControl("hidMode");
            Session["SampleID"] = hidSamID.Value;
            Session["RCDT"] = hidRCDDT.Value;
            Session["Mode"] = hidMode.Value;
            Response.Redirect("ViewNotFit.aspx");
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;         
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
   
    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Sample.PageIndex = e.NewPageIndex;
        BindSampleForSumissionToLab();
      
    }

}

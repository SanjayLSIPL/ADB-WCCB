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
using CHA;
using System.Text;
using System.Globalization;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;

public partial class AO_AppView : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
 
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null  || Session["USERTYPE"].ToString() != "BHQ")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        { 
            GetNOC();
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

    void GetNOC()
    {
        /// <summary>
        /// Purpose : To get the noc details of the application(s)
        /// Page Name : AO\AppView.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetNOCDetails(CID);
            client.Close();
            if (ds.Tables[2].Rows.Count > 0)
                tdPNOC.Visible = true;
            else
                tdPNOC.Visible = false;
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

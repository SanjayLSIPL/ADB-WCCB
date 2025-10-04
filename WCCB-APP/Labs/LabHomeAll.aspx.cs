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
using System.Data.SqlClient;
using FSSAI_ImportLogin;

public partial class Labs_LabHomeAll : System.Web.UI.Page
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

        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            LabID = Session["LabID"].ToString();

            if (!IsPostBack)
            {
                BindSampleSentForPayment();
            }

        }
        

    }



    void BindSampleSentForPayment()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) Sent For Payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {

            Client.Open();
            ds = Client.BindSampleSentForPayement(LabID);
            Client.Close();
            grid1.DataSource = ds;
            grid1.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    protected void grid1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grid1_RowDataBound to set the hyperlink.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hyplnk = (HyperLink)e.Row.FindControl("hyp_ViewApp");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            hyplnk.Attributes.Add("href", "ViewPayApplication.aspx");
            Session["AppIDLab"] = hdnAppID.Value;
        }
    }

}

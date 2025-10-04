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
using ReTest;
using FSSAI_ImportLogin;


public partial class Labs_ReTest_TestResult : System.Web.UI.Page
{
    bool flag = false;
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
            BindPendingResult();

        }
    }



    void BindPendingResult()
    {
        /// <summary>
        /// Purpose                     : List of Application(s) Pending for Re-Test Results.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindPendingResults(LabID);
            gv_Appication.DataSource = ds;
            gv_Appication.DataBind();
            Client.Close();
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

    protected void lnk_ResultUpdate_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To process the application for update.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        try
        {
            LinkButton lnk = (LinkButton)sender;
            Label lbl = (Label)lnk.FindControl("lbl_SampleID");
            HiddenField hdnHS = (HiddenField)lnk.FindControl("hdnHS");
            Session["SampleID1"] = lbl.Text;
            Session["HSCODE"] = hdnHS.Value;
            Response.Redirect("~/Labs/Retest_ResultUpdate.aspx");
        }
        catch
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert(' Error Occured while update the results.')", true);
        }
    }
    protected void gv_Appication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : Use to indicate for sample panding from last 10 days.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hid = (HiddenField)e.Row.FindControl("hid_Diff");
            Image img = (Image)e.Row.FindControl("AlertRed");
            if (int.Parse(hid.Value) > 10)
            {
                img.Visible = true;
                flag = true;
            }
            else
            {
                img.Visible = false;

            }

            if (flag == true)
            {
                R_Indicater.Visible = true;

            }
            else
            {

            }
        }
    }



}

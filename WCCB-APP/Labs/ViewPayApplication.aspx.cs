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

public partial class Labs_ViewPayApplication : System.Web.UI.Page
{
    string AppID, LabID;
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
        AppID = Session["AppIDLab"].ToString();
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                BindApplicationDetails();
            }

        }
    }




    void BindApplicationDetails()
    {
        /// <summary>
        /// Purpose                     : Payment Application Detail(s).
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
            ds = Client.BindApplicationdetails(LabID, AppID);
            grd_ApplicationDetails.DataSource = ds;
            grd_ApplicationDetails.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_Amount.Text = ds.Tables[0].Rows[0]["TP"].ToString();
                lbl_AOName.Text = ds.Tables[0].Rows[0]["AO"].ToString();
                lbl_AppID.Text = ds.Tables[0].Rows[0]["APPID"].ToString();
                lbl_NoSmpl.Text = ds.Tables[0].Rows[0]["NOS"].ToString();
            }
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
    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/LabHomeAll.aspx");
    }


    protected void grd_ApplicationDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To change the style for the result lable in gridview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbl_Result = (Label)e.Row.FindControl("lbl_Result");
            if (lbl_Result.Text == "Pass")
            {
                lbl_Result.ForeColor = System.Drawing.Color.Green;
            }
            else if (lbl_Result.Text == "Fail")
            {
                lbl_Result.ForeColor = System.Drawing.Color.Red;
            }


        }
    }


}

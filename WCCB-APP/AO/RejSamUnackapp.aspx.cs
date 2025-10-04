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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Globalization;
public partial class AO_RejSamUnackapp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        BindAppointments();
    }
    private void BindAppointments()
    {
        /// <summary>
        /// Purpose                     : To bind the details of unacknowledged appointment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
          
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "1";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.BindAfter11AMACK(Session["AOID"].ToString());
            Client.Close();
           
            gridNotVisitedAppnt.DataSource = ds.Tables[3];
            ViewState["Product"] = ds.Tables[1];
            gridNotVisitedAppnt.DataBind();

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

    protected void gridNotVisitedAppnt_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridNotVisitedAppnt.PageIndex = e.NewPageIndex;
        BindAppointments();
        
    }

    protected void gridNotVisitedAppnt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           GridView gvProduct = (GridView)e.Row.FindControl("gridProduct");
           Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            HiddenField lblInspector = (HiddenField)e.Row.FindControl("hdnInspOfficerID");
            HiddenField hdndate = (HiddenField)e.Row.FindControl("hdndate");
            DataTable Dtproduct = (DataTable)ViewState["Product"];
            DataTable dt = new DataTable();
            

            DataTable newdt = new DataTable();
            DataRow[] dtfoundrows = Dtproduct.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  AND InspectionOfficer='" + lblInspector.Value + "'  AND AppointmentDateTime='" + hdndate.Value + "'  ");

            DataColumn Product = new DataColumn("Product");
            newdt.Columns.Add(Product);
         for (int i = 0; i < dtfoundrows.Length; i++)
            {
                newdt.Rows.Add(dtfoundrows[i]["Product"].ToString());
            }

            gvProduct.DataSource = newdt;
            gvProduct.DataBind();


        }
    }
}
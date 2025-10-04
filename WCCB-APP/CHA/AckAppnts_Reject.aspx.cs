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
using System.Globalization;
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_AckAppnts_Reject : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            BindAcknowledgeAppointments();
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

    private void BindAcknowledgeAppointments()
    {
        /// <summary>
        /// Purpose                     :  This function is used to get the Acknowledge Appointments viewed by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "6";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            Client.Open();
            DS = Client.GetAcknowledgeAppointments(myProp);
            Client.Close();
            Session["ImpDtlforCHA"] = DS.Tables[1];
            Session["PrdDetails"] = DS.Tables[2];
            if (DS.Tables[0].Rows.Count > 0)
            {
                gridAcknowledgeAppointmnt.DataSource = DS.Tables[0];
                gridAcknowledgeAppointmnt.DataBind();
            }
            else
            {
                gridAcknowledgeAppointmnt.DataSource = null;
                gridAcknowledgeAppointmnt.DataBind();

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
            DS.Dispose();
            DS = null;
        }

    }

    protected void gridAcknowledgeAppointmnt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvImpoter = (GridView)e.Row.FindControl("gridImp");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsignId");
            HiddenField hdnCFS = (HiddenField)e.Row.FindControl("hdnCFS");
            HiddenField hdnApptDt = (HiddenField)e.Row.FindControl("hdnApptDt");
            HiddenField hdnInsp = (HiddenField)e.Row.FindControl("hdnInsp");
            DataTable ImpDtls = (DataTable)Session["ImpDtlforCHA"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = ImpDtls.Select("ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + hdnCFS.Value + "' AND ApptDate='" + hdnApptDt.Value + "'AND Inspector='" + hdnInsp.Value + "'  ");
          //  DataRow[] foundrows = ImpDtls.Select("ConsignmentID = '" + lblConsignId.Text+"'");
            DataColumn dcImpName = new DataColumn("ComapnyName");
            dt.Columns.Add(dcImpName);

            DataColumn dcIECode = new DataColumn("IECODE");
            dt.Columns.Add(dcIECode);
           for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ComapnyName"].ToString(), foundrows[i]["IECODE"].ToString());
            }

            gvImpoter.DataSource = dt;
            gvImpoter.DataBind();

            //*************BIND PRODUCT DETAILS*********************************//
            GridView gvPrd = (GridView)e.Row.FindControl("gvPrd");
            DataTable PrdDtls = (DataTable) Session["PrdDetails"];
            DataTable Prddt = new DataTable();
            DataRow[] foundrows1 = PrdDtls.Select("ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + hdnCFS.Value + "' AND ApptDate='" + hdnApptDt.Value + "'AND Inspector='" + hdnInsp.Value + "'  ");
            //DataRow[] foundrows1 = PrdDtls.Select("ConsignmentID = '" + lblConsignId.Text+"'");
            DataColumn dcPrd = new DataColumn("Prd");
            Prddt.Columns.Add(dcPrd);

            DataColumn dcHSCode = new DataColumn("HS");
            Prddt.Columns.Add(dcHSCode);

            DataColumn dcCFSLocation = new DataColumn("CFSLocation");
            Prddt.Columns.Add(dcCFSLocation);

            DataColumn dcAppointmentDt = new DataColumn("AppointmentDt");
            Prddt.Columns.Add(dcAppointmentDt);

           for (int i = 0; i < foundrows1.Length; i++)
            {
                Prddt.Rows.Add(foundrows1[i]["Prd"].ToString(), foundrows1[i]["HS"].ToString(), foundrows1[i]["CFSLocation"].ToString(), foundrows1[i]["AppointmentDt"].ToString());
            }

            gvPrd.DataSource = Prddt;
            gvPrd.DataBind();


        }

    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField hdnAppID = (HiddenField)Row.FindControl("hdnAppID");
        HiddenField hdnCFS = (HiddenField)Row.FindControl("hdnCFS");
        HiddenField hdnApptDt = (HiddenField)Row.FindControl("hdnApptDt");
        HiddenField hdnInsp = (HiddenField)Row.FindControl("hdnInsp");
        Session["CID"] = hdnAppID.Value;
        Session["CFS"] = hdnCFS.Value;
        Session["ApptDt"] = hdnApptDt.Value;
        Session["hdnInsp"] = hdnInsp.Value;
        Response.Redirect("Process_AckAppnts_Reject.aspx");
        
    }
    protected void gridAcknowledgeAppointmnt_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridAcknowledgeAppointmnt.PageIndex = e.NewPageIndex;
        BindAcknowledgeAppointments();
    }
  }

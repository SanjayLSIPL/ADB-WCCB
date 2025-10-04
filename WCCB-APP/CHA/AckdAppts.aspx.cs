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
using FSSAI_ImportLogin;

public partial class CHA_AckdAppts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindAcknoledgedAppntmentDtls();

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

    private void BindAcknoledgedAppntmentDtls()
    {
        /// <summary>
        /// Purpose                     : This function is used to view the all acknowledged appointment by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "3";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            Client.Open();
            //dt = Client.GetAcknowledgeAppointments(myProp);
            ds = Client.GetAcknowledgedAppointments(myProp);
            Client.Close();
            Session["AppntmntDetails"] = ds.Tables[1];
            if (ds.Tables.Count > 0)
            {
                gridAckdAppointment.DataSource = ds.Tables[0];
                gridAckdAppointment.DataBind();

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
            ds.Dispose();
            ds = null;


        }



    }
    protected void gridAckdAppointment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvAppointment = (GridView)e.Row.FindControl("gridAppointmntDtls");
            //HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsignId");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");

            DataTable AppntDetails = (DataTable)Session["AppntmntDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  ");

            DataColumn dcImporter = new DataColumn("IMP");
            dt.Columns.Add(dcImporter);

            //DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            //dt.Columns.Add(dcCfsLoc);

            DataColumn dcAppntDt = new DataColumn("AppointmentDt");
            dt.Columns.Add(dcAppntDt);

            DataColumn dcAppntTime = new DataColumn("AppointmentTime");
            dt.Columns.Add(dcAppntTime);




            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["AppointmentDt"].ToString(), foundrows[i]["AppointmentTime"].ToString());
            }

            gvAppointment.DataSource = dt;
            gvAppointment.DataBind();

        }
    }
    protected void gridAckdAppointment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridAckdAppointment.PageIndex = e.NewPageIndex;
        BindAcknoledgedAppntmentDtls();
    }
    protected void linkAppntHistory_Click(object sender, EventArgs e)
    {
        LinkButton linkAppointment = (LinkButton)sender;
        Label lblConsignmentId = (Label)linkAppointment.FindControl("lblConsignId");
        Label lblCFSLoc = (Label)linkAppointment.FindControl("lblCFSLoc");
        Session["CFSLocAcknldge"] = lblCFSLoc.Text;
        Session["ConId"] = lblConsignmentId.Text;
        Session["CID_A"] = lblConsignmentId.Text;
        Session["ViewHistType"] = "ACKD";
        Response.Redirect("AppntmntHistory.aspx", false);

    }
}

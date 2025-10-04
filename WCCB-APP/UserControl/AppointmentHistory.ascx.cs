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

public partial class UserControl_AppointmentHistory : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAcknlgedAppnts();        
        }
    }

    private void BindAcknlgedAppnts()
    {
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

            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();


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

            DataTable AppntDetails = (DataTable)Session["AppntmntDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' ");

            DataColumn dcImporter = new DataColumn("IMP");
            dt.Columns.Add(dcImporter);

            DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            dt.Columns.Add(dcCfsLoc);

            DataColumn dcAppntDt = new DataColumn("AppointmentDt");
            dt.Columns.Add(dcAppntDt);

            DataColumn dcAppntTime = new DataColumn("AppointmentTime");
            dt.Columns.Add(dcAppntTime);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["CFSLocation"].ToString(), foundrows[i]["AppointmentDt"].ToString(), foundrows[i]["AppointmentTime"].ToString());
            }

            gvAppointment.DataSource = dt;
            gvAppointment.DataBind();

        }

    }
}

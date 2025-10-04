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

public partial class UserControl_AppntHistory : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAppntHistory();
        
        }
    }
    private void BindAppntHistory()
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "2";           
            myProp.ConsignmentID = Session["ConId"].ToString();
            myProp.CFSLocation = Session["CFSLocAcknldge"].ToString();
            Client.Open();         
            ds = Client.GetAppntDtls(myProp);
            Client.Close();
            ViewState["AppntmntDetails"] = ds.Tables[1];
            if (ds.Tables.Count > 0)
            {
                gridAppntment.DataSource = ds.Tables[0];
                gridAppntment.DataBind();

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
    protected void gridAppntment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvAppointment = (GridView)e.Row.FindControl("gridAppointmntDtls");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsignId");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFS");

            DataTable AppntDetails = (DataTable)ViewState["AppntmntDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select("ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  ");           
           
            DataColumn dcAppntDt = new DataColumn("AppointmentDt");
            dt.Columns.Add(dcAppntDt);

            DataColumn dcAppntTime = new DataColumn("AppointmentTime");
            dt.Columns.Add(dcAppntTime);
           
            DataColumn dcInitiateBy = new DataColumn("InitiatedBy");
            dt.Columns.Add(dcInitiateBy);
            DataColumn dcInspector = new DataColumn("Inspector");
            dt.Columns.Add(dcInspector);
            DataColumn dcAoRmk = new DataColumn("AORmk");
            dt.Columns.Add(dcAoRmk);
            DataColumn dcUsrRmk = new DataColumn("UsrRmk");
            dt.Columns.Add(dcUsrRmk);
            DataColumn dcStatus = new DataColumn("STT");
            dt.Columns.Add(dcStatus);
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["AppointmentDt"].ToString(), foundrows[i]["AppointmentTime"].ToString(), foundrows[i]["InitiatedBy"].ToString(),
                foundrows[i]["Inspector"].ToString(), foundrows[i]["AORmk"].ToString(), foundrows[i]["UsrRmk"].ToString(),
                foundrows[i]["STT"].ToString());
            }

            gvAppointment.DataSource = dt;
            gvAppointment.DataBind();

        }
    }
}

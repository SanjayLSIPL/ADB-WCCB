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

public partial class CHA_SampleReturn : System.Web.UI.Page
{
    string CreatedBy;
    string ConID = "", SampleId = "", IECODE = "", BOE = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        CreatedBy = Session["LicenseNo"].ToString();
        if (!IsPostBack)
        {
            GetData();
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

    private void GetData()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the list of second sample which is taken in scrutiny by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.ListReturnSample(CreatedBy);
            Client.Close();
            ViewState["Sflag"] = "T";
            Session["Products"] = ds.Tables[1];
            if (ds.Tables.Count > 0)
            {
                grd_AllNew.DataSource = ds.Tables[0];
                grd_AllNew.DataBind();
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
    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (ViewState["Sflag"] == "Y")
        {
            GetData();
        }
        else
        {
            Search();
        }
    }
    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GridView grd_Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");

            DataTable dtGrid = (DataTable)Session["Products"];

            DataRow[] foundrow;
            foundrow = dtGrid.Select("ConsignmentID = '" + hdnAppID.Value + "'");

            DataTable dt = new DataTable();

            DataColumn SampleID = new DataColumn("SampleID");
            dt.Columns.Add(SampleID);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn NocDate = new DataColumn("NocDate");
            dt.Columns.Add(NocDate);

            DataColumn ConsignmentID = new DataColumn("ConsignmentID");
            dt.Columns.Add(ConsignmentID);



            for (int i = 0; i < foundrow.Length; i++)
            {
                dt.Rows.Add(foundrow[i]["SampleID"].ToString(), foundrow[i]["PRD"].ToString(), foundrow[i]["BOE"].ToString(), foundrow[i]["IMP"].ToString(), foundrow[i]["NocDate"].ToString(), foundrow[i]["ConsignmentID"].ToString());

            }

            grd_Products.DataSource = dt;
            grd_Products.DataBind();
        }

    }
    protected void lnk_Process_Click(object sender, EventArgs e)
    {

        LinkButton LnkProcess = (LinkButton)sender;
        HiddenField hdnSampleId = (HiddenField)LnkProcess.FindControl("hdnSampleId");
        HiddenField hdnAppID = (HiddenField)LnkProcess.FindControl("hdnAppIDNeted");
        Session["CID_A"] = hdnAppID.Value;
        Session["SampleReturn"] = hdnSampleId.Value;
        Response.Redirect("SamplereturnProcess.aspx", false);

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }


    void Search()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the list of second sample which is taken in scrutiny by AO(after search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        CompositeDataTypes MyProp = new CompositeDataTypes();

        if (txtConsignmentID.Text == "" || txtConsignmentID.Text == "ICA20110600XXXXXX")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (txtSampleID.Text == "" || txtSampleID.Text == "08081XXX")
        {
            SampleId = "";
        }
        else
        {
            SampleId = txtSampleID.Text;
        }
        if (txtIECODE.Text == "" || txtIECODE.Text == "0391139XXX")
        {
            IECODE = "";
        }
        else
        {
            IECODE = txtIECODE.Text;
        }
        if (txtBillofEntry.Text == "" || txtBillofEntry.Text == "669XXXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBillofEntry.Text;
        }

        MyProp.IECODE = IECODE;
        MyProp.Sample = SampleId;
        MyProp.BillofEntry = BOE;
        MyProp.ConsignmentID = ConID;
        MyProp.CreatedBy = CreatedBy;

        try
        {
            ViewState["Sflag"] = "F";
            client.Open();
            ds = client.ListReturnSampleSearch(MyProp);
            client.Close();

            Session["Products"] = ds.Tables[1];
            grd_AllNew.DataSource = ds.Tables[0];
            grd_AllNew.DataBind();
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
            ds.Dispose();
            ds = null;
        }

    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        GetData();
        Reset();
    }
    void Reset()
    {
        /// <summary>
        /// Purpose                     : This Function is used to reset the page controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        txtSampleID.Text = "";
        txtConsignmentID.Text = "";
        txtIECODE.Text = "";
        txtBillofEntry.Text = "";
    }
}

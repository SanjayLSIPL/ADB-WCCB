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
using InspectionOfficer;
using FSSAI_ImportLogin;
using System.IO;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Globalization;

public partial class AO_AssignedAppTO : System.Web.UI.Page
{
   
    string consignmentID = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindPageData();
           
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
    void BindPageData()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For assign TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By vishwa on Jun 2015.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            DataSet ds = client.GetAllAssignedApp("13", Session["AOID"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["Details1"] = ds.Tables[1];
                grd_AllNew.DataSource = ds.Tables[0];
                grd_AllNew.DataBind();
            }
            else
            {
                grd_AllNew.DataSource = null;
                grd_AllNew.DataBind();
            }
            drp_Inspectors.DataSource = ds.Tables[2];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-", "0"));
     }
        catch (Exception Ex)
        {

            //Fieldset2.Visible = false;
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
    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //created by nandan  rai(28/07/2015)
            Label lbldate = (Label)e.Row.FindControl("lblRemark");
            if (lbldate.Text.Trim() == "Jan 01, 1900")
            {
                lbldate.Text = "N/A";
            }

            // end nandan rai

            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)ViewState["Details1"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn AssignedTO = new DataColumn("Assigned TO");
            dt.Columns.Add(AssignedTO);

            DataColumn AORemark = new DataColumn("AORemark");
            dt.Columns.Add(AORemark);

            DataColumn INSRemark = new DataColumn("INSRemark");
            dt.Columns.Add(INSRemark);

            DataColumn Status = new DataColumn("Status");
            dt.Columns.Add(Status);

            DataColumn CreatedOn = new DataColumn("CreatedOn");
            dt.Columns.Add(CreatedOn);


            

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["Assigned TO"].ToString(), foundrows[i]["AORemark"].ToString(), foundrows[i]["INSRemark"].ToString(), foundrows[i]["Status"].ToString(), foundrows[i]["CreatedOn"].ToString());
            }

            Products.DataSource = dt;
            Products.DataBind();
        }
    }

    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn = (HiddenField)Row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdn.Value;
        //Scorecard(Session["CID_A"].ToString());
        Response.Redirect("ToScrutinyApp.aspx");

    }



    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Convert.ToString(ViewState["Search"]) == "Y")
        {
            Search();
        }
        else
        {
            BindPageData();
        }
    }



    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "Y";
        Search();
    }

    void Search()
    {

        /// <summary>
        /// Purpose                     : To List Of Application(s) For assign TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By vishwa on Jun 2015.
        /// </summary>


        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            //created by nandan rai(17/07/2015)
            string fromdate = null;
            string Todate = null;
            string status = null;
            if (Txtfromdate.Text != string.Empty)
            {
                DateTime searchfromdate = DateTime.ParseExact(Txtfromdate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                fromdate = searchfromdate.ToString("yyyy/MM/dd");
            }
            if (TxtTodate.Text != string.Empty)
            {
                DateTime searchTodate = DateTime.ParseExact(TxtTodate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Todate = searchTodate.ToString("yyyy/MM/dd");
            }
            //end nandan rai
            client.Open();

            DataSet ds = client.BindRecallSearch(txtSrchAppID.Text.Trim(), drp_Inspectors.SelectedItem.Text == "-Select-" ? "" : drp_Inspectors.SelectedItem.Text, Session["AOID"].ToString(), fromdate, Todate, DllStatus.SelectedItem.Value); 
            client.Close();

            Sflag = false;
            if (ds.Tables[2].Rows.Count > 0)
            {
                ViewState["Details1"] = ds.Tables[3];
                grd_AllNew.DataSource = ds.Tables[2];
                grd_AllNew.DataBind();
            }
            else
            {
                grd_AllNew.DataSource = null;
                grd_AllNew.DataBind();
            }

        }
        catch (Exception Ex)
        {

            //Fieldset2.Visible = false;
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindPageData();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";

        //created by nandan rai(17/07/2015)
        Txtfromdate.Text = string.Empty;
        TxtTodate.Text = string.Empty;
        DllStatus.SelectedIndex = 0;
        //end by nandan rai(17/07/2015)

    }
  

   

}
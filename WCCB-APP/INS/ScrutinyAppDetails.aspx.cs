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
using System;
public partial class INS_ScrutinyAppDetails : System.Web.UI.Page
{
   string consignmentID = "";
    static bool Sflag=true;
    protected void Page_Load(object sender, System.EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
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
        /// Purpose                     : To Bind Application For Scrutiny which is assign to Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2015
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            DataSet ds = client.BindApplicationForScrutiny(Session["InspOfficerID"].ToString());
            client.Close();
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
            //*********************************************  Added by Nandan Rai date 01/01/2016 for count record ***************************//
            if (ds.Tables.Count > 3)
            {
                if (ds.Tables[4].Rows.Count > 0)
                {
                    LblSamplesCount.Text = ds.Tables[4].Rows[0][0].ToString();
                }
                else
                {
                    LblSamplesCount.Text = "0";
                }
            }
            else
            {
                LblSamplesCount.Text = "0";
            }
            //*********************************************  End Nandan Rai ************************************************
            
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

    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
      
         BindPageData();
      
    }
   protected void btnSearch_Click(object sender, EventArgs e)
    {

        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To Search the Application For Scrutiny which is assign to Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2015
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();

            DataSet ds = client.BindApplicationForScrutinySearch(txtSrchAppID.Text.Trim(), "", Session["InspOfficerID"].ToString());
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

    }
  
}

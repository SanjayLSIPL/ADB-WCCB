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

public partial class AO_PendingAppointments : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", BOES = "";
    bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindPageData();
            dir = 1;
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
        /// Purpose                     : To get the all assigned application(s) to the TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            DataSet ds = client.GetAllAssignedApp("10",Session["InspOfficerID"].ToString());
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
            Image img = (Image)e.Row.FindControl("img_Cnt");
            string path = img.ImageUrl.ToString();
     
            if (!(File.Exists(Server.MapPath(path))))
            {
                img.ImageUrl = "../Country/22.gif";
            }

            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)ViewState["Details1"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);


            DataColumn ITM = new DataColumn("ITM");
            dt.Columns.Add(ITM);

            DataColumn CNTR = new DataColumn("CNTR");
            dt.Columns.Add(CNTR);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["ITM"].ToString(), foundrows[i]["CNTR"].ToString());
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
        Response.Redirect("ScrutinyIn.aspx");

    }
    protected void lnkRecall_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : function is used for recall the application by AO which is auto assigned to TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {


            int i = client.AssignTO("12", hdnConsignmentId.Value, "", txtRemark.Text, "Recalled","");
            client.Close();

            if (i == 1)
            {
                trDiv.Visible = true;
                lblMsg.Text = hdnConsignmentId.Value + " has been recalled.";
                BindPageData();
            }
            else if (i == 2)
            {
                trDiv.Visible = true;
                lblMsg.Text = hdnConsignmentId.Value + " Can not be recalled  because Application has been scrutinised.";
                BindPageData();
            }
            else if (i == 3)
            {
                trDiv.Visible = true;
                lblMsg.Text = hdnConsignmentId.Value + " Can not be recalled  because Application has been Denied by TO.";
                BindPageData();
            }
            else
            {
                trDiv.Visible = true;
                lblMsg.Text = "Server Error please try again";
                BindPageData();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
        
    }
  protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Sflag == true)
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

        Search();
    }

    void Search()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindRecallSearch(txtSrchAppID.Text.Trim(), txtBOES.Text.Trim(), Session["AOID"].ToString(),"","","0");
            client.Close();

            Sflag = true;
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

        txtBOES.Text = "";

    }
  

}
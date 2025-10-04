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
using IMPORTER;
using FSSAI_ImportLogin;

public partial class Importer_ApplicationTrack : System.Web.UI.Page
{
    string IECODE = "";
    int i;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["IECODE"] != null)
        {
            IECODE = Session["IECODE"].ToString();
        }
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            BindData();
        }
    }
  
    
    void BindData()
    {
        IMPORTERClient Client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet DS = Client.ApplicationTracker(IECODE);
            Client.Close();
       
            Session["PrdDetails"] = DS.Tables[1];
            grd_Current.DataSource = DS.Tables[0];
            grd_Current.DataBind();
           
            DS.Dispose();
            DS = null;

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
    //protected void grd_Current_RowDataBound(object sender, GridViewRowEventArgs e)
    //{

    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        GridView gvProducts = (GridView)e.Row.FindControl("gridPrdDtls");
    //        HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");

    //        DataTable prdDetails = (DataTable)Session["PrdDetails"];
    //        DataTable dt = new DataTable();
    //        DataRow[] foundrows = prdDetails.Select(" CID_A = '" + hdnAppID.Value + "' ");

    //        DataColumn dcImporter = new DataColumn("IMP");
    //        dt.Columns.Add(dcImporter);

    //        DataColumn dcPrd = new DataColumn("Prd");
    //        dt.Columns.Add(dcPrd);

    //        DataColumn dcScrutiny = new DataColumn("STTS");
    //        dt.Columns.Add(dcScrutiny);

    //        DataColumn dcPmt = new DataColumn("PMTST");
    //        dt.Columns.Add(dcPmt);

    //        DataColumn dcInsp = new DataColumn("INSPOFF");
    //        dt.Columns.Add(dcInsp);

    //        DataColumn dcLab = new DataColumn("LAB");
    //        dt.Columns.Add(dcLab);

    //        DataColumn dcAnalysis = new DataColumn("RES");
    //        dt.Columns.Add(dcAnalysis);

    //        DataColumn dcAoPmtApprove = new DataColumn("AOApproval");
    //        dt.Columns.Add(dcAoPmtApprove);

    //        DataColumn CTB = new DataColumn("CTG");
    //        dt.Columns.Add(CTB);


    //        for (int i = 0; i < foundrows.Length; i++)
    //        {
    //            dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["STTS"].ToString(), foundrows[i]["PMTST"].ToString(),
    //            foundrows[i]["INSPOFF"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["RES"].ToString(), foundrows[i]["AOApproval"].ToString(), foundrows[i]["CTG"].ToString());
    //        }

    //        gvProducts.DataSource = dt;
    //        gvProducts.DataBind();
    //    }
    //}

    protected void gridPrdDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbl_Payment = (Label)e.Row.FindControl("lbl_Payment");
            Label lbl_Clarify = (Label)e.Row.FindControl("lbl_Clarification");
            Label lbl_Action = (Label)e.Row.FindControl("lbl_Action");
            if (e.Row.Cells[2].Text == "RESUBMIT")
            {
                e.Row.Cells[2].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Clarify.Visible = true;
                e.Row.Cells[3].Text = "-NA-";
            }

            else if (e.Row.Cells[2].Text == "ACCEPT")
            {
                e.Row.Cells[2].Text = "ACCEPTED";
            }

            else if (e.Row.Cells[2].Text == "REJECT")
            {
                e.Row.Cells[2].Text = "REJECTED";
                e.Row.Cells[3].Text = "-NA-";
                e.Row.Cells[4].Text = "-NA-";
                e.Row.Cells[5].Text = "-NA-";
                e.Row.Cells[6].Text = "-NA-";
            }
            else
            {
                lbl_Clarify.Visible = false;
            }
            if (e.Row.Cells[3].Text == "&nbsp;")
            {
                e.Row.Cells[3].Text = "NOT SCRUTINIZED YET";
            }
            else if (e.Row.Cells[3].Text == "Y")
            {
                e.Row.Cells[3].Text = "PAID";
                e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
            }
            else if (e.Row.Cells[3].Text == "N")
            {
                if (e.Row.Cells[7].Text == "N")
                {
                    e.Row.Cells[3].Text = "NOT APPROVED BY AO";
                    e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }
                else
                {
                    e.Row.Cells[3].Text = "NOT PAID";
                    e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }

            }
            if (e.Row.Cells[4].Text == "&nbsp;")
            {
                e.Row.Cells[4].Text = "NOT GRANTED YET";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[5].Text = "NOT SENT YET";
                e.Row.Cells[5].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[5].Text == "NOT SENT")
            {
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[5].Text.Contains("LAB"))
            {
                e.Row.Cells[5].Text = "NABL Accreditted Lab";
            }
            if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[3].Text == "NOT SCRUTINIZED YET")
            {
                e.Row.Cells[3].Text = "NOT PAID";
                e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = true;
            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[3].Text == "NOT PAID")
            {
                e.Row.Cells[3].Text = "NOT PAID";
                e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = true;

            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[3].Text == "NOT APPROVED BY AO")
            {
                e.Row.Cells[3].Text = "NOT APPROVED BY AO";
                e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                //lbl_Payment.Visible = true;

            }
            else
            {
                lbl_Payment.Visible = false;
            }
            if (lbl_Clarify.Visible == true || lbl_Payment.Visible == true)
            {
                lbl_Action.Visible = false;
            }
            else
            {
                lbl_Action.Visible = true;
            }
        }
    }
    protected void grd_Current_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvProducts = (GridView)e.Row.FindControl("gridPrdDtls");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");

            DataTable prdDetails = (DataTable)Session["PrdDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = prdDetails.Select(" CID_A = '" + hdnAppID.Value + "' ");

            DataColumn dcImporter = new DataColumn("IMP");
            dt.Columns.Add(dcImporter);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcScrutiny = new DataColumn("STTS");
            dt.Columns.Add(dcScrutiny);

            DataColumn dcPmt = new DataColumn("PMTST");
            dt.Columns.Add(dcPmt);

            DataColumn dcInsp = new DataColumn("INSPOFF");
            dt.Columns.Add(dcInsp);

            DataColumn dcLab = new DataColumn("LAB");
            dt.Columns.Add(dcLab);

            DataColumn dcAnalysis = new DataColumn("RES");
            dt.Columns.Add(dcAnalysis);

            DataColumn dcAoPmtApprove = new DataColumn("AOApproval");
            dt.Columns.Add(dcAoPmtApprove);

            DataColumn CTB = new DataColumn("CTG");
            dt.Columns.Add(CTB);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["STTS"].ToString(), foundrows[i]["PMTST"].ToString(),
                foundrows[i]["INSPOFF"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["RES"].ToString(), foundrows[i]["AOApproval"].ToString(), foundrows[i]["CTG"].ToString());
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }
    }
    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grd.FindControl("hdnConsId");
        Session["CID_A"] = hdn_CID.Value.ToString();
        Response.Redirect("../CHA/AppView.aspx", false);
    }

}

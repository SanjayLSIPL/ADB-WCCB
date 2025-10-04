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
using FSSAI_Officer;

public partial class CHA_Module_CHAApplicationHistory : System.Web.UI.Page
{
    string ErrMsg = "";
    string LicenseNo;
    static int cnt = 2;
    static bool Sflag;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        LicenseNo = Session["IECode"].ToString();
        gvProducts.AllowPaging = true;

        if (!Page.IsPostBack)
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
            bindApplication();
            cnt = 2;
        }
    }
    /// <summary>
    /// Purpose                     : To get the history of all Applications Filled by CHA for which NOC has been issued.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 1-09-2012.
    /// Modification History        : Comments Added by Saurabh on 1-09-2012
    /// </summary>

    private void bindApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindApplicationAtHomePageHistory(LicenseNo);
            client.Close();
            //gvApplication.DataSource = ds.Tables[0];
            gvProducts.DataSource = ds.Tables[1];
            Session["Table2"] = ds.Tables[2];
            gvProducts.DataBind();
            if (ds.Tables[1].Rows.Count > 8)
            {
                lnk_show_all.Visible = true;
                int count = Convert.ToInt32(ds.Tables[4].Rows[0][0].ToString()) - 8;
                lnk_show_all.Text = "Show All Remaining " + count + " Application(s)";
            }
            else
            {
                lnk_show_all.Visible = false;
            }
            //gvApplication.DataBind();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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



    protected void lnk_CID_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        GridViewRow r = (GridViewRow)lnk.NamingContainer;

        HiddenField hdnAppID = (HiddenField)r.FindControl("hdnAppID1");

        Session["CID_A"] = hdnAppID.Value;
        //********************Added By Jitendra as on 09.07.2015*************************//
       // Response.Redirect("AppView.aspx");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('AppView.aspx');", true);
        //************************End****************************************************//
    }
    protected void lnk_show_all_Click(object sender, EventArgs e)
    {
        if (cnt % 2 == 0)
        {
            gvProducts.AllowPaging = false;
            cnt++;
        }
        else
        {
            cnt++;
        }
        bindApplication();
    }
    //protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    DataTable Table2 = new DataTable();
    //    Table2 = (DataTable)Session["Table2"];
    //    try
    //    {
    //        if (e.Row.RowType == DataControlRowType.DataRow)
    //        {
    //            Label lblScrutiny = (Label)e.Row.FindControl("lblScrutiny");
    //            Label lblPayment = (Label)e.Row.FindControl("lblPayment");
    //            Label lblAppoint = (Label)e.Row.FindControl("lblAppoint");
    //            Label lblSample = (Label)e.Row.FindControl("lblSample");
    //            Label lblSampleDes = (Label)e.Row.FindControl("lblSampleDes");

    //            HiddenField hdnPayment = (HiddenField)e.Row.FindControl("hdnPayment");
    //            HiddenField hdnAppoint = (HiddenField)e.Row.FindControl("hdnAppoint");

    //            GridView gvSample = (GridView)e.Row.FindControl("gvSample");

    //            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
    //            HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");

    //            HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");


    //            HiddenField hdnNOC = (HiddenField)e.Row.FindControl("hdnNOC");
    //            Label lblNOC = (Label)e.Row.FindControl("lblNOC");
    //            Image imgUPNOC = (Image)e.Row.FindControl("imgUPNOC");

    //            HiddenField SampleRequired = (HiddenField)e.Row.FindControl("SampleRequired");
    //            HiddenField Status = (HiddenField)e.Row.FindControl("Status");

    //            if (Status.Value == "Accept" && SampleRequired.Value == "N")
    //            {
    //                e.Row.Cells[5].ColumnSpan = 3;
    //                e.Row.Cells[4].Visible = false;
    //                e.Row.Cells[3].Visible = false;
    //                lblSample.Visible = true;
    //            }

    //            DataTable dt = new DataTable();

    //            DataRow[] foundrows = Table2.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");

    //            DataColumn dcSamID = new DataColumn("SamID");
    //            dt.Columns.Add(dcSamID);

    //            DataColumn dcVisInsp = new DataColumn("VisInsp");
    //            dt.Columns.Add(dcVisInsp);

    //            DataColumn dcS_ID = new DataColumn("S_ID");
    //            dt.Columns.Add(dcS_ID);

    //            DataColumn dcRes = new DataColumn("Res");
    //            dt.Columns.Add(dcRes);

    //            DataColumn dcLab = new DataColumn("Lab");
    //            dt.Columns.Add(dcLab);

    //            for (int i = 0; i < foundrows.Length; i++)
    //            {
    //                dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["VisInsp"].ToString(), foundrows[i]["S_ID"].ToString(), foundrows[i]["Res"].ToString(), foundrows[i]["Lab"].ToString());
    //            }

              
    //            if (dt.Rows.Count > 0)
    //            {
    //                gvSample.DataSource = dt;
    //                gvSample.DataBind();
    //            }
    //            else
    //            { lblSampleDes.Visible = true; }


    //            if (hdnPayment.Value == "PAID")
    //            {
    //                lblPayment.Text = "PAID";
    //            }
    //            else if (hdnPayment.Value == "")
    //            {
    //                lblPayment.Text = "NOT PAID";
    //            }
    //            lblScrutiny.Visible = true;
    //            lblAppoint.Visible = true;
    //            lblNOC.Visible = true;
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        string MassageST = Ex.Message + " On " + Ex.StackTrace;
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    //        LGN.Close();
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C720')", true);
    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}

    protected void gvProducts_DataBound(object sender, EventArgs e)
    {
        GridView gvProducts = (GridView)sender;
        #region Merge Cell

        for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvProducts.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvProducts.Rows[rowIndex + 1];
            Label lbl_ConID = (Label)gvRow.FindControl("lbl_ConID");
            Label lbl_ConIDPrev = (Label)gvPreviousRow.FindControl("lbl_ConID");


            if (lbl_ConID.Text == lbl_ConIDPrev.Text)
            {
                if (gvPreviousRow.Cells[0].RowSpan < 2)
                {
                    gvRow.Cells[0].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;

                }
                gvPreviousRow.Cells[0].Visible = false;

                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[1].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;

                }
                gvPreviousRow.Cells[1].Visible = false;
            }

        }
        #endregion
    }

    protected void gvSample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnVI = (HiddenField)e.Row.FindControl("hdnVI");
                HiddenField hdnSubToLab = (HiddenField)e.Row.FindControl("hdnSubToLab");


                Label lblSubmitToLab = (Label)e.Row.FindControl("lblSubmitToLab");
                Label lblVI = (Label)e.Row.FindControl("lblVI");

                Label lblRes = (Label)e.Row.FindControl("lblRes");

                lblSubmitToLab.Visible = true;
                if (hdnSubToLab.Value != "")
                {
                    //lblSubmitToLab.Text = "Y";
                }
                else
                {
                    lblSubmitToLab.Text = "No";
                }

                if (lblRes.Text != "")
                {
                    lblRes.Visible = true;
                }
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();

        }

        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void BtnHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvProducts.PageIndex = e.NewPageIndex;
        bindApplication();
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("CHAApplicationHistory.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID1");
        BindApplicationHistoryDetails(hdnAppID.Value);
    }

    void BindApplicationHistoryDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindApplicationHistoryDetails(Session["IECODE"].ToString(), ConignmentID);
            client.Close();
            Sflag = true;
            gridPrdDtls.DataSource = ds.Tables[0];
            gridPrdDtls.DataBind();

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
}

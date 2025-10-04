using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using ShortPayment;

public partial class CHA_DraftApplications : System.Web.UI.Page
{
    string LicenseNo;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] != null)
        {
            LicenseNo = Session["LicenseNo"].ToString();
        }
        else
        {
            LicenseNo = Session["IECODE"].ToString();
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
            ShortPaymentClient client = new ShortPaymentClient();
            DataSet ds;
            client.Open();
            ds = client.BindApplicationForPayment(Session["LicenseNo"].ToString(), Session["USERTYPE"].ToString());
            client.Close();
             if (ds.Tables[0].Rows.Count>0)
             {
                 //ClientScript.RegisterStartupScript(Page,Page.GetType(), "Popup", "Payment();", true); 
                 MPE1.Show();
                 trApp.Visible = false;
                 trSP.Visible = true;
             }

             else
             {
                this.RadioButton1.Attributes.Add("OnClick", "PADS_POPUP();");
                bindApplication();
                trApp.Visible = true;
                trSP.Visible = false;
             }
        }
       
    }

    /// <summary>
    /// Purpose : Bind all the draft applications which are waiting to be submitted.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    void bindApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Get_DraftApplications(LicenseNo,"");
            client.Close();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                Session["dtGrid"] = ds.Tables[1];
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
                ViewState["CustomFlag"] = ds.Tables[0].Rows[0]["CustomFlag"].ToString();
                // Added By Nandan Rai date (04/04/2016) for count data application
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Session["GvApplicationdataCount"] = ds.Tables[0].Rows.Count;
                }
                else
                {
                    Session["GvApplicationdataCount"] = "0";
                }

                // end Nandan Rai
            }
           else if (ds.Tables[2].Rows.Count > 0)
            {
                MPE1.Show();
               
            }
            else
            {
                 gvApplications.DataBind();
                //Response.Redirect("NewApplication.aspx");
                //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "show();", true); // Add by Nandan Rai date 13/01/2016 check value for ganrated popup
                //MPE1.Show();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose :               : To Bind the grid with added dtattable column.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void gvApplications_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvAppDetails = (GridView)e.Row.FindControl("gvAppDetails");
                string lblAppID = ((HiddenField)e.Row.FindControl("hdn_RID")).Value;
                //Label lbl_PStatus = (Label)e.Row.FindControl("lbl_PStatus");
                Session["RID"] = lblAppID.ToString();
                //if (lbl_PStatus.Text == "NA")
                //{
                //    lbl_PStatus.Text = "Payment Not Accepted Yet";

                //}

                DataTable dtGrid = (DataTable)Session["dtGrid"];
                string expression = "RID = '" + lblAppID.ToString() + "'";
                DataRow[] foundrows;
                foundrows = dtGrid.Select(expression);
                DataTable dt = new DataTable();

                DataColumn IMP = new DataColumn("IMP");
                dt.Columns.Add(IMP);

                DataColumn BOE = new DataColumn("BOE");
                dt.Columns.Add(BOE);

                DataColumn HS = new DataColumn("HS");
                dt.Columns.Add(HS);

                DataColumn Prd = new DataColumn("Prd");
                dt.Columns.Add(Prd);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Prd"].ToString());
                }

                gvAppDetails.DataSource = dt;
                gvAppDetails.DataBind();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose :               : To process the application which are waiting for final submission.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_RID");
            HiddenField HdnPADR = (HiddenField)Row.FindControl("HdnPADR"); // Added by Nandan Rai date (16/01/2016) for PADR condition vise
            Session["RID"] = hdn.Value;
            // Added by Nandan Rai date (16/01/2016) for PADR condition vise
            if (HdnPADR.Value == "Y")
            {
                Response.Redirect("NewApplicationPADR.aspx", false);
            }
            else
            {
                Response.Redirect("NewApplication.aspx", false);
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
    protected void lnk_Delete_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_RID");
            HiddenField hdnCustom = (HiddenField)Row.FindControl("hdnCustom");//To check Custom Flag(Asad - 31032015)
            if (hdnCustom.Value == "Y")
            {

                string message = "You can not discard this application because Bill of Entry details have been recieved from Customs through Single Window. Please contact FSSAI Authorize Officer of your Port for more details." ;
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + message + "');", true);
            }
            else
            {
            client.Open();
            client.Delete_RefNoApplication(LicenseNo, hdn.Value);
            client.Close();
            Session["RID"] = null;
            bindApplication();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void gvApplications_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplications.PageIndex = e.NewPageIndex;
        bindApplication();
    }
   
    protected void lnk_NewApplication_Click(object sender, EventArgs e)
    {
        if (gvApplications.Rows.Count >= 1)
        {
            if (ViewState["CustomFlag"].ToString() != "Y")
            {
                string message = "You have " + "<b>(" + Session["GvApplicationdataCount"] + ")</b>" + "  incomplete Application(s).<br /> To file fresh Application You have to either Process or Discard incomplete Application";
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + message + "');", true);
            }

            else
            {
                Session.Remove("RID");
                Response.Redirect("NewApplication.aspx");// Commented by nandan rai date 13/01/2016 for ganrate popup

                //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "show();", true); // Add by Nandan Rai date 13/01/2016 check value for ganrated popup
               // MPE1.Show();
            }
        }
        else
        {
            Session.Remove("RID");
            //Response.Redirect("NewApplication.aspx");// Commented by nandan rai date 13/01/2016 for ganrate popup

            //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "show();", true); // Add by Nandan Rai date 13/01/2016 check value for ganrated popup
            MPE1.Hide();
            RdnWPADR.Checked = true;
            Response.Redirect("NewApplication.aspx");
        }
        
    }
    //Created by nandan rai(29/07/2015)
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        bindSearch();
    }
    void bindSearch()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            string BOE = "";
            if (txtBoe.Text == "")
            {
                BOE = "";
            }
            else
            {
                BOE = txtBoe.Text;
            }
            client.Open();
            ds = client.Get_DraftApplications(LicenseNo, BOE.ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                Session["dtGrid"] = ds.Tables[1];
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
                ViewState["CustomFlag"] = ds.Tables[0].Rows[0]["CustomFlag"].ToString();
            }
            else
            {
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
    void bindSearchShowall()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            string BOE = "";

            client.Open();
            ds = client.Get_DraftApplications(LicenseNo, BOE.ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                Session["dtGrid"] = ds.Tables[1];
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
                ViewState["CustomFlag"] = ds.Tables[0].Rows[0]["CustomFlag"].ToString();
            }
            else
            {
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
            }
            txtBoe.Text = string.Empty;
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
    protected void BtnShowAll_Click(object sender, EventArgs e)
    {
        bindSearchShowall();
    }
    //end nandan rai

    // Add By Nandan Rai date (18/01/2016)
    protected void btn_Close_Click(object sender, EventArgs e)
    {
        Response.Redirect("ChaHome.aspx", false);
    }
    // End nandan Rai 

    protected void RadioButton1_OnCheckedChanged(object sender, EventArgs e)
    {
        //string message = "For PADS, BOE details is not required but if PADS is accepted then BOE details will required to be updated before payment.";
        //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + message + "');", true);
        Response.Redirect("NewApplicationPADR.aspx", false);
    }

    protected void RadioButton2_OnCheckedChanged(object sender, EventArgs e)
    {
        Response.Redirect("NewApplication.aspx", false);
    }
    // End nandan Rai 

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("ChaHome.aspx");

    }
}

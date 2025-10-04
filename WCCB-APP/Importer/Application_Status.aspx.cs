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

public partial class Importer_Application_Status : System.Web.UI.Page
{
    string IECODE = "";
    static bool Sflag;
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
            BindApplications();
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

    void BindApplications()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the application status details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();
        try
        {
            Client.Open();
            DS = Client.BindApplicationStatus(IECODE);
            Client.Close();
            
            Session["PrdDetails"] = DS.Tables[1];
            if (DS.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["NewApp"])))// changed by jitendra as on 04.05.2015
                {
                    if (Session["NewApp"] == "Y")
                    {
                        grd_Current.DataSource = DS.Tables[2];
                        grd_Current.DataBind();
                    }
                    else
                    {
                        grd_Current.DataSource = DS.Tables[0];
                        grd_Current.DataBind();
                    }
                    
                }//*******end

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
            DS.Dispose();
            DS = null;
        }
    }
    
    protected void gridPrdDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lbl_Payment = (LinkButton)e.Row.FindControl("lnk_Payment");
            Label lbl_Clarify = (Label)e.Row.FindControl("lbl_Clarification");
            Label lbl_Action = (Label)e.Row.FindControl("lbl_Action");
            HiddenField hdnAppStatus = (HiddenField)e.Row.FindControl("hdnAppStatus");
            if (hdnAppStatus.Value == "Y")
            {
                e.Row.Cells[2].Text = "-NA-";
                e.Row.Cells[3].Text = "NEW APPLICATION";
                e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
                e.Row.Cells[5].Text = "-NA-";
            }
            if (e.Row.Cells[2].Text == "RESUBMIT")
            {
                e.Row.Cells[2].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Clarify.Visible = true;
                e.Row.Cells[4].Text = "-NA-";
            }

            else if (e.Row.Cells[2].Text == "ACCEPT")
            {
                e.Row.Cells[2].Text = "ACCEPTED";
            }

            else if (e.Row.Cells[2].Text == "REJECT")
            {
                e.Row.Cells[2].Text = "-NA-";
                e.Row.Cells[4].Text = "-NA-";
                e.Row.Cells[5].Text = "-NA-";
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[7].Text = "-NA-";
            }
            else
            {
                lbl_Clarify.Visible = false;
            }
            // Changed by Jitendra as on 04.05.2015
            if (Server.HtmlDecode(e.Row.Cells[4].Text).Trim() == "")
            {
                if (e.Row.Cells[3].Text == "ACCEPT")
                {
                    e.Row.Cells[3].Text = "ACCEPTED";
                    e.Row.Cells[4].Text = "NOT PAID";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                    lbl_Payment.Visible = false;
                    lbl_Action.Visible = true;

                }
                else
                    e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
            }
            //*********************End******************************//
            else if (e.Row.Cells[4].Text == "Y")
            {

                e.Row.Cells[4].Text = "PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Green;
            }
            else if (e.Row.Cells[4].Text == "N")
            {
                if (e.Row.Cells[8].Text == "N")
                {
                    e.Row.Cells[4].Text = "NOT APPROVED BY AO";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }
                else
                {
                    e.Row.Cells[4].Text = "NOT PAID";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }

            }
            if (Server.HtmlDecode (e.Row.Cells[5].Text).Trim() =="")
            {
                e.Row.Cells[5].Text = "NOT GRANTED YET";
                e.Row.Cells[5].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[6].Text = "NOT SENT YET";
                e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[7].Text = "-NA-";
                e.Row.Cells[7].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[6].Text == "NOT SENT")
            {
                e.Row.Cells[7].Text = "-NA-";
                e.Row.Cells[7].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[6].Text.Contains("LAB"))
            {
                e.Row.Cells[6].Text = "NABL Accreditted Lab";
            }
            if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT SCRUTINIZED YET")
            {
                e.Row.Cells[4].Text = "NOT PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = false;
                lbl_Action.Visible = true;
            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT PAID")
            {
                e.Row.Cells[4].Text = "NOT PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = false;
                lbl_Action.Visible = true;

            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT APPROVED BY AO")
            {
                e.Row.Cells[4].Text = "NOT APPROVED BY AO";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                //lbl_Payment.Visible = true;

            }
            else
            {
                //lbl_Payment.Visible = false;
            }
            if (lbl_Clarify.Visible == true || lbl_Payment.Visible == true)
            {
                lbl_Action.Visible = false;
            }
            else
            {
                lbl_Action.Visible = true;
            }
            //*********************Added By Jitendra as on 08.04.2015**********************************//
            if (e.Row.Cells[3].Text == "REJECT")
            {
                e.Row.Cells[2].Text = "-NA-";
                e.Row.Cells[3].Text = "REJECTED";
                e.Row.Cells[4].Text = "-NA-";
                e.Row.Cells[5].Text = "-NA-";
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[7].Text = "-NA-";
            }
            if (e.Row.Cells[4].Text == "PAID" || e.Row.Cells[4].Text == "NOT PAID")
            {
                e.Row.Cells[3].Text = "ACCEPTED";
            }
            //******************Added By Jitendra as on 11.02.2016********************//
            if (e.Row.Cells[2].Text != "ACCEPT")
            {
                e.Row.Cells[4].Text = "-NA-";
            }
            //*********************************End***********************************//
         
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            //****************************End************************************************************//
            //*******************Added BY Jitendra as on 26.02.2016************************//
            HiddenField hdnFRCM = (HiddenField)e.Row.FindControl("hdnFRCM");
            HiddenField hdnPADR = (HiddenField)e.Row.FindControl("hdnPADR");// Added By Jitendra as on 20.05.2016
            Label lbl_NOC = (Label)e.Row.FindControl("lbl_NOC");
            if (hdnFRCM.Value.Trim() == "N" && e.Row.Cells[3].Text == "ACCEPTED" )
            {
                lbl_NOC.Visible = true;
                lbl_Payment.Visible = false;
                lbl_Clarify.Visible = false;
                lbl_Action.Visible = false;
                e.Row.Cells[4].Text = "Sampling Not Required.";
                e.Row.Cells[6].Text = "N/A";
            }
            else
                lbl_NOC.Visible = false;
            //***************************End***********************************************//
            //*******************Added BY Jitendra as on 17.03.2016************************//

            if (e.Row.Cells[8].Text == "REJECTED")
            {
                lbl_NOC.Visible = false;
                lbl_Payment.Visible = false;
                lbl_Clarify.Visible = false;
                lbl_Action.Visible = true;
            }
          //  else
              //  lbl_NOC.Visible = false;
            //***************************End***********************************************//
        }
    }

    protected void lnk_Payment_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/List_Payment.aspx");
    }

    protected void lnk_Clarification_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/ClarificationAppList.aspx");
    }

    protected void grd_Current_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Current.PageIndex = e.NewPageIndex;
        BindApplications();
    }
    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grd.FindControl("hdnConsId");
        Session["CID_A"] = hdn_CID.Value.ToString();
        Response.Redirect("../CHA/AppView.aspx", false);
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("Application_Status.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnConsId");
        BindApplicationStatusDetails(hdnAppID.Value);
    }

    void BindApplicationStatusDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindApplicationStatusDetails(Session["IECODE"].ToString(), ConignmentID);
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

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
using Customs;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class CUSTOMS_Search : System.Web.UI.Page
{
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    CommonFunctions CF = new CommonFunctions();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CST")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetNOCList("ALL");
        }
    }
    void GetNOCList(string strType)
    {
        /// <summary>
        /// Purpose                     : This function is used to Bind NOC List.
        /// Created by                  : FICS Dovelopment Team
        /// Created on                  : FEB 2011
        /// Modification History        : Comments Added by Nandan on 14-06-2016
        /// </summary>
        CustomsClient CLIENT = new CustomsClient();
        string Port = Session["Port"].ToString();
        DataSet ds=null;
        if (strType == "BOE" || strType == "PNOC")
        {
            try
            {
                //  Added By Nandan Rai date (14/04/2016)
                string PNOC = "";
                if (Txt_PNOC.Text != "")
                {
                    PNOC = Txt_PNOC.Text;
                }
                ER.Visible = false;
                lbl_ER.Text = "";
                CLIENT.Open();
                ds = CLIENT.GetNOCByBOE(Port, txt_BOE.Text.Trim(), PNOC.ToString());
                CLIENT.Close();
                grd_ListNOCApps.DataSource = ds.Tables[0];
                grd_ListNOCApps.DataBind();
                Session["SearchType"] = "BOE";
                LblRcount.Text = " Status of NOC Application(s) -  Search ";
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
                CF.WCFProxyHandlingContracts(ref CLIENT);
                CF.WCFProxyHandlingContracts(ref LGN);
            }
        }
        else if (strType == "NOC")
        {
            try
            {
                ER.Visible = false;
                lbl_ER.Text = "";
                CLIENT.Open();
                ds = CLIENT.GetNOCByNOCNO(Port, txtnocno.Text.Trim());
                CLIENT.Close();
                grd_ListNOCApps.DataSource = ds.Tables[0];
                grd_ListNOCApps.DataBind();
                Session["SearchType"] = "NOC";
                LblRcount.Text = " Status of NOC Application(s) -  Search ";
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
                CF.WCFProxyHandlingContracts(ref CLIENT);
                CF.WCFProxyHandlingContracts(ref LGN);
            }
        }
        else
        {
            try
            {
                ER.Visible = false;
                lbl_ER.Text = "";
                CLIENT.Open();
                ds = CLIENT.GetAllAppByPortId(Port);
                CLIENT.Close();
                grd_ListNOCApps.DataSource = ds.Tables[0];
                grd_ListNOCApps.DataBind();
                Session["SearchType"] = "ALL";
                LblRcount.Text = " Status of NOC Application(s) -  Last One Month ";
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
                CF.WCFProxyHandlingContracts(ref CLIENT);
                CF.WCFProxyHandlingContracts(ref LGN);
            }
        }

        if (ds == null)
            lbl_ER.Text = "No Record Found";
    }
    protected void btn_Find_Click(object sender, EventArgs e)
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        LblRcount.Text = " Status of NOC Application(s) -  Search";
        if (txt_BOE.Text != "")
        {
            GetNOCList("BOE");
        }
        else if(txtnocno.Text != string.Empty)
        {
            GetNOCList("NOC");
        }
            //Added By Nandan Rai date (14/4/2016)
        else if (Txt_PNOC.Text != "")
        {
            GetNOCList("PNOC");
        }
        else
        {
            ER.Visible = true;
            lbl_ER.Text = "PLEASE ENTER BILL OF ENTRY NUMBER OR NOC NUMBER OR PNOC NUMBER TO SEARCH";
        }
    }
    protected void grd_ListNOCApps_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnReport = (HiddenField)e.Row.FindControl("hdn_Report");
            LinkButton LNK = (LinkButton)e.Row.FindControl("lnk_NOC");
            HiddenField hdn_NOCStatus = (HiddenField)e.Row.FindControl("hdn_NOCStatus");
            // Added By Nandan Rai date (14/04/2016) 
            Label lbl_PNOCNo = (Label)e.Row.FindControl("lbl_PNOCNo");
            LinkButton lnk_PNOC = (LinkButton)e.Row.FindControl("lnk_PNOC");

            if (lbl_PNOCNo.Text == "N/A")
            {
                lnk_PNOC.Text = "--NA--";
                lnk_PNOC.Visible = false;
               // e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFEC8B");
            }
            else
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#C1FFC1");
            }
            if (hdn_NOCStatus.Value == "")
            {
                LNK.Text = "--NA--";
                LNK.Visible = false;
                //e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFEC8B");
            }
            else
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#C1FFC1");
            }

            if (hdn_NOCStatus.Value != "" && lbl_PNOCNo.Text != "N/A")
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#C1FFC1");
            }
            // End Nandan Rai

            
        }
    }
    protected void grd_ListNOCApps_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : GRID PAGE INDEX CHANGE EVENT.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        grd_ListNOCApps.PageIndex = e.NewPageIndex;

        GetNOCList(Convert.ToString(Session["SearchType"]));
    }

    protected void lnk_NOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VIEW NOC LINK CLICK EVENT HANDLED HERE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow grow = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
            HiddenField hdn_Item = (HiddenField)grow.FindControl("hdn_Item");
            HiddenField hdn_BOE = (HiddenField)grow.FindControl("hdn_BOE");
            HiddenField hdn_HS = (HiddenField)grow.FindControl("hdn_HS");



            Session["App_ID"] = hdn_CID.Value.ToString();
            Session["HS"] = hdn_HS.Value.ToString();
            Session["BOE"] = hdn_BOE.Value.ToString();
            Session["Item"] = hdn_Item.Value.ToString();
            HiddenField hdn_NOCStatus = (HiddenField)grow.FindControl("hdn_NOCStatus");
            if (hdn_NOCStatus.Value == "APP")
            {

                Response.Redirect("NOC_Certificate.aspx", false);
            }
            else if (hdn_NOCStatus.Value == "REJ")
            {
                if (CheckNotInScopeStatus(hdn_CID.Value.ToString(), hdn_HS.Value.ToString(), hdn_Item.Value.ToString()) == true)
                {
                    Response.Redirect("NotInScope_NCC_Certificate.aspx", false);
                }
                else
                {
                    Response.Redirect("NCC_Certificate.aspx", false);
                }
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected bool CheckNotInScopeStatus(string Cid, string HScode, string ItemCode)
    {
        CustomsClient CLIENT = new CustomsClient();
        DataSet ds = null;

        try
        {

            CLIENT.Open();
            ds = CLIENT.CheckApplicationStatus(Cid, HScode, ItemCode);
            CLIENT.Close();
            if (ds.Tables[0].Rows.Count > 0)//created by nandan rai(18/08/2015)add only if condition if (ds.Tables.Count > 0)
            {
                return true;
            }
            else return false;

        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return false;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref CLIENT);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btnsearchall_Click(object sender, EventArgs e)
    {
        GetNOCList("ALL");
        Session["SearchType"] = "ALL";
        txt_BOE.Text = "";
        txtnocno.Text = "";
        Txt_PNOC.Text = "";
    }
    protected void lnkBtnLogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Response.Redirect("~/AOLogin.aspx");
    }

    //  Added By Nandan Rai date (14/04/206)   
    protected void lnk_PNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
        HiddenField hdn_Item = (HiddenField)grow.FindControl("hdn_Item");
        HiddenField hdn_BOE = (HiddenField)grow.FindControl("hdn_BOE");
        HiddenField hdn_HS = (HiddenField)grow.FindControl("hdn_HS");

        this.Context.Items["App_ID"] = hdn_CID.Value;
        this.Context.Items["HS"] = hdn_HS.Value;
        this.Context.Items["BOE"] = hdn_BOE.Value;
        this.Context.Items["Item"] = hdn_Item.Value;

        Server.Transfer("PNOC_Certificate_Customs.aspx", true);
    }
    // End Nandan Rai
}

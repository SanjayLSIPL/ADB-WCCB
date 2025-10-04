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

public partial class CUSTOMS_NocStatus : System.Web.UI.Page
{
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    CommonFunctions CF = new CommonFunctions();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CST")
        {
            Response.Redirect("~/error.htm");
        }
        GetNOCList();
    }
    void GetNOCList()
    {
        /// <summary>
        /// Purpose                     : This function is used to Bind NOC/NCC list.
        /// Created by                  : FICS Dovelopment Team
        /// Created on                  : FEB 2011
        /// Modification History        : Comments Added by Nandan on 14-06-2016
        /// </summary>
        CustomsClient CLIENT = new CustomsClient();
        string Port = Session["Port"].ToString();
        try
        {
            ER.Visible = false;
            lbl_ER.Text = "";
            CLIENT.Open();
            DataSet ds = CLIENT.GetNOCList(Port,txt_BOE.Text.Trim(), "");
            CLIENT.Close();
            grd_ListNOCApps.DataSource = ds.Tables[0];
            grd_ListNOCApps.DataBind();

           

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
    protected void grd_ListNOCApps_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : GRIDVIEW ROW DATABOUND EVENT, LINK BUTTON TEXT CHANGED AND GRID ROW COLOR CHANGED HERE ACCORDING TO CERTIFICATE STATUS.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_Status = (Label)e.Row.FindControl("lbl_Status");
                LinkButton lnk = (LinkButton)e.Row.FindControl("lnk_NOC");
                if (lbl_Status.Text == "REJECTED")
                {
                    lnk.Text = "View NCC";
                    e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFF0F5");
                }
                else
                {
                    lnk.Text = "View NOC";
                    //e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0FFF0");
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
        GetNOCList();
    }
    protected void btn_Find_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : BUTTON CLICK EVENT TO SEARCH FOR NOCs.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        if (txt_BOE.Text == "")
        {
            ER.Visible = true;
            lbl_ER.Text = "ENTER A BILL OF ENTRY NUMBER TO SEARCH FOR";
        }
        else
        {
            GetNOCList();
            if (grd_ListNOCApps.Rows.Count == 0)
            {
                ER.Visible = true;
                lbl_ER.Text = "YOUR QUERY RETURNED NO RESULT(S), TRY ANOTHER BILL OF ENTRY NUMBER";
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        txt_BOE.Text = "";
        GetNOCList();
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
            Label lbl_Status = (Label)grow.FindControl("lbl_Status");
            if (lbl_Status.Text == "APPROVED")
            {

                Response.Redirect("NOC.aspx");
            }
            else if (lbl_Status.Text == "REJECTED")
            {
                Response.Redirect("NCC.aspx");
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
    
}

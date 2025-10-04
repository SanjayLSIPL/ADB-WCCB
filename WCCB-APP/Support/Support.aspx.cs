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
using FSSAI_ImportLogin;
using FSSAI_Support;
using System.Text.RegularExpressions;


public partial class Support_Support : System.Web.UI.Page
{
    string Stype,Squery = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btn_search_Click(object sender, EventArgs e)
    {
        Binddata();
    }
    void Binddata()
    {

        if (ddl_type.SelectedValue == "1")
        {
            Search_Cha();
            lblSearchresult.Text = "Diplaying search result(s) for " + txt_Search.Text.ToUpper() + " " + "in" + " " + ddl_type.SelectedItem.Text.ToUpper();

        }
        if (ddl_type.SelectedValue == "2")
        {
            Search_Importer();
            lblSearchresult.Text = "Diplaying search result(s) for " + txt_Search.Text.ToUpper() + " " + "in" + " " + ddl_type.SelectedItem.Text.ToUpper();

        }
        else
        {
            SetValues();
        }
    }
    void Search_Cha()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string licenceno = txt_Search.Text.Trim();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Search_CHA_List(licenceno);
            GVSearch_CHA.DataSource = ds;
            GVSearch_CHA.DataBind();
            support.Close();
            pnl_search.Visible = true;
            TR_CHA.Visible = true;
            TR_IMPORTER.Visible = false;
            TR_GRIDALL.Visible = false;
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
            CF.WCFProxyHandlingContracts(ref support);

            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();
        }
    }

    void Search_Importer()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string iecode = txt_Search.Text.Trim();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Search_IMPORTER_List(iecode);
            GV_IMPORETR.DataSource = ds;
            GV_IMPORETR.DataBind();
            support.Close();
            pnl_search.Visible = true;
            TR_CHA.Visible = false;
            TR_IMPORTER.Visible = true;
            TR_GRIDALL.Visible = false;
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
            CF.WCFProxyHandlingContracts(ref support);
            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();
        }
    }
    void SetValues()
    {
        Stype = ddl_type.SelectedValue.ToString();
        Squery = txt_Search.Text;
        string ConsignmentID = "",IECode="",  ImpName = "", Country = "", Product = "", HSCode = "", BOE = "",CHA="";
        if (Stype == "CID")
        {
            ConsignmentID = Squery;
        }        
        else if (Stype == "IMP")
        {
            ImpName = Squery;
        }
        else if (Stype == "SRC")
        {
            Country = Squery;
        }
        else if (Stype == "PRD")
        {
            Product = Squery;
        }
        else if (Stype == "HSC")
        {
            HSCode = Squery;
        }
        else if (Stype == "BOE")
        {
            BOE = Squery;
        }        

        Search(ConsignmentID, IECode, ImpName, Country, Product, HSCode, BOE, CHA);

    }
    void Search(string ConsignmentID, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA)
    {         
        FSSAI_SupportClient  client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
           
            client.Open();
            DataSet ds = client.Search(ConsignmentID, IECode, ImpName, Country, Product, HSCode, BOE, CHA);
            client.Close();

            grd_Search.DataSource = ds.Tables[0];
            grd_Search.DataBind();
            //lbl_Result.Text = "Diplaying search result(s) for " + drp_Search.SelectedItem.Text.ToUpper() + " " + txt_Search.Text.ToUpper();
            lblSearchresult.Text = "Diplaying search result(s) for " + txt_Search.Text.ToUpper() + " " + "in" + " " + ddl_type.SelectedItem.Text.ToUpper();
           
            pnl_search.Visible = true;
            TR_CHA.Visible = false;
            TR_IMPORTER.Visible = false;
            TR_GRIDALL.Visible = true;
           
        }
        catch (Exception Ex)
        {
           
            lbl_ER.Text = "Error occurred while loading the page, Please try again";
        }
    }

    protected void GVSearch_CHA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left;
        }
    }
    protected void GVSearch_CHA_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVSearch_CHA.PageIndex = e.NewPageIndex;
        Search_Cha();
    }
    protected void GVSearch_CHA_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "View")
        {
            string index = e.CommandArgument.ToString();           
            Session["search_licence"] = index.Trim();
            Response.Redirect("~/Support/Support_Cha.aspx");
        }
    }
    protected void GVSearch_CHA_RowEditing(object sender, GridViewEditEventArgs e)
    {
      
    }
    protected void GV_IMPORETR_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "View")
        {
            string index = e.CommandArgument.ToString();
            Session["search_iecode"] = index.Trim();
            Response.Redirect("~/Support/Support_Importer.aspx");
        }
    }
    protected void GV_IMPORETR_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void GV_IMPORETR_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                
        }
    }


    protected void GV_IMPORETR_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_IMPORETR.PageIndex = e.NewPageIndex;
        Search_Importer();
    }

    protected void grd_Search_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Search.PageIndex = e.NewPageIndex;
        Binddata();
    }
    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grd.FindControl("ConID");
        Session["CID_A"] = hdn_CID.Value.ToString();
        //Response.Redirect("SupportView.aspx", false);
       
        Response.Redirect("EditSupportView.aspx", false); 
    }

    protected void grd_Search_DataBound(object sender, EventArgs e)
    {
        GridView gvProducts = (GridView)sender;

        #region Merge Cell
        for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvProducts.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvProducts.Rows[rowIndex + 1];

            Label lblPrd = (Label)gvRow.FindControl("CID");
            Label lblPrdPrev = (Label)gvPreviousRow.FindControl("CID");
            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[0].RowSpan = 2;
                    gvRow.Cells[1].RowSpan = 2;
                    gvRow.Cells[8].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
                    gvRow.Cells[8].RowSpan = gvPreviousRow.Cells[8].RowSpan + 1;
                }
                gvPreviousRow.Cells[0].Visible = false;
                gvPreviousRow.Cells[1].Visible = false;
                gvPreviousRow.Cells[8].Visible = false;
            }

            Label lblBOE = (Label)gvRow.FindControl("BOE");
            Label lblBOEPrev = (Label)gvPreviousRow.FindControl("BOE");
            if (lblPrd.Text == lblPrdPrev.Text && lblBOE.Text == lblBOEPrev.Text)
            {
                if (gvPreviousRow.Cells[2].RowSpan < 2)
                {
                    gvRow.Cells[2].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[2].RowSpan = gvPreviousRow.Cells[2].RowSpan + 1;

                }

                gvPreviousRow.Cells[2].Visible = false;
            }

            Label lblIMP = (Label)gvRow.FindControl("IMP");
            Label lblIMPPrev = (Label)gvPreviousRow.FindControl("IMP");
            if (lblPrd.Text == lblPrdPrev.Text && lblIMP.Text == lblIMPPrev.Text)
            {
                if (gvPreviousRow.Cells[3].RowSpan < 2)
                {
                    gvRow.Cells[3].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[3].RowSpan = gvPreviousRow.Cells[3].RowSpan + 1;

                }

                gvPreviousRow.Cells[3].Visible = false;
            }

            Label lblCNT = (Label)gvRow.FindControl("CNT");
            Label lblCNTPrev = (Label)gvPreviousRow.FindControl("CNT");
            if (lblPrd.Text == lblPrdPrev.Text && lblCNT.Text == lblCNTPrev.Text)
            {
                if (gvPreviousRow.Cells[4].RowSpan < 2)
                {
                    gvRow.Cells[4].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;

                }

                gvPreviousRow.Cells[4].Visible = false;
            }

            Label lblCHA = (Label)gvRow.FindControl("CHA");
            Label lblCHAPrev = (Label)gvPreviousRow.FindControl("CHA");
            if (lblPrd.Text == lblPrdPrev.Text && lblCHA.Text == lblCHAPrev.Text)
            {
                if (gvPreviousRow.Cells[5].RowSpan < 2)
                {
                    gvRow.Cells[5].RowSpan = 2;

                }
                else
                {
                    gvRow.Cells[5].RowSpan = gvPreviousRow.Cells[5].RowSpan + 1;

                }

                gvPreviousRow.Cells[5].Visible = false;
            }

        }
        #endregion
    }

    public string Highlight(string InputTxt)
    {
        string Search_Str = txt_Search.Text.ToString();

        // Setup the regular expression and add the Or operator.

        Regex RegExp = new Regex(Search_Str.Replace(" ", "|").Trim(),

        RegexOptions.IgnoreCase);



        // Highlight keywords by calling the 

        //delegate each time a keyword is found.

        return RegExp.Replace(InputTxt,

        new MatchEvaluator(ReplaceKeyWords));



        // Set the RegExp to null.

        RegExp = null;



    }

    public string ReplaceKeyWords(Match m)
    {
        return "<span class=highlight>" + m.Value + "</span>";
    }

}

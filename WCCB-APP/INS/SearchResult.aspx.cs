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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using InspectionOfficer;
using System.Text.RegularExpressions;


public partial class AO_SearchResult : System.Web.UI.Page
{
    string Stype, Squery = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            try
            {
                Stype = Request.QueryString["Stype"].ToString();
                Squery = Request.QueryString["Squery"].ToString();
                drp_Search.SelectedValue = Stype;
                txt_Search.Text = Squery;
                SetValues();
            }
            catch (Exception)
            {


            }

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
    void SetValues()
    {
  
        Stype = drp_Search.SelectedValue.ToString();
        Squery = txt_Search.Text;
        string ConsignmentID = "", IECode = "", ImpName = "", Country = "", Product = "", HSCode = "", BOE = "", CHA = "", NOC = "", sampleid = ""; ;
        if (Stype == "CID")
        {
            ConsignmentID = Squery;
        }

        else if (Stype == "SMP")
        {
            sampleid = Squery;
        }
        else if (Stype == "IEC")
        {
            IECode = Squery;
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
        else if (Stype == "CHA")
        {
            CHA = Squery;
        }
        else if (Stype == "NOC")
        {
            NOC = Squery;
        }

        Search(ConsignmentID, sampleid, IECode, ImpName, Country, Product, HSCode, BOE, CHA,NOC);

    }
    void Search(string ConsignmentID, string Sampleid, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA,string NOC)
    {
        /// <summary>
        /// Purpose                     : To search the different status of the application in master search.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2012
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            string InspId = Session["InspOfficerID"].ToString();
            client.Open();
            DataSet ds = client.Search("0",ConsignmentID,Sampleid, IECode, ImpName, Country, Product, HSCode, BOE, CHA,NOC, InspId);

            if (ds.Tables[0].Rows.Count > 0)
            {
               
                //**************Add/Modify by Jitendra as on 08.10.2015**********************//
                DataTable dt = new DataTable();
                DataTable dta = new DataTable();
                dta = ds.Tables[0];
                dt.Columns.AddRange(new DataColumn[5] { new DataColumn("C"), new DataColumn("CID"), new DataColumn("CNT"), new DataColumn("APLCNT"), new DataColumn("APPTYPE") });
                foreach (DataRow dtRow in dta.Rows)
                {

                    string field1 = "", field2 = "", field3 = "", field4 = "", field5 = "";
                    
                    foreach (DataColumn dc in dta.Columns)
                    {

                        if (dc.ToString() == "C")
                        {
                            field1 = dtRow[dc].ToString();
                        }
                        if (dc.ToString() == "CID")
                        {
                            field2 = dtRow[dc].ToString();
                        }
                        if (dc.ToString() == "APLCNT")
                        {
                            field4 = dtRow[dc].ToString();

                        }
                        if (dc.ToString() == "CNT")
                        {
                            field3 = dtRow[dc].ToString();

                        }
                        if (dc.ToString() == "APPTYPE")
                        {
                            field5 = dtRow[dc].ToString();
                            if (field1 != "" && field2 != "" && field3 != "" && field5!="")
                            {
                                dt.Rows.Add(field1, field2, field3, field4, field5 );
                            }
                        }



                    }
                }

                DataTable dtMain = RemoveDuplicateRows(dt, "C");
                Session["PRDDetails"] = ds.Tables[0];
                grd_Search.DataSource = dtMain;
                grd_Search.DataBind();
                //*****************************End************************************************//
                grd_Search.Visible = true;
                lblMsg.Visible = false;
            }
            else { grd_Search.Visible = false; lblMsg.Visible = true; }
            client.Close();
            lbl_Result.Text = "Displaying search result(s) for " + txt_Search.Text.ToUpper() + " " + "in" + " " + drp_Search.SelectedItem.Text.ToUpper();
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_Result.Text = "Displaying search result(s) for " + txt_Search.Text.ToUpper() + " " + "in" + " " + drp_Search.SelectedItem.Text.ToUpper();
        }
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        Stype = drp_Search.SelectedValue.ToString();
        Squery = txt_Search.Text;
        SetValues();
    }
    
    protected void grd_Search_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Search.PageIndex = e.NewPageIndex;
        SetValues();
    }
    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grd.FindControl("ConID");
        Session["CID_A"] = hdn_CID.Value.ToString();
        //***************Added By Jitendra as on 12.10.2015***************************//
       // Response.Redirect("AppView.aspx", false);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('AppView.aspx');", true);
        //**********************End**************************************************//
        
    }
    public string Highlight(string InputTxt)
    {
        string Search_Str = txt_Search.Text.ToString();
        Regex RegExp = new Regex(Search_Str.Replace(" ", "|").Trim(),
         RegexOptions.IgnoreCase);
         return RegExp.Replace(InputTxt,
         new MatchEvaluator(ReplaceKeyWords));
        RegExp = null;



    }

    public string ReplaceKeyWords(Match m)
    {
        return "<span class=highlight>" + m.Value + "</span>";
    }
    #region******************Added By Jitendra as on 08.10.2015**********************************//
    public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
    {
        Hashtable hTable = new Hashtable();
        ArrayList duplicateList = new ArrayList();
        foreach (DataRow dtRow in dTable.Rows)
        {
            if (hTable.Contains(dtRow[colName]))
                duplicateList.Add(dtRow);
            else
                hTable.Add(dtRow[colName], string.Empty);
        }
        foreach (DataRow dtRow in duplicateList)
            dTable.Rows.Remove(dtRow);
        return dTable;
    }

    protected void grd_Search_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("ConID");

            string expression = "C = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["PRDDetails"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn PNOC_STATUS = new DataColumn("PNOC_STATUS");
            dt.Columns.Add(PNOC_STATUS);
          
            DataColumn STT = new DataColumn("STT");
            dt.Columns.Add(STT);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["PRD"].ToString(),
                       foundrows[i]["PNOC_STATUS"].ToString(),
                    foundrows[i]["STT"].ToString());
            }

            Products.DataSource = dt;
            Products.DataBind();
        }

    }
    #endregion

}

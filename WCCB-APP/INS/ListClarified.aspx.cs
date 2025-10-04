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
using FSSAI_Officer;

public partial class INS_ListClarified : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFrmDate = "", BOEToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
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
            GetClarifiedApps();
            dir = 1;
        }
        
    }
    void GetClarifiedApps()
    {

        /// <summary>
        /// Purpose                     : To get the List Of clarified Application(s) .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            DataSet ds = client.BindAmenedAppListForProcess(Session["InspOfficerID"].ToString());
            client.Close();
            if (ds.Tables.Count > 0)// created by nandan rai (09/09/2015) if condition
            {
                Sflag = true;
                if (ds.Tables.Count > 1)// created by nandan rai (09/09/2015) if condition
                {
                    Session["PRDDetails"] = ds.Tables[1];
                }
                // created by nandan rai (09/09/2015)
                Session["Shorting"] = ds.Tables[0];
                // end nandan rai
                if (!string.IsNullOrEmpty(Convert.ToString(Session["Shorting"])))
                {
                    DataTable shortable = (DataTable)Session["Shorting"];
                    DataView asctable = new DataView(shortable);
                    if (DllShorting.SelectedItem.Value == "1")
                    {
                        asctable.Sort = "DateOfApplication ASC";
                        grd_AllClarified.DataSource = asctable;
                        grd_AllClarified.DataBind();
                    }
                    if (DllShorting.SelectedItem.Value == "2")
                    {
                        asctable.Sort = "DateOfApplication DESC";
                        grd_AllClarified.DataSource = asctable;
                        grd_AllClarified.DataBind();
                    }
                    if (DllShorting.SelectedItem.Value == "3")
                    {
                        asctable.Sort = "DateOfClarified asc";
                        grd_AllClarified.DataSource = asctable;
                        grd_AllClarified.DataBind();

                    }
                    if (DllShorting.SelectedItem.Value == "4")
                    {
                        asctable.Sort = "DateOfClarified DESC";
                        grd_AllClarified.DataSource = asctable;
                        grd_AllClarified.DataBind();

                    }
                }
                else
                {
                    grd_AllClarified.DataBind();
                }
                //end nandan rai
                //grd_AllClarified.DataSource = ds.Tables[0];
                //grd_AllClarified.DataBind();
                if (ds.Tables.Count > 2) // created by nandan rai (09/09/2015) if condition
                {
                    drpSrchSourceCountry.DataSource = ds.Tables[2];
                    drpSrchSourceCountry.DataValueField = "Country_Code";
                    drpSrchSourceCountry.DataTextField = "Country_Name";
                    drpSrchSourceCountry.DataBind();

                    drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void grd_AllClarified_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    GridView Products = (GridView)e.Row.FindControl("grd_Products");
            //    HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            //    string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            //    DataRow[] foundrows;
            //    DataTable dtDet = (DataTable)Session["PRDDetails"];
            //    foundrows = dtDet.Select(expression);
            //    DataTable dt = new DataTable();

            //    DataColumn IMP = new DataColumn("IMP");
            //    dt.Columns.Add(IMP);

            //    DataColumn BOE = new DataColumn("BOE");
            //    dt.Columns.Add(BOE);

            //    DataColumn BOED = new DataColumn("BOED");
            //    dt.Columns.Add(BOED);

            //    DataColumn PRD = new DataColumn("PRD");
            //    dt.Columns.Add(PRD);

            //    DataColumn HS = new DataColumn("HS");
            //    dt.Columns.Add(HS);

            //    for (int i = 0; i < foundrows.Length; i++)
            //    {
            //        dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString());
            //    }

            //    Products.DataSource = dt;
            //    Products.DataBind();
            //}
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
    protected void grd_AllClarified_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllClarified.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            GetClarifiedApps();
        }
        else
        {
            Search();
        }
    }
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppIDL");
        Label Labl_PADR = (Label)row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR
        //-Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR
        Session["LPADR"] = Labl_PADR.Text;
        // End Nandan Rai
        Session["CID_A"] = hdnAppID.Value;
        Response.Redirect("../INS/PrcAmmended.aspx");

    }
    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To make the inactive of the  Application(s). 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppIDL");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "63";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            GetClarifiedApps();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the list of clarified Application(s). 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text.Trim() == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
        {
            Todate = "";
        }

        else
        {
            Todate = txtSrchTDate.Text;
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }

        if (txtBOES.Text == "6788XXX")
        {
            BOES = "";
        }
        else
        {
            BOES = txtBOES.Text.Trim();
        }

        if (txtIECODS.Text == "0306001XXX")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text.Trim();
        }
        if (txtBOEFrmDate.Text == "DD/MM/YYYY")
        {
            BOEFrmDate = "";
        }
        else
        {
            BOEFrmDate = txtBOEFrmDate.Text;
        }
        if (txtBOEToDate.Text == "DD/MM/YYYY")
        {
            BOEToDate = "";
        }
        else
        {
            BOEToDate = txtBOEToDate.Text;
        }

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.BOE = BOES;
        MyProp.IECode = IECODES;
        MyProp.BOEFromDate = BOEFrmDate;
        MyProp.BOEToDate = BOEToDate;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        // Added By nandan Rai date(20/01/2016)  for search PADR 
        MyProp.PADR = Ddl_PADR.SelectedValue;
        // End Nandan Rai

        try
        {
            client.Open();
            DataSet ds = client.BindAmenedAppListForProcessSearch(MyProp);
            client.Close();
            Sflag = false;

            Session["PRDDetails"] = ds.Tables[1];
            grd_AllClarified.DataSource = ds.Tables[0];
            grd_AllClarified.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        GetClarifiedApps();
        ResetSearch();
    }

    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset All search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtBOEFrmDate.Text = "";
        txtBOES.Text = "";
        txtBOEToDate.Text = "";
        txtIECODS.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
    }
    protected void grd_AllClarified_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            GetClarifiedApps();
        }
        else
        {
            Search();
        }
        DataTable ds = ((DataView)grd_AllClarified.DataSource).Table;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            grd_AllClarified.DataSource = dvSortedView;
            grd_AllClarified.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }

    //Created by nandan rai (09/09/2015)
    protected void DllShorting_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetClarifiedApps();
    }
    // end nandan rai
    // Added By nandan Rai date(20/01/2016)  for search PADR 
    protected void Ddl_PADR_SelectedIndexChanged(object sender, EventArgs e)
    {
        Search();
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("ListClarified.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID1");
        BindAmenedAppListForProcessDetails(hdnAppID.Value);
    }

    void BindAmenedAppListForProcessDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindAmenedAppListForProcessDetails(Session["InspOfficerID"].ToString(), ConignmentID);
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

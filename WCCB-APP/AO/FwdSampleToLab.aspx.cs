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
using System.Globalization;
using FSSAI_Officer;

public partial class AO_FwdSampleToLab : System.Web.UI.Page
{
    static int dir;
    string portID;
    DataTable DTLab = new DataTable();
    DataTable DTTests = new DataTable();
    int result, count = 0;
    string[] ConsID;

    string Tests = string.Empty;

    string ConID = "", SCountry = "", AppliedBy = "", InspName = "";
    static bool Sflag;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["AOID"] != null)
        {
            portID = Session["PortID"].ToString();
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
        }

        if (!IsPostBack)
        {
            GetRecords();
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

    protected void grd_ListAppsFWDLAB_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO NEXT PAGE OF THE LIST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        grd_ListAppsFWDLAB.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            GetRecords();
        }
        else
        {
            Search();
        }
    }
    protected void grd_ListAppsFWDLAB_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnAppIDL");
            HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnITEM");
            GridView grd_SamplesDet = (GridView)e.Row.FindControl("grd_SamplesDet");
            //HiddenField hdnCFSLoc = (HiddenField)e.Row.FindControl("hdnCFS");
            DataTable dt = new DataTable();
            DataTable dtDet = (DataTable)Session["SamDetails"];
            DataRow[] foundrows = dtDet.Select(" CID = '" + hdnApp.Value + "'");// + "'AND CFSLocation='"+hdnCFSLoc.Value+"'");

            //DataColumn CFS = new DataColumn("CFS");
            //dt.Columns.Add(CFS);

            DataColumn INS = new DataColumn("INS");
            dt.Columns.Add(INS);

            DataColumn SAM = new DataColumn("SAM");
            dt.Columns.Add(SAM);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn BOE = new DataColumn("BillofEntry");
            dt.Columns.Add(BOE);

            // added by mansi for VI report 
            DataColumn VIrpt = new DataColumn("Doc");
            dt.Columns.Add(VIrpt);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["INS"].ToString(), foundrows[i]["SAM"].ToString(), foundrows[i]["PRD"].ToString(),
                    foundrows[i]["BillofEntry"].ToString()
                    , foundrows[i]["Doc"].ToString() // Added by mansi for VI report 

                 );
            }
            grd_SamplesDet.DataSource = dt;
            grd_SamplesDet.DataBind();
        }
    }

    protected void lnk_ViewApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnAppIDL");
        HiddenField hdnCFSLoc = (HiddenField)Grow.FindControl("hdnCFS");
        Session["CID_A"] = hdnCID.Value.ToString();
        //Session["VICFSLoc"] = hdnCFSLoc.Value;
        Response.Redirect("FwdSampleToLabIn.aspx",false);
    }

    void GetRecords()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE FORWARDED TO LAB.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        ER1.Visible = false;
        lbl_ER1.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSampleListForSumissionToLab(Session["AOID"].ToString());
            client.Close();
            grd_ListAppsFWDLAB.DataSource = ds.Tables[0];
            Session["SamDetails"] = ds.Tables[1];
            DTLab = ds.Tables[2];
            DTTests = ds.Tables[3];
            grd_ListAppsFWDLAB.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[4];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception Ex)
        {
            ER1.Visible = true;
            lbl_ER1.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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

    //protected void btn_Submit_Click(object sender, EventArgs e)
    //{
    //    if (ValidateForm())
    //    {
    //        SubmitToLab();
    //        if (result == 1)
    //        {
    //            GetRecords();
    //            SC_DIV1.Visible = true;
    //            lbl_Success1.Text = "SAMPLES FORWARDED TO Lab";
    //            //lbl_Success.Text = "SAMPLES FORWARDED TO " + Session["Lab"].ToString().ToUpper();
    //            Session.Remove("Lab");
    //            MPE1.Show();
    //        }
    //        else if (result == 2)
    //        {
    //            Row_Process1.Visible = true;
    //            //ER1.Visible = true;
    //            MPE1.Show();
    //            //lbl_ER1.Text = "System is unable to find the Laboratory for the consignment.";
    //        }
    //    }
    //}

    //void SubmitToLab()
    //{
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();

    //    try
    //    {
    //        if (Session["myTestToPerform"] != null)
    //            Session.Remove("myTestToPerform");
    //        DataTable dtTest = new DataTable("TestToPerform");
    //        int TotSample = 0;
    //        DataColumn TestToPerform = new DataColumn("TestToPerform1", typeof(string));
    //        dtTest.Columns.Add(TestToPerform);

    //        Session["myTestToPerform"] = dtTest;

    //        foreach (GridViewRow Grow in grd_ListAppsFWDLAB.Rows)
    //        {
    //            CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //            if (chk.Checked == true)
    //            {
    //                GridView grd_Sample = (GridView)Grow.FindControl("grd_SamplesDet");
    //                TotSample += grd_Sample.Rows.Count;
    //            }
    //        }

    //        string[] ConsID = new string[TotSample];
    //        string[] SamID = new string[TotSample];

    //        int index = 0;
    //        foreach (GridViewRow Grow in grd_ListAppsFWDLAB.Rows)
    //        {
    //            CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //            if (chk.Checked == true)
    //            {
    //                GridView grd_Sample = (GridView)Grow.FindControl("grd_SamplesDet");
    //                foreach (GridViewRow Grow1 in grd_Sample.Rows)
    //                {
    //                    Label lbl_Sample = (Label)Grow1.FindControl("lbl_SampleID");
    //                    ConsID[index] = chk.ToolTip;
    //                    SamID[index++] = lbl_Sample.Text;
    //                }
    //            }
    //        }
    //        DataSet dsTest = new DataSet();
    //        dsTest.Tables.Add(dtTest.Copy());
    //        string xmlTesttoPerform = dsTest.GetXml();

    //        //Session["MyConID"] = ConsID;
    //        client.Open();
    //        int j = client.ForwardSampleInBulk_toLab1(portID, SamID, ConsID, drp_DispatchMode1.SelectedItem.Text, txt_DispatchDT1.Text, Session["AOID"].ToString(), xmlTesttoPerform, txt_Remarks1.Text);
    //        client.Close();

    //        BindAssignedLab(ConsID);


    //        if (j == 0)
    //        {
    //            result = 2;
    //        }
    //        else
    //        {
    //            result = 1;
    //        }
    //    }

    //    catch (Exception Ex)
    //    {
    //        result = 2;
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();
    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}

    //bool ValidateForm()
    //{
    //    /// <summary>
    //    /// Purpose                     : VARIOUS VALIDATIONS
    //    /// Created by                  : MUKESH KUMAR
    //    /// Created on                  : SEP 2012
    //    /// Modification History        : 
    //    /// Modification History        : Comments Added by MUKESH on 25-09-2012
    //    /// </summary>
    //    bool flag1 = false;
    //    bool flag = true;
    //    ER1.Visible = false;
    //    lbl_ER1.Text = "";
    //    foreach (GridViewRow Grow in grd_ListAppsFWDLAB.Rows)
    //    {
    //        CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //        if (chk.Checked == true)
    //        {
    //            flag1 = true;
    //        }
    //    }

    //    if (flag1 == true)
    //    {
    //        if (drp_DispatchMode1.SelectedIndex == 0)
    //        {
    //            flag = false;
    //            ER1.Visible = true;
    //            lbl_ER1.Text = "PLEASE SELECT MODE OF DISPATCH FROM THE LIST.";
    //        }
    //    }
    //    else
    //    {
    //        flag = false;
    //        ER1.Visible = true;
    //        lbl_ER1.Text = "SELECT ATLEAST ONE APPLICATION TO PROCESS.";
    //    }
    //    return flag;
    //}

    //protected void btnCancel_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect("MyHome.aspx");
    //}


    //protected void GV_Lab_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    GV_Lab.PageIndex = e.NewPageIndex;
    //    BindAssignedLab(ConsID);
    //}

    //protected void imgBtnClose_Click(object sender, EventArgs e)
    //{

    //    MPE1.Hide();
    //}
    //public void BindAssignedLab(string[] ConsID)
    //{
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    try
    //    {
    //        client.Open();
    //        DataSet ds = client.BindAssignedLab(ConsID);
    //        client.Close();

    //        if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
    //        {
    //            GV_Lab.DataSource = ds.Tables[0];
    //            GV_Lab.DataBind();
    //            GV_Lab.Visible = true;
    //            tr_GV_Lab.Visible = true;
    //            GV_NLab.DataSource = ds.Tables[1];
    //            GV_NLab.DataBind();
    //            GV_NLab.Visible = true;
    //            tr_GV_NLab.Visible = true;
    //        }
    //        else
    //        {
    //            GV_Lab.Visible = false;
    //            tr_GV_Lab.Visible = false;
    //            GV_NLab.Visible = false;
    //            tr_GV_NLab.Visible = false;
    //        }
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //            lblMsgLab.Text = "";
    //            GV_Lab.DataSource = ds.Tables[0];
    //            GV_Lab.DataBind();
    //            GV_Lab.Visible = true;
    //            tr_GV_Lab.Visible = true;
    //        }
    //        else
    //        {
    //            GV_Lab.Visible = false;
    //            tr_GV_Lab.Visible = false;
    //            //lblMsgLab.Text = "Unable to retrieve data at this time, Please check assigned lab names on 'List Of Samples Forwarded To Lab' page.";
    //        }

    //        if (ds.Tables[1].Rows.Count > 0)
    //        {
    //            GV_NLab.DataSource = ds.Tables[1];
    //            GV_NLab.DataBind();
    //            GV_NLab.Visible = true;
    //            tr_GV_NLab.Visible = true;
    //        }
    //        else
    //        {
    //            GV_NLab.Visible = false;
    //            tr_GV_NLab.Visible = false;
    //            //lblMsgNLab.Text = "Unable to retrieve data at this time, Please check assigned lab names on 'List Of Samples Forwarded To Lab' page.";
    //        }

    //    }
    //    catch (Exception Ex)
    //    {
    //        ER.Visible = true;
    //        lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();
    //    }
    //    finally
    //    {
    //        //GetRecords();
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}

    //////////////////////////////
    protected void grd_ListAppsFWDLAB_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            GetRecords();
        }
        else
        {
            Search();
        }
       
        DataTable ds = (DataTable)grd_ListAppsFWDLAB.DataSource;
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

            grd_ListAppsFWDLAB.DataSource = dvSortedView;
            grd_ListAppsFWDLAB.DataBind();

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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE FORWARDED TO LAB(After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAIProperty MyProp = new FSSAIProperty();
        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text;
        }
        if (txtInspName.Text == "CFS Location" || txtInspName.Text == "")
        {
            InspName = "";
        }
        else
        {
            InspName = txtInspName.Text;
        }

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }
        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
          
        }

      

        MyProp.ConsignmentID = ConID.Trim();
        MyProp.Country = SCountry.Trim() ;
        MyProp.Inspector = InspName.Trim();
        MyProp.AppliedBy = AppliedBy.Trim() ;
        MyProp.AOID = Session["AOID"].ToString();
       
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindSampleListForSumissionToLabSearch(MyProp);
            client.Close();
            Session["SamDetails"] = ds.Tables[1];
            DTLab = ds.Tables[2];
            DTTests = ds.Tables[3];

            grd_ListAppsFWDLAB.DataSource = ds.Tables[0];
            grd_ListAppsFWDLAB.DataBind();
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
        GetRecords();
        Reset();
    }
    void Reset()
    {
        /// <summary>
        /// Purpose                     : This Function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtAppliedBy.Text = "";
        txtInspName.Text = "";
        TxtBOE.Text = "";
    }
    protected void grd_ListAppsFWDLAB_DataBound(object sender, EventArgs e)
    {
        //GridView gvProducts = (GridView)sender;

        //#region Merge Cell
        //for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        //{
        //    GridViewRow gvRow = gvProducts.Rows[rowIndex];
        //    GridViewRow gvPreviousRow = gvProducts.Rows[rowIndex + 1];

        //    Label lblCID = (Label)gvRow.FindControl("lbl_CID");
        //    Label lblCIDPrev = (Label)gvPreviousRow.FindControl("lbl_CID");
            
        //    if (lblCID.Text == lblCIDPrev.Text)
        //    {
        //        if (gvPreviousRow.Cells[1].RowSpan < 2)
        //        {
        //            gvRow.Cells[0].RowSpan = 2;
        //            gvRow.Cells[1].RowSpan = 2;
        //            gvRow.Cells[2].RowSpan = 2;
        //            gvRow.Cells[3].RowSpan = 2;
        //            gvRow.Cells[4].RowSpan = 2;
        //            gvRow.Cells[5].RowSpan = 2;
        //            gvRow.Cells[6].RowSpan = 2;
        //            gvRow.Cells[7].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
        //            gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
        //            gvRow.Cells[2].RowSpan = gvPreviousRow.Cells[2].RowSpan + 1;
        //            gvRow.Cells[3].RowSpan = gvPreviousRow.Cells[3].RowSpan + 1;
        //            gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;
        //            gvRow.Cells[5].RowSpan = gvPreviousRow.Cells[5].RowSpan + 1;
        //            gvRow.Cells[6].RowSpan = gvPreviousRow.Cells[6].RowSpan + 1;
        //            gvRow.Cells[7].RowSpan = gvPreviousRow.Cells[6].RowSpan + 1;
        //        }
        //        gvPreviousRow.Cells[0].Visible = false;
        //        gvPreviousRow.Cells[1].Visible = false;
        //        gvPreviousRow.Cells[2].Visible = false;
        //        gvPreviousRow.Cells[3].Visible = false;
        //        gvPreviousRow.Cells[4].Visible = false;
        //        gvPreviousRow.Cells[5].Visible = false;
        //        gvPreviousRow.Cells[6].Visible = false;
        //        gvPreviousRow.Cells[7].Visible = false;
        //    }

        //}
        //#endregion
    }

// added by mansi for VI report
    protected void grd_SamplesDet_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //***Added by mansi for VI Report ********/

                HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
                HyperLink lnkDoc = (HyperLink)e.Row.FindControl("lnkDoc");
                if (!string.IsNullOrEmpty(hdnDoc.Value))
                {
                    lnkDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDoc.Value;
                }
                else
                {
                    lnkDoc.Text = "N/A";
                }
                // ***************/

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

}

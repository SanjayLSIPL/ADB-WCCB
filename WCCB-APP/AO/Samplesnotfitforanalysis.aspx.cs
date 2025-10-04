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
using InspectionOfficer;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class AO_Samplesnotfitforanalysis : System.Web.UI.Page
{

    static int dir;
    DataSet ds;
    string ConID = "", HSCode = "", AppliedBy = "", InspName = "";
    static bool Sflag;
    DateTime fromTm;
    DateTime toTm;
    DataTable dt = new DataTable();

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        } 
        Page.MaintainScrollPositionOnPostBack = true; 
        if (Session["USERTYPE"] == null)
            Response.Redirect("~/Default.aspx");
        if (Session["USERTYPE"] == null)
            Response.Redirect("~/Default.aspx");
        if (!Page.IsPostBack)
        {
            BindSampleForSumissionToLab();
            BindInspector();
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
    private void BindInspector()
    {
        /// <summary>
        /// Purpose                     : To bind the List of Inspector(s) Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                drp_Inspectors.DataSource = ds.Tables[0];
                drp_Inspectors.DataTextField = "INS";
                drp_Inspectors.DataValueField = "INID";
                drp_Inspectors.DataBind();
                drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));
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
        }


    }
    void BindSampleForSumissionToLab()
    {
        /// <summary>
        /// Purpose                     : To bind the List of Application(s) which sample Not Fit by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            Sflag = true;
            client.Open();
            ds = client.BindSampleNotFitForAnalysis(Session["AOID"].ToString());
            client.Close();

            Session["dtData"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
            if (GV_Sample.Rows.Count == 0)
            {
                pnl.Visible = false;
            }
            else
            {
                pnl.Visible = true;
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
    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");
            HiddenField hdninspectorid = (HiddenField)e.Row.FindControl("hdninspectorid");

            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnAppID");
            HiddenField HdnCFSLocation = (HiddenField)e.Row.FindControl("HdnCFSLocation");
            //HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");

            DataTable dtData = (DataTable)Session["dtData"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = dtData.Select(" AppID = '" + hdnApp.Value + "' AND CFSLocation = '" + HdnCFSLocation.Value + "' ");
            DataColumn SPrd = new DataColumn("Prd");
            dt.Columns.Add(SPrd);

            DataColumn dcSamID = new DataColumn("SamID");
            dt.Columns.Add(dcSamID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);

            DataColumn dcContainer = new DataColumn("Container");
            dt.Columns.Add(dcContainer);

            DataColumn conid = new DataColumn("AppID");
            dt.Columns.Add(conid);

            DataColumn ItemCode = new DataColumn("ItemCode");
            dt.Columns.Add(ItemCode);

            DataColumn CFSLocation = new DataColumn("CFSLocation");
            dt.Columns.Add(CFSLocation);

            DataColumn LABID = new DataColumn("LABID");
            dt.Columns.Add(LABID);

            DataColumn SecSample = new DataColumn("SecSample");
            dt.Columns.Add(SecSample);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["Prd"].ToString(),foundrows[i]["SamID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["Container"].ToString(),
                  foundrows[i]["AppID"].ToString(), foundrows[i]["ItemCode"].ToString(), foundrows[i]["CFSLocation"].ToString(), foundrows[i]["LABID"].ToString(), foundrows[i]["SecSample"].ToString());
            }

            GV_SampleDetails.DataSource = dt;
            GV_SampleDetails.DataBind();

        }
    }

    protected void GV_SampleDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnSecSample");
            LinkButton LinkButton1 = (LinkButton)e.Row.FindControl("LinkButton1");
            Label lbl = (Label)e.Row.FindControl("lbl");
            if (!string.IsNullOrEmpty(hdnApp.Value))
            {
                LinkButton1.Visible = false;
                lbl.Visible = false;
            }
            else
            {
                LinkButton1.Visible = true;
                lbl.Visible = true;
            }

        }
    }

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppIDL");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "67";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindSampleForSumissionToLab();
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
    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Sample.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindSampleForSumissionToLab();
        }
        else
        {
            Search();
        }
    }
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        Session["CID_A"] = hdnAppID.Value;
        Response.Redirect("AppView.aspx");
    }
    protected void GV_Sample_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            BindSampleForSumissionToLab();
        }
        else
        {
            Search();
        }

      
        DataTable ds = (DataTable)GV_Sample.DataSource;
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

            GV_Sample.DataSource = dvSortedView;
            GV_Sample.DataBind();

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
        /// Purpose                     : To search the List of Application(s) which sample Not Fit by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        FSSAIProperty MyProp = new FSSAIProperty();

        DataSet ds = new DataSet();
        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (txtHSCode.Text == "" || txtHSCode.Text == "010511XX")
        {
            HSCode = "";
        }
        else
        {
            HSCode = txtHSCode.Text;
        }
        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text;
        }
        if (txtInspName.Text == "Inspector Name" || txtInspName.Text == "")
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
        MyProp.HSCodePrdct = HSCode.Trim();
        MyProp.Inspector = InspName.Trim();
        MyProp.AppliedBy = AppliedBy.Trim();
        MyProp.AOID = Session["AOID"].ToString();

        try
        {
            Sflag = false;
            client.Open();
            ds = client.BindSampleNotFitForAnalysisSearch(MyProp);
            client.Close();

            Session["dtData"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();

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
        BindSampleForSumissionToLab();
        Reset();
    }
    void Reset()
    {
        txtConsignmentID.Text = "";
        txtHSCode.Text = "";
        txtAppliedBy.Text = "";
        txtInspName.Text = "";
        TxtBOE.Text = "";
    }

    #region --- Start  [AO Seek Rejected Recommedation Clarification from Inspector] -----

    protected void lnk_Process_Click(object sender, EventArgs e)
    {

        LinkButton linkProcess = (LinkButton)sender;
        GridViewRow row = (GridViewRow)linkProcess.NamingContainer;
        HiddenField hdnConsignmentid = row.FindControl("hdnConsignmentid") as HiddenField;
        HiddenField hdnItemcode = row.FindControl("hdnItemcode") as HiddenField;
        HiddenField lblCFSLoc = (HiddenField)row.FindControl("hdncfs");

        Session["App_ID"] = hdnConsignmentid.Value;
        Session["CID_A"] = hdnConsignmentid.Value;
        Session["VICFSLoc"] = lblCFSLoc.Value;
        Session["ItemCdRej"] = hdnItemcode.Value;
        Session["Product"] = row.Cells[1].Text;
        Response.Redirect("NotFitNCC.aspx");

    }

    private int AssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy)
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        int i = 0;
        try
        {

            Client.Open();
            i = Client.AssignInspector(ConsignmentId, Itemcode, CFSLocation, Inspector, AppointFromDateTime, AppointToDateTime, Remark, AppointmentType, CreatedBy);
            Client.Close();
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

        return i;
    }



    protected void gridDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
            if (hypDoc.NavigateUrl == "")
            {
                hypDoc.NavigateUrl = "";
                hypDoc.Text = "N/A";
            }
            else
            {
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
            }



        }

    }

    


    protected void btnAssign_Click(object sender, EventArgs e)
    {

        DataColumn Consignmentid = new DataColumn("Consignmentid");
        dt.Columns.Add(Consignmentid);

        DataColumn CFS = new DataColumn("CFS");
        dt.Columns.Add(CFS);

        DataColumn Product = new DataColumn("Product");
        dt.Columns.Add(Product);

        string FromTime1 = "";
        string ToTime1 = "";

        if (ValidateForm())
        {
            string Consignmentids = "";
            string Itemcodes = "";
            string CfsLocations = "";

            foreach (GridViewRow row in GV_Sample.Rows)
            {
                GridView gv = row.FindControl("GV_SampleDetails") as GridView;

                foreach (GridViewRow childrow in gv.Rows)
                {
                    CheckBox chk = childrow.FindControl("chk_Select") as CheckBox;
                    if (chk.Checked == true)
                    {
                        HiddenField hdnConsignmentid = childrow.FindControl("hdnConsignmentid") as HiddenField;
                        HiddenField hdnItemcode = childrow.FindControl("hdnItemcode") as HiddenField;
                        HiddenField lblCFSLoc = (HiddenField)childrow.FindControl("hdncfs");
                        string product = childrow.Cells[1].Text;

                        Consignmentids = Consignmentids + hdnConsignmentid.Value.ToString() + ",";
                        Itemcodes = Itemcodes + hdnItemcode.Value.ToString() + ",";
                        CfsLocations = CfsLocations + lblCFSLoc.Value + ",";
                        dt.Rows.Add(hdnConsignmentid.Value, lblCFSLoc.Value, product);
                    }
                }

            }


            string[] SplitAppIds = Consignmentids.Split(',');
            string[] SplitItemCodeIds = Itemcodes.Split(',');
            string[] SplitCfsLocations = CfsLocations.Split(',');
            int j = 0;
            for (int i = 0; i < SplitAppIds.Length; i++)
            {
                if (!string.IsNullOrEmpty(SplitAppIds[i]))
                {

                    FromTime1 = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
                    ToTime1 = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;
                    string AppDate = txt_AppntDT.Text.ToString();

                    DateTimeFormatInfo format1 = new DateTimeFormatInfo();

                    format1.ShortDatePattern = "dd-MM-yyyy";

                    string AppDatefrmTime = AppDate + " " + FromTime1;
                    string AppDateToTime = AppDate + " " + ToTime1;

                    AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
                    AppointmentToDate = DateTime.Parse(AppDateToTime, format1);
                    j = AssignInspector(SplitAppIds[i].ToString(), SplitItemCodeIds[i].ToString(), SplitCfsLocations[i].ToString(), drp_Inspectors.SelectedValue.ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), txt_Remarks.Text, "N", Session["AOID"].ToString());

                 }

            }

            if (j == 1)
            {
                SC_DIV.Visible = true;
                ER.Visible = false;
                ViewState["INS"] = drp_Inspectors.Text;
                ViewState["Date"] = txt_AppntDT.Text;
                lbl_Success.Text = "Selected Application(s) have been Re-assigned Successfully";

                string Msg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    Msg = Msg + "<tr><td>ApplicationID : " + dt.Rows[i]["Consignmentid"] + " Product : " + dt.Rows[i]["Product"] + " CFS Location : " + dt.Rows[i]["CFS"] + "</td></tr>";

                }
                Msg = Msg + "</table>";

                // Added by Vishwa //
                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    SendMailToCHA(Consignmentids, ViewState["Date"].ToString(), FromTime1, ToTime1, ViewState["INS"].ToString());
                    BindUserDetailsForMailMsgToInspector(Msg, ViewState["INS"].ToString());

                });
                t.IsBackground = true;
                t.Start();

                //  END   //
                ClearControls();
            }

            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Server Error Please try Again";
                SC_DIV.Visible = false;


            }


            BindSampleForSumissionToLab();
        }



    }



    bool ValidateForm()
    {

        bool flag1 = false;
        bool flag = true;
        foreach (GridViewRow row in GV_Sample.Rows)
        {
            GridView gv = row.FindControl("GV_SampleDetails") as GridView;

            foreach (GridViewRow childrow in gv.Rows)
            {
                CheckBox chk = childrow.FindControl("chk_Select") as CheckBox;
                if (chk.Checked == true)
                {
                    HiddenField hdnConsignmentid = childrow.FindControl("hdnConsignmentid") as HiddenField;
                    HiddenField hdnItemcode = childrow.FindControl("hdnItemcode") as HiddenField;
                    flag1 = true;
                }
            }

        }
        if (flag1 == true)
        {
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";

            string AppDate = txt_AppntDT.Text.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

            if (drp_Inspectors.SelectedIndex == 0)
            {
                flag = false;
                ER.Visible = true;
                SC_DIV.Visible = false;
                lbl_ER.Text = "PLEASE SELECT INSPECTOR NAME FROM THE LIST";
            }
            string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
            fromTm = Convert.ToDateTime(FromTime);

            string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
            toTm = Convert.ToDateTime(ToTime);

            if (txt_AppntDT.Text != "")
            {
                DateTime AppointDate = DateTime.Parse(AppDate, format);
                DateTime CurrentDate = DateTime.Parse(CurDate, format);
                if (AppointDate == CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                        SC_DIV.Visible = false;
                    }

                }
                else if (AppointDate > CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                }
                else if (AppointDate < CurrentDate)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT DATE CAN NOT BE EARLIER THAN CURRENT DATE";
                    SC_DIV.Visible = false;
                }
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "SELECT APPOINTMENT DATE";
                SC_DIV.Visible = false;
                flag = false;
            }

        }
        else
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "SELECT ATLEAST ONE APPLICATION TO PROCESS";
            SC_DIV.Visible = false;
        }
        return flag;
    }


    void ClearControls()
    {
        drp_Inspectors.ClearSelection();
        txt_AppntDT.Text = "";
        txt_Remarks.Text = "";
    }


    void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();

        try
        {
            DataSet ds = new DataSet();
            client.Open();
            ds = client.BindUserDetailsForMailMsg(ConsignmentIds);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string product = "";

                    DataRow[] foundrows = dt.Select(" Consignmentid = '" + ds.Tables[0].Rows[i]["APPID"].ToString() + "' ");
                    for (int j = 0; j < foundrows.Length; j++)
                    {
                        product = product + foundrows[j]["Product"].ToString() + ",";
                    };

                    string MailMsg;
                    string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + "</br><b>Product :</b> " + product + " for CFS Location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " With Date " + date + "  and Time From " + fromtime + " To " + totime + "  </br> . Please login on FICS for confirmation.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">" + MobileMsg + " </td></tr>";
                    MailMsg = MailMsg + "</table>";
                    MailMsg = MailMsg + "<tr><td><font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font></td></tr>";

                    

                    string MailSubject = "NOC Application - FSSAI Food Import Clearance System";

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Email"].ToString())))
                    {
                        int j = mail.Mail(ds.Tables[0].Rows[i]["Email"].ToString(), MailSubject, MailMsg);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Mobile"].ToString())))
                    {
                        //int k = mail.SendSMS(ds.Tables[0].Rows[i]["Mobile"].ToString(), MobileMsg);
                    }



                }
            }
        }

        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();


        }
        finally
        {


        }


    }


    void BindUserDetailsForMailMsgToInspector(string Msg, string InsID)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
            client.Open();
            DSUserDetails = client.GetUserDetailsForINSMailMsg(InsID);
            client.Close();
            string aa = mail.SendMailMsgForApplicationINS(DSUserDetails.Tables[0].Rows[0]["NAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();


        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }

    // Methods Ends 


    protected void lnk_ForwardSam_Click(object sender, EventArgs e)
    {

        LinkButton linkProcess = (LinkButton)sender;
        GridViewRow row = (GridViewRow)linkProcess.NamingContainer;
        HiddenField hdnConsignmentid = row.FindControl("hdnConsignmentid") as HiddenField;
        HiddenField hdnItemcode = row.FindControl("hdnItemcode") as HiddenField;
        HiddenField hdnLabID = (HiddenField)row.FindControl("hdnLabID");


        Session["SecCID"] = hdnConsignmentid.Value;
        Session["SecItemCode"] = hdnItemcode.Value;
        Session["LabID"] = hdnLabID.Value;
        Response.Redirect("ForwardSecondToLab.aspx");

    }

    #endregion  ----End-----


    
}

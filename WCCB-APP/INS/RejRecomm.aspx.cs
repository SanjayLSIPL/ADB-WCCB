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
using System.Globalization;

public partial class AO_RejRecomm : System.Web.UI.Page
{
    static int dir;
    string ConID = "", SCountry = "", Importer = "", InspName = "";
    static bool Sflag;
    DateTime fromTm;
    DateTime toTm;
    DataTable dt = new DataTable();

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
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
            BindRejRecommApps();
            dir = 1;
            BindInspector();
        }
        
    }


    private void BindInspector()
    {
        /// <summary>
        /// Purpose                     : To get the inspector Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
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

    private void BindRejRecommApps()
    {

        /// <summary>
        /// Purpose                     : Get the List of Rejected Recommendation Applications
        /// Created by                  : SAROJ
        /// Created on                  : DEC 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by SAROJ on 01-01-2013
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        try
        {
            Sflag = true;
            myProp.QType = "4";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetRejRecommApps(myProp);
            Client.Close();
            Session["PrdDetailsRej"] = ds.Tables[2];
            gridRejRecom.DataSource = ds.Tables[0];
            gridRejRecom.DataBind();

            if (gridRejRecom.Rows.Count == 0)
            {
                pnl.Visible = false;
            }

            else
            { pnl.Visible = true ; }
            //if (ds.Tables[0].Rows.Count > 0)
            //{

            //    //hdnCFSLoc.Value = ds.Tables[0].Rows[0]["CFSLocation"].ToString();
            //    // hdnConsignmentId.Value = ds.Tables[0].Rows[0]["ConsignmentID"].ToString();

            //}

            drpSrchSourceCountry.DataSource = ds.Tables[1];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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

    protected void lnk_Process_Click(object sender, EventArgs e)
    {

        LinkButton linkProcess = (LinkButton)sender;
        GridViewRow row = (GridViewRow)linkProcess.NamingContainer;
        //Label lblConsign = (Label)row.FindControl("lbl_CID");
        HiddenField hdnConsId = (HiddenField)row.FindControl("hdnAppId");
        Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
        HiddenField hdnItemCd = (HiddenField)row.FindControl("hdnItem");
        
        Session["App_ID"] = hdnConsId.Value;
        Session["CID_A"] = hdnConsId.Value;
        Session["VICFSLoc"] = lblCFSLoc.Text;
        Session["ItemCdRej"] = hdnItemCd.Value;
        Session["Product"] = row.Cells[1].Text;
        Response.Redirect("NCC.aspx");

    }
    protected void gridRejRecom_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            BindRejRecommApps();
        }
        else
        {
            Search();
        }
        DataTable ds = (DataTable)gridRejRecom.DataSource;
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

            gridRejRecom.DataSource = dvSortedView;
            gridRejRecom.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindRejRecommApps();
    }
    void Search()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();

        if (txtConsignmentID.Text == "" || txtConsignmentID.Text == "ICA20110600XXXXXX")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text.Trim();
        }

        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }

        if (txtImporter.Text == "" || txtImporter.Text == "Company Name")
        {
            Importer = "";
        }
        else
        {
            Importer = txtImporter.Text.Trim();
        }

        if (txtInspName.Text == "" || txtInspName.Text == "Inspector Name")
        {
            InspName = "";
        }
        else
        {
            InspName = txtInspName.Text.Trim();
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
        MyProp.Country = SCountry;
        MyProp.Importer = Importer.Trim();
        MyProp.Inspector = InspName.Trim();
        MyProp.AOID = Session["AOID"].ToString();

        try
        {
            Sflag = false;
            Client.Open();
            ds = Client.GetRejRecommAppsSearch(MyProp);
            Client.Close();
            gridRejRecom.DataSource = ds.Tables[0];
            gridRejRecom.DataBind();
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

    void Reset()
    {
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtImporter.Text = "";
        txtInspName.Text = "";
        TxtBOE.Text = "";
    }
    protected void gridRejRecom_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridRejRecom.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindRejRecommApps();
        }
        else
        {
            Search();
        }
    }
    protected void gridRejRecom_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            Label lblConsId = (Label)e.Row.FindControl("lbl_CID");
            //Label lblCFSLoc = (Label)e.Row.FindControl("lblCFS");
            HiddenField hdnCFSLoc = (HiddenField)e.Row.FindControl("hdnCFSLoc");
            GridView gvProducts = (GridView)e.Row.FindControl("gridDetails");
           

            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["PrdDetailsRej"];
            DataRow[] foundrows = dtDetail.Select(" ConsignmentID = '" + lblConsId.Text + "' AND CFSLocation='" + hdnCFSLoc.Value + "' ");
            DataColumn dcAppliedBy = new DataColumn("AppliedBy");
            dt.Columns.Add(dcAppliedBy);
            DataColumn dcInspBy = new DataColumn("InspOfficerName");
            dt.Columns.Add(dcInspBy);
            DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            dt.Columns.Add(dcCfsLoc);
            DataColumn dcDisc = new DataColumn("DefectDetails");
            dt.Columns.Add(dcDisc);
            DataColumn dcRemark = new DataColumn("RmrkForRecommendation");
            dt.Columns.Add(dcRemark);
            DataColumn dcPrdDesc = new DataColumn("prdDesc");
            dt.Columns.Add(dcPrdDesc);
            DataColumn dcItemCode = new DataColumn("ItemCode");
            dt.Columns.Add(dcItemCode);
            DataColumn dcConsId = new DataColumn("ConsignmentID");
            dt.Columns.Add(dcConsId);
            DataColumn dcBOE = new DataColumn("BillofEntry");
            dt.Columns.Add(dcBOE);
            DataColumn Upload_Image = new DataColumn("Upload_Image");
            dt.Columns.Add(Upload_Image);
            DataColumn RequiredDoc = new DataColumn("RequiredDoc");
            dt.Columns.Add(RequiredDoc);
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["AppliedBy"].ToString(), foundrows[i]["InspOfficerName"].ToString(),
                foundrows[i]["CFSLocation"].ToString(), foundrows[i]["DefectDetails"].ToString(),
                foundrows[i]["RmrkForRecommendation"].ToString(), foundrows[i]["prdDesc"].ToString(),
                foundrows[i]["ItemCode"].ToString(), foundrows[i]["ConsignmentID"].ToString(),
                foundrows[i]["BillofEntry"].ToString(), foundrows[i]["Upload_Image"].ToString(), foundrows[i]["RequiredDoc"].ToString()
                );
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }
    }




    #region --- Start  [AO Seek Reject Recommedation Clarification from Inspector] -----

    // Events Starts 

    protected void btnSeekClar_Click(object sender, EventArgs e)
    {
           bool flag = false;

        if(string.IsNullOrEmpty(txt_Remarks.Text))
        {
            ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
            return;
        }
       
            string Consignmentids = "";
            string Itemcodes = "";

            foreach (GridViewRow row in gridRejRecom.Rows)
            {
                GridView gv = row.FindControl("gridDetails") as GridView;

                foreach (GridViewRow childrow in gv.Rows)
                {
                    CheckBox chk = childrow.FindControl("chk_Select") as CheckBox;
                    if (chk.Checked == true)
                    {
                        HiddenField hdnConsignmentid = childrow.FindControl("hdnConsignmentid") as HiddenField;
                        HiddenField hdnItemcode = childrow.FindControl("hdnItemcode") as HiddenField;
                        Consignmentids = Consignmentids + hdnConsignmentid.Value.ToString() + ",";
                        Itemcodes = Itemcodes + hdnItemcode.Value.ToString() + ",";
                        flag = true;
                    }
                }

            }


            string[] SplitAppIds = Consignmentids.Split(',');
            string[] SplitItemCodeIds = Itemcodes.Split(',');

            if (flag == true)
            {
                int j = 0;
                for (int i = 0; i < SplitAppIds.Length; i++)
                {
                    if (!string.IsNullOrEmpty(SplitAppIds[i]))
                    {
                        j = SeekClarification(SplitAppIds[i], SplitItemCodeIds[i], txt_Remarks.Text, Session["AOID"].ToString());
                        
                    }
                }

                if (j == 1)
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Selected Application(s) have been sent for clarification Successfully";
                    ER.Visible = false;
                    ClearControls();
                }

                else
                {
                    ER.Visible = true;
                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Server Error Try Again";
                }
                BindRejRecommApps();
            }
            else
            {
                ER.Visible = true;
                SC_DIV.Visible = false;
                lbl_ER.Text = "SELECT ATLEAST ONE APPLICATION TO PROCESS";
            }

           
        
    }


    // Events Ends


    // Methods Starts 

    private int  SeekClarification(string ConsignmentId, string Itemcode, string AORemark, string CreatedBy)
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        int i = 0;
        try
        {
            
            Client.Open();
           i= Client.SeekClarification(ConsignmentId, Itemcode, AORemark, CreatedBy);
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


    private int  AssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy)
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
            HiddenField hdnConsignment = (HiddenField)e.Row.FindControl("hdnConsignment");
            LinkButton lnk_View = (LinkButton)e.Row.FindControl("lnk_View");
            if (hypDoc.NavigateUrl == "")
            {
                hypDoc.NavigateUrl = "";
                hypDoc.Text = "N/A";
            }
            else
            {
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
            }
            if (string.IsNullOrEmpty(hdnConsignment.Value))
            {

                lnk_View.Text = "N/A";

            }
           
           
           

        }

    }

    protected void grd_Clarification_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hlnk_prddocview");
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

        string FromTime1="";
        string ToTime1 = "";

        if (ValidateForm())
        {
            string Consignmentids = "";
            string Itemcodes = "";
            string CfsLocations = "";

            foreach (GridViewRow row in gridRejRecom.Rows)
            {
                GridView gv = row.FindControl("gridDetails") as GridView;

                foreach (GridViewRow childrow in gv.Rows)
                {
                    CheckBox chk = childrow.FindControl("chk_Select") as CheckBox;
                    if (chk.Checked == true)
                    {
                        HiddenField hdnConsignmentid = childrow.FindControl("hdnConsignmentid") as HiddenField;
                        HiddenField hdnItemcode = childrow.FindControl("hdnItemcode") as HiddenField;
                        Label lblCFSLoc = (Label)childrow.FindControl("lblCFSLoc");
                        string product = childrow.Cells[1].Text;
                        
                        Consignmentids = Consignmentids + hdnConsignmentid.Value.ToString() + ",";
                        Itemcodes = Itemcodes + hdnItemcode.Value.ToString() + ",";
                        CfsLocations = CfsLocations + lblCFSLoc.Text + ",";
                        dt.Rows.Add(hdnConsignmentid.Value, lblCFSLoc.Text, product);
                       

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
                   j= AssignInspector(SplitAppIds[i].ToString(), SplitItemCodeIds[i].ToString(), SplitCfsLocations[i].ToString(), drp_Inspectors.SelectedValue.ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), txt_Remarks.Text, "R", Session["AOID"].ToString());
                    
                   
                    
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
                   for (int i = 0; i< dt.Rows.Count; i++)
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
            

            BindRejRecommApps();
        }



   }



    protected void View_Click(object sender, EventArgs e)
    {

        LinkButton linkNewApp = (LinkButton)sender;
        HiddenField hdnItem = (HiddenField)linkNewApp.FindControl("hdnItem");
        HiddenField hdnAppId = (HiddenField)linkNewApp.FindControl("hdnAppId");

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
           
            client.Open();
            DataSet ds = client.BindClarificationDetails(hdnAppId.Value, hdnItem.Value);
            client.Close();
            grd_Clarification.DataSource = ds;
            grd_Clarification.DataBind();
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
        MPE1.Show();
    
    }






    bool ValidateForm()
    {
    
        bool flag1 = false;
        bool flag = true;
        foreach (GridViewRow row in gridRejRecom.Rows)
        {
            GridView gv = row.FindControl("gridDetails") as GridView;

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
                    string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + "</br><b>Product :</b> " + product + "  for CFS Location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " With Date " + date + "  and Time From " + fromtime + "  To " + totime + ". Please login on FICS for confirmation.";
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

                    

                    string MailSubject = "NOC Application - WCCB Import Clearance System";

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Email"].ToString())))
                    {
                        int j = mail.Mail(ds.Tables[0].Rows[i]["Email"].ToString(), MailSubject, MailMsg);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Mobile"].ToString())))
                    {
                        int k = mail.SendSMS(ds.Tables[0].Rows[i]["Mobile"].ToString(), MobileMsg);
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

    #endregion  ----End-----

   
}
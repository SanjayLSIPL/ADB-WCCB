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
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Services;

public partial class MIS_AllApplicationReport_INS : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "",
       BOEFdate = "", BOEToDate = "", Importer = "", TCountry = "", PortId = "", Desc = "", HSCODE = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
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


            BindPageData();
            dir = 1;
        }
    }
    void BindPageData()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which scrutiny to be generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        Div1.Visible = false;
        lbl_Div1.Text = "";
        //Fieldset2.Visible = true;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        try
        {
            client.Open();
            if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
            {
                FromDate = null;
            }
            else
            {
                FromDate = txtSrchFDate.Text;
            }

            if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
            {
                Todate = null;
            }

            else
            {
                Todate = txtSrchTDate.Text;
            }

            if (txtBOEFrmDate.Text == "" || txtBOEFrmDate.Text == "DD/MM/DDDD")
            {
                BOEFdate = null;
            }

            else
            {
                BOEFdate = txtBOEFrmDate.Text;
            }

            if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
            {
                consignmentID = null;
            }

            else
            {
                consignmentID = txtSrchAppID.Text;
            }

            if (txtDesc.Text == "")
            {
                Desc = "";
            }

            else
            {
                Desc = txtDesc.Text;
            }
            if (txtBOES.Text == "" || txtBOES.Text == "6788XXX")
            {
                BOES = null;
            }

            else
            {
                BOES = txtBOES.Text;
            }

            if (txtHSCODE.Text == "" || txtHSCODE.Text == "1234XXXX")
            {
                HSCODE = null;
            }

            else
            {
                HSCODE = txtHSCODE.Text;
            }
            if (drpSrchSourceCountry.SelectedValue.ToString() == "0" || drpSrchSourceCountry.SelectedValue.ToString() == "")
            {
                SourceC = null;
            }

            else
            {
                SourceC = drpSrchSourceCountry.SelectedValue.ToString();
            }


            if (ddlImporter.SelectedValue.ToString() == "0" || ddlImporter.SelectedValue.ToString() == "")
            {
                Importer = null;
            }

            else
            {
                Importer = ddlImporter.SelectedValue.ToString();
            }

            if (ddlPortOfEntry.SelectedValue.ToString() == "0" || ddlPortOfEntry.SelectedValue.ToString() == "")
            {
                PortId = null;
            }

            else
            {
                PortId = ddlPortOfEntry.SelectedValue.ToString();
            }

            if (ddlTCountry.SelectedValue.ToString() == "0" || ddlTCountry.SelectedValue.ToString() == "")
            {
                TCountry = null;
            }

            else
            {
                TCountry = ddlTCountry.SelectedValue.ToString();
            }

            MyProp.AppliedFDate = FromDate;
            MyProp.AppliedTDate = Todate;
            MyProp.BOED = BOEFdate;
            MyProp.ConsignmentID = consignmentID;
            MyProp.ItemDesc = Desc;
            MyProp.BOE = BOES;
            MyProp.Importer = Importer;
            MyProp.PortID = PortId;
            MyProp.TCountry = TCountry;
            MyProp.Country = SourceC;
            MyProp.HS = HSCODE;
            MyProp.AOID = Session["InspOfficerID"].ToString();
            DataSet ds = client.BindAllApplication_INS(MyProp);
            client.Close();
            Sflag = true;
            Session["Details1"] = ds.Tables[1];

            Session["MainDs"] = ds.Tables[0];
            grd_AllNew.DataSource = ds.Tables[0];
            grd_AllNew.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[2];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            //drpSrchSourceCountry.DataSource = ds.Tables[2];
            //drpSrchSourceCountry.DataTextField = "Country_Name";
            //drpSrchSourceCountry.DataValueField = "Country_Code";
            //drpSrchSourceCountry.DataBind();
            //drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            drp_Inspectors.DataSource = ds.Tables[3];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-", "0"));

            ddlImporter.DataSource = ds.Tables[4];
            ddlImporter.DataTextField = "ComapnyName";
            ddlImporter.DataValueField = "IECODE";
            ddlImporter.DataBind();
            ddlImporter.Items.Insert(0, new ListItem("Select", "0"));

            ddlTCountry.DataSource = ds.Tables[5];
            ddlTCountry.DataTextField = "TransitCountry";
            ddlTCountry.DataValueField = "ID";
            ddlTCountry.DataBind();
            ddlTCountry.Items.Insert(0, new ListItem("Select", "0"));

            ddlPortOfEntry.DataSource = ds.Tables[6];
            ddlPortOfEntry.DataTextField = "port_name";
            ddlPortOfEntry.DataValueField = "port_id";
            ddlPortOfEntry.DataBind();
            ddlPortOfEntry.Items.Insert(0, new ListItem("Select", "0"));

        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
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
    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        
        {
            HiddenField hdnToAssigned = (HiddenField)e.Row.FindControl("hdnToAssigned");
            Label lblDeniedbyTO = (Label)e.Row.FindControl("lblDeniedbyTO");
            HiddenField Hdncutomeflag = (HiddenField)e.Row.FindControl("Hdncutomeflag");
            
            if (!string.IsNullOrEmpty(hdnToAssigned.Value))
            {
                if (hdnToAssigned.Value == "Denied")
                {
                    lblDeniedbyTO.Visible = true;
                    lblDeniedbyTO.Text = "[Denied by TO]";
                    //pnl.Visible = true;
                }
                if (hdnToAssigned.Value == "Recalled")
                {
                    lblDeniedbyTO.Visible = true;
                    lblDeniedbyTO.Text = "[Recalled by AO]";
                    //pnl.Visible = true;
                }
               
            }
            else
            {
                lblDeniedbyTO.Visible = false;
                //pnl.Visible = false;
            }
            Image img = (Image)e.Row.FindControl("img_Cnt");
            string path = img.ImageUrl.ToString();
            if (!(File.Exists(Server.MapPath(path))))
            {
                img.ImageUrl = "../Country/22.gif";
            }

            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["Details1"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);


            DataColumn ITM = new DataColumn("ITM");
            dt.Columns.Add(ITM);

            DataColumn CNTR = new DataColumn("CNTR");
            dt.Columns.Add(CNTR);

            DataColumn Country = new DataColumn("Country");
            dt.Columns.Add(Country);

            DataColumn Port = new DataColumn("Port");
            dt.Columns.Add(Port);

            DataColumn TCountry = new DataColumn("TCountry");
            dt.Columns.Add(TCountry);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(),
                    foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString(),
                    foundrows[i]["ITM"].ToString(), foundrows[i]["CNTR"].ToString(),
                 foundrows[i]["Country"].ToString(), foundrows[i]["Port"].ToString(), foundrows[i]["TCountry"].ToString()
                    );
            }
            Products.DataSource = dt;
            Products.DataBind();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        
    }
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn = (HiddenField)Row.FindControl("hdnAppIDL");
        //created by nandan rai (17/07/2015)
        HiddenField Hdncutomeflag = (HiddenField)Row.FindControl("Hdncutomeflag");
        HiddenField HdnPortID = (HiddenField)Row.FindControl("HdnPortID");
        HiddenField HdnCFSLocation = (HiddenField)Row.FindControl("HdnCFSLocation");
        Label Labl_PADR = (Label)Row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR
        // end nandan rai
        Session["CID_A"] = hdn.Value;
        //created by nandan rai(17/07/2015)
        Session["cutomeflag"] = Hdncutomeflag.Value;
        Session["PortID"] = HdnPortID.Value;
        Session["CFSLocation"] = HdnCFSLocation.Value;
        // end nandan rai
        //-Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR
        Session["NPADR"] = Labl_PADR.Text;
        // End Nandan Rai
        //Scorecard(Session["CID_A"].ToString());
        Response.Redirect("ScrutinyIn.aspx");

    }

    protected void Scorecard(string conid)
    {
        /// <summary>
        /// used                     : This function is not used.
  
        /// </summary>

        try
        {
            string hscodes = "";
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            client.Open();
            DataSet ds1 = client.GetNewConsignmentsHSCODE(conid);
            client.Close();
            string SourceCountry = ds1.Tables[0].Rows[0]["SourceCountry"].ToString();
            string Iecode = ds1.Tables[0].Rows[0]["IECODE"].ToString();
            for (int i = 0; i <= ds1.Tables[0].Rows.Count - 1; i++)
            {
                // DataSet DS = client.Consignment_SamplingRequired(conid,ds1.Tables[0].Rows[i]["hscode"].ToString(), Iecode);
                client = new FSSAI_ImportLoginClient();
                client.Open();
                client.Consignment_SamplingRequired(conid, ds1.Tables[0].Rows[i]["hscode"].ToString(), Iecode, SourceCountry);
                client.Close();

                //string scorecard = DS.Tables[0].Rows[0]["RiskFoodItem"].ToString() + DS.Tables[0].Rows[0]["TemperatureControled"].ToString() + DS.Tables[0].Rows[0]["BiologicalHazard"].ToString() + DS.Tables[0].Rows[0]["ComsumptionFrequency"].ToString() + DS.Tables[0].Rows[0]["SamePort_InIndia"].ToString() + DS.Tables[0].Rows[0]["CurrentFoodItemsame/OtherImporter"].ToString() + DS.Tables[0].Rows[0]["Fail_Test_Currentimp_food"].ToString() + DS.Tables[0].Rows[0]["Fail_Test_Otherimp_food"].ToString() + DS.Tables[0].Rows[0]["PhohibitedAlert"].ToString() + DS.Tables[0].Rows[0]["InspectionAlert"].ToString();

                //string freqSamePortIndia = DS.Tables[0].Rows[0]["SamePort_InIndia"].ToString();
                //string freqinOtherportIndia = DS.Tables[0].Rows[0]["CurrentFoodItemsame/OtherImporter"].ToString();
                //string testFailCurrentimp = DS.Tables[0].Rows[0]["Fail_Test_Currentimp_food"].ToString();
                //string textFailOtherimp = DS.Tables[0].Rows[0]["Fail_Test_Otherimp_food"].ToString();

                //client.Consignment_InsertScorecard(conid, ds1.Tables[0].Rows[i]["hscode"].ToString(), scorecard, freqSamePortIndia, freqinOtherportIndia, testFailCurrentimp, textFailOtherimp);
            }

        }

        catch (Exception Ex)
        {
        }



    }

    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindPageData();
        }
        else
        {
            Search();
        }
    }

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppID1");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "1";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindPageData();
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

        BindPageData();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which scrutiny to be generated(After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        Div1.Visible = false;
        lbl_Div1.Text = "";
        //Fieldset2.Visible = true;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        //if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
        //{
        //    consignmentID = "";
        //}
        //else
        //{
        //    consignmentID = txtSrchAppID.Text.Trim();
        //}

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
        //if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        //{
        //    SourceC = "";
        //}
        //else
        //{
        //    SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        //}
        //if (txtBOES.Text == "6788XXX")
        //{
        //    BOES = "";
        //}
        //else
        //{
        //    BOES = txtBOES.Text;
        //}

        //if (txtIECODS.Text == "0306001XXX")
        //{
        //    IECODES = "";
        //}
        //else
        //{
        //    IECODES = txtIECODS.Text.Trim();
        //}
        //if (txtBOEFrmDate.Text == "DD/MM/DDDD")
        //{
        //    BOEFdate = "";
        //}
        //else
        //{
        //    BOEFdate = txtBOEFrmDate.Text;
        //}
        //if (txtBOEToDate.Text == "")
        //{
        //    BOEToDate = "";
        //}
        //else
        //{
        //    BOEToDate = txtBOEToDate.Text;
        //}

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        ////MyProp.Country = SourceC;
        ////MyProp.IECode = IECODES;
        ////MyProp.BOE = BOES;
        ////MyProp.BOEFromDate = BOEFdate;
        ////MyProp.BOEToDate = BOEToDate;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        // ADDED BY NANDAN RAI DATE (19/01/2016) FOR PADR SEARCH //
      //  MyProp.PADR = Ddl_PADR.SelectedValue;
        // END NANDAN RAI DATE 

        try
        {
            client.Open();
            DataSet ds = client.BindNewAppForProcessSearch(MyProp);
            client.Close();

            Sflag = false;
            Session["Details1"] = ds.Tables[1];
            Session["MainDs"] = ds.Tables[0];
            grd_AllNew.DataSource = ds.Tables[0];
            grd_AllNew.DataBind();

            btnViewAll.Visible = true;
        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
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
        BindPageData();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtBOEFrmDate.Text = "";
       // txtBOEToDate.Text = "";
        txtBOES.Text = "";
      //  txtIECODS.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
    }
    protected void grd_AllNew_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            BindPageData();
        }
        else
        {
            Search();
        }
        DataTable ds = (DataTable)grd_AllNew.DataSource;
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

            grd_AllNew.DataSource = dvSortedView;
            grd_AllNew.DataBind();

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

    [System.Web.Services.WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static List<object> GetDetails(string consignmentID)
    {


        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();


        client.Open();
        ds = client.GetAllRoles("4", consignmentID,"");
        client.Close();
        List<object> chartData = new List<object>();

        chartData.Add(new object[]
            {
        
                "ConsignmentID",
                
                "Assigned TO",
                "AORemark",
                "INSRemark",
                "Status",
                 "CreatedOn"
           });





        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
        {
            chartData.Add(new object[]
                    {
                        ds.Tables[1].Rows[i]["ConsignmentID"], ds.Tables[1].Rows[i]["Assigned TO"],ds.Tables[1].Rows[i]["AORemark"],
                        ds.Tables[1].Rows[i]["INSRemark"],ds.Tables[1].Rows[i]["Status"],ds.Tables[1].Rows[i]["CreatedOn"]
                    });

        }
        return chartData;

    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {


            int i = client.AssignTO("6", hdnConsignmentId.Value, drp_Inspectors.SelectedValue, txtRemark.Text, "TO Assigned","");
            client.Close();

            if (i == 1)
            {
                lblMsg.Text = hdnConsignmentId.Value + " has been Assigned to " + drp_Inspectors.SelectedItem.Text; ;
                BindPageData();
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

    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID1 = (HiddenField)grd.FindControl("hdnAppID1");
        Session["CID_A"] = hdnAppID1.Value.ToString();
        Response.Redirect("../INS/AppView.aspx", false);
    }

}
 

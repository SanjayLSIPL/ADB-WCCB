using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Laboratory;
using System.IO;
using System.Globalization;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using CHA;
using System.Text;


public partial class Labs_ResultUpdate : System.Web.UI.Page
{
    FSSAIProperty objProp = new FSSAIProperty();

    Label lbl = new Label();
    string x, y, file = "", ErrMsg = ""; string IMP_email = "";
    string CID = string.Empty;
    DataTable PFATable = new DataTable();
    DataTable PFATable1 = new DataTable();
    DataTable DSTestValues = new DataTable();
    DataTable DSBTestVal = new DataTable();
    string SampleID1, LabID, TestResult;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            SampleID1 = Session["SampleID1"].ToString();
            LabID = Session["LabID"].ToString();
            if (!IsPostBack)
            {
                lbl_SampleID.Text = SampleID1;
                Session["CID"] = lbl_SampleID.Text.Split('-').GetValue(0).ToString();
                bindApplication();
                //BindDocs();
                BindDocs(GV_Docs);
                BindPFADetailsGrid();
                UpdateChemTestDetail();
                UpdateBioTestDetail();
                bind_labAnalyst();

            }
     
        }
    }

    void BindDocs(GridView gridview)
    {
        /// <summary>
        /// Purpose                     : To Bind the Document.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {

            Client.Open();
            ds = Client.BindDocs(SampleID1);

            gridview.EmptyDataText = "No Documents has been forwarded with this sample!!";
            gridview.DataSource = ds;
            gridview.DataBind();
            Client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    protected void GV_Docs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To attach the file name to download with hyperlink.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField Hdn_Docs = (HiddenField)e.Row.FindControl("Hdn_Docs");
            HyperLink hyp_Docs = (HyperLink)e.Row.FindControl("hyp_Docs");
            hyp_Docs.Visible = true;

            //by vaseem on 24-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Hdn_Docs.Value;
            string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Hdn_Docs.Value;
            //string myDocURL = "../writereaddata/" +  Hdn_Docs.Value;
            //End

            if (File.Exists(mpath))
            {

                hyp_Docs.NavigateUrl = myDocURL;

            }
            else
            {
                hyp_Docs.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

            }
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        if (ValidateSubmit())
        {
            BindDataForPreview();
            MPE1.Show();
        }
    }

    bool ValidateSubmit()
    {
        /// <summary>
        /// Purpose                     : btn_Submit_Click event used to update the sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        bool Flag = true;
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            DateTime AnaSDT = DateTime.Parse(txt_AnaStartDT.Text, format);
            DateTime AnaEDT = DateTime.Parse(txt_AnaEndDT.Text, format);
            //DateTime ResultDCDT = DateTime.Parse(txt_ResultDeclarationDT.Text, format);
            DateTime CurrentDate = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format);

            if (AnaSDT > CurrentDate || AnaEDT > CurrentDate)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis start date,Analysis end date can not be greater than today.')", true);
                Flag = false;
            }
            else if (txt_AnaEndDT.Text == "")//|| (drpdwn_Result.SelectedItem.Text == "-Select-"))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis End Date, Result,  are mandatory fields.')", true);
                Flag = false;
            }
            else if (AnaSDT > AnaEDT)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis Start date can not be greater than Analysis End date.')", true);
                Flag = false;
            }
            else if (drpdwn_Result.SelectedValue == "2" && txt_Remarks.Text.Trim() == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Enter the Remarks.')", true);
                Flag = false;
            }
            else if (GVLabPFA.Rows.Count == 1 && GVLabPFA.Rows[0].Visible == false)
            {
                Flag = false;
                tblMsg.Visible = true;
                ER_DIV.Visible = true;
                lbl_ER.Text = "ADD ALL THE TESTED PARAMETER...!";
                lbl_ER.Visible = true;
            }


            return Flag;
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            Flag = false;
            return Flag;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To update the test details with the sample .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindPendingResults1(LabID, SampleID1);
            Client.Close();
            BindMaster(ds.Tables[0]);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    void BindMaster(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the data with tha main table.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            Session["HSCODE"] = dt.Rows[0]["HSC"].ToString();

            lbl_LabCode.Text = dt.Rows[0]["LBCD"].ToString();
            lbl_LabID.Text = dt.Rows[0]["LBID"].ToString();
            lbl_ModeTransportation.Text = dt.Rows[0]["MDTRP"].ToString();
            lbl_PackingCondition.Text = dt.Rows[0]["PCKCOND"].ToString();
            lbl_SampleCond.Text = dt.Rows[0]["SMPLCOND"].ToString();
            lbl_SampleReceiptDT.Text = dt.Rows[0]["SMPLRDT"].ToString();
            lbl_Products.Text = dt.Rows[0]["PRDCT"].ToString();
            lbl_TypePacking.Text = dt.Rows[0]["TPCK"].ToString();
            lbl_Diff.Text = dt.Rows[0]["DIFF"].ToString();
            lblExpStartDate.Text = dt.Rows[0]["ExpStart"].ToString();
            lblExpEndDate.Text = dt.Rows[0]["ExpEnd"].ToString();

            hdnBoE.Value = dt.Rows[0]["BoE"].ToString();
            hdnItem.Value = dt.Rows[0]["ITEMCODE"].ToString();
            hdnAOID.Value = dt.Rows[0]["AOID"].ToString();
            hdnCID.Value = dt.Rows[0]["CID"].ToString();
            hdnCFS.Value = dt.Rows[0]["CFS"].ToString();
            hdnCustom.Value = dt.Rows[0]["CUSTOM"].ToString();
            hdnBoEDate.Value= dt.Rows[0]["BoEDate"].ToString();
            hdniecode.Value= dt.Rows[0]["iecode"].ToString();

            if (int.Parse(lbl_Diff.Text) > 10)
            {
                Col_Diff.Style.Add("color", "Red");
            }
            else
            {
                Col_Diff.Style.Add("color", "Green");
            }
            file = dt.Rows[0]["RID"].ToString();
            Session["File"] = dt.Rows[0]["RID"].ToString();


        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    void Result()
    {
        /// <summary>
        /// Purpose                     : To Insert the final result.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            MyProperties Property = new MyProperties();
            Property.SampleID = lbl_SampleID.Text;
            Property.AnalysisStartDate = txt_AnaStartDT.Text.Trim();
            Property.AnalysisEndDate = txt_AnaEndDT.Text.Trim();
            //Property.TestResult = drpdwn_Result.SelectedItem.Text;
            Property.Remarks_If_Failed = txt_Remarks.Text.Trim();
            //Property.ResultDeclarationdate = txt_ResultDeclarationDT.Text.Trim();           
            y = Client.InsertResultFinal(Property);
            Client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/TestResult.aspx");
    }


    protected void lnkBtnUpdate_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/UpdateTestResult.aspx");
    }

    // Altaf 13-12-2012 

    void UpdateChemTestDetail()
    {
        /// <summary>
        /// Purpose                     : This function is used to update chemical test details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            string LabID = Session["LabID"].ToString();
            string HSCODE = Session["HSCODE"].ToString();
            DataSet ds = client.UpdateChemTestDetail(HSCODE);
            Session["DSTestValues"] = ds.Tables[1];
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData"] = ds.Tables[0];
             
            }
            else
            {
                //legend.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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

    protected void dtlst1_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            GridView gv = (GridView)e.Item.FindControl("grd_TestParameters");
            Label lbl_TestCat = (Label)e.Item.FindControl("lbl_TestCat");
            DataTable D = (DataTable)Session["MyData"];
            DataTable dt1 = D.DefaultView.ToTable(true, "TestSubCategoryName");
            int rows = dt1.Rows.Count;

            DataTable dt = new DataTable();
            DataTable dtPesti = (DataTable)Session["MyData"];

            DataRow[] foundPestirows = dtPesti.Select("TestSubCategoryName = '" + lbl_TestCat.Text + "'");

            DataColumn TestSubCategoryName = new DataColumn("TestSubCategoryName");
            dt.Columns.Add(TestSubCategoryName);

            DataColumn TestParametersName = new DataColumn("TestParametersName");
            dt.Columns.Add(TestParametersName);

            DataColumn StandardValue = new DataColumn("StandardValue");
            dt.Columns.Add(StandardValue);

            DataColumn TestMethod = new DataColumn("TestMethod");
            dt.Columns.Add(TestMethod);

            DataColumn Discipline = new DataColumn("Discipline");
            dt.Columns.Add(Discipline);

            DataColumn TestSubCategoryCode = new DataColumn("TestSubCategoryCode");
            dt.Columns.Add(TestSubCategoryCode);

            DataColumn TestParamCode = new DataColumn("TestParamCode");
            dt.Columns.Add(TestParamCode);

            for (int i = 0; i < foundPestirows.Length; i++)
            {
                dt.Rows.Add(foundPestirows[i]["TestSubCategoryName"].ToString(), foundPestirows[i]["TestParametersName"].ToString(), foundPestirows[i]["StandardValue"].ToString(), foundPestirows[i]["TestMethod"].ToString(), foundPestirows[i]["Discipline"].ToString(), foundPestirows[i]["TestSubCategoryCode"].ToString(), foundPestirows[i]["TestParamCode"].ToString());
            }

            DataView dv = new DataView(dt);
            dv.Sort = "TestParametersName ASC";
            gv.DataSource = dv;
            gv.DataBind();
        }
    }

    void UpdateBioTestDetail()
    {
        /// <summary>
        /// Purpose                     : This function is used to update biological test details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            string LabID = Session["LabID"].ToString();
            string HSCODE = Session["HSCODE"].ToString();
            DataSet ds = client.UpdateBioTestDetail(HSCODE);
            Session["DSBTestVal"] = ds.Tables[1];
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData1"] = ds.Tables[0];
           
            }
            else
            {
                //legend1.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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

    protected void dtlst11_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            GridView gv1 = (GridView)e.Item.FindControl("grd_TestParameters1");
            Label lbl_TestCat1 = (Label)e.Item.FindControl("lbl_TestCat1");
            DataTable D1 = (DataTable)Session["MyData1"];
            DataTable dt11 = D1.DefaultView.ToTable(true, "TestSubCategoryName");
            int rows1 = dt11.Rows.Count;

            DataTable dt2 = new DataTable();
            DataTable dtPesti1 = (DataTable)Session["MyData1"];

            DataRow[] foundPestirows1 = dtPesti1.Select("TestSubCategoryName = '" + lbl_TestCat1.Text + "'");

            DataColumn TestSubCategoryName1 = new DataColumn("TestSubCategoryName");
            dt2.Columns.Add(TestSubCategoryName1);

            DataColumn TestParametersName1 = new DataColumn("TestParametersName");
            dt2.Columns.Add(TestParametersName1);

            DataColumn StandardValue1 = new DataColumn("StandardValue");
            dt2.Columns.Add(StandardValue1);

            DataColumn TestMethod1 = new DataColumn("TestMethod");
            dt2.Columns.Add(TestMethod1);

            DataColumn Discipline1 = new DataColumn("Discipline");
            dt2.Columns.Add(Discipline1);

            DataColumn TestSubCategoryCode1 = new DataColumn("TestSubCategoryCode");
            dt2.Columns.Add(TestSubCategoryCode1);

            DataColumn TestParamCode1 = new DataColumn("TestParamCode");
            dt2.Columns.Add(TestParamCode1);

            for (int i = 0; i < foundPestirows1.Length; i++)
            {
                dt2.Rows.Add(foundPestirows1[i]["TestSubCategoryName"].ToString(), foundPestirows1[i]["TestParametersName"].ToString(), foundPestirows1[i]["StandardValue"].ToString(), foundPestirows1[i]["TestMethod"].ToString(), foundPestirows1[i]["Discipline"].ToString(), foundPestirows1[i]["TestSubCategoryCode"].ToString(), foundPestirows1[i]["TestParamCode"].ToString());
            }
            DataView dv1 = new DataView(dt2);
            dv1.Sort = "TestParametersName ASC";
            gv1.DataSource = dv1;
            gv1.DataBind();
        }
    }
    public void InsertTestResults()
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the test result which is tested by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        int j = 0;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (ValidateSubmit())
            {
                //objProp.TestResult = Session["TestResult"].ToString();
                objProp.LabID = Session["LabID"].ToString();
                objProp.SampleID = Session["SampleID1"].ToString();
                // objProp.ConsignmentID = Session["CID"].ToString();
                objProp.ConsignmentID = hdnCID.Value;
                objProp.AnalysisStartDate = txt_AnaStartDT.Text;
                objProp.AnalysisEndDate = txt_AnaEndDT.Text;
                objProp.TestResult = drpdwn_Result.SelectedItem.ToString(); //10/09/2018
                objProp.FoodAnalyst = ddl_foodAnalyst.SelectedValue.Trim();
                objProp.FoodAnalystQualification = string.Empty;
                objProp.Remark = txt_Remarks.Text.Trim();
		        client.Open();
                j = client.InsertTestDetails_Old(objProp);
                string Status;
                if ((objProp.TestResult == "Pass") || (objProp.TestResult == "1"))
                {
                    Status = "APP";

                    int returnValue = client.IssueNOC(hdnCID.Value, Session["HSCODE"].ToString(), hdnBoE.Value, " ", Status, txt_Remarks.Text, hdnAOID.Value, hdnItem.Value);
                    if (returnValue == 1)
                    {
                        //GetDetails();
                        if (hdnCustom.Value == "Y")
                         {
                             GetDetails();
                         } 
                        string MailMsg;
                        string abc = Session["HSCODE"].ToString();
                        //   abc= Session["ItemDesc"].ToString();

                        // string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + hdnCID.Value + "</b> FOR PRODUCT <b>" + Session["HSCODE"].ToString() + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + "</b> WITH BILL OF ENTRY ID <b>" + hdnBoE.Value + " HAS BEEN " + Status + " . FOR MORE DETAILS PLEASE LOGIN ON FICS.";

                        string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + hdnCID.Value + "</b> FOR PRODUCT <b>" + Session["HSCODE"].ToString() + " "+ "</b> WITH BILL OF ENTRY ID <b>" + hdnBoE.Value + " HAS BEEN " + Status + " . FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                        MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                        abc = "test";
                        


                        MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS " + Status + " FOR FOLLOWING DETAILS. </td></tr>";

                        MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + hdnCID.Value + " </td></tr>";
                        //  MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> PRODUCT </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["HSCODE"].ToString() + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + " </td></tr>";
                        MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> PRODUCT </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["HSCODE"].ToString() + " " + " </td></tr>";
                        MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + hdnBoE.Value + " </td></tr>";


                        MailMsg = MailMsg + "</table>";

                        MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                        MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                        MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                        MailMsg = MailMsg + "<br/>-----------------------";
                        MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                        MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                        MailMsg = MailMsg + "</font>";

                        
                       string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg, objProp.ConsignmentID);

                    }
                }
                else
                {
                    Status = "REJ";

                    FSSAIProperty myProp = new FSSAIProperty();
                    myProp.QType = "3";
                    myProp.NOCStatus = "REJ";
                    myProp.Remark = txt_Remarks.Text;
                    /*myProp.AOID = Session["AOID"].ToString();
                    myProp.ConsignmentID = Session["App_ID"].ToString();
                    myProp.CfsLocation = Session["VICFSLoc"].ToString();
                    myProp.ItemCodeStr = Session["ItemCdRej"].ToString();*/

                    myProp.AOID = hdnAOID.Value;
                    myProp.ConsignmentID = hdnCID.Value;
                    myProp.CfsLocation = hdnCFS.Value;
                    myProp.ItemCodeStr = hdnItem.Value;

                    int rtnVal = client.GenerateNCC(myProp);


                    if (rtnVal == 1)
                    {
                        // btn_Approve.Enabled = false;
                        ViewState["NCC"] = "Y";
                        // lblConsIdMsg.Text = Session["App_ID"].ToString();
                        // lblCFSLocMsg.Text = Session["VICFSLoc"].ToString();
                        // tabMsg.Visible = true;
                        //rdlActionList.Enabled = false;
                        //For SW RLO Message
                       if (hdnCustom.Value == "Y")
                        {
                            GetDetails();
                        }
                    }

                    string MailMsg;
                    string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + Session["App_ID"].ToString() + " </b>  Product : " + Session["Product"].ToString() + " FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + " HAS BEEN REJECTED ALL PRODUCTS FROM VISUAL INSPECTION. FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                    MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS REJECTED FOR FOLLOWING DETAILS. </td></tr>";

                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["App_ID"].ToString() + "  Product : " + Session["Product"].ToString() + "  </td></tr>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CFS LOCATION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["VICFSLoc"].ToString() + " </td></tr>";
                    //MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["BOE"].ToString() + " </td></tr>";

                    MailMsg = MailMsg + "</table>";

                    MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font>";
                    

                    // Added by Vishwa //
                    System.Threading.Thread t = new System.Threading.Thread(delegate ()
                    {
                            // string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                        });
                    t.IsBackground = true;
                    t.Start();
                }
            
                    //**************Added by jitendra as on 18.08.2014*******************//
                    // System.Threading.Thread t = new System.Threading.Thread(delegate()
                    //{
                    //  string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                    // });
                    // t.IsBackground = true;
                    //t.Start();
                    //*************END********************//
                }
                client.Close();
                j = 1;

                if (j != 0)
                {

                    HideGVButton();
                    tblMsg.Visible = true;
                    ER_DIV.Visible = false;
                    //btn_ResultAnalysis.Enabled = false;
                    lbl_ER.Text = "";
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Analysis Result(s) Updated and NOC/NCC generated Successfully!!";
                    btn_Submit.Enabled = false;
                    btn_Cancel.Text = "Go Back";
                    MPE1.Hide();
                }

            
        }
        catch (Exception Ex)
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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
    void GetDetails()
    {
        //App_ID = "ICA20121000005592";// Session["App_ID"].ToString();
        //HS = "08081000";//Session["HS"].ToString();
        //BOE = "0567567";//Session["BOE"].ToString();//2018-08-28 00:00:00
        //Item = "1";//Session["Item"].ToString();

        int i = 0;
        string errortext = string.Empty;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            errortext = hdnCID.Value + ", " + hdnItem.Value + ",";
            string stestvaue = Session["HSCODE"].ToString();
            errortext = errortext + "Before GetNOCStatusForRLO";
            //ds = client.GetNOCStatusForCustomTables(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text,hdnHSCODE.Value, hdnItem.Value, Session["AOID"].ToString());
            ds = client.GetNOCStatusForRLO(hdnCID.Value, hdnBoE.Value, hdnBoEDate.Value, Session["HSCODE"].ToString(), hdnItem.Value, hdnAOID.Value);
            errortext = errortext + "After GetNOCStatusForRLO";
            //Session["App_ID"].ToString(), Session["HS"].ToString(), Session["BOE"].ToString(), Session["Item"].ToString(),Session["hdnSr_Num"].ToString()

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                StringBuilder str = new StringBuilder();
                dt = ds.Tables[0];
                //string UniqueId = "Error";
                foreach (DataRow dr in dt.Rows)
                {
                    errortext = errortext + "After GetNOCStatusForRLO + Foreach loop";
                    string header = "";
                    if (dr["header"].ToString().Trim() != "")
                    {
                        header = dr["header"].ToString().Trim();
                        string cfs = header.Substring(8, 6);
                        header = header.Substring(0, 8) + "FSSAI" + header.Substring(14, 4) + cfs + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, header.Length - 42);
                    }
                    string[] FileName1 = dr["FileName"].ToString().Split('.');
                    str.Append(header);
                    str.Append("\n");
                    str.Append("<BE_RELORDER>");
                    str.Append("\n");
                    str.Append("F" + (char)29);
                    str.Append(dr["UniqueId"].ToString() + (char)29);
                    str.Append(FileName1[0].ToString() + (char)29);
                    str.Append("FSSAI" + (char)29);
                    str.Append(dr["CHA_Code"].ToString() + (char)29);
                    str.Append(dr["BOE_NO"].ToString() + (char)29);
                    str.Append(dr["BOE_Date"].ToString() + (char)29);
                    str.Append(dr["INVOICE_SR_NO"].ToString() + (char)29);
                    str.Append(dr["ITEM_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_DATE"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_TYPE"].ToString() + (char)29);
                    str.Append(dr["NO_OF_DAYS"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_NO"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_DATE"].ToString() + (char)29);
                    str.Append(dr["NATURE_OF_NON_COMPLIANCE"].ToString() + (char)29);
                    str.Append(dr["RO_OFFICE_CODE_OR_NAME"].ToString());
                    // str.Append(dr["ErrorCode"].ToString());

                    str.Append("\n");
                    str.Append("<END_BE_RELORDER>");
                    str.Append("\n");
                    str.Append(dr["Footer"].ToString());
                    str.Append("\n");

                    //UniqueId = dr["UniqueId"].ToString();

                }

                string AckFileName = "FSSAISWCHI02" + ds.Tables[0].Rows[0]["CHA_CODE"].ToString() + ds.Tables[0].Rows[0]["BOE_DATE"].ToString() + ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString() + ".rlo";

                // UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString());//--To update RLO file Name (Asad, 23072015)
                errortext = errortext + "Before UpdateRLOFileDetail";

                UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString(), ds.Tables[0].Rows[0]["RODATE"].ToString(), ds.Tables[0].Rows[0]["RELEASE_ORDER_TYPE"].ToString(), ds.Tables[0].Rows[0]["ItemNo_SW"].ToString(), ds.Tables[0].Rows[0]["BOE_NO"].ToString(), ds.Tables[0].Rows[0]["BOEDATE"].ToString(), ds.Tables[0].Rows[0]["RO_OFFICE_CODE_OR_NAME"].ToString());//--To update RLO details (Asad, 23072015)

                errortext = errortext + "Before UpdateRLOFileDetail";

                //File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());
                string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                File.WriteAllText(RLO_Path + AckFileName, str.ToString());
            }
            //}
            client.Close();
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message + errortext, ssn);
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
    protected void UpdateRLOFileDetail(string Filename, string Rlono, string Rlodate, string Rlotype, string Itemno_sw, string Boe, string Boedate, string Aoid)
    {

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            // client.SW_UpdateRLOFileName(Filename, Rlono);
            client.SW_InsertRLODetails(Filename, Rlono, Rlodate, Rlotype, Itemno_sw, Boe, Boedate, Aoid);
            client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
    }
    string BindUserDetailsForMailMsg(string Msg, string MobileMsg,string conId)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(conId);
            client.Close();
            string MailSubject = "NOC Application - FSSAI Food Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(conId);
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
            //int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            //**********************************End********************************************//
            int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

            if (j == 1 && k == 1)
            {
                Rtn = "Mail and Msg sent successfully.";
            }

            if (j == 1 && k == 0)
            {
                Rtn = "Msg not sent and Mail sent successfully.";
            }

            if (j == 0 && k == 1)
            {
                Rtn = "Mail not sent and Msg sent successfully.";
            }

            if (j == 0 && k == 0)
            {
                Rtn = "Mail and Msg are not sent.";
            }
            return Rtn;
            //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

            return Rtn = "Exception";

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
        return Rtn;
    }
    string bind_IMPEmailID(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        string Emails = "", IEcode = "";
        try
        {

            client.Open();
            ds = client.BindImporterMailID(consignID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    //if (row["IECODE"].ToString() == hdniecode.Value)
                    //{
                        Emails = row["IMP_EMAIL"].ToString();
                        break;
                   //}
                    //if (Emails == "")
                    //    Emails = row["IMP_EMAIL"].ToString();
                    //else if (Emails != "")
                    //{
                    //    Emails += "," + row["IMP_EMAIL"].ToString();
                    //}

                }

            }
            return Emails;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Emails = "";
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    #region Old Lab Process

    protected void btnAOpersonAdd_Click(object sender, EventArgs e)
    {
        //AddPFADetails();
        AddParameters();
        GetParameters(Session["SampleID1"].ToString());
    }

    void AddParameters()
    {
        /// <summary>
        /// Purpose                     : This function is used to add the lab tested parameter.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        string SampleID = Session["SampleID1"].ToString();
        TextBox txtParamTested = (TextBox)GVLabPFA.FooterRow.FindControl("txtParamTested");
        TextBox txtPFAVAlue = (TextBox)GVLabPFA.FooterRow.FindControl("txtPFAVAlue1");
        TextBox txtResult = (TextBox)GVLabPFA.FooterRow.FindControl("txtResult1");
        TextBox txtMethod = (TextBox)GVLabPFA.FooterRow.FindControl("txtMethod");
        TextBox txtRemark = (TextBox)GVLabPFA.FooterRow.FindControl("txtRemark");

        LaboratoryClient Client = new LaboratoryClient();
        Client.Open();
        string Result = Client.InserParameter_Old(SampleID, txtParamTested.Text, txtPFAVAlue.Text, txtResult.Text, txtMethod.Text, txtRemark.Text);
        Client.Close();
        ER_DIV.Visible = false;
        lbl_ER.Visible = false;
        tblMsg.Visible = false;


    }

    void GetParameters(string sampleid)
    {
        /// <summary>
        /// Purpose                     : This function is used to get the lab tested parameter.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            DataSet Ds = Client.GetTestedPara_Old(sampleid);
            Client.Close();
            if (Ds.Tables.Count > 0 && Ds.Tables[0].Rows.Count > 0)
            {
                PFATable = Ds.Tables[0];
                GVLabPFA.DataSource = PFATable;
                GVLabPFA.DataBind();
                Session["FinalTable"] = PFATable;
            }
            else
            {
                BindPFADetailsGrid();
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

    private void BindPFADetailsGrid()
    {

        /// <summary>
        /// Purpose                     : This function is used to bind the PFA details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();



        try
        {


            PFATable = new DataTable("dtPFADetails");

            DataColumn SamID = new DataColumn("SamID", typeof(string));
            PFATable.Columns.Add(SamID);
            DataColumn ParamTested = new DataColumn("ParamTested", typeof(string));
            PFATable.Columns.Add(ParamTested);
            DataColumn PFAValue = new DataColumn("PFAValue", typeof(string));
            PFATable.Columns.Add(PFAValue);
            DataColumn Method = new DataColumn("Method", typeof(string));
            PFATable.Columns.Add(Method);
            DataColumn Result = new DataColumn("Result", typeof(string));
            PFATable.Columns.Add(Result);
            DataColumn Remark = new DataColumn("Remark", typeof(string));
            PFATable.Columns.Add(Remark);
;

            Client.Open();
            string SampleID = Session["SampleID1"].ToString();
            
            DataSet Ds = Client.GetTestedPara_Old(SampleID);
	    Client.Close();
            PFATable = Ds.Tables[0];
            PFATable.Rows.Add("", "", "", "", "");
            Session["FinalTable"] = PFATable;
            GVLabPFA.DataSource = PFATable;
            GVLabPFA.DataBind();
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

    protected void GVLabPFA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblPFa = (Label)e.Row.FindControl("lbl_PmTest1");
            if (lblPFa != null)
            {
                if (lblPFa.Text == "")
                {
                    e.Row.Visible = false;
                }
            }

        }
    }

    protected void GVLabPFA_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

        if (e.CommandName == "DeleteRow")
        {

            Label lbl_paraName = (Label)row.FindControl("lbl_PmTest1");
            Label lbl_Value = (Label)row.FindControl("lblName");
            Label lblMethod = (Label)row.FindControl("lblMethod");
            Label lblResult = (Label)row.FindControl("lblCity");
            try
            {
                string Sampleid = Session["SampleID1"].ToString();
                DelTestpara(Sampleid, lbl_paraName.Text, lbl_Value.Text, lblResult.Text, lblMethod.Text);
                GetParameters(Sampleid);

            }
            catch (Exception)
            {


            }
        }

    }

    void DelTestpara(string sampleid, string Paratested, string value, string result, string method)
    {
        /// <summary>
        /// Purpose                     : This function is used to delete the lab tested parameters.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            string Del = Client.DelTestPara_Old(sampleid, Paratested, value, result, method);
            Client.Close();
            ER_DIV.Visible = false;
            lbl_ER.Visible = false;
            tblMsg.Visible = false;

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

    #endregion
    protected void txt_AnaStartDT_TextChanged(object sender, EventArgs e)
    {
        if (txt_AnaStartDT.Text != "")
        {
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string StrSampRcptDt = lbl_SampleReceiptDT.Text;
            string StrAnaStDt = txt_AnaStartDT.Text;
            DateTime SampRcptDt = DateTime.Parse(StrSampRcptDt, format);
            DateTime AnalysisStDt = DateTime.Parse(StrAnaStDt, format);
            if (AnalysisStDt < SampRcptDt)
            {
                lblAnaStartDt.Visible = true;
                txt_AnaStartDT.Text = "";
                txt_AnaStartDT.Focus();

            }
            else
            {
                lblAnaStartDt.Visible = false;

            }

            if (txt_AnaEndDT.Text != "")
            {

                string StrAnaEndDt = txt_AnaEndDT.Text;
                DateTime AnalysisEndDt = DateTime.Parse(StrAnaEndDt, format);
                if (AnalysisEndDt < AnalysisStDt)
                {
                    lblAnaEndDt.Visible = true;
                    txt_AnaEndDT.Text = "";
                    txt_AnaEndDT.Focus();

                }
            }

        }


    }
    protected void txt_AnaEndDT_TextChanged(object sender, EventArgs e)
    {
        if (txt_AnaStartDT.Text != "")
        {
            if (txt_AnaEndDT.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                string StrAnaEndDt = txt_AnaEndDT.Text;
                string StrAnaStDt = txt_AnaStartDT.Text;
                DateTime AnalysisEndDt = DateTime.Parse(StrAnaEndDt, format);
                DateTime AnalysisStDt = DateTime.Parse(StrAnaStDt, format);
                if (AnalysisEndDt < AnalysisStDt)
                {
                    lblAnaEndDt.Visible = true;
                    txt_AnaEndDT.Text = "";
                    txt_AnaEndDT.Focus();

                }
                else
                {
                    lblAnaEndDt.Visible = false;

                }
            }
        }
    }
    protected void GVLabPFA_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVLabPFA.EditIndex = e.NewEditIndex;
        BindPFADetailsGrid();
        btn_Submit.Enabled = false;
    }
    protected void GVLabPFA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        btn_Submit.Enabled = true;
        GVLabPFA.EditIndex = -1;
        BindPFADetailsGrid();
    }
    protected void GVLabPFA_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        LaboratoryClient client = new LaboratoryClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            string UniqueId = GVLabPFA.DataKeys[e.RowIndex].Value.ToString();
            TextBox TxtParameter = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtParameter");
            TextBox TxtFssValue = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtFssVal");
            TextBox TxtMethod = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtEditMethod");
            TextBox TxtResultValue = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtEditResult");
            TextBox TxtRemarks = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtEditRmk");
            MyProperties myProp = new MyProperties();
            myProp.QType = "10";
            if (Session["SampleID1"] != null)
            {
                myProp.SampleID = Session["SampleID1"].ToString();
            }
            myProp.ParameterName = TxtParameter.Text;
            myProp.FssValue = TxtFssValue.Text;
            myProp.ResultValue = TxtResultValue.Text;
            myProp.Method = TxtMethod.Text;
            myProp.ParamRemark = TxtRemarks.Text;
            myProp.UniqueId = GVLabPFA.DataKeys[e.RowIndex].Value.ToString();
            client.Open();
            int rtnVal = client.UpdateParmeterResult(myProp);
            client.Close();
            if (rtnVal == 1)
            {
                btn_Submit.Enabled = true;
                GVLabPFA.EditIndex = -1;
                BindPFADetailsGrid();
            }
        }
        catch (Exception Ex)
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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
        ////BindGridData(UpdateQuery);

    }
    private void HideGVButton()
    {
        /// <summary>
        /// Purpose                     : This function is used to hide the grid button in the lab tested parameter(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        foreach (GridViewRow gvRow in GVLabPFA.Rows)
        {
            LinkButton linkDel = (LinkButton)gvRow.FindControl("lnkDelete");
            LinkButton linkEdit = (LinkButton)gvRow.FindControl("btnEdit");
            linkEdit.Enabled = false;
            linkDel.Enabled = false;
        }
        Button btnAdd = (Button)GVLabPFA.FooterRow.FindControl("btnAOpersonAdd");
        btnAdd.Enabled = false;

    }

    void BindDataForPreview()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind data for Preview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        lblAnalysisStartDate.Text = txt_AnaStartDT.Text;
        lblAnalysisEndDate.Text = txt_AnaEndDT.Text;
        lblFinalRemarks.Text = txt_Remarks.Text;
        
        BindDocs(GV_DocAttachedPreview);

        lblSampIdPrvw.Text = lbl_SampleID.Text;
        lblLabIdPrvw.Text = lbl_LabID.Text;
        lblSmplRecDatePrvw.Text = lbl_SampleReceiptDT.Text;
        lblModPrvw.Text = lbl_ModeTransportation.Text;
        lblTypeofpckPrvw.Text = lbl_TypePacking.Text;
        lblPckConPrvw.Text = lbl_PackingCondition.Text;
        lblSmplConPrvw.Text = lbl_SampleCond.Text;
        lblLabCdeNo.Text = lbl_LabCode.Text;

        lblSmplDescPrvw.Text = lbl_Products.Text;
        lblExpanSDatePrw.Text = lblExpStartDate.Text;
        lblExpanEndDatePrw.Text = lblExpEndDate.Text;

        lblAnalysisResult.Text = drpdwn_Result.SelectedItem.Text;

        if (drpdwn_Result.SelectedValue.ToString() == "1")
        {
            lblAnalysisResult.Style .Add("Color", "Green");
        }
        else
        {
            lblAnalysisResult.Style .Add("Color", "Red");
        }


        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        Client.Open();
        DataSet Ds = Client.GetTestedPara_Old(SampleID1);
        Client.Close();
        if (Ds.Tables.Count > 0 && Ds.Tables[0].Rows.Count > 0)
        {
            Gv_TestPrmPreview.DataSource = Ds.Tables[0];
            Gv_TestPrmPreview.DataBind();

        }
        else
        {
            BindPFADetailsGrid();
        }

    }

    protected void btn_Finalsubmit_Click(object sender, EventArgs e)
    {
        InsertTestResults();
    }

    protected void btn_FinalCancel_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
    }

    protected void bind_labAnalyst()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the lab analyst.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            string LabID = Session["LabID"].ToString();
            DataSet ds = client.Bind_Analyst_Details(LabID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_foodAnalyst.DataSource = ds.Tables[0];
                ddl_foodAnalyst.DataTextField = "Employee_name";
                ddl_foodAnalyst.DataValueField = "Employee_ID";
                ddl_foodAnalyst.DataBind();
                ddl_foodAnalyst.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            else
            {
                ddl_foodAnalyst.Items.Insert(0, new ListItem("-Select-", "0"));
            }
        }
        catch (Exception Ex)
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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

}

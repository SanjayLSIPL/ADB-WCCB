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
using System.IO;
using System.Globalization;
using ReTest;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using Laboratory;
using ReTest;

public partial class Labs_Retest_ResultUpdate : System.Web.UI.Page
{
    Label lbl = new Label();
    string x, y, file = "", ErrMsg = "";

    DataTable PFATable = new DataTable();
    DataTable PFATable1 = new DataTable();
    DataTable DSTestValues = new DataTable();
    DataTable DSBTestVal = new DataTable();
    FSSAIProperty objProp = new FSSAIProperty();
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
            lbl_SampleID.Text = SampleID1;
            LabID = Session["LabID"].ToString();

            if (!IsPostBack)
            {
                lbl_SampleID.Text = SampleID1;
                Session["CID"] = lbl_SampleID.Text.Split('-').GetValue(0).ToString();
                bindApplication();
                BindDocs();
                BindPFADetailsGrid();
                UpdateChemTestDetail();
                UpdateBioTestDetail();
                //*******Added by Jitendra as on 09.07.2014********************//
                bind_labAnalyst();
                //************************************************************//
            }
        }
    }

    void BindDocs()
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

            GV_Docs.EmptyDataText = "No Documents has been forwarded with this sample!!";
            GV_Docs.DataSource = ds;
            GV_Docs.DataBind();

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
            string myDocURL = "../writereaddata/" + Hdn_Docs.Value;
            hyp_Docs.NavigateUrl = myDocURL;

        }
    }

    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/ReTest_TestResult.aspx");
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
            DateTime CurrentDate = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format);

            if (AnaSDT > CurrentDate || AnaEDT > CurrentDate)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis start date,Analysis end date can not be greater than today.')", true);
                Flag = false;
            }
            else if (txt_AnaEndDT.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis End Date, Result,  are mandatory fields.')", true);
                Flag = false;
            }
            else if (AnaSDT > AnaEDT)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Analysis Start date can not be greater than Analysis End date.')", true);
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
        /// Purpose                     : To bind the pending result.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {

            Client.Open();
            ds = Client.BindPendingResults1_Retest(LabID, SampleID1);
            Client.Close();
            lbl_LabCode.Text = ds.Tables[0].Rows[0]["LBCD"].ToString();
            lbl_LabID.Text = ds.Tables[0].Rows[0]["LBID"].ToString();
            lbl_ModeTransportation.Text = ds.Tables[0].Rows[0]["MDTRP"].ToString();
            lbl_PackingCondition.Text = ds.Tables[0].Rows[0]["PCKCOND"].ToString();
            lbl_SampleCond.Text = ds.Tables[0].Rows[0]["SMPLCOND"].ToString();
            lbl_SampleReceiptDT.Text = ds.Tables[0].Rows[0]["SMPLRDT"].ToString();
            lbl_Products.Text = ds.Tables[0].Rows[0]["PRDCT"].ToString();
            lbl_TypePacking.Text = ds.Tables[0].Rows[0]["TPCK"].ToString();
            lbl_Diff.Text = ds.Tables[0].Rows[0]["DIFF"].ToString();
            lblExpStartDate.Text = ds.Tables[0].Rows[0]["ExpStart"].ToString();
            lblExpEndDate.Text = ds.Tables[0].Rows[0]["ExpEnd"].ToString();

            if (int.Parse(lbl_Diff.Text) > 10)
            {
                Col_Diff.Style.Add("color", "Red");
            }
            else
            {
                Col_Diff.Style.Add("color", "Green");
            }
            file = ds.Tables[0].Rows[0]["RID"].ToString();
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

    void Result()
    {
        /// <summary>
        /// Purpose                     : To insert the final result.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            ReTestProperties Property = new ReTestProperties();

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

    
    protected void BtnClose_Click(object sender, EventArgs e)
    {
       
    }
    protected void BtnGo_Click(object sender, EventArgs e)
    {
        try
        {
            Result();
           tblMsg.Visible = true;
            SC_DIV.Visible = true;
            lbl_Success.Text = "Sample Test Result Details Updated Successfully.";
        }
        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred Details NOT saved : Try again later, If the problem persists contact programm vendor')", true);

        }

    }


    void UpdateChemTestDetail()
    {
        /// <summary>
        /// Purpose                     : To update the chemical test result of the retest application(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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

    void UpdateBioTestDetail()
    {
        /// <summary>
        /// Purpose                     : To update the biological test result of the retest application(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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

    
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        InsertTestResults();
    }

    public void InsertTestResults()
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the test details which is uploaded by the lab 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        int j = 0;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (ValidateSubmit())
            {
                objProp.LabID = Session["LabID"].ToString();
                objProp.SampleID = Session["SampleID1"].ToString();
                objProp.ConsignmentID = Session["CID"].ToString();
                objProp.AnalysisStartDate = txt_AnaStartDT.Text;
                objProp.AnalysisEndDate = txt_AnaEndDT.Text;
                objProp.TestResult = drpdwn_Result.SelectedItem.ToString();
                //****************Added by Jitendra as on 09.07.2014***********//
                objProp.FoodAnalyst = ddl_foodAnalyst.SelectedValue.Trim();
                objProp.FoodAnalystQualification = string.Empty;
                objProp.Remark = txt_Remarks.Text.Trim();
                //************************************************************//
		client.Open();
                j = client.InsertRe_TestDetails_Old(objProp);
		client.Close();
                if (j != 0)
                {
                    HideGVButton();
                    tblMsg.Visible = true;
                    ER_DIV.Visible = false;
                    //btn_ResultAnalysis.Enabled = false;
                    lbl_ER.Text = "";
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Analysis Result(s) Updated Successfully!!";
                    btn_Submit.Enabled = false;
                    btn_Cancel.Text = "Go Back";
                }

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

        ReTestClient Client = new ReTestClient();
        Client.Open();
        string Result = Client.ReTest_InserParameter(SampleID, txtParamTested.Text, txtPFAVAlue.Text, txtResult.Text, txtMethod.Text, txtRemark.Text);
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
        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            DataSet Ds = Client.ReTest_GetTestedPara(sampleid);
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
        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Status = string.Empty;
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
            Status = "before database connection"+ Session["SampleID1"].ToString();
            Client.Open();
            if (Session["SampleID1"] != "" && Session["SampleID1"] != null) // created by nandan rai (20/08/2015) add only if condition if (Session["SampleID1"] != "" || Session["SampleID1"] != null)
            {
                string SampleID = Session["SampleID1"].ToString();
                DataSet Ds = Client.ReTest_GetTestedPara(SampleID);
                Status = "After  database connection"+ SampleID;
                if (Ds.Tables.Count > 0)// created by nandan rai(17/08/2015) add only if condition  if (Ds.Tables.Count>0)
                {
                    PFATable = Ds.Tables[0];
                    PFATable.Rows.Add("", "", "", "", "");
                    Session["FinalTable"] = PFATable;
                    GVLabPFA.DataSource = PFATable;
                    GVLabPFA.DataBind();
                }
            }
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message +Status, ssn);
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

            if (lblPFa.Text == "")
            {
                e.Row.Visible = false;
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
        ReTestClient Client = new ReTestClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            string Del = Client.ReTest_DelTestPara(sampleid, Paratested, value, result, method);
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
            myProp.QType = "11";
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
            int rtnVal = client.UpdateParmeterResult(myProp);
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
    //*******Added by Jitendra as on 09.07.2014********************//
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

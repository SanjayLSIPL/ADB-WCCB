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
using System.Globalization;
using System.IO;
using Laboratory;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class Labs_AmendTestResult : System.Web.UI.Page
{
    FSSAIProperty objProp = new FSSAIProperty();

    Label lbl = new Label();
    string x, y, file = "", ErrMsg = "";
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
            tabRptMsg.Visible = false;
            SampleID1 = Session["SampleID1"].ToString();
            LabID = Session["LabID"].ToString();
            if (!IsPostBack)
            {
                lbl_SampleID.Text = SampleID1;
                Session["CID"] = lbl_SampleID.Text.Split('-').GetValue(0).ToString();
                bindApplication();
                BindDocs();
                BindPFADetailsGrid();
                bind_labAnalyst();//******************Added by jitendra as on 30.06.2014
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
        
            //string myDocURL = "../writereaddata/" + Hdn_Docs.Value;
//by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Hdn_Docs.Value;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Hdn_Docs.Value;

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
        InsertTestResults();
    }

    public void InsertTestResults()
    {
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

                //**********Added by jitendra as on 30.06.2014**********************//
                objProp.FoodAnalyst = ddl_foodAnalyst.SelectedValue.Trim();
                objProp.FoodAnalystQualification = string.Empty;
                objProp.Remark = txt_Remarks.Text.Trim();

               //*******************************************************************//
		client.Open();
                j = client.InsertTestDetails_Old(objProp);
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
                    trSubmit.Visible = false;
                    tabReport.Visible = true;
                    btn_Submit.Enabled = false;
                    btn_Cancel.Text = "Go Back";
                    drpdwn_Result.Enabled = false;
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
    bool ValidateSubmit()
    {
        /// <summary>
        /// Purpose                     : This function is used the validate the date time and other controls which is used on this page. 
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
            ds = Client.BindPendingResults1_SentClarification(LabID, SampleID1);
            Client.Close();
            BindMaster(ds.Tables[0]);
            GVLabPFA.DataSource = ds.Tables[1];
            GVLabPFA.DataBind();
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
            //lbl_Diff.Text = dt.Rows[0]["DIFF"].ToString();
            lblExpStartDate.Text = dt.Rows[0]["ExpStart"].ToString();
            lblExpEndDate.Text = dt.Rows[0]["ExpEnd"].ToString();
            txt_AnaStartDT.Text = dt.Rows[0]["ASDT"].ToString();
            txt_AnaEndDT.Text = dt.Rows[0]["ASET"].ToString();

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

    
    void BindChemTestDetail()
    {
        /// <summary>
        /// Purpose                     : To get the details of chemical testing for Clarification which is done by lab. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        LaboratoryClient Client = new LaboratoryClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            MyProperties myProp = new MyProperties();
            myProp.QType = "2";
            myProp.SampleID = Session["SampleID1"].ToString();
            Client.Open();
            DataSet ds = Client.GetChemDtlsforClarify(myProp);
            Client.Close();
            Session["DSTestValues"] = ds.Tables[0];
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
            CF.WCFProxyHandlingContracts(ref Client);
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

            DataColumn resultVal = new DataColumn("ResultValue");
            dt.Columns.Add(resultVal);

            DataColumn remark = new DataColumn("Remarks");
            dt.Columns.Add(remark);

            DataColumn valStart = new DataColumn("ValueStart");
            dt.Columns.Add(valStart);

            DataColumn uniqId = new DataColumn("UnId");
            dt.Columns.Add(uniqId);

            for (int i = 0; i < foundPestirows.Length; i++)
            {
                dt.Rows.Add(foundPestirows[i]["TestSubCategoryName"].ToString(), foundPestirows[i]["TestParametersName"].ToString(),
                foundPestirows[i]["StandardValue"].ToString(), foundPestirows[i]["TestMethod"].ToString(), foundPestirows[i]["Discipline"].ToString(),
                foundPestirows[i]["TestSubCategoryCode"].ToString(), foundPestirows[i]["TestParamCode"].ToString(),
                foundPestirows[i]["ResultValue"].ToString(), foundPestirows[i]["Remarks"].ToString(), foundPestirows[i]["ValueStart"].ToString(),
                foundPestirows[i]["UnId"].ToString());
            }

            DataView dv = new DataView(dt);
            dv.Sort = "TestParametersName ASC";
            gv.DataSource = dv;
            gv.DataBind();
        }
    }

    void BindBioTestDetail()
    {
        /// <summary>
        /// Purpose                     : To get the details of Biological testing for Clarification which is done by lab. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        LaboratoryClient Client = new LaboratoryClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            MyProperties myProp = new MyProperties();
            myProp.SampleID = Session["SampleID1"].ToString();
            Client.Open();
            DataSet ds = Client.GetBioDtlsforClarify(myProp);
            Client.Close();
            Session["DSBTestVal"] = ds.Tables[0];
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData1"] = ds.Tables[0];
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
            CF.WCFProxyHandlingContracts(ref Client);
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

            DataColumn resultVal = new DataColumn("ResultValue");
            dt2.Columns.Add(resultVal);

            DataColumn remark = new DataColumn("Remarks");
            dt2.Columns.Add(remark);

            DataColumn valStart = new DataColumn("ValueStart");
            dt2.Columns.Add(valStart);

            DataColumn uniqId = new DataColumn("UnId");
            dt2.Columns.Add(uniqId);

            for (int i = 0; i < foundPestirows1.Length; i++)
            {
                dt2.Rows.Add(foundPestirows1[i]["TestSubCategoryName"].ToString(), foundPestirows1[i]["TestParametersName"].ToString(),
                foundPestirows1[i]["StandardValue"].ToString(), foundPestirows1[i]["TestMethod"].ToString(), foundPestirows1[i]["Discipline"].ToString(),
                foundPestirows1[i]["TestSubCategoryCode"].ToString(), foundPestirows1[i]["TestParamCode"].ToString(),
                foundPestirows1[i]["ResultValue"].ToString(), foundPestirows1[i]["Remarks"].ToString(), foundPestirows1[i]["ValueStart"].ToString(),
                foundPestirows1[i]["UnId"].ToString());
            }
            DataView dv1 = new DataView(dt2);
            dv1.Sort = "TestParametersName ASC";
            gv1.DataSource = dv1;
            gv1.DataBind();
        }
    }
    

    #region

    protected void btnAOpersonAdd_Click(object sender, EventArgs e)
    {
        //AddPFADetails();
        AddParameters();
        GetParameters(Session["SampleID1"].ToString());
    }

    void AddParameters()
    {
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
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();



        try
        {
            //if (Session["PFATable"] != null)
            //{
            //    Session.Remove("PFATable");
            //}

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


            //Session["PFATable"] = PFATable;
            //DataTable DataTableBranch = (DataTable)Session["PFATable"];

            Client.Open();
            string SampleID = Session["SampleID1"].ToString();
            DataSet Ds = Client.GetTestedPara_Old(SampleID);
            PFATable = Ds.Tables[0];
            PFATable.Rows.Add("", "", "", "", "");
            Session["FinalTable"] = PFATable;
            GVLabPFA.DataSource = PFATable;
            GVLabPFA.DataBind();
            //if (GVLabPFA.Rows.Count < 1)
            //{
            //   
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
        //else if (e.CommandName == "Edit")
        //{
        //    PFATable.Rows[row.RowIndex].BeginEdit();
        //    PFATable.Rows[row.RowIndex]["CHA_LicenceNo"] = txtChaLicense.Text.ToString();
        //    if (PFATable.Rows[row.RowIndex]["CHA_AuthID"].ToString() != "")
        //    {
        //        string ID = PFATable.Rows[row.RowIndex]["CHA_AuthID"].ToString().Substring(0, 15);
        //        string Suffix = PFATable.Rows[row.RowIndex]["CHA_AuthID"].ToString().Substring(16, 2);
        //        ID = txtChaLicense.Text.ToString();
        //        PFATable.Rows[row.RowIndex]["CHA_AuthID"] = ID + "_" + Suffix;
        //    }
        //    PFATable.Rows[row.RowIndex].EndEdit();
        //}
    }

    void DelTestpara(string sampleid, string Paratested, string value, string result, string method)
    {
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


    protected void lnkGenRpt_Click(object sender, EventArgs e)
    {
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        DateTime dtt = Convert.ToDateTime(DateTime.Now, format);
        DateTime dtt1 = Convert.ToDateTime("06/2/2015", format);
        Session["SID"] = lbl_SampleID.Text;
        if (dtt >= dtt1)
        {
            Response.Redirect("LabTestedReportBformat.aspx", false);
        }
        else
        {
            Response.Redirect("LabTestedReport.aspx", false);
        }

    }

    protected void btnUpldRpt_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To upload the lab Test report after clarification.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2013
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        SC_DIV.Visible = false;
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {

            string sampId = Session["SampleID1"].ToString();
            int fileSize = fileRpt.PostedFile.ContentLength;
            if (fileSize > 3145728)
            {
                return;
            }
             string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(fileRpt.PostedFile.FileName));
            if (ext == ".PDF" || ext == ".pdf")
            {
               //**************By jitendra as  on 15-01-2015************************//
                string fileName = "ANALYSIS_REP_" + sampId + "_" + datetime + ext;
                string FilePath = "LabDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
                clsFileUpload.CHA_Doc_Save(fileRpt, fileName);

                //************ADDED BY JITENDRA AS ON 18.06.2015************************************//

                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path1 + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    Session["Prd_DocFileName"] = null;
                    if (File.Exists(PathF1))
                    {
                        Session["Prd_DocFileName"] = null;
                        File.Delete(PathF1);
                        lblErrAtt.Visible = true;
                        lblErrAtt.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    MyProperties myProp = new MyProperties();
                    myProp.QType = "1";
                    myProp.SampleID = sampId;
                    myProp.ReportID = fileName;
                    client.Open();
                    DataSet dsRptId = client.InsertlabRpt(myProp);
                    client.Close();
                    if (dsRptId.Tables.Count > 0)
                    {
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                        hypViewNRpt.Visible = true;
                        lnkRemovePDF.Visible = true;
                        hypViewNRpt.NavigateUrl = myDocURL;
                        hypPreTestRpt.NavigateUrl = dsRptId.Tables[0].Rows[0]["RptId"].ToString();
                        hypPreTestRpt.Enabled = true;
                        TR_OLDR.Visible = true;
                        fileRpt.Visible = false;
                        btnUpldRpt.Visible = false;
                        regRpt.Visible = false;
                    }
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
    protected void btnSubAnalysisDtl_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This function is used to update the lab test report after lab clarification.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2013
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        if (hypViewNRpt.Visible == false && hypViewNRpt.NavigateUrl == "")
        {
            SC_DIV.Visible = false;
            tabRptMsg.Visible = true;
            return;
        }
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            MyProperties myProp1 = new MyProperties();
            myProp1.QType = "4";
            myProp1.ClarifyRmk = txtLabRmk.Text.Trim();
            myProp1.SampleID = Session["SampleID1"].ToString();
            client.Open();
            int rtnVal = client.UpdtClarificationDtls(myProp1);
            client.Close();
            if (rtnVal == 1)
            {
                Response.Redirect("LstClarified.aspx", false);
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

    protected void lnkRemovePDF_Click(object sender, EventArgs e)
    {
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkRemovePDF = (LinkButton)sender; //Gets id of the button clicked
            string hdnSID = lbl_SampleID.Text.Trim();

            //client.Open();
            //client.Delele_SignedPDF(hdnSID, Session["LabID"].ToString());
            //client.Close();

            fileRpt.Visible = true;
            btnUpldRpt.Visible = true;
            lnkRemovePDF.Visible = false;
            hypViewNRpt.NavigateUrl = "";
            hypViewNRpt.Visible = false;

            //if ((System.IO.File.Exists(hdnRptID.Value)))
            //{
            //    System.IO.File.Delete(fileName);
            //}

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMT";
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }


    }

    protected void GVLabPFA_RowEditing(object sender, GridViewEditEventArgs e)
    {
        btn_Submit.Enabled = false;
        GVLabPFA.EditIndex = e.NewEditIndex;
        GetValueforEdit();
    }
    protected void GVLabPFA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        btn_Submit.Enabled = true;
        GVLabPFA.EditIndex = -1;
        GetValueforEdit();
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
                GetValueforEdit();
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
        //BindGridData(UpdateQuery);

    }
    protected void GetValueforEdit()
    {
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string SampleID = null;
            Client.Open();
            if (Session["SampleID1"] != null)
            {
              SampleID = Session["SampleID1"].ToString();
            }
            DataSet Ds = Client.GetTestedPara_Old(SampleID);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                GVLabPFA.DataSource = Ds.Tables[0];
                GVLabPFA.DataBind();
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
    private void HideGVButton()
    {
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

    //***************Added by jitendra as on 30-06-2014******************************//
    protected void bind_labAnalyst()
    {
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
    //*******************************************************************************//


}

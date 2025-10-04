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
using Laboratory;
using System.Data.SqlClient;
using System.Globalization;
using FSSAI_ImportLogin;
using FSSAI_Officer;


public partial class Labs_LabTestDetails : System.Web.UI.Page
{
    string x = "";
    string SampleID, Mode, ConsignmentID, LabID, HS;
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
        DateTimeFormatInfo format1 = new DateTimeFormatInfo();
        format1.ShortDatePattern = "dd/MM/yyyy";
        DateTime CurrentDate1 = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format1);

        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            Mode = Session["Mode"].ToString();
            ConsignmentID = Session["ConsignmentID"].ToString();
            LabID = Session["LabID"].ToString();
            SampleID = Session["SampleID"].ToString();
            if (!IsPostBack)
            {
                lbl_SampleID.Text = SampleID;
                lbl_ModeTransportation.Text = Mode;
                BindPackType();
                BindTests();
                BindDocs();
                visibleControls();
                // added by nandan rai date 29/10/2015
                currentYear();
           
            }
            showLabellingInfo();
         }
       
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "blur", "SetBlurMethod();", true);
        
    }


    void BindPackType()
    {
        /// <summary>
        /// Purpose                     : To Bind the dropdown list with the packing type.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            Client.Open();
            ds = Client.BindPackType();
            drpdwn_TypeOfPacking.DataSource = ds;
            drpdwn_TypeOfPacking.DataTextField = "PT";
            drpdwn_TypeOfPacking.DataValueField = "SR";
            drpdwn_TypeOfPacking.DataBind();
            drpdwn_TypeOfPacking.Items.Insert(0, new ListItem("-Select-", "0"));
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

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To submit the application to Updation of Sample Receipt Detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
      
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        DateTime CurrentDate = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format);
        DateTime SmplRDT = DateTime.Parse(txt_SamplereceiptDt.Text, format);

        //**********Commented by Jitendra as on 21.07.2014*************************************//
        DateTime? ExpStDate = null;
        DateTime? ExpEnDate = null;

        //End
        //**************Commented Added by Jitendra as on 21.07.2014********************
        DateTime SmplDisptDT = DateTime.Parse(Session["SampleDispachDt"].ToString(), format);
   
         //**********Commented by Jitendra as on 21.07.2014*************************************//
       
        if (!string.IsNullOrEmpty(Convert.ToString(txtExpAnaStrDate.Text.Trim())) && !string.IsNullOrEmpty(Convert.ToString(txtExpAnaEndDate.Text.Trim())))
        {
            ExpStDate = DateTime.Parse(txtExpAnaStrDate.Text, format);
            ExpEnDate = DateTime.Parse(txtExpAnaEndDate.Text, format);
        }
        //End
        if (txt_LabCode.Text == "" || txt_SamplereceiptDt.Text == "" || drpdwn_PackCondition.SelectedValue == "0" || drpdwn_SampleCond.SelectedValue == "0" || drpdwn_TypeOfPacking.SelectedValue == "0")
        {
            rowError.Visible = true;
            lbl_ErrorMessage.Text = "Please Select a Value for Type of Packing, Packing Condition and Sample Condition";
            lbl_ErrorMessage.ForeColor = System.Drawing.Color.Red;
        }
        //************Added By jitendra as on 21.11.2014*****************************// 
        else if (SmplRDT < SmplDisptDT)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Sample received date can not be less than Sample dispatch date.')", true);
          
        }
        else if (SmplRDT > CurrentDate)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Sample received date can not be greater than today.')", true);
            
        }
            
        else if (drpdwn_SampleCond.SelectedValue == "2" && string.IsNullOrEmpty(Convert.ToString(txtRemSC.Text.Trim())))//**********Commented by Jitendra as on 21.07.2014
        {
             ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Remarks on Sample Conditions.')", true);
          
           
        }

        else if (ExpStDate > ExpEnDate)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Expected Analysis Start Date can not be later than Expected Analysis End Date.')", true);
           
        }
        else if (ExpStDate < SmplRDT)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Expected Analysis Start Date can not be earlier than sample received date.')", true);
            
        }
	else if (drpdwn_TypeOfPacking.SelectedIndex == 13 && txtOtherPackType.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please enter other packing type')", true);
           
            txtOtherPackType.Focus();
        }
        
        else
        {
            try
            {
               if (ValidateSubmit())// Added by jitendra as on 01.07.2014
                {
                   InsertSampleAck();
                    if (x == "1")
                    {

                        tbl_Main.Visible = false;
                        tblMsg.Visible = true;
                        SC_DIV.Visible = true;
                        lbl_Success.Text = "Sample Receipt Details Updated Successfully.";
                        btn_Submit.Enabled = false;

                    }
                    else
                    {
                        rowError.Visible = true;
                        lbl_ErrorMessage.Visible = true;
                        lbl_ErrorMessage.Text = "Error : Details NOT Saved,Try Again";
                     }
        
                 }
            }
            catch (Exception Ex)
            {
                rowError.Visible = true;
                lbl_ErrorMessage.Visible = true;
                lbl_ErrorMessage.Text = "Fatal Error : Contact Program Vendor, Error code-710";
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    void InsertSampleAck()
    {
        /// <summary>
        /// Purpose                     : To insert the sample details after test. 
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            Client.Open();
           string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
            DateTime fromTm = Convert.ToDateTime(FromTime);
            MyProperties Property = new MyProperties();
            Property.SampleID = SampleID;
            Property.ConsignmentID = ConsignmentID;
            Property.LabCodeNo = txt_LabCode.Text.Replace("'", "").Trim();
            Property.PackingCondition = drpdwn_PackCondition.SelectedItem.Text;
            Property.SampleReceiptDate = txt_SamplereceiptDt.Text.Trim();
            Property.SampleCondition = drpdwn_SampleCond.SelectedItem.Text;

 if (drpdwn_TypeOfPacking.SelectedIndex == 13)
            {
                Property.TypeofPacking = txtOtherPackType.Text;
            }
            else
            {
                Property.TypeofPacking = drpdwn_TypeOfPacking.SelectedItem.Text;
            }
            Property.CreatedBy = LabID;
            Property.SampleReceiptTime = fromTm.TimeOfDay.ToString();
            Property.ExpectedAnalysisStartDate = txtExpAnaStrDate.Text;
            Property.ExpectedAnalysisEndDate = txtExpAnaEndDate.Text;
            Property.DispatchDate = hdnDSDate.Value;
            Property.RemarkSC = txtRemSC.Text;
            Property.RemarkPC = txtRemPC.Text;

            //AddedControl by Vaseem Ahamad
            //*********************************************CREATED BY NANDAN RAI DATE 21/10/2015**************************************************

            string manfalg = "N";
            if (chkdate.Checked == true)
            {
                manfalg = "Y";
                if (DdlMan_month.SelectedValue != "" && DdlMan_Year.SelectedValue != "")
                {
                    string manfdate = "01/" + DdlMan_month.SelectedValue + "/" + DdlMan_Year.SelectedValue;

                    Property.ManufactureDate = manfdate;
                }
                else
                {
                    Property.ManufactureDate = "";
                }

            }
            else
            {
                Property.ManufactureDate = txtManufactureDate.Text;
            }

            Property.MANF_FLAG = manfalg;

            //*********************************************End Nandan rai**************************************************
            Property.BestbeforeDate = txtBestBeforeDate.Text;
            Property.RemarksVg_Nvg = txtVegNonvag.Text;
            Property.RemarksIngredients =txtRemarksIngredients.Text;
            Property.RemarksNI = txtNutritionalInformation.Text;
            Property.RemarksFA =  txtFoodAdditives.Text;
            Property.InstructionForUse = "";// txtInstructionforUse.Text;
            Property.LotBatchNo = txtlotbatchno.Text;
            Property.LabelDetailsSufficeint = ddllabbllingsufficient.SelectedValue;
            Property.RefNo = txtRefNo.Text;
            Property.VolAndWeight = txtvolandweight.Text;
            Property.PhysicalAppearance = txtPhysicalApp.Text.Trim();
            Property.RegulationNo = txtRegulationNo.Text.Trim();
            Property.Unit = ddlUnit.SelectedItem.Text.Trim();
            //***********Added By Jitendra as on 14.10.2015*****************//
            Property.ManufactureDetails = txtMDetails.Text.Trim();
            Property.ItemCode = Convert.ToString(Session["ItemCode"]);
             x = Client.InsertSampleAck(Property);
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

    void BindTests()
    {
        /// <summary>
        /// Purpose                     : To Bind the test cases to be performs. 
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindTestToPerform(SampleID, Convert.ToString(Session["ConsignmentID"]), Convert.ToString(Session["ItemCode"]));
            rep_TestToPerform.DataSource = ds;
            rep_TestToPerform.DataBind();
            lbl_Products.Text = ds.Tables[0].Rows[0]["PRDCT"].ToString();
            HS = ds.Tables[0].Rows[0]["HS"].ToString();
            Session["HSCode"] = HS;
            hdnDSDate.Value = ds.Tables[1].Rows[0]["DSDT"].ToString();
            lblRemarksAO.Text = ds.Tables[1].Rows[0]["Remarks"].ToString();
            lblEndUsesRmrks.Text = ds.Tables[1].Rows[0]["EndUsesRemarks"].ToString();
            txtMDetails.Text = ds.Tables[3].Rows[0]["MDetails"].ToString();
            Client.Close();

            if (ds.Tables[2].Rows.Count > 0)
            {
                td_prdoc.Visible = true;
                td_prdocview.Visible = true;
                lnkprddocview.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[2].Rows[0]["DocFile"].ToString();
            }

            chkPendingApplication();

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }

      ///Added to  check pending dispatch date should not be less then 24 hr before
    void chkPendingApplication()
    {

        DataTable MyDs = (DataTable)Session["BindGrid"];
        int Pending = 0;
        DateTime CurrentDate = DateTime.Now.AddDays(-1);
        for (int i = 0; i < MyDs.Rows.Count; i++)
        {
            DateTime DateOfDispatch = Convert.ToDateTime(MyDs.Rows[i].ItemArray[10]);
            if (DateOfDispatch < CurrentDate)
            {
                Pending = Pending + 1;
            }

        }
        if (Pending >= 1)
        {
            Control myControlMenu = Page.Master.FindControl("menu");
            if (myControlMenu != null)
            {
                myControlMenu.Visible = false;
            }
        }
    }


    void BindDocs()
    {
        /// <summary>
        /// Purpose                     : To Bind the document with forwarded with this sample. 
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            Client.Open();
            ds = Client.BindDocs(SampleID);

            GV_Docs.EmptyDataText = "No Documents has beeen forwarded with this sample..!!!";
            GV_Docs.DataSource = ds;
            GV_Docs.DataBind();

            
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[1].Rows[0]["AORemark"])) && ds.Tables[1].Rows[0]["ShowRemarkToLab"].ToString() == "Y")
            {
                fsScrRmrk.Visible = true;

                grdAORmrk.DataSource = ds.Tables[1];
                grdAORmrk.DataBind();
            }
            else
            {
                fsScrRmrk.Visible = false;
            }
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
        /// Purpose                     : GV_Docs_RowDataBound event used to attach the information with hyperlink.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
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
        Response.Redirect("~/Labs/LabHome.aspx");
    }
    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/LabHome.aspx");
    }

    protected void lnkBtnView_Click(object sender, EventArgs e)
    {
        BindDetails();
        BindBiologicalDetails();
        MPE1.Show();
    }


    void BindDetails()
    {
        /// <summary>
        /// Purpose                     : To Bind Chemical Parameters Details To Be Tested.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : LabTestDetails.aspx
        /// </summary>

        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            //string LabID = Session["LabID"].ToString();
            string ConsignmentID = Session["ConsignmentID"].ToString();
            string HS = Session["HSCode"].ToString();
            DataSet ds = client.BindDetails(HS);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData"] = ds.Tables[0];
                legend.InnerText = ds.Tables[0].Rows[0]["DisciplineName"].ToString() + " Parameter(s)";
                dtlst1.DataSource = ds.Tables[0].DefaultView.ToTable(true, "TestSubCategoryName"); ;
                dtlst1.DataBind();
            }
            else
            {
                //lbl_Messege.Text = "Test Parameter Details Are Not Available For This Product! ";
                legend.Visible = false;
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

            for (int i = 0; i < foundPestirows.Length; i++)
            {
                dt.Rows.Add(foundPestirows[i]["TestSubCategoryName"].ToString(), foundPestirows[i]["TestParametersName"].ToString(), foundPestirows[i]["StandardValue"].ToString(), foundPestirows[i]["TestMethod"].ToString());
            }
            DataView dv = new DataView(dt);
            dv.Sort = "TestParametersName ASC";
            gv.DataSource = dv;
            gv.DataBind();
        }
    }


    void BindBiologicalDetails()
    {
        /// <summary>
        /// Purpose                     : To Bind Biological Parameters Details To Be Tested.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : LabTestDetails.aspx
        /// </summary>

        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            //string LabID = Session["LabID"].ToString();
            string ConsignmentID = Session["ConsignmentID"].ToString();
            string HS = Session["HSCode"].ToString();
            DataSet ds = client.BindBiologicalDetails(HS);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData1"] = ds.Tables[0];
                legend1.InnerText = ds.Tables[0].Rows[0]["DisciplineName"].ToString() + " Parameter(s)";
                dtlst11.DataSource = ds.Tables[0].DefaultView.ToTable(true, "TestSubCategoryName"); ;
                dtlst11.DataBind();
                legend1.Visible = true;
            }
            else
            {
                legend1.Visible = false;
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

            for (int i = 0; i < foundPestirows1.Length; i++)
            {
                dt2.Rows.Add(foundPestirows1[i]["TestSubCategoryName"].ToString(), foundPestirows1[i]["TestParametersName"].ToString(), foundPestirows1[i]["StandardValue"].ToString(), foundPestirows1[i]["TestMethod"].ToString());
            }
            DataView dv1 = new DataView(dt2);
            dv1.Sort = "TestParametersName ASC";
            gv1.DataSource = dv1;
            gv1.DataBind();
        }
    }
  
    protected void txtExpAnaStrDate_TextChanged(object sender, EventArgs e)
    {
        
        if (txt_SamplereceiptDt.Text != "")
        {
            if (txtExpAnaStrDate.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";               
                string StrsmplRcptDt = txt_SamplereceiptDt.Text;
                string StrExpStartDt = txtExpAnaStrDate.Text;              
                DateTime SampRcptDate = DateTime.Parse(StrsmplRcptDt, format);
                DateTime ExpAnaStartDt = DateTime.Parse(StrExpStartDt, format);
                if (SampRcptDate > ExpAnaStartDt)
                {
                    lblExpStDtMsg.Visible = true;                             
                    txtExpAnaStrDate.Text = "";
                    txtExpAnaStrDate.Focus();

                }
                else
                {
                    lblExpStDtMsg.Visible = false;
                }

                if (txtExpAnaEndDate.Text != "")
                {
                    string StrExpEndDt = txtExpAnaEndDate.Text;
                    DateTime ExpAnaEndDt = DateTime.Parse(StrExpEndDt, format);
                    if (ExpAnaEndDt < ExpAnaStartDt)
                    {
                        lblExpAnaEndMsg.Visible = true;
                        txtExpAnaEndDate.Text = "";
                        txtExpAnaEndDate.Focus();

                    }
                }

            }
          
        
        }
       
    }
    protected void txtExpAnaEndDate_TextChanged(object sender, EventArgs e)
    {
       
        if (txtExpAnaStrDate.Text != "")
        {
            if (txtExpAnaEndDate.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                string StrExpEndDt = txtExpAnaEndDate.Text;
                string StrExpStartDt = txtExpAnaStrDate.Text;
                DateTime ExpAnaEndDt = DateTime.Parse(StrExpEndDt, format);
                DateTime ExpAnaStartDt = DateTime.Parse(StrExpStartDt, format);
                if (ExpAnaEndDt < ExpAnaStartDt)
                {
                    lblExpAnaEndMsg.Visible = true;
                    txtExpAnaEndDate.Text = "";
                    txtExpAnaEndDate.Focus();

                }
                else
                {
                    lblExpAnaEndMsg.Visible = false;
                
                }
            }
        
        }
      
    }

    protected void drpdwn_TypeOfPacking_SelectedIndexChanged(object sender, EventArgs e)
    {
       
        if (drpdwn_TypeOfPacking.SelectedIndex == 13)
        {
            txtOtherPackType.Visible = true;
        }
        else
        {
            txtOtherPackType.Visible = false;
        }
    }
    protected void ddllabbllingsufficient_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        showLabellingInfo();
        
    }
    void showLabellingInfo()
    {
        if (ddllabbllingsufficient.SelectedItem.Text == "Yes")
        {
            trIngrediente.Visible = true;
            trFood.Visible = true;
            trBestBefore.Visible = true;
            trPacking.Visible = true;
            trUnit.Visible = true;
        }
        else
        {
            trIngrediente.Visible = false;
            trFood.Visible = false;
            trBestBefore.Visible = false;
            trPacking.Visible = false;
            trUnit.Visible = false;

        }
    }

    
    bool ValidateSubmit()
    {
        /// <summary>
        /// Purpose                     : btn_Submit_Click event used to update the sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2014
        /// Modification History        : Comments Added by Jitendra on 01-07-2014
        /// </summary>
        bool Flag = true;
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            //// ***********************************************  Added By nandan rai date 30/10/2015****************************************//
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            //DateTime bestdate = DateTime.Parse(txtBestBeforeDate.Text, format);

            //************************************************************ End Nandan Rai ****************************************************//
          
          if (ddllabbllingsufficient.SelectedValue == "Y")
            {
            if (string.IsNullOrEmpty(Convert.ToString(txtExpAnaStrDate.Text.Trim())) || string.IsNullOrEmpty(Convert.ToString(txtExpAnaEndDate.Text.Trim())))
            {
                return Flag;
            }
     
          if ( string.IsNullOrEmpty(Convert.ToString(txtRemarksIngredients.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter List of Ingredient.')", true);
                Flag = false;
            }
            else if (string.IsNullOrEmpty(Convert.ToString(txtNutritionalInformation.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Nutritional Information.')", true);
                Flag = false;
            }
            else if (string.IsNullOrEmpty(Convert.ToString(txtVegNonvag.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Declaration Regarding Veg or Non-veg.')", true);
                Flag = false;
            }
            else if (string.IsNullOrEmpty(Convert.ToString(txtFoodAdditives.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Declaration regarding food additives.')", true);
                Flag = false;
            }
           // else if (string.IsNullOrEmpty(Convert.ToString(txtBestBeforeDate.Text)))
           // {

             //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter best before date.')", true);
             //   Flag = false;
            //}
            else if (string.IsNullOrEmpty(Convert.ToString(txtlotbatchno.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Lot/Code/Batch No.')", true);
                Flag = false;
            }
          //else if (string.IsNullOrEmpty(Convert.ToString(txtManufactureDate.Text)) && chkdate.Checked == false)
          //{
          //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter manufacturing date.')", true);
          //    Flag = false;
          //}
            else if (string.IsNullOrEmpty(Convert.ToString(txtvolandweight.Text)))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Volume/Weight.')", true);
                Flag = false;
            }
            else if (ddlUnit.SelectedItem.Text=="--Select--")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Select Unit.')", true);
                Flag = false;
            }
          //// ***********************************************  Added By nandan rai date 30/10/2015****************************************//

          //else if (chkdate.Checked == true)
          //{
          //    if (DdlMan_month.SelectedValue == "" && DdlMan_Year.SelectedValue == "")
          //    {
          //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Select manufacturing/Packing date.')", true);
          //        Flag = false;
          //    }
          //    else
          //    {
          //        DateTime manfmydate = DateTime.Parse(DdlMan_month.SelectedValue + "/" + "01" + "/" + DdlMan_Year.SelectedValue);
          //       // if (bestdate < manfmydate)
          //       // {
          //         //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Date of manufacturing/Packing should be less than Best before and Use by date.')", true);
          //          //  Flag = false;
          //        //}

          //    }
          //}
          //else
          //{
          //    if (txtManufactureDate.Text != "")
          //    {
          //       //if (DateTime.Parse(txtBestBeforeDate.Text) < DateTime.Parse(txtManufactureDate.Text))
          //       //{
          //       //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Date of manufacturing/Packing should be less than Best before and Use by date.')", true);
          //       //    Flag = false;
          //       //}
          //    }
          //}
                //************************************************************ End Nandan Rai ****************************************************//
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
    protected void drpdwn_SampleCond_SelectedIndexChanged(object sender, EventArgs e)
    {
        visibleControls();
    }
    void visibleControls()
    {
        if (drpdwn_SampleCond.SelectedValue == "2")
        {
            samplecon1.Visible = true;
            // txtRemSC1.Visible = true;
            samplecon.Visible = false;
            txtRemSC.Visible = true;
            ExpAnalysisDate.Visible = false;
            ddllabbllingsufficient.SelectedValue = "N";
            showLabellingInfo();
            trRegNo.Visible = false;
        }
        if (drpdwn_SampleCond.SelectedValue == "1" || drpdwn_SampleCond.SelectedValue == "0")
        {
            samplecon.Visible = true;
            txtRemSC.Visible = true;
            samplecon1.Visible = false;
            // txtRemSC1.Visible = false;
            ExpAnalysisDate.Visible = true;
            ddllabbllingsufficient.SelectedValue = "Y";
            showLabellingInfo();
            trRegNo.Visible = true;
        }
    }
    // created by nandan rai date 29/10/2015
    protected void chkdate_CheckedChanged(object sender, EventArgs e)
    {
        if (chkdate.Checked == true)
        {
            txtManufactureDate.Visible = false;
            DdlMan_month.Visible = true;
            DdlMan_Year.Visible = true;
        }
        else
        {
            txtManufactureDate.Visible = true;
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
        }
    }
    protected void currentYear()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind current year.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2016
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        int year = Convert.ToInt32(DateTime.Now.Year);
        for (int i = 2011; i <= year; i++)
        {
            DdlMan_Year.Items.Add(i.ToString());
        }
        DdlMan_Year.Items.Insert(0, new ListItem("Year", ""));
    }
    // End Nandan Rai

}

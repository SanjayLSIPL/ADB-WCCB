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
using System.Data.SqlClient;
using System.Globalization;
using ReTest;
using FSSAI_ImportLogin;
using Laboratory;

public partial class Labs_ReTest_LabTestDetails : System.Web.UI.Page
{
    string x = "";
    string LabID, SampleID, Mode, ConsignmentID;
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
            LabID = Session["LabID"].ToString();
            SampleID = Session["SampleID"].ToString();
            Mode = Session["Mode"].ToString();
            ConsignmentID = Session["ConsignmentID"].ToString();

            if (!IsPostBack)
            {
                lbl_SampleID.Text = SampleID;
                lbl_LabID.Text = LabID;
                lbl_ModeTransportation.Text = Mode;
                BindSample_Details();
                visibleControls();

                // ceated by nandan rai date 03/11/2015
                currentYear();
            }
            //Added by Jitendra as on 09.07.2014************************//
            showLabellingInfo();
         
        }

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "blur", "SetBlurMethod();", true);
    }

    void BindSample_Details()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) Forwarded By Authorized Officers For Re-Test.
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
            ds = Client.BindSample_DetailsForAckn(SampleID);
            Client.Close();
            drpdwn_TypeOfPacking.DataSource = ds.Tables[0];
            drpdwn_TypeOfPacking.DataTextField = "PT";
            drpdwn_TypeOfPacking.DataValueField = "SR";
            drpdwn_TypeOfPacking.DataBind();
            drpdwn_TypeOfPacking.Items.Insert(0, new ListItem("-Select-", "0"));

            rep_TestToPerform.DataSource = ds.Tables[1];
            rep_TestToPerform.DataBind();
            lbl_Products.Text = ds.Tables[1].Rows[0]["PRDCT"].ToString();
            hdnDSDate.Value = ds.Tables[2].Rows[0]["DSDT"].ToString();
            txtMDetails.Text = ds.Tables[3].Rows[0]["MDetails"].ToString();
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
        /// Purpose                     : This Function is used to insert the retest details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        DateTime SmplRDT = DateTime.Parse(txt_SamplereceiptDt.Text, format);
        DateTime CurrentDate = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format);
        DateTime ExpStDate = DateTime.Parse(txtExpAnaStrDate.Text, format);
        DateTime ExpEnDate = DateTime.Parse(txtExpAnaEndDate.Text, format);
        //************Added By jitendra as on 21.11.2014*****************************// 
        DateTime SmplDisptDT = DateTime.Parse(Session["SampleDispachDt"].ToString(), format);
        //End
        if (txt_LabCode.Text == "" || txt_SamplereceiptDt.Text == "" || txtExpAnaStrDate.Text == "" || txtExpAnaEndDate.Text == "" || drpdwn_PackCondition.SelectedValue == "0" || drpdwn_SampleCond.SelectedValue == "0" || drpdwn_TypeOfPacking.SelectedValue == "0")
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
     
        else
        {
            try
            {
               if (ValidateSubmit())// Added by jitendra as on 01.07.2014
                {
                    InsertSampleAck();
                    if (int.Parse(x) == 1)
                    {
                        tbl_Main.Visible = false;
                        tblMsg.Visible = true;
                        ER_DIV.Visible = false;
                        SC_DIV.Visible = true;
                        trbackbtn.Visible = true;
                        lbl_Success.Text = "Sample Receipt Details Updated Successfully.";


                    }
                    else
                    {
                        tbl_Main.Visible = true;
                        tblMsg.Visible = true;
                        SC_DIV.Visible = false;
                        ER_DIV.Visible = true;
                        lbl_ERR.Text = "Error : Details NOT Saved,Try Again";



                    }
                }//
            }
            catch (Exception Ex)
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Fatal Error : Contact Program Vendor, Error code-710.')", true);
                tbl_Main.Visible = true;
                tblMsg.Visible = true;
                SC_DIV.Visible = false;
                ER_DIV.Visible = true;
                lbl_ERR.Text = "Fatal Error : Contact Program Vendor, Error code-710";

            }

        }
    }



    void InsertSampleAck()
    {
        /// <summary>
        /// Purpose                     : This Function is Used to Insert the test Details.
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
            string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
            DateTime fromTm = Convert.ToDateTime(FromTime);


            ReTestProperties Property = new ReTestProperties();
            Property.SampleID = SampleID;
            Property.ConsignmentID = ConsignmentID;
            Property.LabCodeNo = txt_LabCode.Text.Trim();
            Property.PackingCondition = drpdwn_PackCondition.SelectedItem.Text;
            Property.SampleReceiptDate = txt_SamplereceiptDt.Text.Trim();
            Property.SampleCondition = drpdwn_SampleCond.SelectedItem.Text;
            Property.TypeofPacking = drpdwn_TypeOfPacking.SelectedItem.Text;
            Property.CreatedBy = LabID;
            Property.SampleReceiptTime = fromTm.TimeOfDay.ToString();
            Property.ExpectedAnalysisStartDate = txtExpAnaStrDate.Text;
            Property.ExpectedAnalysisEndDate = txtExpAnaEndDate.Text;
            Property.DispatchDate = hdnDSDate.Value;
            Property.RemarkSC = txtRemSC.Text;
            Property.RemarkPC = txtRemPC.Text;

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

            //AddedControl by jitendra as on 09.07.2014 
            Property.BestbeforeDate = txtBestBeforeDate.Text;
            Property.RemarksVg_Nvg = txtVegNonvag.Text;
            Property.RemarksIngredients = txtRemarksIngredients.Text;
            Property.RemarksNI = txtNutritionalInformation.Text;
            Property.RemarksFA = txtFoodAdditives.Text;
            Property.InstructionForUse = "";// txtInstructionforUse.Text;
            Property.LotBatchNo = txtlotbatchno.Text;
            Property.LabelDetailsSufficeint = ddllabbllingsufficient.SelectedValue;
            Property.RefNo = txtRefNo.Text;
            Property.VolAndWeight = txtvolandweight.Text;
            Property.PhysicalAppearance = txtPhysicalApp.Text.Trim();
            Property.RegulationNo = txtRegulationNo.Text.Trim();
            Property.Unit = ddlUnit.SelectedItem.Text.Trim();
            //End
            //***********Added By Jitendra as on 29.10.2015*****************//
            Property.ManufactureDetails = txtMDetails.Text.Trim();
           
            //End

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
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/Retest_SamRec.aspx");
    }
    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/Retest_SamRec.aspx");
    }

    bool ValidateSubmit()
    {
        /// <summary>
        /// Purpose                     : btn_Submit_Click event used to update the sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2014
        /// Modification History        : Comments Added by Jitendra on 16-06-2016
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
                if (string.IsNullOrEmpty(Convert.ToString(txtRemarksIngredients.Text)))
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
    
                else if (string.IsNullOrEmpty(Convert.ToString(txtlotbatchno.Text)))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Lot/Code/Batch No.')", true);
                    Flag = false;
                }
           
                else if (string.IsNullOrEmpty(Convert.ToString(txtvolandweight.Text)))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Enter Volume/Weight.')", true);
                    Flag = false;
                }
                else if (ddlUnit.SelectedItem.Text == "--Select--")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Select Unit.')", true);
                    Flag = false;
                }
      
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

    //Added by Jitendra as on 09.07.2014************************//
    protected void ddllabbllingsufficient_SelectedIndexChanged(object sender, EventArgs e)
    {

        showLabellingInfo();

    }
    void showLabellingInfo()
    {
        /// <summary>
        /// Purpose                     : this function is used to show labelling information.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Jitendra on 16-06-2016
        /// </summary>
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
    //*************************************//

    protected void drpdwn_SampleCond_SelectedIndexChanged(object sender, EventArgs e)
    {
        visibleControls();
    }
    void visibleControls()
    /// <summary>
    /// Purpose                     : this function is used to visible controls.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Comments Added by Jitendra on 16-06-2016
    /// </summary>
    {
        if (drpdwn_SampleCond.SelectedValue == "2")
        {
            samplecon1.Visible = true;
             samplecon.Visible = false;
            txtRemSC.Visible = true;
            ddllabbllingsufficient.SelectedValue = "N";
            showLabellingInfo();
            trRegNo.Visible = false;
        }
        if (drpdwn_SampleCond.SelectedValue == "1" || drpdwn_SampleCond.SelectedValue == "0")
        {
            samplecon.Visible = true;
            txtRemSC.Visible = true;
            samplecon1.Visible = false;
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
            img5.Visible = false;
            DdlMan_month.Visible = true;
            DdlMan_Year.Visible = true;
        }
        else
        {
            img5.Visible = true;
            txtManufactureDate.Visible = true;
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
        }
    }
    protected void currentYear()
    {
        /// <summary>
        /// Purpose                     : this function is used to bind the current year.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Jitendra on 16-06-2016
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

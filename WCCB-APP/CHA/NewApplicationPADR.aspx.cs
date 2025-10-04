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
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using CHA;
using System.Text;
using System.Globalization;
using FSSAI_ImportLogin;
using System.Threading;
using System.Web.Services;

public partial class CHA_NewApplication : System.Web.UI.Page
{
    //----------------------------------------------------
    //****************** Table/Rows ********************//
    //trImpDetail
    //trBOEDetail
    //trManDetails
    //trAddBAPrdHead
    //trAddBAPrdValue
    //tblAddBADetails
    //trAddGAprdHead
    //trAddGAprdValue
    //trAddGADetails
    //**************************************************//
    //----------------------------------------------------
    
    string LicenseNo = "";
    int first = 0;
    //Added By Jitendra as on 06_mar-2014
    string iecode = ""; string impAddress = ""; string impEmail = ""; string impPhone = ""; string impPin = "";
    //
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        if (rbtn_ReImp.Checked == true)
        {
            tRReImport.Visible = true;
            trRejLetter.Visible = true;
        }
        else
        {
            tRReImport.Visible = false;
            trRejLetter.Visible = false;
        }
        lblErrEUBAttGA.Visible = false;
        //lblErrEOAttGA.Visible = false;
        //lblErrBOEAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
       // lblInpFileBOE.Visible = false;
        lblInpFileEO.Visible = false;
        lblInpFileEUB.Visible = false;
        Page.MaintainScrollPositionOnPostBack = true;
        if (Session["USERTYPE"] == null)
        {
            Page.Validate("All");
        }

        else
        {
            BtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnClose.UniqueID, "");
            BtnGo.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnGo.UniqueID, "");
            if (Session["LicenseNo"] != null)
            {
                LicenseNo = Session["LicenseNo"].ToString();
            }
            else if (Session["USERTYPE"] == "IMP")
            {
                LicenseNo =  Session["IECode"].ToString();
                txtIECODEGA.Text = LicenseNo;
                txtNameThreeGA.Text = Session["FULLNAME"].ToString();
                trImp.Visible = false;

            }
            else
            {
                Response.Redirect("../logout.aspx");
            }
            if (!IsPostBack)
            {
                //ScriptManager.GetCurrent(this).RegisterPostBackControl(flp_certification); 

                if (Session["USERID"] != null)
                {
                    string UID = Session["USERID"].ToString();
                }
                else
                {
                    Response.Redirect("../logout.aspx");
                }


                btnSubmitApplication.ValidationGroup.Insert(0, "All");
                btnSubmitApplication.ValidationGroup.Insert(1, "GA");
                URLRandomNumber randomnumber = new URLRandomNumber();
                Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
                GetRefNo();
                lnkAddImprter.Visible = false;
                BindStorageConditions();
                BindProducts();
                BindUnits();
                BindSourceCountry();
                BindPortEntry();
                BindPortsCFS((DataTable)Session["CFS"], drpdwn_PortofEntry.SelectedValue);
               
                //Import_Purpose();
                Bind_TempDetails();
                bind_Documents();
               
                Check_Radio();
                if (Session["USERTYPE"].ToString() == "CHA")
                {
                    GetCHA_Details();
                    BindCHARepresentative();
                    CheckCHALicenceValidity(Session["LicenseNo"].ToString());//Added by Jitendra as on 26.07.2014
                    //***********Added By Jitendra as on 19.02.2014*************//
                   
                }
               ViewState["UpdateFlag"] = "N";
               EnableDisable_Control();
               ShowHideAddbtn();
               RemoveIndiaCountry();
                //*********End***********************************************//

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
            //******Added by Jitendra as on 18.11.2014***********//
            //if (chkblkoil.Checked == true)
            //    hdnBOEAttach.Value = "Y";
            //else
            //    hdnBOEAttach.Value = "N";

        }

        if (rbtn_Bulk.Checked == true)
        {
            if (chkblkoil.Checked == true)
            {
                txtBOE.Enabled = false;
                txtBOEDate.Enabled = false;
              //  inpFileBOE.Enabled = false;
                lblBulkBoeFDate.Visible = false;
                lblBulkBOE.Visible = false;
              //  lblBulkBoeDOc.Visible = false;

                drp_CFSMain.ClearSelection();
                drp_CFSMain.Enabled = false;
                drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = true;
                drp_CFSMain.Items.FindByText("CFS Not Required").Selected = true;

                drpCFSLocation.ClearSelection();
                drpCFSLocation.Enabled = false;
                drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = true;
                drpCFSLocation.Items.FindByText("CFS Not Required").Selected = true;

                drpCFSGA.ClearSelection();
                drpCFSGA.Enabled = false;
                drpCFSGA.Items.FindByText("CFS Not Required").Enabled = true;
                drpCFSGA.Items.FindByText("CFS Not Required").Selected = true;
                rfvNumberofPackages.Visible = false;
                rfvTypeofPackages.Visible = false;
                lblTypeOfPackages.Visible = false;
                //lblcfsmark2.Visible = false;
                lblcfsMark.Visible = false;
                lblNumOfPackages.Visible = false;

              // ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('You have to update Bill of Entry details of the consignment after scrutiny to get NOC.');", true);
                
            }
            else
            {

                txtBOE.Enabled = true;
                txtBOEDate.Enabled = true;
               // inpFileBOE.Enabled = true;
                lblBulkBoeFDate.Visible = true;
                lblBulkBOE.Visible = true;
              //  lblBulkBoeDOc.Visible = true;
                rfvNumberofPackages.Visible = true;
               // lblcfsmark2.Visible = true;
                lblcfsMark.Visible = true;
                rfvTypeofPackages.Visible = true;
                lblTypeOfPackages.Visible = true;
                lblNumOfPackages.Visible = true;

               
                drp_CFSMain.Enabled = true;
                drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;

                drpCFSLocation.Enabled = true;
                drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;

                drpCFSGA.Enabled = true;
                drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;
               
            }
        }
        // ****************  Created by nandan rai date 23/11/2015*******************************************//
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "ready", "ready()", true);
        // End nandan rai

    }
    void BindStorageConditions()
    {
        //Function to get country list : Created By Saurabh.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Get_StorageTypes();
            client.Close();
            DataTable dt = ds.Tables[0];
            DDL_StorageCondition.DataSource = dt;
            DDL_StorageCondition.DataTextField = "StorageType";
            DDL_StorageCondition.DataValueField = "StorageCode";
            DDL_StorageCondition.DataBind();
            DDL_StorageCondition.Items.Insert(0, new ListItem("-Select-", "0"));
            DDL_StorageCondition.SelectedIndex = 0;

            DDL_StorageConditionGA.DataSource = dt;
            DDL_StorageConditionGA.DataTextField = "StorageType";
            DDL_StorageConditionGA.DataValueField = "StorageCode";
            DDL_StorageConditionGA.DataBind();
            DDL_StorageConditionGA.Items.Insert(0, new ListItem("-Select-", "0"));
            DDL_StorageConditionGA.SelectedIndex = 0;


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

    protected void Port_Change(object sender, EventArgs e)
    {
        BindPortsCFS((DataTable)Session["CFS"], drpdwn_PortofEntry.SelectedValue);
        Check_Radio();
    }
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {
        string BOE = string.Empty, BOEDt = string.Empty;//Added by jitendra as on 30.05.2014
        if (ValidateFormDetails() == false)
        {
            lblAppMsg.Text = sErrMsg;
            Div2.Visible = true;
            lblAppMsg.Visible = true;
        }
        else
        {
            //************ Modified By Jitendra as on  30/05/2014---
            if (rbtn_Regular.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(txtBOEGA.Text)))
                {
                    BOE = txtBOEGA.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtBOEDateGA.Text)))
                {
                    BOEDt = txtBOEDateGA.Text;

                }
                if (CheckBOE(BOE, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, BOEDt) == true)
                {

                    Div2.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else if (CheckCustomBOE() == true)
                {
                    Div2.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
                    //txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else
                {
                    InsertApplication();
                    Div2.Visible = false;
                }
            }
            if (rbtn_Bulk.Checked == true)
            {
                InsertApplication();
                Div2.Visible = false;
            }
        }
    }
    string sErrMsg = "";
    bool ValidateFormDetails()
    {
        bool flag = true;

        sErrMsg = " The application could not be submited because of the following errors: ";
        if (rbtn_Bulk.Checked == true)//Added by jitendra as on 30.05.2014
        {
            // new Modifie by Nandan Rai date 20.04.2016
            if (!string.IsNullOrEmpty(Convert.ToString(Hdn_IngredientDtl.Value)))
            {
                Lbl_IngredientDtlBA.Visible = false;

            }
            else
            {
                Lbl_IngredientDtlBA.Visible = true;
                Lbl_IngredientDtlBA.Text = "Select Ingredient details for upload";
                flag = false;

            }

            if (DDL_StorageCondition.SelectedValue == "0")
            {
                flag = false;
                //lbl_ERSC.Text = "Select Storage Condition.";
                sErrMsg = sErrMsg + " Select Storage Condition.";
            }

            if (gvProducts.Rows.Count == 0)
            {
                flag = false;
                lblMessage.Text = "Please Enter Importer`s details.";
                sErrMsg = sErrMsg + " Please Enter Importer`s details.";
            }
        }

        else if (rbtn_Bulk.Checked == false)
        {
            if (GVProductGA.Rows.Count == 0)
            {
                flag = false;
                lblMessageGA.Text = "Please Enter Product`s details.";
                sErrMsg = sErrMsg + " Please Enter Product`s details.";
            }
            else if (TxtExpectedDate.Text == "")
            {
                lblExpectedDate.Visible = true;
                flag = false;

            }
            else
            {
                lblExpectedDate.Visible = false;
               
            }

        }

        else
        {
            lblMessage.Text = "";
            lblMessageGA.Text = "";
        }
        //**********Added By Jitendra as on 10.04.2015**************************//
        if (rbtn_Bulk.Checked == false)
        {

            foreach (GridViewRow gv in GVProductGA.Rows)
            {
                string Qty = gv.Cells[4].Text;
               // string Unit = gv.Cells[5].Text;
                string SC = gv.Cells[6].Text;
                string CFS = gv.Cells[7].Text;
                if (Server.HtmlDecode(gv.Cells[4].Text).Trim() == "")
                {
                    flag = false;
                    sErrMsg = sErrMsg + " Please Enter Quantity";
                    break;
                }
               // if (Server.HtmlDecode(gv.Cells[5].Text).Trim() == "")
               // {
                  //  flag = false;
                  //  sErrMsg = sErrMsg + " Please Enter Unit.";
                 //   break;
               // }
                if (Server.HtmlDecode(gv.Cells[6].Text).Trim() == "")
                {
                    flag = false;
                    sErrMsg = sErrMsg + " Please Enter Storage Condition.";
                    break;
                }
                //if (Server.HtmlDecode(gv.Cells[7].Text).Trim() == "")
                //{
                //    flag = false;
                //    sErrMsg = sErrMsg + " Please Enter CFS Location.";
                //    break;
                //}//  commented by nandan rai date 15/01/2015 for not required mandotry

            }

        }

        //*************************End********************************************************//
        if (ddlSourceCountry.SelectedValue == "0")
        {
            flag = false;
            lblErrImpSrcCntry.Text = "Select Exporting Country.";
            sErrMsg = sErrMsg + " Select Exporting Country.";
        }
        else
        {
            lblErrImpSrcCntry.Text = "";
        }
            //if (gvProducts.Rows.Count == 0)
            //{
            //    flag = false;
            //    lblMessage.Text = "Please Enter Importer`s details.";
            //    //lblMessageGA.Text = "Please Enter Product`s details.";
            //    sErrMsg = sErrMsg + " Please Enter Importer`s details.";
            //}
            //Added by jitendra as on 21.11.2014

            //else if (GVProductGA.Rows.Count == 0)
            //{
            //    flag = false;
            //    // lblMessage.Text = "Please Enter Product`s details.";
            //    lblMessageGA.Text = "Please Enter Product`s details.";
            //    sErrMsg = sErrMsg + " Please Enter Product`s details.";
            //}
        //else
        //{
        //    lblMessage.Text = "";
        //    lblMessageGA.Text = "";
        //}

        //if (GVCHARepresentative.Rows.Count == 1 && GVCHARepresentative.Rows[0].Visible == false)
        //{
        //    flag = false;
        //    lblAppMsg.Text = "Please enter CHA's representative details for sampling.";
        //    sErrMsg = sErrMsg + " Please enter CHA`s representative details for sampling.";
        //}
        //else
        //{
        //    lblAppMsg.Text = "";
        //} //  commented by nandan rai date 15/01/2015 for not required mandotry

        DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        formatNew.ShortDatePattern = "dd/MM/yyyy";
        if (txtPrefferedDate.Text != "")
        {
            string PrefDate = txtPrefferedDate.Text.ToString();
            string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


            DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
            DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);

            if (PrefDateA < CurrentDateA)
            {
                flag = false;
                //lblErrPrefDate.Visible = true;
                //lblErrPrefDate.Text = "Preferred Date of Sampling cannot be earlier than today's date.";
                sErrMsg = sErrMsg + " Preferred Date of Sampling cannot be earlier than today`s date.";
            }
            else
            {
                //lblErrPrefDate.Visible = false;
            }
        }

        Check_Radio();
        if (rbtn_Regular.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true)
        {
            if (txtIECODEGA.Text.Trim() == "")
            {
                lblErrIECGA.Visible = true;
                lblErrIECGA.Text = "Enter IECODE.";
                sErrMsg = sErrMsg + " Enter IECODE.";
            }
            else if (txtNameThreeGA.Text.Trim() == "")
            {
                flag = false; //added by jitendra as on 06-Mar-2014
                lblErrNameGA.Visible = true;
                lblErrNameGA.Text = "Enter First Three Letters of Importer Name.";
                sErrMsg = sErrMsg + " Enter First Three Letters of Importer Name.";
            }
            else if (CheckImporterFromImporterMaster(txtIECODEGA.Text) || BindIECodeDATAFromDGFT(txtIECODEGA.Text, txtNameThreeGA.Text))
            {
                lblErrIECGA.Visible = false;
                lblErrNameGA.Visible = false;
            }
            else
            {
                flag = false;
                lblErrIECGA.Visible = true;
                lblErrNameGA.Visible = true;
                lblErrIECGA.Text = "Invalid IECODE.";
                lblErrNameGA.Text = "Invalid Name.";
                sErrMsg = sErrMsg + " Invalid IECODE/Name.";
            }

            //if (txtBOEGA.Text.Trim() == "")
            //{
            //    flag = false;
            //    //lblErrBOEGA.Visible = true;
            //}
            //else
            //    //lblErrBOEGA.Visible = false;

            //if (txtBOEDateGA.Text.Trim() == "")
            //{
            //    flag = false;
            //    //lblBOEDtGAErr.Visible = true;
            //}
            //else
            //{
            //    DateTimeFormatInfo format = new DateTimeFormatInfo();
            //    format.ShortDatePattern = "dd/MM/yyyy";

            //    string BOEDate = txtBOEDateGA.Text.ToString();
            //    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


            //    DateTime BOEDt = DateTime.Parse(BOEDate, format);
            //    DateTime CurrentDate = DateTime.Parse(CurDate, format);

            //    if (BOEDt > CurrentDate)
            //    {
            //        flag = false;
            //        //lblBOEDtGAErr.Visible = true;
            //        //lblBOEDtGAErr.Text = "Bill of Entry date cannot be later than today's date.";
            //        //sErrMsg = sErrMsg + " Bill of Entry date cannot be later than today`s date.";
            //    }
            //    else
            //    {
            //        // lblBOEDtGAErr.Visible = false;
            //    }
            //}  //  commented by nandan rai date 15/01/2015 for not required mandotry

            //if (inpFileBOEGA.Visible == true)
            //{
            //    flag = false;
            //    //lblErrBOEAttGA.Visible = true;
            //    //lblErrBOEAttGA.Text = "Attach Bill of Entry.";
            //    //sErrMsg = sErrMsg + " Attach Bill of Entry.";
            //}
            //else
            //    //lblErrBOEAttGA.Visible = false;  //  commented by nandan rai date 15/01/2015 for not required mandotry

            //if (inpFileEOGA.Visible == true)
            //{
            //    flag = false;
            //    //lblErrEOAttGA.Visible = true;
            //    //lblErrEOAttGA.Text = "Attach Examination Order.";
            //    sErrMsg = sErrMsg + " Attach Examination Order.";
            //}
            //else
            //    //lblErrEOAttGA.Visible = false;  //  commented by nandan rai date 15/01/2015 for not required mandotry

            //if (inpFileEUBGA.Visible == true)
            //{
            //    flag = false;
            //    lblErrEUBAttGA.Visible = true;
            //    lblErrEUBAttGA.Text = "Attach End Usage Declaration";
            //    sErrMsg = sErrMsg + " Attach End Usage Declaration";
            //}
            //else
            //    lblErrEUBAttGA.Visible = false;
        }
        else
        {
            if (txtExp.Text.Trim() == "")
            {
                flag = false;
                lblManDetErr.Visible = true;
                sErrMsg = sErrMsg + " Please enter Exporter.";

            }
            else
                lblManDetErr.Visible = false;

            if (txtTotQty.Text.Trim() == "")
            {
                lblTotQtyErr.Text = "Enter Total Quantity";
                sErrMsg = sErrMsg + " Enter Total Quantity.";
                lblTotQtyErr.Visible = true;
                flag = false;
            }
            else
            {

                lblTotQtyErr.Visible = false;

            }

            // Added By Nandan Rai date (17/02/2016) for ManDetails Mandatory
            if (txtManDetails.Text == "")
            {
                LblManDetailsBA.Visible = true;
                flag = false;
            }
            else
            {
                LblManDetailsBA.Visible = false;
            }
            // END Nandan Rai
        }
        if (!ValidateManfDate())
        {
            flag = false;
        }
        return flag;
    }
    void InsertApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            if (rbtn_Bulk.Checked == true)
            {
                Session["docIECode"] = txtIECODE.Text.Trim();
                Session["AppTypeDoc"] = "B";
            }
            else
            {
                Session["docIECode"] = txtIECODEGA.Text.Trim();
                Session["AppTypeDoc"] = "C";
            }
            // client.Open();
            string TransitCountry = "";

            if (lst_TransitCountry.SelectedIndex == 0)
            {
                TransitCountry = "NA";
            }
            else
            {
                //TransitCountry = lst_TransitCountry.SelectedItem.Text.Replace("'", "''");
                foreach (ListItem Item in lst_TransitCountry.Items)
                {
                    if (Item.Selected == true)
                    {
                        TransitCountry = TransitCountry + Item.Text + ", ";
                    }
                }
            }

            int len = TransitCountry.Length;
            if (len > 3)
            {
                TransitCountry = TransitCountry.Substring(0, len - 2);
            }

            CompositeDataTypes objProp = new CompositeDataTypes();
            objProp.CHA_LicenceNo = LicenseNo;
            objProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objProp.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");//Added by Asad(16102014) for Shelflife calculation
            objProp.Description = txtConsDesc.Text.Replace("'", "''");
            objProp.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");
            objProp.TransitCountry = TransitCountry.Replace("'", "''");
            objProp.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");
            objProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");

            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objProp.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objProp.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }

            objProp.TotalQuantity = txtTotQty.Text.Replace("'", "''");
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
            objProp.PrefferedTimeForSampling = "";//drpTimegap.SelectedItem.Text.Replace("'", "''");
            Check_Radio();
            if (rbtn_Bulk.Checked == true)
            {
                objProp.AppType = "B";
                objProp.ManufacturerDetails = txtManDetails.Text.Replace("'", "''");
                objProp.HSCode = txtHSCODE.Text.Replace("'", "''");
                objProp.ItemDesc = txtitmDesc.Text.Replace("'", "''");
                objProp.StorageCondition = DDL_StorageCondition.SelectedValue.ToString();
                objProp.PkgngType = txt_TFPkg.Text.Replace("'", "''");
                objProp.PkgsNo = txt_NFPkgs.Text.Replace("'", "''");
                objProp.COPM = DDL_COPM.SelectedValue;
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDateBA.Text.Replace("'", "''");
                objProp.BBDate = txtBBDateBA.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_Regular.Checked == true)
            {
                objProp.AppType = "G";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_Partial.Checked == true)
            {
                objProp.AppType = "P";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_ReImp.Checked == true)
            {
                objProp.AppType = "R";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "");
                objProp.ReImpPurpose = drpReImpPurpose.SelectedItem.Text;
                //txtReImportPurpose.Text.Replace("'", "").Trim();
                objProp.ReImpReason = txtReImportRsn.Text.Replace("'", "").Trim();
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }

            // *********Added by Nandan Rai (14/01/2016) for Expected date arrival Insert
            objProp.Expected_Date_Arrival = TxtExpectedDate.Text.Replace("'", "''");
            objProp.PADR = "Y";
            Session["PADR"] = "Y";

            //************  End Nandan Rai ***********************
            //objProp.PrefferedDateForSampling = txtPrefferedDate.Text;
            //objProp.PrefferedTimeForSampling = drpTimegap.SelectedValue;
            //by vaseem on 0101-2014 for kacha
            objProp.IsKachaBOE = ddlIsKacha.SelectedValue;
            //End
            objProp.ConRefNo = Hdn_RefNo.Value;
            client.Open();
            string AppID = client.insert_TempApplication(objProp);
            client.Close();
            Session["RID"] = Hdn_RefNo.Value;
            if (ddlIsKacha.SelectedIndex == 1)
            {
                Session["IsKachaBOE"] = "Y";
               // Session["KBOENo"] = txtBOEGA.Text;
               // Session["KBOEDate"] = txtBOEDateGA.Text;
                Session["KBOENo"] = txtIGMNo.Text;
            }
            Response.Redirect("Docs_Entry.aspx");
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
    protected void lnkAdd_Click(object sender, EventArgs e)
    {
        if (ValidateProductsDetails())
        {
            //IsBulkOilvalidate()
            if (CheckImporterFromImporterMaster(txtIECODE.Text) || BindIECodeDATAFromDGFT(txtIECODE.Text, txtNameThree.Text))
            {
                //**********Added By jitendra as on 04/03/2014
                if (CheckBOE(txtBOE.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDate.Text) == true)
                {
                    Div7.Visible = true;
                    lblMessage.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOE.Text = string.Empty;
                    txtBOE.Focus();
                }
                else
                {
                    Div7.Visible = false;
                    InsertTempProductDetailsForBulkApp();
                    Bind_TempDetails();

                    txtIECODE.Text = "";
                    txtNameThree.Text = "";
                    txtBOE.Text = "";
                    txtBOEDate.Text = "";
                    //drpProduct.SelectedIndex = 0;
                    txtQty.Text = "";
                    drpUnit.SelectedIndex = 0;

                    txtNoofCont.Text = "";
                    drpCFSLocation.SelectedIndex = drp_CFSMain.SelectedIndex;

                    txtIECODE.Enabled = true;
                    txtNameThree.Enabled = true;
                    txtBOE.Enabled = true;
                    txtBOEDate.Enabled = true;
                    tblAddBADetails.Visible = false;
                    lblMessage.Text = "";
                    //*****Added By jitendra as on 26.11.2014******//
                    if (gvProducts.Rows.Count > 0)
                    {
                        lblAppMsg.Text = "";
                        Div2.Visible = false;
                    }
                    else
                    {
                        Div2.Visible = true;
                    }
                    //End
                }

            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Invalid Importer.";
            }
        }
        else// Added by jitendra as on 30.05.2014
        {
            if (txtNameThree.Text.Trim().Length < 3)
            {
                lblErrNameGA1.Visible = true;
                lblErrNameGA1.Text = "First 3 characters of Importer's/Company Name Required.";
            }

        }
        Check_Radio();
    }
    bool ValidateProductsDetails()
    {
        bool flag = true;

        if (chkblkoil.Checked == false)
        {
            //if (hyrlinkAttachBOE.Visible == false)
            //{
            //    lblInpFileBOE.Visible = true;
            //    lblInpFileBOE.Text = "Attach BOE Document";
            //    flag = false;
            //}
           

            if (txtIECODE.Text.Trim() == "")
            {
                lblIECODEErr.Visible = true;
                flag = false;
            }
            else
                lblIECODEErr.Visible = false;

            if (txtNameThree.Text == "")
            {
                lblNameErr.Visible = true;
                flag = false;
            }
            else
                lblNameErr.Visible = false;
            //if (txtBOE.Text.Trim() == "")
            //{
            //    lblBOEErr.Visible = true;
            //    lblBOEErr.Text = "Please enter bill of entry number.";
            //    flag = false;
            //}

                
            //else
            //    lblBOEErr.Visible = false;
            //if (txtBOEDate.Text.Trim() == "")
            //{
            //    lblBOEDateErr.Visible = true;
            //    lblBOEDateErr.Text = "Please enter bill of entry date.";
            //    flag = false;
            //}
            //else
            //{
            //    lblBOEDateErr.Visible = false;
            //    DateTimeFormatInfo format = new DateTimeFormatInfo();
            //    format.ShortDatePattern = "dd/MM/yyyy";

            //    string BOEDate = txtBOEDate.Text.ToString();
            //    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


            //    DateTime BOEDt = DateTime.Parse(BOEDate, format);
            //    DateTime CurrentDate = DateTime.Parse(CurDate, format);

            //    if (BOEDt > CurrentDate)
            //    {
            //        flag = false;
            //        lblMessage.Text = "Bill of Entry date cannot be later than today's date.";
            //    }
            //}

            lbl_error.Text = "";
            string[] arr = txtNoofCont.Text.Split(',');
            bool flag1 = true;
            bool flag2 = true;
            if (drpdwn_ModeofEntry.SelectedValue != "Air")
            {


                /* foreach (string s in arr)
                 {
                     int ax = 0;

                     foreach (char a in s.Trim())
                     {
                         ax++;
                         if (ax <= 4)
                         {
                             if (!(char.IsLetter(a)))
                             {
                                 flag1 = false;
                             }
                         }
                         else
                         {
                             if (!(char.IsDigit(a)))
                             {
                                 flag2 = false;
                             }
                         }


                     }
                     if (flag1 == false || flag2 == false || s.Length < 11)
                     {
                         lbl_error.Text = "One Of the container ID is in not correct format. Container ID should be like abcd1234567 format";
                         lbl_error.Visible = true;
                         flag = false;
                     }
                     else
                     {
                         lbl_error.Visible = false;
                     }

                     //else if(char.IsLetter()
                 }*/
            }
            if (txtQty.Text.Trim() == "")
            {
                lblQtyErr.Visible = true;
                flag = false;
            }
            else
            {
                if (!IsNumberValidated(txtQty.Text))
                {
                    lblQtyErr.Visible = true;
                    flag = false;
                }
                else
                    lblQtyErr.Visible = false;
            }
            if (drpUnit.SelectedIndex == 0)
            {
                lblUnitErr.Visible = true;
                flag = false;
            }
            else
                lblUnitErr.Visible = false;

            if (txtNoofCont.Text.Trim() == "")
            {
                lbl_error.Text = "container ID cannot be empty";
                flag = false;
            }
            else
            {

            }
            //if (drpCFSLocation.SelectedIndex == 0)
            //{
            //    lblCFSLocationErr.Visible = true;
            //    flag = false;
            //}
            //else
            //    lblCFSLocationErr.Visible = false;
            //if (ExporterAlreadyAdded())
            //{
            //    flag = false;
            //    Div7.Visible = true;
            //    lblMessage.Text = "Importer Already Added.";
            //}
            //if (BOEAlreadyAdded())
            //{
            //    flag = false;
            //    Div7.Visible = true;
            //    lblMsgIECode.Visible = false;
            //    lblMessage.Text = "Bill of Entry Already Added.";
            //    lblMessage.CssClass = lblMessage.CssClass.Replace("Error", "");
               
            //    if (inpFileEUB.Visible == false && hyrlinkAttachEndUsageBond.Visible == true)
            //    {
            //        rfvinpFileEUB.Visible = false;
            //        ValidationSummary2.Visible = false;
            //    }
            //    else
            //    {
            //        rfvinpFileEUB.Visible = true;
            //        ValidationSummary2.Visible = true;
            //    }
            //    //if (inpFileBOE.Visible == true && hyrlinkAttachBOE.Visible == false)
            //    //     Div7.Visible = false;
            //    //else
            //    //    Div7.Visible  = true;
               
            //}
            //else
            // lblMsgIECode.Visible = true;
                
            
            //if (Div7.Visible == false && hyrlinkAttachBOE.Visible == false)
            //{
            //    lblInpFileBOE.Visible = true;
            //    lblInpFileBOE.Text = "Attach BOE Document";
            //    flag = false;
            //    if (inpFileEUB.Visible == false && hyrlinkAttachEndUsageBond.Visible == true)
            //    {
            //        rfvinpFileEUB.Visible = false;
            //        ValidationSummary2.Visible = false;
            //    }
            //    else
            //    {
            //        rfvinpFileEUB.Visible = true;
            //        ValidationSummary2.Visible = true;
            //    }
            //}

            //if (txtBOE.Text.Trim() == "")
            //  {
            //        lblBOEErr.Visible = true;
            //        lblBOEErr.Text = "Please enter bill of entry number.";
            //        flag = false;
            //    }


            //    else
            //        lblBOEErr.Visible = false;
                //if (txtBOEDate.Text.Trim() == "")
                //{
                //    lblBOEDateErr.Visible = true;
                //    lblBOEDateErr.Text = "Please enter bill of entry date.";
                //    flag = false;
                //}
                //else
                //{
                //    lblBOEDateErr.Visible = false;
                //    DateTimeFormatInfo format = new DateTimeFormatInfo();
                //    format.ShortDatePattern = "dd/MM/yyyy";

                //    string BOEDate = txtBOEDate.Text.ToString();
                //    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


                //    DateTime BOEDt = DateTime.Parse(BOEDate, format);
                //    DateTime CurrentDate = DateTime.Parse(CurDate, format);

                //    if (BOEDt > CurrentDate)
                //    {
                //        flag = false;
                //        lblMessage.Text = "Bill of Entry date cannot be later than today's date.";
                //    }
                //}


            return flag;
        }

        else
        {

            if (hyrlinkAttachImpExm.Visible == false)
            {
                lblInpFileEO.Visible = true;
                lblInpFileEO.Text = "Examination Order";
                flag = false;
            }
            if (hyrlinkAttachEndUsageBond.Visible == false)
            {
                lblInpFileEUB.Visible = true;
                lblInpFileEUB.Text = "End Usage Declaration";
                flag = false;
            }
            if (txtIECODE.Text.Trim() == "")
            {
                lblIECODEErr.Visible = true;
                flag = false;
            }
            else
                lblIECODEErr.Visible = false;

            if (txtNameThree.Text == "")
            {
                lblNameErr.Visible = true;
                flag = false;
            }
            else
                lblNameErr.Visible = false;


            //if (txtBOEDate.Text.Trim() != "")
            //{
            //    lblBOEDateErr.Visible = false;
            //    DateTimeFormatInfo format = new DateTimeFormatInfo();
            //    format.ShortDatePattern = "dd/MM/yyyy";

            //    string BOEDate = txtBOEDate.Text.ToString();
            //    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


            //    DateTime BOEDt = DateTime.Parse(BOEDate, format);
            //    DateTime CurrentDate = DateTime.Parse(CurDate, format);

            //    if (BOEDt > CurrentDate)
            //    {
            //        flag = false;
            //        lblMessage.Text = "Bill of Entry date cannot be later than today's date.";
            //    }
            //}

            lbl_error.Text = "";
            string[] arr = txtNoofCont.Text.Split(',');

            if (drpdwn_ModeofEntry.SelectedValue != "Air")
            {
            }
            if (txtQty.Text.Trim() == "")
            {
                lblQtyErr.Visible = true;
                flag = false;
            }
            else
            {
                if (!IsNumberValidated(txtQty.Text))
                {
                    lblQtyErr.Visible = true;
                    flag = false;
                }
                else
                    lblQtyErr.Visible = false;
            }
            if (drpUnit.SelectedIndex == 0)
            {
                lblUnitErr.Visible = true;
                flag = false;
            }
            else
                lblUnitErr.Visible = false;

            if (txtNoofCont.Text.Trim() == "")
            {
                lbl_error.Text = "container ID cannot be empty";
                flag = false;
            }
            else
            {

            }
            if (drpCFSLocation.SelectedIndex == 0)
            {
                lblCFSLocationErr.Visible = true;
                flag = false;
            }
            else
                lblCFSLocationErr.Visible = false;

            if (txtBOE.Text.Trim() != "")
            {
                if (BOEAlreadyAdded())
                {
                    flag = false;
                    Div7.Visible = true;
                    lblMessage.Text = "Bill of Entry Already Added.";
                }
            }

            return flag;
        }
    }
    bool ExporterAlreadyAdded()
    {
        bool flag = false;
        foreach (GridViewRow row in gvProducts.Rows)
        {
            HiddenField hdnIECODE = (HiddenField)row.FindControl("hdnIECODE");
            if (hdnIECODE.Value.Trim() == txtIECODE.Text.Trim())
            {
                flag = true;
                break;
            }
        }
        return flag;
    }
    bool CheckDuplicateImpWithBOE()
    {
        bool flag = false;
        foreach (GridViewRow row in gvProducts.Rows)
        {
            HiddenField hdnIECODE = (HiddenField)row.FindControl("hdnIECODE");
            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            if (hdnIECODE.Value.Trim() == txtIECODE.Text.Trim() && hdnBOE.Value.Trim() == txtBOE.Text.Trim())
            {
                flag = true;
                break;
            }

        }
        return flag;
    }
    bool BOEAlreadyAdded()
    {
        bool flag = false;
        foreach (GridViewRow row in gvProducts.Rows)
        {
            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            if (hdnBOE.Value.Trim() == txtBOE.Text.Trim())
            {
                flag = true;
                break;
            }
        }
        return flag;
    }
    bool CheckImporterFromImporterMaster(string IECODE)
    {
        DataSet ds = new DataSet();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.Check_ImporterMaster(IECODE);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    bool CheckProductsFromProductMaster(string HSCode)
    {
        DataSet ds = new DataSet();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.Check_ProductMaster(HSCode);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    void InsertTempProductDetailsForBulkApp()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            CompositeDataTypes objCHA = new CompositeDataTypes();

            string TransitCountry = "";

            if (lst_TransitCountry.SelectedIndex == 0)
            {
                TransitCountry = "NA";
            }
            else
            {
                //TransitCountry = lst_TransitCountry.SelectedItem.Text.Replace("'", "''");
                foreach (ListItem Item in lst_TransitCountry.Items)
                {
                    if (Item.Selected == true)
                    {
                        TransitCountry = TransitCountry + Item.Text + ", ";
                    }
                }
            }

            int len = TransitCountry.Length;
            if (len > 3)
            {
                TransitCountry = TransitCountry.Substring(0, len - 2);
            }

            objCHA.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objCHA.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objCHA.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objCHA.Description = txtConsDesc.Text.Replace("'", "''");
            objCHA.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");
            objCHA.TransitCountry = TransitCountry.Replace("'", "''");
            objCHA.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");

            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objCHA.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objCHA.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }
            objCHA.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");
            objCHA.TotalQuantity = txtTotQty.Text.Replace("'", "''");

            objCHA.IECODE = txtIECODE.Text.Replace("'", "''");
            objCHA.ImporterName = txtNameThree.Text.Replace("'", "''");
            objCHA.BillofEntry = txtBOE.Text.Replace("'", "''");
            objCHA.BillofEntryDate = txtBOEDate.Text.Replace("'", "''");
            objCHA.CreatedBy = LicenseNo;
            objCHA.HSCode = txtHSCODE.Text.Replace("'", "''");
            objCHA.ManufacturerDetails = txtManDetails.Text.Replace("'", "''");
            objCHA.ExporterDetails = txtExp.Text.Replace("'", "''");
            objCHA.Qty = txtQty.Text.Replace("'", "''");
            objCHA.ItemDesc = txtitmDesc.Text.Replace("'", "''");
            objCHA.StorageCondition = DDL_StorageCondition.SelectedValue.ToString();
            objCHA.PkgngType = txt_TFPkg.Text.Replace("'", "''");
            objCHA.PkgsNo = txt_NFPkgs.Text.Replace("'", "''");
            objCHA.COPM = DDL_COPM.SelectedValue;

            objCHA.Unit = drpUnit.SelectedValue.Replace("'", "''");
            objCHA.NoofContainer = txtNoofCont.Text.Replace("'", "''");
            objCHA.CFSLocation = drpCFSLocation.SelectedItem.Text.Replace("'", "''");
            objCHA.AppType = "B";
            objCHA.InvoiceValue = txtInvoice.Text.Replace("'", "''");
            objCHA.ExRate = "";//txtExRate.Text.Replace("'", "''");
            objCHA.ConRefNo = Hdn_RefNo.Value;
            DataTable dtContainer = new DataTable("Container");

            DataColumn HSCode = new DataColumn("HSCode", typeof(string));
            dtContainer.Columns.Add(HSCode);

            DataColumn ItemCode = new DataColumn("ItemCode", typeof(string));
            dtContainer.Columns.Add(ItemCode);

            DataColumn ContainerID = new DataColumn("ContainerID", typeof(string));
            dtContainer.Columns.Add(ContainerID);

            DataColumn IECODE = new DataColumn("IECODE", typeof(string));
            dtContainer.Columns.Add(IECODE);

            DataColumn ConRefNo = new DataColumn("ConRefNo", typeof(string));
            dtContainer.Columns.Add(ConRefNo);


            string[] ContinerID = txtNoofCont.Text.Split(',');

            foreach (string itm in ContinerID)
            {
                if (itm != "")
                {
                    dtContainer.Rows.Add(txtHSCODE.Text.Replace("'", "''"), "1", itm.Trim().Replace("'", "''"), txtIECODE.Text.Replace("'", "''"), Hdn_RefNo.Value);
                }
            }

            DataSet dsContainer = new DataSet();
            dsContainer.Tables.Add(dtContainer.Copy());
            string xmlContainer = dsContainer.GetXml();

            objCHA.xmlContainer = xmlContainer;

            //by vaseem on 01-01-2013 for kacha
            objCHA.IsKachaBOE = "N";
            //end

            if (chkblkoil.Checked == true)
            {
                objCHA.IsWithoutBOE = "Y";
            }
            objCHA.IGMDate = txtIGMDate.Text.ToString();
            objCHA.ManfDate = txtManfDateBA.Text.ToString();
            objCHA.BBDate = txtBBDateBA.Text.ToString();

            // *********Added by Nandan Rai (21/01/2016) for Expected date arrival Insert
            objCHA.Expected_Date_Arrival = TxtExpectedDate.Text.Replace("'", "''");
            objCHA.PADR = "Y";

            //************  End Nandan Rai ***********************

            client.Open();
            client.InsertTempDetails(objCHA);
            client.Close();

            client = new CHAClient();
            client.Open();
            string doc_ID = client.Get_DocumentID();
            client.Close();

            //by vaseem on 23-12-2013
            //string path = Server.MapPath("../writereaddata");
                 // Condition added by jitendra as on 25-Mar-2014
            string fileName = "", fileName1 = "", fileName2 = "";
            //if (inpFileBOE.HasFile)
            //{
            //    fileName = doc_ID + Path.GetFileName(inpFileBOE.PostedFile.FileName);
            //    clsFileUpload.CHA_Doc_Save(inpFileBOE, fileName);
            //}
            if (inpFileEO.HasFile)
            {
                fileName1 = doc_ID + Path.GetFileName(inpFileEO.PostedFile.FileName);
                clsFileUpload.CHA_Doc_Save(inpFileEO, fileName1);
            }
            if (inpFileEUB.HasFile)
            {
                fileName2 = doc_ID + Path.GetFileName(inpFileEUB.PostedFile.FileName);
                clsFileUpload.CHA_Doc_Save(inpFileEUB, fileName2);
            }
            client = new CHAClient();
            client.Open();
            if (chkblkoil.Checked == true)
            {
                if (fileName != "" && fileName != null)
                    client.insert_BOE_DocumentDetails("1", "Examination Order", fileName1, LicenseNo.ToString(), txtBOE.Text, Hdn_RefNo.Value, "","Y");
                if (fileName1 != "" && fileName1 != null)
                    client.insert_BOE_DocumentDetails("8", "End Usage Declaration", fileName1, LicenseNo.ToString(), txtBOE.Text, Hdn_RefNo.Value, "", "Y");
            }
            else
            {
                if (fileName != "" && fileName != null)
                    client.insert_BOE_DocumentDetails("0", "Bill of Entry", fileName, LicenseNo.ToString(), txtBOE.Text, Hdn_RefNo.Value, "", "Y");
                if (fileName1 != "" && fileName1 != null)
                    client.insert_BOE_DocumentDetails("1", "Examination Order", fileName1, LicenseNo.ToString(), txtBOE.Text, Hdn_RefNo.Value, "", "Y");
                if (fileName2 != "" && fileName2 != null)
                    client.insert_BOE_DocumentDetails("8", "End Usage Declaration", fileName1, LicenseNo.ToString(), txtBOE.Text, Hdn_RefNo.Value, "", "Y");
            }
            //

            RequiredFieldValidator7.Visible = false;
           
            client.Close();
            Check_Radio();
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

    void InsertTempProductDetailsForGeneralApp()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            CompositeDataTypes objCHA = new CompositeDataTypes();

            string TransitCountry = "";

            if (lst_TransitCountry.SelectedIndex == 0)
            {
                TransitCountry = "NA";
            }
            else
            {
                //TransitCountry = lst_TransitCountry.SelectedItem.Text.Replace("'", "''");
                foreach (ListItem Item in lst_TransitCountry.Items)
                {
                    if (Item.Selected == true)
                    {
                        TransitCountry = TransitCountry + Item.Text + ", ";
                    }
                }
            }

            int len = TransitCountry.Length;
            if (len > 3)
            {
                TransitCountry = TransitCountry.Substring(0, len - 2);
            }

            objCHA.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objCHA.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objCHA.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objCHA.Description = txtConsDesc.Text.Replace("'", "''");
            objCHA.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");
            objCHA.TransitCountry = TransitCountry.Replace("'", "''");
            objCHA.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");
            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objCHA.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objCHA.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }
            objCHA.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");

            objCHA.IECODE = txtIECODEGA.Text.Replace("'", "''");
            objCHA.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
            objCHA.BillofEntry = txtBOEGA.Text.Replace("'", "''");
            objCHA.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
            objCHA.CreatedBy = LicenseNo;
            objCHA.HSCode = txtHSCODEGA.Text.Substring(0, 8).Replace("'", "''");
            objCHA.StorageCondition = DDL_StorageConditionGA.SelectedValue;
            //objCHA.StorageCondition = DDL_StorageConditionGA.SelectedItem.Text;
            objCHA.ManufacturerDetails = txtManufacturer.Text.Replace("'", "''");
            objCHA.ExporterDetails = txtExpDetails.Text.Replace("'", "'");
            objCHA.Qty = txtQtyGA.Text.Replace("'", "''");
            objCHA.ItemDesc = txt_ItemDBOE.Text.Replace("'", "''");
            objCHA.Unit = drpUnitGA.SelectedValue.Replace("'", "''");
            objCHA.NoofContainer = txtNoofContGA.Text.Replace("'", "''");
            objCHA.CFSLocation = "";//drpCFSGA.SelectedItem.Text.Replace("'", "''");
            objCHA.ItemCode = "";
            objCHA.ConRefNo = Hdn_RefNo.Value;
            objCHA.PkgngType = txt_TFPkgGA.Text.Replace("'", "''");
            objCHA.PkgsNo = txt_NFPkgsGA.Text.Replace("'", "''");
            objCHA.COPM = DDL_COPMGA.SelectedValue.ToString();
            //---------Added by Asad(28072014) for Shelf life calculation
            objCHA.IGMDate = txtIGMDate.Text.Replace("'", "''");
            objCHA.ManfDate = txtManfDate.Text.Replace("'", "''");
            objCHA.BBDate = txtBBDate.Text.Replace("'", "''");
            //--------------------------------------------------------------

            // *********Added by Nandan Rai (14/01/2016) for Expected date arrival Insert
            objCHA.Expected_Date_Arrival = TxtExpectedDate.Text.Replace("'", "''");
            objCHA.PADR = "Y";

            //************  End Nandan Rai ***********************
            Check_Radio();
            if (rbtn_Regular.Checked == true)
            {
                objCHA.AppType = "G";
            }

            else if (rbtn_ReImp.Checked == true)
            {
                objCHA.AppType = "R";
                objCHA.ReImpPurpose = drpReImpPurpose.SelectedItem.Text;
                objCHA.ReImpReason = txtReImportRsn.Text.Replace("'", "''");
            }

            else if (rbtn_Partial.Checked == true)
            {
                objCHA.AppType = "P";
            }

            objCHA.InvoiceValue = txtInvoiceGA.Text.Replace("'", "''");
            objCHA.ExRate = "";//txtExRateGA.Text.Replace("'", "''");

            DataTable dtContainer = new DataTable("Container");

            DataColumn HSCode = new DataColumn("HSCode", typeof(string));
            dtContainer.Columns.Add(HSCode);

            DataColumn ItemCode = new DataColumn("ItemCode", typeof(string));
            dtContainer.Columns.Add(ItemCode);

            DataColumn ContainerID = new DataColumn("ContainerID", typeof(string));
            dtContainer.Columns.Add(ContainerID);

            DataColumn IECODE = new DataColumn("IECODE", typeof(string));
            dtContainer.Columns.Add(IECODE);

            DataColumn ConRefNo = new DataColumn("ConRefNo", typeof(string));
            dtContainer.Columns.Add(ConRefNo);

            string[] ContinerID = txtNoofContGA.Text.Split(',');

            foreach (string itm in ContinerID)
            {
                if (itm != "")
                {
                    //dtContainer.Rows.Add(txtHSCODEGA.Text.Substring(0, 8), hdnItemCodeGA.Value, itm.Trim(), txtIECODEGA.Text, Hdn_RefNo.Value);
                    dtContainer.Rows.Add(txtHSCODEGA.Text.Substring(0, 8), "", itm.Trim(), txtIECODEGA.Text, Hdn_RefNo.Value);
                }
            }
            DataSet dsContainer = new DataSet();
            dsContainer.Tables.Add(dtContainer.Copy());
            string xmlContainer = dsContainer.GetXml();

            objCHA.xmlContainer = xmlContainer;

            //by vaseem on 01-01-02014 for kacha
            objCHA.IsKachaBOE = ddlIsKacha.SelectedValue;
            //end

            //*****Added By jitendra as on 09.01.2015*******
            string Item_Code = "", Retvalue = "";
            client.Open();
            if (ViewState["UpdateFlag"].ToString() == "Y")
            {
                objCHA.ItemCode = ViewState["ItemCodeGA"].ToString();
                Retvalue = client.UpdateTempDetails(objCHA);
                Item_Code = ViewState["ItemCodeGA"].ToString();
            }
            else
                Item_Code = client.InsertTempDetails(objCHA);

            if (Convert.ToInt32(Item_Code) > 0)
            {

                if (ddlproperietyp.SelectedIndex == 1 && flp_certification.Visible == false)
                {
                    client.insert_ProductVsDocument(Hdn_RefNo.Value, Item_Code, "11", "Certificate of Analysis", Convert.ToString(Session["Prd_DocFileName"]), txtIECODEGA.Text, LicenseNo);
                }
                if ((ddlproperietyp.SelectedIndex == 0 && flp_certification.Visible == false) && Session["Prd_DocFileName"] == "")
                {
                    client.insert_ProductVsDocument(Hdn_RefNo.Value, Item_Code, "11", "Certificate of Analysis", Convert.ToString(Session["Prd_DocFileName"]), Session["USERID"].ToString(), Session["USERID"].ToString());
                }
            }
            //***********************************  Created By Nandan Rai date 14/01/2016 for inser Ingredient details *************************//

            if (Convert.ToInt32(Item_Code) > 0)
            {


                client.insert_Specimen_Copy(11, "11", Item_Code, "Ingredient details", HdnIngredientDtls.Value, LicenseNo.ToString(), Hdn_RefNo.Value, txtIECODEGA.Text);
                client.insert_Specimen_Copy(11, "11", Item_Code, "Specimen Copy of Label", Hdn_SpecimenCopy.Value, LicenseNo.ToString(), Hdn_RefNo.Value, txtIECODEGA.Text);
                client.insert_Specimen_Copy(11, "11", Item_Code, "End Usage Declaration", HdnEndDecl.Value, LicenseNo.ToString(), Hdn_RefNo.Value, txtIECODEGA.Text);
                HdnIngredientDtls.Value = "";
                Hdn_SpecimenCopy.Value = "";
                HdnEndDecl.Value = "";
            }
           

            //*****************************************  End Nandan Rai ****************************************************************//
            if (Item_Code == "-1")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('The Description you have entered already added.')", true);
            }
            client.Close();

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
    void Bind_TempDetails()
    {

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = client.GetTempDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            client.Close();

            gvProducts.DataSource = ds;
            gvProducts.DataBind();

            GVProductGA.DataSource = ds;
            GVProductGA.DataBind();

            int Item = int.Parse(ds.Tables[5].Rows[0][0].ToString());
            hdnItemCodeGA.Value = Convert.ToString(Item + 1);

            Check_Radio();
            if (ds.Tables[0].Rows.Count > 0)
            {

                td_Radio.Disabled = true;
                rbtn_Regular.Enabled = false;
                rbtn_Partial.Enabled = false;
                rbtn_Bulk.Enabled = false;
                rbtn_ReImp.Enabled = false;
                // rdlBulk.Visible = false;
                //rbtn_Bulk.Visible = false;
                //rbtn_Partial.Visible = false;
                //rbtn_Regular.Visible = false;
                //rbtn_ReImp.Visible = false;
                lblImpType.Visible = true;

                if (ds.Tables[0].Rows[0]["AppType"].ToString() == "G")
                {

                    //  rdlBulk.SelectedValue = "G";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;
                    trEUBAttach.Visible = true;
                    trManDetails.Visible = false;
                    trSDDetails.Visible = false;
                    trUnitDtls.Visible = false;

                    tr3.Visible = false;
                    tr4.Visible = false;

                    trTNFP.Visible = false;

                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    tblAddBADetails.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    trPrdDetails.Visible = false;
                    rbtn_Regular.Checked = true;
                    rbtn_ReImp.Checked = false;
                    rbtn_Partial.Checked = false;
                    rbtn_Bulk.Checked = false;

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "B")
                {

                    //txtitmDesc.Text = ds.Tables[0].Rows[0]["ItemDesc"].ToString();
                    //txtitmDesc.Visible = false;
                    lnkAddImprter.Visible = true;
                    //  rdlBulk.SelectedValue = "B";
                    trImpDetail.Visible = false;
                    trBOEDetail.Visible = false;
                    trBOEAttach.Visible = false;
                    trEOAttach.Visible = false;

                    trEUBAttach.Visible = false;
                    trManDetails.Visible = true;
                    trSDDetails.Visible = true;
                    trUnitDtls.Visible = true;
                    trTNFP.Visible = true;
                    tr3.Visible = true;
                    tr4.Visible = true;

                    trAddBAPrdHead.Visible = true;
                    trAddBAPrdValue.Visible = true;
                    tblAddBADetails.Visible = false;
                    trAddGAprdHead.Visible = false;
                    trAddGAprdValue.Visible = false;
                    trAddGADetails.Visible = false;
                    trPrdDetails.Visible = true;
                    rbtn_Bulk.Checked = true;
                    rbtn_ReImp.Checked = false;
                    rbtn_Partial.Checked = false;
                    rbtn_Regular.Checked = false;
                    TrBulkOil.Visible = true;// added by vishwa

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "P")
                {

                    //  rdlBulk.SelectedValue = "P";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;
                    trEUBAttach.Visible = true;


                    trManDetails.Visible = false;
                    trSDDetails.Visible = false;
                    trUnitDtls.Visible = false;
                    trTNFP.Visible = false;

                    tr3.Visible = false;
                    tr4.Visible = false;

                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    tblAddBADetails.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    trPrdDetails.Visible = false;
                    rbtn_Partial.Checked = true;
                    rbtn_ReImp.Checked = false;
                    rbtn_Bulk.Checked = false;
                    rbtn_Regular.Checked = false;
                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "R")
                {

                    //  rdlBulk.SelectedValue = "P";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;

                    trEUBAttach.Visible = true;

                    trManDetails.Visible = false;
                    trSDDetails.Visible = false;
                    trUnitDtls.Visible = false;
                    trTNFP.Visible = false;

                    tr3.Visible = false;
                    tr4.Visible = false;

                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    tblAddBADetails.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    trPrdDetails.Visible = false;
                    rbtn_ReImp.Checked = true;
                    rbtn_Partial.Checked = false;
                    rbtn_Bulk.Checked = false;
                    rbtn_Regular.Checked = false;
                    tRReImport.Visible = true;
                    trRejLetter.Visible = true;

                }
                lnkCancel.Visible = true;
                lnkCancelGA.Visible = true;
            }
            else
            {
                BindProducts();
                //  lblBulk.Visible = true;
                //  rdlBulk.Visible = true;
                //rbtn_Bulk.Visible = true;
                //rbtn_Partial.Visible = true;
                //rbtn_Regular.Visible = true;
                //rbtn_ReImp.Visible = true;
                td_Radio.Disabled = false;
                //lblImpType.Visible = false;
                //rdlBulk.SelectedValue = "G";
                lnkAddImprter.Visible = false;

                trImpDetail.Visible = true;
                trBOEDetail.Visible = true;
                trManDetails.Visible = false;
                trSDDetails.Visible = false;
                trUnitDtls.Visible = false;
                trTNFP.Visible = false;
                tr3.Visible = false;
                tr4.Visible = false;

                trBOEAttach.Visible = true;
                trEOAttach.Visible = true;
                trEUBAttach.Visible = true;
                trAddBAPrdHead.Visible = false;
                trAddBAPrdValue.Visible = false;
                tblAddBADetails.Visible = false;
                trAddGAprdHead.Visible = false;
                trAddGAprdValue.Visible = false;
                trAddGADetails.Visible = true;
                trManDetails.Visible = false;
                trPrdDetails.Visible = false;


                lnkCancel.Visible = false;
                lnkCancelGA.Visible = false;

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                txtIGMNo.Text = ds.Tables[1].Rows[0]["IGMNumber"].ToString();
                txtIGMDate.Text = ds.Tables[1].Rows[0]["IGMDate"].ToString(); ////---------Added by Asad(28072014) for Shelf life calculation
                txtConsDesc.Text = ds.Tables[1].Rows[0]["Description"].ToString();
                txtImpDet.Text = ds.Tables[1].Rows[0]["PurposeRemark"].ToString();
                txtTotQty.Text = ds.Tables[1].Rows[0]["TotalQuantity"].ToString();
                // **  added by nandan rai date 16/01/2016 fro select Expected date 
                TxtExpectedDate.Text = ds.Tables[1].Rows[0]["ExpectedDOA"].ToString();

                //***************Added By Jitendra as on 09.01.2015*****************************//

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[1].Rows[0]["CustomFlag"])))
                    ViewState["CustomFlag"] = ds.Tables[1].Rows[0]["CustomFlag"].ToString();
                else
                    ViewState["CustomFlag"] = "";

                //*************End*************************************************************//
                //By vasem ahamad on 01-01-2013 for kacha
                if (Convert.ToString(ds.Tables[1].Rows[0]["IsKachaBOE"]) == "Y")
                {
                    ddlIsKacha.SelectedIndex = 1;
                }
                else
                {
                    ddlIsKacha.SelectedIndex = 0;
                }
                //End

                
                // Added by vishwa For Bulk Import without BOE

                if (Convert.ToString(ds.Tables[1].Rows[0]["IsWithoutBOE"]) == "Y")
                {
                    chkblkoil.Checked = true;
                }
                else
                {
                    chkblkoil.Checked = false;
                }

                //End
                foreach(ListItem li in ddlSourceCountry.Items)
                {
                    if(li.Value.Contains(ds.Tables[1].Rows[0]["SourceCountry"].ToString()))
                    {
                        ddlSourceCountry.SelectedValue = ds.Tables[1].Rows[0]["SourceCountry"].ToString();
                        break;
                    }
                }
                
                ViewState["SCountry"] = ds.Tables[1].Rows[0]["SourceCountry"].ToString();
                foreach (ListItem li in drpdwn_Importpurpose.Items)
                {
                    if (li.Text == ds.Tables[1].Rows[0]["ImportPurpose"].ToString())
                    {
                        li.Selected = true;
                        if (drpdwn_Importpurpose.SelectedValue == "1")
                        {
                            drpdwn_CImportpurpose.Visible = true;
                            foreach (ListItem lic in drpdwn_CImportpurpose.Items)
                            {
                                if (lic.Text == ds.Tables[1].Rows[0]["SubImportPurpose"].ToString())
                                {
                                    lic.Selected = true;
                                }
                            }
                            drpdwn_NImportpurpose.Visible = false;
                        }
                        else if (drpdwn_Importpurpose.SelectedValue == "2")
                        {
                            drpdwn_CImportpurpose.Visible = false;
                            drpdwn_NImportpurpose.Visible = true;
                            foreach (ListItem lin in drpdwn_NImportpurpose.Items)
                            {
                                if (lin.Text == ds.Tables[1].Rows[0]["SubImportPurpose"].ToString())
                                {
                                    lin.Selected = true;
                                    if (drpdwn_NImportpurpose.SelectedValue == "4")
                                    {
                                        //lblImpTypeHead.Visible = true;
                                        //lblImpTypeHead1.Visible = true;
                                        txtImpDet.Visible = true;
                                        lbl_ImpPurVal.Visible = true;
                                        //reqField0.Visible = true;
                                    }
                                    else
                                    {
                                        //lblImpTypeHead.Visible = false;
                                        //lblImpTypeHead1.Visible = false;
                                        txtImpDet.Visible = false;
                                        lbl_ImpPurVal.Visible = false;
                                        //reqField0.Visible = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            drpdwn_CImportpurpose.Visible = false;
                            drpdwn_NImportpurpose.Visible = false;
                            //lblImpTypeHead.Visible = false;
                            //lblImpTypeHead1.Visible = false;
                            txtImpDet.Visible = false;
                            lbl_ImpPurVal.Visible = false;
                            //reqField0.Visible = false;
                        }

                    }
                }

                drpdwn_PortofEntry.SelectedValue = ds.Tables[1].Rows[0]["PortofEntry"].ToString();
                drpdwn_ModeofEntry.SelectedValue = ds.Tables[1].Rows[0]["ModeofEntry"].ToString();


                txtPrefferedDate.Text = ds.Tables[1].Rows[0]["PS_DATE"].ToString();
                //mk_test
                string PStime = ds.Tables[1].Rows[0]["PS_TIME"].ToString();
                if (PStime != "")
                {
                    if (PStime.Contains("9"))
                    {
                        drpTimegap.SelectedIndex = 1;
                    }
                    else if (PStime.Contains("9"))
                    {
                        drpTimegap.SelectedIndex = 2;
                    }

                    else
                    {
                        drpTimegap.SelectedIndex = 0;
                    }
                }
                string[] Transit = ds.Tables[1].Rows[0]["TransitCountry"].ToString().Split(',');
                if (Transit.Length != 0)
                {
                    //int index = 0;
                    foreach (string s in Transit)
                    {
                        foreach (ListItem li in lst_TransitCountry.Items)
                        {
                            if (li.Text.Trim() == s.Trim())
                            {
                                li.Selected = true;

                            }
                        }
                        //index = lst_TransitCountry.SelectedIndex;
                    }
                    //lst_TransitCountry.SelectedIndex = index;
                }
                drpTimegap.SelectedValue = ds.Tables[1].Rows[0]["PS_TIME"].ToString();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtIECODEGA.Text = ds.Tables[0].Rows[0]["IECODE"].ToString();
                    txtNameThreeGA.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                    txtBOEGA.Text = ds.Tables[0].Rows[0]["BillofEntry"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["BillofEntryDate1"])))
                    {
                      txtBOEDateGA.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["BillofEntryDate1"]).ToString("dd/MM/yyyy");//Added by jitendra as on 30.05.2014
                    }
			
		    txtitmDesc.Text = ds.Tables[0].Rows[0]["ItemDesc"].ToString();
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["SCC"])))//Condition added by manjur on 22/11/2014
                    {
                    DDL_StorageCondition.SelectedValue = ds.Tables[0].Rows[0]["SCC"].ToString();
                    }

                    //DDL_StorageCondition.SelectedValue = ds.Tables[0].Rows[0]["SCC"].ToString();
                    DDL_COPM.SelectedValue = ds.Tables[0].Rows[0]["CountryOPM"].ToString();

                    if (ds.Tables[0].Rows[0]["MnfDtl"].ToString() == "N/A")
                    {
                        txtManDetails.Text = "";
                    }
                    else
                    {
                        txtManDetails.Text = ds.Tables[0].Rows[0]["MnfDtl"].ToString();
                    }

                    txtHSCODE.Text = ds.Tables[0].Rows[0]["HSCode"].ToString();
                    txtExp.Text = ds.Tables[0].Rows[0]["ExpDtl"].ToString();
                    txt_NFPkgs.Text = ds.Tables[0].Rows[0]["PkgsNmbr"].ToString();
                    txt_TFPkg.Text = ds.Tables[0].Rows[0]["PkgngType"].ToString();

                    //----------Asad(08082014) for Shelf Life-----------------
                    txtManfDateBA.Text = ds.Tables[0].Rows[0]["ManfDate"].ToString();
                    txtBBDateBA.Text = ds.Tables[0].Rows[0]["BBDate"].ToString();
                    //----------------------------------------------------------


                    BindPortsCFS((DataTable)Session["CFS"], ds.Tables[0].Rows[0]["CFSLocation"].ToString());

                    string cfsLocation = ds.Tables[0].Rows[0]["CFSLocation"].ToString();


                    

                    string cfsLocVal = null;
                    foreach (ListItem list in drp_CFSMain.Items)
                    {
                        if (cfsLocation == list.Text)
                        {
                            cfsLocVal = list.Value;
                            break;
                        }

                    }
                    //drp_CFSMain.SelectedItem.Text = ds.Tables[0].Rows[0]["CFSLocation"].ToString();
                    drp_CFSMain.SelectedValue = cfsLocVal;
                    //drp_CFSMain.SelectedValue = cfsLocation;
                    if (rbtn_ReImp.Checked == true)
                    {
                        //drpReImpPurpose.SelectedItem.Text = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
                        //drpReImpPurpose.SelectedItem.t
                        string reImpPurpose = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
                        string reVal = null;
                        foreach (ListItem list in drpReImpPurpose.Items)
                        {
                            if (reImpPurpose == list.Text)
                            {
                                reVal = list.Value;
                                break;
                            }
                        }
                        drpReImpPurpose.SelectedValue = reVal;
                        // drpReImpPurpose.SelectedItem.Text = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
                        txtReImportRsn.Text = ds.Tables[0].Rows[0]["ReImpReason"].ToString();
                        if (ds.Tables[6].Rows.Count > 0)
                        {

                            //by vaseem on 23-12-2013
                            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[6].Rows[0]["DocFile"].ToString();
                            //string myDocURL = "../writereaddata/" + ds.Tables[6].Rows[0]["DocFile"].ToString();
                            //End

                            hypRejLetter.Visible = true;
                            //hypDoc.Visible = true;
                            hypRejLetter.NavigateUrl = myDocURL;
                            fileRejLetter.Visible = false;
                            // inpFileBOEGA.Visible = false;
                            //RequiredFieldValidator11.Visible = false;
                            btnAttachRejLtr.Visible = false;
                            //btnAttachBOEGA.Visible = false;
                            linkDelRejLtr.Visible = true;
                            //lnk_DeleteFile.Visible = true;

                        }
                    }
                }
            }

            if (ds.Tables[2].Rows.Count > 0 && (rbtn_Regular.Checked == true || rbtn_Bulk.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true))
            {

                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[2].Rows[0]["DocFile"].ToString();
                Session["BOEDocFile"] = ds.Tables[2].Rows[0]["DocFile"].ToString();
                //string myDocURL = "../writereaddata/" +ds.Tables[2].Rows[0]["DocFile"].ToString();
                //End

                hypDoc.Visible = true;
                hypDoc.NavigateUrl = myDocURL;
                //hypDoc.Attributes.Add("href", "javascript:void(0);");
                //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                inpFileBOEGA.Visible = false;
                //RequiredFieldValidator11.Visible = false;
                btnAttachBOEGA.Visible = false;
                lnk_DeleteFile.Visible = true;
            }

            if (ds.Tables[3].Rows.Count > 0 && (rbtn_Regular.Checked == true || rbtn_Bulk.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true))
            {
                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //End

                hypDocEO.Visible = true;
                hypDocEO.NavigateUrl = myDocURL;
                //hypDocEO.Attributes.Add("href", "javascript:void(0);");
                //hypDocEO.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                inpFileEOGA.Visible = false;
                //RequiredFieldValidator16.Visible = false;
                //RequiredFieldValidator16.Visible = false;
                btnAttachEOGA.Visible = false;
                lnk_DeleteEOFile.Visible = true;

            }

            if (ds.Tables[4].Rows.Count > 0 && (rbtn_Regular.Checked == true || rbtn_Bulk.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true))
            {

                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[4].Rows[0]["DocFile"].ToString();
                //string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //End

                hypDocEUB.Visible = true;
                hypDocEUB.NavigateUrl = myDocURL;
                //hypDocEUB.Attributes.Add("href", "javascript:void(0);");
                //hypDocEUB.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                inpFileEUBGA.Visible = false;
                RequiredFieldValidator25.Visible = false;
                btnAttachEUBGA.Visible = false;
                lnk_DeleteEUBFile.Visible = true;

            }


            if (ds.Tables[7].Rows.Count > 0 && (rbtn_Regular.Checked == true || rbtn_Bulk.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true))
            {

                //by vaseem on 23-12-2013
               
                string myDocURLSpecimen = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[7].Rows[0]["Specimen_label"].ToString();
                string myDocURLIngredients = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[7].Rows[0]["Ingredients_list"].ToString();
                //string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //End


                string myDocURLINGCOPY =   myDocURLIngredients;
                Lbl_IngredientDtlBA.Visible = false;
                Hpl_VwIngredientDtl.Visible = true;
                Hpl_VwIngredientDtl.NavigateUrl = myDocURLINGCOPY;
              
                Flp_IngredientDtl.Visible = false;
                RegularExpressionValidator3.Visible = false;
                Btn_AttIngredientDtl.Visible = false;
                Lnk_RmIngredientDtl.Visible = true;

                 // New Modifie by Nandan Rai date 20/04/2016
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[7].Rows[0]["Specimen_label"].ToString())))
                {
                    string myDocURL =  myDocURLSpecimen;

                    Lbl_CopyLbl.Visible = false;

                    Hyl_ViewASpecimenLbl.Visible = true;
                    Hyl_ViewASpecimenLbl.NavigateUrl = myDocURL;

                    Flp_SpecimenLbl.Visible = false;
                    RegularExpressionValidator2.Visible = false;
                    Btn_AttSpecimenLbl.Visible = false;
                    Lnk_RmAttSpecimenLbl.Visible = true;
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
    protected void GVProductGA_DataBound(object sender, EventArgs e)
    {
        #region Merge Cell
        //for (int rowIndex = GVProductGA.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        //{
        //    GridViewRow gvRow = GVProductGA.Rows[rowIndex];
        //    GridViewRow gvPreviousRow = GVProductGA.Rows[rowIndex + 1];

        //    LinkButton lnkPrdAdd = (LinkButton)gvRow.Cells[6].FindControl("lnkPrdAdd");

        //    if (gvPreviousRow.Cells[7].RowSpan < 2)
        //    {
        //        gvRow.Cells[7].RowSpan = 2;
        //    }
        //    else
        //    {
        //        gvRow.Cells[7].RowSpan = gvPreviousRow.Cells[7].RowSpan + 1;
        //    }
        //    gvPreviousRow.Cells[7].Visible = false;
        //}
        #endregion
    }
    private bool IsNumberValidated(string strTextEntry)
    {
        Regex objNotWholePattern = new Regex("^-?(?:\\d+(?:\\.\\d*)?|\\.\\d+)$");
        return objNotWholePattern.IsMatch(strTextEntry);
    }
    private bool IsIntValidated(string strTextEntry)
    {
        Regex objNotWholePattern = new Regex("^[0-9]*$");
        return objNotWholePattern.IsMatch(strTextEntry);
    }

    #region IECODE Validation From DGFT

    bool BindIECodeDATAFromDGFT(string IECODE, string Name)
    {
        string MyData ="";
        IecValidation objiec = new IecValidation();

       //====Modify by jitendra as on 05.05.2014
        int Count = Name.Length;
        MyData = objiec.RequestValidation(IECODE, Name.Substring(0, Count));
       //  MyData = objiec.RequestValidation(IECODE, Name.Substring(0, 3));
        //=========================================//

        if (MyData.ToString() == "SERVER NOT AVAILABLE")
        {
            string MyData1 = objiec.RequestValidationDgft(IECODE, Name);
            if (MyData1.ToString() == "SERVER NOT AVAILABLE")
            {
                lblAppMsg.Visible = true;
                if (rbtn_Bulk.Checked == true)
                    lblMessage.Text = "Sorry! DGFT Server to validate your IE CODE is currently not available , please try after some time.";
                    
                else
                    lblAppMsg.Text = "Sorry! DGFT Server to validate your IE CODE is currently not available , please try after some time.";

                return false;
            }
            else
            {
                return FilterAndSave(MyData1);
            }
        }
        else
        {
            return FilterAndSave(MyData);
        }


        //CHAClient client = new CHAClient();
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //try
        //{
        //    client.Open();
        //    client.Update_ImporterMaster(IECODE, Name);
        //    client.Close();
        //}
        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    LGN.Open();
        //    int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
        //    LGN.Close();

        //}

        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref client);
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //}
        //return true;
    }
    public bool FilterAndSave(string strResHTML)
    {
        IecValidation objie = new IecValidation();
        string strHtmlRemove = RemoveHTML(strResHTML);
        if (strHtmlRemove == "Invalid")
        {
            return false;
        }
        else
        {
            //Extract data from string
            Regex r = new Regex(@"\s+");
            strHtmlRemove = r.Replace(strHtmlRemove, @" ");
            return SaveDetailToDB(strHtmlRemove);
        }
    }
    private string RemoveHTML(string strHTML)
    {
        string strOutput = "Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("Directors");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                strOutput = "Invalid";
                lblMessage.Text = "No Data Available With DGFT For The Given IEC " + txtIECODE.Text;
            }
            else
            {
                strHTML = strHTML.Substring(searchIndex, charToRead).Replace("<BR>", "~");

                Regex objregex = new Regex("<(.|\n)+?>");

                strOutput = objregex.Replace(strHTML, " ");
            }
        }
        catch (Exception ex)
        {

        }

        return strOutput;
    }
    public bool SaveDetailToDB(string strResult)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        List<string> strDataList = new List<string>();

        bool flag = true, flagName = true;
        try
        {
            int startIndex = 0;
            int endIndex = 0;
            int charToRead = 0;
            string strData = "";


            //Get IEC Code
            startIndex = strResult.IndexOf("IEC");
            endIndex = strResult.IndexOf("IEC Allotment Date");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
                txtIECODE.Text = "";
                flag = false;
            }
            else
            {
                strData = strResult.Substring((startIndex + "IEC :".Length), (charToRead - "IEC :".Length));
                //strDataList.Add(strData);
                txtIECODE.Text = strData.TrimEnd().TrimStart();
                strData = "";
            }

            //Importer Name
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                flagName = false;
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf('~');
                string name = strData.Substring(0, strData.IndexOf('~'));
                hdnImporter.Value = name;

            }
            //Added by Jitendra as on 06-Mar_2014 *****


            //Party Name and pin
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
                // strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf('~');
                string name = strData.Substring(0, strData.IndexOf('~'));
                //strDataList.Add(address);
                //txtCompName.Text = name.TrimEnd().TrimStart();

                //-- Party Address
                startIndex = endIndex;
                if (startIndex > 0)
                {
                    try
                    {
                        string Address = strData.Substring(startIndex.ToString().Length - 1, strData.IndexOf("PIN") - 3);
                        impAddress = Address.Replace("~", "").TrimEnd().TrimStart();
                    }
                    catch (Exception ex)
                    {
                        impAddress = "";
                    }
                }


                startIndex = strData.IndexOf("PIN");
                if (startIndex > 0)
                {
                    try
                    {

                        string pin = strData.Substring(startIndex + "PIN-".Length, 6);
                        impPin = pin;
                    }
                    catch (Exception ex)
                    {
                        impPin = "";
                    }
                    // strDataList.Add(pin);
                    //txtPin.Text = pin.TrimEnd().TrimStart();
                }
                else
                {
                    //  strDataList.Add(null);
                }


            }

            strData = "";



            // Phone No

            startIndex = strResult.IndexOf("Phone No");
            endIndex = strResult.IndexOf("e_mail");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "Phone No :".Length), (charToRead - "Phone No :".Length));
                    strData = strData.Replace("-", "");
                    //strDataList.Add(strData);
                    impPhone = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    impPhone = "";
                }
            }

            // Email

            startIndex = strResult.IndexOf("e_mail");
            endIndex = strResult.IndexOf("Exporter Type");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "e_mail :".Length), (charToRead - "e_mail :".Length));
                    //strDataList.Add(strData);
                    impEmail = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    impEmail = "";
                }
            }
            //

            if (flag && flagName)
            {

                client.Open();
                client.Update_ImporterMaster(txtIECODE.Text, hdnImporter.Value, impAddress, impPin, impEmail, impPhone);
                client.Close();
            }

           

            strData = "";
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

        return flag;
    }
    #endregion
    #region Bind Deails on Form
    void BindSourceCountry()
    {
        //Function to get country list : Created By Mukesh Kr.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSourceCountry();
            client.Close();
            //ddlSourceCountry.DataSource = ds;
            //ddlSourceCountry.DataTextField = "Country_Name";
            //ddlSourceCountry.DataValueField = "Country_Code";
            //ddlSourceCountry.DataBind();
            //ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));
            //DataTable dt = ds.Tables[0];
            //DataRow dr = dt.NewRow();
            //dr[0] = "0";
            //dr[1] = "0";
            //dr[2] = "0";
            //dr[3] = "-Select-";
            //dt.Rows.InsertAt(dr, 0);

            ddlSourceCountry.DataSource = ds.Tables[0];
            ddlSourceCountry.DataTextField = "Country_Name";
            ddlSourceCountry.DataValueField = "Country_Code";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));
            ddlSourceCountry.SelectedIndex = 0;

            DDL_COPM.DataSource = ds.Tables[0];
            DDL_COPM.DataTextField = "Country_Name";
            DDL_COPM.DataValueField = "Country_Code";
            DDL_COPM.DataBind();
            DDL_COPM.Items.Insert(0, new ListItem("-Select-", "0"));
            DDL_COPM.SelectedIndex = 0;

            DDL_COPMGA.DataSource = ds.Tables[0]; ;
            DDL_COPMGA.DataTextField = "Country_Name";
            DDL_COPMGA.DataValueField = "Country_Code";
            DDL_COPMGA.DataBind();
            DDL_COPMGA.Items.Insert(0, new ListItem("-Select-", "0"));
            DDL_COPMGA.SelectedIndex = 0;

            lst_TransitCountry.DataSource = ds.Tables[0];
            lst_TransitCountry.DataTextField = "Country_Name";
            lst_TransitCountry.DataValueField = "Country_Code";
            lst_TransitCountry.DataBind();
            //lst_TransitCountry.Items.Insert(0, new ListItem("-Select-", "0"));
            //lst_TransitCountry.SelectedIndex = 0;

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
    void BindPortEntry()
    {
        //Function to get Port list : Created By Mukesh Kr.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindPortEntry(LicenseNo.ToString());
            if(Session["UserType"]=="CHA")
            drpdwn_PortofEntry.DataSource = ds;
            else
                drpdwn_PortofEntry.DataSource = ds.Tables[1];
            drpdwn_PortofEntry.DataTextField = "port_name";
            drpdwn_PortofEntry.DataValueField = "port_id";
            drpdwn_PortofEntry.DataBind();
            //drpdwn_PortofEntry.Items.Insert(0, new ListItem("Please Select", "0"));

           // drpdwn_PortofEntry.Items.Remove(drpdwn_PortofEntry.Items.FindByValue("401"));
           // drpdwn_PortofEntry.Items.Remove(drpdwn_PortofEntry.Items.FindByValue("483"));
          
            client.Close();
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
    void GetCHA_Details()
    {
        ////Function to get CHA Details of Current Logged in CHA : Created By Mukesh Kr.
        //CHAClient client = new CHAClient();
        //client.Open();
        //DataSet ds = client.GetCHA_Details(LicenseNo.ToString());
        ////lblCHAName.Text = ds.Tables[0].Rows[0]["CHAName"].ToString();
        //lblCHALic.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
        //lblCHAPhone.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
        //lblCHACoName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
        //lbl_CHAPanNo.Text = ds.Tables[0].Rows[0]["PanNo"].ToString();
        //lblCHAEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
        //client.Close();

    }
    void Import_Purpose()
    {
        //Function to get Import Purpose List : Created By Mukesh Kr.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindImportPurpose();
            drpdwn_Importpurpose.DataSource = ds;
            drpdwn_Importpurpose.DataTextField = "ImportPurpose";
            drpdwn_Importpurpose.DataValueField = "ImportPurpose";
            drpdwn_Importpurpose.DataBind();
            drpdwn_Importpurpose.Items.Insert(0, new ListItem("-Select-", "0"));
            client.Close();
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
    void BindProducts()
    {
        //CHAClient client = new CHAClient();
        //client.Open();
        //DataSet ds = client.GetAllProductsForApp();

        //drpProduct.DataSource = ds;
        //drpProduct.DataTextField = "Description";
        //drpProduct.DataValueField = "HSCODE";
        //drpProduct.DataBind();
        //drpProduct.Items.Insert(0, new ListItem("-Select-", "0"));

        //drpProductGA.DataSource = ds;
        //drpProductGA.DataTextField = "Description";
        //drpProductGA.DataValueField = "HSCODE";
        //drpProductGA.DataBind();
        //drpProductGA.Items.Insert(0, new ListItem("-Select-", "0"));

        //client.Close();
    }
    void BindPortsCFS(DataTable dt, string port)
    {
        DataTable dtCFS = new DataTable();
        DataRow[] foundrow = dt.Select("PortID = '" + drpdwn_PortofEntry.SelectedValue + "'");

        DataColumn dcName = new DataColumn("CFSName");
        dtCFS.Columns.Add(dcName);

        DataColumn dcId = new DataColumn("CFSId");
        dtCFS.Columns.Add(dcId);

        for (int i = 0; i < foundrow.Length; i++)
        {
            dtCFS.Rows.Add(foundrow[i]["CFSName"].ToString(), foundrow[i]["CFSId"].ToString());
        }

        drp_CFSMain.DataSource = dtCFS;
        drp_CFSMain.DataTextField = "CFSName";
        drp_CFSMain.DataValueField = "CFSId";
        drp_CFSMain.DataBind();
        drp_CFSMain.Items.Insert(0, new ListItem("", "0"));

        drpCFSLocation.DataSource = dtCFS;
        drpCFSLocation.DataTextField = "CFSName";
        drpCFSLocation.DataValueField = "CFSId";
        drpCFSLocation.DataBind();
        drpCFSLocation.Items.Insert(0, new ListItem("-Select-", "0"));

        drpCFSGA.DataSource = dtCFS;
        drpCFSGA.DataTextField = "CFSName";
        drpCFSGA.DataValueField = "CFSId";
        drpCFSGA.DataBind();
        drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));
        if (rbtn_ReImp.Checked == true)
        {
            tRReImport.Visible = true;
            trRejLetter.Visible = true;
        }


        //Added by vishwa in case of bulk import without BOE
        if (Session["UserType"] == "CHA")
        {
            if (chkblkoil.Checked == true)
            {
                drp_CFSMain.ClearSelection();
                drp_CFSMain.Enabled = false;
                drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = true;
                drp_CFSMain.Items.FindByText("CFS Not Required").Selected = true;

                drpCFSLocation.ClearSelection();
                drpCFSLocation.Enabled = false;
                drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = true;
                drpCFSLocation.Items.FindByText("CFS Not Required").Selected = true;

                drpCFSGA.ClearSelection();
                drpCFSGA.Enabled = false;
                drpCFSGA.Items.FindByText("CFS Not Required").Enabled = true;
                drpCFSGA.Items.FindByText("CFS Not Required").Selected = true;
            }
            else
            {
                drp_CFSMain.ClearSelection();
                drp_CFSMain.Enabled = true;
                drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;


                drpCFSLocation.ClearSelection();
                drpCFSLocation.Enabled = true;
                drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;


                drpCFSGA.ClearSelection();
                drpCFSGA.Enabled = true;
                drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;

            }
        }
        //drpdwn_PortofEntry.Items.Remove(drpdwn_PortofEntry.Items.FindByValue("401"));
       // drpdwn_PortofEntry.Items.Remove(drpdwn_PortofEntry.Items.FindByValue("483"));
    }
    void BindUnits()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = client.GetUnits();
            client.Close();
            Session["CFS"] = ds.Tables[1];
            drpUnit.DataSource = ds;
            drpUnit.DataTextField = "Unit";
            drpUnit.DataValueField = "Unit";
            drpUnit.DataBind();
            drpUnit.Items.Insert(0, new ListItem("-Select-", "0"));

            drpUnitGA.DataSource = ds;
            drpUnitGA.DataTextField = "Unit";
            drpUnitGA.DataValueField = "Unit";
            drpUnitGA.DataBind();
            drpUnitGA.Items.Insert(0, new ListItem("-Select-", "0"));

            drpUnitAll.DataSource = ds;
            drpUnitAll.DataTextField = "Unit";
            drpUnitAll.DataValueField = "Unit";
            drpUnitAll.DataBind();
            //drpUnitAll.Items.Insert(0, new ListItem("-Select-", "0"));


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
    #endregion
    protected void lnkPrdAdd_OnClick(object sender, EventArgs e)
    {
        //Added By Jitendra as on 09.01.2015
        ViewState["UpdateFlag"] = "N";
        ViewState["CustomFlag"] = "";
        lnkAddGA.Text = "Add Product";
        EnableDisable_Control();
        LinkButton lnkPrdAd = (LinkButton)sender;//Gets id of the button clicked
        GridViewRow row1 = (GridViewRow)lnkPrdAd.NamingContainer;//get the gridview row of the button.


        //trAddBAPrdHead.Visible = false;
        //trAddBAPrdValue.Visible = false;
        //tblAddBADetails.Visible = false;
        //trAddGAprdHead.Visible = false;
        //trAddGAprdValue.Visible = false;
        Check_Radio();
        trAddGADetails.Visible = true;
        txtHSCODEGA.Text = "";
        DDL_StorageConditionGA.SelectedIndex = 0;
        txt_ItemDBOE.Text = "";
        txtExpDetails.Text = "";
        txtQtyGA.Text = "";
        txtInvoiceGA.Text = "";
        txtNoofContGA.Text = "";
        txtItemDescGA.Text = "";
        txtManufacturer.Text = "";
        DDL_COPMGA.SelectedIndex = 0;
        drpCFSGA.SelectedIndex = drp_CFSMain.SelectedIndex;

        ddlproperietyp.SelectedIndex = 0;
        tr_certificationupload.Visible = false;
        Div1.Visible = false;
        //*****Added By jitendra as on 09.01.2014********//
        txt_NFPkgsGA.Text = "";
        txt_TFPkgGA.Text = "";
        txtManfDate.Text = "";
        txtBBDate.Text = "";
        // drpUnitGA.SelectedIndex = 0;
        txtHSCODEGA.Enabled = true;
        txt_ItemDBOE.Enabled = true;
        txtManufacturer.Enabled = true;
        txtNoofContGA.Enabled = true;
        txtInvoiceGA.Enabled = true;
        //  drpUnitGA.Enabled = true;
        drpCFSGA.Enabled = true;
        //*****End***************************************//


        hlnk_SpecimenCopy.Visible = false;

        Flp_SpecimenCopy.Visible = true;
        RegularExpressionValidator12.Visible = true;
        Btn_AttachSpcCopy.Visible = true;
        Lnk_RemoveSpecimenCopy.Visible = false;

        Flp_IngredientDtls.Visible = true;
        RegularExpressionValidator13.Visible = true;
        hlnk_IngredientDtls.Visible = false;
        Btn_IngredientDtls.Visible = true;
        Lnk_RemoveIngredientDtls.Visible = false;


        LblErDcltrs.Visible = false;
        HylnkVw_EndDclrt.Visible = false;
        Flp_EndDclrt.Visible = true;
        RegularExpressionValidator14.Visible = false;
        btn_AttachEndDclr.Visible = true;
        Lnk_RmvEndDclrts.Visible = false;

    }
    protected void lnkAddImprter_Click(object sender, EventArgs e)
    {
        Check_Radio();
        txtIECODE.Text = "";
        txtNameThree.Text = "";
        txtBOE.Text = "";
        txtBOEDate.Text = "";

        txtInvoice.Text = "";
        //drpProduct.SelectedIndex = 0;
        txtQty.Text = "";
        drpUnit.SelectedIndex = 0;
        txtNoofCont.Text = "";
        drpCFSLocation.SelectedIndex = drp_CFSMain.SelectedIndex;

        txtIECODE.Enabled = true;
        txtNameThree.Enabled = true;


        //tdtxtBOEDateHead.Visible = true;
        //tdtxtBOEDateVal.Visible = true;
        tdTxtBOEHead.Visible = true;
        tdtxtBOEVal.Visible = true;
        tdtxtIECHead.Visible = true;
        tdtxtIECVal.Visible = true;
        tdtxtImpHead.Visible = true;
        tdtxtImpVal.Visible = true;
        tblAddBADetails.Visible = true;


        //Below code Added By Bhanu:06/03/2013.

        inpFileEO.Visible = true;
        btnAttachImpExm.Visible = true;
        hyrlinkAttachImpExm.Visible = false;
        lnkbtnAttachImpExm.Visible = false;

        //inpFileBOE.Visible = true;
        //btnAttachBOE.Visible = true;
        //lnkbtnAttachBOE.Visible = false;
        //hyrlinkAttachBOE.Visible = false;

        inpFileEUB.Visible = true;
        btnAttachEndUsageBond.Visible = true;
        hyrlinkAttachEndUsageBond.Visible = false;
        lnkbtnAttachEndUsageBond.Visible = false;

        Div7.Visible = false;
        //hypDoc.Visible = false;
        //inpFileBOEGA.Visible = true;
        //RequiredFieldValidator11.Visible = true;
        //btnAttachBOEGA.Visible = true;
        //lnk_DeleteFile.Visible = false;




    }
    protected void lnkCancel_Click(object sender, EventArgs e)
    {
        txtIECODE.Text = "";
        txtNameThree.Text = "";
        txtBOE.Text = "";
        txtBOEDate.Text = "";
        //drpProduct.SelectedIndex = 0;
        txtQty.Text = "";
        drpUnit.SelectedIndex = 0;
        txtNoofCont.Text = "";
        drpCFSLocation.SelectedIndex = drp_CFSMain.SelectedIndex;
        tblAddBADetails.Visible = false;
        Check_Radio();
    }
    void bind_Documents()
    {
        //CHAClient client = new CHAClient();
        //client.Open();
        //DataSet ds = client.Bind_Document(LicenseNo.ToString());
        //client.Close();

        //if (ds.Tables[0].Rows.Count > 0)
        //{
        //    GV_Document.DataSource = ds;
        //    GV_Document.DataBind();
        //}
    }
    protected void btnAttach_Click(object sender, EventArgs e)
    {
        //lblErrBOEAttGA.Visible = false;
        //lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((inpFileBOEGA.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                //lblErrBOEAttGA.Visible = true;
                //lblErrBOEAttGA.Text = "Select File to Attach";
                //return;

            }
            else
            {
                int fileSzBOE = inpFileBOEGA.PostedFile.ContentLength;
                if (fileSzBOE > 3145728)
                {
                    //lblErrBOEAttGA.Visible = true;
                    //lblErrBOEAttGA.Text = "File size exceeds  3 MB";
                    //return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileBOEGA.PostedFile.FileName));
                //string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                clsFileUpload.CHA_Doc_Save(inpFileBOEGA, fileName);
                Session["BOEDocFile"] = fileName;

                //End
                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
               // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();

                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    Session["BOEDocFile"] = null;
                    if (File.Exists(PathF1))
                    {
                        Session["BOEDocFile"] = null;
                        File.Delete(PathF1);
                        //lblErrBOEAttGA.Visible = true;
                        //lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {

                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("0", "Bill of Entry", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, "","Y");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypDoc.Visible = true;
                    hypDoc.NavigateUrl = myDocURL;
                    //hypDoc.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();
                    inpFileBOEGA.Visible = false;
                    //RequiredFieldValidator11.Visible = false;
                    //revd.Visible = false;
                    btnAttachBOEGA.Visible = false;
                    lnk_DeleteFile.Visible = true;
                    Check_Radio();

                }


                //******************END**********************************************//

   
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
    protected void btnAttachEOGA_Click(object sender, EventArgs e)
    {
        //lblErrBOEAttGA.Visible = false;
        //lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((inpFileEOGA.FileName == ""))
            {
                // lblMessage.Text = "Error - a file name must be specified.";
                //lblErrEOAttGA.Visible = true;
                //lblErrEOAttGA.Text = "Select File to Attach";
                //return;
            }
            else
            {
                int fileSzEOG = inpFileEOGA.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    //lblErrEOAttGA.Visible = true;
                    //lblErrEOAttGA.Text = "File size exceeds  3 MB";
                    //return;

                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(inpFileEOGA.PostedFile.FileName));
                //string fileName = "AppDocs/EXOR_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "EXOR_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEOGA, fileName);
                //inpFileEOGA.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        //lblErrEOAttGA.Visible = true;
                        //lblErrEOAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("1", "Examination Order", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, "","Y");
                    client.Close();

                    //string myDocURL = "../writereaddata/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                    hypDocEO.Visible = true;
                    hypDocEO.NavigateUrl = myDocURL;
                    //hypDocEO.Attributes.Add("href", "javascript:void(0);");
                    //hypDocEO.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();
                    inpFileEOGA.Visible = false;
                    //RequiredFieldValidator16.Visible = false;
                    //RegularExpressionValidator2.Visible = false;
                    btnAttachEOGA.Visible = false;
                    lnk_DeleteEOFile.Visible = true;
                    Check_Radio();

                }


                //******************END**********************************************//
          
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
    protected void btnAttachEUBGA_Click(object sender, EventArgs e)
    {
        //lblErrBOEAttGA.Visible = false;
        //lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((inpFileEUBGA.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                lblErrEUBAttGA.Visible = true;
                lblErrEUBAttGA.Text = "Select File to Attach";
                return;
            }
            else
            {
                int fileSzEUB = inpFileEUBGA.PostedFile.ContentLength;
                if (fileSzEUB > 3145728)
                {
                    lblErrEUBAttGA.Visible = true;
                    lblErrEUBAttGA.Text = "File size exceeds  3 MB";
                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(inpFileEUBGA.PostedFile.FileName));
                //string fileName = "AppDocs/EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 14-01-2015************************//

                string fileName = "EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEUBGA, fileName);
                //inpFileEUBGA.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        //RegularExpressionValidator4.Visible = false;
                        lblErrEUBAttGA.Visible = true;
                        lblErrEUBAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {

                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("8", "End Usage Declaration", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, "","Y");
                    client.Close();

                    //by vaseem on 23-12-2013
                    //string myDocURL = "../writereaddata/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                    hypDocEUB.Visible = true;
                    hypDocEUB.NavigateUrl = myDocURL;
                    //hypDocEUB.Attributes.Add("href", "javascript:void(0);");
                    //hypDocEUB.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();
                    inpFileEUBGA.Visible = false;
                    RequiredFieldValidator25.Visible = false;
                    RegularExpressionValidator4.Visible = false;
                    btnAttachEUBGA.Visible = false;
                    lnk_DeleteEUBFile.Visible = true;
                    Check_Radio();

                }


                //******************END**********************************************//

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
    //protected void GV_Document_DataBound(object sender, EventArgs e)
    //{
    //    #region Merge Cell
    //    for (int rowIndex = GV_Document.Rows.Count - 2; rowIndex >= 0; rowIndex--)
    //    {
    //        GridViewRow DL_Row = GV_Document.Rows[rowIndex];
    //        GridViewRow DL_PreviousRow = GV_Document.Rows[rowIndex + 1];

    //        if (DL_Row.Cells[0].Text == DL_PreviousRow.Cells[0].Text)
    //        {
    //            if (DL_PreviousRow.Cells[0].RowSpan < 2)
    //            {
    //                DL_Row.Cells[0].RowSpan = 2;
    //            }
    //            else
    //            {
    //                DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
    //            }
    //            DL_PreviousRow.Cells[0].Visible = false;

    //            if (DL_PreviousRow.Cells[2].RowSpan < 2)
    //            {
    //                DL_Row.Cells[2].RowSpan = 2;
    //            }
    //            else
    //            {
    //                DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
    //            }
    //            DL_PreviousRow.Cells[2].Visible = false;

    //        }

    //    }
    //    #endregion
    //}
    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
            Label lblDoc = (Label)e.Row.FindControl("lblDoc");

            if (hdnUpFlag.Value.Trim() == "U")
            {
                hypDoc.Visible = true;
                e.Row.Cells[1].Visible = true;

                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                hypDoc.NavigateUrl = myDocURL;
                //hypDoc.Attributes.Add("href", "javascript:void(0);");
                //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                lblDoc.Visible = false;
            }
            else
            {
                hypDoc.Visible = false;
            }
        }
    }
    protected void lnkAddGA_Click(object sender, EventArgs e)
    {
       

        //****************Added By Jitendra as on 15.01.205***********************//
        if (lnkAddGA.Text == "Add Product")
            ViewState["UpdateFlag"] = "N";
        else
            ViewState["UpdateFlag"] = "Y";
        //******************End***************************************************//
        if (ddlproperietyp.SelectedIndex == 1)
        {
            if (flp_certification.Visible == true)
            {
                Div1.Visible = true;
                lblprderror.Text = "Please Attach Certification of Analysis.";
                return;
            }
            else
            {
                Div1.Visible = false;
                lblprderror.Text = "";
            }
        }

        if (ValidateProductsDetailsForGenaralApplication())
        {
            if (CheckImporterFromImporterMaster(txtIECODEGA.Text) || BindIECodeDATAFromDGFT(txtIECODEGA.Text, txtNameThreeGA.Text))
            {
                Check_Radio();
                InsertTempProductDetailsForGeneralApp();
                Bind_TempDetails();
                txtHSCODEGA.Text = "";
                txtQtyGA.Text = "";
                drpUnitGA.SelectedIndex = 0;
                DDL_StorageConditionGA.SelectedIndex = 0;
                txtItemDescGA.Text = "";
                txtNoofContGA.Text = "";
                txt_NFPkgsGA.Text = "";
                txt_TFPkgGA.Text = "";
                drpCFSGA.SelectedIndex = 0;
                tblAddBADetails.Visible = false;
                lblMessage.Text = "";

                Div1.Visible = false;
                ShowHideAddbtn();//**********Added By Jitendra as on 19.02.2015******
            }
            else
            {
                lblMessageGA.Visible = true;
                lblMessageGA.Text = "Invalid IEC Code / Importer Name";
            }
        }

        else //Added  by jitendra
        {
            if (txtNameThreeGA.Text.Trim().Length < 3)
            {
                lblErrNameGA.Visible = true;
                lblErrNameGA.Text = "First 3 characters of Importer's/Company Name Required.";
            }
        }

    }

    bool CheckCustomBOE()// To check duplicate BOE in draft applications
    {
        bool boolFlag;
        CHAClient client = new CHAClient();
        client.Open();
        boolFlag = client.CheckCustomBOE(txtBOEGA.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text, Hdn_RefNo.Value.ToString());
        client.Close();
        return boolFlag;
    }

    protected void lnkCancelGA_Click(object sender, EventArgs e)
    {
        Check_Radio();
        txtHSCODEGA.Text = "";
        DDL_StorageConditionGA.SelectedIndex = 0;
        txtQtyGA.Text = "";
        drpUnitGA.SelectedIndex = 0;
        txtItemDescGA.Text = "";
        txtNoofContGA.Text = "";
        drpCFSGA.SelectedIndex = 0;
        trAddGADetails.Visible = false;
    }
    bool ValidateProductsDetailsForGenaralApplication()
    {
        bool flag = true;
        //if (txtIECODEGA.Text.Trim() == "")
        //{
        //    lblErrIECGA.Visible = true;
        //    flag = false;
        //}
        //else
        //    lblErrIECGA.Visible = false;

        //if (txtNameThreeGA.Text.Trim() == "")
        //{
        //    lblErrNameGA.Visible = true;
        //    flag = false;
        //}
        //else
        //    lblErrNameGA.Visible = false;
        //if (txtBOEGA.Text.Trim() == "")
        //{
        //    lblErrBOEGA.Visible = true;
        //    flag = false;
        //}
        //else
        //    lblErrBOEGA.Visible = false;
        //if (txtBOEDateGA.Text.Trim() == "")
        //{
        //    lblBOEDtGAErr.Visible = true;
        //    flag = false;
        //}
        //else
        //{


        //    DateTimeFormatInfo format = new DateTimeFormatInfo();
        //    format.ShortDatePattern = "dd/MM/yyyy";

        //    string BOEDate = txtBOEDateGA.Text.ToString();
        //    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


        //    DateTime BOEDt = DateTime.Parse(BOEDate, format);
        //    DateTime CurrentDate = DateTime.Parse(CurDate, format);

        //    if (BOEDt > CurrentDate)
        //    {
        //        flag = false;
        //        lblBOEDtGAErr.Visible = true;
        //        lblBOEDtGAErr.Text = "Bill of Entry date cannot be later than today's date.";
        //    }
        //    else
        //    {
        //        lblBOEDtGAErr.Visible = false;
        //    }
        //}
        if(TxtExpectedDate.Text=="")
        {
            lblExpectedDate.Visible = true;
            flag = false;

        }
        else
        {
            lblExpectedDate.Visible = false;
           
        }
        if (txtHSCODEGA.Text == "")
        {
            flag = false;
        }
        else
            lblBOEErr.Visible = false;
        if (txtQtyGA.Text.Trim() == "")
        {
            lblQtyErr.Visible = false;
          
        }
        else
        {
            if (!IsNumberValidated(txtQtyGA.Text))
            {
                lblQtyErr.Visible = true;
                flag = false;
            }
            else
                lblQtyErr.Visible = false;
        }
        if (drpUnitGA.SelectedIndex == 0)
        {
            lblUnitErr.Visible = true;
            flag = false;
        }
        else
            lblUnitErr.Visible = false;

        if (DDL_StorageConditionGA.SelectedIndex == 0)
        {
            lbl_ERSCGA.Visible = true;
            flag = false;
        }
        else
            lbl_ERSCGA.Visible = false;

        if (txtItemDescGA.Text.Trim() == "")
        {
            lblErrItemDescGA.Visible = true;
            flag = false;
        }
        else
            lblErrItemDescGA.Visible = false;
        if (txtNoofContGA.Text.Trim() == "")
        {
            //lblNoofContErr.Visible = true;
            flag = false;
        }
        else
        {
            //lblNoofContErr.Visible = false;
        }
        //if (drpCFSGA.SelectedIndex == 0)
        //{
        //    lblCFSLocationErr.Visible = true;
        //    flag = false;
        //}
        //else
        //    lblCFSLocationErr.Visible = false;

        if (txtNameThreeGA.Text.Trim().Length < 3)// Added by jitendra as on 03/05/2014
        {
            //lblNoofContErr.Visible = true;
            flag = false;
        }


        lbl_ErrorNoofContGA.Text = "";
        string[] arr = txtNoofContGA.Text.Split(',');
        bool flag1 = true;
        bool flag2 = true;
        if (drpdwn_ModeofEntry.SelectedValue != "Air")
        {

            foreach (string s in arr)
            {
                int ax = 0;

                foreach (char a in s.Trim())
                {
                    ax++;
                    if (ax <= 4)
                    {
                        if (!(char.IsLetter(a)))
                        {
                            flag1 = false;
                        }
                    }
                    else
                    {
                        if (!(char.IsDigit(a)))
                        {
                            flag2 = false;
                        }
                    }


                }
                //if (flag1 == false || flag2 == false || s.Length < 11)
               // {
                   // lbl_ErrorNoofContGA.Text = "One Of the container ID is in not correct format. Container ID should be like abcd1234567 format";
                    //lbl_ErrorNoofContGA.Visible = true;
                   // flag = false;
               // }
               // else
               // {
                    //lbl_ErrorNoofContGA.Visible = false;
                //}

            }
        }

        if (ViewState["UpdateFlag"].ToString() == "N")
        {
            if (ItemAlreadyAdded())
            {
                flag = false;
                lblMessageGA.Text = "Item Alredy Added.";
            }
        }
        if (!CheckProductsFromProductMaster(txtHSCODEGA.Text.Substring(0, 8)))
        {
            flag = false;
            lblMessageGA.Text = "Product doesn't exists.";
            MP_HSCode_Confirmation.Show();
        }

        return flag;
    }
    bool ItemAlreadyAdded()
    {
        bool flag = false;
        foreach (GridViewRow row in GVProductGA.Rows)
        {
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            if (hdnItem.Value.Trim() == txtItemDescGA.Text.Trim())
            {
                flag = true;
                break;
            }
        }
        return flag;
    }
    protected void drpdwn_NImportpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpdwn_NImportpurpose.SelectedValue == "4")
        {
            //lblImpTypeHead.Visible = true;
            //lblImpTypeHead1.Visible = true;
            txtImpDet.Visible = true;
            lbl_ImpPurVal.Visible = true;
            //reqField0.Visible = true;
        }
        else
        {
            //lblImpTypeHead.Visible = false;
            //lblImpTypeHead1.Visible = false;
            txtImpDet.Visible = false;
            lbl_ImpPurVal.Visible = false;
            //reqField0.Visible = false;
        }
    }
    protected void drpdwn_Importpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpdwn_Importpurpose.SelectedValue == "1")
        {
            drpdwn_CImportpurpose.Visible = true;
            drpdwn_CImportpurpose.SelectedValue = "1";
            drpdwn_NImportpurpose.Visible = false;
        }
        else if (drpdwn_Importpurpose.SelectedValue == "2")
        {
            drpdwn_CImportpurpose.Visible = false;
            drpdwn_NImportpurpose.Visible = true;
            drpdwn_NImportpurpose.SelectedValue = "1";
        }
        else
        {
            drpdwn_CImportpurpose.Visible = false;
            drpdwn_NImportpurpose.Visible = false;
        }
        txtImpDet.Visible = false;
        lbl_ImpPurVal.Visible = false;
    }
    protected void GVProductGA_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.CommandName == "Delete")
            {
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).Parent.Parent;
                HiddenField hdnProduct = (HiddenField)(row.FindControl("hdnProduct"));
                HiddenField hdnItemCode = (HiddenField)(row.FindControl("hdnItemCode"));


                client.Open();
                client.DeleteTempProductForGeneralApp(LicenseNo.ToString(), hdnProduct.Value, hdnItemCode.Value, Hdn_RefNo.Value);
                client.Close();
                Bind_TempDetails();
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
    protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.CommandName == "Delete")
            {
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).Parent.Parent;
                HiddenField hdnProduct = (HiddenField)(row.FindControl("hdnProduct"));
                HiddenField hdnIECODE = (HiddenField)(row.FindControl("hdnIECODE"));
                HiddenField hdnBOE = (HiddenField)(row.FindControl("hdnBOE"));


                client.Open();
                client.DeleteTempProductForBulkApp(LicenseNo.ToString(), hdnProduct.Value, hdnIECODE.Value, hdnBOE.Value, Hdn_RefNo.Value);
                client.Close();
                Bind_TempDetails();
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
    protected void lnkGADelete_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkGADelete = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkGADelete.NamingContainer;
            HiddenField hdnProduct = (HiddenField)(row.FindControl("hdnProduct"));
            HiddenField hdnItemCode = (HiddenField)(row.FindControl("hdnItemCode"));


            client.Open();
            client.DeleteTempProductForGeneralApp(LicenseNo.ToString(), hdnProduct.Value, hdnItemCode.Value, Hdn_RefNo.Value);
            client.Delete_TempProductDocument(LicenseNo, Hdn_RefNo.Value, hdnItemCode.Value);

         //  client.Delete_Specimen_Copy(LicenseNo.ToString(), Hdn_RefNo.Value, "");

            client.Close();
            Bind_TempDetails();
            //lnkAddImprter.Visible = true;
            //tblAddBADetails.Visible = true;
            //trAddGADetails.Visible = false;

            trImpDetail.Visible = true;
            trBOEDetail.Visible = true;
            trBOEAttach.Visible = true;
            trEOAttach.Visible = true;
            trEUBAttach.Visible = true;
            rbtn_Regular.Checked = true;
            //trManDetails.Visible = true;
            //trPrdDetails.Visible = true;


            // ********  New Add date (03/02/106)

            txtInvoiceGA.Text = "";
            txtBBDate.Text = "";
            txtManfDate.Text = "";
            txtManufacturer.Text = "";
            txtExpDetails.Text = "";
            txt_ItemDBOE.Text = "";

            hlnk_SpecimenCopy.Visible = false;

            Flp_SpecimenCopy.Visible = true;
            RegularExpressionValidator12.Visible = true;
            Btn_AttachSpcCopy.Visible = true;
            Lnk_RemoveSpecimenCopy.Visible = false;



            Flp_IngredientDtls.Visible = true;
            RegularExpressionValidator13.Visible = true;
            hlnk_IngredientDtls.Visible = false;
            Btn_IngredientDtls.Visible = true;
            Lnk_RemoveIngredientDtls.Visible = false;




            LblErDcltrs.Visible = false;
            HylnkVw_EndDclrt.Visible = false;
            Flp_EndDclrt.Visible = true;
            RegularExpressionValidator14.Visible = false;
            btn_AttachEndDclr.Visible = true;
            Lnk_RmvEndDclrts.Visible = false;

            //  End nandan Rai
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
    protected void lnkBADelete_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkBADelete = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkBADelete.NamingContainer;
            HiddenField hdnProduct = (HiddenField)(row.FindControl("hdnProduct"));
            HiddenField hdnIECODE = (HiddenField)(row.FindControl("hdnIECODE"));
            HiddenField hdnBOE = (HiddenField)(row.FindControl("hdnBOE"));


            client.Open();
            client.DeleteTempProductForBulkApp(LicenseNo.ToString(), hdnProduct.Value, hdnIECODE.Value, hdnBOE.Value, Hdn_RefNo.Value);
            client.Close();
            Bind_TempDetails();
            if (gvProducts.Rows.Count > 0)
            {
                lnkAddImprter.Visible = true;
            }
            else
            {
                lnkAddImprter.Visible = false;
            }

            tblAddBADetails.Visible = true;
            trAddGADetails.Visible = false;
            rbtn_Bulk.Checked = true;
            trImpDetail.Visible = false;
            trBOEDetail.Visible = false;
            trBOEAttach.Visible = false;
            trEOAttach.Visible = false;
            trEUBAttach.Visible = false;

            tr3.Visible = false;
            tr4.Visible = false;

            trManDetails.Visible = true;
            trSDDetails.Visible = true;
            trUnitDtls.Visible = false;

            trTNFP.Visible = true;

            trPrdDetails.Visible = true;

            Delete_ImpExmBulk();
            Delete_AttachBOEBulk();
            Delete_AttachEndUsageBondBulk();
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
    protected void rdlBulk_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (rbtn_Bulk.Checked==true)
        //{
        //    lnkAddImprter.Visible = true;
        //    tblAddBADetails.Visible = true;
        //    trAddGADetails.Visible = false;

        //    trImpDetail.Visible = false;
        //    trBOEDetail.Visible = false;
        //    trBOEAttach.Visible = false;

        //    trManDetails.Visible = true;
        //    trPrdDetails.Visible = true;

        //    DeleteBillofEntry();
        //}
        //else if (rbtn_Regular.Checked==true)
        //{
        //    lnkAddImprter.Visible = false;
        //    tblAddBADetails.Visible = false;
        //    trAddGADetails.Visible = true;

        //    trImpDetail.Visible = true;
        //    trBOEDetail.Visible = true;
        //    trBOEAttach.Visible = true;

        //    trManDetails.Visible = false;
        //    trPrdDetails.Visible = false;


        //    lblCntHeader.Text = "Container IDs";
        //    //GVProductGA.HeaderRow.Cells[5].Text = "Container IDs";
        //}
        //else if (rbtn_Partial.Checked==true)
        //{
        //    lnkAddImprter.Visible = false;
        //    tblAddBADetails.Visible = false;
        //    trAddGADetails.Visible = true;

        //    trImpDetail.Visible = true;
        //    trBOEDetail.Visible = true;
        //    trBOEAttach.Visible = true;

        //    trManDetails.Visible = false;
        //    trPrdDetails.Visible = false;


        //    lblCntHeader.Text = "Container Details";
        //    //GVProductGA.HeaderRow.Cells[5].Text = "Container Details";
        //}
    }
    void DeleteBillofEntry()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_BOE_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            hypDoc.Visible = false;
            inpFileBOEGA.Visible = true;
            //RequiredFieldValidator11.Visible = true;
            btnAttachBOEGA.Visible = true;
            lnk_DeleteFile.Visible = false;
            client.Close();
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
    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry();
    }
    void DeleteExaminationOrder()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_EO_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            hypDocEO.Visible = false;
            inpFileEOGA.Visible = true;
            //RequiredFieldValidator16.Visible = true;
            btnAttachEOGA.Visible = true;
            lnk_DeleteEOFile.Visible = false;
            client.Close();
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
    protected void lnk_DeleteEOFile_Click(object sender, EventArgs e)
    {
        DeleteExaminationOrder();
    }
    void DeleteEndUsageBond()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            client.Delete_EUB_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            hypDocEUB.Visible = false;
            inpFileEUBGA.Visible = true;
            RequiredFieldValidator25.Visible = true;
            btnAttachEUBGA.Visible = true;
            lnk_DeleteEUBFile.Visible = false;
            client.Close();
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
    protected void lnk_DeleteEUBFile_Click(object sender, EventArgs e)
    {
        DeleteEndUsageBond();
    }
    protected void lnkBOE_OnClick(object sender, EventArgs e)
    {

    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypBOE = (HyperLink)e.Row.FindControl("hypBOE");
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
            if (!string.IsNullOrEmpty(hdnBOE.Value))
            {
                hypBOE.Visible = true;
            }
            else
            {
                hypBOE.Text = "N/A";
            }

           

            //hdnBOE

            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
            //End

            hypBOE.NavigateUrl = myDocURL;
            //hypBOE.Attributes.Add("href", "javascript:void(0);");
            //hypBOE.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
            e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 03.11.2014
        }
    }
    protected void txtIECODEGA_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            txtNameThreeGA.Text = client.BindImporterNameByIECODE(txtIECODEGA.Text);
            //******Added By Jitendra as on 27.11.2014*******************//
            if (ExporterAlreadyAdded())
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Importer Already Added.')", true);

                txtIECODE.Text = string.Empty;
                txtIECODE.Focus();

            }

            //***************************************************************//
            client.Close();
            Check_Radio();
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
    protected void txtIECODE_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            Check_Radio();
            client.Open();
            txtNameThree.Text = client.BindImporterNameByIECODE(txtIECODE.Text);
            client.Close();
            //******Added By Jitendra as on 27.11.2014*******************//
           // if (chkblkoil.Checked == true)
           // {
                //if (ExporterAlreadyAdded())
               // {
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Importer Already Added.')", true);

                   // txtIECODE.Text = string.Empty;
                   // txtIECODE.Focus();

               // }
           // }
            //***************************************************************//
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
    protected void txtHSCODEGA_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Check_Radio();
            client.Open();
            string s = txtHSCODEGA.Text;
            if (s.Length > 8)
            {
                s = txtHSCODEGA.Text.Substring(0, 8);
            }

            txtItemDescGA.Text = client.BindItemDescByHSCODE(s);
            client.Close();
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
    protected void txtHSCODE_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            Check_Radio();
            string HSDesc;

            client.Open();
            string s = txtHSCODE.Text;
            if (s.Length > 8)
            {
                s = txtHSCODE.Text.Substring(0, 8);
            }

            HSDesc = client.BindItemDescByHSCODE(s);
            if (HSDesc != "" && HSDesc != null)
            {
                txtitmDesc.Text = HSDesc;
            }
            else
            {
                MP_HSCode_Confirmation.Show();
            }
            client.Close();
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
    void AutoComplete()
    {
        //CHAClient client = new CHAClient();
        //client.Open();
        //DataSet ds = client.AutoComplete();
        //txtIECODEGA.DataSource = ds;
        //txtIECODEGA.DataTextField = "IECODE";
        //txtIECODEGA.DataValueField = "IECODE";
        //txtIECODEGA.DataBind();
        //client.Close();

    }
    protected void rbtn_Regular_CheckedChanged(object sender, EventArgs e)
    {
        lnkAddImprter.Visible = false;
        tblAddBADetails.Visible = false;
        trAddGADetails.Visible = true;
        //trFileMsg.Visible = true;
        trImpDetail.Visible = true;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        trEUBAttach.Visible = true;
        trManDetails.Visible = false;
        trSDDetails.Visible = false;
        trUnitDtls.Visible = false;

        tr3.Visible = false;
        tr4.Visible = false;
        trTNFP.Visible = false;
        triskachabi.Visible = true;
        ddlIsKacha.ClearSelection();
        trPrdDetails.Visible = false;
        TrBulkOil.Visible = false;

        drp_CFSMain.Enabled = true;
        drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSLocation.Enabled = true;
        drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSGA.Enabled = true;
        drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;

        lblCntHeader.Text = "Container IDs";
        lblImpType.Text = "Regular or Containerized (FCL) Import";
        Session["Import_Type"] = "Regular or Containerized (FCL) Import";
        RemoveIndiaCountry();
    }
    protected void rbtn_ReImp_CheckedChanged(object sender, EventArgs e)
    {
        lnkAddImprter.Visible = false;
        tblAddBADetails.Visible = false;
        trAddGADetails.Visible = true;
        //trFileMsg.Visible = true;
        trImpDetail.Visible = true;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        trEUBAttach.Visible = true;
        trManDetails.Visible = false;
        trSDDetails.Visible = false;
        trUnitDtls.Visible = false;
        tr3.Visible = false;

        tr4.Visible = false;
        trTNFP.Visible = false;
        TrBulkOil.Visible = false;
        trPrdDetails.Visible = false;
        
        drp_CFSMain.Enabled = true;
        drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSLocation.Enabled = true;
        drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSGA.Enabled = true;
        drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;

        lblCntHeader.Text = "Container IDs";
        lblImpType.Text = "Re-Import";
        Session["Import_Type"] = "Re-Import";
        RemoveIndiaCountry();
    }
    protected void rbtn_Bulk_CheckedChanged(object sender, EventArgs e)
    {
        if (gvProducts.Rows.Count > 0)
        {
            lnkAddImprter.Visible = true;
        }
        else
        {
            lnkAddImprter.Visible = false;
        }

        tblAddBADetails.Visible = true;
        trAddGADetails.Visible = false;
        //trFileMsg.Visible = false;
        trImpDetail.Visible = false;
        trBOEDetail.Visible = false;
        trBOEAttach.Visible = false;
        trEOAttach.Visible = false;
        trEUBAttach.Visible = false;
        trManDetails.Visible = true;
        trSDDetails.Visible = true;
        trUnitDtls.Visible = true;
        tr3.Visible = true;
        tr4.Visible = true;
        trTNFP.Visible = true;
        TrBulkOil.Visible = true;
        chkblkoil.Checked = false;
        trPrdDetails.Visible = true;

        DeleteBillofEntry();

        drp_CFSMain.Enabled = true;
        drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSLocation.Enabled = true;
        drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSGA.Enabled = true;
        drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;

        lblImpType.Text = "Bulk Import";
        Session["Import_Type"] = "Bulk Import";
        RemoveIndiaCountry();
    }
    protected void rbtn_Partial_CheckedChanged(object sender, EventArgs e)
    {
        lnkAddImprter.Visible = false;
        tblAddBADetails.Visible = false;
        trAddGADetails.Visible = true;
        //trFileMsg.Visible = true;
        trImpDetail.Visible = true;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        trEUBAttach.Visible = true;
        trManDetails.Visible = false;
        trSDDetails.Visible = false;
        trUnitDtls.Visible = false;
        tr3.Visible = false;
        tr4.Visible = false;
        trTNFP.Visible = false;
        TrBulkOil.Visible = false;
        trPrdDetails.Visible = false;

        drp_CFSMain.Enabled = true;
        drp_CFSMain.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSLocation.Enabled = true;
        drpCFSLocation.Items.FindByText("CFS Not Required").Enabled = false;

        drpCFSGA.Enabled = true;
        drpCFSGA.Items.FindByText("CFS Not Required").Enabled = false;

        lblCntHeader.Text = "Container Details";
        lblImpType.Text = "Partial or LCL Import";
        Session["Import_Type"] = "Partial or LCL Import";
        RemoveIndiaCountry();
    }
    protected void GVCHARepresentative_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string CHA_Auth_Person = e.CommandArgument.ToString();
            if (e.CommandName == "DeleteRow")
            {

                client.Open();
                int i = client.DeleteCHARepresentative(CHA_Auth_Person, LicenseNo.ToString(), Hdn_RefNo.Value);
                client.Close();
                BindCHARepresentative();
                lblAppMsg.Visible = false;
                Div2.Visible = false;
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
    protected void GVCHARepresentative_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btnDelete = (LinkButton)e.Row.FindControl("lnkDelete");
            Label lblName = (Label)e.Row.FindControl("lblName");
            HyperLink hypView = (HyperLink)e.Row.FindControl("hypView");
            HiddenField idProof = (HiddenField)e.Row.FindControl("idProof");
            if (lblName.Text.Length == 0)
            {
                e.Row.Visible = false;
            }


            //By Vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"] + idProof.Value;
            //string myDocURL = "../writereaddata/" + idProof.Value;


            hypView.NavigateUrl = myDocURL;
            //hypView.Attributes.Add("href", "javascript:void(0);");
            //hypView.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
        }
    }
    protected void btnCHARepAdd_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            TextBox txtRepName = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepName");
            TextBox txtRepDesignation = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepDesignation");
            TextBox txtRepAddress = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepAddress");
            TextBox txtRepMobile = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepMobile");
            //FileUpload fuPhotoIDProof = (FileUpload)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");

            HtmlInputFile fuPhotoIDProof = (HtmlInputFile)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");


            if ((fuPhotoIDProof.PostedFile.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                //string fileName = "UserImage/CHA_REP" + doc_ID + Path.GetFileName(fuPhotoIDProof.PostedFile.FileName);
                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "CHA_REP" + doc_ID + Path.GetFileName(fuPhotoIDProof.PostedFile.FileName);
                string FilePath = "UserImage" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Html_Doc_Save(fuPhotoIDProof, fileName);
                //fuPhotoIDProof.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//

                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblCHARepresentative.Visible = true;
                        lblCHARepresentative.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_CHARepresentative(LicenseNo.ToString(), txtRepName.Text, txtRepAddress.Text.Replace("'", ""), txtRepMobile.Text, txtRepDesignation.Text, fileName, Hdn_RefNo.Value);
                    client.Close();
                    Check_Radio();
                    BindCHARepresentative();
                    lblAppMsg.Visible = false;
                    Div2.Visible = false;

                }
                //******************END**********************************************//

            }

            txtRepName.Focus();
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
    void BindCHARepresentative()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            DataTable dtAOPerson = new DataTable();


            client.Open();
            DataSet ds = client.BindCHARepresentative(LicenseNo.ToString(), Hdn_RefNo.Value);
            client.Close();
            if (ds.Tables[0].Rows.Count == 0)
            {
                DataColumn CHA_LicenceNo = new DataColumn("CHA_LicenceNo", typeof(string));
                dtAOPerson.Columns.Add(CHA_LicenceNo);
                DataColumn CHA_AuthID = new DataColumn("CHA_AuthID", typeof(string));
                dtAOPerson.Columns.Add(CHA_AuthID);
                DataColumn CHA_AuthPerson = new DataColumn("NM", typeof(string));
                dtAOPerson.Columns.Add(CHA_AuthPerson);
                DataColumn Designation = new DataColumn("DE", typeof(string));
                dtAOPerson.Columns.Add(Designation);
                DataColumn Email = new DataColumn("AD", typeof(string));
                dtAOPerson.Columns.Add(Email);
                DataColumn Mobile = new DataColumn("MB", typeof(string));
                dtAOPerson.Columns.Add(Mobile);
                DataColumn City = new DataColumn("ID", typeof(string));
                dtAOPerson.Columns.Add(City);
                dtAOPerson.Rows.Add("", "", "", "", "", "", "");
                GVCHARepresentative.DataSource = dtAOPerson;
                GVCHARepresentative.DataBind();
                Check_Radio();
            }
            else
            {
                GVCHARepresentative.DataSource = ds;
                GVCHARepresentative.DataBind();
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
    protected void txtRepName_TextChanged(object sender, EventArgs e)
    {
        //CHAClient client = new CHAClient();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //CommonFunctions CF = new CommonFunctions();
        //try
        //{
        //    TextBox txtRepNam = (TextBox)sender;


        //    client.Open();
        //    DataSet ds = client.BindReprsentative(txtRepNam.Text, LicenseNo.ToString());
        //    TextBox txtRepDesignation = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepDesignation");
        //    TextBox txtRepAddress = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepAddress");
        //    TextBox txtRepMobile = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepMobile");

        //    HtmlInputFile fuPhotoIDProof = (HtmlInputFile)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");

        //    if (ds.Tables[0].Rows.Count > 0)
        //    {

        //        client.insert_CHARepresentative(LicenseNo.ToString(), txtRepNam.Text, ds.Tables[0].Rows[0]["Address"].ToString(), ds.Tables[0].Rows[0]["ContactNos"].ToString(), ds.Tables[0].Rows[0]["Designation"].ToString(), ds.Tables[0].Rows[0]["RepIDProof"].ToString());


        //        BindCHARepresentative();

        //        fuPhotoIDProof.Visible = true;
        //        txtRepDesignation.Text = "";
        //        txtRepAddress.Text = "";
        //        txtRepMobile.Text = "";
        //    }
        //    else
        //    {
        //        fuPhotoIDProof.Visible = true;
        //        txtRepDesignation.Text = "";
        //        txtRepAddress.Text = "";
        //        txtRepMobile.Text = "";
        //    }
        //    client.Close();
        //}
        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    LGN.Open();
        //    int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
        //    LGN.Close();

        //}

        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref client);
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //}


    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MP_HSCode_Confirmation.Hide();
        // cerated  by nandan rai created by nandan rai(21/08/2015)
        txtHSCODEGA.Text = string.Empty;
        txtItemDescGA.Text = string.Empty;
        txtHSCODE.Text = string.Empty;
        txtitmDesc.Text = string.Empty;
        // end nandan rai
    }
    protected void BtnGo_Click(object sender, EventArgs e)
    {
        Check_Radio();

        if (rbtn_Regular.Checked == true)
        {
            Session["HSCodeTempApp"] = txtHSCODEGA.Text;
            Session["HSCodeTempDesc"] = txt_ItemDBOE.Text;
        }
        else if (rbtn_Bulk.Checked == true)
        {
            Session["HSCodeTempApp"] = txtHSCODE.Text;
            Session["HSCodeTempDesc"] = txtitmDesc.Text;
        }
        else if (rbtn_Partial.Checked == true)
        {
            Session["HSCodeTempApp"] = txtHSCODEGA.Text;
            Session["HSCodeTempDesc"] = txt_ItemDBOE.Text;
        }

        else if (rbtn_ReImp.Checked == true)
        {
            Session["HSCodeTempApp"] = txtHSCODEGA.Text;
            Session["HSCodeTempDesc"] = txt_ItemDBOE.Text;
        }

        try
        {
            Response.Redirect("HSCode_Approval.aspx");
        }
        catch (Exception)
        {

        }
    }
    public void Check_Radio()
    {

        if (rbtn_Bulk.Checked == true)
        {
            triskachabi.Visible = false;
            lblImpType.Text = "Bulk Import";
            Session["Import_Type"] = "Bulk Import";
        }
        else if (rbtn_Partial.Checked == true)
        {
            triskachabi.Visible = false;
            lblImpType.Text = "Partial or LCL Import";
            Session["Import_Type"] = "Partial or LCL Import";
        }
        else if (rbtn_Regular.Checked == true)
        {
            triskachabi.Visible = true;
            lblImpType.Text = "Regular or Containerized (FCL) Import";
            Session["Import_Type"] = "Regular or Containerized (FCL) Import";
        }
        else if (rbtn_ReImp.Checked == true)
        {
            triskachabi.Visible = false;
            lblImpType.Text = "Re-Import";
            Session["Import_Type"] = "Re-Import";
        }

        if (Session["Import_Type"] != null)
        {
            if (Session["Import_Type"].ToString() == "Bulk Import")
            {
                triskachabi.Visible = false;
                rbtn_Bulk.Checked = true;
            }
            else if (Session["Import_Type"].ToString() == "Partial or LCL Import")
            {
                triskachabi.Visible = false;
                rbtn_Partial.Checked = true;
            }
            else if (Session["Import_Type"].ToString() == "Regular or Containerized (FCL) Import")
            {
                triskachabi.Visible = true;
                rbtn_Regular.Checked = true;
            }
            else if (Session["Import_Type"].ToString() == "Re-Import")
            {
                triskachabi.Visible = false;
                rbtn_ReImp.Checked = true;
            }
        }
    }
    protected void Btn_SaveDraft_Click(object sender, EventArgs e)
    {
        if (Btn_SaveDraft.Text == "Save as Draft")
        {
            if (ValidateFormDetails() == false)
            {
                lblAppMsg.Text = sErrMsg;
                Div2.Visible = true;
                SC_DIV.Visible = false;
                lblAppMsg.Visible = true;
            }
            else
            {
                //************ Modify By Jitendra as on  30/05/2014---
                if (CheckBOE(txtBOEGA.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text) == true)
                {
                    Div2.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry Num. Exist Please Try Another One.";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                }
                else if (CheckCustomBOE() == true)
                {
                    Div2.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
                    //txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else
                {
                    Div2.Visible = false;
                    lblAppMsg.Visible = false;
                    SaveApplication();

                    Div2.Visible = false;
                    SC_DIV.Visible = true;

                    reqRejLetter.Visible = false;
                    ValidationSummary1.Visible = false;
                }
            }
        }
        else if (Btn_SaveDraft.Text == "Go Home")
        {
            if (Session["USERTYPE"].ToString() == "CHA")
            {
                Response.Redirect("ChaHome.aspx");
            }
            else
            {
                Response.Redirect("../Importer/Imp_Home.aspx");

            }
        }

    }
    void SaveApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            string TransitCountry = "";

            if (lst_TransitCountry.SelectedIndex == 0)
            {
                TransitCountry = "NA";
            }
            else
            {
                //TransitCountry = lst_TransitCountry.SelectedItem.Text.Replace("'", "''");
                foreach (ListItem Item in lst_TransitCountry.Items)
                {
                    if (Item.Selected == true)
                    {
                        TransitCountry = TransitCountry + Item.Text + ", ";
                    }
                }
            }

            int len = TransitCountry.Length;
            if (len > 3)
            {
                TransitCountry = TransitCountry.Substring(0, len - 2);
            }

            CompositeDataTypes objProp = new CompositeDataTypes();
            objProp.CHA_LicenceNo = LicenseNo;
            objProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objProp.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");//Added by Asad(28072014) for Shelf life calculation
            objProp.Description = txtConsDesc.Text.Replace("'", "''");
            objProp.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");

            objProp.TransitCountry = TransitCountry.Replace("'", "''");
            objProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");
            objProp.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");

            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objProp.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objProp.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }

            objProp.TotalQuantity = txtTotQty.Text.Replace("'", "''");
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedItem.Text.Replace("'", "''");
            Check_Radio();
            if (rbtn_Bulk.Checked == true)
            {
                objProp.AppType = "B";
                objProp.ManufacturerDetails = txtManDetails.Text.Replace("'", "''");
                objProp.HSCode = txtHSCODE.Text.Replace("'", "''");
                objProp.ItemDesc = txtitmDesc.Text.Replace("'", "''");
                objProp.StorageCondition = DDL_StorageCondition.SelectedValue.ToString();
                objProp.PkgngType = txt_TFPkg.Text.Replace("'", "''");
                objProp.PkgsNo = txt_NFPkgs.Text.Replace("'", "''");
                objProp.COPM = DDL_COPM.SelectedValue;
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDateBA.Text.Replace("'", "''");
                objProp.BBDate = txtBBDateBA.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_Regular.Checked == true)
            {
                objProp.AppType = "G";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_Partial.Checked == true)
            {
                objProp.AppType = "P";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------
            }
            else if (rbtn_ReImp.Checked == true)
            {
                objProp.AppType = "R";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");


                objProp.ReImpPurpose = drpReImpPurpose.SelectedItem.Text;

                objProp.ReImpReason = txtReImportRsn.Text;
                //---------Added by Asad(28072014) for Shelf life calculation

                objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
                objProp.BBDate = txtBBDate.Text.Replace("'", "''");
                //--------------------------------------------------------------

            }
            //objProp.PrefferedDateForSampling = txtPrefferedDate.Text;
            //objProp.PrefferedTimeForSampling = drpTimegap.SelectedValue;

            //by vaseem on 0101-2014 for kacha
            objProp.IsKachaBOE = ddlIsKacha.SelectedValue;
            //End

            objProp.ConRefNo = Hdn_RefNo.Value;
            
            objProp.Expected_Date_Arrival = TxtExpectedDate.Text.Replace("'", "''");
            objProp.PADR = "Y";

            string AppID = client.insert_TempApplication(objProp);
            client.Close();
            Btn_SaveDraft.Text = "Go Home";
            btnSubmitApplication.Visible = false;
            Btn_Cncl.Visible = false;
            SC_DIV.Visible = true;
            lbl_Success.Text = "Application Saved Successfully with the reference no. " + Hdn_RefNo.Value;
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

    void GetRefNo()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
              DateTime dt = new DateTime();
            dt = DateTime.Now;
        try
        {
            if (Session["RID"] == null || Session["RID"].ToString() == "")
            {
                client.Open();
                ds = client.Get_RefNo(LicenseNo);
                client.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][0])))
                    {
                        string[] refno = new string[ds.Tables[0].Rows.Count];
                        int b = 0;

                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            refno[b] = row[0].ToString();
                            b++;
                        }
                        Array.Sort(refno);
                        Array.Reverse(refno);
                        string RN = refno[0].ToString();
                        RN = (int.Parse(RN.Substring(3,2)) + 1).ToString();
                        string initial = "";
                        for (int i = 2; i > RN.Length; i--)
                        {
                            initial += "0";
                        }
                        Hdn_RefNo.Value = "CON" + initial + RN + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();

                    }
                    else
                    {
                        Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2")+dt.Millisecond.ToString();
                    }
                }
                else
                {
                    Hdn_RefNo.Value = "CON01"+ dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2")+dt.Millisecond.ToString();
                }
            }
            else
            {
                Hdn_RefNo.Value = Session["RID"].ToString();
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
    protected void btnAttachImpExm_Click(object sender, EventArgs e)
    {
        //Importer Examination Order
        //lblInpFileBOE.Visible = false;
        lblInpFileEO.Visible = false;
        lblInpFileEUB.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            int inpFileSzEO = inpFileEO.PostedFile.ContentLength;
            if ((inpFileEO.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                lblInpFileEO.Visible = true;
                lblInpFileEO.Text = "Select File to Attach";
                return;
            }
            else if (inpFileSzEO > 3145728)
            {
                lblInpFileEO.Visible = true;
                lblInpFileEO.Text = "File size exceeds  3 MB";
                return;

            }
            else if (txtIECODE.Text == "")
            {
                lblInpFileEO.Visible = true;
                lblInpFileEO.Text = "Please Enter valid Importer IECODE";
                return;
            }
            else
            {
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileEO.PostedFile.FileName));
                // string fileName = "AppDocs/ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEO, fileName);
                //inpFileEO.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        lblInpFileEO.Visible = true;
                        lblInpFileEO.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("1", "Examination Order", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, txtIECODE.Text,"Y");
                    client.Close();

                    //By vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;


                    hyrlinkAttachImpExm.Visible = true;
                    hyrlinkAttachImpExm.NavigateUrl = myDocURL;
                    bind_Documents();
                    inpFileEO.Visible = false;
                    rfvinpFileEO.Visible = false;
                    btnAttachImpExm.Visible = false;
                    lnkbtnAttachImpExm.Visible = true;
                    Check_Radio();

                }


                //******************END**********************************************//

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
    //protected void btnAttachBOE_Click(object sender, EventArgs e)
    //{
    //    ////lblInpFileBOE.Visible = false;
    //    lblInpFileEO.Visible = false;
    //    lblInpFileEUB.Visible = false;
    //    //Attach BOE in Importer Details
    //    CHAClient client = new CHAClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    FileUploadValidation FUVal = new FileUploadValidation();
    //    try
    //    {
    //        //Finds the controls in the gridview row.
    //        int inpFileSzBOE = inpFileBOE.PostedFile.ContentLength;
    //        if ((inpFileBOE.FileName == ""))
    //        {
    //            lblInpFileBOE.Visible = true;
    //            lblInpFileBOE.Text = "Select File to Attach";
    //            return;
    //            //lblMessage.Text = "Error - a file name must be specified.";
    //        }
    //        else if (inpFileSzBOE > 3145728)
    //        {
    //            lblInpFileBOE.Visible = true;
    //            lblInpFileBOE.Text = "File size exceeds  3 MB";
    //            return;

    //        }
    //        else if (txtIECODE.Text == "")
    //        {
    //            lblInpFileEO.Visible = true;
    //            lblInpFileEO.Text = "Please Enter valid Importer IECODE";
    //            return;
    //        }
    //        else
    //        {

    //            client.Open();
    //            string doc_ID = client.Get_DocumentID();
    //            client.Close();
    //            //string path = Server.MapPath("../writereaddata");
    //            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
    //            string ext = Path.GetExtension(Path.GetFileName(inpFileBOE.PostedFile.FileName));
    //            // string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

    //            //**************By jitendra as  on 19-01-2015************************//

    //            string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
    //            string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
    //            string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
    //            string FilePath1 = path + FilePath;
    //            fileName = FilePath + "/" + fileName;
    //            if (!Directory.Exists(FilePath1))
    //            {
    //                Directory.CreateDirectory(FilePath1);
    //            }

    //            //By vaseem on 23-12-2013
    //            clsFileUpload.CHA_Doc_Save(inpFileBOE, fileName);
    //            //inpFileBOE.PostedFile.SaveAs(path + "\\" + fileName);

    //            //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
    //            //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
    //            string FilePath2 = path + "\\" + fileName;
    //            Session["Path1"] = FilePath2.ToString();
    //            if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
    //            {
    //                string PathF1 = Session["Path1"].ToString();

    //                if (File.Exists(PathF1))
    //                {
    //                    File.Delete(PathF1);
    //                    lblInpFileBOE.Visible = true;
    //                    lblInpFileBOE.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
    //                }

    //            }
    //            else
    //            {
    //                client = new CHAClient();
    //                client.Open();
    //                client.insert_BOE_DocumentDetails("0", "Bill of Entry", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, txtIECODE.Text);

    //                client.Close();

    //                //By vaseem on 23-12-2013
    //                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
    //                //string myDocURL = "../writereaddata/" + fileName;

    //                hyrlinkAttachBOE.Visible = true;
    //                hyrlinkAttachBOE.NavigateUrl = myDocURL;
    //                bind_Documents();
    //                inpFileBOE.Visible = false;
    //                // rfvinpFileBOE.Visible = false;
    //                btnAttachBOE.Visible = false;
    //                lnkbtnAttachBOE.Visible = true;
    //                Check_Radio();

    //            }
    //            //******************END**********************************************//

    //        }
    //    }
    //    catch (Exception Ex)
    //    {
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
    protected void btnAttachEndUsageBond_Click(object sender, EventArgs e)
    {
        //Attach End Usage Bond
        //lblInpFileBOE.Visible = false;
        lblInpFileEO.Visible = false;
        lblInpFileEUB.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            int inpFileSzEUB = inpFileEUB.PostedFile.ContentLength;
            if ((inpFileEUB.FileName == ""))
            {
                lblInpFileEUB.Visible = true;
                lblInpFileEUB.Text = "Select File to Attach";
                return;
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else if (inpFileSzEUB > 3145728)
            {
                lblInpFileEUB.Visible = true;
                lblInpFileEUB.Text = "File size exceeds  3 MB";
                return;

            }
            //else if (txtIECODE.Text == "")
            //{
            //    lblInpFileEO.Visible = true;
            //    lblInpFileEO.Text = "Please Enter valid Importer IECODE";
            //    return;
            //}
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileEUB.PostedFile.FileName));
                //string fileName = "AppDocs/EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 14-01-2015************************//

                string fileName = "EndUsage_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEUB, fileName);
                //inpFileEUB.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 08.09.2014***********************//
              //  string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblInpFileEUB.Visible = false;
                        lblInpFileEUB.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("8", "End Usage Declaration", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, txtIECODE.Text,"Y");
                    client.Close();

                    //By vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;

                    hyrlinkAttachEndUsageBond.Visible = true;
                    hyrlinkAttachEndUsageBond.NavigateUrl = myDocURL;
                    bind_Documents();
                    inpFileEUB.Visible = false;
                    rfvinpFileEUB.Visible = false;
                    btnAttachEndUsageBond.Visible = false;
                    lnkbtnAttachEndUsageBond.Visible = true;
                    Check_Radio();

                }
                //******************END**********************************************//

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
    protected void lnk_AttachImpExm_Click(object sender, EventArgs e)
    {
        //Remove Examination Order
        Delete_ImpExmBulk();

    }
    protected void lnk_lnkbtnAttachBOE_Click(object sender, EventArgs e)
    {
        //Remove BOE
        Delete_AttachBOEBulk();

    }
    protected void lnk_lnkbtnAttachEndUsageBond_Click(object sender, EventArgs e)
    {
        //Remove End Usage Bond
        Delete_AttachEndUsageBondBulk();

    }
    void Delete_ImpExmBulk()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_EO_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            client.Close();

            hyrlinkAttachImpExm.Visible = false;
            bind_Documents();
            inpFileEO.Visible = true;
            rfvinpFileEO.Visible = true;
            btnAttachImpExm.Visible = true;
            lnkbtnAttachImpExm.Visible = false;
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
    void Delete_AttachBOEBulk()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_BOE_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            client.Close();

            //hyrlinkAttachBOE.Visible = false;
            bind_Documents();
            //inpFileBOE.Visible = true;
            //rfvinpFileBOE.Visible = true;
            //btnAttachBOE.Visible = true;
            //lnkbtnAttachBOE.Visible = false;
            Check_Radio();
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
    void Delete_AttachEndUsageBondBulk()
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_EUB_TempDocumentDetails(LicenseNo.ToString(), Hdn_RefNo.Value);
            client.Close();

            hyrlinkAttachEndUsageBond.Visible = false;
            bind_Documents();
            inpFileEUB.Visible = true;
            rfvinpFileEUB.Visible = true;
            btnAttachEndUsageBond.Visible = true;
            lnkbtnAttachEndUsageBond.Visible = false;
            Check_Radio();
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
    protected void drp_CFSMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpCFSLocation.SelectedIndex = drp_CFSMain.SelectedIndex;
        drpCFSGA.SelectedIndex = drp_CFSMain.SelectedIndex;
    }
    protected void btnAttachRejLtr_Click(object sender, EventArgs e)
    {
        //lblErrBOEAttGA.Visible = false;
        //lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((fileRejLetter.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                lblRejLtrMsg.Visible = true;
                lblRejLtrMsg.Text = "Select File to Attach";
                return;
            }
            else
            {
                int fileSzEOG = fileRejLetter.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    lblRejLtrMsg.Visible = true;
                    lblRejLtrMsg.Text = "File size exceeds  3 MB";
                    return;

                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(fileRejLetter.PostedFile.FileName));
                //string fileName = "AppDocs/REJ_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "REJ_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(fileRejLetter, fileName);
                //fileRejLetter.PostedFile.SaveAs(path + "\\" + fileName);


                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        lblRejLtrMsg.Visible = true;
                        lblRejLtrMsg.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {

                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("24", "Rejection Letter", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value, "","Y");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;

                    hypRejLetter.Visible = true;
                    hypRejLetter.NavigateUrl = myDocURL;
                    fileRejLetter.Visible = false;
                    btnAttachRejLtr.Visible = false;
                    linkDelRejLtr.Visible = true;
                    lblRejLtrMsg.Visible = true;
                    RegularExpressionValidator9.Visible = false;
                    reqRejLetter.Visible = false;
                    lblRejLtrMsg.Visible = false;
                    reqRejLetter.Visible = false;
                    Check_Radio();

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
    protected void linkDelRejLtr_Click(object sender, EventArgs e)
    {
        Check_Radio();
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "1";
            myProp.CreatedBy = LicenseNo.ToString();
            myProp.ConRefNo = Hdn_RefNo.Value;
            myProp.DocId = "24";
            client.Open();
            int rtnVal = client.DeletTempDocDetails(myProp);
            client.Close();
            if (rtnVal == 1)
            {
                hypRejLetter.Visible = false;
                fileRejLetter.Visible = true;
                btnAttachRejLtr.Visible = true;
                linkDelRejLtr.Visible = false;
                //RequiredFieldValidator25.Visible = true;
                //reqRejLetter.Visible = true;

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

    /// <summary>
    /// BY vaseem on 24-12-2013
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btn_AttachCertification_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            if ((flp_certification.FileName == ""))
            {
                Div1.Visible = true;
                lblprderror.Text = "Select File to Attach";
                return;
            }
            else
            {
                int fileSzEOG = flp_certification.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    Div1.Visible = true;
                    lblprderror.Text = "File size exceeds  3 MB";
                    return;
                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(flp_certification.PostedFile.FileName));
                //string fileName = "AppDocs/CER_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "CER_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*******************End**********************************************//
                clsFileUpload.CHA_Doc_Save(flp_certification, fileName);
                Session["Prd_DocFileName"] = fileName;
                Session["Prd_DocId"] = doc_ID;

                //************ADDED BY JITENDRA AS ON 17.06.2015************************************//

                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    Session["Prd_DocFileName"] = null;
                    if (File.Exists(PathF1))
                    {
                        Session["Prd_DocFileName"] = null;
                        File.Delete(PathF1);
                        lblCertificate.Visible = true;
                        lblCertificate.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    hlnk_viewcertification.NavigateUrl = myDocURL;
                    hlnk_viewcertification.Visible = true;
                    lnk_removecertification.Visible = true;
                    btn_AttachCertification.Visible = false;
                    flp_certification.Visible = false;
                    Div1.Visible = false;
                }
                //***************END******************************************************//
  

            }
        }
        catch (Exception exc)
        {

        }
    }
    /// <summary>
    /// By vaseem On 24-12-2013
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void lnk_removecertification_Click(object sender, EventArgs e)
    {
        try
        {
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Session["Prd_DocFileName"]);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);

            lnk_removecertification.Visible = false;
            hlnk_viewcertification.Visible = false;

            flp_certification.Visible = true;
            btn_AttachCertification.Visible = true;

            Session["Prd_DocFileName"] = "";
        }
        catch (Exception ec)
        {

        }
    }
    /// <summary>
    /// BY vaseem on 24-12-2013
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void GVProductGA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink lnkDocview = (HyperLink)e.Row.FindControl("lnkPrdDocView");

            // Added By nandan Rai date (16/01/2016)
            HiddenField hdnaSpecimen = (HiddenField)e.Row.FindControl("hdnaSpecimen");
            HiddenField hdnaIngredientList = (HiddenField)e.Row.FindControl("hdnaIngredientList");
            HyperLink hlnk_Specimen = (HyperLink)e.Row.FindControl("hlnk_Specimen");
            HyperLink hlnk_IngredientList = (HyperLink)e.Row.FindControl("hlnk_IngredientList");

            HiddenField hdnEndDeclaration = (HiddenField)e.Row.FindControl("hdnEndDeclaration");
            HyperLink hlnk_EndDeclaration = (HyperLink)e.Row.FindControl("hlnk_EndDeclaration");

            if (hdnEndDeclaration != null && hdnEndDeclaration.Value != "")
            {
                hlnk_EndDeclaration.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnEndDeclaration.Value;
            }
            else
            {
                hlnk_EndDeclaration.Text = "N/A";
                hlnk_EndDeclaration.NavigateUrl = "";
            }
            if (hdnaSpecimen != null && hdnaSpecimen.Value != "")
            {
                hlnk_Specimen.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaSpecimen.Value;
            }
            else
            {
                hlnk_Specimen.Text = "N/A";
                hlnk_Specimen.NavigateUrl = "";
            }
            if (hdnaIngredientList != null && hdnaIngredientList.Value != "")
            {
                hlnk_IngredientList.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaIngredientList.Value;
            }
            else
            {
                hlnk_IngredientList.Text = "N/A";
                hlnk_IngredientList.NavigateUrl = "";
            }

            // End Nandan Rai 

            if (hdnFile != null && hdnFile.Value != "")
            {
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnFile.Value;
                lnkDocview.NavigateUrl = myDocURL;
            }
            else
            {
                lnkDocview.Text = "N/A";
            }
           e.Row.Cells[0].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 03.11.2014
            //***************** Added By Jitendra as on 16.10.2015*******************************//
            e.Row.Cells[1].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[2].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[4].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[5].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[12].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            //e.Row.Cells[13].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            //************************End*********************************************************//
        }
    }
    protected void ddlproperietyp_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlproperietyp.SelectedValue == "YES")
        {
            hlnk_viewcertification.Visible = false;
            lnk_removecertification.Visible = false;
            btn_AttachCertification.Visible = true;
            flp_certification.Visible = true;

            tr_certificationupload.Visible = true;
        }
        else
        {
            tr_certificationupload.Visible = false;

            hlnk_viewcertification.Visible = false;
            lnk_removecertification.Visible = false;
            btn_AttachCertification.Visible = false;
            flp_certification.Visible = false;

            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Session["Prd_DocFileName"]);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);
        }
    }
    /// <summary>
    /// Created By Vaseem On 12-12-2013
    /// </summary>
    /// <returns></returns>
   
    [WebMethod]
    public static bool CheckBOE(string strBOE, string POE, string IGMNO, string BOEDt)
    {
        CHAClient client = new CHAClient();
        client.Open();
        bool boolFlag = client.CheckDuplicateBOE(strBOE, POE, IGMNO, BOEDt);
        client.Close();
        return boolFlag;
    }

    //bool IsBulkOilvalidate()
    //{
    //    if (chkblkoil.Checked == false)
    //    {
    //        if (txtBOE.Text == "" && txtBOEDate.Text == "" && inpFileBOE.Visible == true)
    //        {
    //            return false;
    //        }

    //    }
    //    else
    //    {
    //        return true;
    //    }

    //}

    ///// <summary>
    ///// BY vaseem ahamad on 01-01-2014
    ///// </summary>
    ///// <param name="sender"></param>
    ///// <param name="e"></param>
    //protected void ddlIsKacha_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlIsKacha.SelectedValue == "Y")
    //    {
    //        trBOEDetail.Visible = false;
    //        trBOEAttach.Visible = false;
    //    }
    //    else
    //    {
    //        trBOEDetail.Visible = true;
    //        trBOEAttach.Visible = true;
    //    }
    //}


    //************ADDED BY JITENDRA AS ON 21.07.2014**************************//

    void CheckCHALicenceValidity(string License)
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.CheckCHALicenceValidity(License);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["AlertVisible"] = "N";
                if (Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) <= 0)
                {
                    Session["AlertVisible"] = "Y";
                    Response.Redirect("CHALicenseRenewal.aspx");

                }
            }
            else
            {
                Session["AlertVisible"] = "N";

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

    public bool ValidateManfDate()//For validating Manf. Date against IGM Date
    {
        if (rbtn_Bulk.Checked)
        {
            if (txtIGMDate.Text != "" && txtManfDateBA.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                DateTime IGMDate = DateTime.Parse(txtIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
                DateTime ManfDate = DateTime.Parse(txtManfDateBA.Text, format);
                // var ManfDateBA = document.getElementById("<%=txtManfDateBA.Client/ID %>").value;
                //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
                //alert(IGMDate + '/' + Ma

                if (IGMDate < ManfDate)
                {
                    // alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Manufacturing Date can not be greater than IGM/Arrival Date.')", true);
                    ///arguments.IsValid = false;
                    return false;
                }
                else
                {

                    //arguments.IsValid = true;
                    return true;
                }
            }
            else
            {
                return true;
            }
        }
        else
        {
            if (txtIGMDate.Text != "" && txtManfDate.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";

                DateTime IGMDate = DateTime.Parse(txtIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
                DateTime ManfDate = DateTime.Parse(txtManfDate.Text, format);
                // var ManfDateBA = document.getElementById("<%=txtManfDateBA.Client/ID %>").value;
                //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
                //alert(IGMDate + '/' + Ma

                if (IGMDate < ManfDate)
                {
                    // alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Manufacturing Date can not be greater than IGM/Arrival Date.')", true);
                    ///arguments.IsValid = false;
                    return false;
                }
                else
                {

                    //arguments.IsValid = true;
                    return true;
                }
            }
            else
            {
                return true;
            }
        }
    }

    //END
    protected void txtBOE_TextChanged(object sender, EventArgs e)
    {
        if (chkblkoil.Checked == false)
        {
            if (CheckDuplicateImpWithBOE())
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Importer Already Added with Same Bill Of Entry.')", true);
                txtIECODE.Text = string.Empty;
                txtBOE.Text = string.Empty;
                txtIECODE.Focus();

            }
        }

    }
    #region----Edit_Click event*******Added by Jitendra as on 02.01.2015*****
    protected void lnkPrdEdit_OnClick(object sender, EventArgs e)
    {
        //*****Added By Jitendra as on 09.01.2015******//
        ViewState["UpdateFlag"] = "Y";
        lnkAddGA.Text = "Update Product";
        EnableDisable_Control();
        //*******End**********************//
        LinkButton lnkBtn = (LinkButton)sender;
        HiddenField hdnItemCode = (HiddenField)lnkBtn.FindControl("hdnItemCode");
        HiddenField hdnHSCode = (HiddenField)lnkBtn.FindControl("hdnProduct");

        lblMessageGA.Text = "";
        lblMessageGA.Visible = false;

        Session["ItemCodePrd"] = hdnItemCode.Value;
        trAddGADetails.Visible = true;
        BindDetailsforTempProduct(Hdn_RefNo.Value, hdnItemCode.Value, hdnHSCode.Value);
        BindProductDesc();
    }
    #endregion
    #region----BindDetailsforTempProduct*******Added by Jitendra as on 02.01.2015*****
    void BindDetailsforTempProduct(string RefNo, string ItemCode, string Hscode)
    {
        //Function to get country list : Created By Saurabh.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        CompositeDataTypes myProp = new CompositeDataTypes();
        //myProp.ConsignmentID = CID;
        myProp.HSCode = Hscode;
        myProp.ItemCode = ItemCode;
        myProp.ConRefNo = RefNo;
        ViewState["ItemCodeGA"] = ItemCode;
        if (Session["USERTYPE"] == "CHA")
        {
            myProp.CreatedBy = Session["LicenseNo"].ToString();
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            myProp.CreatedBy = Session["IECODE"].ToString();
        }
        try
        {
            client.Open();
            ds = client.BindDetailsforTempProduct(myProp);
            client.Close();

            DDL_StorageConditionGA.DataSource = ds.Tables[0];
            DDL_StorageConditionGA.DataTextField = "StorageType";
            DDL_StorageConditionGA.DataValueField = "StorageCode";
            DDL_StorageConditionGA.DataBind();
            DDL_StorageConditionGA.Items.Insert(0, new ListItem("-Select-", "0"));

            drpUnitGA.DataSource = ds.Tables[1];
            drpUnitGA.DataTextField = "Unit";
            drpUnitGA.DataBind();
            drpUnitGA.Items.Insert(0, new ListItem("-Select-", "0"));


            drpCFSGA.DataSource = ds.Tables[2];
            drpCFSGA.DataTextField = "CFSName";
            drpCFSGA.DataValueField = "CFSId";
            drpCFSGA.DataBind();
            drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));



            DDL_COPMGA.DataSource = ds.Tables[3];
            DDL_COPMGA.DataTextField = "Country_Name";
            DDL_COPMGA.DataValueField = "Country_Code";
            DDL_COPMGA.DataBind();
            DDL_COPMGA.Items.Insert(0, new ListItem("-Select-", "0"));

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["HSCode"])))
                txtHSCODEGA.Text = ds.Tables[4].Rows[0]["HSCode"].ToString();
            else
                txtHSCODEGA.Text="";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ItemDesc"])))
                txt_ItemDBOE.Text = ds.Tables[4].Rows[0]["ItemDesc"].ToString();
            else
                txt_ItemDBOE.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["PkgsNmbr"])))
                txt_NFPkgsGA.Text = ds.Tables[4].Rows[0]["PkgsNmbr"].ToString();
            else
                txt_NFPkgsGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["PkgngType"])))
                txt_TFPkgGA.Text = ds.Tables[4].Rows[0]["PkgngType"].ToString();
            else
                txt_TFPkgGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ExpDetails"])))
                txtExpDetails.Text = ds.Tables[4].Rows[0]["ExpDetails"].ToString();
            else
                txtExpDetails.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManufacturerDetails"])))
                txtManufacturer.Text = ds.Tables[4].Rows[0]["ManufacturerDetails"].ToString();
            else
                txtManufacturer.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["Qty"])))
                txtQtyGA.Text = ds.Tables[4].Rows[0]["Qty"].ToString();
            else
                txtQtyGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["NoofContainer"])))
                txtNoofContGA.Text = ds.Tables[4].Rows[0]["NoofContainer"].ToString();
            else
                txtNoofContGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["InvoiceValue"])))
                txtInvoiceGA.Text = ds.Tables[4].Rows[0]["InvoiceValue"].ToString();
            else
                txtInvoiceGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManfDate"])))
                txtManfDate.Text = ds.Tables[4].Rows[0]["ManfDate"].ToString();
            else
                txtManfDate.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BBDate"])))
                txtBBDate.Text = ds.Tables[4].Rows[0]["BBDate"].ToString();
            else
                txtBBDate.Text = "";
            string unit = ds.Tables[4].Rows[0]["Unit"].ToString();
            if (unit == "LTR")
                unit = "Lts";
            if (unit == "KGS")
                unit = "Kgs";

            string unitLocVal = null;
            foreach (ListItem list in drpUnitGA.Items)
            {
                if (unit == list.Text)
                {
                    unitLocVal = list.Value;
                    break;
                }

            }

            //added by vaseem on 28-12-2013
            if (ds.Tables[5].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[5].Rows[0]["DocFile"])))
                {
                    Session["Prd_DocFileName"] = Convert.ToString(ds.Tables[5].Rows[0]["DocFile"]);

                    ddlproperietyp.SelectedIndex = 1;
                    tr_certificationupload.Visible = true;
                    flp_certification.Visible = false;
                    btn_AttachCertification.Visible = false;

                    hlnk_viewcertification.Visible = true;
                    hlnk_viewcertification.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["DocFile"]);
                    lnk_removecertification.Visible = true;
                }
 else
                {
                    ddlproperietyp.SelectedIndex = 0;
                    tr_certificationupload.Visible = false;
                  
                }



                string myDocURLlabel = Convert.ToString(ds.Tables[5].Rows[0]["Specimen_label"]);

                Div1.Visible = false;
                Hdn_SpecimenCopy.Value = myDocURLlabel;
                hlnk_SpecimenCopy.Visible = true;
                hlnk_SpecimenCopy.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["Specimen_label"]);

                Flp_SpecimenCopy.Visible = false;
                RegularExpressionValidator12.Visible = false;
                Btn_AttachSpcCopy.Visible = false;
                Lnk_RemoveSpecimenCopy.Visible = true;


                string myDocURLlist = Convert.ToString(ds.Tables[5].Rows[0]["Ingredients_list"]);
                HdnIngredientDtls.Value = myDocURLlist;
                Lbl_IngredientDtls.Visible = false;
                hlnk_IngredientDtls.Visible = true;
                hlnk_IngredientDtls.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["Ingredients_list"]);

                Flp_IngredientDtls.Visible = false;
                RegularExpressionValidator13.Visible = false;
                Btn_IngredientDtls.Visible = false;
                Lnk_RemoveIngredientDtls.Visible = true;



                string myDocURLDeclaration = Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"]);
                HdnEndDecl.Value = myDocURLDeclaration;// New add nandan rai
                LblErDcltrs.Visible = false;
                HylnkVw_EndDclrt.Visible = true;
                HylnkVw_EndDclrt.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"]);

                Flp_EndDclrt.Visible = false;
                RegularExpressionValidator14.Visible = false;
                btn_AttachEndDclr.Visible = false;
                Lnk_RmvEndDclrts.Visible = true;
              
            }
            else
            {
                
                ddlproperietyp.SelectedIndex = 0;
                tr_certificationupload.Visible = false;

                hlnk_viewcertification.Visible = false;
                //hlnk_viewcertification.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["DocFile"]);
                lnk_removecertification.Visible = false;
                hlnk_SpecimenCopy.Visible = false;
                Lnk_RemoveSpecimenCopy.Visible = false;
                hlnk_IngredientDtls.Visible = false;
                Lnk_RemoveIngredientDtls.Visible = false;
                HylnkVw_EndDclrt.Visible = false;
                Lnk_RmvEndDclrts.Visible = false;

                Flp_EndDclrt.Visible = true;
                Flp_IngredientDtls.Visible = true;
                Flp_SpecimenCopy.Visible = true;

                btn_AttachCertification.Visible = true;
                btn_AttachEndDclr.Visible = true;
                Btn_AttachSpcCopy.Visible = true;
                Btn_IngredientDtls.Visible = true;
            }
            //End
            drpUnitGA.SelectedValue = unitLocVal;
            string cfsLocation = ds.Tables[4].Rows[0]["CFSLocation"].ToString();
            string cfsLocVal = null;
            foreach (ListItem list in drpCFSGA.Items)
            {
                if (cfsLocation == list.Text)
                {
                    cfsLocVal = list.Value;
                    break;
                }

            }

            drpCFSGA.SelectedValue = cfsLocVal;
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["StorageCondition"])))
                DDL_StorageConditionGA.SelectedValue = ds.Tables[4].Rows[0]["StorageCondition"].ToString();
            else
                DDL_StorageConditionGA.SelectedIndex = 0;
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["CountryOPM"])))
                DDL_COPMGA.SelectedValue = ds.Tables[4].Rows[0]["CountryOPM"].ToString();
            else
                DDL_COPMGA.SelectedIndex = 0;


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
    #endregion
    void BindProductDesc()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        Check_Radio();
        client.Open();
        string s = txtHSCODEGA.Text;
        if (s.Length > 8)
        {
            s = txtHSCODEGA.Text.Substring(0, 8);
        }

        txtItemDescGA.Text = client.BindItemDescByHSCODE(s);
        client.Close();
    }
    #region----showControl*******Added By Jitendra as on 19.02.2015*****
    void ShowHideAddbtn()
    {

        if (!string.IsNullOrEmpty(Convert.ToString(ViewState["CustomFlag"])))
        {
            for (int i = 0; i < GVProductGA.Rows.Count; i++)
            {
                LinkButton lnkPrdAdd = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkPrdAdd");
                LinkButton lnkGADelete = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkGADelete");
                LinkButton lnkPrdEdit = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkPrdEdit");
                lnkPrdAdd.Visible = false;
                lnkGADelete.Visible = false;
                lnkPrdEdit.Visible = true;

            }


        }
        else
        {
            ViewState["CustomFlag"] = "";
            for (int i = 0; i < GVProductGA.Rows.Count; i++)
            {
                LinkButton lnkPrdAdd = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkPrdAdd");
                LinkButton lnkGADelete = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkGADelete");
                LinkButton lnkPrdEdit = (LinkButton)GVProductGA.Rows[i].Cells[0].FindControl("lnkPrdEdit");
                lnkPrdAdd.Visible = true;
                lnkGADelete.Visible = true;
                lnkPrdEdit.Visible = true;

            }
        }
    }
       void showControl()
    {
        //Added By Jitendra as on 09.01.2015
        ViewState["UpdateFlag"] = "N";
        lnkAddGA.Text = "Add Product";
        EnableDisable_Control();
        Check_Radio();
        trAddGADetails.Visible = true;
        txtHSCODEGA.Text = "";
        DDL_StorageConditionGA.SelectedIndex = 0;
        txt_ItemDBOE.Text = "";
        txtExpDetails.Text = "";
        txtQtyGA.Text = "";
        txtInvoiceGA.Text = "";
        txtNoofContGA.Text = "";
        txtItemDescGA.Text = "";
        txtManufacturer.Text = "";
        DDL_COPMGA.SelectedIndex = 0;
        drpCFSGA.SelectedIndex = 0;//drp_CFSMain.SelectedIndex;

        ddlproperietyp.SelectedIndex = 0;
        tr_certificationupload.Visible = false;
        Div1.Visible = false;
        //*****Added By jitendra as on 09.01.2014********//
        txt_NFPkgsGA.Text = "";
        txt_TFPkgGA.Text = "";
        txtManfDate.Text = "";
        txtBBDate.Text = "";
        //drpUnitGA.SelectedIndex = 0;
        txtHSCODEGA.Enabled = true;
        txt_ItemDBOE.Enabled = true;
        txtManufacturer.Enabled = true;
        txtNoofContGA.Enabled = true;
        txtInvoiceGA.Enabled = true;
       // drpUnitGA.Enabled = true;
        drpCFSGA.Enabled = true;
        //*****End***************************************//
    }

       void EnableDisable_Control()
       {
           if (!string.IsNullOrEmpty(Convert.ToString(ViewState["CustomFlag"])))
           {
               if (ViewState["CustomFlag"].ToString() == "Y")
               {
                   txtHSCODEGA.Enabled = false;
                   txt_ItemDBOE.Enabled = false;
                   // txtManufacturer.Enabled = false;
                   // txtQtyGA.Enabled = false;
                   txtNoofContGA.Enabled = false;
                   txtInvoiceGA.Enabled = false;
                   // drpUnitGA.Enabled = false;
                   drpCFSGA.Enabled = true;
                   txtIGMNo.Enabled = false;
                   drpdwn_PortofEntry.Enabled = false;
                   ddlSourceCountry.Enabled = false;
                   drp_CFSMain.Enabled = true;
                   txtIECODEGA.Enabled = false;
                   txtNameThreeGA.Enabled = false;
                   txtBOEGA.Enabled = false;
                   txtBOEDateGA.Enabled = false;
               }

           }
           else
           {
               txtHSCODEGA.Enabled = true;
               txt_ItemDBOE.Enabled = true;
               //txtManufacturer.Enabled = true;
               // txtQtyGA.Enabled = true;
               txtNoofContGA.Enabled = true;
               txtInvoiceGA.Enabled = true;
               //drpUnitGA.Enabled = true;
               drpCFSGA.Enabled = true;
               txtQtyGA.Enabled = true;
               txtIGMNo.Enabled = true;
               drpdwn_PortofEntry.Enabled = true;
               ddlSourceCountry.Enabled = true;
               drp_CFSMain.Enabled = true;
               txtIECODEGA.Enabled = true;
               txtNameThreeGA.Enabled = true;
               txtBOEGA.Enabled = true;
               txtBOEDateGA.Enabled = true;

           }
       }
    #endregion
   #region********Added By Jitendra as on 09.06.2015************ 
       public void RemoveIndiaCountry()
       {
           
           if (rbtn_ReImp.Checked == false)
               ddlSourceCountry.Items.Remove(ddlSourceCountry.Items.FindByText("INDIA"));
           else
               if (string.IsNullOrEmpty(Convert.ToString(ViewState["SCountry"])))
               BindSourceCountry();
       }
    #endregion
       protected void Btn_AttachSpcCopy_Click(object sender, EventArgs e)
       {
           
           CHAClient client = new CHAClient();
           CommonFunctions CF = new CommonFunctions();
           FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           FileUploadValidation FUVal = new FileUploadValidation();
           try
           {
               //Finds the controls in the gridview row.
               int inpFileSzEO = Flp_SpecimenCopy.PostedFile.ContentLength;
               if (inpFileSzEO <= 0)
               {
                   //lblMessage.Text = "Error - a file name must be specified.";
                   Lbl_SpecimenCopy.Visible = true;
                   Lbl_SpecimenCopy.Text = "Select File to Attach";
                   return;
               }
               else if (inpFileSzEO > 3145728)
               {
                   Lbl_SpecimenCopy.Visible = true;
                   Lbl_SpecimenCopy.Text = "File size exceeds  3 MB";
                   return;

               }
               else
               {
                   client.Open();
                   string doc_ID = client.Get_DocumentID();
                   client.Close();
               
                   string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                   string ext = Path.GetExtension(Path.GetFileName(Flp_SpecimenCopy.PostedFile.FileName));
                   string fileName = "Spclabel_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                   string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                   string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                   string FilePath1 = path + FilePath;
                   fileName = FilePath + "/" + fileName;
                   if (!Directory.Exists(FilePath1))
                   {
                       Directory.CreateDirectory(FilePath1);
                   }

               
                   clsFileUpload.CHA_Doc_Save(Flp_SpecimenCopy, fileName);
               
                   string FilePath2 = path + "\\" + fileName;
                   Session["Path4"] = FilePath2.ToString();
                   if (!FUVal.IsValidMimeType(Session["Path4"].ToString()))
                   {
                       string PathF1 = Session["Path4"].ToString();

                       if (File.Exists(PathF1))
                       {

                           File.Delete(PathF1);
                           Lbl_SpecimenCopy.Visible = true;
                           Lbl_SpecimenCopy.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       }

                   }
                   else
                   {
                       Hdn_SpecimenCopy.Value = fileName.ToString();
                     

                    
                       string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                       Div1.Visible = false;

                       hlnk_SpecimenCopy.Visible = true;
                       hlnk_SpecimenCopy.NavigateUrl = myDocURL;
                       bind_Documents();
                       Flp_SpecimenCopy.Visible = false;
                       RegularExpressionValidator12.Visible = false;
                       Btn_AttachSpcCopy.Visible = false;
                       Lnk_RemoveSpecimenCopy.Visible = true;
                       Check_Radio();

                   }


                   //******************END**********************************************//


               }
           }
           catch (Exception exc)
           {

           }
       }
       protected void Lnk_RemoveSpecimenCopy_Click(object sender, EventArgs e)
       {
           Delete_PADRSpecimenCopyFILE();
       }


       void Delete_PADRSpecimenCopyFILE()
       {
           try
           {
               string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_SpecimenCopy.Value);
               if (File.Exists(FilePhyPath))
                   File.Delete(FilePhyPath);


               hlnk_SpecimenCopy.Visible = false;
              
               Flp_SpecimenCopy.Visible = true;
               RegularExpressionValidator12.Visible = true;
               Btn_AttachSpcCopy.Visible = true;
               Lnk_RemoveSpecimenCopy.Visible = false;

           }
           catch (Exception ec)
           {

           }





         
       }
       protected void Btn_IngredientDtls_Click(object sender, EventArgs e)
       {
           CHAClient client = new CHAClient();
           CommonFunctions CF = new CommonFunctions();
           FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           FileUploadValidation FUVal = new FileUploadValidation();
           try
           {
               //Finds the controls in the gridview row.
               int inpFileSzEO = Flp_IngredientDtls.PostedFile.ContentLength;
               if (inpFileSzEO <= 0)
               {
                   //lblMessage.Text = "Error - a file name must be specified.";
                   Lbl_IngredientDtls.Visible = true;
                   Lbl_IngredientDtls.Text = "Select File to Attach";
                   return;
               }
               else if (inpFileSzEO > 3145728)
               {
                   Lbl_IngredientDtls.Visible = true;
                   Lbl_IngredientDtls.Text = "File size exceeds  3 MB";
                   return;

               }
               else
               {
                   client.Open();
                   string doc_ID = client.Get_DocumentID();
                   client.Close();
                   //string path = Server.MapPath("../writereaddata");
                   string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                   string ext = Path.GetExtension(Path.GetFileName(Flp_IngredientDtls.PostedFile.FileName));


                   string fileName = "Ingredient_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                   string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                   string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                   string FilePath1 = path + FilePath;
                   fileName = FilePath + "/" + fileName;
                   if (!Directory.Exists(FilePath1))
                   {
                       Directory.CreateDirectory(FilePath1);
                   }

                   //By vaseem on 23-12-2013
                   clsFileUpload.CHA_Doc_Save(Flp_IngredientDtls, fileName);
                   
                   string FilePath2 = path + "\\" + fileName;
                   Session["Path3"] = FilePath2.ToString();


                   if (!FUVal.IsValidMimeType(Session["Path3"].ToString()))
                   {
                       string PathF1 = Session["Path3"].ToString();

                       if (File.Exists(PathF1))
                       {

                           File.Delete(PathF1);
                           
                           Lbl_IngredientDtls.Visible = true;
                           Lbl_IngredientDtls.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       }

                   }

                  
                   else
                   {
                   HdnIngredientDtls.Value = fileName.ToString();
                
                   string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                   Lbl_IngredientDtls.Visible = false;
                   hlnk_IngredientDtls.Visible = true;
                   hlnk_IngredientDtls.NavigateUrl = myDocURL;
                   bind_Documents();
                   Flp_IngredientDtls.Visible = false;
                   RegularExpressionValidator13.Visible = false;
                   Btn_IngredientDtls.Visible = false;
                   Lnk_RemoveIngredientDtls.Visible = true;
                   Check_Radio();

                     }


                   //******************END**********************************************//


               }
           }
           catch (Exception exc)
           {

           }
       }
       protected void Lnk_RemoveIngredientDtls_Click(object sender, EventArgs e)
       {
           Delete_IngredientDtls();
       }
       void Delete_IngredientDtls()
       {
          

           try
           {
               string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(HdnIngredientDtls.Value);
               if (File.Exists(FilePhyPath))
                   File.Delete(FilePhyPath);
            
               
               Flp_IngredientDtls.Visible = true;
               RegularExpressionValidator13.Visible = true;
               hlnk_IngredientDtls.Visible = false;
               Btn_IngredientDtls.Visible = true;
               Lnk_RemoveIngredientDtls.Visible = false;
          
           }
           catch (Exception ec)
           {

           }
       }
       protected void Btn_AttSpecimenLbl_Click(object sender, EventArgs e)
       {
           CHAClient client = new CHAClient();
           CommonFunctions CF = new CommonFunctions();
           FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           FileUploadValidation FUVal = new FileUploadValidation();
           try
           {
               //Finds the controls in the gridview row.
               int inpFileSzEO = Flp_SpecimenLbl.PostedFile.ContentLength;
               //if (inpFileSzEO <= 0)
               //{
               //    //lblMessage.Text = "Error - a file name must be specified.";
               //    Lbl_SpecimenCopy.Visible = true;
               //    Lbl_SpecimenCopy.Text = "Select File to Attach";
               //    return;
               //}
                if (inpFileSzEO > 3145728)
               {
                   Lbl_CopyLbl.Visible = true;
                   Lbl_CopyLbl.Text = "File size exceeds  3 MB";
                   return;

               }
               else
               {
                   client.Open();
                   string doc_ID = client.Get_DocumentID();
                   

                   string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                   string ext = Path.GetExtension(Path.GetFileName(Flp_SpecimenLbl.PostedFile.FileName));
                   string fileName = "Spclabel_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                   string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                   string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                   string FilePath1 = path + FilePath;
                   fileName = FilePath + "/" + fileName;
                   if (!Directory.Exists(FilePath1))
                   {
                       Directory.CreateDirectory(FilePath1);
                   }


                   clsFileUpload.CHA_Doc_Save(Flp_SpecimenLbl, fileName);

                   string FilePath2 = path + "\\" + fileName;
                   Session["PathBA1"] = FilePath2.ToString();
                   if (!FUVal.IsValidMimeType(Session["PathBA1"].ToString()))
                   {
                       string PathF1 = Session["PathBA1"].ToString();

                       if (File.Exists(PathF1))
                       {

                           File.Delete(PathF1);
                           Lbl_CopyLbl.Visible = true;
                           Lbl_CopyLbl.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       }

                   }
                   else
                   {
                       Hdn_SpecimenLbl.Value = fileName.ToString();


                       client.insert_Specimen_Copy(11, "11", "1", "Specimen Copy of Label", Hdn_SpecimenLbl.Value, LicenseNo.ToString(), Hdn_RefNo.Value, txtIECODE.Text);
                       //client.Close();
                       string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                       Lbl_CopyLbl.Visible = false;

                       Hyl_ViewASpecimenLbl.Visible = true;
                       Hyl_ViewASpecimenLbl.NavigateUrl = myDocURL;
                       bind_Documents();
                       Flp_SpecimenLbl.Visible = false;
                       RegularExpressionValidator2.Visible = false;
                       Btn_AttSpecimenLbl.Visible = false;
                       Lnk_RmAttSpecimenLbl.Visible = true;
                       Check_Radio();

                   }
                   client.Close();

                   //******************END**********************************************//


               }
           }
           catch (Exception exc)
           {

           }
       }
       protected void Btn_AttIngredientDtl_Click(object sender, EventArgs e)
       {
           CHAClient client = new CHAClient();
           CommonFunctions CF = new CommonFunctions();
           FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           FileUploadValidation FUVal = new FileUploadValidation();
           try
           {
               //Finds the controls in the gridview row.
               int inpFileSzEO = Flp_IngredientDtl.PostedFile.ContentLength;
               if (inpFileSzEO <= 0)
               {
                   //lblMessage.Text = "Error - a file name must be specified.";
                   Lbl_IngredientDtlBA.Visible = true;
                   Lbl_IngredientDtlBA.Text = "Select File to Attach";
                   return;
               }
               else if (inpFileSzEO > 3145728)
               {
                   Lbl_IngredientDtlBA.Visible = true;
                   Lbl_IngredientDtlBA.Text = "File size exceeds  3 MB";
                   return;

               }
               else
               {
                   client.Open();
                   string doc_ID = client.Get_DocumentID();
                  // client.Close();
                   //string path = Server.MapPath("../writereaddata");
                   string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                   string ext = Path.GetExtension(Path.GetFileName(Flp_IngredientDtl.PostedFile.FileName));


                   string fileName = "Ingredient_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                   string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                   string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                   string FilePath1 = path + FilePath;
                   fileName = FilePath + "/" + fileName;
                   if (!Directory.Exists(FilePath1))
                   {
                       Directory.CreateDirectory(FilePath1);
                   }

                   //By vaseem on 23-12-2013
                   clsFileUpload.CHA_Doc_Save(Flp_IngredientDtl, fileName);

                   string FilePath2 = path + "\\" + fileName;
                   Session["PathBA2"] = FilePath2.ToString();


                   if (!FUVal.IsValidMimeType(Session["PathBA2"].ToString()))
                   {
                       string PathF1 = Session["PathBA2"].ToString();

                       if (File.Exists(PathF1))
                       {

                           File.Delete(PathF1);

                           Lbl_IngredientDtlBA.Visible = true;
                           Lbl_IngredientDtlBA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       }

                   }


                   else
                   {
                       Hdn_IngredientDtl.Value = fileName.ToString();

                       //***********************************  Created By Nandan Rai date 14/01/2016 for inser Ingredient details *************************//




                       client.insert_Specimen_Copy(11, "11", "1", "Ingredient details", Hdn_IngredientDtl.Value, LicenseNo.ToString(), Hdn_RefNo.Value, txtIECODE.Text);


                       


                

                       string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                       Lbl_IngredientDtlBA.Visible = false;
                       Hpl_VwIngredientDtl.Visible = true;
                       Hpl_VwIngredientDtl.NavigateUrl = myDocURL;
                       bind_Documents();
                       Flp_IngredientDtl.Visible = false;
                       RegularExpressionValidator3.Visible = false;
                       Btn_AttIngredientDtl.Visible = false;
                       Lnk_RmIngredientDtl.Visible = true;
                       Check_Radio();

                   }
                    client.Close();

                   //******************END**********************************************//


               }
           }
           catch (Exception exc)
           {

           }
       }
       protected void Lnk_RmAttSpecimenLbl_Click(object sender, EventArgs e)
       {
           try
           {



               Check_Radio();
               CHAClient client = new CHAClient();
               CommonFunctions CF = new CommonFunctions();
               FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();


               client.Open();
               client.Delete_Specimen_Copy(LicenseNo.ToString(), Hdn_RefNo.Value, "Specimen Copy of Label");

               client.Close();



               string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_SpecimenLbl.Value);
               if (File.Exists(FilePhyPath))
                   File.Delete(FilePhyPath);



             

               Hyl_ViewASpecimenLbl.Visible = false;
              
               
               Flp_SpecimenLbl.Visible = true;
               RegularExpressionValidator2.Visible = false;
               Btn_AttSpecimenLbl.Visible = true;
               Lnk_RmAttSpecimenLbl.Visible = false;
               



           }
           catch (Exception ec)
           {

           }
       }
       protected void Lnk_RmIngredientDtl_Click(object sender, EventArgs e)
       {
           try
           {
               //Delete_Specimen_Copy


               Check_Radio();
               CHAClient client = new CHAClient();
               CommonFunctions CF = new CommonFunctions();
               FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
              

                   client.Open();
                   client.Delete_Specimen_Copy(LicenseNo.ToString(), Hdn_RefNo.Value, "Ingredient details");
                   
                   client.Close();
             

               string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(HdnIngredientDtls.Value);
               if (File.Exists(FilePhyPath))
                   File.Delete(FilePhyPath);



               Lbl_IngredientDtlBA.Visible = false;
               Hpl_VwIngredientDtl.Visible = false;
              
             
               Flp_IngredientDtl.Visible = true;
               RegularExpressionValidator3.Visible = false;
               Btn_AttIngredientDtl.Visible = true;
               Lnk_RmIngredientDtl.Visible = false;

            

           }
           catch (Exception ec)
           {

           }
       }
       protected void btn_AttachEndDclr_Click(object sender, EventArgs e)
       {
           CHAClient client = new CHAClient();
           CommonFunctions CF = new CommonFunctions();
           FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           FileUploadValidation FUVal = new FileUploadValidation();
           try
           {
               //Finds the controls in the gridview row.
               int inpFileSzEO = Flp_EndDclrt.PostedFile.ContentLength;
               if (inpFileSzEO <= 0)
               {
                   //lblMessage.Text = "Error - a file name must be specified.";
                   LblErDcltrs.Visible = true;
                   LblErDcltrs.Text = "Select File to Attach";
                   return;
               }
               else if (inpFileSzEO > 3145728)
               {
                   LblErDcltrs.Visible = true;
                   LblErDcltrs.Text = "File size exceeds  3 MB";
                   return;

               }
               else
               {
                   client.Open();
                   string doc_ID = client.Get_DocumentID();
                   client.Close();
                   //string path = Server.MapPath("../writereaddata");
                   string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                   string ext = Path.GetExtension(Path.GetFileName(Flp_EndDclrt.PostedFile.FileName));


                   string fileName = "EndUsage_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                   string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                   string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                   string FilePath1 = path + FilePath;
                   fileName = FilePath + "/" + fileName;
                   if (!Directory.Exists(FilePath1))
                   {
                       Directory.CreateDirectory(FilePath1);
                   }

                   //By vaseem on 23-12-2013
                   clsFileUpload.CHA_Doc_Save(Flp_EndDclrt, fileName);

                   string FilePath2 = path + "\\" + fileName;
                   Session["PathEndDc"] = FilePath2.ToString();


                   if (!FUVal.IsValidMimeType(Session["PathEndDc"].ToString()))
                   {
                       string PathF1 = Session["PathEndDc"].ToString();

                       if (File.Exists(PathF1))
                       {

                           File.Delete(PathF1);

                           LblErDcltrs.Visible = true;
                           LblErDcltrs.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       }

                   }


                   else
                   {
                       HdnEndDecl.Value = fileName.ToString();

                       //***********************************  Created By Nandan Rai date 14/01/2016 for inser Ingredient details *************************//




                  







                       string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                       LblErDcltrs.Visible = false;
                       HylnkVw_EndDclrt.Visible = true;
                       HylnkVw_EndDclrt.NavigateUrl = myDocURL;
                       bind_Documents();
                       Flp_EndDclrt.Visible = false;
                       RegularExpressionValidator14.Visible = false;
                       btn_AttachEndDclr.Visible = false;
                       Lnk_RmvEndDclrts.Visible = true;
                       Check_Radio();

                   }


                   //******************END**********************************************//


               }
           }
           catch (Exception exc)
           {

           }
       }
       protected void Lnk_RmvEndDclrts_Click(object sender, EventArgs e)
       {
           try
           {
               //Delete_Specimen_Copy


               Check_Radio();
               CHAClient client = new CHAClient();
               CommonFunctions CF = new CommonFunctions();
               FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();


               //client.Open();
               //client.Delete_Specimen_Copy(LicenseNo.ToString(), Hdn_RefNo.Value, "Ingredient details");

               //client.Close();


               string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(HdnEndDecl.Value);
               if (File.Exists(FilePhyPath))
                   File.Delete(FilePhyPath);



                             
               LblErDcltrs.Visible = false;
               HylnkVw_EndDclrt.Visible = false;
               Flp_EndDclrt.Visible = true;
               RegularExpressionValidator14.Visible = false;
               btn_AttachEndDclr.Visible = true;
               Lnk_RmvEndDclrts.Visible = false;

           


           }
           catch (Exception ec)
           {

           }
       }
}

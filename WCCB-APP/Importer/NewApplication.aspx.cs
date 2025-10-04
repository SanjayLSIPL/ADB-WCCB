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
using IMPORTER;
using System.Text;
using System.Globalization;
using CHA;
using FSSAI_ImportLogin;
using System.Web.Services;
using System.Net;

public partial class Importer_NewApplication : System.Web.UI.Page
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
    string IECODE;
    string commonDocId = null;

    FileUploadValidation FUVal = new FileUploadValidation();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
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
        //****************Added BY Jitendra as on 03.03.2016*********************//
        if (ddlIsKacha.SelectedValue == "Y")
        {
            reqField8.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "AlertClr('Y');", true);
        }

        else
            reqField8.Visible = true;
        //****************End*********************************************//

        lblErrBOEAttGA.Visible = false;
        lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        Page.MaintainScrollPositionOnPostBack = true;
        Page.Validate("All");
        BtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnClose.UniqueID, "");
        BtnGo.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnGo.UniqueID, "");
        imgBtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", imgBtnClose.UniqueID, "");
        imgBtnClose.Style.Add("cursor", "pointer");
        if (Session["IECODE"] != null)
        {
            IECODE = Session["IECODE"].ToString();
        }
        else
        {
            Response.Redirect("../logout.aspx");
        }



        if (!IsPostBack)
        {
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
            IMPORTERClient client = new IMPORTERClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            if (!IsPostBack)
            {

                try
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
                    GetRefNo();
                    client.Open();
                    DataSet ds = client.BindMasterDetails_forApp(IECODE, Hdn_RefNo.Value);
                    client.Close();
                    currentYear();
                    FutureYear();
                    BindPortEntry(ds.Tables[0]);
                    //drpdwn_PortofEntry.SelectedValue = ds.Tables[6].Rows[0]["PortofEntry"].ToString();
                    BindStorageConditions();
                    Session["CFS"] = ds.Tables[1];
                    BindPortsCFS(ds.Tables[1], drpdwn_PortofEntry.SelectedValue);
                    //BindPortsCFS(ds.Tables[1], drpdwn_PortofEntry.SelectedItem.Value);
                    BindSourceCountry(ds.Tables[2]);
                    //Import_Purpose(ds.Tables[3]);
                    BindUnits(ds.Tables[4]);
                    Bind_TempDetails(ds.Tables[5], ds.Tables[6], ds.Tables[7], ds.Tables[8], ds.Tables[9], ds.Tables[11], ds.Tables[1]);
                    // BindPortsCFS(ds.Tables[1], drpdwn_PortofEntry.SelectedValue);
                    bind_Documents(ds.Tables[10]);
                    BindIMPRepresentative();
                    // Bind_TempDetailsAfterAdd();
                    ViewState["UpdateFlag"] = "N";
                    EnableDisable_Control();
                    ShowHideAddbtn();
                    Session["Scountry"] = ds.Tables[2];
                    txtNameThreeGA.Text = ds.Tables[12].Rows[0][0].ToString();
                    txtIECode.Text = IECODE;
                    txtImporterAddress.Text = ds.Tables[12].Rows[0][1].ToString();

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
            Check_Radio();
            RemoveIndiaCountry();


            //AjaxControlToolkit.AutoCompleteExtender AutoCompRepresentative = new AjaxControlToolkit.AutoCompleteExtender();
            //AutoCompRepresentative = (AjaxControlToolkit.AutoCompleteExtender)GVCHARepresentative.FooterRow.FindControl("AutoCompRepresentative");
            //AutoCompRepresentative.ContextKey = Session["IECODE"].ToString();
        }
        
        if (GVProductGA.Rows.Count > 0)
            txtIGMDate.Enabled = false;
        else
            txtIGMDate.Enabled = true;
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

            DataTable dt = ds.Tables[0];

            DDL_StorageConditionGA.DataSource = dt;
            DDL_StorageConditionGA.DataTextField = "StorageType";
            DDL_StorageConditionGA.DataValueField = "StorageCode";
            DDL_StorageConditionGA.DataBind();
            DDL_StorageConditionGA.Items.Insert(0, new ListItem("-Select-", "0"));
            DDL_StorageConditionGA.SelectedValue = "0";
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
            ds.Dispose();
            ds = null;
        }
    }
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {
        PrintGridHeader();
        ER.Visible = false;
        lblAppMsg.Visible = false;
        lblAppMsg.Visible = false;


        if (ValidateFormDetails() == false)
        {
            ER.Visible = true;
            lblAppMsg.Text = sErrMsg;
            lblAppMsg.Visible = true;
        }
        else
        {
            //bool flag = false;
            int countFlag = 0;
            for (int i = 0; i < GV_Document.Rows.Count; i++)
            {
                Label lblDoc = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDoc");
                LinkButton hypDoc = (LinkButton)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
                HiddenField hdnDocID = (HiddenField)GV_Document.Rows[i].Cells[2].FindControl("hdnDocID");
                //Country Of Origin Certificate
                if (hdnDocID.Value == "10")
                {

                    if (lblDoc.Visible == true)
                    {

                        //lbl_ER.Text = "Please upload the Mandatory Documents";
                        lblAppMsg.Text = "Please upload the Mandatory Document(s)";
                        lblAppMsg.Visible = true;
                        ER.Visible = true;
                        return;

                    }
                }

                if (hdnDocID.Value == "2" || hdnDocID.Value == "28")
                {
                    if (lblDoc.Visible != true)
                    {
                        countFlag += 1;
                    }

                }
                

                //  Add New Code For Single window Mendortry date(03/06/2016) 
                if (Session["SW"].ToString() != "Y")
                {
                    if (hdnDocID.Value == "23")
                    {

                        if (lblDoc.Visible == true)
                        {

                            lblAppMsg.Text = "Please upload the Mandatory Document(s)";
                            lblAppMsg.Visible = true;
                            ER.Visible = true;
                            return;
                        }
                    }
                    if (lblDoc.Visible == true)
                    {

                        lblAppMsg.Text = "Please upload the Mandatory Document(s)";
                        lblAppMsg.Visible = true;
                        ER.Visible = true;
                        return;
                    }

                }
                // End Nandan Rai
                if (lblDoc.Visible != true)
                {
                    countFlag += 1;
                }
            }
            if (countFlag == 0)
            {
                lblAppMsg.Text = "Please upload the Mandatory Document(s)";
                lblAppMsg.Visible = true;
                ER.Visible = true;
                return;
            }
            else
            {

                //*************Added By Jitendra  as on 30/05/2014
                if (CheckBOE(txtBOEGA.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text) == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";


                }
                else if (CheckCustomBOE() == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
                    //txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else
                {
                    ER.Visible = false;
                    lblAppMsg.Visible = false;
                    InsertApplication();
                }
            }
        }

        /*if (ValidateFormDetails())
         {
             for (int i = 0; i < GV_Document.Rows.Count; i++)
             {
                 Label lblDocNm = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDocName");
                 HyperLink hypDoc = (HyperLink)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
                 if (lblDocNm.Text == "Country Of Origin Certificate")
                 {
                     if (hypDoc.NavigateUrl == "")
                     {
                         lblAppMsg.Text = "Please upload the supporting documents, Country of origin certificate and atleast two more common document is mandatory.";
                         lblAppMsg.Visible = true;
                         ER.Visible = true;
                         return;
                     }
                 }

             }

             if (ViewState["totComDoc"] != null)
             {
                 if (int.Parse(ViewState["totComDoc"].ToString()) > 1)
                 {
                     InsertApplication();
                 }
                 else
                 {
                     lblAppMsg.Text = "Please upload the supporting documents, Country of origin certificate and atleast two more common document is mandatory.";
                     lblAppMsg.Visible = true;
                     ER.Visible = true;
                     return;
                 }
             }
             else
             {
                 lblAppMsg.Text = "Please upload the supporting documents, Country of origin certificate and atleast two more common document is mandatory.";
                 lblAppMsg.Visible = true;
                 ER.Visible = true;
                 return;

             }

         }*/
    }
    string sErrMsg = "";
    bool ValidateFormDetails()
    {
        bool flag = true;

        sErrMsg = " The application could not be submited because of the following errors ";

        if (GVProductGA.Rows.Count == 0)
        {
            flag = false;
            lblMessageGA.Text = "Enter atleast one product for application.";
            sErrMsg = sErrMsg + " - Enter atleast one product for application. ";
        }
        else
            lblMessageGA.Text = "";
        if (ddlSourceCountry.SelectedValue == "0")
        {
            flag = false;
            lblErrImpSrcCntry.Text = "Select Exporting Country.";
            sErrMsg = sErrMsg + " - Select Exporting Country. ";
        }
        else
            lblErrImpSrcCntry.Text = "";



        //if (GVCHARepresentative.Rows.Count == 1 && GVCHARepresentative.Rows[0].Visible == false)
        //{
        //    flag = false;
        //    lblAppMsg.Text = "Please enter CHA's representative details for sampling.";
        //    sErrMsg = sErrMsg + " - Please enter CHA`s representative details for sampling. ";
        //}



        //DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        //formatNew.ShortDatePattern = "dd/MM/yyyy";

        //string PrefDate = txtPrefferedDate.Text.ToString();
        //string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


        //DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
        //DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);

        //if (PrefDateA < CurrentDateA)
        //{
        //    flag = false;
        //    //lblErrPrefDate.Visible = true;
        //    //lblErrPrefDate.Text = "Preferred Date of Sampling cannot be earlier than today's date.";
        //    sErrMsg = sErrMsg + " - Preferred Date of Sampling cannot be earlier than today`s date. ";
        //}
        //else
        //{
        //    //lblErrPrefDate.Visible = false;
        //}


        if (rbtn_Regular.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true)
        {

            if (txtBOEGA.Text.Trim() == "")
            {
                flag = false;
                //lblErrBOEGA.Visible = true;
            }
            else
                //lblErrBOEGA.Visible = false;

                if (txtBOEDateGA.Text.Trim() == "")
                {
                    flag = false;
                    lblBOEDtGAErr.Visible = true;
                }
                else
                {
                    DateTimeFormatInfo format = new DateTimeFormatInfo();
                    format.ShortDatePattern = "dd/MM/yyyy";

                    string BOEDate = txtBOEDateGA.Text.ToString();
                    string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


                    DateTime BOEDt = DateTime.Parse(BOEDate, format);
                    DateTime CurrentDate = DateTime.Parse(CurDate, format);

                    if (BOEDt > CurrentDate)
                    {
                        flag = false;
                        lblBOEDtGAErr.Visible = true;
                        lblBOEDtGAErr.Text = "Bill of Entry date cannot be later than today's date.";
                        sErrMsg = sErrMsg + " - Bill of Entry date cannot be later than today`s date. ";
                    }
                    else
                    {
                        lblBOEDtGAErr.Visible = false;
                    }
                }

            if (inpFileBOEGA.Visible == true)
            {
                flag = false;
                lblErrBOEAttGA.Visible = true;
                lblErrBOEAttGA.Text = "Attach Bill of Entry.";
                sErrMsg = sErrMsg + " - Attach Bill of Entry. ";
            }
            else
                lblErrBOEAttGA.Visible = false;

            if (inpFileEOGA.Visible == true)
            {
                flag = false;
                lblErrEOAttGA.Visible = true;
                lblErrEOAttGA.Text = "Attach Examination Order.";
                sErrMsg = sErrMsg + " - Attach Examination Order. ";
            }
            else
                lblErrEOAttGA.Visible = false;

            if (inpFileEUBGA.Visible == true)//condition added by manzoor
            {
                flag = false;
                lblErrEUBAttGA.Visible = true;
                lblErrEUBAttGA.Text = "Attach End Usage Bond Order.";
                sErrMsg = sErrMsg + " - Attach End Usage Bond Order. ";
            }
            else
            {
                lblErrEUBAttGA.Visible = false;
            }

            if (fileRejLetter.Visible == true)
            {
                flag = false;
                lblRejLtrMsg.Visible = true;
                lblRejLtrMsg.Text = "Attach Rejection Letter.";
                sErrMsg = sErrMsg + " - Attach Rejection Letter. ";
            }
            else
                lblRejLtrMsg.Visible = false;
        }
        //**********Added By Jitendra as on 10.04.2015**************************//
        if (rbtn_Regular.Checked == true || rbtn_ReImp.Checked == true || rbtn_Partial.Checked == true)
        {

            foreach (GridViewRow gv in GVProductGA.Rows)
            {
                // string Qty = gv.Cells[4].Text;
                string Unit = gv.Cells[4].Text;
                string SC = gv.Cells[6].Text;
                string CFS = gv.Cells[7].Text;
                // if (Qty == "" || Qty == null || Qty == "&nbsp;")
                // {
                //   flag = false;
                //  sErrMsg = sErrMsg + " Please Enter Quantity";
                //   break;
                // }
                if (Unit == "" || Unit == null || Unit == "&nbsp;")
                {
                    flag = false;
                    sErrMsg = sErrMsg + " Please Enter Quantity.";
                    break;
                }
                //if (SC == "" || SC == null || SC == "&nbsp;")
                //{
                //    flag = false;
                //    sErrMsg = sErrMsg + " Please Enter Storage Condition.";
                //    break;
                //}
                if (CFS == "" || CFS == null || CFS == "&nbsp;")
                {
                    flag = false;
                    sErrMsg = sErrMsg + " Please Enter CFS Location.";
                    break;
                }
                //********************Added By Jitendra as on 26.10.2015****************************************//
                //HiddenField hdnIECODE = (HiddenField)gv.FindControl("hdnProduct");
                //if (hdnIECODE.Value == "08081000" && drpdwn_PortofEntry.SelectedValue =="501")
                //{
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('As per DGFT notification no. 21/2015/2020 dated 14th September 2015 and subsequent direction from the Hon’ble High Court of Kerala in this regard, import of Apples will be allowed only through Nhava Sheva Port and Cochin Port.')", true);
                // txtHSCODEGA.Text = ""; lbl_Desc.Text = "";
                // txtHSCODEGA.Focus();
                // flag = false;
                // sErrMsg = sErrMsg + "As per DGFT notification no. 21/2015/2020 dated 14th September 2015 and subsequent direction from the Hon’ble High Court of Kerala in this regard, import of Apples will be allowed only through Nhava Sheva Port and Cochin Port.";
                // break;
                //}

                //*****************************End***************************************************************//

            }

        }

        /*************************End********************************************************/



        return flag;
    }
    protected void Port_Change(object sender, EventArgs e)
    {
        PrintGridHeader();

        BindPortsCFSSelect(drpdwn_PortofEntry.SelectedValue);
      //  BindPortsCFS((DataTable)Session["CFS"], drpdwn_PortofEntry.SelectedValue);
    }
    void InsertApplication()
    {
         CHAClient clientCha = new CHAClient();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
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

            ImporterDataTypes objProp = new ImporterDataTypes();
            //objProp.CHA_LicenceNo = Session["IECODE"].ToString();
            objProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objProp.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objProp.Description = txtConsDesc.Text.Replace("'", "''");
            objProp.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");

            objProp.TransitCountry = TransitCountry.Replace("'", "''");
            objProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");
            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objProp.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objProp.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }
            objProp.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedItem.Text.Replace("'", "''");
            Check_Radio();
            if (rbtn_Regular.Checked == true)
            {
                objProp.AppType = "G";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = "";
                objProp.ReImpReason = "";
            }
            else if (rbtn_Partial.Checked == true)
            {
                objProp.AppType = "P";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = "";
                objProp.ReImpReason = "";
            }
            else if (rbtn_ReImp.Checked == true)
            {
                objProp.AppType = "R";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = drpReImpPurpose.SelectedItem.Text;
                objProp.ReImpReason = txtReImportRsn.Text.Trim();
            }
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text;
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedValue;
            objProp.ConRefNo = Hdn_RefNo.Value;

            //By vaseem on 02-01-04 for kboe 
            objProp.IsKachaBOE = ddlIsKacha.SelectedValue;
            objProp.BOEDocFile = Session["BOEDocFile"].ToString();
            //end
            objProp.ManfDate = txtManfDate.Text.Replace("'", "''");//Added by Asad(16102014) for Shelflife calculation
            objProp.BBDate = txtBBDate.Text.Replace("'", "''");//Added by Asad(16102014) for Shelflife calculation
            objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");//Added by Asad(16102014) for Shelflife calculation
            // *********Added by Nandan Rai (14/01/2016) for Expected date arrival Insert
            Session["PADR"] = "N";
            if (ValidateFormDetails())
            {
                if (CheckBOE(txtBOEGA.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text) == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else if (CheckCustomBOE() == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
                    //txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else
                {
                    ER.Visible = false;
                    lblAppMsg.Visible = false;
                    SaveApplication();
                }

            }
            //************  End Nandan Rai ***********************
          //  string AppID = client.insert_Application(objProp);

            string AppID = clientCha.insert_Application(IECODE, Hdn_RefNo.Value);
            //if (ddlIsKacha.SelectedValue == "Y")
            //{
            //    clientCha.Insert_BillOfentry_Log(AppID, txtBOEGA.Text.Replace("'", "''"), Convert.ToString(Session["BOEDocFile"]), IECODE, txtBOEDateGA.Text.Replace("'", "''"), "");
            //}
            client.Close();
            //Response.Redirect("DocEntry.aspx");
            tblMsg.Visible = true;
            SC_DIV.Visible = true;
            if (AppID != "-1")
            {
                //***********Added By Jitendra as on 18.05.2015*****************//
                GV_Document.Columns[3].Visible = false;
                for (int i = 0; i < GV_Document.Rows.Count; i++)
                {
                    LinkButton lnkRemove = (LinkButton)GV_Document.Rows[i].Cells[1].FindControl("lnk_removeFile");
                    lnkRemove.Visible = false;
                }
                //*******************End****************************************//
                lbl_Success.Text = "Your NOC Application with WCCB has been submitted successfully. Your NOC Application No is " + AppID + "";
                Btn_SaveDraft.Visible = false;
                ER.Visible = false;
                btnSubmitApplication.Enabled = false;
                string Subject = "NOC Application - WCCB Import Clearance System";
                StringBuilder str = new StringBuilder();
                StringBuilder MailMsg = new StringBuilder();
                MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                MailMsg.AppendFormat("Dear " + Session["FULLNAME"].ToString());
                MailMsg.AppendFormat("<br/>Your NOC Application with WCCB Import Clearance System has been submitted successfully.<br/> Your NOC Application No is " + AppID + ". <br/> ");

                MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                MailMsg.AppendFormat("<br/>-----------------------");
                MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                MailMsg.AppendFormat("</font>");

                SendMail objMail = new SendMail();
                if (Session["IMPEmail"] != null && Session["IMPEmail"].ToString() != "")
                {
                    objMail.Mail(Session["IMPEmail"].ToString(), Subject, MailMsg.ToString());
                    if (Session["IMPMobile"].ToString() != "")
                    {
                        try
                        {
                            string mob = Session["IMPMobile"].ToString();
                            string msg = "Dear " + Session["FULLNAME"].ToString() + " NOC application no " + AppID + " with WCCB Import Clearance System has been submitted SUCCESSFULLY.";
                            objMail.SendSMS(mob, msg);
                        }
                        catch (Exception)
                        {


                        }

                    }
                }
            }
            else if (AppID == "-1")
            {
                lbl_Success.Text = "Error Occurred Details NOT saved : Try again later, If the problem persists contact programm vendor";
            }
            //string Subject = "NOC Application - FSSAI Food Import Clearance System";
            //StringBuilder str = new StringBuilder();
            //StringBuilder MailMsg = new StringBuilder();
            //MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
            //MailMsg.AppendFormat("Dear " + Session["FULLNAME"].ToString());
            //MailMsg.AppendFormat("<br/>Your NOC Application with FICS has been submitted successfully. Your NOC Application No is " + AppID + ". <br/> ");

            //MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
            //MailMsg.AppendFormat("<br/>-----------------------");
            //MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
            //MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
            //MailMsg.AppendFormat("</font>");

            //SendMail objMail = new SendMail();
            //if (Session["IMPEmail"] != null && Session["IMPEmail"].ToString() != "")
            //{
            //    objMail.Mail(Session["IMPEmail"].ToString(), Subject, MailMsg.ToString());
            //}


            //tblMain.Visible = false;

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
    bool CheckImporterFromImporterMaster(string IECODE)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Check_ImporterMaster(IECODE);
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


        if (ds.Tables[0].Rows.Count > 0)
            return true;
        else
            return false;
    }
    bool CheckProductsFromProductMaster(string HSCode)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Check_ProductMaster(HSCode);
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


        if (ds.Tables[0].Rows.Count > 0)
            return true;
        else
            return false;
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

            objCHA.StorageCondition = DDL_StorageConditionGA.SelectedValue.Replace("'", "''");

            objCHA.IECODE = Session["IECODE"].ToString().Replace("'", "''");
            objCHA.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
            objCHA.ImporterAddress = txtImporterAddress.Text.Replace("'", "'");
            objCHA.BillofEntry = txtBOEGA.Text.Replace("'", "''");
            objCHA.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
            objCHA.CreatedBy = Session["IECODE"].ToString();
            objCHA.HSCode = txtHSCODEGA.Text.Substring(0, 8).Replace("'", "''");
            objCHA.ManufacturerDetails = txtManufacturer.Text.Replace("'", "''");
            objCHA.ManufacturerAddress = txtManufacturerAddress.Text.Replace("'", "''");
            objCHA.ExporterDetails = txtExpDetails.Text.Replace("'", "''");
            objCHA.Qty = txtQtyGA.Text.Replace("'", "''");
            objCHA.NetUnit = ddlUnitNet.SelectedValue.ToString();
            objCHA.ItemDesc = txtItemDescGA.Text.Replace("'", "''");
            objCHA.Unit = drpUnitGA.SelectedValue.Replace("'", "''");
            objCHA.NoofContainer = txtNoofContGA.Text.Replace("'", "''");
            objCHA.CFSLocation = drpCFSGA.SelectedItem.Text.Replace("'", "''");
            objCHA.ItemCode = "";
            objCHA.ConRefNo = Hdn_RefNo.Value;
            objCHA.PkgngType = txt_TFPkgGA.Text.Replace("'", "''");
            objCHA.PkgsNo = txt_NFPkgsGA.Text.Replace("'", "''");
            objCHA.COPM = DDL_COPMGA.SelectedValue.ToString();
            //objCHA.ReImpPurpose
            //---------Added by Asad(28072014) for Shelf life calculation
            objCHA.IGMDate = txtIGMDate.Text.Replace("'", "''");
            // Added By Nandan Rai date(25/05/2016) for month and date 
            objCHA.ManfDate_Flag = "";

            // Added By mansi date(30/07/2018) for Product End Usage Details
            objCHA.EndUsageType = ddlEndUSe.SelectedValue.Trim();
            objCHA.EndUsageTypeOthers = txtfinalproduct.Text.Replace("'", "'");
            objCHA.INVOICE_SR_NO = hdnINVOICE_SR_NOUpdate.Value;
            objCHA.ItemCode = hdnItemCodeUpdate.Value;
            //E nd by mansi

            if (CheckBox1.Checked == true)
            {
                if (DdlMan_month.SelectedValue != "" && DdlMan_Year.SelectedValue != "")
                {
                    string manfdate = "01/" + DdlMan_month.SelectedValue + "/" + DdlMan_Year.SelectedValue;

                    objCHA.ManfDate = manfdate;
                    objCHA.ManfDate_Flag = "Y";
                }
                else
                {
                    objCHA.ManfDate = "";
                }
            }
            else
            {
                objCHA.ManfDate = txtManfDate.Text.Replace("'", "''");

            }
            if (CheckBox3.Checked == true)
            {
                if (DdlBestMonth.SelectedValue != "" && DdlBestYear.SelectedValue != "")
                {
                    var now = DateTime.Now;
                    var month = Convert.ToInt16(DdlBestMonth.SelectedValue);
                    var currentday = DateTime.DaysInMonth(now.Year, now.Month);
                    //string currentday = Convert.ToString(DateTime.Now.ToString("dd"));
                    string manfdate = currentday + "/" + DdlBestMonth.SelectedValue + "/" + DdlBestYear.SelectedValue;

                    objCHA.BBDate = manfdate;
                    objCHA.ManfDate_Flag = "Y";
                }
                else
                {
                    objCHA.BBDate = "";
                }
            }
            else
            {
                objCHA.BBDate = txtBBDate.Text.Replace("'", "''");

            }
            //  ************   End Nandan Rai ********************
            //objCHA.ManfDate = txtManfDate.Text.Replace("'", "''");
            //objCHA.BBDate = txtBBDate.Text.Replace("'", "''");
            //--------------------------------------------------------------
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

            objCHA.InvoiceNo = txtInvoiceNo.Text.Replace("'", "''");
            objCHA.InvoiceDate = txtInvoiceDate.Text.Replace("'", "''");
            objCHA.DescOfAnimal = txtdescofanimal.Text.Replace("'", "''");
            objCHA.ScientificName = txtScientificName.Text.Replace("'", "''");
            objCHA.GrossQty = txtGross.Text.Replace("'", "''");
            objCHA.GrossUnit = ddlunitGross.SelectedValue.ToString();
            objCHA.ImportPermit = ddlPermit.SelectedItem.Text;
            objCHA.PermitNo = txtPermitNo.Text.Replace("'", "''");
            objCHA.PermitDate = txtpermitDate.Text.Replace("'", "''");



            //objCHA.ExRate = txtExRateGA.Text.Replace("'", "''");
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
                    dtContainer.Rows.Add(txtHSCODEGA.Text.Substring(0, 8), "", itm.Trim(), IECODE.ToString(), Hdn_RefNo.Value);


                }
            }
            DataSet dsContainer = new DataSet();
            dsContainer.Tables.Add(dtContainer.Copy());
            string xmlContainer = dsContainer.GetXml();
            objCHA.xmlContainer = xmlContainer;

            //by vaseem on 02-01-04 for kboe
            objCHA.IsKachaBOE = ddlIsKacha.SelectedValue;
            //End
            
            //*****Added By jitendra as on 16.02.2015*******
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

            // Item_Code = client.InsertTempDetails(objCHA);

            if (Convert.ToInt32(Item_Code) > 0)
            {
                if (ddlproperietyp.SelectedIndex == 0 && flp_certification.Visible == false)
                {
                    client.insert_ProductVsDocument(Hdn_RefNo.Value, Item_Code, "11", "Permit Document", Convert.ToString(Session["Prd_DocFileName"]), txtIECode.Text, Session["USERID"].ToString());
                }
                if (ddlproperietyp.SelectedIndex == 1 && flp_certification.Visible == false)
                {
                    client.insert_ProductVsDocument(Hdn_RefNo.Value, Item_Code, "11", "Certificate of Analysis", Convert.ToString(Session["Prd_DocFileName"]), Session["USERID"].ToString(), Session["USERID"].ToString());
                }
                if ((ddlproperietyp.SelectedIndex == 0 && flp_certification.Visible == false) && Session["Prd_DocFileName"] == "")
                {
                    client.insert_ProductVsDocument(Hdn_RefNo.Value, Item_Code, "11", "Certificate of Analysis", Convert.ToString(Session["Prd_DocFileName"]), Session["USERID"].ToString(), Session["USERID"].ToString());
                }
            }
            //***********************************  Created By Nandan Rai date 12/04/2016 for inser Ingredient details *************************//

            if (Convert.ToInt32(Item_Code) > 0)
            {


                client.insert_Specimen_Copy(11, "11", Item_Code, "Ingredient details", HdnIngredientDtls.Value, Session["USERID"].ToString(), Hdn_RefNo.Value, Session["USERID"].ToString());
                client.insert_Specimen_Copy(11, "11", Item_Code, "Specimen Copy of Label", Hdn_SpecimenCopy.Value, Session["USERID"].ToString(), Hdn_RefNo.Value, Session["USERID"].ToString());
                client.insert_Specimen_Copy(11, "11", Item_Code, "End Usage Declaration", HdnEndDecl.Value, Session["USERID"].ToString(), Hdn_RefNo.Value, Session["USERID"].ToString());
                HdnIngredientDtls.Value = "";
                Hdn_SpecimenCopy.Value = "";
                HdnEndDecl.Value = "";
            }


            //*****************************************  End Nandan Rai ****************************************************************//
            client.Close();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    void Bind_TempDetails(DataTable dt, DataTable dt1, DataTable dt2, DataTable dt3, DataTable dt4, DataTable dt5, DataTable dt6)
    {

        GVProductGA.DataSource = dt;
        GVProductGA.DataBind();

        hdnItemCodeGA.Value = Convert.ToString(GVProductGA.Rows.Count + 1);

        if (dt.Rows.Count > 0)
        {


            td_Radio.Disabled = true;
            rbtn_Partial.Enabled = false;
            rbtn_Regular.Enabled = false;
            rbtn_ReImp.Enabled = false;



            if (dt.Rows[0]["AppType"].ToString() == "G")
            {
                trBOEDetail.Visible = true;
                trBOEAttach.Visible = true;
                trEOAttach.Visible = true;
                trAddGAprdHead.Visible = true;
                trAddGAprdValue.Visible = true;
                trAddGADetails.Visible = false;
                rbtn_Regular.Checked = true;
                rbtn_Partial.Checked = false;
                rbtn_ReImp.Checked = false;
            }
            else if (dt.Rows[0]["AppType"].ToString() == "P")
            {


                trBOEDetail.Visible = true;
                trBOEAttach.Visible = true;
                trEOAttach.Visible = true;
                trAddGAprdHead.Visible = true;
                trAddGAprdValue.Visible = true;
                trAddGADetails.Visible = false;
                rbtn_Partial.Checked = true;
                rbtn_ReImp.Checked = false;
                rbtn_Regular.Checked = false;

            }
            else if (dt.Rows[0]["AppType"].ToString() == "R")
            {

                tRReImport.Visible = true;
                trRejLetter.Visible = true;

                //  rdlBulk.SelectedValue = "P";
                trBOEDetail.Visible = true;
                trBOEAttach.Visible = true;
                trEOAttach.Visible = true;
                trAddGAprdHead.Visible = true;
                trAddGAprdValue.Visible = true;
                trAddGADetails.Visible = false;
                rbtn_ReImp.Checked = true;
                rbtn_Regular.Checked = false;
                rbtn_Partial.Checked = false;

                string reImpPurpose = dt.Rows[0]["ReImpPurpose"].ToString();
                string reImpVal = null;
                foreach (ListItem list in drpReImpPurpose.Items)
                {
                    if (reImpPurpose == list.Text)
                    {
                        reImpVal = list.Value;
                    }
                }
                drpReImpPurpose.SelectedValue = reImpVal;

                txtReImportRsn.Text = dt.Rows[0]["ReImpReason"].ToString();
            }

            Check_Radio();
            lnkCancelGA.Visible = true;
            //lst_TransitCountry.SelectedItem .Text =dt
        }
        else
        {


            if (hypRejLetter.Visible == true)
            {
                td_Radio.Disabled = true;
                rbtn_Partial.Enabled = false;
                rbtn_Regular.Enabled = false;
                rbtn_ReImp.Enabled = false;
                rbtn_ReImp.Checked = true;
            }
            else
            {
                td_Radio.Disabled = false;
                rbtn_Partial.Enabled = true;
                rbtn_Regular.Enabled = true;
                rbtn_ReImp.Enabled = true;
                rbtn_ReImp.Checked = false;
            }

            trBOEDetail.Visible = true;
            trBOEAttach.Visible = true;
            trEOAttach.Visible = true;
            trAddGAprdHead.Visible = false;
            trAddGAprdValue.Visible = false;
            trAddGADetails.Visible = true;

            lnkCancelGA.Visible = false;

        }
        if (dt1.Rows.Count > 0)
        {
            //by vaseem on 01-02-04 for kboe
            if (dt1.Rows[0]["IsKachaBOE"].ToString() == "Y")
            {
                ddlIsKacha.SelectedIndex = 1;
            }
            else
            {
                ddlIsKacha.SelectedIndex = 0;
            }
            //End

            txtIGMNo.Text = dt1.Rows[0]["IGMNumber"].ToString();
            txtIGMDate.Text = dt1.Rows[0]["IGMDate"].ToString();////---------Added by Asad(28072014) for Shelf life calculation
            txtConsDesc.Text = dt1.Rows[0]["Description"].ToString();
            txtImpDet.Text = dt1.Rows[0]["PurposeRemark"].ToString();

            ddlSourceCountry.SelectedValue = dt1.Rows[0]["SourceCountry"].ToString();
            drpdwn_Importpurpose.SelectedValue = dt1.Rows[0]["ImportPurpose"].ToString();
            drpdwn_PortofEntry.SelectedValue = dt1.Rows[0]["PortofEntry"].ToString().Trim();
            drpdwn_ModeofEntry.SelectedValue = dt1.Rows[0]["ModeofEntry"].ToString();
            ViewState["SCountry"] = dt1.Rows[0]["SourceCountry"].ToString();

            //***************Added By Asad as on 03.09.2015*****************************//


            if (!string.IsNullOrEmpty(Convert.ToString(dt1.Rows[0]["CustomFlag"])))
            {
                ViewState["CustomFlag"] = dt1.Rows[0]["CustomFlag"].ToString();
                Session["SW"] = dt1.Rows[0]["CustomFlag"].ToString();
            }
            else
            {
                ViewState["CustomFlag"] = "";
                Session["SW"] = "";
            }

            //*************End*************************************************************//

            string TrnCntryText = dt1.Rows[0]["TransitCountry"].ToString();
            string TrnCntryVal = null;
            foreach (ListItem list in lst_TransitCountry.Items)
            {
                if (TrnCntryText == list.Text)
                {
                    TrnCntryVal = list.Value;
                }
            }
            lst_TransitCountry.SelectedValue = TrnCntryVal;


            BindPortsCFS(dt6, dt1.Rows[0]["PortofEntry"].ToString());

            //drp_CFSMain.SelectedItem.Text = dt.Rows[0]["CFSLOcation"].ToString();

            foreach (ListItem li in drpdwn_Importpurpose.Items)
            {
                if (li.Text == dt1.Rows[0]["ImportPurpose"].ToString())
                {
                    li.Selected = true;
                    if (drpdwn_Importpurpose.SelectedValue == "1")
                    {
                        drpdwn_CImportpurpose.Visible = true;
                        foreach (ListItem lic in drpdwn_CImportpurpose.Items)
                        {
                            if (lic.Text == dt1.Rows[0]["SubImportPurpose"].ToString())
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
                            if (lin.Text == dt1.Rows[0]["SubImportPurpose"].ToString())
                            {
                                lin.Selected = true;
                                if (drpdwn_NImportpurpose.SelectedValue == "4")
                                {
                                    lblImpTypeHead.Visible = true;
                                    //lblImpTypeHead1.Visible = true;
                                    txtImpDet.Visible = true;
                                }
                                else
                                {
                                    lblImpTypeHead.Visible = false;
                                    //lblImpTypeHead1.Visible = false;
                                    txtImpDet.Visible = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        drpdwn_CImportpurpose.Visible = false;
                        drpdwn_NImportpurpose.Visible = false;
                        lblImpTypeHead.Visible = false;
                        //lblImpTypeHead1.Visible = false;
                        txtImpDet.Visible = false;
                    }
                }
            }
            txtPrefferedDate.Text = dt1.Rows[0]["PS_DATE"].ToString();
            drpTimegap.SelectedValue = dt1.Rows[0]["PS_TIME"].ToString();
            if (dt.Rows.Count > 0)
            {

                txtBOEGA.Text = dt.Rows[0]["BillofEntry"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["BillofEntryDate1"])))//Check condition by manzoor
                {
                    txtBOEDateGA.Text = Convert.ToDateTime(dt.Rows[0]["BillofEntryDate1"]).ToString("dd/MM/yyyy");//Added by jitendra as on 30.05.2014
                }
            }
        }
        else
        {
            Session["SW"] = "";
        }

        if (dt2.Rows.Count > 0)
        {
            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dt2.Rows[0]["DocFile"].ToString();
            Session["BOEDocFile"] = dt2.Rows[0]["DocFile"].ToString();
            //string myDocURL = "../writereaddata/" + dt2.Rows[0]["DocFile"].ToString();
            //End

            hypDoc.Visible = true;
           // hypDoc.NavigateUrl = myDocURL;
           // hypDoc.Attributes.Add("target", "_blank");
            inpFileBOEGA.Visible = false;
            RequiredFieldValidator11.Visible = false;
            btnAttachBOEGA.Visible = false;
            lnk_DeleteFile.Visible = true;
        }

        if (dt3.Rows.Count > 0)
        {
            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dt3.Rows[0]["DocFile"].ToString();
            //string myDocURL = "../writereaddata/" + dt3.Rows[0]["DocFile"].ToString();
            //End

            hypDocEO.Visible = true;
            //hypDocEO.NavigateUrl = myDocURL;
            //hypDocEO.Attributes.Add("target", "_blank");
            inpFileEOGA.Visible = false;
            RequiredFieldValidator104.Visible = false;
            RequiredFieldValidator104.Visible = false;
            btnAttachEOGA.Visible = false;
            lnk_DeleteEOFile.Visible = true;
        }
        if (dt4.Rows.Count > 0)
        {
            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dt4.Rows[0]["DocFile"].ToString();
            //string myDocURL = "../writereaddata/" + dt4.Rows[0]["DocFile"].ToString();
            //End


            hypDocEUB.Visible = true;
            hypDocEUB.NavigateUrl = myDocURL;
            hypDocEUB.Attributes.Add("target", "_blank");
            inpFileEUBGA.Visible = false;
            RequiredFieldValidator2.Visible = false;
            RequiredFieldValidator2.Visible = false;
            btnAttachEUBGA.Visible = false;
            lnk_DeleteEUBFile.Visible = true;
        }

        if (dt5.Rows.Count > 0 && (rbtn_ReImp.Checked == true))
        {
            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dt5.Rows[0]["DocFile"].ToString();
            // string myDocURL = "../writereaddata/" + dt5.Rows[0]["DocFile"].ToString();
            //End

            hypRejLetter.Visible = true;
            hypRejLetter.NavigateUrl = myDocURL;
            hypRejLetter.Attributes.Add("target", "_blank");
            fileRejLetter.Visible = false;
            reqRejLetter.Visible = false;
            btnAttachRejLtr.Visible = false;
            linkDelRejLtr.Visible = true;
            td_Radio.Disabled = true;
            rbtn_Partial.Enabled = false;
            rbtn_Regular.Enabled = false;
            rbtn_ReImp.Enabled = false;

        }
    }
    void Bind_TempDetailsAfterAdd()
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (rbtn_ReImp.Checked == true)
            {

                tRReImport.Visible = true;
                trRejLetter.Visible = true;
            }
            client.Open();
            DataSet ds = client.GetTempDetails(IECODE.ToString(), Hdn_RefNo.Value);
            client.Close();

            GVProductGA.DataSource = ds;
            GVProductGA.DataBind();

            if (GVProductGA.Rows.Count > 0)
            {
                trAddGAprdHead.Visible = true;
                trAddGAprdValue.Visible = true;
                trAddGADetails.Visible = false;
            }
            else
            {
                trAddGAprdHead.Visible = false;
                trAddGAprdValue.Visible = false;
                trAddGADetails.Visible = true;
            }

            int Item = int.Parse(ds.Tables[5].Rows[0][0].ToString());

            hdnItemCodeGA.Value = Convert.ToString(Item + 1);
            //hdnItemCodeGA.Value = Convert.ToString(GVProductGA.Rows.Count + 1);
            Check_Radio();
            if (ds.Tables[0].Rows.Count > 0)
            {


                //rbtn_Partial.Visible = false;
                //rbtn_Regular.Visible = false;
                //rbtn_ReImp.Visible = false;
                td_Radio.Disabled = true;
                rbtn_Partial.Enabled = false;
                rbtn_Regular.Enabled = false;
                rbtn_ReImp.Enabled = false;
                //lblImpType.Visible = true;
                if (ds.Tables[0].Rows[0]["AppType"].ToString() == "G")
                {

                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    rbtn_Regular.Checked = true;

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "P")
                {

                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    rbtn_Partial.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "R")
                {

                    trBOEDetail.Visible = true;
                    trBOEAttach.Visible = true;
                    trEOAttach.Visible = true;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddGADetails.Visible = false;
                    rbtn_ReImp.Checked = true;
                    string reImpPurpose = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
                    string reImpVal = null;
                    foreach (ListItem list in drpReImpPurpose.Items)
                    {
                        if (reImpPurpose == list.Text)
                        {
                            reImpVal = list.Value;
                        }
                    }
                    drpReImpPurpose.SelectedValue = reImpVal;

                    txtReImportRsn.Text = ds.Tables[0].Rows[0]["ReImpReason"].ToString();
                }


                Check_Radio();
                lnkCancelGA.Visible = true;
            }
            else
            {
                //rbtn_Partial.Visible = true;
                //rbtn_Regular.Visible = true;
                //rbtn_ReImp.Visible = true;
                if (hypRejLetter.Visible == true)
                {
                    td_Radio.Disabled = true;
                    rbtn_Partial.Enabled = false;
                    rbtn_Regular.Enabled = false;
                    rbtn_ReImp.Enabled = false;
                    rbtn_ReImp.Checked = true;
                }
                //else
                //{
                //    td_Radio.Disabled = false;
                //    rbtn_Partial.Enabled = true;
                //    rbtn_Regular.Enabled = true;
                //    rbtn_ReImp.Enabled = true;
                //    rbtn_ReImp.Checked = false;
                //}

                trBOEDetail.Visible = true;
                trBOEAttach.Visible = true;
                trEOAttach.Visible = true;
                trAddGAprdHead.Visible = false;
                trAddGAprdValue.Visible = false;
                trAddGADetails.Visible = true;

                lnkCancelGA.Visible = false;

            }
            if (ds.Tables[1].Rows.Count > 0)
            {

                //ddlSourceCountry.SelectedValue = ds.Tables[1].Rows[0]["SourceCountry"].ToString();
                //txtIGMNo.Text = ds.Tables[1].Rows[0]["IGMNumber"].ToString();
                //txtConsDesc.Text = ds.Tables[1].Rows[0]["Description"].ToString();
                //txtImpDet.Text = ds.Tables[1].Rows[0]["PurposeRemark"].ToString();


                //drpdwn_Importpurpose.SelectedValue = ds.Tables[1].Rows[0]["ImportPurpose"].ToString();
                //drpdwn_PortofEntry.SelectedValue = ds.Tables[1].Rows[0]["PortofEntry"].ToString();
                //drpdwn_ModeofEntry.SelectedValue = ds.Tables[1].Rows[0]["ModeofEntry"].ToString();

                //txtPrefferedDate.Text = ds.Tables[1].Rows[0]["PS_DATE"].ToString();
                //drpTimegap.SelectedValue = ds.Tables[1].Rows[0]["PS_TIME"].ToString();
                //if (ds.Tables[0].Rows.Count > 0)
                //{

                //    txtBOEGA.Text = ds.Tables[0].Rows[0]["BillofEntry"].ToString();
                //    txtBOEDateGA.Text = ds.Tables[0].Rows[0]["BillofEntryDate1"].ToString();

                //}
            }

            if (ds.Tables[2].Rows.Count > 0 && (rbtn_Regular.Checked == true) && (rbtn_Partial.Checked == true) && (rbtn_ReImp.Checked == true))
            {
                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[2].Rows[0]["DocFile"].ToString();
                //  string myDocURL = "../writereaddata/" + ds.Tables[2].Rows[0]["DocFile"].ToString();
                //End

                hypDoc.Visible = true;

                //hypDoc.NavigateUrl = myDocURL;
                inpFileBOEGA.Visible = false;
                RequiredFieldValidator11.Visible = false;
                btnAttachBOEGA.Visible = false;
                lnk_DeleteFile.Visible = true;


            }

            if (ds.Tables[3].Rows.Count > 0 && (rbtn_Regular.Checked == true) && (rbtn_Partial.Checked == true) && (rbtn_ReImp.Checked == true))
            {
                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //End

                hypDocEO.Visible = true;
                //hypDocEO.NavigateUrl = myDocURL;
                inpFileEOGA.Visible = false;
                RequiredFieldValidator104.Visible = false;
                RequiredFieldValidator104.Visible = false;
                btnAttachEOGA.Visible = false;
                lnk_DeleteEOFile.Visible = true;

            }

            if (ds.Tables[4].Rows.Count > 0 && (rbtn_Regular.Checked == true) && (rbtn_Partial.Checked == true) && (rbtn_ReImp.Checked == true))
            {
                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
                //End

                hypDocEO.Visible = true;
                //hypDocEO.NavigateUrl = myDocURL;
                inpFileEOGA.Visible = false;
                RequiredFieldValidator104.Visible = false;
                RequiredFieldValidator104.Visible = false;
                btnAttachEOGA.Visible = false;
                lnk_DeleteEOFile.Visible = true;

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
    #region Bind Deails on Form
    void BindSourceCountry(DataTable dt1)
    {
        //Function to get country list : Created By Mukesh Kr.

        // code commented by Bhanu
        //DataTable dt = dt1;
        //DataRow dr = dt.NewRow();
        //dr[0] = "0";
        //dr[1] = "0";
        //dr[2] = "0";
        //dr[3] = "-Select-";
        //dt.Rows.InsertAt(dr, 0);
        //ddlSourceCountry.DataSource = dt

        ddlSourceCountry.DataSource = dt1;
        ddlSourceCountry.DataTextField = "Country_Name";
        ddlSourceCountry.DataValueField = "Country_Code";
        ddlSourceCountry.DataBind();
        ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));
        ddlSourceCountry.SelectedIndex = 0;


        lst_TransitCountry.DataSource = dt1;
        lst_TransitCountry.DataTextField = "Country_Name";
        lst_TransitCountry.DataValueField = "Country_Code";
        lst_TransitCountry.DataBind();
        lst_TransitCountry.Items.Insert(0, new ListItem("-Select-", "0"));
        lst_TransitCountry.SelectedIndex = 0;

        //DDL_COPMGA.DataSource = dt;
        DDL_COPMGA.DataSource = dt1;
        DDL_COPMGA.DataTextField = "Country_Name"; ;
        DDL_COPMGA.DataValueField = "Country_Code";
        DDL_COPMGA.DataBind();
        DDL_COPMGA.Items.Insert(0, new ListItem("-Select-", "0"));
        DDL_COPMGA.SelectedIndex = 0;


    }
    private void BindCntryOfOrigin(DataTable dtCntOrigin)
    {


    }
    void BindPortEntry(DataTable dt)
    {
        //Function to get Port list : Created By Mukesh Kr.
        drpdwn_PortofEntry.DataSource = dt;
        drpdwn_PortofEntry.DataTextField = "port_name";
        drpdwn_PortofEntry.DataValueField = "port_id";
        drpdwn_PortofEntry.DataBind();
        drpdwn_PortofEntry.Items.Insert(0, new ListItem("-Select-", "0"));
       // drpdwn_PortofEntry.SelectedItem.Value = "609";

    }
    void Import_Purpose(DataTable dt)
    {
        //Function to get Import Purpose List : Created By Mukesh Kr.

        drpdwn_Importpurpose.DataSource = dt;
        drpdwn_Importpurpose.DataTextField = "ImportPurpose";
        drpdwn_Importpurpose.DataValueField = "ImportPurpose";
        drpdwn_Importpurpose.DataBind();
        drpdwn_Importpurpose.Items.Insert(0, new ListItem("-Select-", "0"));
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
        drp_CFSMain.Items.Insert(0, new ListItem("-Select-", "0"));
        //****Added by jitendra as on 22.11.2014******
        ListItem itemToRemoveMain = drp_CFSMain.Items.FindByText("CFS Not Required");
        if (itemToRemoveMain != null)
        {
            drp_CFSMain.Items.Remove(itemToRemoveMain);
        }
        //End

        drpCFSGA.DataSource = dtCFS;
        drpCFSGA.DataTextField = "CFSName";
        drpCFSGA.DataValueField = "CFSId";
        drpCFSGA.DataBind();
        drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));
        //****Added by jitendra as on 22.11.2014******
        ListItem itemToRemoveGA = drpCFSGA.Items.FindByText("CFS Not Required");
        if (itemToRemoveGA != null)
        {
            drpCFSGA.Items.Remove(itemToRemoveGA);
        }
        //End
        if (rbtn_ReImp.Checked == true)
        {
            tRReImport.Visible = true;
            trRejLetter.Visible = true;
        }

    }

    void BindPortsCFSSelect(string port)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();


        DataSet ds = client.GetCFSLocation(port);
        client.Close();

        DataTable dtCFS = new DataTable();
        DataRow[] foundrow = ds.Tables[0].Select("PortID = '" + port + "'");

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
        drp_CFSMain.Items.Insert(0, new ListItem("-Select-", "0"));
        //****Added by jitendra as on 22.11.2014******
        ListItem itemToRemoveMain = drp_CFSMain.Items.FindByText("CFS Not Required");
        if (itemToRemoveMain != null)
        {
            drp_CFSMain.Items.Remove(itemToRemoveMain);
        }
        //End

        drpCFSGA.DataSource = dtCFS;
        drpCFSGA.DataTextField = "CFSName";
        drpCFSGA.DataValueField = "CFSId";
        drpCFSGA.DataBind();
        drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));
        //****Added by jitendra as on 22.11.2014******
        ListItem itemToRemoveGA = drpCFSGA.Items.FindByText("CFS Not Required");
        if (itemToRemoveGA != null)
        {
            drpCFSGA.Items.Remove(itemToRemoveGA);
        }
        //End
        if (rbtn_ReImp.Checked == true)
        {
            tRReImport.Visible = true;
            trRejLetter.Visible = true;
        }

    }

    void BindUnits(DataTable dt)
    {
        drpUnitGA.DataSource = dt;
        drpUnitGA.DataTextField = "Unit";
        drpUnitGA.DataValueField = "Unit";
        drpUnitGA.DataBind();
        drpUnitGA.Items.Insert(0, new ListItem("-Select-", "0"));

    }
    #endregion
    protected void lnkPrdAdd_OnClick(object sender, EventArgs e)
    {

        //****Added By Jitendra as on 16.02.2015*********************************//
        ViewState["UpdateFlag"] = "N";
        ViewState["CustomFlag"] = "";
        lnkAddGA.Text = "Add Product";
        EnableDisable_Control();

        //*******End************************************************************//
        LinkButton lnkPrdAd = (LinkButton)sender;//Gets id of the button clicked
        GridViewRow row1 = (GridViewRow)lnkPrdAd.NamingContainer;//get the gridview row of the button.


        //trAddBAPrdHead.Visible = false;
        //trAddBAPrdValue.Visible = false;
        //tblAddBADetails.Visible = false;
        //trAddGAprdHead.Visible = false;
        //trAddGAprdValue.Visible = false;

        trAddGADetails.Visible = true;
        trAddGADetails.Visible = true;
        txtHSCODEGA.Text = "";
        txtItemDescGA.Text = "";
        txtItemDescGA.Text = "";
        txtManufacturer.Text = "";
        txtQtyGA.Text = "";
        txtInvoiceGA.Text = "";
        //txtExRateGA.Text = "";
        txtNoofContGA.Text = "";
        txtManufacturerAddress.Text = "";
        Div1.Visible = false;

        // Added By Nandan Rai date (12/04/2016)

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
        // End Nandan Rai

        // Added By Nandan Rai date(27/05/2016) 
        CheckBox1.Checked = false;
        CheckBox3.Checked = false;
        DdlMan_month.Visible = false;
        DdlMan_Year.Visible = false;
        DdlBestMonth.Visible = false;
        DdlBestYear.Visible = false;
        DdlMan_month.SelectedIndex = 0;
        DdlMan_Year.SelectedIndex = 0;
        DdlBestMonth.SelectedIndex = 0;
        DdlBestYear.SelectedIndex = 0;
        txtManfDate.Visible = true;
        txtBBDate.Visible = true;
        txtManfDate.Text = "";
        txtBBDate.Text = "";

        txtInvoiceNo.Text = "";
        txtInvoiceDate.Text = "";
        txtInvoiceGA.Text = "";
        txtPermitNo.Text = "";
        txtpermitDate.Text = "";
        txtdescofanimal.Text = "";
        txtScientificName.Text = "";
        txtGross.Text = "";
        flp_certification.Visible = true;
        btn_AttachCertification.Visible = true;
        lnk_removecertification.Visible = false;
        hlnk_viewcertification.Visible = false;
        lblMessageGA.Text = "";
        lblprderror.Visible = false;
        Div1.Visible = false;
        DDL_COPMGA.SelectedIndex = 0;
        txt_ItemDBOE.Text = "";

        //  End Nandan Rai
    }
    protected void btnAttach_Click(object sender, EventArgs e)
    {
        lblErrBOEAttGA.Visible = false;
        lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {

            if ((inpFileBOEGA.FileName == ""))
            {
                //lblAppMsg.Text = "Error - a file name must be specified.";
                //Select File to Attach
                lblErrBOEAttGA.Text = "Please Select File to Attach";
                lblErrBOEAttGA.Visible = true;
                return;
            }
            else
            {
                int fileBOESize = inpFileBOEGA.PostedFile.ContentLength;
                if (fileBOESize > 8388608)
                {
                    lblErrBOEAttGA.Text = "File size exceeds 8 MB ";
                    lblErrBOEAttGA.Visible = true;
                    revd.Visible = false;
                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileBOEGA.PostedFile.FileName));
                //string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                //**************By jitendra as  on 15-01-2015************************//

                string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileBOEGA, fileName);
                Session["BOEDocFile"] = fileName;
                //inpFileBOEGA.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//

                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();

                int count = inpFileBOEGA.PostedFile.FileName.ToString().Split('.').Length - 1;
                if (count > 1)
                {
                    // Display error message to prevent double extension...  
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded.')", true);
                }
                else if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    Session["BOEDocFile"] = null;
                    if (File.Exists(PathF1))
                    {
                        Session["BOEDocFile"] = null;
                        File.Delete(PathF1);
                        lblErrBOEAttGA.Visible = true;
                        lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("0", "Bill of Entry", fileName, IECODE.ToString(), "", Hdn_RefNo.Value, "", "");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = fileName;
                    Session["BillEntry"] = myDocURL;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypDoc.Visible = true;
                    //hypDoc.NavigateUrl = myDocURL;
                    //hypDoc.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    inpFileBOEGA.Visible = false;
                    RequiredFieldValidator11.Visible = false;
                    btnAttachBOEGA.Visible = false;
                    lnk_DeleteFile.Visible = true;
                    Bind_TempDetailsAfterAdd();

                    RequiredFieldValidator11.Visible = false;
                    revd.Visible = false;

                }

                //******************END**********************************************//


            }
            Check_Radio();
            PrintGridHeader();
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

        //Finds the controls in the gridview row.

    }
    protected void btnAttachEOGA_Click(object sender, EventArgs e)
    {
        lblErrBOEAttGA.Visible = false;
        lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            if ((inpFileEOGA.FileName == ""))
            {
                //lblAppMsg.Text = "Error - a file name must be specified.";
                lblErrEOAttGA.Text = "Please Select File to Attach";
                lblErrEOAttGA.Visible = true;
                return;
            }
            else
            {
                int fileEOGSize = inpFileEOGA.PostedFile.ContentLength;
                if (fileEOGSize > 8388608)
                {
                    lblErrEOAttGA.Text = "File size exceeds  8 MB ";
                    lblErrEOAttGA.Visible = true;
                    RegularExpressionValidator102.Visible = false;
                    return;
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
                //*********************End*****************************************//
                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEOGA, fileName);
                //inpFileEOGA.PostedFile.SaveAs(path + "\\" + fileName);



                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                int count = inpFileEOGA.PostedFile.FileName.ToString().Split('.').Length - 1;
                if (count > 1)
                {
                    // Display error message to prevent double extension...  
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded.')", true);
                }
                else if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblErrEOAttGA.Visible = true;
                        lblErrEOAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("1", "Examination Order", fileName, IECODE.ToString(), "", Hdn_RefNo.Value, "", "");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = fileName;
                    Session["ExaminationOrder"] = fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End
                    hypDocEO.Visible = true;
                    //hypDocEO.OnClientClick =myDocURL;
                    //hypDocEO.Attributes.Add("href", "javascript:void(0);");
                    //hypDocEO.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    inpFileEOGA.Visible = false;
                    RequiredFieldValidator104.Visible = false;
                    RegularExpressionValidator102.Visible = false;
                    btnAttachEOGA.Visible = false;
                    lnk_DeleteEOFile.Visible = true;
                    Bind_TempDetailsAfterAdd();
                }



            }
            PrintGridHeader();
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

        //Finds the controls in the gridview row.

    }
    protected void btnAttachEUBGA_Click(object sender, EventArgs e)
    {
        lblErrBOEAttGA.Visible = false;
        lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            if ((inpFileEUBGA.FileName == ""))
            {
                //lblAppMsg.Text = "Error - a file name must be specified.";
                lblErrEUBAttGA.Text = "Please Select File to Attach";
                lblErrEUBAttGA.Visible = true;
                return;
            }
            else
            {
                int fileEUGSize = inpFileEUBGA.PostedFile.ContentLength;
                if (fileEUGSize > 3145728)
                {
                    lblErrEUBAttGA.Text = "File size exceeds  3 MB ";
                    lblErrEUBAttGA.Visible = true;
                    RegularExpressionValidator1.Visible = false;
                    return;
                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileEUBGA.PostedFile.FileName));
                //string fileName = "AppDocs/EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEUBGA, fileName);
                //inpFileEUBGA.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//

                // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                int count = Session["Path1"].ToString().Split('.').Length - 1;
                if (count > 1)
                {
                    // Display error message to prevent double extension...  
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded');", true);

                }
                else if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        lblErrEUBAttGA.Visible = true;
                        lblErrEUBAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_BOE_DocumentDetails("8", "End Usage Bond", fileName, IECODE.ToString(), "", Hdn_RefNo.Value, "", "");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End
                    hypDocEUB.Visible = true;
                    hypDocEUB.NavigateUrl = myDocURL;
                    //hypDocEUB.Attributes.Add("href", "javascript:void(0);");
                    //hypDocEUB.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    inpFileEUBGA.Visible = false;
                    RequiredFieldValidator2.Visible = false;
                    RegularExpressionValidator1.Visible = false;
                    btnAttachEUBGA.Visible = false;
                    lnk_DeleteEUBFile.Visible = true;
                    Bind_TempDetailsAfterAdd();
                }


            }
            PrintGridHeader();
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

        //Finds the controls in the gridview row.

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
    protected void lnkAddGA_Click(object sender, EventArgs e)
    {

        //****************Added By Jitendra as on 16.02.205***********************//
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
                lblMessageGA.Text = "Please Attached Correct Certification of Analysis File.";
                return;
            }
            else
            {
                Div1.Visible = false;
                lblMessageGA.Text = "";
            }
        }

        if (ValidateProductsDetailsForGenaralApplication())
        {

            InsertTempProductDetailsForGeneralApp();
            Bind_TempDetailsAfterAdd();
            txtHSCODEGA.Text = "";
            txtQtyGA.Text = "";
            drpUnitGA.SelectedIndex = 0;
            txtItemDescGA.Text = "";
            txtNoofContGA.Text = "";
            drpCFSGA.SelectedIndex = 0;
            trAddGADetails.Visible = false;
            trAddGAprdHead.Visible = true;
            trAddGAprdValue.Visible = true;
            GVProductGA.Visible = true;
            lblAppMsg.Text = "";
            txt_NFPkgsGA.Text = "";
            txt_TFPkgGA.Text = "";
            txtExpDetails.Text = "";
            txtManufacturer.Text = "";
            txtItemDescGA.Text = "";
            txtNoofContGA.Text = "";
            txt_NFPkgsGA.Text = "";
            txt_TFPkgGA.Text = "";
            drpCFSGA.SelectedIndex = 0;
            //tblAddBADetails.Visible = false;
            txt_ItemDBOE.Text = "";
            txtInvoiceNo.Text = "";
            txtInvoiceDate.Text = "";
            txtInvoiceGA.Text = "";
            txtPermitNo.Text = "";
            txtpermitDate.Text = "";
            txtdescofanimal.Text = "";
            txtScientificName.Text = "";
            txtGross.Text = "";
            txt_ItemDBOE.Text = "";
            flp_certification.Visible = true;
            btn_AttachCertification.Visible = true;
            lnk_removecertification.Visible = false;
            hlnk_viewcertification.Visible = false;
            lblMessageGA.Text = "";
            lblprderror.Visible = false;
            Div1.Visible = false;
            DDL_COPMGA.SelectedIndex = 0;

        }
        PrintGridHeader();
        ShowHideAddbtn();
    }

    bool CheckCustomBOE()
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
        txtHSCODEGA.Text = "";
        txtQtyGA.Text = "";
        drpUnitGA.SelectedIndex = 0;
        txtItemDescGA.Text = "";
        txtNoofContGA.Text = "";
        drpCFSGA.SelectedIndex = 0;
        trAddGADetails.Visible = false;
        txt_NFPkgsGA.Text = "";
        txt_TFPkgGA.Text = "";
        txtExpDetails.Text = "";
        txtManufacturer.Text = "";
        PrintGridHeader();
    }
    bool ValidateProductsDetailsForGenaralApplication()
    {
        bool flag = true;
        if (txtHSCODEGA.Text == "")
        {
            flag = false;
        }
        else
            //lblHSCODEErr.Visible = false;
            if (txtQtyGA.Text.Trim() == "")
            {
                Label8.Visible = true;
                flag = false;
            }
            else
            {
                if (!IsNumberValidated(txtQtyGA.Text))
                {
                    Label8.Visible = true;
                    flag = false;
                }
                else
                    Label8.Visible = false;
            }
        //if (drpUnitGA.SelectedIndex == 0)
        //{
        //    //lblUnitErr.Visible = true;
        //    flag = false;
        //}
        //else
        //    //lblUnitErr.Visible = false;
        //    if (txtItemDescGA.Text.Trim() == "")
        //    {
        //        //lblErrItemDescGA.Visible = true;
        //        flag = false;
        //    }
        //    else
        //        //lblErrItemDescGA.Visible = false;
        //        if (txtNoofContGA.Text.Trim() == "")
        //        {
        //            //lblNoofContErr.Visible = true;
        //            flag = false;
        //        }
        //        else
        //        {
        //            //lblNoofContErr.Visible = false;
        //        }
        if (drpCFSGA.SelectedIndex == 0)
        {
            Label12.Visible = true;
            flag = false;
        }
        else
            Label12.Visible = false;


        lbl_ERSCGA.Text = "";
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
                // if (flag1 == false || flag2 == false || s.Length < 11)
                // {
                //  lbl_error.Text = "One Of the container ID is in not correct format. Container ID should be like abcd1234567 format";
                //  lbl_error.Visible = true;
                //  flag = false;
                // }
                // else
                //{
                //  lbl_error.Visible = false;
                // }
            }
        }
        if (ViewState["UpdateFlag"].ToString() == "N")
        {
            if (ItemAlreadyAdded())
            {
                flag = false;
                lblprderror.Text = "Item Alredy Added.";
                Div1.Visible = true;
            }
            else
            {
                Div1.Visible = false;
            }
        }
        if (txtHSCODEGA.Text != "")
        {

            if (!CheckProductsFromProductMaster(txtHSCODEGA.Text.Substring(0, 8)))
            {
                flag = false;
                lblMessageGA.Text = "Product doesn't exists.";
                MP_HSCode_Confirmation.Show();
            }
        }
        else
        {
            flag = false;
            lblMessageGA.Text = "Please Enter HSCode";
        }
        return flag;
    }
    bool ItemAlreadyAdded()
    {
        bool flag = false;
        foreach (GridViewRow row in GVProductGA.Rows)
        {
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnCtnr = (HiddenField)row.FindControl("hdnCtnr");
            if (hdnItem.Value.Trim() == txtItemDescGA.Text.Trim() && hdnCtnr.Value.Trim() == txtNoofContGA.Text.Trim())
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
            lblImpTypeHead.Visible = true;
            //lblImpTypeHead1.Visible = true;
            txtImpDet.Visible = true;
        }
        else
        {
            lblImpTypeHead.Visible = false;
            //lblImpTypeHead1.Visible = false;
            txtImpDet.Visible = false;
        }
    }
    protected void drpdwn_Importpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        PrintGridHeader();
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
        lblImpTypeHead.Visible = false;
        txtImpDet.Visible = false;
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
                client.DeleteTempProductForGeneralApp(IECODE.ToString(), hdnProduct.Value, hdnItemCode.Value, Hdn_RefNo.Value);
                client.Close();
                Bind_TempDetailsAfterAdd();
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
            client.DeleteTempProductForGeneralApp(IECODE.ToString(), hdnProduct.Value, hdnItemCode.Value, Hdn_RefNo.Value);
            client.Delete_TempProductDocument(IECODE.ToString(), Hdn_RefNo.Value, hdnItemCode.Value);
            client.Close();
            Bind_TempDetailsAfterAdd();
            // ********  New Add date (03/02/106)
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

            // Added By Nandan Rai date(27/05/2016) 
            CheckBox1.Checked = false;
            CheckBox3.Checked = false;
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
            DdlBestMonth.Visible = false;
            DdlBestYear.Visible = false;

            DdlMan_month.SelectedIndex = 0;
            DdlMan_Year.SelectedIndex = 0;
            DdlBestMonth.SelectedIndex = 0;
            DdlBestYear.SelectedIndex = 0;
            txtManfDate.Visible = true;
            txtBBDate.Visible = true;

            txtManfDate.Text = "";
            txtBBDate.Text = "";
            //  End Nandan Rai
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
    void DeleteBillofEntry()
    {

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            client.Delete_BOE_TempDocumentDetails(IECODE.ToString(), Hdn_RefNo.Value);
            hypDoc.Visible = false;
            inpFileBOEGA.Visible = true;
            RequiredFieldValidator11.Visible = true;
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

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            client.Delete_EO_TempDocumentDetails(IECODE.ToString(), Hdn_RefNo.Value);
            hypDocEO.Visible = false;
            inpFileEOGA.Visible = true;
            RequiredFieldValidator104.Visible = true;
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

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            client.Delete_EUB_TempDocumentDetails(IECODE.ToString(), Hdn_RefNo.Value);
            hypDocEUB.Visible = false;
            inpFileEUBGA.Visible = true;
            RequiredFieldValidator2.Visible = true;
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

            hypBOE.Visible = true;
            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            // string myDocURL = "../writereaddata/" + hdnDocFile.Value;
            //End

            hypBOE.NavigateUrl = myDocURL;
            //hypBOE.Attributes.Add("href", "javascript:void(0);");
            //hypBOE.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
        }
    }
    protected void txtHSCODEGA_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            string HSDesc;
            Check_Radio();
            client.Open();
            string s = txtHSCODEGA.Text;
            if (s.Length > 8)
            {
                s = txtHSCODEGA.Text.Substring(0, 8);
            }

            HSDesc = client.BindItemDescByHSCODE(s);
            if (HSDesc != "" && HSDesc != null)
            {
                txtItemDescGA.Text = HSDesc;
            }
            else
            {
                MP_HSCode_Confirmation.Show();
            }

            //client.Open();
            //string s = txtHSCODEGA.Text;
            //if (s.Length > 8)
            //{
            //    s = txtHSCODEGA.Text.Substring(0, 8);
            //}
            ////txtItemDescGA.Text = client.BindItemDescByHSCODE(s);
            //txtItemDescGA.Text = client.BindItemDescByHSCODE(s);
            //client.Close();

            //********************Added By Jitendra as on 26.10.2015****************************************//
            //if (txtHSCODEGA.Text == "08081000" && drpdwn_PortofEntry.SelectedValue =="501")
            //{
            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('As per DGFT notification no. 21/2015/2020 dated 14th September 2015 and subsequent direction from the Hon’ble High Court of Kerala in this regard, import of Apples will be allowed only through Nhava Sheva Port and Cochin Port.')", true);
            //txtHSCODEGA.Text = ""; lbl_Desc.Text = "";
            //txtHSCODEGA.Focus();
            //}
            //*****************************End***************************************************************//
            PrintGridHeader();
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
        triskachabi.Visible = true;
        ddlIsKacha.ClearSelection();
        tRReImport.Visible = false;
        trRejLetter.Visible = false;
        trAddGADetails.Visible = true;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        lblCntHeader.Text = "Container IDs";
        lblImpType.Text = "Selected Import Type is Regular or Containerized (FCL) Import";
        RemoveIndiaCountry();
    }
    protected void rbtn_ReImp_CheckedChanged(object sender, EventArgs e)
    {
        triskachabi.Visible = false;
        tRReImport.Visible = true;
        trRejLetter.Visible = true;
        trAddGADetails.Visible = true;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        lblCntHeader.Text = "Container IDs";
        lblImpType.Text = "Selected Import Type is Re-Import";
        RemoveIndiaCountry();
    }
    protected void rbtn_Partial_CheckedChanged(object sender, EventArgs e)
    {
        triskachabi.Visible = false;
        tRReImport.Visible = false;
        trRejLetter.Visible = false;
        trBOEDetail.Visible = true;
        trBOEAttach.Visible = true;
        trEOAttach.Visible = true;
        lblCntHeader.Text = "Container Details";
        lblImpType.Text = "Selected Import Type is Partial Import";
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
                int i = client.DeleteCHARepresentative(CHA_Auth_Person, IECODE.ToString(), Hdn_RefNo.Value);
                client.Close();
                BindIMPRepresentative();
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

            //by vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + idProof.Value;
            //string myDocURL = "../writereaddata/" + idProof.Value;
            //End

            hypView.NavigateUrl = myDocURL;
            hypView.Attributes.Add("target", "_blank");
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
            if (rbtn_ReImp.Checked == true)
            {
                tRReImport.Visible = true;
                trRejLetter.Visible = true;
            }
            TextBox txtRepName = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepName");
            TextBox txtRepDesignation = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepDesignation");
            TextBox txtRepAddress = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepAddress");
            TextBox txtRepMobile = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepMobile");
            //FileUpload fuPhotoIDProof = (FileUpload)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");
            HtmlInputFile fuPhotoIDProof = (HtmlInputFile)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");
            //DataTableAOPerson.Rows.Add(Cha_licenceNo, Cha_AuthID, txtAOName.Text, txtAODesignation.Text, txtAOEmail.Text, txtAOMobile.Text, txtAOCity.Text, Port.ToString(), PortValue.ToString());
            //GVCHARepresentative.DataSource = DataTableAOPerson;
            //GVCHARepresentative.DataBind();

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
                //string fileName = "UserImage/" + doc_ID + Path.GetFileName(fuPhotoIDProof.PostedFile.FileName);

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = doc_ID + Path.GetFileName(fuPhotoIDProof.PostedFile.FileName);
                string FilePath = "UserImage" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Html_Doc_Save(fuPhotoIDProof, fileName);
                //fuPhotoIDProof.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                int fileSzEOG = fuPhotoIDProof.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    //lblRejLtrMsg.Visible = true;
                    //lblRejLtrMsg.Text = "File size exceeds  3 MB";
                    return;
                }
                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        fuPhotoIDProof.Visible = true;
                        lblCHARepresentative.Visible = true;
                        lblCHARepresentative.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_CHARepresentative(IECODE.ToString(), txtRepName.Text, txtRepAddress.Text.Replace("'", ""), txtRepMobile.Text, txtRepDesignation.Text, fileName, Hdn_RefNo.Value);
                    client.Close();

                    BindIMPRepresentative();
                }

            }
            PrintGridHeader();
            txtRepName.Focus();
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

        //Check_Radio();
    }
    void BindIMPRepresentative()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            DataTable dtAOPerson = new DataTable();


            client.Open();
            DataSet ds = client.BindCHARepresentative(IECODE.ToString(), Hdn_RefNo.Value);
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
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        //try
        //{

        //    TextBox txtRepNam = (TextBox)sender;


        //    client.Open();
        //    DataSet ds = client.BindReprsentative(txtRepNam.Text, IECODE.ToString());
        //    TextBox txtRepDesignation = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepDesignation");
        //    TextBox txtRepAddress = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepAddress");
        //    TextBox txtRepMobile = (TextBox)GVCHARepresentative.FooterRow.FindControl("txtRepMobile");

        //    HtmlInputFile fuPhotoIDProof = (HtmlInputFile)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");

        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        client.insert_CHARepresentative(IECODE.ToString(), txtRepNam.Text, ds.Tables[0].Rows[0]["Address"].ToString(), ds.Tables[0].Rows[0]["ContactNos"].ToString(), ds.Tables[0].Rows[0]["Designation"].ToString(), ds.Tables[0].Rows[0]["RepIDProof"].ToString(), Hdn_RefNo.Value);

        //        BindIMPRepresentative();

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
    protected void GV_Document_DataBound(object sender, EventArgs e)
    {
        GridView GV_Document = (GridView)sender;
        #region Merge Cell
        for (int rowIndex = GV_Document.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {


            GridViewRow DL_Row = GV_Document.Rows[rowIndex];
            GridViewRow DL_PreviousRow = GV_Document.Rows[rowIndex + 1];
            if (DL_Row.Cells[0].Text == DL_PreviousRow.Cells[0].Text)
            {
                if (DL_PreviousRow.Cells[0].RowSpan < 2)
                {
                    DL_Row.Cells[0].RowSpan = 2;
                    DL_Row.Cells[1].RowSpan = 2;
                    DL_Row.Cells[3].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
                    DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
                    DL_Row.Cells[3].RowSpan = DL_PreviousRow.Cells[3].RowSpan + 1;
                }

                DL_PreviousRow.Cells[0].Visible = false;
                DL_PreviousRow.Cells[1].Visible = false;
                DL_PreviousRow.Cells[3].Visible = false;


                //if (DL_PreviousRow.Cells[2].RowSpan < 2)
                //{
                //    DL_Row.Cells[2].RowSpan = 2;
                //}
                //else
                //{
                //    DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
                //}
                //DL_PreviousRow.Cells[2].Visible = false;

            }

        }



        #endregion
    }
    string previousCat = "";
    int firstRow = -1;
    int previousRowIndex = 0;
    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            LinkButton hypDoc = (LinkButton)e.Row.FindControl("hypDoc");
            HyperLink hypcomDoc = (HyperLink)e.Row.FindControl("hypComDoc");
            LinkButton lnkComDoc = (LinkButton)e.Row.FindControl("lnkComDoc");
            HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            Button btnAttach = (Button)e.Row.FindControl("btnAttach");
            LinkButton lnk_removeFile = (LinkButton)e.Row.FindControl("lnk_removeFile");
            HiddenField DocID = (HiddenField)e.Row.FindControl("hdnDocID");
            Label lblDoc = (Label)e.Row.FindControl("lblDoc");
            HiddenField hdnTempDoc = (HiddenField)e.Row.FindControl("hdnTempDoc");
            HiddenField hdnComDoc = (HiddenField)e.Row.FindControl("hdnCommonDoc");
            HiddenField hdnTotComDoc = (HiddenField)e.Row.FindControl("hdnTotComDoc");
            HiddenField hdnComDocFile = (HiddenField)e.Row.FindControl("hdnComDocFile");
            Label lbl_Type = (Label)e.Row.FindControl("lbl_Type");
            Label lblDocName = (Label)e.Row.FindControl("lblDocName");
            Label lblStarMsg = (Label)e.Row.FindControl("lblCompMsg");
            e.Row.Cells[0].Visible = false;
            //int countComDoc = 0;
            //********jitendra as on 25.04.2015****************************************//
            HyperLink HypDocFormate = (HyperLink)e.Row.FindControl("HypDocFormate");
            HiddenField hdnDocUrl = (HiddenField)e.Row.FindControl("hdnDocUrl");
            //******************End******************************************************//
            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {
                lblDoc.Visible = false;
                hypDoc.Visible = false;
                //lnk_DeleteFile.Visible = false;
                lnkComDoc.Visible = false;
                btnAttach.Visible = false;
                inpFile.Visible = false;
                e.Row.Cells[1].ColumnSpan = 3;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;

                if (DocID.Value == "100")
                {
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    e.Row.Cells[1].Text = "Mandatory Document(s) As Applicable ";

                }
                if (DocID.Value == "101")
                {
                    e.Row.Cells[1].Text = "Mandatory Document(s) ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                }
                if (DocID.Value == "102")
                {
                    e.Row.Cells[1].Text = "OR (Either DGFT License OR FSSAI License/Acknowledgement Receipt)";
                    e.Row.Cells[1].Style.Add("text-align", "center");
                }
                //********jitendra as on 25.04.2015****************************************//
                if (DocID.Value == "103")
                {
                    e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }
                //***********************end*******************************************//
                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }

            else
            {
                //  Added By Nandan Rai Date (03/06/2016) for download single window
                if (Session["SW"].ToString() != "Y")
                {
                    if (DocID.Value == "23")
                    {
                        lblDocName.Text = "Declarations BoE has not been reffered on SW (Declaration required to be in company letter head)";
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                }
                //  End Nandan Rai
                if (hdnComDoc.Value == "Y")
                {
                    //lblDocName.Text = lblDocName.Text + " " + "(C)";

                    lbl_Type.Text = "(C)";
                    lnk_removeFile.Visible = false;
                    hypDoc.Visible = false;

                    if (hdnTempDoc.Value != "")
                    {
                        lblDoc.Visible = false;
                    }
                    //if (DocID.Value == "2" || DocID.Value == "28")
                    //{
                    //    lblStarMsg.Visible = true;
                    //}
                    if (hdnTotComDoc.Value != "0")
                    {
                        //hypDoc.NavigateUrl = "";

                        if (hdnComDocFile.Value != "")
                        {
                            hypDoc.Visible = true;
                            hypDoc.Text = "View Document";
                            hypDoc.ToolTip = "Clicke here to view the uploaded file";
                            //by vaseem on 23-12-2013
                            //hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnComDocFile.Value;
                            //hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;
                            //End

                            lnk_removeFile.Visible = true;
                            lnk_removeFile.Text = "||Detach";
                            lblDoc.Visible = false;
                            //countComDoc += 1;
                            if (ViewState["totComDoc"] == null)
                            {
                                ViewState["totComDoc"] = "0";
                            }
                            ViewState["totComDoc"] = int.Parse(ViewState["totComDoc"].ToString()) + 1;
                        }

                        if (commonDocId != DocID.Value)
                        {
                            lnkComDoc.Visible = true;
                            lnkComDoc.Text = "Select Document from Briefcase";
                            lnkComDoc.ToolTip = "'" + hdnTotComDoc.Value + "' Documents available Click here to choose the Document from the Briercase";
                            lnkComDoc.Style.Add("cursor", "pointer");
                            lnkComDoc.Style.Add("color", "green");
                            commonDocId = DocID.Value;
                        }

                    }

                    else
                    {
                        hypDoc.Visible = false;
                        lblDoc.Visible = true;
                        lnkComDoc.Visible = false;
                    }

                }

                else
                {
                    //lblDocName.Text = lblDocName.Text + " " + "(N)";
                    //********jitendra as on 25.04.2015****************************************//
                    if (ViewState["DocID"].ToString() == "103")
                    {
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                    //**************************End********************************************//
                    lbl_Type.Text = "(N)";
                    if (DocID.Value == "10")
                    {
                        lblStarMsg.Visible = true;
                    }
                    hypDoc.Visible = false;
                    lnkComDoc.Visible = false;
                    lblDoc.Visible = true;
                    if (hdnTempDoc.Value != "")
                    {
                        lblDoc.Visible = false;
                        hypDoc.Visible = true;
                        //by vaseem on 23-12-2013
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                        //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                        //End

                        //hypDoc.NavigateUrl = myDocURL;
                        lnk_removeFile.Visible = true;
                        lnk_removeFile.Text = "||Remove File";
                    }

                }
            }
            //end of main if else

        }
    }
    protected void btnAttach1_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            PrintGridHeader();
            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.
            Label lblErrDocument= (Label)itm.FindControl("lblErrDocument");
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
            HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            HiddenField hypDoc = (HiddenField)itm.FindControl("hdnDocFile");
            HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");

            if ((inpFile.PostedFile.FileName == ""))
            {
                //lblAppMsg.Text = "Error - a file name must be specified.";
                //TR_gridUpload.Visible = true;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Select File to Upload.')", true);

            }
            else
            {
                int fileSize = inpFile.PostedFile.ContentLength;
                if (fileSize > 8388608)
                {
                    ER.Visible = true;
                    lblAppMsg.Text = "File size exceeds 8 MB";

                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                int count = inpFile.PostedFile.FileName.ToString().Split('.').Length - 1;
                if (count > 1)
                {
                    // Display error message to prevent double extension...  
                    // Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded');", true);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded.')", true);
                }
                else if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblErrDocument.Visible = true;
                        lblErrDocument.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, IECODE.ToString(), IECODE.ToString(), hdnCommonDoc.Value, Hdn_RefNo.Value);
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Session["DocumentGrid"] = myDocURL;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypDoc.Visible = true;
                    //hypDoc.NavigateUrl = myDocURL;
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    //hypDoc.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();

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
    void bind_Documents()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            client.Open();
            DataSet ds = client.GetDocsDetails(IECODE.ToString(), Hdn_RefNo.Value);
            client.Close();

            //**********Jitendra as on 19.05.2015************//
            int ival1 = 0;
            DataTable dt1 = ds.Tables[0];
            foreach (DataRow drr in dt1.Rows)
            {
                ival1 += 1;
                if (drr["DocID"].ToString() == "11")
                {
                    break;
                }
            }
          //  DataRow dr = ds.Tables[0].NewRow();
          //  dr["DocID"] = "100";
          ////  ds.Tables[0].Rows.InsertAt(dr, ival1 - 1);
          //  //**********End************************************//

          //  DataRow dr1 = ds.Tables[0].NewRow();
          //  dr1["DocID"] = "101";
          ////  ds.Tables[0].Rows.InsertAt(dr1, 0);
          //  DataRow dr2 = ds.Tables[0].NewRow();
          //  dr2["DocID"] = "102";
          // // ds.Tables[0].Rows.InsertAt(dr2, 2);

          //  //*********Added By Jitendra as on 25.04.2015******//

          //  int ival = 0;
          //  DataTable dt = ds.Tables[0];
          //  foreach (DataRow drr in dt.Rows)
          //  {
          //      ival += 1;
          //      if (drr["DocID"].ToString() == "30")
          //      {
          //          break;
          //      }
          //  }
          //  DataRow dr3 = ds.Tables[0].NewRow();
          //  dr3["DocID"] = "103";
          //  ds.Tables[0].Rows.InsertAt(dr3, ival - 1);
            ViewState["DocID"] = "0";
            //**********End**********************************//

            DataView dv = new DataView(ds.Tables[0]);
            //dv.Sort = "DocID";
            GV_Document.DataSource = dv;
            GV_Document.DataBind();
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
    void PrintGridHeader()
    {
        foreach (GridViewRow row in GV_Document.Rows)
        {
            HiddenField DocID = (HiddenField)row.FindControl("hdnDocID");


            Label lblStarMsg = (Label)row.FindControl("lblCompMsg");
            row.Cells[0].Visible = false;
            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {

                if (DocID.Value == "100")
                {
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                    row.Cells[1].Text = "Mandatory Document(s) As Applicable ";

                }
                if (DocID.Value == "101")
                {
                    row.Cells[1].Text = "Mandatory Document(s) ";
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                }
                if (DocID.Value == "102")
                {
                    row.Cells[1].Text = "OR (Either DGFT License OR FSSAI License/Acknowledgement Receipt)";
                }
                if (DocID.Value == "103")
                {
                    row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }

                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }
        }
    }
    void bind_Documents(DataTable dt)
    {
        //**********Jitendra as on 19.05.2015************//
        int ival1 = 0;
        foreach (DataRow drr in dt.Rows)
        {
            ival1 += 1;
            if (drr["DocID"].ToString() == "11")
            {
                break;
            }
        }
        DataRow dr = dt.NewRow();
        dr["DocID"] = "100";
       // dt.Rows.InsertAt(dr, ival1 - 1);
        //**********End************************************//
        DataRow dr1 = dt.NewRow();
        dr1["DocID"] = "101";
       // dt.Rows.InsertAt(dr1, 0);
        DataRow dr2 = dt.NewRow();
        dr2["DocID"] = "102";
       // dt.Rows.InsertAt(dr2, 2);
        //*****Jitendra as on 25.04.2015
        int ival = 0;

        foreach (DataRow drr in dt.Rows)
        {
            ival += 1;
            if (drr["DocID"].ToString() == "30")
            {
                break;
            }
        }
        DataRow dr3 = dt.NewRow();
        dr3["DocID"] = "103";
      //  dt.Rows.InsertAt(dr3, ival - 1);
        ViewState["DocID"] = "0";
        //******End**********************//
        DataView dv = new DataView(dt);
        //dv.Sort = "DocID ASC";
        GV_Document.DataSource = dv;
        GV_Document.DataBind();
        Check_Radio();
    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MP_HSCode_Confirmation.Hide();
        // cerated  by nandan rai created by nandan rai(21/08/2015)
        txtHSCODEGA.Text = string.Empty;
        txtItemDescGA.Text = string.Empty;
        // end nandan rai


    }
    protected void BtnGo_Click(object sender, EventArgs e)
    {
        Check_Radio();
        Session["HSCodeTempApp"] = txtHSCODEGA.Text;
        Session["HSCodeTempDesc"] = "";

        try
        {
            Response.Redirect("../CHA/HSCode_Approval.aspx");
        }
        catch (Exception)
        {
            lblAppMsg.Text = "Error Occurred Details NOT saved : Try again later, If the problem persists contact programm vendor";

        }

    }
    protected void lnk_removeFile_Click(object sender, EventArgs e)
    {

        //string createdBy = Session["USERID"].ToString();
        //string LicenseNo = Session["LicenseNo"].ToString();
        LinkButton lnk_removeFile = (LinkButton)sender;
        GridViewRow itm = (GridViewRow)lnk_removeFile.NamingContainer;
        HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
        HiddenField DocFile = (HiddenField)itm.FindControl("hdnDocFile");
        HiddenField fileUploadDt = (HiddenField)itm.FindControl("hdnFileUploadDt");
        HiddenField comDocFile = (HiddenField)itm.FindControl("hdnComDocFile");
        //CHAClient client = new CHAClient();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            //myProp.CreatedBy = Session["USERID"].ToString();
            myProp.DocId = Convert.ToInt32(DocID.Value);
            //GetRefNo();
            myProp.ConRefNo = Hdn_RefNo.Value;
            myProp.UploadedBy = Session["USERID"].ToString();
            if (lnk_removeFile.Text == "||Detach")
            {

                myProp.DocFile = comDocFile.Value;
                myProp.QType = "4";
                //myProp.FileUploadDt = fileUploadDt.Value;
                int returnVal = client.DeleteDocument(myProp);
                if (returnVal == 1)
                {
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    bind_Documents();

                }

            }
            else
            {
                // int i = client.DeleteDocument(LicenseNo, DocID.Value, DocFile.Value);
                myProp.DocFile = DocFile.Value;
                myProp.QType = "3";
                //by vaseem on 23-12-2013
                string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + DocFile.Value;
                //string filePath = "../writereaddata/" + DocFile.Value;
                //End

                client.Open();
                int returnVal = client.DeleteDocument(myProp);
                client.Close();
                if (returnVal == 1)
                {
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    if (File.Exists(filePath))
                    {
                        //Deltes the file from the Physical path on the server
                        File.Delete(filePath);

                    }
                    bind_Documents();

                }


            }

            PrintGridHeader();
        }

        catch (Exception ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();


        }

        finally
        {

            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }


        //string DocumentID = DocID.Value;


    }
    public void Check_Radio()
    {
        if (rbtn_Partial.Checked == true)
        {
            lblImpType.Text = "Selected Import Type is Partial Import";
            triskachabi.Visible = false;
        }
        else if (rbtn_Regular.Checked == true)
        {
            lblImpType.Text = "Selected Import Type is Regular or Containerized (FCL) Import";
            triskachabi.Visible = true;
        }
        else if (rbtn_ReImp.Checked == true)
        {
            lblImpType.Text = "Selected Import Type is Re-Import";
            triskachabi.Visible = false;
        }

        if (lblImpType.Text == "Selected Import Type is Partial Import")
        {
            rbtn_Partial.Checked = true;
            rbtn_Regular.Checked = false;
            rbtn_ReImp.Checked = false;
        }
        else if (lblImpType.Text == "Selected Import Type is Regular or Containerized (FCL) Import")
        {
            rbtn_Partial.Checked = false;
            rbtn_Regular.Checked = true;
            rbtn_ReImp.Checked = false;
        }
        else if (lblImpType.Text == "Selected Import Type is Re-Import")
        {
            rbtn_Partial.Checked = false;
            rbtn_Regular.Checked = false;
            rbtn_ReImp.Checked = true;
        }

        lblImpType.Visible = true;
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
                if (ViewState["BrfFlag"] == null)
                {
                    client.Open();
                    ds = client.Get_RefNo(IECODE);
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
                            RN = (int.Parse(RN.Substring(3, 2)) + 1).ToString();
                            string initial = "";
                            for (int i = 2; i > RN.Length; i--)
                            {
                                initial += "0";
                            }
                            Hdn_RefNo.Value = "CON" + initial + RN + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();


                        }
                        else
                        {
                            Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                        }
                    }
                    else
                    {
                        Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                    }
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
    protected void Btn_SaveDraft_Click(object sender, EventArgs e)
    {
        if (Btn_SaveDraft.Text == "Save as Draft")
        {
            if (ValidateFormDetails() == false)
            {
                //Response.Write("<script language='javascript'>");
                //Response.Write("alert(unescape('" + sErrMsg.ToString() + "'))");
                //Response.Write("</script>");
                ER.Visible = true;
                lblAppMsg.Text = sErrMsg;
                lblAppMsg.Visible = true;
            }
            if (ValidateFormDetails())
            {
                if (CheckBOE(txtBOEGA.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text) == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else if (CheckCustomBOE() == true)
                {
                    ER.Visible = true;
                    lblAppMsg.Visible = true;
                    lblAppMsg.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
                    //txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                }
                else
                {
                    ER.Visible = false;
                    lblAppMsg.Visible = false;
                    SaveApplication();
                }
            }
            PrintGridHeader();
        }
        else if (Btn_SaveDraft.Text == "Go Home")
        {
            Response.Redirect("Imp_Home.aspx");
        }
    }
    void SaveApplication()
    {
        tblMsg.Visible = false;
        SC_DIV.Visible = false;
        ER.Visible = false;
        IMPORTERClient client = new IMPORTERClient();

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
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

            ImporterDataTypes objProp = new ImporterDataTypes();
            //objProp.CHA_LicenceNo = Session["IECODE"].ToString();
            objProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objProp.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objProp.Description = txtConsDesc.Text.Replace("'", "''");
            objProp.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");

            objProp.TransitCountry = TransitCountry.Replace("'", "''");
            objProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");
            if (drpdwn_Importpurpose.SelectedValue == "1")
            {
                objProp.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text;
            }
            else if (drpdwn_Importpurpose.SelectedValue == "2")
            {
                objProp.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text;
            }
            objProp.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedItem.Text.Replace("'", "''");
            Check_Radio();
            if (rbtn_Regular.Checked == true)
            {
                objProp.AppType = "G";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = "";
                objProp.ReImpReason = "";
            }
            else if (rbtn_Partial.Checked == true)
            {
                objProp.AppType = "P";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = "";
                objProp.ReImpReason = "";
            }
            else if (rbtn_ReImp.Checked == true)
            {
                objProp.AppType = "R";
                objProp.IECODE = IECODE.ToString();
                objProp.ImporterName = Session["FULLNAME"].ToString().Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                objProp.ReImpPurpose = drpReImpPurpose.SelectedItem.Text;
                objProp.ReImpReason = txtReImportRsn.Text.Trim();
            }
            objProp.PrefferedDateForSampling = txtPrefferedDate.Text;
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedValue;
            objProp.ConRefNo = Hdn_RefNo.Value;

            //By vaseem on 02-01-014 for kvoe
            objProp.IsKachaBOE = ddlIsKacha.SelectedValue;
            //End
            //---------Added by Asad(28072014) for Shelf life calculation
            objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");
            objProp.ManfDate = txtManfDate.Text.Replace("'", "''");
            objProp.BBDate = txtBBDate.Text.Replace("'", "''");
            //--------------------------------------------------------------

            string AppID = client.insert_TempApplication(objProp);


            client.Close();

            Btn_SaveDraft.Text = "Go Home";
            btnSubmitApplication.Visible = false;
            btn_cncl.Visible = false;
            lbl_Success.Text = "Application Saved Successfully with the reference no. " + Hdn_RefNo.Value;
            Session.Remove("RID");
            tblMsg.Visible = true;
            SC_DIV.Visible = true;
            btnSubmitApplication.Enabled = false;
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
    protected void linkAttach_Click(object sender, EventArgs e)
    {

        ViewState["BrfFlag"] = "1";
        ER.Visible = false;
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)linkBtn.NamingContainer;
        HiddenField hdnDocNm = (HiddenField)gvr.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)gvr.FindControl("hdnDocFile");
        HiddenField DocID = (HiddenField)gvr.FindControl("hdnDocId");
        ImporterDataTypes impObj = new ImporterDataTypes();
        impObj.DocId = Convert.ToInt32(DocID.Value);
        impObj.DocName = hdnDocNm.Value;
        impObj.DocFile = hdnDocFile.Value;
        impObj.IECODE = Session["IECODE"].ToString();
        impObj.UploadedBy = Session["USERID"].ToString();
        impObj.QType = "1";
        GetRefNo();

        impObj.ConRefNo = Hdn_RefNo.Value;
        try
        {
            client.Open();
            int outVal = client.InsertComDocument(impObj);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                //string newwin = "window.close();window.opener.__doPostBack('ChildWindowPostBack', '');";
                //ClientScript.RegisterStartupScript(this.GetType(), "ReloadWin", newwin, true);
                MPE1.Show();

            }
            PrintGridHeader();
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
    protected void linkRemove_Click(object sender, EventArgs e)
    {

        ViewState["BrfFlag"] = "1";
        ER.Visible = false;
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        HiddenField hdnDocNm = (HiddenField)linkBtn.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)linkBtn.FindControl("hdnDocFile");
        HiddenField DocID = (HiddenField)linkBtn.FindControl("hdnDocID");

        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.DocId = Convert.ToInt32(DocID.Value);
        myProp.DocName = hdnDocNm.Value;
        myProp.DocFile = hdnDocFile.Value;
        // myProp.IECODE = Session["IECODE"].ToString();
        myProp.UploadedBy = Session["USERID"].ToString();
        myProp.QType = "2";
        GetRefNo();
        myProp.ConRefNo = Hdn_RefNo.Value;
        try
        {

            client.Open();
            int outVal = client.DeleteDocument(myProp);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                MPE1.Show();
            }
            PrintGridHeader();
        }

        catch (Exception ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();


        }

        finally
        {


            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void gridListofDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnUploadedDoc = (HiddenField)e.Row.FindControl("hdnUploadedDoc");
            LinkButton linkAttach = (LinkButton)e.Row.FindControl("linkAttach");
            LinkButton linkRemove = (LinkButton)e.Row.FindControl("linkRemove");
            Label lblCheck = (Label)e.Row.FindControl("lblCheck");
            //LinkButton linkView = (LinkButton)e.Row.FindControl("linkView");
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");

            //by vaseem on 23-12-2013
            string documentPath = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            //string documentPath = "../writereaddata/" + hdnDocFile.Value;
            //End



            if (hdnUploadedDoc.Value != "")
            {
                linkAttach.Visible = false;
                linkRemove.Visible = true;

            }

        }

        //for (int i = 0; i < gridListofDoc.Rows.Count; i++)
        //{
        //    string t1 = gridListofDoc.Rows[i].Cells[i].Text;
        //    LinkButton linkAttach = (LinkButton)gridListofDoc.Rows[i].Cells[i].FindControl("linkAttach");
        //    LinkButton linkRemove = (LinkButton)gridListofDoc.Rows[i].Cells[i].FindControl("linkRemove");
        //    LinkButton linkView = (LinkButton)gridListofDoc.Rows[i].Cells[i].FindControl("linkView");
        //    HyperLink hypView = (HyperLink)gridListofDoc.Rows[i].Cells[i].FindControl("hypView");
        //    linkAttach.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", linkAttach.UniqueID, "");
        //    linkRemove.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", linkRemove.UniqueID, "");
        //    linkView.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", linkView.UniqueID, "");
        //    string strFormat = String.Format("fnClickUpdate('{0}','{1}')", hypView.UniqueID, "");
        //    hypView.Attributes.Add("onClientClick", strFormat);
        //}
    }
    protected void lnkComDoc_Click(object sender, EventArgs e)
    {

        ViewState["BrfFlag"] = "1";
        LinkButton lnkBtn = (LinkButton)sender;
        // GridViewRow row = (GridViewRow)btn.NamingContainer;
        HiddenField DocID = (HiddenField)lnkBtn.FindControl("hdnDocID");
        BindListofDocument(Convert.ToInt32(DocID.Value));
        MPE1.Show();
        PrintGridHeader();


    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

        ViewState["BrfFlag"] = "1";
        MPE1.Hide();
        bind_Documents();
        PrintGridHeader();
    }
    ///  /// <summary>
    /// Function Name  : BindListofDocument
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the List of document to the gridview
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 06/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>
    private void BindListofDocument(int docId)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.UserID = Session["USERID"].ToString();
        myProp.IECODE = Session["USERID"].ToString();
        myProp.DocId = docId;
        myProp.QType = "6";
        // GetRefNo();
        myProp.ConRefNo = Hdn_RefNo.Value;
        client.Open();
        DataSet ds = client.GetDocumentDetailsbyDocId(myProp);
        client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {

            gridListofDoc.DataSource = ds.Tables[0];
            gridListofDoc.DataBind();

        }
    }
    protected void btnAttachRejLtr_Click(object sender, EventArgs e)
    {
        lblErrBOEAttGA.Visible = false;
        lblErrEOAttGA.Visible = false;
        lblErrEUBAttGA.Visible = false;
        lblRejLtrMsg.Visible = false;

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            //Finds the controls in the gridview row.
            if ((fileRejLetter.FileName == ""))
            {
                lblRejLtrMsg.Visible = true;
                lblRejLtrMsg.Text = "Select File to Attach";
                return;
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else
            {
                int fileSzEOG = fileRejLetter.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    lblRejLtrMsg.Visible = true;
                    lblRejLtrMsg.Text = "File size exceeds  3 MB";
                    RegularExpressionValidator9.Visible = false;
                    return;

                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(fileRejLetter.PostedFile.FileName));
                string fileName = "AppDocs/REJ_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(fileRejLetter, fileName);
                //fileRejLetter.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath = path + "\\" + fileName;
                Session["Path1"] = FilePath.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        //RegularExpressionValidator9.Visible = false;
                        lblRejLtrMsg.Visible = true;
                        lblRejLtrMsg.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    // client.insert_BOE_DocumentDetails("24", "Rejection Letter", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value);
                    client.insert_BOE_DocumentDetails("24", "Rejection Letter", fileName, IECODE.ToString(), "", Hdn_RefNo.Value, "", "");
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypRejLetter.Visible = true;
                    hypRejLetter.NavigateUrl = myDocURL;
                    fileRejLetter.Visible = false;
                    btnAttachRejLtr.Visible = false;
                    linkDelRejLtr.Visible = true;
                    lblRejLtrMsg.Visible = false;
                    reqRejLetter.Visible = false;
                    RegularExpressionValidator9.Visible = false;
                    Check_Radio();
                    Bind_TempDetailsAfterAdd();
                    td_Radio.Disabled = true;
                    rbtn_Partial.Enabled = false;
                    rbtn_Regular.Enabled = false;
                    rbtn_ReImp.Enabled = false;
                }

            }
            PrintGridHeader();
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

    protected void btn_cncl_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/Imp_Home.aspx");
    }
    protected void linkDelRejLtr_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "1";
            myProp.CreatedBy = IECODE.ToString();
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

                td_Radio.Disabled = false;
                rbtn_Partial.Enabled = true;
                rbtn_Regular.Enabled = true;
                rbtn_ReImp.Enabled = true;

            }
            PrintGridHeader();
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
        drpCFSGA.SelectedValue = drp_CFSMain.SelectedValue.Trim();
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
        //lblCertificate.Visible = false;
        try
        {
            if ((flp_certification.FileName == ""))
            {
                Div1.Visible = true;
                lblMessageGA.Text = "Select File to Attach";
                return;
            }
            else
            {
                int fileSzEOG = flp_certification.PostedFile.ContentLength;
                if (fileSzEOG > 8388608)
                {
                    Div1.Visible = true;
                    lblMessageGA.Text = "File size exceeds  8 MB";
                    RegularExpressionValidator11.Visible = false;
                    return;
                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();

                string ext = Path.GetExtension(Path.GetFileName(flp_certification.PostedFile.FileName));
                //string fileName = "AppDocs/CER_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 14-01-2015************************//

                string fileName = "CER_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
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
                        flp_certification.Visible = true;

                        btn_AttachCertification.Visible = true;
                        lnk_removecertification.Visible = false;
                        hlnk_viewcertification.Visible = false;
                        lblCertificate.Visible = true;
                        lblCertificate.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Session["Permit"] = myDocURL;
                    //hlnk_viewcertification.NavigateUrl = myDocURL;

                    hlnk_viewcertification.Visible = true;
                    lnk_removecertification.Visible = true;
                    btn_AttachCertification.Visible = false;
                    flp_certification.Visible = false;
                }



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
    //
    protected void GVProductGA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
        //    HiddenField hdnFile = (HiddenField)e.Row.FindControl("hdnDocFile");
        //    HyperLink lnkDocview = (HyperLink)e.Row.FindControl("lnkPrdDocView");
        //    // Added By nandan Rai date (19/04/2016)
        //    HiddenField hdnaSpecimen = (HiddenField)e.Row.FindControl("hdnaSpecimen");
        //    HiddenField hdnaIngredientList = (HiddenField)e.Row.FindControl("hdnaIngredientList");
        //    HyperLink hlnk_Specimen = (HyperLink)e.Row.FindControl("hlnk_Specimen");
        //    HyperLink hlnk_IngredientList = (HyperLink)e.Row.FindControl("hlnk_IngredientList");

        //    HiddenField hdnEndDeclaration = (HiddenField)e.Row.FindControl("hdnEndDeclaration");
        //    HyperLink hlnk_EndDeclaration = (HyperLink)e.Row.FindControl("hlnk_EndDeclaration");

        //    if (hdnEndDeclaration != null && hdnEndDeclaration.Value != "")
        //    {
        //        hlnk_EndDeclaration.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnEndDeclaration.Value;
        //    }
        //    else
        //    {
        //        hlnk_EndDeclaration.Text = "N/A";
        //        hlnk_EndDeclaration.NavigateUrl = "";
        //    }
        //    if (hdnaSpecimen != null && hdnaSpecimen.Value != "")
        //    {
        //        hlnk_Specimen.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaSpecimen.Value;
        //    }
        //    else
        //    {
        //        hlnk_Specimen.Text = "N/A";
        //        hlnk_Specimen.NavigateUrl = "";
        //    }
        //    if (hdnaIngredientList != null && hdnaIngredientList.Value != "")
        //    {
        //        hlnk_IngredientList.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaIngredientList.Value;
        //    }
        //    else
        //    {
        //        hlnk_IngredientList.Text = "N/A";
        //        hlnk_IngredientList.NavigateUrl = "";
        //    }

        //    // End Nandan Rai 

        //    if (hdnFile != null && hdnFile.Value != "")
        //    {
        //        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnFile.Value;
        //        lnkDocview.NavigateUrl = myDocURL;
        //    }
        //    else
        //    {
        //        lnkDocview.Text = "N/A";
        //        lnkDocview.NavigateUrl = "";
        //    }
        //    e.Row.Cells[0].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 03.11.2014
        //    //***************** Added By Jitendra as on 16.10.2015*******************************//
        //    e.Row.Cells[1].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[2].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[4].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[5].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[12].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    e.Row.Cells[13].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        //    //************************End*********************************************************//
        }
    }
    /// <summary>
    /// Created By Vaseem On 12-12-2013
    /// Modify by jitendra as 30.05.2014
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

    public bool ValidateManfDate()
    {
        // if (Page_ClientValidate()) {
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
    #region----Edit_Click event*******Added By Jitendra as on 16.02.2015*****
    protected void lnkPrdEdit_OnClick(object sender, EventArgs e)
    {
        LinkButton lnkBtn = (LinkButton)sender;
        HiddenField hdnItemCode = (HiddenField)lnkBtn.FindControl("hdnItemCode");
        HiddenField hdnHSCode = (HiddenField)lnkBtn.FindControl("hdnProduct");
        HiddenField hdnINVOICE_SR_NO = (HiddenField)lnkBtn.FindControl("hdnINVOICE_SR_NO");
        HiddenField HdnManfD_Month_Flag = (HiddenField)lnkBtn.FindControl("HdnManfD_Month_Flag");
        // End Nandan Rai

        // Added by mansi
        if (string.IsNullOrEmpty(Hdn_RefNo.Value) || string.IsNullOrEmpty(hdnItemCode.Value) || string.IsNullOrEmpty(hdnHSCode.Value))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('In order to add your product details, use (Add More Products) link. Do not use Edit option. You should delete the sample row .')", true);
        }
        else
        { // End by mansi
            //*****Added By Jitendra as on 16.02.2015******//
            ViewState["UpdateFlag"] = "Y";
            lnkAddGA.Text = "Update Product";


            //*******End**********************//

            lblMessageGA.Text = "";
            lblMessageGA.Visible = false;

            Session["ItemCodePrd"] = hdnItemCode.Value;
            trAddGADetails.Visible = true;
            BindDetailsforTempProduct(Hdn_RefNo.Value, hdnItemCode.Value, hdnINVOICE_SR_NO.Value, hdnHSCode.Value, HdnManfD_Month_Flag.Value);
            BindProductDesc();
            EnableDisable_Control();
        }
    }
    #endregion
    #region----BindDetailsforTempProduct*******Added By Jitendra as on 16.02.2015*****
    void BindDetailsforTempProduct(string RefNo, string ItemCode,string INVOICE_SR_NO, string Hscode, string Manfdate_Flag)
    {
        //Function to get country list : Created By Saurabh.
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        CompositeDataTypes myProp = new CompositeDataTypes();
        myProp.HSCode = Hscode;
        myProp.ItemCode = ItemCode;
        myProp.ConRefNo = RefNo;
        myProp.INVOICE_SR_NO = INVOICE_SR_NO;
        ViewState["ItemCodeGA"] = ItemCode;
        myProp.CreatedBy = Session["IECODE"].ToString();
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
            drpCFSGA.SelectedValue = Convert.ToString(ds.Tables[4].Rows[0]["CFSId"]);
            drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));



            DDL_COPMGA.DataSource = ds.Tables[3];
            DDL_COPMGA.DataTextField = "Country_Name";
            DDL_COPMGA.DataValueField = "Country_Code";
            DDL_COPMGA.DataBind();
            DDL_COPMGA.SelectedValue = Convert.ToString(ds.Tables[4].Rows[0]["CountryOPM"]);
            DDL_COPMGA.Items.Insert(0, new ListItem("-Select-", "0"));

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ItemCode"])))
                hdnItemCodeUpdate.Value = ds.Tables[4].Rows[0]["ItemCode"].ToString();
            else
                hdnItemCodeUpdate.Value = "1";

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["INVOICE_SR_NO"])))
                hdnINVOICE_SR_NOUpdate.Value = ds.Tables[4].Rows[0]["INVOICE_SR_NO"].ToString();
            else
                hdnINVOICE_SR_NOUpdate.Value = "1";

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["HSCode"])))
                txtHSCODEGA.Text = ds.Tables[4].Rows[0]["HSCode"].ToString();
            else
                txtHSCODEGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ItemDesc"])))
                txtItemDescGA.Text = ds.Tables[4].Rows[0]["ItemDesc"].ToString();
            else
                txtItemDescGA.Text = "";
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
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManufacturerAddress"])))
                txtManufacturerAddress.Text = ds.Tables[4].Rows[0]["ManufacturerAddress"].ToString();
            else
                txtManufacturerAddress.Text = "";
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
            

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ItemDesc"])))
                txt_ItemDBOE.Text = ds.Tables[4].Rows[0]["ItemDesc"].ToString();
            else
                txt_ItemDBOE.Text = "";

            


            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["InvoiceDate"])))
                txtInvoiceDate.Text = ds.Tables[4].Rows[0]["InvoiceDate"].ToString();
            else
                txtInvoiceDate.Text = "";

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["InvoiceNo"])))
                txtInvoiceNo.Text = ds.Tables[4].Rows[0]["InvoiceNo"].ToString();
            else
                txtInvoiceNo.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["DescOfAnimal"])))
                txtdescofanimal.Text = ds.Tables[4].Rows[0]["DescOfAnimal"].ToString();
            else
                txtdescofanimal.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ScientificName"])))
                txtScientificName.Text = ds.Tables[4].Rows[0]["ScientificName"].ToString();
            else
                txtScientificName.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["GrossQty"])))
                txtGross.Text = ds.Tables[4].Rows[0]["GrossQty"].ToString();
            else
                txtGross.Text = "";
            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ImportPermit"])))
            //    txtPermit.Text = ds.Tables[4].Rows[0]["ImportPermit"].ToString();
            //else
            //    txtInvoiceGA.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["Permitno"])))
                txtPermitNo.Text = ds.Tables[4].Rows[0]["Permitno"].ToString();
            else
                txtPermitNo.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["PermitDate"])))
                txtpermitDate.Text = ds.Tables[4].Rows[0]["PermitDate"].ToString();
            else
                txtpermitDate.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["Imp_Address"])))
                txtImporterAddress.Text = ds.Tables[4].Rows[0]["Imp_Address"].ToString();
            else
                txtImporterAddress.Text = "";

            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["Imp_Address"])))
            //    txt_ItemDBOE.Text = ds.Tables[4].Rows[0]["Imp_Address"].ToString();
            //else
            //    txt_ItemDBOE.Text = "";
            



            // Added By mansi 
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["EndUsageType"])))
                ddlEndUSe.SelectedValue = ds.Tables[4].Rows[0]["EndUsageType"].ToString();
            else
                ddlEndUSe.ClearSelection();

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["EndUseOthers"])))
                txtfinalproduct.Text = ds.Tables[4].Rows[0]["EndUseOthers"].ToString();
            else
                txtfinalproduct.Text = "";

            if (ddlEndUSe.SelectedValue.Trim() == "1" || ddlEndUSe.SelectedValue.Trim() == "2")
            {
                txtfinalproduct.Visible = true;
            }
            else
            {
                txtfinalproduct.Visible = false;

            }

            // end by mansi

            // Added By Nandan Rai date(25/05/2016) for month and date 
            if (Manfdate_Flag == "Y")
            {
                CheckBox1.Checked = true;
                CheckBox3.Checked = true;
                CheckBox2.Checked = false;
                CheckBox4.Checked = false;
                //DateTime date = new DateTime(ds.Tables[4].Rows[0]["ManfDate"].ToString());

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManfDate"].ToString())))
                {
                    // DateTime Manfdate = Convert.ToDateTime(ds.Tables[4].Rows[0]["ManfDate"].ToString());
                    DateTime Manfdate = DateTime.ParseExact(ds.Tables[4].Rows[0]["ManfDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    int Manfmonth = Manfdate.Month;
                    int Manfyear = Manfdate.Year;
                    DdlMan_month.SelectedValue = Convert.ToString(Manfmonth);
                    DdlMan_Year.SelectedValue = Convert.ToString(Manfyear);
                }
                else
                {
                    DdlMan_month.SelectedIndex = 0;
                    DdlMan_Year.SelectedIndex = 0;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BBDate"].ToString())))
                {
                    // DateTime BBdate = Convert.ToDateTime(ds.Tables[4].Rows[0]["BBDate"].ToString());
                    DateTime BBdate = DateTime.ParseExact(ds.Tables[4].Rows[0]["BBDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    int BBmonth = BBdate.Month;
                    int BByear = BBdate.Year;
                    DdlBestMonth.SelectedValue = Convert.ToString(BBmonth);
                    DdlBestYear.SelectedValue = Convert.ToString(BByear);
                }
                else
                {
                    DdlBestMonth.SelectedIndex = 0;
                    DdlBestYear.SelectedIndex = 0;
                }


                DdlMan_month.Visible = true;
                DdlMan_Year.Visible = true;
                DdlBestMonth.Visible = true;
                DdlBestYear.Visible = true;
                txtManfDate.Visible = false;
                txtBBDate.Visible = false;

            }
            else
            {
                CheckBox1.Checked = false;
                CheckBox3.Checked = false;
                CheckBox2.Checked = false;
                CheckBox4.Checked = false;
                DdlMan_month.Visible = false;
                DdlMan_Year.Visible = false;
                DdlMan_month.SelectedIndex = 0;
                DdlMan_Year.SelectedIndex = 0;
                DdlBestMonth.Visible = false;
                DdlBestYear.Visible = false;
                DdlBestMonth.SelectedIndex = 0;
                DdlBestYear.SelectedIndex = 0;
                txtManfDate.Visible = true;
                txtBBDate.Visible = true;
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManfDate"])))
                    txtManfDate.Text = ds.Tables[4].Rows[0]["ManfDate"].ToString();
                else
                    txtManfDate.Text = "";
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BBDate"])))
                    txtBBDate.Text = ds.Tables[4].Rows[0]["BBDate"].ToString();
                else
                    txtBBDate.Text = "";
            }
            // End Nandan Rai
            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["ManfDate"])))
            //    txtManfDate.Text = ds.Tables[4].Rows[0]["ManfDate"].ToString();
            //else
            //    txtManfDate.Text = "";
            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BBDate"])))
            //    txtBBDate.Text = ds.Tables[4].Rows[0]["BBDate"].ToString();
            //else
            //    txtBBDate.Text = "";
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["CustomFlag"])))
                ViewState["CustomFlag"] = ds.Tables[4].Rows[0]["CustomFlag"].ToString();
            else
                ViewState["CustomFlag"] = "";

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
                    //hlnk_viewcertification.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["DocFile"]);
                    lnk_removecertification.Visible = true;
                }
                else
                {
                    ddlproperietyp.SelectedIndex = 0;
                    tr_certificationupload.Visible = false;

                }

                // Added By Nandan Rai Date (12/04/2016) 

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

                // End Nandan Rai
            }
            else
            {
                ddlproperietyp.SelectedIndex = 0;
                tr_certificationupload.Visible = false;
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
    #region----BindProductDesc*******Added By Jitendra as on 16.02.2015*****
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
    #endregion
    #region----EnableDisable_Control*******Added By Jitendra as on 16.02.2015*****
    void EnableDisable_Control()
    {
        if (!string.IsNullOrEmpty(Convert.ToString(ViewState["CustomFlag"])))
        {
            if (ViewState["CustomFlag"].ToString() == "Y")
            {
                txtHSCODEGA.Enabled = false;
                txtItemDescGA.Enabled = false;
                //txtManufacturer.Enabled = false;
                // txtQtyGA.Enabled = false;
                //txtNoofContGA.Enabled = false;
                txtInvoiceGA.Enabled = false;
                // drpUnitGA.Enabled = false;
                drpCFSGA.Enabled = true;
                txtIGMNo.Enabled = false;
                drpdwn_PortofEntry.Enabled = false;
                ddlSourceCountry.Enabled = false;
                drp_CFSMain.Enabled = true;
                //txtIECODEGA.Enabled = false;
                //txtNameThreeGA.Enabled = false;
                txtBOEGA.Enabled = false;
                txtBOEDateGA.Enabled = false;
            }

        }
        else
        {
            txtHSCODEGA.Enabled = true;
            txtItemDescGA.Enabled = true;
            // txtManufacturer.Enabled = true;
            txtQtyGA.Enabled = true;
            txtNoofContGA.Enabled = true;
            txtInvoiceGA.Enabled = true;
            //drpUnitGA.Enabled = true;
            drpCFSGA.Enabled = true;
            // txtQtyGA.Enabled = true;
            txtIGMNo.Enabled = true;
            drpdwn_PortofEntry.Enabled = true;
            ddlSourceCountry.Enabled = true;
            drp_CFSMain.Enabled = true;
            // txtIECODEGA.Enabled = true;
            // txtNameThreeGA.Enabled = true;
            txtBOEGA.Enabled = true;
            txtBOEDateGA.Enabled = true;

        }
    }
    #endregion

    #region----showControl*******Added By Jitendra as on 16.02.2015*****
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
        txtItemDescGA.Text = "";
        txtExpDetails.Text = "";
        txtQtyGA.Text = "";
        txtInvoiceGA.Text = "";
        txt_NFPkgsGA.Text = "";
        txtItemDescGA.Text = "";
        txtManufacturer.Text = "";
        DDL_COPMGA.SelectedIndex = 0;
        drpCFSGA.SelectedIndex = 0;//drp_CFSMain.SelectedIndex;
        txtNoofContGA.Text = "";

        ddlproperietyp.SelectedIndex = 0;
        tr_certificationupload.Visible = false;
        Div1.Visible = false;
        //*****Added By jitendra as on 09.01.2014********//
        txt_NFPkgsGA.Text = "";
        txt_TFPkgGA.Text = "";
        txtManfDate.Text = "";
        txtBBDate.Text = "";
        drpUnitGA.SelectedIndex = 0;
        txtHSCODEGA.Enabled = true;
        txtItemDescGA.Enabled = true;
        txtManufacturer.Enabled = true;
        txtNoofContGA.Enabled = true;
        txtInvoiceGA.Enabled = true;
        drpUnitGA.Enabled = true;
        drpCFSGA.Enabled = true;
        //*****End***************************************//
    }

    #endregion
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
                lnkPrdAdd.Visible = false;
                lnkGADelete.Visible = false;
                lnkPrdEdit.Visible = true;

            }
        }
    }
    #endregion
    #region********Added By Jitendra as on 09.06.2015************
    public void RemoveIndiaCountry()
    {


        if (rbtn_ReImp.Checked == false)
            ddlSourceCountry.Items.Remove(ddlSourceCountry.Items.FindByText("INDIA"));
        else
        {
            if (string.IsNullOrEmpty(Convert.ToString(ViewState["SCountry"])))
            {
                DataTable dsC = new DataTable();
                dsC = (DataTable)Session["Scountry"];
                BindSourceCountry(dsC);
            }
        }
    }
    #endregion

    // Added By Nandan Rai date (12/04/2016)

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
                string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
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
                    Lbl_SpecimenCopy.Visible = false;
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


                string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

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
            Check_Radio();
            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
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

    // End Nandan Rai

    //  Added By Nandan Rai date(27/05/2016) for month and date of manufacturing date and best before date
    protected void currentYear()
    {
        /// <summary>
        /// Purpose                     : This function is used to Bind current year .
        /// Created by                  : FICS Development Team
        /// Created on                  : may 2016
        /// Modification History        : Comments Added by jitendra on 13/06/2016
        /// </summary>
        int year = Convert.ToInt32(DateTime.Now.Year);
        for (int i = 2011; i <= year; i++)
        {
            DdlMan_Year.Items.Add(i.ToString());


        }
        DdlMan_Year.Items.Insert(0, new ListItem("Year", ""));


    }
    protected void FutureYear()
    {
        /// <summary>
        /// Purpose                     : This function is used to Bind future year .
        /// Created by                  : FICS Development Team
        /// Created on                  : may 2016
        /// Modification History        : Comments Added by jitendra on 13/06/2016
        /// </summary>
        int year = Convert.ToInt32(DateTime.Now.Year);
        for (int i = year; i <= year + 5; i++)
        {

            DdlBestYear.Items.Add(i.ToString());

        }

        DdlBestYear.Items.Insert(0, new ListItem("Year", ""));

    }
    protected void CheckBox3_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox3.Checked == true)
        {
            DdlBestMonth.Visible = true;
            DdlBestYear.Visible = true;
            txtBBDate.Visible = false;
        }
        else
        {
            DdlBestMonth.Visible = false;
            DdlBestYear.Visible = false;
            txtBBDate.Visible = true;

        }
        CheckBox4.Checked = false;
    }
    protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
    {



        if (CheckBox4.Checked == true)
        {
            DdlBestMonth.Visible = false;
            DdlBestYear.Visible = false;
            txtBBDate.Visible = false;
        }
        else
        {
            DdlBestMonth.Visible = false;
            DdlBestYear.Visible = false;
            txtBBDate.Visible = true;
        }
        CheckBox3.Checked = false;
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox1.Checked == true)
        {
            DdlMan_month.Visible = true;
            DdlMan_Year.Visible = true;
            txtManfDate.Visible = false;
        }
        else
        {
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
            txtManfDate.Visible = true;

        }
        CheckBox2.Checked = false;
    }
    protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox2.Checked == true)
        {
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
            txtManfDate.Visible = false;
        }
        else
        {
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
            txtManfDate.Visible = true;
        }
        CheckBox1.Checked = false;
    }
    // End Nandan Rai

    // Added by mansi
    protected void ddlEndUSe_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlEndUSe.SelectedValue.Trim() == "1" || ddlEndUSe.SelectedValue.Trim() == "2")
        {
            txtfinalproduct.Text = "";
            txtfinalproduct.Visible = true;
        }
        else
        {
            txtfinalproduct.Visible = false;
            txtfinalproduct.Text = "";

        }
    }

    // End by mansi
    protected void DDL_COPMGA_SelectedIndexChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = new DataSet();
            string COPMGA = DDL_COPMGA.SelectedValue.ToString();
            ds = client.BindManufacturerName(COPMGA);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtManufacturer.Text = ds.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                txtManufacturer.Text = "";
            }
        }
        catch (Exception Ex)
        {

        }
    }

    protected void hypDoc_Click(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        string myDocURL = Session["BillEntry"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }

    }

    void ViewDocument(string FileNamewithextension)
    {

        WebClient client = new WebClient();
        string path = FileNamewithextension;

        WebClient req = new WebClient();
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;
        response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileNamewithextension + "\"");
        string Downloadpath = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString();
        string FilePath1 = Downloadpath + path;
        byte[] data = req.DownloadData(FilePath1);
        response.BinaryWrite(data);
        response.End();
    }

    protected void hypDocEO_Click(object sender, EventArgs e)
    {
        LinkButton hypDocEO = (LinkButton)sender;
        string myDocURL = Session["ExaminationOrder"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }
    }

    protected void hypDoc_Click1(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        GridViewRow row = (GridViewRow)hypDoc.NamingContainer;
        string url = (row.FindControl("hdnDocFile") as HiddenField).Value;
        if (url == "")
        {
            url = (row.FindControl("hdnDocFile") as HiddenField).Value;
        }
        //string myDocURL = Session["DocumentGrid"].ToString();
        string myDocURL = url;

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }
    }

   

    protected void hlnk_viewcertification_Click(object sender, EventArgs e)
    {
        LinkButton hlnk_viewcertification = (LinkButton)sender;
        string myDocURL = Session["Permit"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }

    }
  
}


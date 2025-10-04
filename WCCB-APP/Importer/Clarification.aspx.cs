using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Xml.Linq;
using System.IO;
using CHA;
using FSSAI_ImportLogin;
using IMPORTER;
using FSSAI_Officer;
using System.Web.Services;
using FSSAI_Support;//Added by jitendra as on 21-Feb-2014

public partial class Importer_Clarification : System.Web.UI.Page
{
    string CID;
    string ItemCode;
    string INVOICE_SR_NO;
    string IECODE;
    string commonDocId = null;
    string LicenseNo = "";
    static string ConsID;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        //if (gvProductsGA.Rows.Count > 0)
           // txtIGMDate.Enabled = false;
       // else
       // {
       //     txtIGMDate.Enabled = true;
       // }
        HideControls();// Added by Jitendra as on 21-Feb-2014
        BindEdiInfo(); // Added by Jitendra as on 21-Feb-2014
        //Session["LicenseNo"] = "0508007585";
        imgBtnClose.Style.Add("cursor", "pointer");
        CID = Session["CID_A"].ToString();
        ItemCode = Session["ItemCode"].ToString();
        INVOICE_SR_NO = Session["INVOICE_SR_NO"].ToString();
        ConsID =Session["CID_A"].ToString();
        hdnCID.Value = Session["CID_A"].ToString(); //added by jitendra as on 27-Feb-2014
        IECODE = Session["IECODE"].ToString();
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
            tblMain.Visible = true;
            //tblMsg.Visible = false;
            GetAppForClarify();
            bindApplication();
            bind_Documents();
            if (!string.IsNullOrEmpty(Convert.ToString(Request["Flag"])))
            {
                lbl_Success.Text = "Application Clarified Successfully";
                SC_DIV.Visible = true;
                Btn_GoBack.Visible = true;
                btnSubmitApplication.Visible = false;
                txtRemark.Enabled = false;
                lblBOEErrMsg.Visible = false;
            }

            // Added BY Nandan Rai date(03/02/2016) for PADR case hide 
            if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"])))
            {
                if (Session["IMPPADR"].ToString() == "PADR")
                {

                    trBOEDetail.Visible = false;
                    tr1.Visible = false;
                    Fieldset7.Visible = false;
                    Fieldset2.Visible = false;
                    //////TDCFSLocation.Visible = false;
                    //////TDCFSLocationText.Visible = false;
                }
                else
                {
                    trBOEDetail.Visible = true;
                    tr1.Visible = true;
                    Fieldset7.Visible = true;
                    Fieldset2.Visible = true;
                    //////TDCFSLocation.Visible = true;
                    //////TDCFSLocationText.Visible = true;
                }
            }
            else
            {
                trBOEDetail.Visible = true;
                tr1.Visible = true;
                Fieldset7.Visible = true;
                Fieldset2.Visible = true;
                //////TDCFSLocation.Visible = true;
                //////TDCFSLocationText.Visible = true;
            }

            // End nandan rai
        }
    }
    /// <summary>
    /// Purpose                     : Bind application for Clarifation.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    void bindApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            //Session["AppID"] = Session["App_ID"].ToString();
            ds = client.BindApplicationForClarifation(CID);
            client.Close();

            BindDetails(ds.Tables[1]);
            //BindDocumnets(ds.Tables[2]);
            BindProductForSampleUpdate(ds.Tables[3]);
            BindClarification(ds.Tables[4]);

            drp_CFSMain.DataSource = ds.Tables[6];
            drp_CFSMain.DataTextField = "CFSName";
            drp_CFSMain.DataValueField = "CFSId";
            drp_CFSMain.DataBind();
            drp_CFSMain.SelectedItem.Text = ds.Tables[1].Rows[0]["CFSLocation"].ToString();
            drp_CFSMain.Items.Insert(0, new ListItem("-Select-", "0"));
            //ListItem itemToRemoveMain = drp_CFSMain.Items.FindByText("CFS Not Required");
            //if (itemToRemoveMain != null)
            //{
            //    drp_CFSMain.Items.Remove(itemToRemoveMain);
            //    drp_CFSMain.Items.Insert(0, new ListItem(ds.Tables[1].Rows[0]["CFSLocation"].ToString(), "1"));
            //}
           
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
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose                     : To get Product details for the application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    void BindDetails(DataTable dt)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["AppType"].ToString() == "B")
                {
                    gvProductsGA.Visible = false;
                    trAddedBillHeadGA.Visible = false;
                    trAddedBillValueGA.Visible = false;
                    //gvProductsBA.DataSource = dt;
                    //gvProductsBA.DataBind();
                }

                else
                {
                    //gvProductsBA.Visible = false;
                    //trAddedBillHeadBA.Visible = false;
                    //trAddedBillValueBA.Visible = false;
                    gvProductsGA.DataSource = dt;
                    gvProductsGA.DataBind();
                    //******Added By Jitendra as on 21-Feb-2014******//

                    if (ViewState["CFS"].ToString() == "C"||ViewState["Product"].ToString() == "P")
                    { }//gvProductsGA.Columns[7].Visible = true; }
                    else {
                        //Modifiers by nandan rai Date(30/01/2016) 
                        //gvProductsGA.Columns[7].Visible = false;
                        gvProductsGA.Columns[10].Visible = false;
                        //End Nandan Rai
                    }

                  //*************************************************//
                }
            }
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    void BindDocumnets(DataTable dt)
    {
        //GV_Document.DataSource = dt;
        //GV_Document.DataBind();
    }
    /// <summary>
    /// Purpose                     : To get Product details for the application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    void BindProductForSampleUpdate(DataTable dt)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            gvSampleUpdate.DataSource = dt;
            gvSampleUpdate.DataBind();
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    /// <summary>
    /// Purpose                     : To get Clarification details for the application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    void BindClarification(DataTable dt)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            gvNotings.DataSource = dt;
            gvNotings.DataBind();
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    /// <summary>
    /// Purpose                     : To get the documentID and update the document details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    protected void btnAttach_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.
            GridView gv = (GridView)itm.NamingContainer;
            DataListItem dlItem = (DataListItem)gv.NamingContainer;

            //Finds the controls in the gridview row.
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
            HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");

            HiddenField hdnIECODE = (HiddenField)dlItem.FindControl("hdnIECODE");

            if ((inpFile.PostedFile.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //string path = Server.MapPath("../writereaddata");
                
                string fileName = doc_ID + "_" + Path.GetFileName(inpFile.PostedFile.FileName);
                
                //By vaseem ahamad on 24-12-2013
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                client = new CHAClient();

                client.Open();
                client.Update_DocumentDetails(CID, DocID.Value, DocName.Value, fileName, IECODE, hdnIECODE.Value, hdnCommonDoc.Value);
                client.Close();

                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                //End

                hypDoc.Visible = true;
                hypDoc.NavigateUrl = myDocURL;
                //hypDoc.Attributes.Add("href", "javascript:void(0);");
                //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                bind_Documents();
            }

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
        PrintGridHeader();
    }
    /// <summary>
    /// Purpose                     : To get Importer Name and the List of Amended Doc.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Saurabh on 03-09-2012
    /// </summary>
    void bind_Documents()
    {
        //CHAClient client = new CHAClient();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "3";
            myProp.ConsignmentID = CID;
            myProp.UploadedBy = Session["IECODE"].ToString();
            myProp.IECODE = Session["IECODE"].ToString();
            client.Open();
            //ds = client.BindAmendedDoc(CID);
            ds = client.GetClarificationDoc(myProp);
            client.Close();
            Session["Table_Doc"] = ds.Tables[1];

            if (ds.Tables[0].Rows.Count > 0)
            {
                //DL_DocMain.DataSource = ds.Tables[0];
                //DL_DocMain.DataBind();
            }
             //**************************  Added By nandan Rai date (01/02/106) for bind some selected document in PADR case 
            if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"])))
            {
                if (Session["IMPPADR"].ToString() == "PADR")
                {
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        //**********Jitendra as on 19.05.2015************//
                        int ival1 = 0;
                        DataTable dt1 = ds.Tables[3];
                        foreach (DataRow drr in dt1.Rows)
                        {
                            ival1 += 1;
                            if (drr["DocID"].ToString() == "11")
                            {
                                break;
                            }
                        }
                        DataRow dr = ds.Tables[3].NewRow();
                        dr["DocID"] = "100";
                        ds.Tables[3].Rows.InsertAt(dr, ival1 - 1);
                        //**********End************************************//

                        DataRow dr1 = ds.Tables[3].NewRow();
                        dr1["DocID"] = "101";
                        ds.Tables[3].Rows.InsertAt(dr1, 0);
                        DataRow dr2 = ds.Tables[3].NewRow();
                        dr2["DocID"] = "102";
                        ds.Tables[3].Rows.InsertAt(dr2, 2);

                        //**********Jitendra as on 25.04.2015************//

                        int ival = 0;
                        DataTable dt = ds.Tables[3];
                        foreach (DataRow drr in dt.Rows)
                        {
                            ival += 1;
                            if (drr["DocID"].ToString() == "30")
                            {
                                break;
                            }
                        }

                        DataRow dr3 = ds.Tables[3].NewRow();
                        dr3["DocID"] = "103";
                        ds.Tables[3].Rows.InsertAt(dr3, ival - 1);
                        ViewState["DocID"] = "0";
                        //***********End********************************//

                        GV_Document.DataSource = ds.Tables[3];
                        GV_Document.DataBind();
                        //*************Added By Jitendra as on 22-Feb-2014*******//
                        if (ViewState["DOC"].ToString() == "DOC")
                            GV_Document.Columns[3].Visible = true;
                        else
                            GV_Document.Columns[3].Visible = false;
                        //*******************************************************//


                    }
                }
                else
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        //**********Jitendra as on 19.05.2015************//
                        int ival1 = 0;
                        DataTable dt1 = ds.Tables[1];
                        foreach (DataRow drr in dt1.Rows)
                        {
                            ival1 += 1;
                            if (drr["DocID"].ToString() == "11")
                            {
                                break;
                            }
                        }
                        DataRow dr = ds.Tables[1].NewRow();
                        dr["DocID"] = "100";
                        ds.Tables[1].Rows.InsertAt(dr, ival1 - 1);
                        //**********End************************************//

                        DataRow dr1 = ds.Tables[1].NewRow();
                        dr1["DocID"] = "101";
                        ds.Tables[1].Rows.InsertAt(dr1, 0);
                        DataRow dr2 = ds.Tables[1].NewRow();
                        dr2["DocID"] = "102";
                        ds.Tables[1].Rows.InsertAt(dr2, 2);

                        //**********Jitendra as on 25.04.2015************//

                        int ival = 0;
                        DataTable dt = ds.Tables[1];
                        foreach (DataRow drr in dt.Rows)
                        {
                            ival += 1;
                            if (drr["DocID"].ToString() == "30")
                            {
                                break;
                            }
                        }

                        DataRow dr3 = ds.Tables[1].NewRow();
                        dr3["DocID"] = "103";
                        ds.Tables[1].Rows.InsertAt(dr3, ival - 1);
                        ViewState["DocID"] = "0";
                        //***********End********************************//

                        GV_Document.DataSource = ds.Tables[1];
                        GV_Document.DataBind();
                        //*************Added By Jitendra as on 22-Feb-2014*******//
                        if (ViewState["DOC"].ToString() == "DOC")
                            GV_Document.Columns[3].Visible = true;
                        else
                            GV_Document.Columns[3].Visible = false;
                        //*******************************************************//

                    }
                }
            }// End Nandan
            else //add
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    //**********Jitendra as on 19.05.2015************//
                    int ival1 = 0;
                    DataTable dt1 = ds.Tables[1];
                    foreach (DataRow drr in dt1.Rows)
                    {
                        ival1 += 1;
                        if (drr["DocID"].ToString() == "11")
                        {
                            break;
                        }
                    }
                    DataRow dr = ds.Tables[1].NewRow();
                    dr["DocID"] = "100";
                    ds.Tables[1].Rows.InsertAt(dr, ival1 - 1);
                    //**********End************************************//

                    DataRow dr1 = ds.Tables[1].NewRow();
                    dr1["DocID"] = "101";
                    ds.Tables[1].Rows.InsertAt(dr1, 0);
                    DataRow dr2 = ds.Tables[1].NewRow();
                    dr2["DocID"] = "102";
                    ds.Tables[1].Rows.InsertAt(dr2, 2);

                    //**********Jitendra as on 25.04.2015************//

                    int ival = 0;
                    DataTable dt = ds.Tables[1];
                    foreach (DataRow drr in dt.Rows)
                    {
                        ival += 1;
                        if (drr["DocID"].ToString() == "30")
                        {
                            break;
                        }
                    }

                    DataRow dr3 = ds.Tables[1].NewRow();
                    dr3["DocID"] = "103";
                    ds.Tables[1].Rows.InsertAt(dr3, ival - 1);
                    ViewState["DocID"] = "0";
                    //***********End********************************//

                    GV_Document.DataSource = ds.Tables[1];
                    GV_Document.DataBind();
                    //*************Added By Jitendra as on 22-Feb-2014*******//
                    if (ViewState["DOC"].ToString() == "DOC")
                        GV_Document.Columns[3].Visible = true;
                    else
                        GV_Document.Columns[3].Visible = false;
                    //*******************************************************//

                }
            }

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
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose                     : Using WCF Clarify Application from the AO.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {
        //HiddenField HdnItem;
        //foreach (GridViewRow row in gvSampleUpdate.Rows)
        //{
        //    HiddenField HdnItem = (HiddenField)gvSampleUpdate.FindControl("hdnItem");
        //}

        // if (ValidateForm())
        //{
        ER.Visible = false;
        lbl_ER.Visible = false;
        PrintGridHeader();
        Div_remark.Visible = false;
        if (ValidateUpdateConsignmentDetails())
        {
            //if (!ValidateDocuments())
            //{
            //    //lblRemErr.Visible = true;
            //    //Div_remark.Visible = true;
            //    ER.Visible = true;
            //    lbl_ER.Visible = true;
            //    return;
            //}
            CHAClient client = new CHAClient();
            FSSAI_SupportClient client1 = new FSSAI_SupportClient();//******Added by jitendra as on 22-Feb-2014
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            try
            {
                //*****  For Check Duplicate Bill Of Entry****** 
                //***** Added By Jitendra as on 22-Feb-2014*****//
                client.Open();
                bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOEGA.Text, CID, txtIGMNo.Text.Trim(), drpdwn_PortofEntry.SelectedValue, txtBOEDateGA.Text);

                if (boolFlag == true)
                {
                    ER.Visible = true;
                    lbl_ER.Visible = true;
                    lbl_ER.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOEGA.Text = string.Empty;
                    txtBOEGA.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                    return;
                }
                else
                {
                    
                    //client.Open();
                    client.ClarifyApplication(CID, txtRemark.Text.Replace("'", "''"), ItemCode, IECODE, INVOICE_SR_NO);
                   
                    UpdateConsignmentDetails();
                    SaveEditInfoDetails();// Added by Jitendra As on 21-Feb-2014
                    //tblMain.Visible = false;
                    lbl_Success.Text = "Application Clarified Successfully";
                    SC_DIV.Visible = true;
                    Btn_GoBack.Visible = true;
                    txtRemark.Enabled = false;
                    btnSubmitApplication.Visible = false;
                    Div2.Visible = false;
                    lblBOEErrMsg.Visible = false;
                    GV_Document.Columns[3].Visible = false;
                    tdRemarks.Visible = false;
                }
               client.Close();


                //************************************************//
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
                Response.Redirect("Clarification.aspx?Flag=" + 1);
            }
        }
    }
    bool ValidateForm()
    {
        bool flag = true;
        if (txtRemark.Text.Trim() == "")
        {
            flag = false;
            lblRemErr.Visible = true;
            Div_remark.Visible = true;
        }
        else
        {
            lblRemErr.Visible = false;
            Div_remark.Visible = false;
        }
        return flag;
    }
    protected void GV_Document_DataBound(object sender, EventArgs e)
    {
        GridView GV_Document = (GridView)sender;
        #region Merge Cell
        //for (int rowIndex = GV_Document.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        //{
        //    GridViewRow DL_Row = GV_Document.Rows[rowIndex];
        //    GridViewRow DL_PreviousRow = GV_Document.Rows[rowIndex + 1];

        //    if (DL_Row.Cells[0].Text == DL_PreviousRow.Cells[0].Text)
        //    {
        //        if (DL_PreviousRow.Cells[0].RowSpan < 2)
        //        {
        //            DL_Row.Cells[0].RowSpan = 2;
        //        }
        //        else
        //        {
        //            DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
        //        }
        //        DL_PreviousRow.Cells[0].Visible = false;

        //        if (DL_PreviousRow.Cells[2].RowSpan < 2)
        //        {
        //            DL_Row.Cells[2].RowSpan = 2;
        //        }
        //        else
        //        {
        //            DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
        //        }
        //        DL_PreviousRow.Cells[2].Visible = false;
        //    }
        //}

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

        #endregion
    }
    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //try
        //{
        //}
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Visible = false;
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
            HyperLink hypcomDoc = (HyperLink)e.Row.FindControl("hypComDoc");
            LinkButton lnkComDoc = (LinkButton)e.Row.FindControl("lnkComDoc");
            HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            Button btnAttach = (Button)e.Row.FindControl("btnAttach");
            LinkButton lnk_removeFile = (LinkButton)e.Row.FindControl("lnk_removeFile");
            HiddenField DocID = (HiddenField)e.Row.FindControl("hdnDocID");
            Label lblDoc = (Label)e.Row.FindControl("lblDoc");
            //HiddenField hdnTempDoc = (HiddenField)e.Row.FindControl("hdnTempDoc");
            HiddenField hdnComDoc = (HiddenField)e.Row.FindControl("hdnCommonDoc");
            HiddenField hdnTotComDoc = (HiddenField)e.Row.FindControl("hdnTotComDoc");
            HiddenField hdnComDocFile = (HiddenField)e.Row.FindControl("hdnComDocFile");
            Label lbl_Type = (Label)e.Row.FindControl("lbl_Type");
            Label lblStarMsg = (Label)e.Row.FindControl("lblCompMsg");
            //*******jitendra as on 25.04.2015*************************************//
            HyperLink HypDocFormate = (HyperLink)e.Row.FindControl("HypDocFormate");
            HiddenField hdnDocUrl = (HiddenField)e.Row.FindControl("hdnDocUrl");
            HiddenField hdnClrUpload = (HiddenField)e.Row.FindControl("hdnClrUpload");
            //*********************End*********************************************//
            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {
                lblDoc.Visible = false;
                hypDoc.Visible = false;
                lnkComDoc.Visible = false;
                btnAttach.Visible = true;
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

                if (DocID.Value == "103")//*******jitendra as on 25.04.2015
                {
                    e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }

                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }
            else
            {


                if (hdnComDoc.Value == "Y")
                {
                    lnk_removeFile.Visible = false;
                    hypDoc.Visible = false;
                    lbl_Type.Text = "(C)";
                    if (hdnTotComDoc.Value != "0")
                    {
                        hypDoc.NavigateUrl = "";
                        if (hdnDocFile.Value != "")
                        {
                            hypDoc.Visible = true;
                            hypDoc.Text = "View Document";
                            hypDoc.ToolTip = "Clicke here to view the uploaded file";

                            //by vaseem on 24-12-2013
                            hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnComDocFile.Value;
                            // hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;
                            //End
                           
                            
                            lnk_removeFile.Visible = true;
                            lnk_removeFile.Text = "||Detach";
                            lblDoc.Visible = false;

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
                    //*******jitendra as on 25.04.2015*************************************//
                    if (ViewState["DocID"].ToString() == "103")
                    {
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                    //***********End****************************************************//
                    hypDoc.Visible = false;
                    lnkComDoc.Visible = false;
                    lblDoc.Visible = true;
                    lbl_Type.Text = "(N)";
                    if (hdnDocFile.Value != "")
                    {
                        lblDoc.Visible = false;
                        hypDoc.Visible = true;
                        hypDoc.Text = "View Document";

                        //by vaseem on 24-12-2013
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                        //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                        //End
                        
                        hypDoc.NavigateUrl = myDocURL;
                        lnk_removeFile.Visible = true;
                        lnk_removeFile.Text = "||Remove File";
                        //btnAttach.Text = "Update";
                    }
                    if (DocID.Value == "10")
                    {
                        lblStarMsg.Visible = true;
                    }
                    if (DocID.Value == "0" || DocID.Value == "1" || DocID.Value == "8")
                    {
                        lnk_removeFile.Visible = false;
                    }
                }
                //***********Added By Jitendra as on 23.06.2015*******************//
                if (hdnClrUpload.Value == "Y")
                    lnk_removeFile.Visible = true;
                else
                    lnk_removeFile.Visible = false;
                //main if and else part ends
                //**********************End****************************************//
             
            }
        }

        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    string MassageST = Ex.Message + " On " + Ex.StackTrace;
        //    LGN.Open();
        //    int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
        //    LGN.Close();
        //}

        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //}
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
    //protected void DL_DocMain_ItemDataBound(object sender, DataListItemEventArgs e)
    //{
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    try
    //    {
    //        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    //        {
    //            DataTable Table_Doc = new DataTable();
    //            Table_Doc = (DataTable)Session["Table_Doc"];
    //            GridView GV_Document = (GridView)e.Item.FindControl("GV_Document");
    //            HiddenField hdnIECODE = (HiddenField)e.Item.FindControl("hdnIECODE");
    //            DataTable dt = new DataTable();
    //            DataRow[] foundrows = Table_Doc.Select(" IECODE = '" + hdnIECODE.Value + "' OR IECODE IS NULL");

    //            DataColumn dcDocID = new DataColumn("DocID");
    //            dcDocID.DataType = System.Type.GetType("System.Int32");
    //            dt.Columns.Add(dcDocID);

    //            DataColumn dcDocName = new DataColumn("DocName");
    //            dt.Columns.Add(dcDocName);

    //            DataColumn dcDocFile = new DataColumn("DocFile");
    //            dt.Columns.Add(dcDocFile);

    //            DataColumn dcUPLOADFlag = new DataColumn("UPLOADFlag");
    //            dt.Columns.Add(dcUPLOADFlag);

    //            DataColumn dcIECODE = new DataColumn("IECODE");
    //            dt.Columns.Add(dcIECODE);

    //            DataColumn dcCommonDocument = new DataColumn("CommonDocument");
    //            dt.Columns.Add(dcCommonDocument);

    //            for (int i = 0; i < foundrows.Length; i++)
    //            {
    //                dt.ImportRow(foundrows[i]);
    //            }


    //            DataView dv = new DataView(dt);
    //            dv.Sort = "DocID";
    //            GV_Document.DataSource = dv;
    //            GV_Document.DataBind();
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        string MassageST = Ex.Message + " On " + Ex.StackTrace;
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    //        LGN.Close();
    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/ClarificationAppList.aspx");
    }
    protected void Btn_GoBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/ClarificationAppList.aspx");
    }
    protected void lnkComDoc_Click(object sender, EventArgs e)
    {
        PrintGridHeader();
        LinkButton lnkBtn = (LinkButton)sender;
        // GridViewRow row = (GridViewRow)btn.NamingContainer;
        HiddenField DocID = (HiddenField)lnkBtn.FindControl("hdnDocID");
        BindListofDocument(Convert.ToInt32(DocID.Value));
        MPE1.Show();


    }
    private void BindListofDocument(int docId)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        ImporterDataTypes myProp = new ImporterDataTypes();
        //myProp.UserID = Session["USERID"].ToString();
        myProp.UploadedBy = Session["USERID"].ToString();
        myProp.DocId = docId;
        myProp.QType = "1";
        myProp.ConsignmentID = CID;
        myProp.IECODE = Session["IECODE"].ToString();
        // GetRefNo();
        // myProp.ConRefNo = Hdn_RefNo.Value;
        client.Open();
        DataSet ds = client.GetComDocDtls(myProp);
        client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {

            gridListofDoc.DataSource = ds.Tables[0];
            gridListofDoc.DataBind();

        }
    }
    protected void lnk_removeFile_Click(object sender, EventArgs e)
    {
        LinkButton lnk_removeFile = (LinkButton)sender;
        GridViewRow itm = (GridViewRow)lnk_removeFile.NamingContainer;
        HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
        HiddenField DocFile = (HiddenField)itm.FindControl("hdnDocFile");
        HiddenField comDocFile = (HiddenField)itm.FindControl("hdnComDocFile");
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            //myProp.CreatedBy = Session["USERID"].ToString();
            myProp.DocId = Convert.ToInt32(DocID.Value);
            myProp.UploadedBy = Session["USERID"].ToString();
            myProp.ConsignmentID = Session["CID_A"].ToString();
            if (lnk_removeFile.Text == "||Detach")
            {
                myProp.DocFile = comDocFile.Value;
                myProp.QType = "4";
                //myProp.FileUploadDt = fileUploadDt.Value;
                int returnVal = client.DeleteDocforClarification(myProp);
                if (returnVal == 1)
                {
                    bind_Documents();
                }
            }
            else
            {
                // int i = client.DeleteDocument(LicenseNo, DocID.Value, DocFile.Value);
                myProp.DocFile = DocFile.Value;
                myProp.QType = "3";

                //by vaseem on 24-12-2013
                string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + DocFile.Value;
                //string filePath = "../writereaddata/" + DocFile.Value;
                //End
                
                
                //string serverPath = Server.MapPath(filePath);
                client.Open();
                int returnVal = client.DeleteDocforClarification(myProp);
                client.Close();
                if (returnVal == 1)
                {
                    if (File.Exists(filePath))
                    {
                        //Deletes the file from the Physical path on the server
                        File.Delete(filePath);
                    }
                    bind_Documents();

                }


            }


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

        PrintGridHeader();
        //string DocumentID = DocID.Value;


    }
    protected void btnAttach1_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CHAClient client = new CHAClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        string FilePath = "";
        try
        {

            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.
            //Finds the controls in the gridview row.
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
            HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");
            Button btnAtch = (Button)itm.FindControl("btnAttach");

            //****Added By Jitendra as on 09.09.2014***********************//
            Label lblErrBOEAttGA = (Label)itm.FindControl("lblErrBOEAttGA");
            lblErrBOEAttGA.Visible = false;
            //******************end****************************************//
            // HiddenField hdnDocFileNm = (HiddenField)itm.FindControl("hdnDocFile");


            if ((inpFile.PostedFile.FileName == ""))
            {
                // lblAppMsg.Text = "Error - a file name must be specified.";
            }
            else
            {
                int fileSize = inpFile.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                ImporterDataTypes myProp = new ImporterDataTypes();
                IMPORTERClient client1 = new IMPORTERClient();

                //************ADDED BY JITENDRA AS ON 18.06.2015***********************//
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string datetime1 = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext1 = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                string fileName1 = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM") + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime1 + ext1;
                 FilePath = path1 + "\\" + fileName1;
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName1);
                Session["Path1"] = FilePath.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        inpFile.Visible = true;
                        btnAtch.Visible = true;
                        hypDoc.Visible = false;
                        hdnCommonDoc.Visible = false;
                        // revd.Visible = false;
                        lblErrBOEAttGA.Visible = true;
                        lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else 
                {

                    if (File.Exists(Session["Path1"].ToString()))
                    {
                        //Deletes the file from the Physical path on the server
                        File.Delete(Session["Path1"].ToString());
                    }
                    if (DocID.Value == "12" || DocID.Value == "2" || DocID.Value == "4" || DocID.Value == "5" || DocID.Value == "28" || DocID.Value == "29")
                    {
                        //string path = Server.MapPath("../writereaddata");
                        string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                        string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                        //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                        //**************By jitendra as  on 19-01-2015************************//

                        string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                        FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                        string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                        string FilePath1 = path + FilePath;
                        fileName = FilePath + "/" + fileName;
                        if (!Directory.Exists(FilePath1))
                        {
                            Directory.CreateDirectory(FilePath1);
                        }
                        //*********************End*****************************************//
                        myProp.QType = "1";
                        myProp.IECODE = Session["IECODE"].ToString();
                        myProp.DocId = Convert.ToInt32(DocID.Value);
                        myProp.DocName = DocName.Value;
                        myProp.DocFile = fileName;
                        myProp.CreatedBy = Session["IECODE"].ToString();
                        myProp.ConsignmentID = Session["CID_A"].ToString();
                        client1.Open();
                        int rtnVal = client1.UpdtComDocforClarification(myProp);
                        //client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, IECODE.ToString(), IECODE.ToString(), hdnCommonDoc.Value, Hdn_RefNo.Value);
                        client1.Close();
                        if (rtnVal == 1)
                        {
                            //by vaseem on 24-12-2013
                            clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                            //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                            //End

                            bind_Documents();
                        }
                    }

                    else
                    {
                        //string path = Server.MapPath("../writereaddata");
                        string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                        string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                        //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                        //**************By jitendra as  on 19-01-2015************************//

                        string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                        FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                        string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                        string FilePath1 = path + FilePath;
                        fileName = FilePath + "/" + fileName;
                        if (!Directory.Exists(FilePath1))
                        {
                            Directory.CreateDirectory(FilePath1);
                        }
                        //*********************End*****************************************//
                        myProp.QType = "5";
                        myProp.DocName = DocName.Value;
                        myProp.DocFile = fileName;
                        myProp.DocId = Convert.ToInt32(DocID.Value);
                        myProp.ConsignmentID = Session["CID_A"].ToString();
                        //IMPORTERClient client1 = new IMPORTERClient();
                        client1.Open();
                        int rtnVal = client1.UpdateDocforClarification(myProp);
                        client1.Close();
                        if (rtnVal == 1)
                        {
                            //by vaseem on 24-12-2013
                           clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                            //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                            //End
                            bind_Documents();
                        }

                        //by vaseem on 24-12-2013
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                        //string myDocURL = "../writereaddata/" + fileName;
                        //End

                        hypDoc.Visible = true;
                        hypDoc.NavigateUrl = myDocURL;
                        hypDoc.Target = "_blank";

                    }

                }

                //client = new CHAClient();
                //client.Open();
                ////client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, IECODE.ToString(), IECODE.ToString(), hdnCommonDoc.Value, Hdn_RefNo.Value);
                //client.Close();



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
        PrintGridHeader();
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

        PrintGridHeader();
    }
    protected void linkAttach_Click(object sender, EventArgs e)
    {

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
        impObj.ConRefNo = Session["CID_A"].ToString();
        impObj.QType = "2";
        try
        {
            client.Open();
            int outVal = client.InsertDocforClarification(impObj);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                bind_Documents();
                MPE1.Show();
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
        PrintGridHeader();
    }
    protected void linkRemove_Click(object sender, EventArgs e)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)linkBtn.NamingContainer;
        HiddenField DocID = (HiddenField)gvr.FindControl("hdnDocId");
        HiddenField hdnDocFile = (HiddenField)gvr.FindControl("hdnDocFile");

        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "4";
            myProp.ConsignmentID = Session["CID_A"].ToString();
            myProp.DocId = Convert.ToInt32(DocID.Value);
            myProp.DocFile = hdnDocFile.Value;
            myProp.UploadedBy = Session["USERID"].ToString();
            client.Open();
            int outVal = client.DeleteDocforClarification(myProp);
            client.Close();

            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                bind_Documents();
                MPE1.Show();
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
        PrintGridHeader();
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
            //string documentPath = "../writereaddata/" + hdnDocFile.Value;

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
    private bool ValidateDocuments()
    {
        bool flag = false;
        int countFlag = 0;
        for (int i = 0; i < GV_Document.Rows.Count; i++)
        {
            Label lblDocNm = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDocName");
            HyperLink hypDoc = (HyperLink)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
            HiddenField hdnDocID = (HiddenField)GV_Document.Rows[i].Cells[2].FindControl("hdnDocID");
            //Country Of Origin Certificate
            if (hdnDocID.Value == "10")
            {

                if (hypDoc.NavigateUrl == "")
                {

                    lbl_ER.Text = "Please upload the Mandatory Document(s)";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }
            }

            if (hdnDocID.Value == "2" || hdnDocID.Value == "28")
            {
                if (hypDoc.NavigateUrl != "")
                {
                    countFlag += 1;
                }

            }

        }

        if (countFlag == 0)
        {
            lbl_ER.Text = "Please upload the Mandatory Document(s)";
            lbl_ER.Visible = true;
            ER.Visible = true;
            return flag;
        }
        else
        {
            flag = true;
        }


        return flag;

    }
    protected void drpdwn_NImportpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpdwn_NImportpurpose.SelectedValue == "4")
        {
            //lblImpTypeHead.Visible = true;
            ////lblImpTypeHead1.Visible = true;
            //txtImpDet.Visible = true;
            TR_OtherPurpose.Visible = true;
        }
        else
        {
            //lblImpTypeHead.Visible = false;
            ////lblImpTypeHead1.Visible = false;
            //txtImpDet.Visible = false;
            TR_OtherPurpose.Visible = false;
        }
        PrintGridHeader();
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
        PrintGridHeader();
        //lblImpTypeHead.Visible = false;
        //txtImpDet.Visible = false;
    }

    void GetAppForClarify()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the application details which clarification is required by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.GetAppForClarify(CID);
            client.Close();



            drpdwn_PortofEntry.DataSource = ds.Tables[2];
            drpdwn_PortofEntry.DataTextField = "PNAME";
            drpdwn_PortofEntry.DataValueField = "PID";
            drpdwn_PortofEntry.DataBind();
            drpdwn_PortofEntry.Items.Insert(0, new ListItem("-Select-", "0"));


            ddlSourceCountry.DataSource = ds.Tables[3];
            ddlSourceCountry.DataTextField = "CNAME";
            ddlSourceCountry.DataValueField = "CCODE";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));


            lst_TransitCountry.DataSource = ds.Tables[3];
            lst_TransitCountry.DataTextField = "CNAME";
            lst_TransitCountry.DataValueField = "CCODE";
            lst_TransitCountry.DataBind();
            lst_TransitCountry.Items.Insert(0, new ListItem("-Select-", "0"));

            if (ds.Tables[0].Rows.Count > 0)
            {

                if (ds.Tables[0].Rows[0]["AppType"].ToString() == "G")
                {
                    Session["AppType"] = "G";
                    TR_ReImport.Visible = false;


                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "P")
                {
                    TR_ReImport.Visible = false;
                    Session["AppType"] = "P";

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "R")
                {
                    Session["AppType"] = "R";
                    TR_ReImport.Visible = true;


                    string ReImportprps = ds.Tables[0].Rows[0]["ReImpPurpose"].ToString();
                    string ReImportp = null;

                    foreach (ListItem list in drpReImpPurpose.Items)
                    {
                        if (ReImportprps == list.Text)
                        {
                            ReImportp = list.Value;
                            break;
                        }

                    }


                    drpReImpPurpose.SelectedValue = ReImportp;
                    txtReImportRsn.Text = ds.Tables[0].Rows[0]["ReImpReason"].ToString();


                }
            }
            else
            {
                TR_ReImport.Visible = false;

            }
            if (ds.Tables[1].Rows.Count > 0)
            {


                //lbl_ConID.Text = ds.Tables[1].Rows[0]["ConsignmentID"].ToString();
                txtIGMNo.Text = ds.Tables[1].Rows[0]["IGMNumber"].ToString();
                txtIGMDate.Text = ds.Tables[1].Rows[0]["IGMDate"].ToString();//Added by Asad(16102014) for Shelflife calculation
                hdnKBOE.Value = ds.Tables[1].Rows[0]["IsKachaBOE"].ToString();//Added by Asad(22082014)
                txtConsDesc.Text = ds.Tables[1].Rows[0]["Description"].ToString();

                ddlSourceCountry.SelectedValue = ds.Tables[1].Rows[0]["SourceCountry"].ToString();

                string Imprs = ds.Tables[1].Rows[0]["ImportPurpose"].ToString();

                string IMPPrs = null;

                foreach (ListItem list in drpdwn_Importpurpose.Items)
                {
                    if (Imprs == list.Text)
                    {
                        IMPPrs = list.Value;
                        break;
                    }

                }

                drpdwn_Importpurpose.SelectedValue = IMPPrs;

                if (drpdwn_Importpurpose.SelectedValue.ToString() == "1")
                {
                    drpdwn_CImportpurpose.Visible = true;
                    string SbImportPrpseCI = ds.Tables[1].Rows[0]["SubImportPurpose"].ToString();
                    string SbImportCI = null;

                    foreach (ListItem list in drpdwn_CImportpurpose.Items)
                    {
                        if (SbImportPrpseCI == list.Text)
                        {
                            SbImportCI = list.Value;
                            break;
                        }

                    }
                    drpdwn_CImportpurpose.SelectedValue = SbImportCI;
                }

                else if (drpdwn_Importpurpose.SelectedValue.ToString() == "2")
                {
                    drpdwn_NImportpurpose.Visible = true;

                    string SbImportPrpse = ds.Tables[1].Rows[0]["SubImportPurpose"].ToString();
                    string SbImport = null;

                    foreach (ListItem list in drpdwn_NImportpurpose.Items)
                    {
                        if (SbImportPrpse == list.Text)
                        {
                            SbImport = list.Value;
                            break;
                        }

                    }
                    drpdwn_NImportpurpose.SelectedValue = SbImport;

                    if (drpdwn_NImportpurpose.SelectedValue.ToString() == "4")
                    {
                        TR_OtherPurpose.Visible = true;
                        txtImportprpseother.Text = ds.Tables[1].Rows[0]["PurposeRemark"].ToString();
                    }
                    else
                    {
                        TR_OtherPurpose.Visible = false;
                    }
                }


                string[] Transit = ds.Tables[1].Rows[0]["TransitCountry"].ToString().Split(',');
                if (Transit.Length != 0)
                {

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

                //lst_TransitCountry.SelectedValue = ds.Tables[1].Rows[0]["TransitCountry"].ToString();

                drpdwn_PortofEntry.SelectedValue = ds.Tables[1].Rows[0]["PortofEntry"].ToString().Trim();
                drpdwn_ModeofEntry.SelectedValue = ds.Tables[1].Rows[0]["ModeofEntry"].ToString();
                drpdwn_ModeofEntry.SelectedValue = ds.Tables[1].Rows[0]["ModeofEntry"].ToString();
                Session["trnstCntry"] = ds.Tables[1].Rows[0]["TransitCountry"].ToString();

                txtPrefferedDate.Text = ds.Tables[1].Rows[0]["PS_DATE"].ToString();

                string Timegap = ds.Tables[1].Rows[0]["PS_TIME"].ToString();
                string Tmeval = null;

                foreach (ListItem list in drpTimegap.Items)
                {
                    if (Timegap == list.Text)
                    {
                        Tmeval = list.Value;
                        break;
                    }

                }

                drpTimegap.SelectedValue = Tmeval;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtBOEGA.Text = ds.Tables[0].Rows[0]["BillofEntry"].ToString();
                    txtBOEDateGA.Text = ds.Tables[0].Rows[0]["BillofEntryDate1"].ToString();
                    //txtManufacturer.Text = ds.Tables[0].Rows[0]["MnfDtl"].ToString();
                    //txtExporter.Text = ds.Tables[0].Rows[0]["ExpDtl"].ToString();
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

    bool ValidateUpdateConsignmentDetails()
    {

        /// <summary>
        /// Purpose                     : This Function is used to validate the condition(s) on the page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        bool flag = true;
        string sErrMsg = " Application could not be submitted due to:";
         // Added By nandan Rai date (30/01/2016) for check PADR wise condition
        if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"].ToString())))
        {
            if (Session["IMPPADR"].ToString() != "PADR")
            {
                 // new Modifie BY Nandan Rai date (04/03/2015)
                if (hdnKBOE.Value != "Y")
                {
                    if (txtIGMNo.Text == "")
                    {
                        flag = false;
                        Div2.Visible = true;
                        lblAppMsg.Text = sErrMsg + " IGM number can not empty.";
                    }
                }
            }
        }
        else
        {
             // new Modifie BY Nandan Rai date (04/03/2015)
            if (hdnKBOE.Value != "Y")
            {
                if (txtIGMNo.Text == "")
                {
                    flag = false;
                    Div2.Visible = true;
                    lblAppMsg.Text = sErrMsg + " IGM number can not be empty.";
                }
            }
        }
        //  *******  End Nandan Rai **************//

        if (drpdwn_PortofEntry.SelectedValue.ToString() == "0")
        {
            flag = false;
            Div2.Visible = true;
            lblAppMsg.Text = sErrMsg + " Please select Port of Entry.";
        }

        //if (txtConsDesc.Text == "")
        //{
        //    flag = false;

        //    Div2.Visible = true;
        //    lblAppMsg.Text = sErrMsg + " Please Enter the consignment description.";
        //}

        if (drpdwn_ModeofEntry.SelectedValue.ToString() == "0")
        {
            flag = false;
            Div2.Visible = true;
            lblAppMsg.Text = sErrMsg + " Please select mode of entry.";
        }
        if (ddlSourceCountry.SelectedValue.ToString() == "0")
        {
            flag = false;

            Div2.Visible = true;
            lblAppMsg.Text = sErrMsg + " Please select Export of country";
        }
        //********** Added By nandan Rai date (30/01/2016) for check PADR wise condition**********
        if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"].ToString())))
        {
            if (Session["IMPPADR"].ToString() != "PADR")
            {
                if (txtBOEGA.Text == "")
                {
                    flag = false;

                    Div2.Visible = true;
                    lblAppMsg.Text = sErrMsg + " Please Enter Bill of Entry.";
                }

                if (txtBOEDateGA.Text == "")
                {
                    flag = false;

                    Div2.Visible = true;
                    lblAppMsg.Text = sErrMsg + " Please select bill of entry date.";
                }
            }
        }
        else
        {
            if (txtBOEGA.Text == "")
            {
                flag = false;

                Div2.Visible = true;
                lblAppMsg.Text = sErrMsg + " Please Enter Bill of Entry.";
            }
            if (txtBOEDateGA.Text == "")
            {
                flag = false;

                Div2.Visible = true;
                lblAppMsg.Text = sErrMsg + " Please select bill of entry date.";
            }
        }
        //******************  End Nandan Rai***************************************

        if (drpdwn_Importpurpose.SelectedValue.ToString() != "0")
        {
            if (drpdwn_Importpurpose.SelectedValue.ToString() == "2" && drpdwn_NImportpurpose.SelectedValue.ToString() == "4")
            {

                if (txtImportprpseother.Text == "")
                {
                    flag = false;

                    Div2.Visible = true;
                    lblAppMsg.Text = sErrMsg + " Please enter the other purpose for import.";
                }
            }
        }
        //else
        //{
        //    flag = true;
        //}

        if (Session["AppType"].ToString() == "R")
        {
            if (drpReImpPurpose.SelectedValue.ToString() == "0")
            {
                flag = false;

                Div2.Visible = true;
                lblAppMsg.Text = sErrMsg + " Please enter Purpose of Re-Import";
            }

            if (txtReImportRsn.Text == "")
            {
                flag = false;

                Div2.Visible = true;
                lblAppMsg.Text = sErrMsg + " Please enter Reasion of Re-Import";
            }

        }
        //********** Added By nandan Rai date (30/01/2016) for check PADR wise condition**********
        //if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"].ToString())))
        //{
        //    if (Session["IMPPADR"].ToString() != "PADR")
        //    {

        //        if (txtPrefferedDate.Text == "")
        //        {
        //            flag = false;

        //            Div2.Visible = true;
        //            lblAppMsg.Text = sErrMsg + " Please select preferred date for sampling.";
        //        }
        //        else
        //        {
        //            DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        //            formatNew.ShortDatePattern = "dd/MM/yyyy";

        //            string PrefDate = txtPrefferedDate.Text.ToString();
        //            string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


        //            DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
        //            DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);



        //            if (PrefDateA < CurrentDateA)
        //            {
        //                flag = false;

        //                Div2.Visible = true;
        //                lblAppMsg.Text = sErrMsg + " Preferred Date of Sampling cannot be earlier than today`s date.";

        //                //sErrMsg = sErrMsg + " Preferred Date of Sampling cannot be earlier than today`s date.";
        //            }

        //        }
        //    }
        //}
        //else
        //{
        //    if (txtPrefferedDate.Text == "")
        //    {
        //        flag = false;

        //        Div2.Visible = true;
        //        lblAppMsg.Text = sErrMsg + " Please select preferred date for sampling.";
        //    }
        //    else
        //    {
        //        DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        //        formatNew.ShortDatePattern = "dd/MM/yyyy";

        //        string PrefDate = txtPrefferedDate.Text.ToString();
        //        string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


        //        DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
        //        DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);



        //        if (PrefDateA < CurrentDateA)
        //        {
        //            flag = false;

        //            Div2.Visible = true;
        //            lblAppMsg.Text = sErrMsg + " Preferred Date of Sampling cannot be earlier than today`s date.";

        //            //sErrMsg = sErrMsg + " Preferred Date of Sampling cannot be earlier than today`s date.";
        //        }

        //    }
        //}
        //***************  End Nandan Rai *************************
          //********** Added By nandan Rai date (30/01/2016) for check PADR wise condition**********
        if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"].ToString())))
        {
            if (Session["IMPPADR"].ToString() != "PADR")
            {
                //if (drpTimegap.SelectedValue.ToString() == "0")
                //{
                //    flag = false;

                //    Div2.Visible = true;
                //    lblAppMsg.Text = sErrMsg + " Please select Preferred time of Sampling";
                //}
                //else
                //{
                //    //Preffer Time for sample.
                //}
            }
        }
        else
        {
            if (drpTimegap.SelectedValue.ToString() == "0")
            {
                flag = false;

                Div2.Visible = true;
                lblAppMsg.Text = sErrMsg + " Please select Preferred time of Sampling";
            }
            else
            {
                //Preffer Time for sample.
            }
        }
        //**************  End Nandan Rai **************************

        if (txtRemark.Text.Trim() == "")
        {
            flag = false;
            lblRemErr.Visible = true;
            Div_remark.Visible = true;
        }
        else
        {
            lblRemErr.Visible = false;
            Div_remark.Visible = false;
        }

        return flag;
    }

    void UpdateConsignmentDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to update the application(s) detail which is clarified by Importer.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        ImporterDataTypes MyProp = new ImporterDataTypes();
        try
        {
            MyProp.IGMNumber = txtIGMNo.Text.Trim().Replace("'", "");
            MyProp.IGMDate = txtIGMDate.Text.Trim().Replace("'", "");// For shelf life calculation
            MyProp.Description = txtConsDesc.Text.Trim().Replace("'", "");
            MyProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Trim().ToString();
            MyProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text;
            MyProp.SourceCountry = ddlSourceCountry.SelectedValue.Trim().ToString();


            string TransitCountry = "";

            if (lst_TransitCountry.SelectedIndex == 0 || lst_TransitCountry.SelectedIndex==-1)
            {
                TransitCountry = "NA";
            }
            else
            {
                foreach (ListItem Item in lst_TransitCountry.Items)
                {
                    if (Item.Selected == true)
                    {
                        TransitCountry = TransitCountry + Item.Text.Trim() + ",";
                    }
                }

                // TransitCountry= TransitCountry.Remove(TransitCountry.Trim().Length - 1, TransitCountry.Length);
                TransitCountry = TransitCountry.Substring(0, TransitCountry.Trim().Length - 1);
            }

            MyProp.TransitCountry = TransitCountry;

            MyProp.BillofEntry = txtBOEGA.Text.Trim();
            MyProp.BillofEntryDate = txtBOEDateGA.Text.Trim();

            MyProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Trim();

            if (drpdwn_Importpurpose.SelectedValue.ToString() == "1")
            {
                MyProp.SubImportPurpose = drpdwn_CImportpurpose.SelectedItem.Text.Trim();
            }
            else
            {
                MyProp.SubImportPurpose = drpdwn_NImportpurpose.SelectedItem.Text.Trim();
            }

            if (drpdwn_Importpurpose.SelectedValue.ToString() == "2" && drpdwn_NImportpurpose.SelectedValue.ToString() == "4")
            {
                MyProp.ImportPurposeDetils = txtImportprpseother.Text.Trim().Replace("'", "");
            }

            if (Session["AppType"].ToString() != "R")
            {
                MyProp.ReImpPurpose = "";
                MyProp.ReImpReason = "";

            }
            else
            {
                MyProp.ReImpPurpose = drpReImpPurpose.SelectedItem.Text.Trim();
                MyProp.ReImpReason = txtReImportRsn.Text.Trim().Replace("'", "");

            }

            MyProp.PrefferedDateForSampling = txtPrefferedDate.Text.Trim();
            MyProp.PrefferedTimeForSampling = drpTimegap.SelectedValue.ToString();
            MyProp.ConsignmentID = CID;
            MyProp.CFSLocation = drp_CFSMain.SelectedItem.Text;
            client.Open();
            int i = client.ClearifiedByUser(MyProp);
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
    /// <summary>
    /// For Edit product
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void lnkPrdEdit_OnClick(object sender, EventArgs e)
    {
        LinkButton lnkBtn = (LinkButton)sender;
        HiddenField hdnItemCode = (HiddenField)lnkBtn.FindControl("hdnItemCode");
        HiddenField hdnHSCode = (HiddenField)lnkBtn.FindControl("hdnProduct");
        lblMessageGA.Text = "";
        lblMessageGA.Visible = false;
        Session["ItemCodePrd"] = hdnItemCode.Value;
        trAddGADetails.Visible = true;
        BindDetailsforProduct(hdnItemCode.Value, hdnHSCode.Value);
       

    }
    void BindDetailsforProduct(string ItemCode, string Hscode)
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the product details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        CompositeDataTypes myProp = new CompositeDataTypes();
        myProp.ConsignmentID = CID;
        myProp.HSCode = Hscode;
        myProp.ItemCode = ItemCode;

        try
        {
            client.Open();
            ds = client.BindDetailsforProduct(myProp);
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
            drpCFSGA.SelectedValue = Convert.ToString(ds.Tables[2].Rows[0]["CFSId"]);
            drpCFSGA.Items.Insert(0, new ListItem("-Select-", "0"));



            DDL_COPMGA.DataSource = ds.Tables[3];
            DDL_COPMGA.DataTextField = "Country_Name";
            DDL_COPMGA.DataValueField = "Country_Code";
            DDL_COPMGA.DataBind();
            DDL_COPMGA.SelectedValue = Convert.ToString(ds.Tables[4].Rows[0]["CountryOPM"]);
            DDL_COPMGA.Items.Insert(0, new ListItem("-Select-", "0"));

            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["HSCode"])))
                txtHSCODEGA.Text = ds.Tables[4].Rows[0]["HSCode"].ToString();
            else
                txtHSCODEGA.Text = "";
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
                txtManufactureName.Text = ds.Tables[4].Rows[0]["ManufacturerDetails"].ToString();
            else
                txtManufactureName.Text = "";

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
            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["Imp_Address"])))
            //    txtImporterAddress.Text = ds.Tables[4].Rows[0]["Imp_Address"].ToString();
            //else
            //    txtImporterAddress.Text = "";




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

            string unit = ds.Tables[4].Rows[0]["Unit"].ToString();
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
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[5].Rows[0]["DocFile"].ToString()))) //*****************  Added by nandan rai date (22/01/2016) for doc null or not //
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

                //*****************  Added by nandan rai date (22/01/2016) for PADR CASE wish edit //
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[5].Rows[0]["Specimen_label"].ToString())))
                {
                    string myDocURLlabel = Convert.ToString(ds.Tables[5].Rows[0]["Specimen_label"]);

                    Div1.Visible = false;
                    Hdn_SpecimenCopy.Value = myDocURLlabel;
                    hlnk_SpecimenCopy.Visible = true;
                    hlnk_SpecimenCopy.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["Specimen_label"]); ;

                    ////Rqrdfld1.Visible = false;
                    Flp_SpecimenCopy.Visible = false;
                    RegularExpressionValidator12.Visible = false;
                    Btn_AttachSpcCopy.Visible = false;
                    Lnk_RemoveSpecimenCopy.Visible = true;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[5].Rows[0]["Ingredients_list"].ToString())))
                {
                    string myDocURLlist = Convert.ToString(ds.Tables[5].Rows[0]["Ingredients_list"]);
                    HdnIngredientDtls.Value = myDocURLlist;
                    Lbl_IngredientDtls.Visible = false;
                    hlnk_IngredientDtls.Visible = true;
                    hlnk_IngredientDtls.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["Ingredients_list"]); ;

                    //Rqrdfld.Visible = false;

                    Flp_IngredientDtls.Visible = false;
                    RegularExpressionValidator13.Visible = false;
                    Btn_IngredientDtls.Visible = false;
                    Lnk_RemoveIngredientDtls.Visible = true;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"].ToString())))
                {
                    string FilePhyPathDec = Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"].ToString());

                   // HdnEndDecl.Value = FilePhyPathDec.ToString();

                    //string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + HdnEndDecl.Value;
                   // LblErDcltrs.Visible = false;
                   // HylnkVw_EndDclrt.Visible = true;
                   // HylnkVw_EndDclrt.NavigateUrl = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"].ToString());

                   // Flp_EndDclrt.Visible = false;
                   // RegularExpressionValidator14.Visible = false;
                  //  btn_AttachEndDclr.Visible = false;
                   // Lnk_RmvEndDclrts.Visible = true;
                }


                // *******************  End Nandan Rai *********************************************//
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

            DDL_StorageConditionGA.SelectedValue = ds.Tables[4].Rows[0]["StorageCondition"].ToString();

            DDL_COPMGA.SelectedValue = ds.Tables[4].Rows[0]["CountryOPM"].ToString();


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
    void UpdateProductDetailsForAllApp()
    {
        /// <summary>
        /// Purpose                     : This function is used to update the item details which is added by the Applicant.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myProp = new CompositeDataTypes();

        myProp.HSCode = txtHSCODEGA.Text;
        myProp.ItemDesc = txt_ItemDBOE.Text;
        myProp.PkgsNo = txt_NFPkgsGA.Text;
        myProp.PkgngType = txt_TFPkgGA.Text;
        myProp.Qty = txtQtyGA.Text;
        myProp.Unit = drpUnitGA.SelectedItem.Text;
        myProp.ContainerNo = txtNoofContGA.Text;
        myProp.CountryImport = drpCFSGA.SelectedItem.Text;
        myProp.StorageCondition = DDL_StorageConditionGA.SelectedValue.ToString();
        myProp.COPM = DDL_COPMGA.SelectedValue.ToString();
        myProp.InvoiceValue = txtInvoiceGA.Text;
        myProp.ScientificName = txtScientificName.Text;
        myProp.DescOfAnimal = txtdescofanimal.Text;
        myProp.InvoiceNo = txtInvoiceNo.Text;
        myProp.InvoiceDate = txtInvoiceDate.Text;
        myProp.PermitNo = txtPermitNo.Text;
        myProp.PermitDate = txtpermitDate.Text;
        myProp.ImportPermit = ddlPermit.SelectedItem.ToString();
        myProp.ConsignmentID = CID;
        myProp.ItemCode = Session["ItemCodePrd"].ToString();
        //---------Added by Asad(28072014) for Shelf life calculation
        myProp.ManufacturerAddress = txtManufacturerAddress.Text.Replace("'", "''");
        myProp.ManufacturerDetails = txtManufactureName.Text.Replace("'", "''");
        myProp.CFSLocation = drpCFSGA.SelectedItem.ToString();
        myProp.InvoiceValue = txtInvoiceGA.Text.Replace("'", "''");
        myProp.ExRate = "";//txtExRateGA.Text.Replace("'", "''");

        //--------------------------------------------------------------
        try
        {
            client.Open();
            client.Update_ProductDetails(myProp);

            //by vaseem on 28-12-2013 for prddoc
            if (ddlproperietyp.SelectedIndex == 1 && flp_certification.Visible == false)
            {
                client.Update_ProductVsDocument(CID, Session["ItemCodePrd"].ToString(), "11", "Certificate of Analysis", Convert.ToString(Session["Prd_DocFileName"]), Convert.ToString(ViewState["IECODE"]), LicenseNo);
            }
            //end
            //***************  Added BY nandan Rai date (22/01/2016) for update PADR CASE //************
            //if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"].ToString())))
            //{
            client.Update_ProductVsDocument(CID, Session["ItemCodePrd"].ToString(), "11", "Ingredient details", HdnIngredientDtls.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
            client.Update_ProductVsDocument(CID, Session["ItemCodePrd"].ToString(), "11", "Specimen Copy of Label", Hdn_SpecimenCopy.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
           // client.Update_ProductVsDocument(CID, Session["ItemCodePrd"].ToString(), "11", "End Usage Declaration", HdnEndDecl.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
            //   }


            //*********************  End Nandan Rai date *********************************************

            client.Close();

            GetAppForClarify();

            trAddGADetails.Visible = false;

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

           
            string s = txtHSCODEGA.Text;
            if (s.Length > 8)
            {
                s = txtHSCODEGA.Text.Substring(0, 8);
            }
            client.Open();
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
    protected void lnkUpdateProduct_Click(object sender, EventArgs e)
    {
        if (ddlproperietyp.SelectedIndex == 1)
        {
            //if (flp_certification.Visible == true)
            //{
            //    Div1.Visible = true;
            //    lblprderror.Text = "Please Attached Correct Certification of Analysis File.";
            //    return;
            //}
            //else
            //{
            //    Div1.Visible = false;
            //    lblprderror.Text = "";
            //}
        }

        if (!CheckProductsFromProductMaster(txtHSCODEGA.Text.Substring(0, 8)))
        {

            lblMessageGA.Text = "Product doesn't exists.";
            Session["HSCodeTempApp"] = txtHSCODEGA.Text;
            Session["HSCodeTempDesc"] = txt_ItemDBOE.Text;
            MP_HSCode_Confirmation.Show();
        }
        else
        {
            bool flag = true;
            if (ValidateManfDate())
            {
                lblMessageGA.Visible = false;
                lblMessageGA.Text = "";
                UpdateProductDetailsForAllApp();

            }

        }

    }
    protected void lnkEditCancel_Click(object sender, EventArgs e)
    {
        trAddGADetails.Visible = false;
    }
    bool CheckProductsFromProductMaster(string HSCode)
    {
        /// <summary>
        /// Purpose                     : This function is used to check the product.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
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
    protected void BtnGo_Click(object sender, EventArgs e)
    {
        Response.Redirect("HSCode_Approval.aspx");
    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MP_HSCode_Confirmation.Hide();
    }
    protected void gvProductsGA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink lnkDocview = (HyperLink)e.Row.FindControl("lnkPrdDocView");
           // LinkButton lnkPrdEdit = (LinkButton)e.Row.FindControl("lnkPrdEdit");

            // Added By nandan Rai date (22/01/2016)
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
            //Added by Jitendra as on 11-Mar-2014
            HiddenField hdnItemCode = (HiddenField)e.Row.FindControl("hdnItemCode");
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
            DataTable dt = (DataTable)ViewState["ItemCode"];
            int Count = 0;
           

            // Added By nandan Rai date (04/02/2016) for PADR Case 

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(Session["IMPPADR"])))
                    {
                        if (Session["IMPPADR"].ToString() == "PADR")
                        {
                            if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString())
                            {
                                e.Row.Cells[10].Enabled = true;
                                Count += 1;
                                //lnkPrdEdit.Text = "EDIT";
                            }
                            else
                            {
                                if (Count == 0)
                                    e.Row.Cells[10].Enabled = false;
                                // lnkPrdEdit.Text = "N/A";
                            }
                        }
                        else
                        {
                            if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString() && hdnBOE.Value == dt.Rows[i]["BillofEntry"].ToString())
                            {
                                e.Row.Cells[10].Enabled = true;
                                Count += 1;
                                //lnkPrdEdit.Text = "EDIT";
                            }
                            else
                            {
                                if (Count == 0)
                                    e.Row.Cells[10].Enabled = false;
                                // lnkPrdEdit.Text = "N/A";
                            }
                        }
                    }
                    else
                    {
                        if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString() && hdnBOE.Value == dt.Rows[i]["BillofEntry"].ToString())
                        {
                            e.Row.Cells[10].Enabled = true;
                            Count += 1;
                            //lnkPrdEdit.Text = "EDIT";
                        }
                        else
                        {
                            if (Count == 0)
                                e.Row.Cells[10].Enabled = false;
                            // lnkPrdEdit.Text = "N/A";
                        }
                    }
                }
            }

            // End Nandan Rai 
            e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            //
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

            CHAClient client = new CHAClient();
            client.Open();
            client.Delete_ProductDocument(Convert.ToString(Session["CID_A"]), Convert.ToString(Session["ItemCodePrd"]));
            client.Close();
        }
    }

    protected void lnk_removecertification_Click(object sender, EventArgs e)
    {
        try
        {
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Session["Prd_DocFileName"]);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);

            CHAClient client = new CHAClient();
            client.Open();
            client.Delete_ProductDocument(Convert.ToString(Session["CID_A"]), Convert.ToString(Session["ItemCodePrd"]));
            lnk_removecertification.Visible = false;
            hlnk_viewcertification.Visible = false;

            flp_certification.Visible = true;
            btn_AttachCertification.Visible = true;
        }
        catch (Exception ec)
        {

        }
    }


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
                lblMessageGA.Text = "Select File to Attach";
                return;
            }
            else
            {
                int fileSzEOG = flp_certification.PostedFile.ContentLength;
                if (fileSzEOG > 3145728)
                {
                    Div1.Visible = true;
                    lblMessageGA.Text = "File size exceeds  3 MB";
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
                //*********************End*****************************************//
                clsFileUpload.CHA_Doc_Save(flp_certification, fileName);
                Session["Prd_DocFileName"] = fileName;
                Session["Prd_DocId"] = doc_ID;
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                hlnk_viewcertification.NavigateUrl = myDocURL;

                hlnk_viewcertification.Visible = true;
                lnk_removecertification.Visible = true;
                btn_AttachCertification.Visible = false;
                flp_certification.Visible = false;
                Div1.Visible = false;
                //************ADDED BY JITENDRA AS ON 18.06.2015************************************//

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
                        lblMessageGA.Visible = true;
                        lblMessageGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                //***************END******************************************************//

            }
        }
        catch (Exception exc)
        {

        }
    }

    void HideControls()
    {
        /// <summary>
        /// Purpose                     : This function is used to hide the page controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        //txtIGMNo.Enabled = false;
        drpdwn_PortofEntry.Enabled = false;
        txtConsDesc.Enabled = true;
        drp_CFSMain.Enabled = true;
        drpdwn_ModeofEntry.Enabled = true;
        ddlSourceCountry.Enabled = false;
        lst_TransitCountry.Enabled = true;
        drpdwn_Importpurpose.Enabled = false;
        //txtImpDet.Enabled = false;
        //txtIECODEGA.Enabled = false;
        //txtNameThreeGA.Enabled = false;
        //txtImporterAddress.Enabled = false;
        txtBOEGA.Enabled = false;
        txtBOEDateGA.Enabled = false;
        //txtHSCODE.Enabled = false;
        //txtitmDesc.Enabled = false;
        //txtExporter.Enabled = false;
        //txtManufacturer.Enabled = false;
        //txtTotQty.Enabled = false;
        //drpUnitAll.Enabled = false;
        //txtIECODE.Enabled = false;
        //txtNameThree.Enabled = false;
        //txtBOE.Enabled = false;
        //txtBOEDate.Enabled = false;
        //txtQty.Enabled = false;
        //drpUnit.Enabled = false;
        //drpCFSLocation.Enabled = false;
        //txtInvoice.Enabled = false;
        //txtNoofCont.Enabled = false;
        //inpFileEO.Enabled = false;
        //inpFileBOE.Enabled = false;
        //inpFileEUB.Enabled = false;
        txtHSCODEGA.Enabled = false;
        txt_ItemDBOE.Enabled = false;
        txt_NFPkgsGA.Enabled = true;
        txt_TFPkgGA.Enabled = false;
        txtExpDetails.Enabled = false;
        txtManufactureName.Enabled = false;
        txtQtyGA.Enabled = true;
        drpUnitGA.Enabled = false;
        txtNoofContGA.Enabled = false;
        drpCFSGA.Enabled = true;
        DDL_StorageConditionGA.Enabled = true;
        DDL_COPMGA.Enabled = false;
        txtInvoiceGA.Enabled = true;
        ddlproperietyp.Enabled = false;
        flp_certification.Enabled = true;
        //DDL_StorageConditionGA.Enabled = false;
        //Added by jitendra as on 02/05/2014
       // txtHSCODE.Enabled = false;
       // txtitmDesc.Enabled = false;
        img_Cal.Visible = false;
        //txtIGMDate.Enabled = false;
    }

    /// <summary>
    /// Purpose                     : BIND EDIT INFO TO BE SCRUTINIZED.
    /// Created by                  : JITENDRA KUMAR
    /// Created on                  : FEB 2012
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By JITENDRA on 21-02-2014.
    /// Modification History        : Comments Added by JITENDRA on 21  FEB 2012
    /// </summary>
    void BindEdiInfo()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            ViewState["Product"] = "F";
            ViewState["BOE"] = "F";
            ViewState["CFS"] = "F";
            ViewState["CHA"] = "F";
            ViewState["DOC"] = "F";
            client.Open();
            DataSet ds = client.BindEditInfoDtls(Session["CID_A"].ToString());
            client.Close();
            DataTable dt = ds.Tables[1];
            ViewState["ItemCode"] = ds.Tables[4]; //Added  By  Jitendra as 12Mar 2014
            
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["EditInfoId"].ToString() == "1")
                    {
                        txtBOEGA.Enabled = true;
                        ViewState["BOE"] = "B";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "2")
                    {
                        txtBOEDateGA.Enabled = true;
                        img_Cal.Visible = true;
                        ViewState["BOE"] = "B";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "3")
                    {
                        drpCFSGA.Enabled = true;
                        ViewState["CFS"] = "C";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "4")
                    {
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "5")
                    {
                        
  			ViewState["Product"] = "P";
                        txt_ItemDBOE.Enabled = true;
                        ddlproperietyp.Enabled = true;
                        flp_certification.Enabled = true;
                        txt_NFPkgsGA.Enabled = true;
                        txt_TFPkgGA.Enabled = true;
                        txtExpDetails.Enabled = true;
                      //  txtManDetails.Enabled = true;
                        txtQtyGA.Enabled = true;
                        txtInvoiceGA.Enabled = true;
                        drpUnitGA.Enabled = true;
                        drpCFSGA.Enabled = true;
                        txtNoofContGA.Enabled = true;
                         //Added by Asad as on 12/05/2014
                        DDL_COPMGA.Enabled = true;
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "6")
                    {
                        ddlSourceCountry.Enabled = true;
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "7")
                    {
                        drpdwn_ModeofEntry.Enabled = true;
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "8")
                    {
                        ViewState["CHA"] = "CHA";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "9")
                    {
                        ViewState["DOC"] = "DOC";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "10")
                    {
                        txtIGMNo.Enabled = true;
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

    void SaveEditInfoDetails()
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : Jitendra KUMAR
        /// Created on                  : Feb 2014
        /// Modification History        : ..
        /// Modification History        : Comments Added by jitendra on 11 Mar 2014
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindEditInfoDtls(Session["CID_A"].ToString());
            DataTable dt = ds.Tables[1];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int a = client.InsertEditInfoDtls(dt.Rows[i]["EditInfoId"].ToString(), Session["CID_A"].ToString(), "Y", null, null, (dt.Rows[i]["ConsIncrementId"].ToString()));
                }
            }
            client.Close();
         }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
           // lbl_ClarMessage.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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

    public bool ValidateManfDate()
    {
        /// <summary>
        /// Purpose                     : This function is used to validate Manf. Date against IGM Date.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        if (txtIGMDate.Text != "" && txtManfDate.Text != "")
        {
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";

            DateTime IGMDate = DateTime.Parse(txtIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
            DateTime ManfDate = DateTime.Parse(txtManfDate.Text, format);
         if (IGMDate < ManfDate)
            {
               
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Manufacturing Date can not be greater than IGM/Arrival Date.')", true);
                return false;
            }
            else
            {
              return true;
            }
        }
        else
        {
            return true;
        }
    }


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
                        Div1.Visible = true;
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

                    Flp_SpecimenCopy.Visible = false;
                    RegularExpressionValidator12.Visible = false;
                    Btn_AttachSpcCopy.Visible = false;
                    Lnk_RemoveSpecimenCopy.Visible = true;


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
     /// <summary>
    /// Purpose                     : This function is used to delete the Specimen Copy of PADS application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Comments Added by jitendra on 11/06/2016
    /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_SpecimenCopy.Value);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);

            //client.Delete_ProductVsDocuments(CID, "", "Specimen Copy of Label");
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

                    Flp_IngredientDtls.Visible = false;
                    RegularExpressionValidator13.Visible = false;
                    Btn_IngredientDtls.Visible = false;
                    Lnk_RemoveIngredientDtls.Visible = true;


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
        /// <summary>
        /// Purpose                     : This function is used to delete the Specimen Copy of PADS application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();


        try
        {
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(HdnIngredientDtls.Value);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);
           // client.Delete_ProductVsDocuments(CID, "", "Ingredient details");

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
          //  //Finds the controls in the gridview row.
          // // int inpFileSzEO = Flp_EndDclrt.PostedFile.ContentLength;
          ////  if (inpFileSzEO <= 0)
          // // {
          //      //lblMessage.Text = "Error - a file name must be specified.";
          //    //  LblErDcltrs.Visible = true;
          //    //  LblErDcltrs.Text = "Select File to Attach";
          //     // return;
          // // }
          //  //else if (inpFileSzEO > 3145728)
          //  //{
          //  //    LblErDcltrs.Visible = true;
          //  //    LblErDcltrs.Text = "File size exceeds  3 MB";
          //  //    return;

          //  //}
          //  else
          //  {
          //      client.Open();
          //      string doc_ID = client.Get_DocumentID();
          //      client.Close();
          //      //string path = Server.MapPath("../writereaddata");
          //      string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
          //      string ext = Path.GetExtension(Path.GetFileName(Flp_EndDclrt.PostedFile.FileName));


          //      string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
          //      string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
          //      string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
          //      string FilePath1 = path + FilePath;
          //      fileName = FilePath + "/" + fileName;
          //      if (!Directory.Exists(FilePath1))
          //      {
          //          Directory.CreateDirectory(FilePath1);
          //      }

          //      //By vaseem on 23-12-2013
          //      clsFileUpload.CHA_Doc_Save(Flp_EndDclrt, fileName);

          //      string FilePath2 = path + "\\" + fileName;
          //      Session["PathEndDc"] = FilePath2.ToString();


          //      if (!FUVal.IsValidMimeType(Session["PathEndDc"].ToString()))
          //      {
          //          string PathF1 = Session["PathEndDc"].ToString();

          //          if (File.Exists(PathF1))
          //          {

          //              File.Delete(PathF1);

          //              LblErDcltrs.Visible = true;
          //              LblErDcltrs.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
          //          }

          //      }


          //      else
          //      {
          //          HdnEndDecl.Value = fileName.ToString();

          //          //***********************************  Created By Nandan Rai date 14/01/2016 for inser Ingredient details *************************//
          //          string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
          //          LblErDcltrs.Visible = false;
          //          HylnkVw_EndDclrt.Visible = true;
          //          HylnkVw_EndDclrt.NavigateUrl = myDocURL;

          //          Flp_EndDclrt.Visible = false;
          //          RegularExpressionValidator14.Visible = false;
          //          btn_AttachEndDclr.Visible = false;
          //          Lnk_RmvEndDclrts.Visible = true;

          //      }


                //******************END**********************************************//


            //}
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
           CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
           //string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(HdnEndDecl.Value);
            //if (File.Exists(FilePhyPath))
            //    File.Delete(FilePhyPath);
            //LblErDcltrs.Visible = false;
            //HylnkVw_EndDclrt.Visible = false;
            //Flp_EndDclrt.Visible = true;
            //RegularExpressionValidator14.Visible = false;
            //btn_AttachEndDclr.Visible = true;
            //Lnk_RmvEndDclrts.Visible = false;




        }
        catch (Exception ec)
        {

        }
    }
    // End nandan Rai

    protected void drpRetailPrePack_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void DDL_COPMGA_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void CheckBox3_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void ddlEndUSe_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}



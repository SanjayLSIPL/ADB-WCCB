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
using CHA;
using FSSAI_ImportLogin;
using IMPORTER;
using FSSAI_Officer;
using FSSAI_Support;
using System.Web.Services;
using System.Collections.Generic;//Added by jitendra as on 22-Feb-2014

public partial class CHA_Module_Clarification : System.Web.UI.Page
{
    string CID;
    string App_ID;
    string LicenseNo;
    string AppType;
    string trnstCntry = "";
    string commonDocId = null;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        //Session["LicenseNo"] = "0508007585";
        imgBtnClose.Style.Add("cursor", "pointer");
        CID = Session["CID_A"].ToString();
        hdnCID.Value = Session["CID_A"].ToString(); //added by jitendra as on 27-Feb-2014
        LicenseNo = Session["LicenseNo"].ToString();
        Page.MaintainScrollPositionOnPostBack = true;
        if (!Page.IsPostBack)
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
            HideControls();// Added by Jitendra as on 21-Feb-2014
            BindEdiInfo(); // Added by Jitendra as on 21-Feb-2014
            tblMain.Visible = true;
            //tblMsg.Visible = false;
            BindSourceCountry();
            BindUnits();
            BindPortsCFS((DataTable)Session["CFS"], drpdwn_PortofEntry.SelectedValue);
            BindPortEntry();
            Import_Purpose();
            GetAppForClarify();
            bindApplication();
            BindCHARepresentative();
           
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
            if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"])))
            {
                if (Session["NONPADR"].ToString() == "PADR")
                {
                    trBOEDetail.Visible = false;
                    tr1.Visible = false;
                    Fieldset7.Visible = false;
                    Fieldset2.Visible = false;
                    //TDCFSLocation.Visible = false;
                    //TDCFSLocationText.Visible = false;
                }
                else
                {
                    trBOEDetail.Visible = true;
                    tr1.Visible = true;
                    Fieldset7.Visible = true;
                    Fieldset2.Visible = true;
                    //TDCFSLocation.Visible = true;
                    //TDCFSLocationText.Visible = true;
                }
            }
            else
            {
                trBOEDetail.Visible = true;
                tr1.Visible = true;
                Fieldset7.Visible = true;
                Fieldset2.Visible = true;
                //TDCFSLocation.Visible = true;
                //TDCFSLocationText.Visible = true;
            }

            // End nandan rai
          
        }
        
    }
    void GetAppForClarify()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the application details which clarification is required by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
           // ds = client.GetAppClarify(CID, LicenseNo);
            ds = client.GetAppClarifyByConsId(CID, LicenseNo);// Added By jitendra as on 25-Feb-2014 
            client.Close();
            BindPortsCFS((DataTable)Session["CFS"], drpdwn_PortofEntry.SelectedValue);
            gvProducts.DataSource = ds;
            gvProducts.DataBind();

            GVProductGA.DataSource = ds;
            GVProductGA.DataBind();
      

            if (ds.Tables[0].Rows.Count > 0)
            {
                // rdlBulk.Visible = false;
                //rbtn_Bulk.Visible = false;
                //rbtn_Partial.Visible = false;
                //rbtn_Regular.Visible = false;
                //rbtn_ReImp.Visible = false;

                if (ds.Tables[0].Rows[0]["AppType"].ToString() == "G")
                {
                    Session["AppType"] = "G";
                    //  rdlBulk.SelectedValue = "G";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    //trBOEAttach.Visible = true;
                    //trEOAttach.Visible = true;
                    trManDetails.Visible = false;
                    trManDetails1.Visible = false;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trPrdDetails.Visible = false;

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "B")
                {
                    Session["AppType"] = "B";
                    //txtitmDesc.Text = ds.Tables[0].Rows[0]["ItemDesc"].ToString();
                    //txtitmDesc.Visible = false;
                    //  rdlBulk.SelectedValue = "B";
                    trImpDetail.Visible = false;
                    trBOEDetail.Visible = false;
                    //trBOEAttach.Visible = false;
                    //trEOAttach.Visible = false;

                    trManDetails1.Visible = false;

                    trAddBAPrdValue.Visible = true;
                    trAddGAprdHead.Visible = false;
                    trAddGAprdValue.Visible = false;


                    trAddBAPrdHead.Visible = true;

                    trManDetails.Visible = false;
                    trPrdDetails.Visible = true;// Commented by jitendra as on 02/05/2014

                    //*****************  Added by nandan rai date (22/01/2016) for PADR CASE wish edit //
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Specimen_label"].ToString())))
                    {
                        string myDocURLlabel = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[0].Rows[0]["Specimen_label"]);

                        // Div1.Visible = false;
                        Hdn_SpecimenLbl.Value = myDocURLlabel;
                        Hyl_ViewASpecimenLbl.Visible = true;
                        Hyl_ViewASpecimenLbl.NavigateUrl = myDocURLlabel;

                        ////Rqrdfld1.Visible = false;
                        Flp_SpecimenLbl.Visible = false;
                        RegularExpressionValidator2.Visible = false;
                        Btn_AttSpecimenLbl.Visible = false;
                        Lnk_RmAttSpecimenLbl.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Ingredients_list"].ToString())))
                    {
                        string myDocURLlist = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[0].Rows[0]["Ingredients_list"]);
                        Hdn_IngredientDtl1.Value = myDocURLlist;
                        Lbl_IngredientDtlBA.Visible = false;
                        Hpl_VwIngredientDtl.Visible = true;
                        Hpl_VwIngredientDtl.NavigateUrl = myDocURLlist;

                       // RequiredFieldValidator14.Visible = false;

                        Flp_IngredientDtl.Visible = false;
                        RegularExpressionValidator4.Visible = false;
                        Btn_AttIngredientDtl.Visible = false;
                        Lnk_RmIngredientDtl.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["EndDeclaration"].ToString())))
                    {

                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Convert.ToString(ds.Tables[0].Rows[0]["EndDeclaration"]);

                        Lbl_endUsages.Visible = false;
                        Hdn_endUsages.Value = myDocURL;
                        Hlnk_EndUsages.Visible = true;
                        Hlnk_EndUsages.NavigateUrl = myDocURL;

                        Flp_endUsages.Visible = false;
                        RegularExpressionValidator17.Visible = false;
                        Btn_EndAttach.Visible = false;
                        Lnk_EndRemove.Visible = true;
                    }
                    // *******************  End Nandan Rai *********************************************//

                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "P")
                {
                    Session["AppType"] = "P";
                    //  rdlBulk.SelectedValue = "P";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    //trBOEAttach.Visible = true;
                    //trEOAttach.Visible = true;
                    trManDetails.Visible = false;
                    trManDetails1.Visible = false;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trPrdDetails.Visible = false;
                }
                else if (ds.Tables[0].Rows[0]["AppType"].ToString() == "R")
                {
                    Session["AppType"] = "R";
                    //  rdlBulk.SelectedValue = "P";
                    trImpDetail.Visible = true;
                    trBOEDetail.Visible = true;
                    //trBOEAttach.Visible = true;
                    //trEOAttach.Visible = true;
                    trManDetails.Visible = false;
                    trManDetails1.Visible = false;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trPrdDetails.Visible = false;
                }
            }
            else
            {

                //  lblBulk.Visible = true;
                //  rdlBulk.Visible = true;
                //rbtn_Bulk.Visible = true;
                //rbtn_Partial.Visible = true;
                //rbtn_Regular.Visible = true;
                //rbtn_ReImp.Visible = true;
                //lblImpType.Visible = false;
                //rdlBulk.SelectedValue = "G";

                trImpDetail.Visible = true;
                trBOEDetail.Visible = true;


                //trBOEAttach.Visible = true;
                //trEOAttach.Visible = true;
                trAddBAPrdHead.Visible = false;
                trAddBAPrdValue.Visible = false;
                trAddGAprdHead.Visible = false;
                trAddGAprdValue.Visible = false;
                trManDetails.Visible = false;
                trManDetails1.Visible = false;
                trPrdDetails.Visible = false;

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                lbl_ConID.Text = ds.Tables[1].Rows[0]["ConsignmentID"].ToString();
                txtIGMNo.Text = ds.Tables[1].Rows[0]["IGMNumber"].ToString();
                txtIGMDate.Text = ds.Tables[1].Rows[0]["IGMDate"].ToString();// Added  for shelflife calculation (18/10/2014)
                hdnKBOE.Value = ds.Tables[1].Rows[0]["IsKachaBOE"].ToString();//Addedd by Asad (22082014)
                txtConsDesc.Text = ds.Tables[1].Rows[0]["Description"].ToString();
                txtImpDet.Text = ds.Tables[1].Rows[0]["PurposeRemark"].ToString();
                txtTotQty.Text = ds.Tables[1].Rows[0]["TotalQuantity"].ToString();
                lst_TransitCountry.SelectedValue = ds.Tables[1].Rows[0]["Country_Code"].ToString();
                ddlSourceCountry.SelectedValue = ds.Tables[1].Rows[0]["SourceCountry"].ToString();
                drpdwn_Importpurpose.SelectedValue = ds.Tables[1].Rows[0]["ImportPurpose"].ToString();
                drpdwn_PortofEntry.SelectedValue = ds.Tables[1].Rows[0]["PortofEntry"].ToString();
                drpdwn_ModeofEntry.SelectedValue = ds.Tables[1].Rows[0]["ModeofEntry"].ToString();
               
                Session["trnstCntry"] = ds.Tables[1].Rows[0]["TransitCountry"].ToString();
                txtPrefferedDate.Text = ds.Tables[1].Rows[0]["PS_DATE"].ToString();
                drpTimegap.SelectedValue = ds.Tables[1].Rows[0]["PS_TIME"].ToString();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    drp_CFSMain.SelectedValue = ds.Tables[0].Rows[0]["CFSId"].ToString();
                    txtIECODEGA.Text = ds.Tables[0].Rows[0]["IECODE"].ToString();
                    txtNameThreeGA.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                    txtImporterAddress.Text = ds.Tables[0].Rows[0]["ImpAddress"].ToString();
                    txtBOEGA.Text = ds.Tables[0].Rows[0]["BillofEntry"].ToString();
                    txtBOEDateGA.Text = ds.Tables[0].Rows[0]["BOEDate"].ToString();
                    txtitmDesc.Text = ds.Tables[0].Rows[0]["ItemDesc"].ToString();
                    //txtManDetails.Text = ds.Tables[0].Rows[0]["MnfDtl"].ToString();
                    txtManufacturer.Text = ds.Tables[0].Rows[0]["MnfDtl"].ToString();
                    txtExporter.Text = ds.Tables[0].Rows[0]["ExpDtl"].ToString();
                    txtHSCODE.Text = ds.Tables[0].Rows[0]["HSCode"].ToString();
                    txtManfDate.Text = ds.Tables[0].Rows[0]["ManfDate"].ToString();// Added  for shelflife calculation (18/10/2014)
                    txtBBDate.Text = ds.Tables[0].Rows[0]["BBDate"].ToString();// Added  for shelflife calculation (18/10/2014)
                }
            }
            //******Added By Jitendra as on 21-Feb-2014******//

            if (ViewState["CFS"].ToString() == "C" || ViewState["Product"].ToString() == "P")
            { } //GVProductGA.Columns[10].Visible = true; }
            else {
                //******Modified By Nandan as on 22.01.2015*******************//
                //GVProductGA.Columns[10].Visible = false;
                GVProductGA.Columns[13].Visible = false;
                //********************End***************************************//
            }
          
            if (ViewState["BOE"].ToString() == "B" || ViewState["CFS"].ToString() == "C" || ViewState["Product"].ToString() == "P")
            { }//gvProducts.Columns[9].Visible = true; }
            else { gvProducts.Columns[9].Visible = false; }

            //*************************************************//

            //if (ds.Tables[2].Rows.Count > 0 && (ds.Tables[0].Rows[0]["AppType"].ToString() == "G" || ds.Tables[0].Rows[0]["AppType"].ToString() == "B"))
            //{

            //    string myDocURL = "../writereaddata/" + ds.Tables[2].Rows[0]["DocFile"].ToString();
            //    //hypDoc.Visible = true;
            //    //hypDoc.NavigateUrl = myDocURL;
            //    //hypDoc.Attributes.Add("href", "javascript:void(0);");
            //    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
            //    //inpFileBOEGA.Visible = false;
            //    //RequiredFieldValidator11.Visible = false;
            //    //btnAttachBOEGA.Visible = false;
            //    //lnk_DeleteFile.Visible = true;
            //}

            //if (ds.Tables[3].Rows.Count > 0 && (ds.Tables[0].Rows[0]["AppType"].ToString() == "G" || ds.Tables[0].Rows[0]["AppType"].ToString() == "B"))
            //{

            //    string myDocURL = "../writereaddata/" + ds.Tables[3].Rows[0]["DocFile"].ToString();
            //    //hypDocEO.Visible = true;
            //    //hypDocEO.NavigateUrl = myDocURL;
            //    //hypDocEO.Attributes.Add("href", "javascript:void(0);");
            //    //hypDocEO.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
            //    //inpFileEOGA.Visible = false;
            //    //RequiredFieldValidator16.Visible = false;
            //    //RequiredFieldValidator16.Visible = false;
            //    //btnAttachEOGA.Visible = false;
            //    //lnk_DeleteEOFile.Visible = true;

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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    void BindCHARepresentative()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the CHA Representative details which is added by CHA at the time of application filing.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            DataTable dtAOPerson = new DataTable();

            client.Open();
            DataSet ds = client.BindCHARepresentativeCL(CID, LicenseNo);
            client.Close();
            ViewState["CHARep"] = ds.Tables[0];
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
                //**************Added By Jitendra as on 22-Feb-2014********//
                if (ViewState["CHA"].ToString() == "CHA")
                {
                    GVCHARepresentative.Columns[5].Visible = true;
                }
                else
                { GVCHARepresentative.Columns[5].Visible = false; 
                }
                //********************************************************//
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                string IECodeforDoc = null;
                if (ds.Tables[1].Rows.Count > 1)
                {
                    int ieCodeCount = ds.Tables[1].Rows.Count - 1;
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        if (i == ieCodeCount)
                        {
                            IECodeforDoc += ds.Tables[1].Rows[i]["IECODE"].ToString();
                        }
                        else
                        {
                            IECodeforDoc += ds.Tables[1].Rows[i]["IECODE"].ToString() + ",";
                        }

                    }

                }
                else
                {
                    IECodeforDoc = ds.Tables[1].Rows[0]["IECODE"].ToString();
                }
                ViewState["ClarifyIECode"] = IECodeforDoc;
                ViewState["ClarifyAppType"] = ds.Tables[1].Rows[0]["ApplicationType"].ToString();
                if (ViewState["ClarifyAppType"].ToString() == "B")
                {
                    TabClarifyBulkMsg.Visible = true;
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
    void Import_Purpose()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the Import Purpose.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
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
    protected void drpdwn_Importpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpdwn_Importpurpose.SelectedItem.Text == "Special")
        {
            lblImpTypeHead.Visible = true;
            //lblImpTypeHead1.Visible = true;
            txtImpDet.Visible = true;
            reqField0.Visible = true;
        }
        else
        {
            lblImpTypeHead.Visible = false;
            //lblImpTypeHead1.Visible = false;
            txtImpDet.Visible = false;
            reqField0.Visible = false;
        }
        PrintGridHeader();
    }
    protected void txtIECODEGA_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = new DataSet();
            ds = client.BindImporterNameByIECODE(txtIECODEGA.Text);
            txtNameThreeGA.Text = ds.Tables[0].Rows[0][0].ToString();
            txtImporterAddress.Text = ds.Tables[0].Rows[0][1].ToString();
           // txtNameThreeGA.Text = client.BindImporterNameByIECODE(txtIECODEGA.Text);
            //txtNameThreeGA.Text = "ABC";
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
        PrintGridHeader();
    }
    void DeleteBillofEntry()
    {
        /// <summary>
        /// Purpose                     : This function is used to delete the uploaded BoE.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_BOE_DocumentDetails(CID.ToString());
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
        PrintGridHeader();
    }
    void DeleteExaminationOrder()
    {
        /// <summary>
        /// Purpose                     : This function is used to delete the Examination order after attached.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            client.Delete_EO_DocumentDetails(CID.ToString());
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
        PrintGridHeader();
    }
    void BindPortsCFS(DataTable dt, string port)
    {

        /// <summary>
        /// Purpose                     : This function is used to bind the cfs according to the port.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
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
      

        //Added by vishwa in case of bulk import without BOE

        
    }
    void BindUnits()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the unit.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = client.GetUnits();
            Session["CFS"] = ds.Tables[1];
            drpUnitAll.DataSource = ds;
            drpUnitAll.DataTextField = "Unit";
            drpUnitAll.DataValueField = "Unit";
            drpUnitAll.DataBind();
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
    void BindSourceCountry()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the source country.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSourceCountry();

            ddlSourceCountry.DataSource = ds.Tables[0];
            ddlSourceCountry.DataTextField = "Country_Name";
            ddlSourceCountry.DataValueField = "Country_Code";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));

            lst_TransitCountry.DataSource = ds.Tables[0];
            lst_TransitCountry.DataTextField = "Country_Name";
            lst_TransitCountry.DataValueField = "Country_Code";
            lst_TransitCountry.DataBind();
            lst_TransitCountry.Items.Insert(0, new ListItem("-Select-", "0"));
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
    void BindPortEntry()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the Port of Entry.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindPortEntry(LicenseNo.ToString());
            drpdwn_PortofEntry.DataSource = ds;
            drpdwn_PortofEntry.DataTextField = "port_name";
            drpdwn_PortofEntry.DataValueField = "port_id";
            drpdwn_PortofEntry.DataBind();
            //drpdwn_PortofEntry.Items.Insert(0, new ListItem("Please Select", "0"));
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
    /// Purpose                     : this function is used to bind application for Clarifation.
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
                    trAddedBillValueGA.Visible = false;
                    //gvProductsBA.DataSource = dt;
                    //gvProductsBA.DataBind();
                }

                else
                {
                    //gvProductsBA.Visible = false;
                    //trAddedBillHeadBA.Visible = false;
                    //trAddedBillValueBA.Visible = false;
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

            // Added By Jitendra as on 08.09.2014
            Label lblErrBOEAttGA = (Label)itm.FindControl("lblErrBOEAttGA");
            lblErrBOEAttGA.Visible = false;
            //end
            if ((inpFile.PostedFile.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //By vaseem on 23-12-2013
                //string path = Server.MapPath("../writereaddata");
                string fileName = doc_ID + "_" + Path.GetFileName(inpFile.PostedFile.FileName);
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);


                client = new CHAClient();

                client.Open();
                client.Update_DocumentDetails(CID, DocID.Value, DocName.Value, fileName, LicenseNo, hdnIECODE.Value, hdnCommonDoc.Value);
                client.Close();

                //By vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;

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
    protected void txtHSCODE_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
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
                //MP_HSCode_Confirmation.Show();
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
        PrintGridHeader();
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypBOE = (HyperLink)e.Row.FindControl("hypBOE");

            hypBOE.Visible = true;
            // Added BY nandan rai date(04/02/106) for chek boe
            if (hdnDocFile.Value != "" && hdnDocFile.Value != null)
            {
                //By vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                hypBOE.NavigateUrl = myDocURL;
            }
            else
            {
                hypBOE.Text = "N/A";
                hypBOE.NavigateUrl = "";
            }
            // End Nandan Rai
            //Added by Jitendra as on 11-Mar-2014
            HiddenField hdnItemCode = (HiddenField)e.Row.FindControl("hdnBItemCode");
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
            DataTable dt = (DataTable)ViewState["ItemCode"];
            int Count = 0;
            if (dt.Rows.Count > 0)
            {
                // Added BY nandan rai date(04/02/106)
                if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"])))
                {
                    if (Session["NONPADR"].ToString() == "PADR")
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString())
                            {
                                e.Row.Cells[9].Enabled = true;
                                Count += 1;
                            }
                            else
                            {
                                if (Count == 0)
                                    e.Row.Cells[9].Enabled = false;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString() && hdnBOE.Value == dt.Rows[i]["BillofEntry"].ToString())
                            {
                                e.Row.Cells[9].Enabled = true;
                                Count += 1;
                            }
                            else
                            {
                                if (Count == 0)
                                    e.Row.Cells[9].Enabled = false;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (hdnItemCode.Value == dt.Rows[i]["ItemCode"].ToString() && hdnBOE.Value == dt.Rows[i]["BillofEntry"].ToString())
                        {
                            e.Row.Cells[9].Enabled = true;
                            Count += 1;
                        }
                        else
                        {
                            if (Count == 0)
                                e.Row.Cells[9].Enabled = false;
                        }
                    }
                }

                //End Nandan Rai
            }
            e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            //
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

                //**************By jitendra as  on 15-01-2015************************//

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
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path1 + "\\" + fileName;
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
                    client.InsertCHARepresentative(CID.ToString(), txtRepName.Text, txtRepAddress.Text.Replace("'", ""), txtRepMobile.Text, txtRepDesignation.Text, fileName, LicenseNo);
                    client.Close();
                }

             
            }
            BindCHARepresentative();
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
        PrintGridHeader();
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
                int i = client.DeleteCHARep(CHA_Auth_Person, CID.ToString());
                client.Close();
                BindCHARepresentative();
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

            //By vaseem on 23-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + idProof.Value;
            //string myDocURL = "../writereaddata/" + idProof.Value;

            hypView.NavigateUrl = myDocURL;

        }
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

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "3";
            myProp.ConsignmentID = CID;
            myProp.UploadedBy = Session["LicenseNo"].ToString();
            // myProp.IECODE = txtIECODEGA.Text.Trim();
            myProp.IECODE = ViewState["ClarifyIECode"].ToString();
            client.Open();
            //ds = client.BindAmendedDoc(CID);
            ds = client.GetClarificationDoc(myProp);
            client.Close();
            Session["Table_Doc"] = ds.Tables[1];

            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["IECODE"] = ds.Tables[0].Rows[0]["IECODE"].ToString();
                //DL_DocMain.DataSource = ds.Tables[0];
                //DL_DocMain.DataBind();
            }
             //**************************  Added By nandan Rai date (01/02/106) for bind some selected document in PADR case 
            if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"])))
            {
                if (Session["NONPADR"].ToString() == "PADR")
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
                       // ds.Tables[3].Rows.InsertAt(dr, ival1 - 1);
                        //**********End************************************//

                        DataRow dr1 = ds.Tables[3].NewRow();
                        dr1["DocID"] = "101";
                        ds.Tables[3].Rows.InsertAt(dr1, 0);
                        DataRow dr2 = ds.Tables[3].NewRow();
                        dr2["DocID"] = "102";
                       // ds.Tables[3].Rows.InsertAt(dr2, 2);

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
                       // ds.Tables[3].Rows.InsertAt(dr3, ival - 1);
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
                       // ds.Tables[1].Rows.InsertAt(dr, ival1 - 1);
                        //**********End**********************************//
                        DataRow dr1 = ds.Tables[1].NewRow();
                        dr1["DocID"] = "101";
                       // ds.Tables[1].Rows.InsertAt(dr1, 0);
                        DataRow dr2 = ds.Tables[1].NewRow();
                        dr2["DocID"] = "102";
                        //ds.Tables[1].Rows.InsertAt(dr2, 2);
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
                       // ds.Tables[1].Rows.InsertAt(dr3, ival - 1);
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
                   // ds.Tables[1].Rows.InsertAt(dr, ival1 - 1);
                    //**********End**********************************//
                    DataRow dr1 = ds.Tables[1].NewRow();
                    dr1["DocID"] = "101";
                    //ds.Tables[1].Rows.InsertAt(dr1, 0);
                    DataRow dr2 = ds.Tables[1].NewRow();
                    dr2["DocID"] = "102";
                    //ds.Tables[1].Rows.InsertAt(dr2, 2);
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
                   // ds.Tables[1].Rows.InsertAt(dr3, ival - 1);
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
    /// Purpose                     : this button event is used to submit the application details which is clarify by CHA.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {

        PrintGridHeader();
        lblRemErr.Visible = false;
        Div_remark.Visible = false;
        ER.Visible = false;

        if (ValidateForm())
        {
            //if (!ValidateDocuments())
            //{
            //    //lblRemErr.Visible = true;
            //    Div_remark.Visible = true;
            //    return;
            //}

            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            FSSAI_SupportClient client1 = new FSSAI_SupportClient();//******Added by jitendra as on 22-Feb-2014
            try
            {
                if (Session["AppType"].ToString() != "B")
                {
                    client.Open();
                    bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOEGA.Text, CID, txtIGMNo.Text.Trim(), drpdwn_PortofEntry.SelectedValue, txtBOEDateGA.Text.Trim());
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
                        // client.Open();
                        UpdateApplication();
                        client.ClarifyApplication(CID, txtRemark.Text.Replace("'", "''"), "", LicenseNo);
                       
                        SaveEditInfoDetails();// Added Vy Jitendra As on 21-Feb-2014
                        //tblMain.Visible = false;
                        lbl_Success.Text = "Application Clarified Successfully";
                        SC_DIV.Visible = true;
                        txtRemark.Enabled = false;
                        Btn_GoBack.Visible = true;
                        btnSubmitApplication.Visible = false;
                        lblBOEErrMsg.Visible = false;
                        GV_Document.Columns[3].Visible = false;
                        tdRemarks.Visible = false;
                        GVCHARepresentative.Columns[5].Visible = false;
                        GVCHARepresentative.FooterRow.Visible = false;
                    }
                    client.Close();
                }
                else
                {
                    client.Open();
                    UpdateApplication();
                    client.ClarifyApplication(CID, txtRemark.Text.Replace("'", "''"), "", LicenseNo);
                    client.Close();
                    SaveEditInfoDetails();// Added Vy Jitendra As on 21-Feb-2014
                    //tblMain.Visible = false;
                    lbl_Success.Text = "Application Clarified Successfully";
                    SC_DIV.Visible = true;
                    txtRemark.Enabled = false;
                    Btn_GoBack.Visible = true;
                    btnSubmitApplication.Visible = false;
                    lblBOEErrMsg.Visible = false;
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
                Response.Redirect("Clarification.aspx?Flag=" + 1);
            }
        }

    }
    private bool ValidateDocuments()
    {
        /// <summary>
        /// Purpose                     : This Function is used to Validate Document(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = false;
        int countFlag = 0;
        for (int i = 0; i < GV_Document.Rows.Count; i++)
        {
            Label lblDocNm = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDocName");
            HyperLink hypDoc = (HyperLink)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
            HiddenField hdnDocID = (HiddenField)GV_Document.Rows[i].Cells[2].FindControl("hdnDocID");
            //Country Of Origin Certificate
            //if (hdnDocID.Value == "10")
            //{

                //if (hypDoc.NavigateUrl == "")
                //{

                //   // lbl_ER.Text = "Please upload the Mandatory Document(s)";
                //   // lbl_ER.Visible = true;
                //   // ER.Visible = true;
                //    return flag;
                //}
           // }

            //if (hdnDocID.Value == "2" || hdnDocID.Value == "28")
            //{
                if (hypDoc.NavigateUrl != "")
                {
                    countFlag += 1;
                }

            //}

        }

        //if (countFlag == 0)
        //{
        //    //lbl_ER.Text = "Please upload the Mandatory Document(s)";
        //   // lbl_ER.Visible = true;
        //   // ER.Visible = true;
        //    return flag;
        //}
        //else
        //{
        //    flag = true;
        //}


        return flag;

    }

    bool ValidateForm()
    {
        bool flag = true;
        DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        formatNew.ShortDatePattern = "dd/MM/yyyy";
         // Added By nandan Rai date (22/01/2016) for check PADR wise condition
        if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"].ToString())))
        {
            //if (Session["NONPADR"].ToString() != "PADR")
            //{
            //    string PrefDate = txtPrefferedDate.Text.ToString();
            //    string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


            //    DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
            //    DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);
            //}
        }
        else
        {

            //string PrefDate = txtPrefferedDate.Text.ToString();
            //string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


            //DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
            //DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);
            //if (PrefDateA < CurrentDateA)
            //{
            //    lblErrPrefDate.Visible = true;
            //    flag = false;
            //    //lblErrPrefDate.Visible = true;
            //    //lblErrPrefDate.Text = "Preferred Date of Sampling cannot be earlier than today's date.";
            //    lblErrPrefDate.Text = " Preferred Date of Sampling cannot be earlier than today`s date.";
            //    txtPrefferedDate.Focus();
            //}
            //else
            //{
            //    lblErrPrefDate.Visible = false;
            //    //lblErrPrefDate.Visible = false;
            //}
        }
        // ********** End Nandan Rai ***************************

        if (txtRemark.Text.Trim() == "")
        {
            flag = false;
            lblRemErr.Visible = true;
            Div_remark.Visible = true;
        }
        else
        {
            Div_remark.Visible = false;
            lblRemErr.Visible = false;
        }

        DataTable dt = (DataTable)ViewState["CHARep"];

         // Added By nandan Rai date (22/01/2016) for check PADR wise condition
        //if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"].ToString())))
        //{
        //    if (Session["NONPADR"].ToString() != "PADR")
        //    {
        //        if (dt.Rows.Count < 1)
        //        {
        //            flag = false;
        //            ER.Visible = true;
        //            lbl_ER.Text = "Please Add details in CHA’s Representative for Sampling section.";
        //        }
        //    }
           
        //}
        // *********************  End Nandan Rai****************//

        if (Session["AppType"].ToString() == "B")
        {
       //    if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"].ToString())))
       //     {
       //         if (Session["NONPADR"].ToString() != "PADR")
       //         {
       //     if (txtIGMNo.Text.Trim() == "" || drpdwn_ModeofEntry.SelectedIndex == 0)
       //     {
       //         flag = false;
       //         ER.Visible = true;
       //         lbl_ER.Text = "IGN No., Mode of entry all are mandatory fields.";

       //     }
       //     else
       //     {
       //         ER.Visible = false;
       //     }
       //    }
       //}
            
        }
        else
        {
            //if (!string.IsNullOrEmpty(Convert.ToString(Session["NONPADR"].ToString())))
            //{
            //    if (Session["NONPADR"].ToString() != "PADR")
            //    {
            //        if (txtBOEGA.Text.Trim() == "" || drpdwn_ModeofEntry.SelectedIndex == 0)
            //        {
            //            flag = false;
            //            ER.Visible = true;
            //            lbl_ER.Text = "Bill of entry, Mode of entry all are mandatory fields.";

            //        }
            //        else
            //        {
            //            ER.Visible = false;
            //        }

            //        if (txtIGMNo.Text.Trim() == "")
            //        {
            //            if (hdnKBOE.Value != "Y")
            //            {
            //                flag = false;
            //                ER.Visible = true;
            //                lbl_ER.Text = "IGN No. is a mandatory field.";
            //            }
            //            else
            //            {
            //                ER.Visible = false;
            //            }
            //        }
            //    }
            //}
        }

        //***************  Commented By nandan Rai date (27/01/2016) for this code in else part of PADR
        //if (PrefDateA < CurrentDateA)
        //{
        //    lblErrPrefDate.Visible = true;
        //    flag = false;
        //    //lblErrPrefDate.Visible = true;
        //    //lblErrPrefDate.Text = "Preferred Date of Sampling cannot be earlier than today's date.";
        //    lblErrPrefDate.Text = " Preferred Date of Sampling cannot be earlier than today`s date.";
        //    txtPrefferedDate.Focus();
        //}
        //else
        //{
        //    lblErrPrefDate.Visible = false;
        //    //lblErrPrefDate.Visible = false;
        //}
        //*****************  End nandan Rai ****************************//
        //if (!ValidateManfDate())
        //{
        //    flag = false;
        //}

        return flag;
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
    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            //    HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            //    HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");

            //    HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            //    Button btnAttach = (Button)e.Row.FindControl("btnAttach");

            //    Label lblDoc = (Label)e.Row.FindControl("lblDoc");

            //    if (hdnUpFlag.Value.Trim() == "Y")
            //    {
            //        hypDoc.Visible = true;
            //        lblDoc.Visible = false;
            //        e.Row.Cells[1].Visible = true;
            //        string myDocURL = "../writereaddata/" + hdnDocFile.Value;
            //        hypDoc.NavigateUrl = myDocURL;
            //        //hypDoc.Attributes.Add("href", "javascript:void(0);");
            //        //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
            //    }
            //    else
            //    {
            //        hypDoc.Visible = false;
            //        lblDoc.Visible = true;
            //    }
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
                HiddenField hdnFileUploadDt = (HiddenField)e.Row.FindControl("hdnFileUploadDt");
                Label lbl_Type = (Label)e.Row.FindControl("lbl_Type");
                Label lblStarMsg = (Label)e.Row.FindControl("lblCompMsg");
                
                HyperLink HypDocFormate = (HyperLink)e.Row.FindControl("HypDocFormate");
                HiddenField hdnDocUrl = (HiddenField)e.Row.FindControl("hdnDocUrl");
                HiddenField hdnClrUpload = (HiddenField)e.Row.FindControl("hdnClrUpload");
                if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
                {
                    lblDoc.Visible = false;
                    hypDoc.Visible = false;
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
                    //*******jitendra as on 25.04.2015*************************************//
                    if (DocID.Value == "103")
                    {
                        e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                        e.Row.Style.Add("background-color", "#536675");
                        e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                        ViewState["DocID"] = DocID.Value;

                    }
                    //**********************end******************************************//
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
                        if (ViewState["ClarifyAppType"] != null)
                        {
                            if (ViewState["ClarifyAppType"].ToString() == "B")
                            {
                                btnAttach.Enabled = false;
                            }
                        }
                        if (hdnTotComDoc.Value != "0")
                        {
                            hypDoc.NavigateUrl = "";
                            if (hdnDocFile.Value != "")
                            {
                                hypDoc.Visible = true;
                                hypDoc.Text = "View Document";

                                //By vaseem on 23-12-2013
                                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnComDocFile.Value;
                                //hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;


                                lnk_removeFile.Visible = true;
                                lnk_removeFile.Text = "||Detach";
                                lblDoc.Visible = false;
                                //hypcomDoc.ToolTip = hdnFileUploadDt.Value;
                                hypDoc.ToolTip = "Uploaded On" + " " + hdnFileUploadDt.Value;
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

                            //By vaseem on 23-12-2013
                            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                            //string myDocURL = "../writereaddata/" + hdnDocFile.Value;


                            hypDoc.NavigateUrl = myDocURL;
                            lnk_removeFile.Visible = true;
                            lnk_removeFile.Text = "||Remove File";
                            hypDoc.ToolTip = "Uploaded On" + " " + hdnFileUploadDt.Value;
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
                }
                //***********Added By Jitendra as on 23.06.2015*******************//
                if (hdnClrUpload.Value=="Y")
                   lnk_removeFile.Visible = true;
                else
                   lnk_removeFile.Visible = false;
                //main if and else part ends
                //**********************End****************************************//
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
    void PrintGridHeader()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Print Grid Header.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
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
    
    void UpdateApplication()
    {
        /// <summary>
        /// Purpose                     : This function is used to update the application details which is clarified by CHA. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            int Check = 0;
            client.Open();
            string TransitCountry = "";
            if (Session["trnstCntry"].ToString() != null || Session["trnstCntry"].ToString() != "")
            {
                trnstCntry = Session["trnstCntry"].ToString();
            }
            else
            {
                trnstCntry = "";
            }

            foreach (ListItem Item in lst_TransitCountry.Items)
            {
                if (Item.Selected == true)
                {
                    TransitCountry = TransitCountry + Item.Text + ", ";
                    Check++;
                }
            }
            if (Check > 0)
            {
                int len = TransitCountry.Length;
                if (len > 3)
                {
                    TransitCountry = TransitCountry.Substring(0, len - 2);
                }
            }
            else if (trnstCntry.Length > 0)
            {
                TransitCountry = trnstCntry;
            }
            else
            {
                TransitCountry = "NA";
            }

            CompositeDataTypes objProp = new CompositeDataTypes();
            objProp.ConsignmentID = lbl_ConID.Text.Replace("'", "''");
            objProp.CHA_LicenceNo = LicenseNo;
            objProp.IGMNumber = txtIGMNo.Text.Replace("'", "''");
            objProp.Description = txtConsDesc.Text.Replace("'", "''");
            objProp.ImportPurposeDetils = txtImpDet.Text.Replace("'", "''");
            objProp.TotalQuantity = txtTotQty.Text.Replace("'", "''");
            objProp.SourceCountry = ddlSourceCountry.SelectedValue.Replace("'", "''");
            objProp.ImportPurpose = drpdwn_Importpurpose.SelectedItem.Text.Replace("'", "''");
            objProp.PortofEntry = drpdwn_PortofEntry.SelectedValue.Replace("'", "''");
            objProp.ModeofEntry = drpdwn_ModeofEntry.SelectedItem.Text.Replace("'", "''");
            objProp.TransitCountry = TransitCountry;

            objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
            objProp.PrefferedTimeForSampling = drpTimegap.SelectedItem.Text.Replace("'", "''");
            objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");//Shelflife calculation

            AppType = Session["AppType"].ToString();
            if (AppType == "B")
            {
                objProp.AppType = "B";

                objProp.ExporterDetails = txtExporter.Text.Replace("'", "''");
                objProp.ManufacturerDetails = txtManufacturer.Text.Replace("'", "''");

                objProp.HSCode = txtHSCODE.Text.Replace("'", "''");
                objProp.ItemDesc = txtitmDesc.Text.Replace("'", "''");
            }
            else if (AppType == "G")
            {
                objProp.AppType = "G";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.ImporterAddress = txtImporterAddress.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
            }
            else if (AppType == "P")
            {
                objProp.AppType = "P";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.ImporterAddress = txtImporterAddress.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
            }
            else if (AppType == "R")
            {
                objProp.AppType = "R";
                objProp.IECODE = txtIECODEGA.Text.Replace("'", "''");
                objProp.ImporterName = txtNameThreeGA.Text.Replace("'", "''");
                objProp.ImporterAddress = txtImporterAddress.Text.Replace("'", "''");
                objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
            }
            //objProp.PrefferedDateForSampling = txtPrefferedDate.Text;
            //objProp.PrefferedTimeForSampling = drpTimegap.SelectedValue;

            string Result = client.Update_ClarifiedApplication(objProp);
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/ClarificationAppList.aspx");
    }
    protected void Btn_GoBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/ClarificationAppList.aspx");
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
        impObj.IECODE = ViewState["IECODE"].ToString();
        impObj.UploadedBy = Session["LicenseNo"].ToString();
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
            myProp.UploadedBy = Session["LicenseNo"].ToString();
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

            //By vaseem on 23-12-2013
            string documentPath = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            //string documentPath = "../writereaddata/" + hdnDocFile.Value;



            if (hdnUploadedDoc.Value != "")
            {
                linkAttach.Visible = false;
                linkRemove.Visible = true;

            }

        }

    }
    private void BindListofDocument(int docId)
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the documents which is uploaded by CHA. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        ImporterDataTypes myProp = new ImporterDataTypes();
        //myProp.UserID = Session["USERID"].ToString();
        myProp.UploadedBy = Session["LicenseNo"].ToString();
        myProp.DocId = docId;
        myProp.QType = "1";
        myProp.ConsignmentID = CID;
        myProp.IECODE = ViewState["ClarifyIECode"].ToString();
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
    protected void lnkComDoc_Click(object sender, EventArgs e)
    {
        LinkButton lnkBtn = (LinkButton)sender;
        // GridViewRow row = (GridViewRow)btn.NamingContainer;
        HiddenField DocID = (HiddenField)lnkBtn.FindControl("hdnDocID");
        BindListofDocument(Convert.ToInt32(DocID.Value));
        MPE1.Show();
        PrintGridHeader();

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
            myProp.UploadedBy = Session["LicenseNo"].ToString();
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

                //By vaseem on 23-12-2013
                string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + DocFile.Value;
                //string filePath = "../writereaddata/" + DocFile.Value;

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
            // HiddenField hdnDocFileNm = (HiddenField)itm.FindControl("hdnDocFile");
            //****Added By Jitendra as on 09.09.2014***********************//
            Label lblErrBOEAttGA = (Label)itm.FindControl("lblErrBOEAttGA");
            lblErrBOEAttGA.Visible = false;
            //******************end****************************************//
            if ((inpFile.PostedFile.FileName == ""))
            {
                // lblAppMsg.Text = "Error - a file name must be specified.";
            }
            else
            {
                int fileSize = inpFile.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    lbl_ER.Text = "File size exceeds 3 MB";
                    ER.Visible = true;
                    return;
                }
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                ImporterDataTypes myProp = new ImporterDataTypes();
                IMPORTERClient client1 = new IMPORTERClient();
                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string datetime1 = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext1 = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                string fileName1 = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM") + "/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime1 + ext1;
                FilePath = path1 + "\\" + fileName1;
                Session["Path1"] = FilePath.ToString();
                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName1);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                //End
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
                //DocID.Value == "12" || DocID.Value == "2" || DocID.Value == "4" || DocID.Value == "5" || DocID.Value == "6"
                if (DocID.Value == "12" || DocID.Value == "2" || DocID.Value == "4" || DocID.Value == "5" || DocID.Value == "28" || DocID.Value == "29")
                {
                    
                    string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                    string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                    // string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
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
                    if (Session["IECODE"] == null)
                    {
                        myProp.IECODE = txtIECODEGA.Text.Trim();
                        myProp.CreatedBy = Session["LicenseNo"].ToString();
                    }
                    else
                    {
                        myProp.IECODE = Session["IECODE"].ToString();
                        myProp.CreatedBy = Session["IECODE"].ToString();
                    }
                   
                    myProp.DocId = Convert.ToInt32(DocID.Value);
                    myProp.DocName = DocName.Value;
                    myProp.DocFile = fileName;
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
                    // string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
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

                    //By vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;

                    hypDoc.Visible = true;
                    hypDoc.NavigateUrl = myDocURL;
                    hypDoc.Target = "_blank";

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
        PrintGridHeader();
    }

    /// <summary>
    /// Normal Product Edit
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
    protected void txtHSCODEGA_TextChanged(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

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

                    HdnEndDecl.Value = FilePhyPathDec.ToString();

                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + HdnEndDecl.Value;
                    LblErDcltrs.Visible = false;
                    HylnkVw_EndDclrt.Visible = true;
                    HylnkVw_EndDclrt.NavigateUrl = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(ds.Tables[5].Rows[0]["EndDeclaration"].ToString());

                    Flp_EndDclrt.Visible = false;
                    RegularExpressionValidator14.Visible = false;
                    btn_AttachEndDclr.Visible = false;
                    Lnk_RmvEndDclrts.Visible = true;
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
            client.Update_ProductVsDocument(CID, Session["ItemCodePrd"].ToString(), "11", "End Usage Declaration", HdnEndDecl.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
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
    bool CheckProductsFromProductMaster(string HSCode)
    {
        /// <summary>
        /// Purpose                     : This function is used to check the product.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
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
    /// <summary>
    /// Bulk Import 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 

    protected void lnkEditImporterBulk_Click(object sender, EventArgs e)
    {
        // In Case of Bulk Import.

        LinkButton lnkBtn = (LinkButton)sender;
        HiddenField hdnIECODE = (HiddenField)lnkBtn.FindControl("hdnIECODE");
        ViewState["IECODE"] = hdnIECODE.Value;
        BindImporterDetailsin_Bulk(CID, hdnIECODE.Value);
        tblAddBADetails.Visible = true;
        HiddenField hdnSr_Num = (HiddenField)lnkBtn.FindControl("hdnSr_Num");
        ViewState["hdnSr_Num"] = hdnSr_Num.Value;

    }
    void BindImporterDetailsin_Bulk(string ConsignmentID, string IECode)
    {
        /// <summary>
        /// Purpose                     : This Function is used to Bind Importer Details in Bulk application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes Myprop = new CompositeDataTypes();

        Myprop.ConsignmentID = CID;
        Myprop.IECODE = IECode;
        try
        {

            client.Open();
            DataSet ds = client.BindDetailsforProductInBulk(Myprop);
            client.Close();


            drpCFSLocation.DataSource = ds.Tables[0];
            drpCFSLocation.DataTextField = "CFSName";
            drpCFSLocation.DataValueField = "CFSId";
            drpCFSLocation.DataBind();
            drpCFSLocation.Items.Insert(0, new ListItem("-Select-", "0"));

            drpUnit.DataSource = ds.Tables[1];
            drpUnit.DataTextField = "Unit";
            drpUnit.DataBind();
            drpUnit.Items.Insert(0, new ListItem("-Select-", "0"));

            txtIECODE.Text = ds.Tables[2].Rows[0]["IECODE"].ToString();
            txtNameThree.Text = ds.Tables[2].Rows[0]["ComapnyName"].ToString();
            txtBOE.Text = ds.Tables[2].Rows[0]["BillofEntry"].ToString();
            txtBOEDate.Text = ds.Tables[2].Rows[0]["BillofEntryDate"].ToString();
            txtQty.Text = ds.Tables[2].Rows[0]["Qty"].ToString();

            txtInvoice.Text = ds.Tables[2].Rows[0]["InvoiceValue"].ToString();
            txtNoofCont.Text = ds.Tables[2].Rows[0]["NoofContainer"].ToString();



            string unit = ds.Tables[2].Rows[0]["Unit"].ToString();
            string unitLocVal = null;
            foreach (ListItem list in drpUnit.Items)
            {
                if (unit == list.Text)
                {
                    unitLocVal = list.Value;
                    break;
                }

            }

            drpUnit.SelectedValue = unitLocVal;

            string cfsLocation = ds.Tables[2].Rows[0]["CFSLocation"].ToString();
            string cfsLocVal = null;
            foreach (ListItem list in drpCFSLocation.Items)
            {
                if (cfsLocation == list.Text)
                {
                    cfsLocVal = list.Value;
                    break;
                }

            }
            drpCFSLocation.SelectedValue = cfsLocVal;


           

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

            client.Open();
            client.Open();
            DataSet ds = new DataSet();
            ds = client.BindImporterNameByIECODE(txtIECODEGA.Text);
            txtNameThreeGA.Text = ds.Tables[0].Rows[0][0].ToString();
            txtImporterAddress.Text = ds.Tables[0].Rows[0][1].ToString();
            //txtNameThree.Text = client.BindImporterNameByIECODE(txtIECODE.Text);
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

    protected void btnAttachImpExm_Click(object sender, EventArgs e)
    {
        //Importer Examination Order
        lblInpFileBOE.Visible = false;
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
            else
            {
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //By vaseem on 23-12-2013
                // string path = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString();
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

                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEO, fileName);
                //inpFileEO.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                client = new CHAClient();
                //client.Open();
                //client.insert_BOE_DocumentDetails("1", "Examination Order", fileName, LicenseNo.ToString(), "", Hdn_RefNo.Value);
                //client.Close();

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
    protected void btnAttachBOE_Click(object sender, EventArgs e)
    {
        lblInpFileBOE.Visible = false;
        lblInpFileEO.Visible = false;
        lblInpFileEUB.Visible = false;
        //Attach BOE in Importer Details
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            int inpFileSzBOE = inpFileBOE.PostedFile.ContentLength;
            if ((inpFileBOE.FileName == ""))
            {
                lblInpFileBOE.Visible = true;
                lblInpFileBOE.Text = "Select File to Attach";
                return;
                //lblMessage.Text = "Error - a file name must be specified.";
            }
            else if (inpFileSzBOE > 3145728)
            {
                lblInpFileBOE.Visible = true;
                lblInpFileBOE.Text = "File size exceeds  3 MB";
                return;

            }
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //By vaseem on 23-12-2013
                //string path = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileBOE.PostedFile.FileName));
                // string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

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
                //*********************End*****************************************//

                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileBOE, fileName);
                //inpFileBOE.PostedFile.SaveAs(path + "\\" + fileName);
                //End
                //By vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;

                //*********Added By Jitendra as on 25-Feb-2014*********//
              
                 CHAClient client1 = new CHAClient();
                  
                string  DocId = "0";
                string DocName = "Bill of Entry";
                string  DocFile = fileName;
                string ConsignmentID = Session["CID_A"].ToString();
                string Ser_Num = ViewState["hdnSr_Num"].ToString();

                //************ADDED BY JITENDRA AS ON 08.09.2014***********************//
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path1 + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblInpFileBOE.Visible = true;
                        lblInpFileBOE.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client1.Open();
                    int rtnVal = client1.UpdateDocforClarificationInBulk(ConsignmentID, DocFile, DocId, DocName, Ser_Num);
                    client1.Close();
                    if (rtnVal == 1)
                    {
                        //by vaseem on 24-12-2013
                        // clsFileUpload.CHA_Doc_Save(inpFileBOE, fileName);// Commented By Jitendra as on 09.09.2014
                        //inpFileBOE.PostedFile.SaveAs(path + "\\" + fileName);
                        //End

                    }
                    //******************************************************//
                    hyrlinkAttachBOE.Visible = true;
                    hyrlinkAttachBOE.NavigateUrl = myDocURL;
                    bind_Documents();
                    inpFileBOE.Visible = false;
                    rfvinpFileBOE.Visible = false;
                    btnAttachBOE.Visible = false;
                    lnkbtnAttachBOE.Visible = true;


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
    protected void btnAttachEndUsageBond_Click(object sender, EventArgs e)
    {
        //Attach End Usage Bond
        lblInpFileBOE.Visible = false;
        lblInpFileEO.Visible = false;
        lblInpFileEUB.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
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
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileEUB.PostedFile.FileName));
                //  string fileName = "AppDocs/EUB_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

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

                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileEUB, fileName);
                //inpFileEUB.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                client = new CHAClient();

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
        /// <summary>
        /// Purpose                     : This function is used to Delete the document which is uploaded by the Applicant..
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myProp = new CompositeDataTypes();
        if (ViewState["IECODE"] != null && ViewState["ExmOrderDocId"] != null)
        {
            myProp.IECODE = ViewState["IECODE"].ToString();
            myProp.DocId = ViewState["ExmOrderDocId"].ToString();
            myProp.ConsignmentID = CID;

            try
            {
                client.Open();
                int i = client.Delete_DocumentInClarificatin(myProp);
                client.Close();

                if (File.Exists(Server.MapPath(ViewState["ExmOrderFileName"].ToString())))
                {
                    //Deltes the file from the Physical path on the server
                    File.Delete(Server.MapPath(ViewState["ExmOrderFileName"].ToString()));
                }

                hyrlinkAttachImpExm.Visible = false;
                bind_Documents();
                inpFileEO.Visible = true;
                rfvinpFileEO.Visible = true;
                btnAttachImpExm.Visible = true;
                lnkbtnAttachImpExm.Visible = false;

                ViewState["ExmOrderDocId"] = null;
                ViewState["ExmOrderFileName"] = null;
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
    }
    void Delete_AttachBOEBulk()
    {
        /// <summary>
        /// Purpose                     : This function is used to Delete the BoE Document which is uploaded by the applicant.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myProp = new CompositeDataTypes();
        if (ViewState["IECODE"] != null && ViewState["BOEDocId"] != null)
        {
            myProp.IECODE = ViewState["IECODE"].ToString();
            myProp.DocId = ViewState["BOEDocId"].ToString();
            myProp.ConsignmentID = CID;

            try
            {
                client.Open();
                client.Delete_DocumentInClarificatin(myProp);
                client.Close();

                if (File.Exists(Server.MapPath(ViewState["EUBFileName"].ToString())))
                {
                    //Deltes the file from the Physical path on the server
                    File.Delete(Server.MapPath(ViewState["EUBFileName"].ToString()));
                }

                hyrlinkAttachBOE.Visible = false;
                bind_Documents();
                inpFileBOE.Visible = true;
                rfvinpFileBOE.Visible = true;
                btnAttachBOE.Visible = true;
                lnkbtnAttachBOE.Visible = false;

                ViewState["BOEDocId"] = null;
                ViewState["BOEFileName"] = null;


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
    }
    void Delete_AttachEndUsageBondBulk()
    {
        /// <summary>
        /// Purpose                     : This function is used to Delete the End of Uses Document which is uploaded by the applicant.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        CompositeDataTypes myProp = new CompositeDataTypes();
        if (ViewState["IECODE"] != null && ViewState["EUBDocId"] != null)
        {
            myProp.IECODE = ViewState["IECODE"].ToString();
            myProp.DocId = ViewState["EUBDocId"].ToString();
            myProp.ConsignmentID = CID;

            try
            {
                client.Open();
                client.Delete_DocumentInClarificatin(myProp);
                client.Close();

                if (File.Exists(Server.MapPath(ViewState["BOEFileName"].ToString())))
                {
                    //Deltes the file from the Physical path on the server
                    File.Delete(Server.MapPath(ViewState["BOEFileName"].ToString()));
                }

                hyrlinkAttachEndUsageBond.Visible = false;
                bind_Documents();
                inpFileEUB.Visible = true;
                rfvinpFileEUB.Visible = true;
                btnAttachEndUsageBond.Visible = true;
                lnkbtnAttachEndUsageBond.Visible = false;

                ViewState["EUBDocId"] = null;
                ViewState["EUBFileName"] = null;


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
    }
    protected void lnkAdd_Click(object sender, EventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FSSAI_SupportClient client1 = new FSSAI_SupportClient();//******Added by jitendra as on 22-Feb-2014
        CompositeDataTypes myProp = new CompositeDataTypes();
        CHAClient client = new CHAClient();
        try
        {
            myProp.IECODE = txtIECODE.Text;
            myProp.ConsignmentID = CID;

            myProp.BillofEntry = txtBOE.Text;
            myProp.BillofEntryDate = txtBOEDate.Text;
            myProp.Qty = txtQty.Text;
            myProp.Unit = drpUnit.SelectedItem.Text;
            myProp.CFSLocation = drpCFSLocation.SelectedItem.Text;
            myProp.InvoiceValue = txtInvoice.Text;
            myProp.ContainerNo = txtNoofCont.Text;

            if (ValidateBulkImport())
            {
                //*****  For Check Duplicate Bill Of Entry****** 
                //***** Modify By Jitendra as on 30-May-2014*****//
                client.Open();
                bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOE.Text, CID, txtIGMNo.Text.Trim(), drpdwn_PortofEntry.SelectedValue, txtBOEDate.Text);
                if (boolFlag == true)
                {
                    lblBOEErr.Visible = true;
                    lblBOEErr.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOE.Text = string.Empty;
                    txtBOE.Focus();
                     return;
                }
                else
                {
                    //client.Open();
                    int i = client.Update_ImporterInClarificatin(myProp);
                    GetAppForClarify();
                    tblAddBADetails.Visible = false;
                }
                client.Close();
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
    protected void lnkCancel_Click(object sender, EventArgs e)
    {
        tblAddBADetails.Visible = false;
    }

    bool ValidateBulkImport()
    {
        /// <summary>
        /// Purpose                     : This function is used to validate the BoE date in Bulk Import application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = true;

        DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        formatNew.ShortDatePattern = "dd/MM/yyyy";

        string BOEDate = txtBOEDate.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");


        DateTime BOEDateA = DateTime.Parse(BOEDate, formatNew);
        DateTime CurrentDateA = DateTime.Parse(CurDate, formatNew);


        if (BOEDateA > CurrentDateA)
        {
            Div7.Visible = true;
            lblMessage.Text = "";
            lblMessage.Visible = true;
            flag = false;
            lblMessage.Text = "Bill of Entry Date cannot be greated than today`s date.";
            txtBOEDate.Focus();
        }
        else
        {
            Div7.Visible = false;
        }
        string[] arr = txtNoofCont.Text.Split(',');
        bool flag1 = true;
        bool flag2 = true;
        if (drpdwn_ModeofEntry.SelectedValue != "Air" && Session["AppType"].ToString() != "B")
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
              

            }
        }
        return flag;
    }
    protected void GVProductGA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
   
        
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
                // string fileName = "AppDocs/CER_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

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
                //************ADDED BY JITENDRA AS ON 17.06.2015************************************//

               // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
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
        drpdwn_ModeofEntry.Enabled = true;
        ddlSourceCountry.Enabled = false;
        lst_TransitCountry.Enabled = true;
        drpdwn_Importpurpose.Enabled = false;
        txtImpDet.Enabled = false;
        txtIECODEGA.Enabled = false;
        txtNameThreeGA.Enabled = false;
        txtImporterAddress.Enabled = false;
        txtBOEGA.Enabled = false;
        txtBOEDateGA.Enabled = false;
        txtHSCODE.Enabled = false;
        txtitmDesc.Enabled = false;
        txtExporter.Enabled = false;
        txtManufacturer.Enabled = false;
        txtTotQty.Enabled = false;
        drpUnitAll.Enabled = false;
        txtIECODE.Enabled = false;
        txtNameThree.Enabled = false;
        txtBOE.Enabled = false;
        txtBOEDate.Enabled = false;
        txtQty.Enabled = false;
        drpUnit.Enabled = false;
        drpCFSLocation.Enabled = false;
        txtInvoice.Enabled = false;
        txtNoofCont.Enabled = false;
        inpFileEO.Enabled = false;
        inpFileBOE.Enabled = false;
        inpFileEUB.Enabled = false;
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
        txtHSCODE.Enabled = false;
        txtitmDesc.Enabled = false;
        img_Cal.Visible = false;
        //txtIGMDate.Enabled = false;
    }

    /// <summary>
    /// Purpose                     :This function is used to bind the  editable information which is given by AO at the time of scrutiny.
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
            ViewState["BOE"]="F";
            ViewState["CFS"] = "F";
            ViewState["CHA"] = "F";
            ViewState["DOC"] = "F";
           
            client.Open();
            DataSet ds = client.BindEditInfoDtls(Session["CID_A"].ToString());
            client.Close();
            DataTable dt = ds.Tables[1];
            ViewState["ItemCode"] = ds.Tables[4]; //Added by Jitendra as 11-Mar-2014
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["EditInfoId"].ToString() == "1")
                    {
                        txtBOE.Enabled = true;
                        txtBOEGA.Enabled = true;
                        inpFileBOE.Enabled = true;
                        TR_BOEAttch.Visible = true;
                        ViewState["BOE"] = "B";
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "2")
                    {
                        txtBOEDateGA.Enabled = true;
                        txtBOEDate.Enabled = true;
                        ViewState["BOE"] = "B";
                        img_Cal.Visible = true;
                    }
                    if (dt.Rows[i]["EditInfoId"].ToString() == "3")
                    {
                        drpCFSGA.Enabled = true;
                        drpCFSLocation.Enabled = true;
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
                        txtManufacturer.Enabled = true;
                        txtQty.Enabled = true;
                        txtInvoice.Enabled = true;
                        txtQtyGA.Enabled = true;
                        txtInvoiceGA.Enabled = true;
                        drpUnit.Enabled = true;
                        drpUnitGA.Enabled = true;
                        txtNoofCont.Enabled = true;
                        txtNoofContGA.Enabled = true;
                        drpCFSGA.Enabled = true;
                        drpCFSLocation.Enabled = true;

                         //Added by jitendra as on 02/05/2014
                        txtHSCODE.Enabled = true;
                        txtitmDesc.Enabled = true;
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
                        txtIGMDate.Enabled = true;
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
        /// Purpose                     :This function is used to insert the  editable information which is given by AO at the time of scrutiny.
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
                      int a = client.InsertEditInfoDtls(dt.Rows[i]["EditInfoId"].ToString(), Session["CID_A"].ToString(), "Y",null,null,(dt.Rows[i]["ConsIncrementId"].ToString()));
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

    public bool ValidateManfDate()//For validating Manf. Date against IGM Date
    {
        /// <summary>
        /// Purpose                     : This function is used to validate Manf. Date against IGM Date.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (Session["AppType"].ToString() == "B")
        {
            if (txtIGMDate.Text != "" && txtManfDateBA.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                DateTime IGMDate = DateTime.Parse(txtIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
                DateTime ManfDate = DateTime.Parse(txtManfDateBA.Text, format);
              if (IGMDate < ManfDate)
                {
                    // alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Manufacturing Date can not be greater than IGM/Arrival Date.')", true);
                    ///arguments.IsValid = false;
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
        else
        {
            if (txtIGMDate.Text != "" && txtManfDate.Text != "")
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                DateTime IGMDate = DateTime.Parse(txtIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
                DateTime ManfDate = DateTime.Parse(txtManfDate.Text, format);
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

    
    //************************  Addded By nandan Rai date(22/01/2016) for PADR ***************************************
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
    /// <summary>
    /// Purpose                     : This function is used to delete the Specimen Copy of PADS application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Comments Added by jitendra on 10/06/2016
    /// </summary>
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_SpecimenCopy.Value);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);

           // client.Delete_ProductVsDocuments(CID, "", "Specimen Copy of Label");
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
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();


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
    protected void Btn_AttSpecimenLbl_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
           
            int inpFileSzEO = Flp_SpecimenLbl.PostedFile.ContentLength;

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
                string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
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
                Session["PathBA2"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["PathBA2"].ToString()))
                {
                    string PathF1 = Session["PathBA2"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        Div1.Visible = true;
                        Lbl_CopyLbl.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    Hdn_SpecimenLbl.Value = fileName.ToString();

                    client.Update_ProductVsDocument(CID, "", "11", "Specimen Copy of Label", Hdn_SpecimenLbl.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);

                    client.Close();


                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                    Lbl_CopyLbl.Visible = false;

                    Hyl_ViewASpecimenLbl.Visible = true;
                    Hyl_ViewASpecimenLbl.NavigateUrl = myDocURL;

                    Flp_SpecimenLbl.Visible = false;
                    RegularExpressionValidator2.Visible = false;
                    Btn_AttSpecimenLbl.Visible = false;
                    Lnk_RmAttSpecimenLbl.Visible = true;


                }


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

                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(Flp_IngredientDtl.PostedFile.FileName));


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
                    Hdn_IngredientDtl1.Value = fileName.ToString();

                    //***********************************  Created By Nandan Rai date 14/01/2016 for inser Ingredient details *************************//
                    client.Update_ProductVsDocument(CID, "", "11", "Ingredient details", Hdn_IngredientDtl1.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
                   client.Close();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Lbl_IngredientDtlBA.Visible = false;
                    Hpl_VwIngredientDtl.Visible = true;
                    Hpl_VwIngredientDtl.NavigateUrl = myDocURL;

                    Flp_IngredientDtl.Visible = false;
                    RegularExpressionValidator3.Visible = false;
                    Btn_AttIngredientDtl.Visible = false;
                    Lnk_RmIngredientDtl.Visible = true;
                 }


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

            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            client.Open();
            client.Delete_ProductVsDocuments(CID, "", "Specimen Copy of Label");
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
            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            client.Open();
            client.Delete_ProductVsDocuments(CID, "", "Ingredient details");
            client.Close();


            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_IngredientDtl1.Value);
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

                    Flp_EndDclrt.Visible = false;
                    RegularExpressionValidator14.Visible = false;
                    btn_AttachEndDclr.Visible = false;
                    Lnk_RmvEndDclrts.Visible = true;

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
    // End nandan Rai

    //New Add in bulk  for attach file end of declarition date(18/04/2016)

    protected void Btn_EndAttach_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            int inpFileSzEO = Flp_endUsages.PostedFile.ContentLength;
            if (inpFileSzEO <= 0)
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                Lbl_endUsages.Visible = true;
                Lbl_endUsages.Text = "Select File to Attach";
                return;
            }
            else if (inpFileSzEO > 3145728)
            {
                Lbl_endUsages.Visible = true;
                Lbl_endUsages.Text = "File size exceeds  3 MB";
                return;

            }
            else
            {
                client.Open();
                string doc_ID = client.Get_DocumentID();
                //  client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(Flp_endUsages.PostedFile.FileName));
                string fileName = "ExmOrder_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                clsFileUpload.CHA_Doc_Save(Flp_endUsages, fileName);
                string FilePath2 = path + "\\" + fileName;
                Session["Pathendus"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Pathendus"].ToString()))
                {
                    string PathF1 = Session["Pathendus"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        Lbl_endUsages.Visible = true;
                        Lbl_endUsages.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    Hdn_endUsages.Value = fileName.ToString();
                    //  client.Open();
                    client.Update_ProductVsDocument(CID, "", "11", "End Usage Declaration", Hdn_endUsages.Value, Convert.ToString(ViewState["IECODE"]), LicenseNo);
                    client.Close();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Lbl_endUsages.Visible = false;
                    Hlnk_EndUsages.Visible = true;
                    Hlnk_EndUsages.NavigateUrl = myDocURL;

                    Flp_endUsages.Visible = false;
                    RegularExpressionValidator17.Visible = false;
                    Btn_EndAttach.Visible = false;
                    Lnk_EndRemove.Visible = true;


                }
            }
        }
        catch (Exception exc)
        {

        }
    }
    protected void Lnk_EndRemove_Click(object sender, EventArgs e)
    {
        try
        {

            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            client.Open();
            client.Delete_ProductVsDocuments(CID, "", "End Usage Declaration");

            client.Close();
            string FilePhyPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + Convert.ToString(Hdn_endUsages.Value);
            if (File.Exists(FilePhyPath))
                File.Delete(FilePhyPath);
            Hdn_endUsages.Value = "";
            Lbl_endUsages.Visible = false;
            Hlnk_EndUsages.Visible = false;
            Flp_endUsages.Visible = true;
            RegularExpressionValidator17.Visible = false;
            Btn_EndAttach.Visible = true;
            Lnk_EndRemove.Visible = false;

        }
        catch (Exception ec)
        {

        }
    }
    // End nandan Rai
    protected void DDL_COPMGA_SelectedIndexChanged(object sender, EventArgs e)
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        List<string> result = new List<string>();
        string CountryCode = DDL_COPMGA.SelectedValue;
        string ManufacturerName = "";
        ds = Client.GetAutoCompleteData(CountryCode, ManufacturerName);
        if (ds.Tables[1].Rows.Count > 0)
        {
            txtManufacturer.Text = ds.Tables[1].Rows[0]["Manf_Name"].ToString();

        }
        else
        {
            txtManufacturer.Text = "";
        }


    }
    protected void drpRetailPrePack_SelectedIndexChanged(object sender, EventArgs e)
    {
        DDL_StorageConditionGA.Enabled = true;
        if (drpRetailPrePack.SelectedValue == "YES")
        {
            DDL_StorageConditionGA.Enabled = false;
            DDL_StorageConditionGA.SelectedIndex = 6;
        }

    }

    protected void CheckBox7_CheckedChanged(object sender, EventArgs e)
    {
        //if (CheckBox7.Checked == true)
        //{
        //    DdlBlkMnfMonth.Visible = true;
        //    DdlBlkMnfYear.Visible = true;
        //    txtManfDateBA.Visible = false;
        //}
        //else
        //{
        //    DdlBlkMnfMonth.Visible = false;
        //    DdlBlkMnfYear.Visible = false;
        //    txtManfDateBA.Visible = true;

        //}
        //CheckBox8.Checked = false;
    }
    protected void CheckBox8_CheckedChanged(object sender, EventArgs e)
    {
         
    }
    protected void CheckBox5_CheckedChanged(object sender, EventArgs e)
    {
         
    }
    protected void CheckBox6_CheckedChanged(object sender, EventArgs e)
    {
        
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
            txtBBDate.Text = "";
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
            txtManfDate.Text = "";
        }
        else
        {
            DdlMan_month.Visible = false;
            DdlMan_Year.Visible = false;
            txtManfDate.Visible = true;
        }
        CheckBox1.Checked = false;
    }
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

    protected void lnkAddGA_Click(object sender, EventArgs e)
    {

    }

    protected void lnkCancelGA_Click(object sender, EventArgs e)
    {

    }
}

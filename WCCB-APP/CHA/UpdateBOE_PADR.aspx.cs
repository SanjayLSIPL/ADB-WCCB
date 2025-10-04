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
using System.Text;//**********Added By Jitendra as on 01.02.2016

public partial class CHA_Module_Clarification : System.Web.UI.Page
{
    string CID;
    string App_ID;
    string LicenseNo;
    string AppType;
    string trnstCntry = "";
    string commonDocId = null;
    string retVal = "0";
    string IMP_email = "";//*************Added by jitendra as on 01.02.2016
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
        hdnCID.Value = Session["CID_A"].ToString(); 
        LicenseNo = Session["LicenseNo"].ToString();
        Page.MaintainScrollPositionOnPostBack = true;
        ViewState["CHA"] = "F";
        trAormks.Visible = false;
        trAppApproved.Visible = false;
        trHistory.Visible = false;
        trQty.Visible = false;
        trFltNo.Visible = false;
        tdInvoice.Visible = false;
        if (!Page.IsPostBack)
        {
            tblMain.Visible = true;
            GetAllCFS();
            GetAppForClarify();
            bindApplication();
            BindCHARepresentative();
            bind_Documents();
            if (Session["AppType"].ToString() == "B")
                trBOEDetail.Visible = false;
            else
                trBOEDetail.Visible = true;
              
           
           
            if (!string.IsNullOrEmpty(Convert.ToString(Request["Flag"])))
            {
                lbl_Success.Text = "Application Clarified Successfully";
                SC_DIV.Visible = true;
                Btn_GoBack.Visible = true;
                btnSubmitApplication.Visible = false;
                txtRemark.Enabled = false;
                lblBOEErrMsg.Visible = false;
            }
          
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
    }
    void GetAppForClarify()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the PADS application(s) which BoE has to be updated by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
       
        try
        {
            client.Open();
            ds = client.GetAppClarifyByConsId(CID, LicenseNo);
            client.Close();
            ViewState["ItemCode"] = "0";

            gvProducts.DataSource = ds.Tables[4];//For Bulk 
            gvProducts.DataBind();
           

            GVProductGA.DataSource = ds.Tables[4];//For without Bulk 
            GVProductGA.DataBind();
      

            if (ds.Tables[4].Rows.Count > 0)
            {
                hdnIsKachaBoE.Value = ds.Tables[4].Rows[0]["IsKachaBOE"].ToString();
                if (ds.Tables[4].Rows[0]["AppType"].ToString() == "G")
                {
                    Session["AppType"] = "G";
                    trBOEDetail.Visible = true;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                    trAddBAPrdHead.Visible = false;
                    

                }
                else if (ds.Tables[4].Rows[0]["AppType"].ToString() == "B")
                {
                    Session["AppType"] = "B";
                    trBOEDetail.Visible = false;
                    trAddBAPrdValue.Visible = true;
                    trAddGAprdHead.Visible = false;
                    trAddGAprdValue.Visible = false;
                    trAddBAPrdHead.Visible = true;
                   

                }
                else if (ds.Tables[4].Rows[0]["AppType"].ToString() == "P")
                {
                    Session["AppType"] = "P";
                    trBOEDetail.Visible = true;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                   
                }
                else if (ds.Tables[4].Rows[0]["AppType"].ToString() == "R")
                {
                    Session["AppType"] = "R";
                    trBOEDetail.Visible = true;
                    trAddBAPrdHead.Visible = false;
                    trAddBAPrdValue.Visible = false;
                    trAddGAprdHead.Visible = true;
                    trAddGAprdValue.Visible = true;
                   
                }
                lbl_ConID.Text = ds.Tables[4].Rows[0]["ConsignmentID"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["IGMNumber"])))
                txtIGMNo.Text = ds.Tables[4].Rows[0]["IGMNumber"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["PreffSampDate"])))
                txtPrefferedDate.Text = ds.Tables[4].Rows[0]["PreffSampDate"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["PreffSampTime"])))
                drpTimegap.SelectedValue = ds.Tables[4].Rows[0]["PreffSampTime"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BillofEntry"])))
                txtBOEGA.Text = ds.Tables[4].Rows[0]["BillofEntry"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["BOEDate"])))
                txtBOEDateGA.Text = ds.Tables[4].Rows[0]["BOEDate"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["AirWayBillNO"])))
                txtAWB.Text = ds.Tables[4].Rows[0]["AirWayBillNO"].ToString();
                hdnPADRClrReq.Value = ds.Tables[4].Rows[0]["PADR_ClrReq"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["IGM_Dt"])))
                txtIGMDate.Text = ds.Tables[4].Rows[0]["IGM_Dt"].ToString();
            }
          else
            {

                trBOEDetail.Visible = true;
                trAddBAPrdHead.Visible = false;
                trAddBAPrdValue.Visible = false;
                trAddGAprdHead.Visible = false;
                trAddGAprdValue.Visible = false;
                Session["AppType"] = null;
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
    void BindCHARepresentative()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind CHA Representative details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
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
        /// Purpose                     : This Function is used to bind the Import Purpose.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindImportPurpose();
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

  
    void DeleteBillofEntry()
    {
        /// <summary>
        /// Purpose                     : This function is used to delete the uploaded BoE.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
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
        /// Created on                  : Jan 2015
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
    void BindUnits()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the unit.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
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
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSourceCountry();
           


           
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
    /// Purpose                     : Bind application for Clarifation.
    /// Created by                  : FICS Development Team
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 16-01-2016.
    /// Modification History        : Comments Added by Jitendra on 16-01-2016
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
            BindClarification(ds.Tables[5]);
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
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by Jitendra on 21-01-2016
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
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by Jitendra on 21-01-2016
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
    /// Purpose                     : To get BoE Clarification details for the application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by Jitendra on 19-01-2016
    /// </summary>
    void BindClarification(DataTable dt)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (dt.Rows.Count>0)
            {
            gvNotings.DataSource = dt;
            gvNotings.DataBind();
            trHistory.Visible = true;
            }
            else
               trHistory.Visible = false;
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
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by Jitendra on 21-01-2016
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

               
                //string path = Server.MapPath("../writereaddata");
                string fileName = doc_ID + "_" + Path.GetFileName(inpFile.PostedFile.FileName);
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);


                client = new CHAClient();
                client.Open();
                client.Update_DocumentDetails(CID, DocID.Value, DocName.Value, fileName, LicenseNo, hdnIECODE.Value, hdnCommonDoc.Value);
                client.Close();
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                hypDoc.Visible = true;
                hypDoc.NavigateUrl = myDocURL;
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

    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypBOE = (HyperLink)e.Row.FindControl("hypBOE");



            if (!string.IsNullOrEmpty(hdnDocFile.Value))
            {
                hypBOE.Visible = true;
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                hypBOE.NavigateUrl = myDocURL;
            }
            else
            {
                hypBOE.Text = "N/A";
            }


            //Added by Jitendra as on 11-Mar-2014
            HiddenField hdnItemCode = (HiddenField)e.Row.FindControl("hdnBItemCode");
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
      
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
            HtmlInputFile fuPhotoIDProof = (HtmlInputFile)GVCHARepresentative.FooterRow.FindControl("fuPhotoIDProof");
           if ((fuPhotoIDProof.PostedFile.FileName == ""))
            {
                
            }
            else
            {

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string fileName = "CHA_REP" + doc_ID + Path.GetFileName(fuPhotoIDProof.PostedFile.FileName);
                string FilePath = "UserImage" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
              
               clsFileUpload.CHA_Html_Doc_Save(fuPhotoIDProof, fileName);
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
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by Jitendra on 21-01-2016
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
            Session["Table_Doc"] = ds.Tables[2];

            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["IECODE"] = ds.Tables[0].Rows[0]["IECODE"].ToString();
                //DL_DocMain.DataSource = ds.Tables[0];
                //DL_DocMain.DataBind();
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                ViewState["DocID"] = "0";
                GV_Document.DataSource = ds.Tables[2];
                 GV_Document.DataBind();
                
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
    /// Purpose                     : Using WCF Clarify the  BoE Application from the AO.
    /// Created by                  : FICS Development Team
    /// Created on                  : Jan 2016
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 21-01-2016.
    /// Modification History        : Comments Added by jitendra on 21-01-2016
    /// </summary>
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {
        
        PrintGridHeader();
        lblRemErr.Visible = false;
        Div_remark.Visible = false;
        ER.Visible = false;

        if (ValidateForm())
        {
            if (!ValidateDocuments())
            {
              
                Div_remark.Visible = true;
                return;
            }

            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            FSSAI_SupportClient client1 = new FSSAI_SupportClient();
            try
            {
                if (Session["AppType"].ToString() != "B")
               {
                    client.Open();
		    bool boolFlag = false;
                    //bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOEGA.Text, CID, txtIGMNo.Text.Trim(), Session["Port"].ToString(), txtBOEDateGA.Text.Trim());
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
                        UpdateApplication();
                    }
                    client.Close();
               }
                else
                {
                    client.Open();
                    UpdateApplication();
                    client.Close();
                }
                if (retVal == "1")
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('BOE Details Submitted successfully !!');window.location ='List_Payment.aspx';", true);
                    //client.ClarifyApplication(CID, txtRemark.Text.Replace("'", "''"), "", LicenseNo);

                    //************Added by Jitendra as on 01.02.2016***************************************//
                    string MobileMsg = "Dear " + Session["FULLNAME"].ToString() + "<br/><br/>Your BoE Detail(s) For NOC Application No. <b>" + Session["CID_A"].ToString() + " </b> has been updated successfully.<br/>";
                    string Subject = "NOC Application - FSSAI Food Import Clearance System";
                    StringBuilder str = new StringBuilder();
                    //StringBuilder MailMsg = new StringBuilder();
                    string MailMsg="";
                    MailMsg= MailMsg +"<font color=#666666 face=Cambria>";
                    MailMsg= MailMsg +"Dear " + Session["FULLNAME"].ToString();
                    MailMsg = MailMsg + "<br/><br/>Your BoE Detail(s) For NOC Application No. <b>" + Session["CID_A"].ToString() + " </b> has been updated successfully.<br/> ";

                    MailMsg= MailMsg +"<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg= MailMsg +"<br/>-----------------------";
                    MailMsg= MailMsg +"<br/> <br/><br/>Disclaimer";
                    MailMsg= MailMsg +"<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg= MailMsg +"</font>";


                    string snt = "";
                    snt = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                   
                    //********************End**************************************************************//


                    lbl_Success.Text = "BOE Details Submitted Successfully !!";
                    SC_DIV.Visible = true;
                    txtRemark.Enabled = false;
                    Btn_GoBack.Visible = true;
                    btnSubmitApplication.Visible = false;
                    lblBOEErrMsg.Visible = false;
                    GV_Document.Columns[3].Visible = false;
                    tdRemarks.Visible = false;
            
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
               // Response.Redirect("../CHA/List_Payment.aspx?Flag=" + 1);
            }
        }

    }
    private bool ValidateDocuments()
    {
        /// <summary>
        /// Purpose                     : This Function is used to Validate Document(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = false;
        int countFlag = 0;
        for (int i = 0; i < GV_Document.Rows.Count; i++)
        {
            Label lblDocNm = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDocName");
            HyperLink hypDoc = (HyperLink)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
            HiddenField hdnDocID = (HiddenField)GV_Document.Rows[i].Cells[2].FindControl("hdnDocID");
           
           
            if (hdnDocID.Value == "0" && Session["AppType"].ToString() != "B")
            {

                if (hypDoc.NavigateUrl == "")
                {
                    countFlag += 1;
                    lbl_ER.Text = "Please upload the Mandatory Document(s).";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }
            }
            if (hdnDocID.Value == "1")
            {

                if (hypDoc.NavigateUrl == "")
                {
                    countFlag += 1;
                    lbl_ER.Text = "Please upload the Mandatory Document(s).";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }
            }
            if (hdnDocID.Value == "26")
            {

                if (hypDoc.NavigateUrl == "")
                {
                    countFlag += 1;
                    lbl_ER.Text = "Please upload the Mandatory Document(s).";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }
            }
           }
       
          if (countFlag > 0)
            {
                lbl_ER.Text = "Please upload the Mandatory Document(s).";
                lbl_ER.Visible = true;
                ER.Visible = true;
                return flag;
            }
            else
            {
                flag = true;
            }
          if (Session["AppType"].ToString() == "B")
          {

              foreach (GridViewRow gv in gvProducts.Rows)
              {
                  HyperLink hypBOE = (HyperLink)gv.FindControl("hypBOE");
                  if (hypBOE.Text == "N/A")
                  {
                      lbl_ER.Text = "Please upload the BoE Document(s).";
                      lbl_ER.Visible = true;
                      ER.Visible = true;
                      flag = false;
                      return flag;

                  }
              }
          }
          else
          {
              foreach (GridViewRow gv in GVProductGA.Rows)
              {
                  DropDownList drpCFS = (DropDownList)gv.FindControl("drpCFSGA");
                  if (drpCFS.SelectedItem.Text == "-Select-")
                  {
                      lbl_ER.Text = "Please select the CFS Location(s).";
                      lbl_ER.Visible = true;
                      ER.Visible = true;
                      flag = false;
                      return flag;

                  }
              }
          }
        return flag;
    }

    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : This Function is used to Validate Form Controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = true;
        DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
        formatNew.ShortDatePattern = "dd/MM/yyyy";

        string PrefDate = txtPrefferedDate.Text.ToString();
        string CurDateA = DateTime.Today.ToString("dd/MM/yyyy");


        DateTime PrefDateA = DateTime.Parse(PrefDate, formatNew);
        DateTime CurrentDateA = DateTime.Parse(CurDateA, formatNew);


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
        if (dt.Rows.Count < 1)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Please Add details in CHA’s Representative for Sampling section.";
        }

        else if (Session["AppType"].ToString() == "B")
        {
            if (txtIGMNo.Text.Trim() == "")
            {
                flag = false;
                ER.Visible = true;
                lbl_ER.Text = "Mode of entry all are mandatory fields.";

            }
            else
            {
                ER.Visible = false;
            }
        }
        else
        {
            if (txtBOEGA.Text.Trim() == "")
            {
                flag = false;
                ER.Visible = true;
                lbl_ER.Text = "Bill of entry, Mode of entry all are mandatory fields.";

            }
            else
            {
                ER.Visible = false;
            }
            if (txtIGMNo.Text.Trim() == "")
            {
                if (hdnIsKachaBoE.Value != "Y")
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "IGN No. is a mandatory field.";
                }
                else
                {
                    ER.Visible = false;
                }
            }
        }

        if (PrefDateA < CurrentDateA)
        {
            lblErrPrefDate.Visible = true;
            flag = false;
            //lblErrPrefDate.Visible = true;
            //lblErrPrefDate.Text = "Preferred Date of Sampling cannot be earlier than today's date.";
            lblErrPrefDate.Text = " Preferred Date of Sampling cannot be earlier than today`s date.";
            txtPrefferedDate.Focus();
        }
        else
        {
            lblErrPrefDate.Visible = false;
            //lblErrPrefDate.Visible = false;
        }
        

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

                Label lblDocName = (Label)e.Row.FindControl("lblDocName");
                if (DocID.Value == "0" || DocID.Value == "1" || DocID.Value == "26")
                {
                    lblStarMsg.Visible = true;
                }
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
                   
                    if (DocID.Value == "103")
                    {
                        e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                        e.Row.Style.Add("background-color", "#536675");
                        e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                        ViewState["DocID"] = DocID.Value;

                    }
     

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
                      
                        if (ViewState["DocID"].ToString() == "103")
                        {
                            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                            HypDocFormate.NavigateUrl = myDocURL;
                            HypDocFormate.Visible = true;
                        }
                       
                        hypDoc.Visible = false;
                        lnkComDoc.Visible = false;
                        lblDoc.Visible = true;
                        lbl_Type.Text = "(N)";
                        if (hdnDocFile.Value != "")
                        {
                            lblDoc.Visible = false;
                            hypDoc.Visible = true;
                            hypDoc.Text = "View Document";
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
              
                if (hdnClrUpload.Value=="Y")
                   lnk_removeFile.Visible = true;
                else
                   lnk_removeFile.Visible = false;
                //main if and else part ends
               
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
        /// Created on                  : Jan 2015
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
             }
        }
    }
    
    void UpdateApplication()
    {
        /// <summary>
        /// Purpose                     : This Function is used ton update the PADR application clarification by applicant.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes objProp = new CompositeDataTypes();
        DataSet dsApp = new DataSet();
        try
        {
            int Check = 0;
            client.Open();
           AppType = Session["AppType"].ToString();
            if (AppType == "B")
            {
                objProp.AppType = "B";
                 DataTable dtApp = new DataTable("App");
                dtApp.Columns.Add("ConsignmentID");
                dtApp.Columns.Add("ItemCode");
                dtApp.Columns.Add("IECode");
                dtApp.Columns.Add("BOE");
                dtApp.Columns.Add("BOEDate");
                dtApp.Columns.Add("CFSLocation");
                DataRow drApp;

                drApp = dtApp.NewRow();
                drApp["ConsignmentID"] = ""; //Session["CID_A"].ToString();
                drApp["ItemCode"] = "";// hdnItemCode.Value;
                drApp["IECode"] = "";// hdnIECODE.Value;
                drApp["BOE"] = "";//lblBoE.Value;
                drApp["BOEDate"] ="";//hdnBOEDATE.Value;
                drApp["CFSLocation"] = ""; //CFS.SelectedItem.Text;
                dtApp.Rows.Add(drApp);
                dsApp.Tables.Add(dtApp);
            }
            else if (AppType == "G" || AppType == "P" || AppType == "R")
            {
                DataTable dtApp = new DataTable("App");
                dtApp.Columns.Add("ConsignmentID");
                dtApp.Columns.Add("ItemCode");
                dtApp.Columns.Add("CFSLocation");
                DataRow drApp;
                foreach (GridViewRow gv in GVProductGA.Rows)
                {
                    DropDownList CFS = (DropDownList)gv.FindControl("drpCFSGA");
                    HiddenField ItemCode = (HiddenField)gv.FindControl("hdnItemCode");
                    drApp = dtApp.NewRow();
                    drApp["ConsignmentID"] = Session["CID_A"].ToString();
                    drApp["ItemCode"] = ItemCode.Value;
                    drApp["CFSLocation"] = CFS.SelectedItem.Text;
                    dtApp.Rows.Add(drApp);
                    objProp.BillofEntry = txtBOEGA.Text.Replace("'", "''");
                    objProp.BillofEntryDate = txtBOEDateGA.Text.Replace("'", "''");
                   
                }
                dsApp.Tables.Add(dtApp);
            }
                
                objProp.AppType = AppType;
                objProp.ConsignmentID = Session["CID_A"].ToString();
                objProp.UserID = Session["LicenseNo"].ToString();
                objProp.IGMNumber = txtIGMNo.Text.Trim();
                objProp.IGMDate = txtIGMDate.Text.Replace("'", "''");
                objProp.AirWayBillNO = txtAWB.Text.Replace("'", "''");
                objProp.PrefferedDateForSampling = txtPrefferedDate.Text.Replace("'", "''");
                objProp.PrefferedTimeForSampling = drpTimegap.SelectedItem.Text.Replace("'", "''");
                objProp.UserRemark = txtRemark.Text.Trim();
                objProp.XmlAppInsert = dsApp.GetXml();
                objProp.PADRClr_Required = hdnPADRClrReq.Value;
                string Result = client.Update_PADR_ClarifiedApp(objProp);
                retVal = Result;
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
        Response.Redirect("../CHA/List_BoE_Clarification.aspx");
    }
    protected void Btn_GoBack_Click(object sender, EventArgs e)
    {
        //*****************Added By Jitendra as on 11.02.2016*****************//
        //Response.Redirect("List_BoE_Clarification.aspx");
        if (!string.IsNullOrEmpty(Convert.ToString(Session["PADR_Status"])))
        {
            if (Session["PADR_Status"].ToString() == "N/A" || Session["PADR_Status"].ToString() == "")
                Response.Redirect("List_Payment.aspx");
            else
                Response.Redirect("List_BoE_Clarification.aspx");

        }
        //**************************End***************************************//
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
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.UploadedBy = Session["LicenseNo"].ToString();
        myProp.DocId = docId;
        myProp.QType = "1";
        myProp.ConsignmentID = CID;
        myProp.IECODE = ViewState["ClarifyIECode"].ToString();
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
           
            Label lblErrBOEAttGA = (Label)itm.FindControl("lblErrBOEAttGA");
            lblErrBOEAttGA.Visible = false;
          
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
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string datetime1 = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext1 = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                string fileName1 = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM") + "/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime1 + ext1;
                FilePath = path1 + "\\" + fileName1;
                Session["Path1"] = FilePath.ToString();
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName1);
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
                        
                        clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                        //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                       

                        bind_Documents();
                    }
                }

                else
                {
                     string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                    string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                    string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                    FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                    string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                    string FilePath1 = path + FilePath;
                    fileName = FilePath + "/" + fileName;
                    if (!Directory.Exists(FilePath1))
                    {
                        Directory.CreateDirectory(FilePath1);
                    }
                   
                    myProp.QType = "5";
                    myProp.DocName = DocName.Value;
                    myProp.DocFile = fileName;
                    myProp.DocId = Convert.ToInt32(DocID.Value);
                    myProp.ConsignmentID = Session["CID_A"].ToString();
                     client1.Open();
                    int rtnVal = client1.UpdateDocforClarification(myProp);
                    client1.Close();
                    if (rtnVal == 1)
                    {
                        clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                         bind_Documents();
                    }
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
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

   protected void BtnGo_Click(object sender, EventArgs e)
    {
        Response.Redirect("HSCode_Approval.aspx");
    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MP_HSCode_Confirmation.Hide();
    }


    void Delete_ImpExmBulk()
    {
        /// <summary>
        /// Purpose                     : This function is used to Delete the document which is uploaded by the Applicant..
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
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

                //hyrlinkAttachImpExm.Visible = false;
                bind_Documents();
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
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myProp = new CompositeDataTypes();
        if (ViewState["IECODE"] != null)
        {
            myProp.IECODE = ViewState["IECODE"].ToString();
            myProp.DocId = "0";
            myProp.ConsignmentID = CID;

            try
            {
                client.Open();
                client.Delete_DocumentInClarificatin(myProp);
                client.Close();

                hyrlinkAttachBOE.Visible = false;
                //bind_Documents();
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
        /// Created on                  : Jan 2015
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

                //hyrlinkAttachEndUsageBond.Visible = false;
                bind_Documents();
               // inpFileEUB.Visible = true;
               // rfvinpFileEUB.Visible = true;
               // btnAttachEndUsageBond.Visible = true;
               // lnkbtnAttachEndUsageBond.Visible = false;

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


   
    protected void GVProductGA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
   
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink lnkDocview = (HyperLink)e.Row.FindControl("lnkPrdDocView");
            DropDownList drp_CFSGA = (DropDownList)e.Row.FindControl("drpCFSGA");
            HiddenField hdnCFS = (HiddenField)e.Row.FindControl("hdnCFS"); 
           // LinkButton lnkPrdEdit = (LinkButton)e.Row.FindControl("lnkPrdEdit");
            if (hdnFile != null && hdnFile.Value != "")
            {
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnFile.Value;
                lnkDocview.NavigateUrl = myDocURL;
            }
            else
            {
                lnkDocview.Text = "N/A";
            }
           
            HiddenField hdnItemCode = (HiddenField)e.Row.FindControl("hdnItemCode");
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
           
            e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
           

            //******Bind CFS BY Port Wise*************************************//
            DataTable dtC = (DataTable) Session["CFS"];
            DataTable dtCFS = new DataTable();
            DataRow[] foundrow = dtC.Select("PortID = '" + Session["Port"].ToString() + "'");

            DataColumn dcName = new DataColumn("CFSName");
            dtCFS.Columns.Add(dcName);

            DataColumn dcId = new DataColumn("CFSId");
            dtCFS.Columns.Add(dcId);

            for (int i = 0; i < foundrow.Length; i++)
            {
                dtCFS.Rows.Add(foundrow[i]["CFSName"].ToString(), foundrow[i]["CFSId"].ToString());
            }
            //*******Remove cfs locations***********************//
            for (int i = dtCFS.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtCFS.Rows[i];
                if (dtCFS.Rows[i]["CFSName"].ToString() == "ICD-TKD")
                    dtCFS.Rows[i].Delete();
                else if (dtCFS.Rows[i]["CFSName"].ToString() == "CFS-PPG")
                    dtCFS.Rows[i].Delete();
                else if (dtCFS.Rows[i]["CFSName"].ToString() == "IGI AIRPORT")
                    dtCFS.Rows[i].Delete();
            }
            //*********end**************************************//
            drp_CFSGA.DataSource = dtCFS;
            drp_CFSGA.DataTextField = "CFSName";
            drp_CFSGA.DataValueField = "CFSId";
            drp_CFSGA.DataBind();
            drp_CFSGA.Items.Insert(0, new ListItem("-Select-", "0"));

            if (!string.IsNullOrEmpty(Convert.ToString(hdnCFS.Value)))
            {
                string val = hdnCFS.Value;
                foreach (ListItem item in drp_CFSGA.Items)
                {
                    if (item.Text.Trim() == val.Trim())
                    {
                        item.Selected = true;
                        break;
                    }
                }
                //drp_CFSGA.Items.FindByText(val.Trim()).Selected = true;
                //drp_CFSGA.SelectedItem.Text = hdnCFS.Value;
               // drp_CFSGA.SelectedIndex = drp_CFSGA.Items.IndexOf(drp_CFSGA.Items.FindByText(val));// If you want to find text by TextField.
            }
            //***********************End****************************************//

        }
    }

  
    void GetAllCFS()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the CFS.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = client.GetUnits();
            client.Close();
            Session["CFS"] = ds.Tables[1];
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
    //******************Added  by Jitendra as on 01.02.2016*********************************/

      string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
   {
       /// <summary>
       /// Purpose                     : BIND User Details for sending mail and sms.
       /// Created by                  : jitendra  kumar
       /// Created on                  : feb 2016
       /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra as on 01.02.2016.
       /// Modification History        : Comments Added by Bhanu on feb 2016.
       /// Modification History        : Comments Added by jitendra on 08 feb 2016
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
           DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
           client.Close();
           string MailSubject = "NOC Application - FSSAI Food Import Clearance System";
           
           IMP_email = bind_IMPEmailID(Session["CID_A"].ToString());
           IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
           int j = mail.Mail(IMP_email, MailSubject, Msg);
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
           ER.Visible = true;
           lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
       /// <summary>
       /// Purpose                     : This Function is used to bind the importer's email for sending mail after submission of application.
       /// Created by                  : FICS Development Team
       /// Created on                  : Apr 2015
       /// Modification History        : Comments Added by jitendra on 10/06/2016
       /// </summary>
       CHAClient client = new CHAClient();
       CommonFunctions CF = new CommonFunctions();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       DataSet ds = new DataSet();
       string Emails = "";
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
                   if (Emails == "")
                       Emails = row["IMP_EMAIL"].ToString();
                   else if (Emails != "")
                   {
                       Emails += "," + row["IMP_EMAIL"].ToString();
                   }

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
   protected void btnAttachBulk_Click(object sender, EventArgs e)
   {

       CHAClient client = new CHAClient();
       CommonFunctions CF = new CommonFunctions();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       FileUploadValidation FUVal = new FileUploadValidation();
       try
       {

           Button btnAttach = (Button)sender;//Gets id of the button clicked
           GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.

           FileUpload inpFile = (FileUpload)itm.FindControl("inpFile");
           HiddenField hdnIECODE = (HiddenField)itm.FindControl("hdnIECODE");
           HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
           LinkButton lnkRemovePDF = (LinkButton)itm.FindControl("lnkRemovePDF");
           HiddenField hdnSr_Num = (HiddenField)itm.FindControl("hdnSr_Num");
           //**************Added By Jitendra as on 18.06.2015***************//
           Label lblMessageGA = (Label)itm.FindControl("lblMessageGA");
           lblMessageGA.Visible = false;
           Label lblBoE = (Label)itm.FindControl("lblBoE");
           //*******************************************************//
   

           //Finds the controls in the gridview row.
           int inpFileSzBOE = inpFile.PostedFile.ContentLength;
           if ((inpFile.FileName == ""))
           {
               return;
              
           }
           else if (inpFileSzBOE > 3145728)
           {
              return;

           }
 
           client.Open();
           string doc_ID = client.Get_DocumentID();
            client.Close();

          
           string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
           string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
           if (ext == ".PDF" || ext == ".pdf")
           {
               //string fileName = "LabDocs/" + "ANALYSIS_REP_" + hdnSID.Value.Trim().ToString() + "_" + datetime + ext;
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

               //by vaseem on 24-12-2013
               clsFileUpload.CHA_Doc_Save(inpFile, fileName);
               //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
               //End

               //************ADDED BY JITENDRA AS ON 18.06.2015************************************//

               CHAClient client1 = new CHAClient();

               string DocId = "0";
               string DocName = "Bill of Entry";
               string DocFile = fileName;
               string ConsignmentID = Session["CID_A"].ToString();
               string Ser_Num = hdnSr_Num.Value;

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
                       lblMessageGA.Visible = true;
                       lblMessageGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                   }

               }
               else
               {
                   client1.Open();
                   int rtnVal = client1.UpdateDocforClarificationInBulk(ConsignmentID, DocFile, DocId, DocName, null);
                   client1.Close();
                   if (rtnVal == 1)
                   {
                       //by vaseem on 24-12-2013
                       // clsFileUpload.CHA_Doc_Save(inpFileBOE, fileName);// Commented By Jitendra as on 09.09.2014
                       //inpFileBOE.PostedFile.SaveAs(path + "\\" + fileName);
                       //End

                   }

                   //by vaseem on 24-12-2013
                   string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                   //string myDocURL = "../writereaddata/" + fileName;
                   //End

                   hypDoc.Visible = true;
                   hypDoc.NavigateUrl = myDocURL;

                   inpFile.Visible = false;
                   btnAttach.Visible = false;
                   lnkRemovePDF.Visible = true;
                   GetAppForClarify();
               }
           }
           //ER.Visible = false;

           // }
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
   protected void lnkRemovePDFB_Click(object sender, EventArgs e)
   {
       //Remove BOE
       Delete_AttachBOEBulk();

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
               bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOE.Text, CID, txtIGMNo.Text.Trim(), Session["Port"].ToString(), txtBOEDate.Text);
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
   

   protected void lnkEditImporterBulk_Click(object sender, EventArgs e)
   {
      

       LinkButton lnkBtn = (LinkButton)sender;
       HiddenField hdnIECODE = (HiddenField)lnkBtn.FindControl("hdnIECODE");
       ViewState["IECODE"] = hdnIECODE.Value;
       BindImporterDetailsin_Bulk(CID, hdnIECODE.Value);
       tblAddBADetails.Visible = true;
       HiddenField hdnSr_Num = (HiddenField)lnkBtn.FindControl("hdnSr_Num");
       ViewState["hdnSr_Num"] = hdnSr_Num.Value;
       HiddenField hdnDocFile = (HiddenField)lnkBtn.FindControl("hdnDocFile");
       if (!string.IsNullOrEmpty(Convert.ToString(hdnDocFile.Value)))
       {
           string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;

           hyrlinkAttachBOE.NavigateUrl = myDocURL;
           hyrlinkAttachBOE.Visible = true;
           inpFileBOE.Visible = false;
           rfvinpFileBOE.Visible = false;
           btnAttachBOE.Visible = false;
           lnkbtnAttachBOE.Visible = true;
          
       }
       else
       {
           hyrlinkAttachBOE.Visible = false;
           inpFileBOE.Visible = true;
           rfvinpFileBOE.Visible = true;
           btnAttachBOE.Visible = true;
           lnkbtnAttachBOE.Visible = false;
           
       }
       if (Session["Port"].ToString() == "609")
       {
           // DataTable dtCFS = (DataTable)Session["CFS"];



           drpCFSLocation.Items.Remove(drpCFSLocation.Items.FindByValue("60908"));
           drpCFSLocation.Items.Remove(drpCFSLocation.Items.FindByValue("60909"));
           drpCFSLocation.Items.Remove(drpCFSLocation.Items.FindByValue("60913"));
       }
 

   }
   bool ValidateBulkImport()
   {
       /// <summary>
       /// Purpose                     : This function is used to validate the BoE date in Bulk Import application.
       /// Created by                  : FICS Development Team
       /// Created on                  : Jan 2015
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
      
       return flag;
   }
   void BindImporterDetailsin_Bulk(string ConsignmentID, string IECode)
   {
       /// <summary>
       /// Purpose                     : This Function is used to Bind Importer Details in Bulk application(s)
       /// Created by                  : FICS Development Team
       /// Created on                  : Jan 2015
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
           //*****************Added By Jitendra as on 03.06.2016*****************************//
           if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[2].Rows[0]["IsWithoutBOE"])))
           {
               if (ds.Tables[2].Rows[0]["IsWithoutBOE"].ToString() == "N")
               {
                   ListItem itemToRemove = drpCFSLocation.Items.FindByText("CFS Not Required");
                   if (itemToRemove != null)
                   {
                       drpCFSLocation.Items.Remove(itemToRemove);
                   }
               }
           }
           //*****************************End************************************************//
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
           txtNameThree.Text = client.BindImporterNameByIECODE(txtIECODE.Text);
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
   protected void lnk_lnkbtnAttachBOE_Click(object sender, EventArgs e)
   {
       //Remove BOE
       Delete_AttachBOEBulk();

   }
   protected void btnAttachBOE_Click(object sender, EventArgs e)
   {
       lblInpFileBOE.Visible = false;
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

               string DocId = "0";
               string DocName = "Bill of Entry";
               string DocFile = fileName;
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
                   client1 = new CHAClient();
                   client1.Open();
                   client1.insert_BOE_DocumentDetails("0", "Bill of Entry", fileName, LicenseNo.ToString(), txtBOE.Text.Trim(), Session["CID_A"].ToString(), txtIECODE.Text, "Y");

                   client1.Close();
                   //******************************************************//
                   hyrlinkAttachBOE.Visible = true;
                   hyrlinkAttachBOE.NavigateUrl = myDocURL;
                   //bind_Documents();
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
   protected void lnkCancel_Click(object sender, EventArgs e)
   {
       tblAddBADetails.Visible = false;
   }
   
   //************Added by Jitendra as on 11.02.2016****************************//
   protected void btncan_Click(object sender, EventArgs e)
   {
       if (!string.IsNullOrEmpty(Convert.ToString(Session["PADR_Status"])))
       {
           if (Session["PADR_Status"].ToString() == "N/A" || Session["PADR_Status"].ToString() == "")
               Response.Redirect("List_Payment.aspx");
           else
               Response.Redirect("List_BoE_Clarification.aspx");

       }
   }


}


    //****************************End*********************************************************/
 


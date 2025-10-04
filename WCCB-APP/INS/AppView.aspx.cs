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
using FSSAI_Officer;

public partial class CHA_Module_AppView : System.Web.UI.Page
{
    string ErrMsg = "";
    string MassageST;

    protected void Page_Load(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                 : To get all data based on Application ID.
        /// Created by              : FICS Development Team
        /// Created on              : Feb 2011
        /// Modification History    : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            if (Session["CID_A"] == null)
            {

            }
            else
            {
                string AppID = Session["CID_A"].ToString();

                CHAClient client = new CHAClient();
                FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
                CommonFunctions CF = new CommonFunctions();
                DataSet ds = new DataSet();
                try
                {
                    client.Open();

                    ds = client.BindCHAApplicationCycle(AppID);
                    client.Close();
                if (ds.Tables[1].Rows[0]["AppType"].ToString() == "B")
                    {
                        BindImporterVsBillEntry(ds.Tables[2]);
                        trAddedBillHeadBA.Visible = true;

                        trAddedBillHeadGA.Visible = false;

                    }
                    else if (ds.Tables[1].Rows[0]["AppType"].ToString() == "G")
                    {
                        BindProduct(ds.Tables[3]);
                        trAddedBillHeadBA.Visible = false;

                        trAddedBillHeadGA.Visible = true;

                    }

                    BindPaymentDetails(ds.Tables[4]);
                    BindInspectorDetails(ds.Tables[5]);
                    BindSampleData(ds.Tables[6]);
                    BindVisualInspection(ds.Tables[7]);
                    BindSampleSubmitToLab(ds.Tables[8]);
                    BindAcknowledgeByLab(ds.Tables[9]);
                    BindSampleResult(ds.Tables[10]);
                    BindNOCApp(ds.Tables[11]);
                    BindScrutinyByAO(ds.Tables[12]);
                    BindSamplingNotDone(ds.Tables[13]);
                    GetNOC();//***********Added By Jitendra as on 12.10.2015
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
                    MassageST = Ex.Message + " On " + Ex.StackTrace;
                    int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
                    LGN.Close();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
                }
                finally
                {
                    CF.WCFProxyHandlingContracts(ref client);
                    CF.WCFProxyHandlingContracts(ref LGN);
                    ds.Dispose();
                    ds = null;
                }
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



    void BindSamplingNotDone(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for which the sampling not done.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        if (dt.Rows.Count > 0)
        {
            tr_HSND.Visible = true;
            //tr_VSND.Visible = true;
            grdSamplingNotDone.DataSource = dt;
            grdSamplingNotDone.DataBind();
        }
        else
        {
            tr_HSND.Visible = false;
            //tr_VSND.Visible = false;
        }
    }

    private void BindScrutinyByAO(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for which Scrutiny has been done.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                Tr_Scrutiny.Visible = true;
                //Tr_ScrutinyVal.Visible = true;
                lblScrutiny.Visible = false;
                gvSampleUpdate.Visible = true;
                gvSampleUpdate.DataSource = dt;
                gvSampleUpdate.DataBind();
            }
            else
            {
                Tr_Scrutiny.Visible = false;
                //Tr_ScrutinyVal.Visible = false;
                lblScrutiny.Visible = true;
                gvSampleUpdate.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }




    private void BindNOCApp(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for which the Lab declare the results for the application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                Tr_Noc.Visible = true;
                //Tr_NocVal.Visible = true;
                lblNOC.Visible = false;
                GV_NOC.Visible = true;
                GV_NOC.DataSource = dt;
                GV_NOC.DataBind();
            }
            else
            {
                Tr_Noc.Visible = false;
                //Tr_NocVal.Visible = false;
                lblNOC.Visible = true;
                GV_NOC.Visible = false;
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

            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindSampleResult(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for which the sampleing has been done.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrLab.Visible = true;
                //TrLabVal.Visible = true;
                lblResult.Visible = false;
                GV_Result.Visible = true;
                GV_Result.DataSource = dt;
                GV_Result.DataBind();
            }
            else
            {
                TrLab.Visible = false;
                //TrLabVal.Visible = false;
                lblResult.Visible = true;
                GV_Result.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindAcknowledgeByLab(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for the Application Acknowledge By Lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrAcknowledge.Visible = true;
                lblSampleSubmitted.Visible = false;
                GV_SampleLaboratory.Visible = true;
                GV_SampleLaboratory.DataSource = dt;
                GV_SampleLaboratory.DataBind();
            }
            else
            {
                TrAcknowledge.Visible = false;
                lblSampleSubmitted.Visible = true;
                GV_SampleLaboratory.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }


    private void BindSampleSubmitToLab(DataTable dt)
    {

        /// <summary>
        /// Purpose                     : To Bind the Application for the sample submit to LAB.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrSampleSubmit.Visible = true;
                //TrSampleSubmitVal.Visible = true;
                lblSampleSubmittolab.Visible = false;
                GV_Sample.Visible = true;
                GV_Sample.DataSource = dt;
                GV_Sample.DataBind();
            }
            else
            {
                TrSampleSubmit.Visible = false;
                //TrSampleSubmitVal.Visible = false;
                lblSampleSubmittolab.Visible = true;
                GV_Sample.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }




    private void BindVisualInspection(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To Bind the Application for the sampling has been done.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrVisual.Visible = true;
                //TrVisualVal.Visible = true;
                lbl_ConsignmentID.Text = dt.Rows[0][0].ToString();
                lblSpecialCondition.Text = dt.Rows[0][1].ToString();
                lblSpecialConditionRemark.Text = dt.Rows[0][2].ToString();
                lblDamages.Text = dt.Rows[0][7].ToString();
                lblDamagesRemarks.Text = dt.Rows[0][6].ToString();
                lblLabeling.Text = dt.Rows[0][5].ToString();
                lblLabelingRemarks.Text = dt.Rows[0][8].ToString();
                lblPhysical.Text = dt.Rows[0][3].ToString();
                lblPhysicalRemark.Text = dt.Rows[0][4].ToString();

                lblPackType.Text = dt.Rows[0][9].ToString();
                lblPackCond.Text = dt.Rows[0][10].ToString();
                lblSampDate.Text = dt.Rows[0][11].ToString();
                lblSampTime.Text = dt.Rows[0][12].ToString();
                lblInspRemark.Text = dt.Rows[0][13].ToString();
            }
            else
            {
                TrVisual.Visible = false;
                //TrVisualVal.Visible = false;
                lbl_ConsignmentID.Text = "Not Available";
                lblSpecialCondition.Text = "Not Available";
                lblSpecialConditionRemark.Text = "Not Available";
                lblDamages.Text = "Not Available";
                lblDamagesRemarks.Text = "Not Available";
                lblLabeling.Text = "Not Available";
                lblLabelingRemarks.Text = "Not Available";
                lblPhysical.Text = "Not Available";
                lblPhysicalRemark.Text = "Not Available";
                lblPackType.Text = "Not Available";
                lblPackCond.Text = "Not Available";
                lblSampDate.Text = "Not Available";
                lblSampTime.Text = "Not Available";
                lblInspRemark.Text = "Not Available";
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindSampleData(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To get application with there sample.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrSample.Visible = true;
                //TrSampleVal.Visible = true;
                lblSampleData.Visible = false;
                GV_SampleData.Visible = true;
                GV_SampleData.DataSource = dt;
                GV_SampleData.DataBind();
            }
            else
            {
                TrSample.Visible = false;
                //TrSampleVal.Visible = false;
                lblSampleData.Visible = true;
                GV_SampleData.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindInspectorDetails(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To get inspection Officer details assign by AO for the perculler consignment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrInspector.Visible = true;
                //TrInspectorVal.Visible = true;
                lblInsOfficer.Text = dt.Rows[0][0].ToString();
                lblAppointed.Text = dt.Rows[0][1].ToString();
                lblAppointmentTime.Text = dt.Rows[0][2].ToString();
                lblAppointmentTimeTo.Text = dt.Rows[0][3].ToString();
            }
            else
            {
                TrInspector.Visible = false;
                //TrInspectorVal.Visible = false;
                lblInsOfficer.Text = "Not Assign";
                lblAppointed.Text = "Not Assign";
                lblAppointmentTime.Text = "Not Assign";
                lblAppointmentTimeTo.Text = "Not Assign";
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindPaymentDetails(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To get payment details for particular consignment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary> 

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrPayment.Visible = true;
                //TrPaymentVal.Visible = true;
                lblPaymentNot.Visible = false;
                GV_Payment.Visible = true;
                GV_Payment.DataSource = dt;
                GV_Payment.DataBind();
            }
            else
            {
                TrPayment.Visible = false;
                //TrPaymentVal.Visible = false;
                lblPaymentNot.Visible = true;
                GV_Payment.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }




    private void BindProduct(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To get all the product.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary> 

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                trAddedBillHeadGA.Visible = true;
                //trAddedBillValueGA.Visible = true;
                lblProductNot.Visible = false;
                gvProductsGA.Visible = true;
                gvProductsGA.DataSource = dt;
                gvProductsGA.DataBind();
            }
            else
            {
                trAddedBillHeadGA.Visible = false;
                //trAddedBillValueGA.Visible = false;
                lblProductNot.Visible = true;
                gvProductsGA.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }



    private void BindImporterVsBillEntry(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : To get all data related bill of entry and importer.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
        /// </summary>

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                trAddedBillHeadBA.Visible = true;
                //trAddedBillValueBA.Visible = true;
                lblNotAvail.Visible = false;
                gvProductsBA.Visible = true;
                gvProductsBA.DataSource = dt;
                gvProductsBA.DataBind();
            }
            else
            {
                trAddedBillHeadBA.Visible = false;
                //trAddedBillValueBA.Visible = false;
                lblNotAvail.Visible = true;
                gvProductsBA.Visible = false;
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
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C703')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    #region ==========Added By Jitendra as on 12.10.2015========================//
    void GetNOC()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) which NOC have been generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetNOCDetails(CID);
            client.Close();
            if (ds.Tables[2].Rows.Count > 0)
                tdPNOC.Visible = true;
            else
                tdPNOC.Visible = false;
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
}

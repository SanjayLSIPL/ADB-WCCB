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

public partial class CHA_Module_AppView : System.Web.UI.Page
{
    string ErrMsg = "";
    string MassageST;


    /// <summary>
    /// Purpose                 : To get all data based on Application ID.
    /// Created by              : FICS Development Team
    /// Created on              : Feb 2011
    /// Modification History    : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
            {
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

                            if (Session["USERTYPE"].ToString() == "CHA")
                            {
                                TrCHA.Visible = true;
                                TrImp.Visible = false;
                            }
                            else if (Session["USERTYPE"].ToString() == "IMP")
                            {
                                TrCHA.Visible = false;
                                TrImp.Visible = true;
                            }

                  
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
                            BindImporterVsBillEntry(ds.Tables[2]);
                            BindProduct(ds.Tables[3]);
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

                        }
                        catch (Exception Ex)
                        {
                            string PageName = System.IO.Path.GetFileName(Request.Path);
                            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                            string ssn = Session["USERTYPE"].ToString();
                            LGN.Open();
                            MassageST = Ex.Message + " On " + Ex.StackTrace;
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
            else
            {
              Response.Redirect("~/error.htm");
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
       

    }

    /// <summary>
    /// Purpose                     : To Bind the Application for which the sampling not done.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    void BindSamplingNotDone(DataTable dt)
    {

    }

    /// <summary>
    /// Purpose                     : To Bind the Application for which Scrutiny has been done.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindScrutinyByAO(DataTable dt)
    {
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
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }


    /// <summary>
    /// Purpose                     : To Bind the Application for which the Lab declare the results for the application.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindNOCApp(DataTable dt)
    {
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
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To Bind the Application for which the sampleing has been done.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindSampleResult(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
        
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To Bind the Application for the Application Acknowledge By Lab.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindAcknowledgeByLab(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
            }
            else
            {
                
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To Bind the Application for the sample submit to LAB.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindSampleSubmitToLab(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
            }
            else
            {
                
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }


    /// <summary>
    /// Purpose                     : To Bind the Application for the sampling has been done.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    /// 
    private void BindVisualInspection(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
               
            }
            else
            {
              
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To get application with there sample.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindSampleData(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To get inspection Officer details assign by AO for the perculler consignment.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindInspectorDetails(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To get payment details for particular consignment.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary> 

    private void BindPaymentDetails(DataTable dt)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                TrPayment.Visible = true;
                lblPaymentNot.Visible = false;
                GV_Payment.Visible = true;
                GV_Payment.DataSource = dt;
                GV_Payment.DataBind();
            }
            else
            {
                TrPayment.Visible = false;
               lblPaymentNot.Visible = true;
                GV_Payment.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To get all the product.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>  


    private void BindProduct(DataTable dt)
    {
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
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose                     : To get all data related bill of entry and importer.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object and Comments Added By Saurabh on 27-08-2012.
    /// </summary>

    private void BindImporterVsBillEntry(DataTable dt)
    {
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
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
}

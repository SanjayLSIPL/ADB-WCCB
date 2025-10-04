using System;
using System.Data;
using System.Web.UI.WebControls;
using Laboratory;
using FSSAI_ImportLogin;
using System.IO;
using System.Configuration;
using System.Globalization;

public partial class Labs_AnalysisReport : System.Web.UI.Page
{
    string LabID;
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
        if (!IsPostBack)
        {
            BindAllTested();
        }
    }

    void BindAllTested()
    {
        /// <summary>
        /// Purpose                     : To bind the List and Summary of Tested Sample(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        LabID = Session["LabID"].ToString();
        try
        {
            Client.Open();
            //ds = Client.BindAllTested(LabID);
            ds = Client.GetGeneratedAnalysisRpt(LabID);
            Client.Close();
            grd_Summary.DataSource = ds;
            grd_Summary.DataBind();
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
         
        }

    }
    protected void grd_Summary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_RowDataBound event of the grd_Summary to bind the row with some spacific condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        FileUpload inpFile = (FileUpload)e.Row.FindControl("inpFile");
        HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
        HiddenField hdnSID = (HiddenField)e.Row.FindControl("hdnSID");
        Button btnAttach = (Button)e.Row.FindControl("btnAttach");

        HiddenField hdnNocProcess = (HiddenField)e.Row.FindControl("hdnNocProcess");
        LinkButton lnkRemovePDF = (LinkButton)e.Row.FindControl("lnkRemovePDF");
        HiddenField hdnRptID = (HiddenField)e.Row.FindControl("hdnRptID");
     try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_Report = (Label)e.Row.FindControl("lbl_Report");
                LinkButton ReportHTMT = (LinkButton)e.Row.FindControl("ReportHTMT");
                HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
               if (hdnDoc.Value != "")
                {
                    hypDoc.Visible = true;
                    inpFile.Visible = false;
                    btnAttach.Visible = false;

                    if (File.Exists(Server.MapPath(hdnDoc.Value)))
                    {

                        hypDoc.NavigateUrl = hdnDoc.Value;

                    }
                    else
                    {
                      
                        hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
               
                }
                else
                {
                    hypDoc.Visible = false;
                    inpFile.Visible = true;
                    btnAttach.Visible = true;
                }

                if (hdnNocProcess.Value != "")
                {
                    lnkRemovePDF.Visible = false;
                }
                else if (hdnRptID.Value != "")
                {
                    lnkRemovePDF.Visible = false;
                }
                else
                {
                    lnkRemovePDF.Visible = false;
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


    protected void ReportHTMT_Click(object sender, EventArgs e)
    {
        LinkButton ReportHTMT = (LinkButton)sender;
        HiddenField hdnSID = (HiddenField)ReportHTMT.FindControl("hdnSID");
        HiddenField hdn_resultdeclared = (HiddenField)ReportHTMT.FindControl("hdn_resultdeclared");
        Session["SID"] = hdnSID.Value;
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        DateTime dtt = Convert.ToDateTime(hdn_resultdeclared.Value, format);
        DateTime dtt1 = Convert.ToDateTime("06/2/2015", format);
        if (dtt >= dtt1)
        {
            Response.Redirect("LabTestedReportBformat.aspx", false);
        }
        else
        {
            Response.Redirect("LabTestedReport.aspx", false);
        }
    }


    protected void btnAttach_Click(object sender, EventArgs e)
    {
        LaboratoryClient client = new LaboratoryClient();

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.

            FileUpload inpFile = (FileUpload)itm.FindControl("inpFile");
            HiddenField hdnSID = (HiddenField)itm.FindControl("hdnSID");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            LinkButton lnkRemovePDF = (LinkButton)itm.FindControl("lnkRemovePDF");
            int fileSize = inpFile.PostedFile.ContentLength;
            if (fileSize > 3145728)
            {
            
                return;

            }
            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
            if (ext == ".PDF" || ext == ".pdf")
            {
                //**************By jitendra as  on 19-01-2015************************//
               string fileName = "ANALYSIS_REP_" + hdnSID.Value.Trim().ToString() + "_" + datetime + ext;
                string FilePath = "LabDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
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

                client.Open();
                int Insert = client.Insert_SignedPDF(fileName, hdnSID.Value, Session["LabID"].ToString());
                client.Close();

                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                //End

                hypDoc.Visible = true;
                hypDoc.NavigateUrl = myDocURL;

                inpFile.Visible = false;
                btnAttach.Visible = false;
                lnkRemovePDF.Visible = true;
                BindAllTested();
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

    
    protected void grd_Summary_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_PageIndexChanging used to cange the Page Index.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        grd_Summary.PageIndex = e.NewPageIndex;
        BindAllTested();
    }


    protected void lnkRemovePDF_Click(object sender, EventArgs e)
    {
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkRemovePDF = (LinkButton)sender; //Gets id of the button clicked
            GridViewRow itm = (GridViewRow)lnkRemovePDF.NamingContainer;//get the gridview row of the button.
            FileUpload inpFile = (FileUpload)itm.FindControl("inpFile");
            HiddenField hdnSID = (HiddenField)itm.FindControl("hdnSID");
            Button btnAttach = (Button)itm.FindControl("btnAttach");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            HiddenField hdnRptID = (HiddenField)itm.FindControl("hdnRptID");

            client.Open();
            client.Delele_SignedPDF(hdnSID.Value, Session["LabID"].ToString());
            client.Close();

            inpFile.Visible = true;
            btnAttach.Visible = true;
            lnkRemovePDF.Visible = false;
            hypDoc.Visible = false;
            BindAllTested();
    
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
}

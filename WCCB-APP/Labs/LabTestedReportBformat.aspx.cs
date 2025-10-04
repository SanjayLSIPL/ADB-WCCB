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
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using Laboratory;


public partial class Labs_LabTestedReportBformat : System.Web.UI.Page
{
    Document myDocument;
    PdfWriter pw;
    string result = string.Empty;
    string pageContent = string.Empty;
    static string strimglogopath;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Session["BoolHeader"] = "Y";
            Session["SampleID"] = Session["SID"].ToString();
            BindAllDetails(true);
            GetParameters(Session["SampleID"].ToString());
            Bind_NewBformat();
        }
        tblDatePage.Visible = false;
        tblDatePage1.Visible = false;
        formhead.Visible = false;
    }

    void BindAllDetails(bool boolHeader)
    {

        /// <summary>
        /// Purpose                     : This Function is used to bind the tested sample (s) detail which is uploaded by Lab. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            if (SampleID.Substring(0, 2) == "RT")
            { ds = client.BindAllReTest_Details(SampleID); }
            else
            { ds = client.BindAllDetails(SampleID); }
           
            Session["Result"] = ds.Tables[2].Rows[0]["TestResult"].ToString();
            result = ds.Tables[2].Rows[0]["TestResult"].ToString();
            client.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //Added by vaseem Ahamad on 6-11-2013
                    if (boolHeader)
                    {
                        lblLabName1.Text = ds.Tables[0].Rows[0]["LabName"].ToString();
                        lblAddress.Text = ds.Tables[0].Rows[0]["LabAddress"].ToString();
                        lblPhone.Text = ds.Tables[0].Rows[0]["LabTel"].ToString();
                        lblFax.Text = ds.Tables[0].Rows[0]["LabFax"].ToString();
                }
                    else
                    {
                        //tblLabDetail.Visible = false;
                        trlabdetail.Visible = false;
                    }
                    Session["LabName"] = ds.Tables[0].Rows[0]["LabName"].ToString();
                    Session["LabAdd"] = ds.Tables[0].Rows[0]["LabAddress"].ToString();
                    Session["LabPhone"] = ds.Tables[0].Rows[0]["LabTel"].ToString() + ds.Tables[0].Rows[0]["LabFax"].ToString();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {

                lblLotBatchNo.Text = Convert.ToString(ds.Tables[1].Rows[0]["LotBatchNo"]);
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[1].Rows[0]["DOManufacturing"].ToString())))
                lblDateOfManufacture.Text= ds.Tables[1].Rows[0]["DOManufacturing"].ToString();
               

                lblLabCodeNo.Text = Convert.ToString(ds.Tables[1].Rows[0]["LabCodeNo"]);
                lblLablingDetaSuffint.Text = Convert.ToString(ds.Tables[1].Rows[0]["LabelDetailSufficient"]);

                lblvolandweight.Text = Convert.ToString(ds.Tables[1].Rows[0]["VolAndWeight"]); 
               

                lblReportDate.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd/MM/yyyy"):"") ;
                lblReportDate1.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd/MM/yyyy") : "");
                
                
                lblAnalysisStartDate.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd/MM/yyyy"):"");
                
                lblListofInGrad.Text = ds.Tables[1].Rows[0]["ListOfIngredients"].ToString();
                lblNutritionInfo.Text = ds.Tables[1].Rows[0]["NutritionalInfo"].ToString();
                lblVegOrNonVeg.Text = ds.Tables[1].Rows[0]["RemarksOfVegAndNonVeg"].ToString();
                lblFoodAdditive.Text = ds.Tables[1].Rows[0]["RemarksOfFoodAdditives"].ToString();
                lblPhsyAppofSample.Text = Convert.ToString(ds.Tables[1].Rows[0]["PhysicalAppearance"]); 
                lblBestBeforeDate.Text = ds.Tables[1].Rows[0]["BestBeforeUsgDate"].ToString();
                ViewState["LabelDetailSufficient"] = ds.Tables[1].Rows[0]["LabelDetailSufficient"].ToString();
                lblUnit.Text= ds.Tables[1].Rows[0]["Unit"].ToString();
                lbl_regulationno.Text = ds.Tables[1].Rows[0]["RegulationNo"].ToString();
                lblFailRmks.Text = ds.Tables[1].Rows[0]["Remarks_If_Failed"].ToString();
                //end 
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                lbltestcerno.Text = Convert.ToString(ds.Tables[2].Rows[0]["SampleID"]);
                 lbltestcerno1.Text = Convert.ToString(ds.Tables[2].Rows[0]["SampleID"]);
                 ViewState["lblSampleID"] = ds.Tables[2].Rows[0]["SampleID"].ToString();
                lblSamleRecdOn.Text = (!string.IsNullOrEmpty(ds.Tables[2].Rows[0]["SampleReceiptDate"].ToString()) ? Convert.ToDateTime(ds.Tables[2].Rows[0]["SampleReceiptDate"].ToString()).ToString("dd-MM-yyyy") : "") ;
               if (Convert.ToString(ds.Tables[2].Rows[0]["Payment"]) != "PAID")
                    lblFeeRevievd.Text = "No";
                lblTypeOfPackaging.Text = Convert.ToString(ds.Tables[2].Rows[0]["TypeofPacking"]);
                lblConditionOfPackage.Text = Convert.ToString(ds.Tables[2].Rows[0]["PackingCondition"]);
                if (ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString() != "Not Fit For Analysis")
                {
                    lblAnalysisCompDate.Text = (!string.IsNullOrEmpty(ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString()) ? Convert.ToDateTime(ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString()).ToString("dd-MM-yyyy") : "");
                }
                else
                { lblAnalysisCompDate.Text = ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString(); }
                //End

                Session["HSCODE"] = ds.Tables[2].Rows[0]["HSCODE"].ToString();
                lbl_Result.Text = ds.Tables[2].Rows[0]["TestResult"].ToString();
                // added by jitendra as 0n 26.05.2014
                lblCountryofOrigin.Text = ds.Tables[2].Rows[0]["Country_Name"].ToString();
                lbl_Itemdescription4.Text = ds.Tables[2].Rows[0]["Description"].ToString();
                lblDate.Text = DateTime.Now.ToString("MMMM yyyy");
                lblDay.Text = DateTime.Now.ToString("%d");
               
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
    void BindChemTestedDetails()
    {
        /// <summary>
        /// Purpose : This Function is used to bind the chemical tested parameters .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            string HS = Session["HSCODE"].ToString();
            DataSet ds = client.BindChemTestedDetails(SampleID, HS);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData"] = ds.Tables[0];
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

    protected void Bind_NewBformat()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the sample details for lab B format.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            if (SampleID.Substring(0, 2) == "RT")
            { ds = client.Bind_ReTestBformat(SampleID); }
            else
            {
                ds = client.Bind_Bformat(SampleID);
            }
           
            if (ds.Tables[0].Rows.Count > 0)
            {
                //s
                lbl_AOname.Text = ds.Tables[0].Rows[0]["AO_name"].ToString();
              
                lbl_AddressAO.Text = ds.Tables[0].Rows[0]["AO_Details"].ToString().Replace("<br/><br/>","<br/>");//.ToLower();
                bool doesContainS = ds.Tables[0].Rows[0]["AO_Details"].ToString().ToLowerInvariant().IndexOf("\r\n") != -1;
                if (doesContainS==true)
                    lbl_AddressAO.Text = lbl_AddressAO.Text.ToString().Replace("\r\n    \t", "<br/>");
                lbl_Labassistance.Text = ds.Tables[0].Rows[0]["Food_Analyst"].ToString();
                lbl_Labassistance.Font.Underline= true;
                lbl_foodanalysist.Text = ds.Tables[0].Rows[0]["Food_Analyst"].ToString();
                lbl_foodanalysist.Font.Underline = true;
                lbl_labname.Text = ds.Tables[0].Rows[0]["LabName"].ToString();
                lbl_labname.Font.Underline = true;
                lbl_labname1.Text = "For " + ds.Tables[0].Rows[0]["LabName"].ToString();
                lbl_labname3.Text = "For " + ds.Tables[0].Rows[0]["LabName"].ToString();
                lbl_labname4.Text = "For " + ds.Tables[0].Rows[0]["LabName"].ToString();
                //
                lbl_analysistdesignation.Text = ds.Tables[0].Rows[0]["Analyst_Designation"].ToString();
                lbl_analysistdesignation1.Text = ds.Tables[0].Rows[0]["Analyst_Designation"].ToString();
                lbl_receivedfrom.Text = ds.Tables[0].Rows[0]["CFSLocation"].ToString();
                lbl_receivedfrom.Font.Underline = true;
                lbl_itemDescription.Text = ds.Tables[0].Rows[0]["product"].ToString();
                lbl_itemDescription.Font.Underline = true;
                lbl_Itemdescription2.Text = ds.Tables[0].Rows[0]["product"].ToString();
                lbl_Itemdescription2.Font.Underline = true;
                lbl_Itemdescription3.Text = ds.Tables[0].Rows[0]["product"].ToString();
                lbl_Itemdescription3.Font.Underline = true;
                lbl_SerialNumber.Text = ds.Tables[0].Rows[0]["SampleID"].ToString();
                lbl_SerialNumber.Font.Underline = true;
                lbl_SerialNumber2.Text ="("+ ds.Tables[0].Rows[0]["SampleID"].ToString()+")";
                lbl_port.Text = ds.Tables[0].Rows[0]["port_name"].ToString();
                lbl_port.Font.Underline = true;
                lbl_fromdate.Text = ds.Tables[0].Rows[0]["SampleReceiptDate"].ToString();
                lbl_fromdate.Font.Underline = true;
                lbl_packing.Text = ds.Tables[0].Rows[0]["TypeofPacking"].ToString();
                lbl_packing.Font.Underline = true;
              //  lbl_regulationno.Text = ds.Tables[0].Rows[0]["RegulationNo"].ToString();
                lbl_packing.Font.Underline = true;
                lbl_dates.Text = ds.Tables[0].Rows[0]["AnalysisStartDate"].ToString() + " to " + ds.Tables[0].Rows[0]["AnalysisEndDate"].ToString();
                lbl_dates.Font.Underline = true;
                lbl_unremarks.Text = ", " + ds.Tables[0].Rows[0]["Remarks_If_Failed"].ToString();
                ViewState["Remarks_If_Failed"] = ds.Tables[0].Rows[0]["Remarks_If_Failed"].ToString();
                if(Session["Result"].ToString() == "Pass")
                {
                    lbl_conforms.Text ="conforms";
                      lbl_notFit.Visible = false;
                      paraReason.Visible = false;
                      parahide.Visible = true;

                }
                else
                {
                       lbl_conforms.Text ="do not conforms";
                        lbl_notFit.Visible = false;
                        paraReason.Visible = false;
                        parahide.Visible = true;
                }
              
                if (ViewState["LabelDetailSufficient"].ToString() == "Y")
                {
                    lblLabel.Text = string.Empty;

                    trIngredient.Visible = true;
                    trNutriInfo.Visible = true;
                    trVegorNonVeg.Visible = true;
                    trFoodAdd.Visible = true;
                    trVolWt.Visible = true;
                    trBatchNo.Visible = true;
                    trPacking.Visible = true;
                    trBestBefore.Visible = true;
                    trCorigin.Visible = true;
                   
                  
                }
                else
                {
                    lblLabel.Text = "NIL";
                    trIngredient.Visible = false;
                    trNutriInfo.Visible = false;
                    trVegorNonVeg.Visible = false;
                    trFoodAdd.Visible = false;
                    trVolWt.Visible = false;
                    trBatchNo.Visible = false;
                    trPacking.Visible = false;
                    trBestBefore.Visible = false;
                    trCorigin.Visible = false;
                }
         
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
    void BindBioTestedDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind tested biological parameters.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            string HS = Session["HSCODE"].ToString();
            DataSet ds = client.BindBioTestedDetails(SampleID, HS);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["MyData1"] = ds.Tables[0];
        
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
  
    protected void lnkBtnExport_Click(object sender, EventArgs e)
    {
        
        GeneratePdfRptOld();
        Response.ContentType = "application/pdf";
        Response.AppendHeader("content-disposition", "attachment; filename=" + ViewState["lblSampleID"].ToString() + ".pdf");
        Response.End();
    }
    private void GeneratePdfRptOld()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind sample details for bind the PDF.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
         FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
     
        DataSet ds = new DataSet();
        string str = "N";
        client.Open();
        string SampleID = Session["SampleID"].ToString();
        if (SampleID.Substring(0, 2) == "RT")
        { ds = client.Bind_RetestBformatPDF(SampleID); }
        else
        {
            ds = client.Bind_BformatPDF(SampleID);
        }
        client.Close();

             string FilePhyPath = Server.MapPath("PDF/" + ViewState["lblSampleID"].ToString() + ".pdf");
        if (File.Exists(FilePhyPath))
            File.Delete(FilePhyPath);
        myDocument = new Document(PageSize.A4);
        myDocument.SetMargins(36, 36, 100, 36); 
        string fileName = ViewState["lblSampleID"].ToString();
        string filePath = Server.MapPath("PDF") + "/" + fileName + ".pdf";

       ViewState["RegulationNo"]=ds.Tables[0].Rows[0]["RegulationNo"].ToString();//************Added By Jitendra as on 29.10.2015

        float f = 0.5F;

        _events1 e = new _events1();
        //pw = PdfWriter.GetInstance(myDocument, new FileStream(filePath, FileMode.CreateNew));
        pw = PdfWriter.GetInstance(myDocument, Page.Response.OutputStream);
        pw.PageEvent = e;
       
        myDocument.Open();
        //Test Jit
        #region table for logo and address
        iTextSharp.text.Table tbl1 = new iTextSharp.text.Table(1,1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] {100};
        Cell c1 = new Cell(new Phrase());
        tbl1.SetWidths(widths);
        if (Session["BoolHeader"] == "Y")
        {
            Phrase phrasNL = new Phrase(Environment.NewLine);
            Phrase phrasAddress = new Phrase("FORM B \n Report of Food Analyst/Authorised Signatory of recognized laboratory \n Report No :" + lbltestcerno.Text + "\n\n\n", FontFactory.GetFont("Trebuchet MS", 6, Font.BOLD));
            Phrase phrasMain = new Phrase(" ", FontFactory.GetFont("Trebuchet MS", 12, Font.BOLD));
       
            c1 = new Cell(phrasMain);
            c1 = new Cell(phrasAddress);
            c1.HorizontalAlignment = Element.ALIGN_CENTER;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.Width = "500";
            c1.BorderWidth = 0;         
            tbl1.AddCell(c1);          
        }


        myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(4);
        int[] widths1 = new int[] {5, 50, 16, 10 };//{10,33,6,40,6,10};

        tbl1.SetWidths(widths1);
        tbl1.BorderWidth = f;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("Date :", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "5%";       
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "20%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Page :", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "5%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("1 of 2", FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthLeft = 0;
        c1.Width = "20%";
        tbl1.AddCell(c1);
       // myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths112 = new int[] {100};//{10,33,6,40,6,10};

        tbl1.SetWidths(widths112);
        tbl1.BorderWidth = f;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthRight = 0;
        tbl1.AddCell(c1);
       // myDocument.Add(tbl1);

       
        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth =0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;        
        c1 = new Cell(new Phrase());//
        bool doesContainS = ds.Tables[0].Rows[0]["AO_Details"].ToString().ToLowerInvariant().IndexOf("\r\n") != -1;
        if (doesContainS == false)
           // lbl_AddressAO.Text = lbl_AddressAO.Text.ToString().Replace("\r\n<br/> ", "<br/>   ");
       c1 = new Cell(new Phrase("To, \n\n" + ds.Tables[0].Rows[0]["AO_NAME"].ToString() + "\n" + ds.Tables[0].Rows[0]["AO_Designation"].ToString() + "\n" + ds.Tables[0].Rows[0]["AO_Details"].ToString().Trim().Replace("<br/>   ", "\n"), FontFactory.GetFont("Trebuchet MS", 7)));
        else
            c1 = new Cell(new Phrase("To, \n\n" + ds.Tables[0].Rows[0]["AO_NAME"].ToString() + "\n" + ds.Tables[0].Rows[0]["AO_Designation"].ToString() + "\n" + lbl_AddressAO.Text.Trim().Replace("<br/>", "\n"), FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthRight = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);

        //======================================//
        tbl1 = new iTextSharp.text.Table(1);
        int[] widths124 = new int[] {100};
        tbl1.SetWidths(widths124);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
   
        c1 = new Cell(new Phrase());//
        c1.Add(new Phrase("       "+"I ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["Food_Analyst"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" ("+ds.Tables[0].Rows[0]["Analyst_Designation"].ToString()+") duly appointed under", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(" the provisional of food safety and standards Act, 2006 (34 of 2006); for ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["LabName"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        //c1.Add(new Phrase(" , ", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" (" + ds.Tables[0].Rows[0]["LabCodeNo"].ToString()+")", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" Certified that , (name of the local area/name of the port) received from ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["CFSLocation"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" a sample of ", FontFactory.GetFont("Trebuchet MS ", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" bearing Code Number and Serial Number ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["SampleID"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" of Designated Officer/Authorised Officer of ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["port_name"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" area on ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["SampleReceiptDate"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" (date of receipt of sample) for analysis.", FontFactory.GetFont("Trebuchet MS", 7)));
     


        c1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        c1.VerticalAlignment = Element.ALIGN_JUSTIFIED;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths125 = new int[] { 100 };
        tbl1.SetWidths(widths125);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1.Add(new Phrase("The condition of seals on the container and the outer covering of receipt was as follows :", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase("\nSample was enclosed in ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["TypeofPacking"].ToString()+".", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths126 = new int[] { 100 };
        tbl1.SetWidths(widths126);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1.Add(new Phrase(" I found that the sample to be ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.Add(new Phrase(" (category of the sample) falling under Regulation No. ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.Add(new Phrase(ds.Tables[0].Rows[0]["RegulationNo"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
          c1.Add(new Phrase(" of food safety and standards (food product & food additives) Regulations, 2011. ", FontFactory.GetFont("Trebuchet MS", 7)));

        c1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        c1.VerticalAlignment = Element.ALIGN_JUSTIFIED;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

       // if (Session["Result"].ToString() == "Pass")
       // {
            tbl1 = new iTextSharp.text.Table(1);
            int[] widths127 = new int[] {100 };
            tbl1.SetWidths(widths127);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 1;
            tbl1.Spacing = 1;
            tbl1.WidthPercentage = 100;
            c1 = new Cell(new Phrase());//
            c1.Add(new Phrase("The sample ", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.Add(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
            c1.Add(new Phrase("  was in a condition fit for analysis and has been analysed on ", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.Add(new Phrase(ds.Tables[0].Rows[0]["AnalysisStartDate"].ToString() + " to " + ds.Tables[0].Rows[0]["AnalysisEndDate"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
            c1.Add(new Phrase(" and the results of its analysis is given below : ", FontFactory.GetFont("Trebuchet MS", 7)));

            //c1 = new Cell(new Phrase("The sample " +ds.Tables[0].Rows[0]["product"].ToString() + " was in a condition fit for analysis and has been analysed on " + ds.Tables[0].Rows[0]["AnalysisStartDate"].ToString() + " to " + ds.Tables[0].Rows[0]["AnalysisEndDate"].ToString() + " give date of starting and completion of analysis) and the results of" +
            //" its analysis is given below :", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            c1.VerticalAlignment = Element.ALIGN_JUSTIFIED;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
           myDocument.Add(tbl1);
    


        //========================================//


        tbl1 = new iTextSharp.text.Table(4);
        int[] widths123 = new int[] {5,11,27,60};
        tbl1.SetWidths(widths123);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(" ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase());//
            c1 = new Cell(new Phrase("Certified that I ", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_RIGHT;
            c1.VerticalAlignment = Element.ALIGN_RIGHT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["Food_Analyst"].ToString(), FontFactory.GetFont("Trebuchet MS", 7,Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(" (name of the Food Analyst/Authorised Signatory of recognized laboratory) duly appointed under", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
       // myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        int[] widths22 = new int[] { 50, 65 };
        tbl1.SetWidths(widths22);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(" the provisional of food safety and standards Act, 2006 (34 of 2006) for", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["LabName"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);


        tbl1 = new iTextSharp.text.Table(3);
        int[] widths3 = new int[] {35,60,8 };
        tbl1.SetWidths(widths3);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
       
        c1 = new Cell(new Phrase("(name of the local area/name of the port) received from ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["CFSLocation"].ToString(), FontFactory.GetFont("Trebuchet MS", 7,Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase("a sample of", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
       


        tbl1 = new iTextSharp.text.Table(3);
        int[] widths4 = new int[] { 54, 23,15 };
        tbl1.SetWidths(widths4);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase("bearing Code Number and Serial Number.", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["SampleID"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);

      


        tbl1 = new iTextSharp.text.Table(5);
        int[] widths5 = new int[] { 33, 38, 7, 10, 30 };
        tbl1.SetWidths(widths5);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase("of Designated Officer/Authorised Officer of ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["port_name"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("area on", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["SampleReceiptDate"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase("(date of receipt of sample) for analysis.", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
       

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths6 = new int[] { 100};
        tbl1.SetWidths(widths6);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase("The condition of seals on the container and the outer covering of receipt was as fallows :", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);

       

        tbl1 = new iTextSharp.text.Table(2);
        int[] widths7 = new int[] {5,27};
        tbl1.SetWidths(widths7);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase("Sample was enclosed in ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["TypeofPacking"].ToString(), FontFactory.GetFont("Trebuchet MS", 7,Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        //** myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(3);
        int[] widths8 = new int[] {15, 40,28 };
        tbl1.SetWidths(widths8);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase("I found that the sample to be", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 6, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(" (category of the sample) falling under Regulation No.", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        //** myDocument.Add(tbl1);

        
        tbl1 = new iTextSharp.text.Table(3);
        int[] widths9 = new int[] { 8,55,38 };
        tbl1.SetWidths(widths9);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["RegulationNo"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase("of food safety and standards(food product & food additives)Regulations, 2011.The sample", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["product"].ToString(), FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = f;
        tbl1.AddCell(c1);
        //** myDocument.Add(tbl1);

        if (Session["Result"].ToString() == "Pass")
        {
            tbl1 = new iTextSharp.text.Table(3);
            int[] widths10 = new int[] { 35, 20, 40 };
            tbl1.SetWidths(widths10);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 1;
            tbl1.Spacing = 1;
            tbl1.WidthPercentage = 100;
            c1 = new Cell(new Phrase());//
            c1 = new Cell(new Phrase("was in a condition fit for analysis and has been analysed on", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
            c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["AnalysisStartDate"].ToString() + " to " + ds.Tables[0].Rows[0]["AnalysisEndDate"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = f;
            tbl1.AddCell(c1);
            c1 = new Cell(new Phrase("(give date of starting and completion of analysis) and the results of", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
            //**myDocument.Add(tbl1);

            tbl1 = new iTextSharp.text.Table(1);
            int[] widths11 = new int[] { 100 };
            tbl1.SetWidths(widths11);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 1;
            tbl1.Spacing = 1;
            tbl1.WidthPercentage = 100;
            c1 = new Cell(new Phrase());//
            c1 = new Cell(new Phrase("its analysis is given below :", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
            //**  myDocument.Add(tbl1);
          
        }
        else
        {
            tbl1 = new iTextSharp.text.Table(1);
            int[] widths23 = new int[] { 100 };
            tbl1.SetWidths(widths23);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 1;
            tbl1.Spacing = 1;
            tbl1.WidthPercentage = 100;
            c1 = new Cell(new Phrase());//
            c1 = new Cell(new Phrase("was not in condition fit for analysis for given below:", FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
            //** myDocument.Add(tbl1);
            tbl1 = new iTextSharp.text.Table(2);
            int[] widths12 = new int[] { 8, 98 };
            tbl1.SetWidths(widths12);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 1;
            tbl1.Spacing = 1;
            tbl1.WidthPercentage = 100;
            c1 = new Cell(new Phrase());//
            c1 = new Cell(new Phrase("Reasons : ", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);
            c1 = new Cell(new Phrase(ds.Tables[0].Rows[0]["Remarks_If_Failed"].ToString(), FontFactory.GetFont("Trebuchet MS", 7)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_LEFT;
            c1.BorderWidthRight = 0;
            c1.BorderWidthLeft = 0;
            c1.BorderWidthBottom = 0;
            tbl1.AddCell(c1);

           // myDocument.Add(tbl1);
        }


  

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths13 = new int[] { 100};
        tbl1.SetWidths(widths13);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase(" \n", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);

        //==============

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths24 = new int[] { 100 };
        tbl1.SetWidths(widths24);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
        c1 = new Cell(new Phrase("Analysis Report", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;
      

        c1 = new Cell(new Phrase("1. Sample Description ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lbl_Itemdescription4.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("2. Physical Appearance ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblPhsyAppofSample.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("3. Labeling Requirements", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);
        if (ViewState["LabelDetailSufficient"].ToString() == "Y")
        {
            c1 = new Cell(new Phrase("", FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);


            c1 = new Cell(new Phrase("i) List of Ingredient", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblListofInGrad.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("ii) Nutritional Information", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblNutritionInfo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("iii) Declaration Regarding Veg or Non Veg", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblVegOrNonVeg.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("iv) Declaration regarding food additives", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblFoodAdditive.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("v) Volumn / Weight ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblvolandweight.Text+" "+lblUnit.Text.Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("vi) Lot/Code/Batch No", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblLotBatchNo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);


            c1 = new Cell(new Phrase("vii) Date of manufacturing /Packing", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblDateOfManufacture.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("viii) Best before and Use by date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblBestBeforeDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase("ix) Country of Origin", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(lblCountryofOrigin.Text, FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            myDocument.Add(tbl1);
        }
        else
        {
            c1 = new Cell(new Phrase("NIL", FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);
            myDocument.Add(tbl1);
            BindParameterOld();
        }

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths14 = new int[] { 100 };
        tbl1.SetWidths(widths14);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
       // c1 = new Cell(new Phrase("1. Test Result related only to the sample (s) tested. ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
       // myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths15 = new int[] { 100 };
        tbl1.SetWidths(widths15);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
       // c1 = new Cell(new Phrase("2.Test certificate in full or part shall not be reproduced unless written permission is obtained from " + ds.Tables[0].Rows[0]["LabName"].ToString(), FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        // myDocument.Add(tbl1);
        //BindParameter();
        myDocument.NewPage();
        if (ViewState["LabelDetailSufficient"].ToString() == "Y")
        BindParameterOld();
        myDocument.Close();

        #endregion

    }

    private void BindParameterOld()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the tested old parameters.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>

        DataTable dt = (DataTable)Session["MyData"];
               
        float f = 0.5F;
        iTextSharp.text.Table tbl1;
        Cell c1;
        tbl1 = new iTextSharp.text.Table(1);
        int[] widths123 = new int[] { 100 };
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;
       // Cell c1 = new Cell(new Phrase());
        tbl1.SetWidths(widths123);
        if (Session["BoolHeader"] == "Y")
        {
            Phrase phrasNL = new Phrase(Environment.NewLine);
            Phrase phrasAddress = new Phrase("\n \n \n \n \n \n  FORM B \n Report Of Food Analyst/Authorised Signatory of recognized laboratory\n Report No : " + lbltestcerno.Text + "\n\n\n", FontFactory.GetFont("Trebuchet MS", 6, Font.BOLD));
            Phrase phrasMain = new Phrase(" ", FontFactory.GetFont("Trebuchet MS", 12, Font.BOLD));

            c1 = new Cell(phrasMain);
            c1 = new Cell(phrasAddress);
            c1.HorizontalAlignment = Element.ALIGN_CENTER;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.Width = "500";
            c1.BorderWidth = 0;
            tbl1.AddCell(c1);
        }

        
       // myDocument.Add(tbl1);
        tbl1 = new iTextSharp.text.Table(4);
        int[] widths111 = new int[] { 5, 60, 6, 10 };//{10,33,6,40,6,10};

        tbl1.SetWidths(widths111);
        tbl1.BorderWidth = f;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;

      

        c1 = new Cell(new Phrase("Date :", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "5%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "20%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Page :", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthRight = 0;
        c1.Width = "5%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("2 of 2", FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.BorderWidthLeft = 0;
        c1.Width = "20%";
        tbl1.AddCell(c1);
     //  myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;

        //int[] widths = new int[] { 5, 25, 25, 25, 20 };
        //tbl1.SetWidths(widths);

        c1 = new Cell(new Phrase("\n \n ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(5);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] { 5, 25, 25, 25, 20 };
        tbl1.SetWidths(widths);

        c1 = new Cell(new Phrase("S No.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

    

        c1 = new Cell(new Phrase("Quality Characteristics ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Name of the Method of the test used ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Results", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        //c1 = new Cell(new Phrase("Prescribed Standards as per\n(a) Food Safety and Standards (Food Products and Food additive ) Regulations, 2011 \n (b) As per label declaration forproprietary food \n (c) As per provisions of the Act , rules and regulations for both the above", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1 = new Cell(new Phrase(ViewState["RegulationNo"].ToString(), FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);
        DataTable dvCategory = dt.DefaultView.ToTable();
        int slNo = 1;
        foreach (DataRow rowCat in dvCategory.Rows)
        {

            tbl1 = new iTextSharp.text.Table(5);
            tbl1.BorderWidth = f;
            tbl1.Padding = 0;
            tbl1.Spacing = 2;
            tbl1.WidthPercentage = 100;

            int[] widths1 = new int[] { 5, 25, 25, 25, 20 };
            tbl1.SetWidths(widths1);

            c1 = new Cell(new Phrase(slNo.ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = PdfCell.ALIGN_CENTER;
            c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
            c1.Height.Equals(10);
            c1.BorderWidth = f;
            tbl1.AddCell(c1);
             c1 = new Cell(new Phrase(rowCat[1].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
            c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
            c1.Height.Equals(10);
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(rowCat[3].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
            c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
            c1.Height.Equals(10);
            c1.BorderWidth = f;
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(rowCat[4].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
            c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
            c1.Height.Equals(10);
            c1.BorderWidth = f;
            tbl1.AddCell(c1);
            c1 = new Cell(new Phrase(rowCat[2].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
            c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
            c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
            c1.BorderWidth = f;
            c1.Height.Equals(10);
            tbl1.AddCell(c1);

            myDocument.Add(tbl1);
            slNo++;

            float xx = pw.GetVerticalPosition(true);
            if (xx < 100)
            {
                myDocument.NewPage();
                
            }

        }
        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;
        int[] widths2 = new int[] { 6, 85 };
        tbl1.SetWidths(widths2);

        c1 = new Cell(new Phrase());
        
       Phrase phras1 = new Phrase("\n"+ViewState["Remarks_If_Failed"].ToString(), FontFactory.GetFont("Trebuchet MS", 7));
        Phrase phrasRes;
        if (Session["Result"].ToString() == "Pass")
        {
            phrasRes = new Phrase(" conforms ", FontFactory.GetFont("Trebuchet MS",7, Font.BOLD));
        }
        else
        {
            phrasRes = new Phrase("  do not conforms ", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD));
        }
        Phrase phras2 = new Phrase("to the COA with respect to tested parameter & values , ");

        c1 = new Cell(new Phrase("\nOpinion : ", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
      
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(phras1);
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        int[] widths21 = new int[] { 10, 85 };
        tbl1.SetWidths(widths21);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase(" ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(ViewState["Remarks_If_Failed"].ToString()+".", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
      
     //  myDocument.Add(tbl1);

     tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase(" \n Signed this  "+lblDay.Text+" day of  "+lblDate.Text+" \n\n ", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);
        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase(lbl_labname.Text, FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing =0;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("(Sd/-) Food Analyst/Authorised Signatory of recognized laboratory. \n \n \n", FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);
        //

        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase(lbl_foodanalysist.Text, FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        // myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(1);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 0;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase(lbl_analysistdesignation.Text, FontFactory.GetFont("Trebuchet MS", 7, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
      
        tbl1 = new iTextSharp.text.Table(1);
        int[] widths14 = new int[] { 100 };
        tbl1.SetWidths(widths14);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
       // c1 = new Cell(new Phrase(" 1. Test Result related only to the sample (s) tested. ", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
       // myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(1);
        int[] widths15 = new int[] { 100 };
        tbl1.SetWidths(widths15);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 1;
        tbl1.Spacing = 1;
        tbl1.WidthPercentage = 100;
        c1 = new Cell(new Phrase());//
       // c1 = new Cell(new Phrase(" 2.Test certificate in full or part shall not be reproduced unless written permission is obtained from " +lbl_labname.Text, FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_LEFT;
        c1.BorderWidthRight = 0;
        c1.BorderWidthLeft = 0;
        c1.BorderWidthBottom = 0;
        tbl1.AddCell(c1);
        //myDocument.Add(tbl1);
    }

    

    void GetParameters(string sampleid)
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind tested parameters.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
          DataSet Ds = new DataSet();
        try
        {
          
            Client.Open();
            if (sampleid.Substring(0, 2) == "RT")
            { Ds = Client.GetRetestTestedPara_Old(sampleid); }
            else
            { Ds = Client.GetTestedPara_Old(sampleid); }
            DataTable dttmp = new DataTable();
            dttmp.Columns.Add("SNo");
            dttmp.Columns.Add("QualityCharacteristics");
            dttmp.Columns.Add("SpecifiedValue");
            dttmp.Columns.Add("Method");
            dttmp.Columns.Add("Result");

            if (Ds.Tables.Count > 0 && Ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = dttmp.NewRow();
                    dr["SNo"] = i+1;
                    dr["QualityCharacteristics"] = Convert.ToString(Ds.Tables[0].Rows[i]["ParamTested"]);
                    dr["SpecifiedValue"] = Convert.ToString(Ds.Tables[0].Rows[i]["PFAValue"]);
                    dr["Method"] = Convert.ToString(Ds.Tables[0].Rows[i]["Method"]);
                    dr["Result"] = Convert.ToString(Ds.Tables[0].Rows[i]["Result"]);
                    dttmp.Rows.Add(dr);
                }

                GV_LabPARA.DataSource = dttmp;
                GV_LabPARA.DataBind();
                Session["MyData"] = Ds.Tables[0];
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
    
    protected void lnkbtnWitoutHeader_Click(object sender, EventArgs e)
    {
        BindAllDetails(false);
        Session["BoolHeader"] = "N";
        GetParameters(Session["SampleID"].ToString());
    }
    //************Added BY Jitebdra as on 29.10.2015********************************//
    protected void GV_LabPARA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[4].Text = lbl_regulationno.Text;
        }
    }
    //***********************End*******************************************************//
}

class _events1 : PdfPageEventHelper
{
    int pc = 1;
    public override void OnEndPage(PdfWriter writer, Document document)
    {
        PdfPTable table = new PdfPTable(1);

        table.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin; //this centers [table]
        PdfPTable table2 = new PdfPTable(1);

        //title
        PdfPCell cell2 = new PdfPCell(new Phrase("Page : " + document.PageNumber.ToString(), FontFactory.GetFont("Trebuchet MS", 8)));
        cell2.HorizontalAlignment = Element.ALIGN_RIGHT;
        cell2.Border = 0;
        cell2.Colspan = 2;
        table2.AddCell(cell2);

        PdfPCell cell = new PdfPCell(table2);
        cell.Border = 0;
        table.AddCell(cell);

        table.WriteSelectedRows(0, -1, document.LeftMargin, 30, writer.DirectContent);
    }



}

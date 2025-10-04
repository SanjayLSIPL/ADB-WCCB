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


public partial class Labs_LabTestedReport : System.Web.UI.Page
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
        }
        
    }

    void BindAllDetails(bool boolHeader)
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind all the sampleing details.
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
            DataSet ds = client.BindAllDetails(SampleID);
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

                        if(!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LabLogo"].ToString())))
                        {
                        imglogo.Src = Convert.ToString(ds.Tables[0].Rows[0]["LabLogo"]); //"~/Images/LabLogo/correct.png";
                        }
                        else
                        {
                            var td = (HtmlTableCell)this.FindControl("tdlabdetail");
                            td.Attributes.Add("colspan", "3");
                            td.Attributes.Add("width", "100%");
                            var td1 = (HtmlTableCell)this.FindControl("tdlablogo");
                            td1.Attributes.Add("width", "0%");
                        }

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
                lblRefNo.Text = Convert.ToString(ds.Tables[1].Rows[0]["RefNo"]);
                lblLotBatchNo.Text = Convert.ToString(ds.Tables[1].Rows[0]["LotBatchNo"]);
                lblDateOfManufacture.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["DateOfMan"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["DateOfMan"].ToString()).ToString("dd-MM-yyyy") : ""); 

                lblLabCodeNo.Text = Convert.ToString(ds.Tables[1].Rows[0]["LabCodeNo"]);
                lblLablingDetaSuffint.Text = Convert.ToString(ds.Tables[1].Rows[0]["LabelDetailSufficient"]);
                lblvolandweight.Text = Convert.ToString(ds.Tables[1].Rows[0]["VolAndWeight"]); 
              
                lblReportDate.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd-MM-yyyy"):"") ;

                lblDate.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd-MM-yyyy") : "");
                
                lblAnalysisStartDate.Text = (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()) ? Convert.ToDateTime(ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString()).ToString("dd-MM-yyyy"):"");

            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                lbltestcerno.Text = Convert.ToString(ds.Tables[2].Rows[0]["SampleID"]);
                lblSampleID.Text = ds.Tables[2].Rows[0]["SampleID"].ToString();
                //By vaseem
                lblSampleRcvdFrom.Text = Convert.ToString(ds.Tables[2].Rows[0]["port_name"]);
                lblSampleParticulars.Text = Convert.ToString(ds.Tables[2].Rows[0]["Description"]);
                lblSampleRecdTime.Text = Convert.ToString(ds.Tables[2].Rows[0]["SampleReceiptTime"]);
                lblSamleRecdOn.Text = (!string.IsNullOrEmpty(ds.Tables[2].Rows[0]["SampleReceiptDate"].ToString()) ? Convert.ToDateTime(ds.Tables[2].Rows[0]["SampleReceiptDate"].ToString()).ToString("dd-MM-yyyy") : "") ;

                if (Convert.ToString(ds.Tables[2].Rows[0]["Payment"]) != "PAID")
                    lblFeeRevievd.Text = "No";
                lblTypeOfPackaging.Text = Convert.ToString(ds.Tables[2].Rows[0]["TypeofPacking"]);
                lblConditionOfPackage.Text = Convert.ToString(ds.Tables[2].Rows[0]["PackingCondition"]);
                lblPhsyAppofSample.Text = Convert.ToString(ds.Tables[2].Rows[0]["SampleCondition"]); 
                lblAnalysisCompDate.Text = (!string.IsNullOrEmpty(ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString()) ? Convert.ToDateTime(ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString()).ToString("dd-MM-yyyy") : "") ;
                //End

                Session["HSCODE"] = ds.Tables[2].Rows[0]["HSCODE"].ToString();
                lbl_Result.Text = ds.Tables[2].Rows[0]["TestResult"].ToString();

                if (lbl_Result.Text.ToUpper() == "PASS")
                {
                    lbl_Remark.Text = "The sample CONFORMS to specification laid down in FSS Act and Rules And Regulations mode thereunder.";
                }
                else if (lbl_Result.Text.ToUpper() == "FAIL")
                {
                    lbl_Remark.Text = "The sample DOES NOT CONFORMS to specification laid down in FSS Act and Rules And Regulations mode thereunder.";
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
    void BindChemTestedDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to test the chemical parameters.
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


    void BindBioTestedDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to test biological parameters.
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
        // GeneratePDFReport();
        GeneratePdfRptOld();
        Response.ContentType = "application/pdf";
        Response.AppendHeader("content-disposition", "attachment; filename=" + lblSampleID.Text + ".pdf");
        Response.TransmitFile(Server.MapPath("PDF/" + lblSampleID.Text + ".pdf"));
        Response.End();
    }
    private void GeneratePdfRptOld()
    {
        /// <summary>
        /// Purpose                     : This Function is used to genereate the pdf for lab report.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        string FilePhyPath = Server.MapPath("PDF/" + lblSampleID.Text + ".pdf");
        if (File.Exists(FilePhyPath))
            File.Delete(FilePhyPath);
        myDocument = new Document(PageSize.A4);
        string fileName = lblSampleID.Text;
        string filePath = Server.MapPath("PDF") + "/" + fileName + ".pdf";

        float f = 0.5F;

        _events e = new _events();
        pw = PdfWriter.GetInstance(myDocument, new FileStream(filePath, FileMode.CreateNew));
        pw.PageEvent = e;
       
        myDocument.Open();

        #region table for logo and address
        iTextSharp.text.Table tbl1 = new iTextSharp.text.Table(2,1);
        tbl1.BorderWidth = f;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] {50,50};
        Cell c1 = new Cell(new Phrase());
        tbl1.SetWidths(widths);
        if(Session["BoolHeader"] == "Y")
        {
            Phrase phrasNL = new Phrase(Environment.NewLine);
            Phrase phrasAddress = new Phrase("Address : " + lblAddress.Text, FontFactory.GetFont("Trebuchet MS", 8));
            Phrase phrasPh = new Phrase("Phone : " + lblPhone.Text + " FAX : " + lblFax.Text, FontFactory.GetFont("Trebuchet MS", 8));
            Phrase phrasMain = new Phrase(lblLabName1.Text, FontFactory.GetFont("Trebuchet MS", 12, Font.BOLD));
            phrasMain.Add(phrasNL);
            phrasMain.Add(phrasAddress);
            phrasMain.Add(phrasNL);
            phrasMain.Add(phrasPh);
        
        //first row
        c1 = new Cell(phrasMain);
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_TOP;
        //c1.Width = "500";
        //c1.BorderWidth = f;
        if (imglogo.Src == string.Empty)
        {
            c1.BorderWidthRight = 0;
            c1.Colspan = 2;
            c1.HorizontalAlignment = Element.ALIGN_CENTER;
        }
        else
        {
            c1.BorderWidthRight = f;
        }
        tbl1.AddCell(c1);

        if (imglogo.Src != string.Empty)
        {
            iTextSharp.text.Image pic = iTextSharp.text.Image.GetInstance(Server.MapPath(imglogo.Src));
            c1 = new Cell(pic);
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            //c1.Width = "50";
            tbl1.AddCell(c1);
        }
        }


        myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(4);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 2;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("Test Certificate No.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.SetVerticalAlignment("Center");
        c1.BorderWidth = f;
        c1.Width = "5%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lbltestcerno.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.Width = "20%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Report Date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.Width = "5%";       
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        c1.Width = "20%";
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase());

        c1 = new Cell(new Phrase("Lab Analysis Report", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("1. Sample Identification ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleID.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("2. Ref No.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblRefNo.Text, FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("3. Sample Received From", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleRcvdFrom.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("4. Sample Particulars", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleParticulars.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("5. Volumn / Weight ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblvolandweight.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("6. Sample Recieved Date & Time", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Time: " + lblSampleRecdTime.Text + "  On: " + lblSamleRecdOn.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("7. Lot/Batch No", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblLotBatchNo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("8. Date Of Manufature", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblDateOfManufacture.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("9. Fee Received", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblFeeRevievd.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("10. Lab Code No", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblLabCodeNo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);


        c1 = new Cell(new Phrase("A. Physical Examination ", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("11. Type Of Packaging", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblTypeOfPackaging.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("12. Condition of Package", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblConditionOfPackage.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("13. Physical Appearance Of Sample", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblPhsyAppofSample.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("14. Labelling Details Sufficient", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblLablingDetaSuffint.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("B. Laboratory Analysis ", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("15. Analysis Start Date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisStartDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("16. Analysis Completion Date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisCompDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(" Test Result", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);
        //BindParameter();
        BindParameterOld();
        myDocument.Close();

        #endregion

    }

    private void BindParameterOld()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind old parameters which is tested by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        DataTable dt = (DataTable)Session["MyData"];
      
        float f = 0.5F;
        iTextSharp.text.Table tbl1;
        Cell c1;       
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

        c1 = new Cell(new Phrase("Specified Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Quality Characteristics", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Name of the Method", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Test Result (Value)", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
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
            c1.BorderWidth = f;
            c1.Height.Equals(10);
            tbl1.AddCell(c1);

            c1 = new Cell(new Phrase(rowCat[2].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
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

            myDocument.Add(tbl1);
            slNo++;

            float xx = pw.GetVerticalPosition(true);
            if (xx < 100)
            {
                myDocument.NewPage();
                // PrintHeader();
                //  PrintHeaderOld();
            }

        }
        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;
        int[] widths2 = new int[] { 15, 85 };
        tbl1.SetWidths(widths2);

        c1 = new Cell(new Phrase());

        Phrase phrasNL = new Phrase(Environment.NewLine);
        Phrase phras1 = new Phrase("\nThe sample", FontFactory.GetFont("Trebuchet MS", 9));
        Phrase phrasRes;
        if (Session["Result"].ToString() == "Pass")
        {
            phrasRes = new Phrase(" conforms ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        else
        {
            phrasRes = new Phrase(" do not conforms ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        Phrase phras2 = new Phrase("to the specification laiddown in FSS Act and Rules And Regulations made thereunder.");

        phras1.Add(phrasRes);
        phras1.Add(phras2);

        c1 = new Cell(new Phrase("\nC. Conclusions: : ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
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

        tbl1 = new iTextSharp.text.Table(3);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        c1.Width = "10%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        c1.Width = "10%";
        tbl1.AddCell(c1);



        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 2;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("\n\nPlace \n\n\nDate", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        c1.Width = "50%";
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("\n\nSignature \n\n\nName and Seal and Designation", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        c1.Width = "50%";
        tbl1.AddCell(c1);


        myDocument.Add(tbl1);
    }

    

    void GetParameters(string sampleid)
    {

        /// <summary>
        /// Purpose                     : this function is used to get the lab tested parameter.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
          
            Client.Open();
            DataSet Ds = Client.GetTestedPara_Old(sampleid);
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
                    dr["QualityCharacteristics"] = Convert.ToString(Ds.Tables[0].Rows[i]["PFAValue"]);
                    dr["SpecifiedValue"] = Convert.ToString(Ds.Tables[0].Rows[i]["ParamTested"]);
                    dr["Method"] = Convert.ToString(Ds.Tables[0].Rows[i]["Method"]);
                    dr["Result"] = Convert.ToString(Ds.Tables[0].Rows[i]["Result"]);
                    dttmp.Rows.Add(dr);
                }

                GV_LabPARA.DataSource = dttmp;
                GV_LabPARA.DataBind();
                Session["MyData"] = Ds.Tables[0];
            }
            //else
            //{
            //    BindPFADetailsGrid();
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
}

class _events : PdfPageEventHelper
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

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
using ReTest;
using iTextSharp.text.html.simpleparser;
using Laboratory;


public partial class Labs_ReTest_LabTestedReport : System.Web.UI.Page
{
    Document myDocument;
    PdfWriter pw;
    string result = string.Empty;
    string pageContent = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Session["SampleID"] = Session["SID"].ToString();
            BindAllDetails();
            GetParameters();
           
        }
        
    }

    void BindAllDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind all the sampleing details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER_DIV.Visible = false;
        lbl_ER.Text = "";
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            //string LabID = Session["LabID"].ToString();
            string SampleID = Session["SampleID"].ToString();
            DataSet ds = client.ReTestBindAllDetails(SampleID);
            Session["Result"] = ds.Tables[2].Rows[0]["TestResult"].ToString();
            result = ds.Tables[2].Rows[0]["TestResult"].ToString();
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblLabName1.Text = ds.Tables[0].Rows[0]["LabName"].ToString();
                lblAddress.Text = ds.Tables[0].Rows[0]["LabAddress"].ToString();
                lblPhone.Text = ds.Tables[0].Rows[0]["LabTel"].ToString();
                lblFax.Text = ds.Tables[0].Rows[0]["LabFax"].ToString();
                lblOfcAdd.Text = ds.Tables[0].Rows[0]["AOAD"].ToString();

                Session["LabName"] = ds.Tables[0].Rows[0]["LabName"].ToString();
                Session["LabAdd"] = ds.Tables[0].Rows[0]["LabAddress"].ToString();
                Session["LabPhone"] = ds.Tables[0].Rows[0]["LabTel"].ToString() + ds.Tables[0].Rows[0]["LabFax"].ToString();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                lblReportNo.Text = ds.Tables[1].Rows[0]["LabCodeNo"].ToString();
                lblReportDate.Text = ds.Tables[1].Rows[0]["AnalysisStartDate"].ToString();
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                lblProductName.Text = ds.Tables[2].Rows[0]["Description"].ToString();
                lblSampleID.Text = ds.Tables[2].Rows[0]["SampleID"].ToString();
                lblSampleRcvd.Text = ds.Tables[2].Rows[0]["SampleReceiptDate"].ToString();
                lblCondSamRcpt.Text = ds.Tables[2].Rows[0]["SampleCondition"].ToString();
                lblAnalysisStrtDt.Text = ds.Tables[2].Rows[0]["AnalysisStartDate"].ToString();
                lblAnalysisEndDt.Text = ds.Tables[2].Rows[0]["AnalysisEndDate"].ToString();
                Session["HSCODE"] = ds.Tables[2].Rows[0]["HSCODE"].ToString();
                lbl_Result.Text = ds.Tables[2].Rows[0]["TestResult"].ToString();

                if (lbl_Result.Text == "Pass")
                {
                    lbl_Remark.Text = "The given sample CONFORMS to FSSR,2011 for " + lblProductName.Text + " w.r.t above test(s)";
                }
                else if (lbl_Result.Text == "Fail")
                {
                    lbl_Remark.Text = "The given sample DOES NOT CONFORMS to FSSR,2011 for " + lblProductName.Text + " w.r.t above test(s)";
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
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            string HS = Session["HSCODE"].ToString();
            DataSet ds = client.ReTestBindChemTestedDetails(SampleID, HS);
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
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            string SampleID = Session["SampleID"].ToString();
            string HS = Session["HSCODE"].ToString();
            DataSet ds = client.ReTestBindBioTestedDetails(SampleID, HS);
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
    protected void dtlst11_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            GridView gv1 = (GridView)e.Item.FindControl("grd_TestParameters1");
            Label lbl_TestCat1 = (Label)e.Item.FindControl("lbl_TestCat1");
            DataTable D1 = (DataTable)Session["MyData1"];
            DataTable dt11 = D1.DefaultView.ToTable(true, "TestSubCategoryName");
            int rows1 = dt11.Rows.Count;

            DataTable dt2 = new DataTable();
            DataTable dtPesti1 = (DataTable)Session["MyData1"];

            DataRow[] foundPestirows1 = dtPesti1.Select("TestSubCategoryName = '" + lbl_TestCat1.Text + "'");

            DataColumn TestSubCategoryName1 = new DataColumn("TestSubCategoryName");
            dt2.Columns.Add(TestSubCategoryName1);

            DataColumn TestParametersName1 = new DataColumn("TestParametersName");
            dt2.Columns.Add(TestParametersName1);

            DataColumn StandardValue1 = new DataColumn("StandardValue");
            dt2.Columns.Add(StandardValue1);

            DataColumn TestMethod1 = new DataColumn("TestMethod");
            dt2.Columns.Add(TestMethod1);

            DataColumn ResultValue1 = new DataColumn("ResultValue");
            dt2.Columns.Add(ResultValue1);

            for (int i = 0; i < foundPestirows1.Length; i++)
            {
                dt2.Rows.Add(foundPestirows1[i]["TestSubCategoryName"].ToString(), foundPestirows1[i]["TestParametersName"].ToString(), foundPestirows1[i]["StandardValue"].ToString(), foundPestirows1[i]["TestMethod"].ToString(), foundPestirows1[i]["ResultValue"].ToString());
            }
            DataView dv1 = new DataView(dt2);
            dv1.Sort = "TestParametersName ASC";
            gv1.DataSource = dv1;
            gv1.DataBind();
        }
    }
    protected void lnkBtnExport_Click(object sender, EventArgs e)
    {
        //GeneratePDFReport();
        GeneratePdfRptOld();
        Response.ContentType = "application/pdf";
        Response.AppendHeader("content-disposition", "attachment; filename=" + lblSampleID.Text + ".pdf");
        Response.TransmitFile(Server.MapPath("PDF/" + lblSampleID.Text + ".pdf"));
        Response.End();
    }

    void GeneratePDFReport()
    {
        /// <summary>
        /// Purpose                     : This Function is used to genereate the pdf for lab report.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        string FilePhyPath = Server.MapPath("PDF/" + lblSampleID.Text +".pdf");
        if (File.Exists(FilePhyPath))
            File.Delete(FilePhyPath);
        myDocument = new Document(PageSize.A4);
        string fileName = lblSampleID.Text;
        string filePath = Server.MapPath("PDF") + "/" + fileName + ".pdf";

        float f = 0.5F;

        _eventsReTest e = new _eventsReTest();
        pw = PdfWriter.GetInstance(myDocument, new FileStream(filePath, FileMode.CreateNew));
        pw.PageEvent = e;

        myDocument.Open();

        #region table for logo and address
        iTextSharp.text.Table tbl1 = new iTextSharp.text.Table(3);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] { 20, 60, 20 };
        Cell c1 = new Cell(new Phrase());
        tbl1.SetWidths(widths);
        c1 = new Cell();
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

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
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_TOP;
        c1.Width = "500";
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell();
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(4);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("Test Report", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 4;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Issued To", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Authorized Officer FSSAI", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Report No.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportNo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Report Date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase());

        c1 = new Cell(new Phrase("Sample Particular(s)", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Name of Product ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblProductName.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Sample No.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleID.Text, FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Sample Received on", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleRcvd.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Condition of Sample", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblCondSamRcpt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Analysis Started on ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisStrtDt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Analysis Ended on", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisEndDt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Parameters Tested ", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);
        BindParameter();
        myDocument.Close();

        #endregion
    }
    void BindParameter()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind  parameters which is tested by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        DataTable dt = (DataTable)Session["MyData"];
        DataTable dvDispline = dt.DefaultView.ToTable(true, "DisciplineName");
        float f = 0.5F;
        iTextSharp.text.Table tbl1;
        Cell c1;
        foreach (DataRow row in dvDispline.Rows)
        {
            tbl1 = new iTextSharp.text.Table(1);
            tbl1.BorderWidth = 0;
            tbl1.Padding = 0;
            tbl1.Spacing = 2;
            tbl1.WidthPercentage = 100;

            c1 = new Cell(new Phrase());

            c1 = new Cell(new Phrase(row["DisciplineName"].ToString() + " Parameter(s)", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            c1.VerticalAlignment = Element.ALIGN_CENTER;
            c1.BorderWidth = f;
            tbl1.AddCell(c1);
            myDocument.Add(tbl1);

            DataTable dvCategory = dt.DefaultView.ToTable(true, "DisciplineName", "TestSubCategoryName");
            foreach (DataRow rowCat in dvCategory.Rows)
            {
                tbl1 = new iTextSharp.text.Table(1);
                tbl1.BorderWidth = 0;
                tbl1.Padding = 0;
                tbl1.Spacing = 2;
                tbl1.WidthPercentage = 100;

                c1 = new Cell(new Phrase(rowCat["TestSubCategoryName"].ToString(), FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_LEFT;
                c1.VerticalAlignment = Element.ALIGN_CENTER;

                c1.BorderWidth = 0;
                tbl1.AddCell(c1);
                myDocument.Add(tbl1);

                DataRow[] dvData = dt.Select("DisciplineName='" + row["DisciplineName"].ToString() + "' AND TestSubCategoryName='" + rowCat["TestSubCategoryName"].ToString() + "'");
                int slNo = 1;

                tbl1 = new iTextSharp.text.Table(5);
                tbl1.BorderWidth = 0;
                tbl1.Padding = 0;
                tbl1.Spacing = 2;
                tbl1.WidthPercentage = 100;

                int[] widths = new int[] { 5, 30, 25, 25, 15 };
                tbl1.SetWidths(widths);

                c1 = new Cell(new Phrase("SrNo.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.VerticalAlignment = Element.ALIGN_CENTER;
                c1.BorderWidth = f;
                tbl1.AddCell(c1);

                c1 = new Cell(new Phrase("Parameter Name", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.VerticalAlignment = Element.ALIGN_CENTER;
                c1.BorderWidth = f;
                tbl1.AddCell(c1);

                c1 = new Cell(new Phrase("Standard Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.VerticalAlignment = Element.ALIGN_CENTER;
                c1.BorderWidth = f;
                tbl1.AddCell(c1);

                c1 = new Cell(new Phrase("Method", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.VerticalAlignment = Element.ALIGN_CENTER;
                c1.BorderWidth = f;
                tbl1.AddCell(c1);

                c1 = new Cell(new Phrase("Result Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.VerticalAlignment = Element.ALIGN_CENTER;
                c1.BorderWidth = f;
                tbl1.AddCell(c1);
                myDocument.Add(tbl1);
                foreach (DataRow rowDate in dvData)
                {
                    tbl1 = new iTextSharp.text.Table(5);
                    tbl1.BorderWidth = f;
                    tbl1.Padding = 0;
                    tbl1.Spacing = 2;
                    tbl1.WidthPercentage = 100;

                    int[] widths1 = new int[] { 5, 30, 25, 25, 15 };
                    tbl1.SetWidths(widths1);

                    c1 = new Cell(new Phrase(slNo.ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
                    c1.HorizontalAlignment = PdfCell.ALIGN_CENTER;
                    c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
                    c1.Height.Equals(10);
                    c1.BorderWidth = f;
                    tbl1.AddCell(c1);

                    c1 = new Cell(new Phrase(rowDate["TestParametersName"].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
                    c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
                    c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
                    c1.BorderWidth = f;
                    c1.Height.Equals(10);
                    tbl1.AddCell(c1);

                    c1 = new Cell(new Phrase(rowDate["StandardValue"].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
                    c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
                    c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
                    c1.Height.Equals(10);
                    c1.BorderWidth = f;
                    tbl1.AddCell(c1);

                    c1 = new Cell(new Phrase(rowDate["TestMethod"].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
                    c1.HorizontalAlignment = PdfCell.ALIGN_LEFT;
                    c1.VerticalAlignment = PdfCell.ALIGN_CENTER;
                    c1.Height.Equals(10);
                    c1.BorderWidth = f;
                    tbl1.AddCell(c1);

                    c1 = new Cell(new Phrase(rowDate["ResultValue"].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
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
                        PrintHeader();
                    }
                }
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
        Phrase phras1 = new Phrase("\nThe given sample", FontFactory.GetFont("Trebuchet MS", 9));
        Phrase phrasRes;
        if (Session["Result"].ToString() == "Pass")
        {
            phrasRes = new Phrase(" conform ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        else
        {
            phrasRes = new Phrase(" do not conform ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        Phrase phras2 = new Phrase("to FSSR, 2011 for " + lblProductName.Text + " w.r.t. above tests.", FontFactory.GetFont("Trebuchet MS", 9));

        phras1.Add(phrasRes);
        phras1.Add(phras2);

        c1 = new Cell(new Phrase("\nRemarks : ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD | Font.UNDERLINE)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(phras1);
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);


        c1 = new Cell(new Phrase("\n\nSignature \n\n\nName of the Authorized Signatory \n\n\n Laboratory Stamp", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("\n*This report is not valid untill signed and stamped by laboratory's authorized personnel.", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);
    }
    void PrintHeader()
    {
        /// <summary>
        /// Purpose                     : This Function is used to print the header of PDF.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        float f = 0.5F;

        iTextSharp.text.Table tbl1 = new iTextSharp.text.Table(5);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] { 5, 30, 25, 25, 15 };
        tbl1.SetWidths(widths);

        Cell c1 = new Cell(new Phrase("SrNo.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Parameter Name", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Standard Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Method", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Result Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);
    }
    private void GetParameters()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind parameters which is tested by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            MyProperties myProp = new MyProperties();
            myProp.QType = "12";
            if (Session["SampleID"] != null)
            {
                myProp.SampleID = Session["SampleID"].ToString();
            }
            
            Client.Open();
            DataSet Ds = Client.GetReTestedPara_Old(myProp);
            Client.Close();
            if (Ds.Tables.Count > 0 && Ds.Tables[0].Rows.Count > 0)
            {
                GV_LabPARA.DataSource = Ds.Tables[0];
                GV_LabPARA.DataBind();
                Session["MyData"] = Ds.Tables[0];
                //Session["FinalTable"] = PFATable;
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

    private void GeneratePdfRptOld()
    {
        /// <summary>
        /// Purpose                     : This Function is used to generate PDF report.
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

        _eventsReTest e = new _eventsReTest();
        pw = PdfWriter.GetInstance(myDocument, new FileStream(filePath, FileMode.CreateNew));
        pw.PageEvent = e;

        myDocument.Open();

        #region table for logo and address
        iTextSharp.text.Table tbl1 = new iTextSharp.text.Table(3);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] { 20, 60, 20 };
        Cell c1 = new Cell(new Phrase());
        tbl1.SetWidths(widths);
        c1 = new Cell();
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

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
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_TOP;
        c1.Width = "500";
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell();
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);


        tbl1 = new iTextSharp.text.Table(4);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase("Test Report", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 4;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Issued To", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Authorized Officer FSSAI", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Lab ID.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportNo.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblOfcAdd.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Report Date", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblReportDate.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        myDocument.Add(tbl1);

        tbl1 = new iTextSharp.text.Table(2);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        c1 = new Cell(new Phrase());

        c1 = new Cell(new Phrase("Sample Particular(s)", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Name of Product ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblProductName.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Sample ID", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleID.Text, FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Sample Received on", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblSampleRcvd.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Condition of Sample", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblCondSamRcpt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Analysis Started on ", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisStrtDt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Analysis Ended on", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lblAnalysisEndDt.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Analysis Result", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase(lbl_Result.Text, FontFactory.GetFont("Trebuchet MS", 8)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Parameters Tested ", FontFactory.GetFont("Trebuchet MS", 10, Font.BOLD)));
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
        // DataTable dvDispline = dt.DefaultView.ToTable();       
        //dt.DefaultView.ToTable(true, "DisciplineName");        
        float f = 0.5F;
        iTextSharp.text.Table tbl1;
        Cell c1;
        tbl1 = new iTextSharp.text.Table(6);
        tbl1.BorderWidth = 0;
        tbl1.Padding = 0;
        tbl1.Spacing = 2;
        tbl1.WidthPercentage = 100;

        int[] widths = new int[] { 5, 30, 20, 20, 15, 10 };
        tbl1.SetWidths(widths);

        c1 = new Cell(new Phrase("SrNo.", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Parameter Tested", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("FSS/DGCHS Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Method", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Result Value", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("Remarks", FontFactory.GetFont("Trebuchet MS", 8, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = f;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);
        DataTable dvCategory = dt.DefaultView.ToTable();
        int slNo = 1;
        foreach (DataRow rowCat in dvCategory.Rows)
        {

            tbl1 = new iTextSharp.text.Table(6);
            tbl1.BorderWidth = f;
            tbl1.Padding = 0;
            tbl1.Spacing = 2;
            tbl1.WidthPercentage = 100;

            int[] widths1 = new int[] { 5, 30, 20, 20, 15, 10 };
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

            c1 = new Cell(new Phrase(rowCat[5].ToString().Trim(), FontFactory.GetFont("Trebuchet MS", 8)));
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
        Phrase phras1 = new Phrase("\nThe given sample", FontFactory.GetFont("Trebuchet MS", 9));
        Phrase phrasRes;
        if (Session["Result"].ToString() == "Pass")
        {
            phrasRes = new Phrase(" conforms ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        else
        {
            phrasRes = new Phrase(" do not conforms ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD));
        }
        Phrase phras2 = new Phrase("to FSSR, 2011 for " + lblProductName.Text + " w.r.t. above test(s).", FontFactory.GetFont("Trebuchet MS", 9));

        phras1.Add(phrasRes);
        phras1.Add(phras2);

        c1 = new Cell(new Phrase("\nRemarks : ", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD | Font.UNDERLINE)));
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        c1 = new Cell(phras1);
        c1.HorizontalAlignment = Element.ALIGN_LEFT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);


        c1 = new Cell(new Phrase("\n\nSignature \n\n\nName of the Authorized Signatory \n\n\n Laboratory Stamp", FontFactory.GetFont("Trebuchet MS", 9, Font.BOLD)));
        c1.HorizontalAlignment = Element.ALIGN_RIGHT;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);

        c1 = new Cell(new Phrase("\n*This report is not valid untill signed and stamped by laboratory's authorized personnel.", FontFactory.GetFont("Trebuchet MS", 7)));
        c1.HorizontalAlignment = Element.ALIGN_CENTER;
        c1.VerticalAlignment = Element.ALIGN_CENTER;
        c1.Colspan = 2;
        c1.BorderWidth = 0;
        tbl1.AddCell(c1);
        myDocument.Add(tbl1);
    }
}

class _eventsReTest : PdfPageEventHelper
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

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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Reflection;
using System.Data.SqlClient;
using System.Globalization;

public partial class AO_PaymentRP : System.Web.UI.Page 
{
    
    EMitraEncryption EMEncry = new EMitraEncryption();
    string Conn = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    DataSet ds;
    float SumAmt;
    int TotalSample;
    float GrandAmt;
    int TotalNOSample;
    string AOID = string.Empty;
    string DDNmbr = string.Empty;
    string Lab = string.Empty;
    int Qtype = 0;
    Hashtable htControls = new Hashtable();
    SqlCommand cmd;
    SqlConnection conn;
    SqlDataAdapter adop;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    
    public AO_PaymentRP()
     {
        //
        // TODO: Add constructor logic here
        //
         Conn = EMEncry.Decrypt(Conn);
     }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AOID"])))
        {
            AOID = Session["AOID"].ToString();
            if (!IsPostBack)
            {
                //GetRecords();
                BindLabs();
                lbl_FRMDT.Text = " All";
                lbl_TODT.Text = " All";
                lbl_LabName.Text = " All";
                lblPGateway.Text = " All";
                lblPtype.Text = "Both";
                lbl_FRMDT1.Text = " All";
                lbl_TODT1.Text = " All";
                lbl_LabName1.Text = " All";
                lblPGateway1.Text = " All";
                lblPtype1.Text = "Both";
                tblgrandtotal.Visible = false;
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
            ShowPayOption();

           
        }
        else
        {
            Response.Redirect("../AO/MyHome.aspx");
        }

    }
    void GetRecords()
    {
        /// <summary>
        /// Purpose : TO FETCH THE LIST OF PAYMENTS MADE BY CHAs OR IMPORTERS FOR A SPECIFIC TIME AND LAB OR ALL
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            if (ValidateDate())
            {
                string PayCat = "", PayType = "";
                if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 1)
                {
                    PayCat = "Online";
                    if (Convert.ToInt32(rdlstPayType.SelectedValue) == 1)
                    {
                        PayType = "BOB";
                    }
                    if (Convert.ToInt32(rdlstPayType.SelectedValue) == 2)
                    {
                        PayType = "SBI";
                    }
                    if (Convert.ToInt32(rdlstPayType.SelectedValue) == 3)
                    {
                        PayType = string.Empty;
                    }
                }
                if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 2)
                {
                    PayCat = "Draft";
                    PayType = string.Empty;
                    rdlstPayType.SelectedValue = "3";
                }
                if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 3)
                {
                    PayCat = string.Empty;
                    PayType = string.Empty;
                    rdlstPayType.SelectedValue = "3";
                }
                if (Convert.ToInt32(ddlrptType.SelectedValue) == 1)
                    Qtype = 6;
                if (Convert.ToInt32(ddlrptType.SelectedValue) == 2)
                    Qtype = 7;
                if (Convert.ToInt32(ddlrptType.SelectedValue) == 3)
                    Qtype = 8;

                //client.Open();
              // ds = client.GetRecordsP(AOID, txtFromDate.Text.Trim(), txtToDate.Text.Trim(), drpdwn_LabNames.SelectedItem.Value.ToString(), PayCat, PayType);
              // client.Close();
                conn = new SqlConnection(Conn);
               
                conn.Open();
                cmd = new SqlCommand("AdminReports_Procedure4",conn);
       
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Qtype", Qtype);
                cmd.Parameters.AddWithValue("@AOID", AOID);
                cmd.Parameters.AddWithValue("@FromDate", txtFromDate.Text.Trim());
                cmd.Parameters.AddWithValue("@ToDate", txtToDate.Text.Trim());
                cmd.Parameters.AddWithValue("@LabID", drpdwn_LabNames.SelectedItem.Value.ToString());
                cmd.Parameters.AddWithValue("@PaymentType",PayCat==""?null: PayCat.ToString());
                cmd.Parameters.AddWithValue("@DDIssueBank", PayType==""?null:PayType.ToString());
                adop = new SqlDataAdapter(cmd);
             
                adop.Fill(ds);
                conn.Close();
                if (ds.Tables[1].Rows.Count > 0)
                {
                    ViewState["Details"] = ds.Tables[0];
                    ViewState["SampleDetails"] = ds.Tables[2];
                    dtlstLab.DataSource = ds.Tables[1];
                    dtlstLab.DataBind();
                }
                // grd_Payment.DataSource = ds.Tables[0];
                // grd_Payment.DataBind();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lnk_Export.Visible = true;
                    tblgrandtotal.Visible = true;
                    Div1.Visible = true;
                    Div2.Visible = true;
                    dtlstLab.Visible = true;
                    tdbutton.Visible = true;
                }
                else
                {
                    lnk_Export.Visible = false;
                    tdbutton.Visible = false;
                    tblgrandtotal.Visible = false;
                    Div1.Visible = false;
                    Div2.Visible = false;
                    dtlstLab.DataSource = ds.Tables[1];
                    dtlstLab.DataBind();
                   // dtlstLab.Visible = false;
                }
                msgCol.Visible = true;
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
            ds.Dispose();
            ds = null;
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void BindLabs()
    {
        /// <summary>
        /// Purpose : TO BIND THE LABORATORY NAME LIST IN TO THE DROP DOWN
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            DataSet Ds1 = new DataSet();
            client.Open();
            string aoid = Session["AOID"].ToString();
            Ds1 = client.GetLabs(aoid);
            client.Close();
            drpdwn_LabNames.DataSource = Ds1;
            drpdwn_LabNames.DataTextField = "LN";
            drpdwn_LabNames.DataValueField = "LD";
            drpdwn_LabNames.DataBind();
            drpdwn_LabNames.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-All-", "0"));
            Session["AOName"] = Ds1.Tables[1].Rows[0]["AO"].ToString();
            Session["AOAddress"] = Ds1.Tables[1].Rows[0]["AD"].ToString();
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
    protected void grd_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose : GRIDVIEW NEXT PAGE REDIRECTION
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
      //  grd_Payment.PageIndex = e.NewPageIndex;
       // GetRecords();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }

    protected void lnk_PDF_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : TO EXPORT THE GRIDVIEW RESULTS TO A PDF FILE
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        GetRecords();
        try
        {
            if (txtToDate.Text != "" && txtToDate.Text != "")
            {
              
                lbl_FRMDT1.Text = " " + txtFromDate.Text;
                lbl_TODT1.Text = " " + txtToDate.Text;
            }
            else
            {
                lbl_FRMDT1.Text = " All";
                lbl_TODT1.Text = " All";
            }
            if (drpdwn_LabNames.SelectedItem.Value != "0")
            {
                lbl_LabName1.Text = " " + drpdwn_LabNames.SelectedItem.Text;
            }
            else
            {
                lbl_LabName1.Text = " All";
            }
            ShowPayOption();
            ExportTOExcel();
           // dtlstLab
           //  DataList grd_Payment = (DataList)FindControl("dtlstLab");
          // GridView grd_Payment = (GridView)FindControl("grd_Payment");
            if (dtlstLab.Items.Count >= 1)
            {
               int  sum = 0;
               // grd_Payment.AllowPaging = false;

                //======================================//


               //Response.ContentType = "application/pdf";
               //Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");
               //Response.Cache.SetCacheability(HttpCacheability.NoCache);
               //StringWriter sw = new StringWriter();
               //HtmlTextWriter hw = new HtmlTextWriter(sw);
               //pnlPerson.RenderControl(hw);
               //StringReader sr = new StringReader(sw.ToString());
               //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
               //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
               //PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
               //pdfDoc.Open();
               //htmlparser.Parse(sr);
               //pdfDoc.Close();
               //Response.Write(pdfDoc);
               //Response.End();


                //===================================//


//                Response.ContentType = "application/pdf";
//                Response.AddHeader("content-disposition", "attachment;filename=PaymentsReport_" + DateTime.Now.Millisecond.ToString() + ".pdf");
//                Response.Cache.SetCacheability(HttpCacheability.NoCache);
//                StringWriter sw = new StringWriter();
//                HtmlTextWriter hw = new HtmlTextWriter(sw);
//                //grd_Payment.AllowPaging = false;
//                //GetRecords();
//               // grd_Payment.HeaderRow.Style.Add("width", "15%");
//                //grd_Payment.HeaderRow.Style.Add("font-size", "16px");
//               // grd_Payment.HeaderRow.Style.Add("font-weight", "Bold");
//                dtlstLab.ShowHeader = true;
               
//                dtlstLab.Style.Add("text-decoration", "none");
//                dtlstLab.Style.Add("font-family", "Arial, Helvetica, sans-serif;");
//                dtlstLab.Style.Add("font-size", "12px");
//                dtlstLab.Style.Add("RowStyle-HorizontalAlign", "center");

//                //grd_Payment.FooterRow.Style.Add("width", "15%");
//                //grd_Payment.FooterRow.Style.Add("font-size", "16px");
//                //grd_Payment.FooterRow.Style.Add("font-weight", "Bold");

//                dtlstLab.RenderControl(hw);
//                StringReader sr = new StringReader(sw.ToString());
//                Document pdfDoc = new Document(PageSize.A2, 7f, 7f, 7f, 0f);
//                pdfDoc.SetMargins(40, 40, 40, 40);
//                iTextSharp.text.Table tbl = new iTextSharp.text.Table(3);
//                tbl.BorderWidth = 0;

//                tbl.AutoFillEmptyCells = true;
//                tbl.Padding = 1;
//                tbl.Spacing = 1;
//                tbl.DefaultCellBorderWidth = 0;
//                tbl.WidthPercentage = 100;
//                int[] wd = new int[] { 1, 4, 1 };
//                tbl.SetWidths(wd);
//                string pathh = Server.MapPath("../images");
//                iTextSharp.text.Image LeftImage = iTextSharp.text.Image.GetInstance(pathh + "\\FSSAI1.jpg");

//                iTextSharp.text.Image RightImage = iTextSharp.text.Image.GetInstance(pathh + "\\FSSAINew1.jpg");




//                Cell cll1 = new Cell(new Phrase());

//                cll1.HorizontalAlignment = Element.ALIGN_RIGHT;
//                cll1.VerticalAlignment = Element.ALIGN_TOP;
//                cll1.BorderWidth = 0;

//                cll1.Add(LeftImage);
//                tbl.AddCell(cll1);

//                Cell cll2 = new Cell(new Phrase());


//                cll2 = new Cell(new Phrase(Session["AOAddress"].ToString(), FontFactory.GetFont(FontFactory.COURIER_BOLD, 20, Font.BOLD)));

//                cll2.HorizontalAlignment = Element.ALIGN_CENTER;
//                cll2.VerticalAlignment = Element.ALIGN_TOP;
//                cll2.BorderWidth = 0;
//                tbl.AddCell(cll2);

//                Cell cll3 = new Cell(new Phrase());


//                cll3 = new Cell();

//                cll3.HorizontalAlignment = Element.ALIGN_LEFT;
//                cll3.VerticalAlignment = Element.ALIGN_TOP;
//                cll3.BorderWidth = 0;
//                cll3.Add(RightImage);
//                tbl.AddCell(cll3);


//                Cell cll4 = new Cell(new Phrase());
//                cll4.BorderWidth = 0;
//                cll4.Colspan = 3;
//                tbl.AddCell(cll4);

//                Cell cll5;
//                cll5 = new Cell(new Phrase("Report Date :" + DateTime.Today.ToString("dd/MM/yyyy"), FontFactory.GetFont(FontFactory.COURIER_BOLD, 12, Font.BOLD)));
//                cll5.HorizontalAlignment = Element.ALIGN_LEFT;
//                cll5.BorderWidth = 0;

//                cll5.Colspan = 1;

//                tbl.AddCell(cll5);


//                Cell cll6;
//                if (txtFromDate.Text != "" && txtToDate.Text != "")
//                {
//                    cll6 = new Cell(new Phrase("Report For The Period : " + txtFromDate.Text + " To " + txtToDate.Text, FontFactory.GetFont(FontFactory.COURIER_BOLD, 12, Font.BOLD)));

//                }
//                else
//                {
//                    cll6 = new Cell(new Phrase("Report For The Period : From Begining till today.", FontFactory.GetFont(FontFactory.COURIER_BOLD, 12, Font.BOLD)));
//                }
//                cll6.HorizontalAlignment = Element.ALIGN_RIGHT;
//                cll6.BorderWidth = 0;
//                cll6.Colspan = 2;

//                tbl.AddCell(cll6);


//                Cell cll7 = new Cell(new Phrase());



//                cll7.BorderWidth = 0;
//                cll7.Colspan = 3;
//                tbl.AddCell(cll7);

//                iTextSharp.text.Table tblfooter = new iTextSharp.text.Table(1);
//                tblfooter.BorderWidth = 0;
//                tblfooter.AutoFillEmptyCells = true;
//                tblfooter.Padding = 1;
//                tblfooter.Spacing = 1;
//                tblfooter.DefaultCellBorderWidth = 0;
//                tblfooter.WidthPercentage = 100;
//                Cell cllfooter = new Cell(new Phrase());
//                // first row
//                cllfooter = new Cell(new Phrase(@"
//            YOURS FAITHFULLY
//
//
//            (" + Session["AOName"].ToString() + @")
//            " + Session["AOAddress"].ToString(), FontFactory.GetFont(FontFactory.COURIER_BOLD, 18, Font.BOLD)));
//                cllfooter.HorizontalAlignment = Element.ALIGN_RIGHT;
//                cllfooter.VerticalAlignment = Element.ALIGN_TOP;
//                cllfooter.BorderWidth = 0;
//                tblfooter.AddCell(cllfooter);
//                HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
//                PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
//                pdfDoc.Open();
//                pdfDoc.Add(tbl);
//                htmlparser.Parse(sr);
//                pdfDoc.Add(tblfooter);
//                pdfDoc.Close();
//                Response.Write(pdfDoc);
//                HttpContext.Current.ApplicationInstance.CompleteRequest();

//               // grd_Payment.AllowPaging = true;
//                //GetRecords();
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

            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }



    protected void btn_Search_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : TO BIND THE SEARCH INPUTS LABLE AND TO CALL THE FUNCTION FOR FETCHING THE DATA AS PER USER INPUTS
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        if (txtToDate.Text != "" && txtToDate.Text != "")
        {
            lbl_FRMDT.Text = " " + txtFromDate.Text;
            lbl_TODT.Text = " " + txtToDate.Text;
        
        }
        else
        {
            lbl_FRMDT.Text = " All";
            lbl_TODT.Text = " All";
        
        }
        if (drpdwn_LabNames.SelectedItem.Value != "0")
        {
            lbl_LabName.Text = " " + drpdwn_LabNames.SelectedItem.Text;
            
        }
        else
        {
            lbl_LabName.Text = " All";
           
        }
        GetRecords();
    }
    protected void grd_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose : TO CALCULATE AND DISPLAY THE TOTAL AMOUNT IN GRIDVIEW FOOTER ROW
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by jitendra on May,2014.
        /// </summary>
       
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label AppID = (Label)e.Row.FindControl("lbl_APPID");
            HiddenField hdnPGNo = (HiddenField)e.Row.FindControl("hdnPGNo");
            HiddenField hdnPGFlag = (HiddenField)e.Row.FindControl("hdnPGFlag");
            HiddenField hdnAnalysisEnddt = (HiddenField)e.Row.FindControl("hdnAnalysisEnddt");
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["SampleDetails"])))
            {
                DataTable dt = new DataTable();
                DataTable dtDetail = (DataTable)ViewState["SampleDetails"];
                if (string.IsNullOrEmpty(Convert.ToString(ViewState["LabID"])))
                {
                    ViewState["LabID"] = "0";
                }
                DataRow[] foundrows;
                  DataTable dtrslt=new DataTable();
                if(hdnPGFlag.Value=="R")
                    foundrows = dtDetail.Select(" APPID = '" + AppID.Text + "' and LabID = '" + ViewState["LabID"].ToString() + "' and Flag ='" + hdnPGFlag.Value + "' and PGNumber ='" + hdnPGNo.Value + "' ");
                else
                    foundrows = dtDetail.Select(" APPID = '" + AppID.Text + "' and LabID = '" + ViewState["LabID"].ToString() + "' and Flag ='" + hdnPGFlag.Value + "' ");
                DataColumn dcRDS = new DataColumn("RDS");
                dt.Columns.Add(dcRDS);
                float Amount = float.Parse("0");
                for (int i = 0; i < foundrows.Length; i++)
                {
                    e.Row.Cells[3].Text = foundrows.Length.ToString();
                    dt.Rows.Add(foundrows[i]["RDS"].ToString());
                    DateTimeFormatInfo format = new DateTimeFormatInfo();
                    format.ShortDatePattern = "dd/MM/yyyy";
                    //DateTime dtt = Convert.ToDateTime(e.Row.Cells[9].Text, format);
                    DateTime dtt = Convert.ToDateTime(hdnAnalysisEnddt.Value, format);//******Added by Jitendra as on 17.11.2015
                    DateTime dtt1 = Convert.ToDateTime("01/06/2015", format);
                    //******Added by Jitendra as on 17.11.2015*******************************//
                     DateTime dtt2 = Convert.ToDateTime("15/11/2015", format);
                    //****************************End*******************************//
                  
                        if (dt.Rows[i]["RDS"].ToString() == "N")
                        {
                            Amount += float.Parse("5900.00");

                        }
                        else
                        {
                            Amount += float.Parse("14160.00");

                        }

                   
                  }
                e.Row.Cells[11].Text = Amount.ToString("0.00");
                //if (e.Row.Cells[5].Text == "SBI")
                //{
                //    //float Amount = float.Parse("0");
                //    float Amount = float.Parse(e.Row.Cells[9].Text);
                //    float TXTAmt = float.Parse("101.8");
                //    Amount = (Amount * 100) / TXTAmt;
                //    e.Row.Cells[9].Text = Amount.ToString("0.00");
                //}
                SumAmt += float.Parse(e.Row.Cells[11].Text);
                TotalSample += Convert.ToInt32(e.Row.Cells[3].Text);
                //for grand total
               // GrandAmt += float.Parse(e.Row.Cells[11].Text);
               // TotalNOSample += Convert.ToInt32(e.Row.Cells[3].Text);


             }
            e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            //e.Row.Cells[6].Attributes["style"] = "mso-number-format:\\@";
           }
            if (e.Row.RowType == DataControlRowType.Footer)
            {

                e.Row.Cells[0].Text = string.Empty;
                // e.Row.Cells[0].Font.Bold = true;
                //  e.Row.Cells[0].ColumnSpan = 3;
                //e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Text = "Total Sample";
                e.Row.Cells[2].Font.Bold = true;
                e.Row.Cells[3].Text = TotalSample.ToString();
                e.Row.Cells[3].Font.Bold = true;
                //e.Row.Cells[3].Visible = false;
                //e.Row.Cells[4].Visible = false;
                // e.Row.Cells[5].Visible = false;
                // e.Row.Cells[6].Visible = false;
                e.Row.Cells[9].Text = "Total Amount";
                e.Row.Cells[9].Font.Bold = true;
                e.Row.Cells[11].Text = SumAmt.ToString("0.00");
                e.Row.Cells[11].Font.Bold = true;
                
                   ////for grand total
                GrandAmt += float.Parse(SumAmt.ToString("0.00"));
                TotalNOSample += Convert.ToInt32(TotalSample.ToString());

            }
            if (!string.IsNullOrEmpty(Convert.ToString(GrandAmt)))
            {
                tblgrandtotal.Visible = true;
            }
            lblGrandAmt.Text = GrandAmt.ToString("0.00");
            lblNoofSample.Text = TotalNOSample.ToString();
        
    }
    protected void grd_Payment_DataBound(object sender, EventArgs e)
    {
        //GridView GV_Paymnt = (GridView)sender;
        //#region Merge Cell
        //for (int rowIndex = GV_Paymnt.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        //{
        //    GridViewRow gvRow = GV_Paymnt.Rows[rowIndex];
        //    GridViewRow gvPreviousRow = GV_Paymnt.Rows[rowIndex + 1];

        //    Label lbl_APPID = (Label)gvRow.FindControl("lbl_APPID");
        //    Label lbl_APPIDPrev = (Label)gvPreviousRow.FindControl("lbl_APPID");

        //    //Label lnkPrd = (Label)gvRow.FindControl("lblAppID");
        //    //Label lnkPrdPrev = (Label)gvPreviousRow.FindControl("lblAppID");


        //    if (lbl_APPID.Text == lbl_APPIDPrev.Text)
        //    {
        //        if (gvPreviousRow.Cells[0].RowSpan < 2)
        //        {
        //            gvRow.Cells[0].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
        //        }



        //        if (gvPreviousRow.Cells[1].RowSpan < 2)
        //        {
        //            gvRow.Cells[1].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
        //        }



        //        if (gvPreviousRow.Cells[2].RowSpan < 2)
        //        {
        //            gvRow.Cells[2].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[2].RowSpan = gvPreviousRow.Cells[2].RowSpan + 1;
        //        }



        //        if (gvPreviousRow.Cells[3].RowSpan < 2)
        //        {
        //            gvRow.Cells[3].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[3].RowSpan = gvPreviousRow.Cells[3].RowSpan + 1;
        //        }




        //        if (gvPreviousRow.Cells[4].RowSpan < 2)
        //        {
        //            gvRow.Cells[4].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;
        //        }



        //        if (gvPreviousRow.Cells[5].RowSpan < 2)
        //        {
        //            gvRow.Cells[5].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[5].RowSpan = gvPreviousRow.Cells[5].RowSpan + 1;
        //        }


        //        if (gvPreviousRow.Cells[6].RowSpan < 2)
        //        {
        //            gvRow.Cells[6].RowSpan = 2;
        //            if (gvRow.Cells[6].Text != gvPreviousRow.Cells[6].Text)
        //            {
        //                Lab += gvRow.Cells[6].Text + ", " + gvPreviousRow.Cells[6].Text;
        //            }
        //            else
        //            {
        //                Lab = gvRow.Cells[6].Text;
        //            }
        //        }
        //        else
        //        {
        //            gvRow.Cells[6].RowSpan = gvPreviousRow.Cells[6].RowSpan + 1;
        //            Lab = gvRow.Cells[6].Text;
        //        }

        //        if (gvPreviousRow.Cells[7].RowSpan < 2)
        //        {
        //            gvRow.Cells[7].RowSpan = 2;
        //        }
        //        else
        //        {
        //            gvRow.Cells[7].RowSpan = gvPreviousRow.Cells[7].RowSpan + 1;
        //        }

        //        if (gvPreviousRow.Cells[8].RowSpan < 2)
        //        {
        //            gvRow.Cells[8].RowSpan = 2;
        //            if (gvRow.Cells[8].Text != gvPreviousRow.Cells[8].Text)
        //            {
        //                DDNmbr += gvRow.Cells[8].Text + ", " + gvPreviousRow.Cells[8].Text + ", ";
        //            }
        //            else
        //            {
        //                DDNmbr += gvRow.Cells[8].Text;
        //            }
        //        }
        //        else
        //        {
        //            gvRow.Cells[8].RowSpan = gvPreviousRow.Cells[8].RowSpan + 1;
        //            if (gvRow.Cells[8].Text != gvPreviousRow.Cells[8].Text)
        //            {
        //                DDNmbr += gvRow.Cells[8].Text;
        //            }
        //            //gvRow.Cells[8].Text += gvRow.Cells[8].Text + ", ";
        //        }

        //        //if (gvPreviousRow.Cells[9].RowSpan < 2)
        //        //{
        //        //    gvRow.Cells[9].RowSpan = 2;
        //        //}
        //        //else
        //        //{
        //        //    gvRow.Cells[9].RowSpan = gvPreviousRow.Cells[9].RowSpan + 1;
        //        //}


        //        //if (gvPreviousRow.Cells[10].RowSpan < 2)
        //        //{
        //        //    gvRow.Cells[10].RowSpan = 2;
        //        //}
        //        //else
        //        //{
        //        //    gvRow.Cells[10].RowSpan = gvPreviousRow.Cells[10].RowSpan + 1;
        //        //}
        //        gvPreviousRow.Cells[0].Visible = false;
        //        gvPreviousRow.Cells[1].Visible = false;
        //        gvPreviousRow.Cells[2].Visible = false;
        //        gvPreviousRow.Cells[3].Visible = false;
        //        gvPreviousRow.Cells[4].Visible = false;
        //        gvPreviousRow.Cells[5].Visible = false;
        //        gvPreviousRow.Cells[6].Visible = false;
        //        gvPreviousRow.Cells[7].Visible = false;
        //        gvPreviousRow.Cells[8].Visible = false;
        //        //gvPreviousRow.Cells[9].Visible = false;
        //        //gvPreviousRow.Cells[10].Visible = false;
        //       // gvRow.Cells[8].Text = DDNmbr;
        //        gvRow.Cells[6].Text = Lab;
        //    }
        //    else
        //    {
        //        DDNmbr = "";
        //        Lab = "";
        //    }

        //    //if (lnkPrd.Text == lnkPrdPrev.Text)
        //    //{
        //    //    if (gvPreviousRow.Cells[1].RowSpan < 2)
        //    //    {
        //    //        gvRow.Cells[1].RowSpan = 2;
        //    //    }
        //    //    else
        //    //    {
        //    //        gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
        //    //    }
        //    //    gvPreviousRow.Cells[1].Visible = false;
        //    //}
        //}
        //#endregion
    }
    protected void rdlstPayCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowPayOption();
    }
    void ShowPayOption()
    {
        if (Convert.ToInt32(rdlstPayCategory.SelectedValue) > 0)
        {
            if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 1)
            {
                trPayType.Visible = true;
                lblPtype.Text = "Online";
                lblPtype1.Text = "Online";
                if (Convert.ToInt32(rdlstPayType.SelectedValue) == 1)
                {
                    lblPGateway.Text = "Bank of Baroda";
                    lblPGateway1.Text = "BOB";
                }
                if (Convert.ToInt32(rdlstPayType.SelectedValue) == 2)
                {
                    lblPGateway.Text = "State Bank of India";
                    lblPGateway1.Text = "State Bank of India";
                }
                if (Convert.ToInt32(rdlstPayType.SelectedValue) == 3)
                {
                    lblPGateway.Text = "All";
                    lblPGateway1.Text = "All";
                }
            }
            else
            {
                trPayType.Visible = false;
            }
            if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 2)
            {
                lblPtype.Text = "Demand Draft";
                lblPtype1.Text = "Demand Draft";
                rdlstPayType.SelectedValue = "3";
            }
            if (Convert.ToInt32(rdlstPayCategory.SelectedValue) == 3)
            {
                lblPtype.Text = "Both";
                lblPtype1.Text = "Both";
                rdlstPayType.SelectedValue = "3";
            }


        }
    }
    protected void dtlstLab_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["Details"])))
            {
                Label lblLab = (Label)e.Item.FindControl("lblLab");
                HiddenField hdnlabId = e.Item.FindControl("hdnlabId") as HiddenField;
                GridView grd_Payment = (GridView)e.Item.FindControl("grd_Payment");
         

                DataTable dt = new DataTable();
                DataTable dtDetail = (DataTable)ViewState["Details"];
                ViewState["LabID"] = hdnlabId.Value;
                DataRow[] foundrows = dtDetail.Select(" LabID = '" + hdnlabId.Value + "' ");
                DataColumn dcAppID = new DataColumn("APPID");
                dt.Columns.Add(dcAppID);

                DataColumn dcCHA = new DataColumn("CHA");
                dt.Columns.Add(dcCHA);


                DataColumn dcPDT = new DataColumn("PDT");
                dt.Columns.Add(dcPDT);

                DataColumn dcPGNumber = new DataColumn("PGNumber");
                dt.Columns.Add(dcPGNumber);

                DataColumn dcBNK = new DataColumn("BNK");
                dt.Columns.Add(dcBNK);

                DataColumn dcBRNCH = new DataColumn("BRNCH");
                dt.Columns.Add(dcBRNCH);

                DataColumn dcLBN = new DataColumn("LBN");
                dt.Columns.Add(dcLBN);

                DataColumn dcSMPL = new DataColumn("SMPL");
                dt.Columns.Add(dcSMPL);

                DataColumn dcDDN = new DataColumn("DDN");
                dt.Columns.Add(dcDDN);

                DataColumn dcDDT = new DataColumn("DDT");
                dt.Columns.Add(dcDDT);

                DataColumn AMT = new DataColumn("AMT");
                dt.Columns.Add(AMT);
                DataColumn AMT1 = new DataColumn("AMT1");
                dt.Columns.Add(AMT1);

                DataColumn SamDate = new DataColumn("SamDate");
                dt.Columns.Add(SamDate);

                DataColumn Flag = new DataColumn("Flag");
                dt.Columns.Add(Flag);

                DataColumn AnalysisEndDate = new DataColumn("AnalysisEndDate");
                dt.Columns.Add(AnalysisEndDate);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["APPID"].ToString(), foundrows[i]["CHA"].ToString(), foundrows[i]["PDT"].ToString(),
                    foundrows[i]["PGNumber"].ToString(), foundrows[i]["BNK"].ToString(), foundrows[i]["BRNCH"].ToString(), foundrows[i]["LBN"].ToString(),
                    foundrows[i]["SMPL"].ToString(), foundrows[i]["DDN"].ToString(), foundrows[i]["DDT"].ToString(), foundrows[i]["AMT"].ToString(), foundrows[i]["AMT1"].ToString()
                    , foundrows[i]["SamDate"].ToString(), foundrows[i]["Flag"].ToString(), foundrows[i]["AnalysisEndDate"].ToString()
                   );
                }
                SumAmt = float.Parse("0");
                TotalSample = 0;
                grd_Payment.DataSource = dt;
                grd_Payment.DataBind();
                grd_Payment.Columns[7].Visible = false;
             
              
            }
        }
    }
    bool ValidateDate()
    {
        bool flag = true;

        if (txtFromDate.Text == "")
        {
            flag = false;

            spnfrmdt.Visible = true;
            lblfrmdt.Text = "Please Select From date.";
        }
        else
        {
            spnfrmdt.Visible = false;
        }
        if (txtToDate.Text == "")
        {
            flag = false;
            spnTodt.Visible = true;
            lblTodt.Text = "Please Select To date.";
        }
        else
        {
            spnTodt.Visible = false;
        }
        return flag;
    }

    void ExportTOExcel()
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            dvHeader.Visible = true;
            dvSummary.Visible = true;
            dvSummary1.Visible = true;
            dvSummary2.Visible = true;
            PrepareGridViewForExport(dtlstLab);
            //string Code = Session["RegionCode"].ToString();
            //Response.Write(Code);
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('" + Code.ToString() + "');", true);
            Response.ClearContent();
            string attachment = "attachment; filename=SummaryReport.xls";
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            //string style = @"<style>.TD{mso-number-format:\@;}</style> ";
            //Response.Write(style);
            //Response.Write("<b>Region : </b>" + Code.ToString());
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            divexport.RenderControl(htw);
           
            System.Text.StringBuilder sbResponseString = new System.Text.StringBuilder();
            sbResponseString.Append("<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:xlExcel8\" xmlns=\"http://www.w3.org/TR/REC-html40\"> <head><style> table { mso-number-format:'0'; } </style></head> <body>");
            sbResponseString.Append(sw + "</body></html>");
            Response.Write(sbResponseString.ToString());
            Response.End();
        }
        catch (System.Threading.ThreadAbortException Ex)
        {
            string ErrMsg = Ex.Message.ToString();
            //excclient.Insert_Exception(Ex.Message, "ImgExcel_Click", "LicenseReport/CentralStatusReport.aspx");
        }
        finally
        {
           // CF.WCFProxyHandlingContracts(excclient);
            CF = null;
        }
    }
    private void PrepareGridViewForExport(Control gv)
    {
        Literal l = new Literal();
        for (int i = 0; i < gv.Controls.Count; i++)
        {
            if ((null != htControls[gv.Controls[i].GetType().Name]) || (null != htControls[gv.Controls[i].GetType().BaseType.Name]))
            {
               // l.Text = GetControlPropertyValue(gv.Controls[i]);
                gv.Controls.Remove(gv.Controls[i]);
                gv.Controls.AddAt(i, l);
            }
            if (gv.Controls[i].HasControls())
            {
                PrepareGridViewForExport(gv.Controls[i]);
            }
        }
    }

    private string GetControlPropertyValue(Control control)
    {
        Type controlType = control.GetType();
        string strControlType = controlType.Name;
        string strReturn = "Error";
        bool bReturn;

        PropertyInfo[] ctrlProps = controlType.GetProperties();
        string ExcelPropertyName = (string)htControls[strControlType];
        if (ExcelPropertyName == null)
        {
            ExcelPropertyName = (string)htControls[control.GetType().BaseType.Name];
            if (ExcelPropertyName == null)
                return strReturn;
        }
        foreach (PropertyInfo ctrlProp in ctrlProps)
        {
            if (ctrlProp.Name == ExcelPropertyName && ctrlProp.PropertyType == typeof(String))
            {
                try
                {
                    strReturn = (string)ctrlProp.GetValue(control, null);
                    break;
                }
                catch
                {
                    strReturn = "";
                }
            }
            if (ctrlProp.Name == ExcelPropertyName && ctrlProp.PropertyType == typeof(bool))
            {
                try
                {
                    bReturn = (bool)ctrlProp.GetValue(control, null);
                    strReturn = bReturn ? "True" : "False";
                    break;
                }
                catch
                {
                    strReturn = "Error";
                }
            }
            if (ctrlProp.Name == ExcelPropertyName && ctrlProp.PropertyType == typeof(System.Web.UI.WebControls.ListItem))
            {
                try
                {
                    strReturn = ((System.Web.UI.WebControls.ListItem)(ctrlProp.GetValue(control, null))).Text;
                    break;
                }
                catch
                {
                    strReturn = "";
                }
            }
        }
        return strReturn;
    }
   
}

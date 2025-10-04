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
using FSSAI_ImportLogin;
using FSSAI_Support;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Data.SqlClient;
using RKLib.ExportData;
using Microsoft.Office.Interop.Excel;


public partial class Support_MISReport : System.Web.UI.Page
{
    DataSet ds;
    float sum;
    string AOID = string.Empty;
    string DDNmbr = string.Empty;
    string Lab = string.Empty;
    Hashtable htControls = new Hashtable();
    SqlConnection conn;
    SqlCommand cmd;
    SqlDataAdapter adop;
    EMitraEncryption EMEncry = new EMitraEncryption();
    string ConnString = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
  
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    public Support_MISReport()
    {

        //     TODO: Add constructor logic here

        ConnString = EMEncry.Decrypt(ConnString);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            //if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "SUP")
            //{
            //    Response.Redirect("~/error.htm");
            //}
            conn = new SqlConnection(ConnString);

            if (!IsPostBack)
            {
                txtCFS.Visible = false;
                BindReportType();
                lblTotalRecord.Text = "0";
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

    }
   

    void BindReportType()
    {
        /// <summary>
        /// Purpose : TO BIND THE LABORATORY NAME LIST IN TO THE DROP DOWN
        /// Created by : FICS Development Team
        /// Created on : 24 Sep,2014
        /// 
        /// Change History : Comments added by jitendra on Sep,2014.
        /// </summary>
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            
            conn.Open();
            cmd = new SqlCommand("Miscellaneous_Report", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Qtype", 1);
            adop = new SqlDataAdapter(cmd);
            adop.Fill(ds);
            conn.Close();
            
            //client.Open();
            //ds = client.BindReportType();
            //client.Close();
            drpdwn_RptType.DataSource = ds.Tables[0];
            drpdwn_RptType.DataTextField = "RptName";
            drpdwn_RptType.DataValueField = "RptType";
            drpdwn_RptType.DataBind();
            drpdwn_RptType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-Select Report Type-", "0"));
            //Bind Port
            lst_Port.DataSource = ds.Tables[1];
            lst_Port.DataTextField = "port_name";
            lst_Port.DataValueField = "port_id";
            lst_Port.DataBind();
            lst_Port.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-All-", "0"));
       
            //Bind HSCode
            lst_HSCode.DataSource = ds.Tables[3];
            lst_HSCode.DataTextField = "HSCODE";
            lst_HSCode.DataValueField = "ID";
            lst_HSCode.DataBind();
            lst_HSCode.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-All-", "0"));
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
    

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }


    protected void btn_Search_Click(object sender, EventArgs e)
    {
        GetRecords();

    }
    void GetRecords()
    {
        /// <summary>
        /// Purpose : TO MIS Report
        /// Created by : FICS Development Team
        /// Created on : 24 Sep,2014
        /// 
        /// Change History : Comments added by Jitendra on Sep,2014.
        /// </summary>
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            if (ValidateDate())
            {
                //Get Selected HSCode

          string HSCode = "",NOCVal="",PortID = "";
         
         if (lst_HSCode.SelectedIndex >= 0)
         {
             int count = 1;
             foreach (System.Web.UI.WebControls.ListItem dr in lst_HSCode.Items)
             {
                 if (dr.Selected == true)
                 {
                     if (dr.Text != "-All-")
                     {
                         if (count == 1)
                         {
                             if (HSCode == "")
                                 HSCode = HSCode + " and CD.HSCode in ('" + dr.Text + "'";
                             else
                                 HSCode = "CD.HSCode='" + dr.Text + "'";
                             count = count + 1;
                         }
                         else
                         {
                             if (HSCode != "")
                                 HSCode = HSCode + ",'" + dr.Text + "'";
                             else
                                 HSCode = "CD.HSCode='" + dr.Text + "'";

                         }
                     }
                 }

             }
             if (HSCode != "")
             HSCode = HSCode + ")";
            
                
         }
         if (lst_Port.SelectedIndex >= 0)
         {
             int count = 1;
             foreach (System.Web.UI.WebControls.ListItem dr in lst_Port.Items)
             {
                 if (dr.Selected == true)
                 {
                     if (dr.Text != "-All-")
                     {
                         if (count == 1)
                         {
                             if (PortID == "")
                                 PortID = PortID + " and cm.PortofEntry in ('" + dr.Value + "'";
                             else
                                 PortID = "cm.PortofEntry='" + dr.Value + "'";
                             count = count + 1;
                         }
                         else
                         {
                             if (PortID != "")
                                 PortID = PortID + ",'" + dr.Value + "'";
                             else
                                 PortID = "cm.PortofEntry='" + dr.Value + "'";

                         }
                     }
                 }

             }
             if (PortID!="")
             PortID = PortID + ")";
            
         }
         if (chkNOC.Checked == true)
             NOCVal = "1";
         else
             NOCVal = "2";

                
               // conn = new SqlConnection(ConfigurationManager.AppSettings["MyConnectionString"].ToString());
                conn.Open();
                cmd = new SqlCommand("Miscellaneous_Report", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Qtype",2);
                cmd.Parameters.AddWithValue("@FromDate", hdnFrmDt.Value);
                cmd.Parameters.AddWithValue("@ToDate", hdnToDt.Value);
                cmd.Parameters.AddWithValue("@RptType", drpdwn_RptType.SelectedValue);
                cmd.Parameters.AddWithValue("@PortID",PortID.ToString());
                cmd.Parameters.AddWithValue("@REQDATE", hdn_DtType.Value);
                
                cmd.Parameters.AddWithValue("@PRODUCT", txtPrd.Text.Trim());
                cmd.Parameters.AddWithValue("@HSCODE", HSCode.ToString());
                cmd.Parameters.AddWithValue("@CFSlIKE",rdlstCFS.SelectedValue);
                cmd.Parameters.AddWithValue("@CFSVAL", txtCFS.Text.Trim());
                cmd.Parameters.AddWithValue("@NOC", NOCVal); 
                adop = new SqlDataAdapter(cmd);
                adop.Fill(ds);
                conn.Close();
                Session["Records"] = ds.Tables[0];
                if (ds.Tables[0].Rows.Count > 0)
                {
                   
                    System.Data.DataTable dt = ds.Tables[0];
                   // dt.Columns.Remove("CreatedOn");
                    //dt.Columns.Remove("SampleCollectionDate");
                    //dt.Columns.Remove("NOCDate");
                    //dt.Columns.Remove("inspectionDate");
                   // dt.Columns.Remove("DateofDispatch");
                    grd_Report.DataSource = dt;
                    grd_Report.DataBind();
                    lnk_Export.Visible = true;
                    lblTotalRecord.Text = dt.Rows.Count.ToString();
                    //lblTotalRecord.Text = grd_Report.Rows.Count.ToString();
                }
                else
                {
                    lblTotalRecord.Text = "0";
                    grd_Report.DataBind();
                    lnk_Export.Visible =false;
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
            ds.Dispose();
            ds = null;
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    
  
  
     bool ValidateDate()
    {
        bool flag = true;

        if (txtFromDate.Text == "")
        {
            
            //txtFromDate.Text = "01/01/2013";
            hdnFrmDt.Value = "01/01/2013";
        }
        else
        {
            hdnFrmDt.Value = txtFromDate.Text;
        }

        //else
        //{
        //    spnfrmdt.Visible = false;
        //}
        if (txtToDate.Text == "")
        {
           
           // txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            hdnToDt.Value = DateTime.Now.ToString("dd/MM/yyyy");
        }
        else
        {
            hdnToDt.Value = txtToDate.Text;
        }
        if (rdlstCFS.SelectedValue =="1" || rdlstCFS.SelectedValue == "2")
        {
            if (txtCFS.Text == "")
            {
                flag = false;
                SpnCFS.Visible = true;
                lblCFS.Text = "Please enter CFS value.";
                txtCFS.Focus();
            }
            else
            {
                SpnCFS.Visible = false;
            }
        }
        return flag;
    }



     protected void lst_HSCode_SelectedIndexChanged(object sender, EventArgs e)
     {
         string SelectedVal = "";
         if (lst_HSCode.SelectedIndex >= 0)
         {
            foreach (System.Web.UI.WebControls.ListItem dr in lst_HSCode.Items)
             {
                 if (dr.Selected == true)
                 {
                     if (SelectedVal == "")
                         SelectedVal = dr.Text;
                     else
                         SelectedVal = SelectedVal + "," + dr.Text;
                         txtHSCode.Text = SelectedVal.ToString();
                 }
             }
         }

     }
     protected void rdlstCFS_SelectedIndexChanged(object sender, EventArgs e)
     {
         if (Convert.ToInt32(rdlstCFS.SelectedValue) > 0)
         {
             txtCFS.Visible = true;
         }
         else
         {
             txtCFS.Visible = false;
             SpnCFS.Visible = false;
         }
     }
     protected void lnk_PDF_Click(object sender, EventArgs e)
     {
         /// <summary>
         /// Purpose : TO EXPORT THE GRIDVIEW RESULTS TO A PDF FILE
         /// Created by : FICS Development Team
         /// Created on : OCT 2014
         /// 
         /// Change History : Comments added by Jitendra on OCT,2014.
         /// </summary>
         FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
         CommonFunctions CF = new CommonFunctions();
       //  GetRecords();
         try
         {
            //ExportTOExcel();
            //ExportExcel();
           //ExportDataSetToExcel();
           //expexcel();
            GenerateExcel();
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

     void ExportTOExcel()
     {
         string attachment = "attachment; filename=Export.xls";
         Response.ClearContent();
         Response.AddHeader("content-disposition", attachment);
         Response.ContentType = "application/ms-excel";
         StringWriter sw = new StringWriter();
         HtmlTextWriter htw = new HtmlTextWriter(sw);
         // Create a form to contain the grid
         HtmlForm frm = new HtmlForm();
         grd_Report.Parent.Controls.Add(frm);
         frm.Attributes["runat"] = "server";
         frm.Controls.Add(grd_Report);
         frm.RenderControl(htw);

         //GridView1.RenderControl(htw);
         Response.Write(sw.ToString());
         Response.End();

         //**********New Code**********************//

         //Response.Clear();
         //Response.Buffer = true;
         //Response.ClearContent();
         //Response.ClearHeaders();
         //Response.Charset = "";
         //string FileName = "Vithal" + DateTime.Now + ".xls";
         //StringWriter strwritter = new StringWriter();
         //HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
         //Response.Cache.SetCacheability(HttpCacheability.NoCache);
         //Response.ContentType = "application/vnd.ms-excel";
         //Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
         //grd_Report.GridLines = GridLines.Both;
         //grd_Report.HeaderStyle.Font.Bold = true;
         //grd_Report.RenderControl(htmltextwrtter);
         //Response.Write(strwritter.ToString());
         //Response.End();
         
   

     }
     //void ExportTOExcel()
     //{
     //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
     //    CommonFunctions CF = new CommonFunctions();
     //    try
     //    {
     //        //dvHeader.Visible = true;
     //        //dvSummary.Visible = true;
     //        //dvSummary1.Visible = true;
     //        //dvSummary2.Visible = true;
     //        PrepareGridViewForExport(grd_Report);
     //        //string Code = Session["RegionCode"].ToString();
     //        //Response.Write(Code);
     //        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('" + Code.ToString() + "');", true);
     //        Response.ClearContent();
     //        string attachment = "attachment; filename=SummaryReport.xls";
     //        Response.AddHeader("content-disposition", attachment);
     //        Response.ContentType = "application/ms-excel";
     //        //string style = @"<style>.TD{mso-number-format:\@;}</style> ";
     //        //Response.Write(style);
     //        //Response.Write("<b>Region : </b>" + Code.ToString());
     //        StringWriter sw = new StringWriter();
     //        HtmlTextWriter htw = new HtmlTextWriter(sw);
     //        divexport.RenderControl(htw);

     //        System.Text.StringBuilder sbResponseString = new System.Text.StringBuilder();
     //        sbResponseString.Append("<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:xlExcel8\" xmlns=\"http://www.w3.org/TR/REC-html40\"> <head><style> table { mso-number-format:'0'; } </style></head> <body>");
     //        sbResponseString.Append(sw + "</body></html>");
     //        Response.Write(sbResponseString.ToString());
     //        Response.End();
     //    }
     //    catch (System.Threading.ThreadAbortException Ex)
     //    {
     //        string ErrMsg = Ex.Message.ToString();
     //        //excclient.Insert_Exception(Ex.Message, "ImgExcel_Click", "LicenseReport/CentralStatusReport.aspx");
     //    }
     //    finally
     //    {
     //        // CF.WCFProxyHandlingContracts(excclient);
     //        CF = null;
     //    }
     //}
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

     protected void drpdwn_RptType_SelectedIndexChanged(object sender, EventArgs e)
     {
         if (drpdwn_RptType.SelectedIndex > 0)
         {

             FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
             CommonFunctions CF = new CommonFunctions();
             DataSet ds = new DataSet();
             conn.Open();
             cmd = new SqlCommand("Miscellaneous_Report", conn);
             cmd.CommandType = CommandType.StoredProcedure;
             cmd.Parameters.AddWithValue("@Qtype", 3);
             cmd.Parameters.AddWithValue("@RptType", drpdwn_RptType.SelectedValue);
             adop = new SqlDataAdapter(cmd);
             adop.Fill(ds);
             conn.Close();

             if (ds.Tables[0].Rows.Count > 0)
             {
                 //Bind date type
                 drpdwn_DtType.DataSource = ds.Tables[0];
                 drpdwn_DtType.DataTextField = "ReqDtType";
                 drpdwn_DtType.DataValueField = "ReqDtID";
                 drpdwn_DtType.DataBind();
                 //drpdwn_DtType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-Select Date Type-", "0"));
                 //drpdwn_DtType.SelectedValue = ds.Tables[0].Rows[0]["ReqDtID"].ToString();
                 hdn_DtType.Value = ds.Tables[0].Rows[0]["ReqDtID"].ToString();

             }
             if (drpdwn_RptType.SelectedValue == "7")
             {
                 trnoc.Visible = false;
             }
             else
                 trnoc.Visible = true;

         }
         else
         {
             drpdwn_DtType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-Select Date Type-", "0"));
             drpdwn_DtType.SelectedValue = "0";
         }
     }
     private void ExportDataSetToExcel()
     {
         DataSet dsw = new DataSet();
         System.Data.DataTable dtnew = (System.Data.DataTable)Session["Records"];
        // dsw.Tables.Add(dtnew);


         //Creae an Excel application instance
         Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();

         //Create an Excel workbook instance and open it from the predefined location
         Microsoft.Office.Interop.Excel.Workbook excelWorkBook = excelApp.Workbooks.Open(@"D:\Org.xlsx","","","","","","","","","","","","","","");
       
         //foreach (System.Data.DataTable table in ds.Tables)
        // {
             //Add a new worksheet to workbook with the Datatable name

             Microsoft.Office.Interop.Excel.Worksheet excelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)excelWorkBook.Sheets.Add("","","","");
             excelWorkSheet.Name = "dtnew";
           
             for (int i = 1; i < dtnew.Columns.Count + 1; i++)
             {
                 excelWorkSheet.Cells[1, i] = dtnew.Columns[i - 1].ColumnName;
             }

             for (int j = 0; j < dtnew.Rows.Count; j++)
             {
                 for (int k = 0; k < dtnew.Columns.Count; k++)
                 {
                     excelWorkSheet.Cells[j + 2, k + 1] = dtnew.Rows[j].ItemArray[k].ToString();
                 }
             }
         //}
        
         excelWorkBook.Save();
         //excelWorkBook.Close();
         excelApp.Quit();

     }
     public void expexcel()
     {

            System.Data.DataTable table = ((System.Data.DataTable)Session["Records"]).Copy();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");
   
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            //sets font
            HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            HttpContext.Current.Response.Write("<BR><BR><BR>");
            //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " + 
            "borderColor='#000000' cellSpacing='0' cellPadding='0' " + 
            "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            int columnscount = table.Columns.Count;

            for (int j = 0; j < columnscount; j++)
            {      //write in new column
            HttpContext.Current.Response.Write("<Td>");
            //Get column headers  and make it as bold in excel columns
            HttpContext.Current.Response.Write("<B>");
            HttpContext.Current.Response.Write(table.Columns[j].ToString());
            HttpContext.Current.Response.Write("</B>");
            HttpContext.Current.Response.Write("</Td>");
            }
            HttpContext.Current.Response.Write("</TR>");
            int count = 0;
            foreach (DataRow row in table.Rows)
            {//write in new row
                count =count+1;
            HttpContext.Current.Response.Write("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
            HttpContext.Current.Response.Write("<Td>");
            HttpContext.Current.Response.Write(row[i].ToString());
            HttpContext.Current.Response.Write("</Td>");
            }

            HttpContext.Current.Response.Write("</TR>");
            }

            int ii=count;
            HttpContext.Current.Response.Write("</Table>");
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();

     }

     public void ExportExcel()
     {
         DataSet ds = new DataSet();
         try
         {
   
            // Get the datatable to export
             System.Data.DataTable dtcaste = ((System.Data.DataTable)Session["Records"]).Copy();

             // Specify the column list and headers to export
             //Remarks_columns as [Type of Lists],count_excat_match as [Number of Caste name matches], total_number_populations as [Population under the Caste]
             //int[] iColumns = { 0, 1 };
             //string[] sHeaders = {"ConsignmentID"
             //      ,"RECEIVED_ON"
             //        };
             // Export the details of specified columns with specified headers to CSV
             int[] iColumns = new int[dtcaste.Columns.Count];
             for (int i = 0; i < dtcaste.Columns.Count; i++)
             {
                 iColumns[i] = Convert.ToInt32(i);
             }


             string[] sHeaders = dtcaste.Columns.Cast<DataColumn>()
                                 .Select(x => x.ColumnName)
                                 .ToArray();  
             RKLib.ExportData.Export objExport = new RKLib.ExportData.Export();
             objExport.ExportDetails(dtcaste, iColumns, sHeaders, Export.ExportFormat.Excel, "Appeal Report" + ".xls");
         }
         catch (Exception ex)
         {
         }
         finally
         {
             ds.Dispose();
         }

     }

     void GenerateExcel()
     {
        #region Dynamic Grid for Excel
         ds = new DataSet();
         GridView GVExcel = new GridView();
         GVExcel.AutoGenerateColumns = true;
         BoundField CL = new BoundField();
         System.Data.DataTable dtcaste = ((System.Data.DataTable)Session["Records"]).Copy();
         //for (int i = 0; i < dtcaste.Columns.Count; i++)
         //{
         //CL = new BoundField();
         //CL.HeaderText = dtcaste.Columns[i].ToString();
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(i, CL);
         //}


         //CL = new BoundField();
         //CL.HeaderText = "Sl. No.";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(0, CL);

         //CL = new BoundField();
         //CL.DataField = "OSDate1";
         //CL.HeaderText = "Online Submitted Date";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(1, CL);

         //CL = new BoundField();
         //CL.DataField = "Company";
         //CL.HeaderText = "Name of FBO/Company";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(2, CL);

         //CL = new BoundField();
         //CL.DataField = "Region";
         //CL.HeaderText = "State";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(3, CL);

         //CL = new BoundField();
         //CL.DataField = "State";
         //CL.HeaderText = "District";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(4, CL);

         //if ((rdoLicense.SelectedValue == "C" || rdoLicense.SelectedValue == "P") && (ddlAppProcess.SelectedValue == "22" || ddlAppProcess.SelectedValue == "23" || ddlAppProcess.SelectedValue == "24" || ddlAppProcess.SelectedValue == "25"))
         //{
         //    CL = new BoundField();
         //    CL.DataField = "License";
         //    CL.HeaderText = "License No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}
         //else if (rdoLicense.SelectedValue == "C" || rdoLicense.SelectedValue == "P")
         //{
         //    CL = new BoundField();
         //    CL.DataField = "REFID";
         //    CL.HeaderText = "Reference No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}
         //if (rdoLicense.SelectedValue == "S" && (ddlAppProcess.SelectedValue == "18" || ddlAppProcess.SelectedValue == "19" || ddlAppProcess.SelectedValue == "20" || ddlAppProcess.SelectedValue == "21"))
         //{
         //    CL = new BoundField();
         //    CL.DataField = "License";
         //    CL.HeaderText = "License No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}
         //else if (rdoLicense.SelectedValue == "S")
         //{
         //    CL = new BoundField();
         //    CL.DataField = "REFID";
         //    CL.HeaderText = "Reference No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}
         //if (rdoLicense.SelectedValue == "R" && (ddlAppProcess.SelectedValue == "4" || ddlAppProcess.SelectedValue == "5" || ddlAppProcess.SelectedValue == "6" || ddlAppProcess.SelectedValue == "26"))
         //{
         //    CL = new BoundField();
         //    CL.DataField = "License";
         //    CL.HeaderText = "License No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}
         //else if (rdoLicense.SelectedValue == "R")
         //{
         //    CL = new BoundField();
         //    CL.DataField = "REFID";
         //    CL.HeaderText = "Reference No.";
         //    CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //    CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //    GVExcel.Columns.Insert(5, CL);
         //}


         //CL = new BoundField();
         //CL.DataField = "Status";
         //CL.HeaderText = "Application Status";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(6, CL);

         //CL = new BoundField();
         //CL.DataField = "MODBY";
         //CL.HeaderText = "Modification Sent By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(7, CL);

         //CL = new BoundField();
         //CL.DataField = "MODON";
         //CL.HeaderText = "Modification Sent On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(8, CL);

         //CL = new BoundField();
         //CL.DataField = "CANON";
         //CL.HeaderText = "Cancelled On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(9, CL);

         //CL = new BoundField();
         //CL.DataField = "PHYBY";
         //CL.HeaderText = "Physically Received By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(10, CL);

         //CL = new BoundField();
         //CL.DataField = "PHYON";
         //CL.HeaderText = "Physically Received On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(11, CL);

         //CL = new BoundField();
         //CL.DataField = "PMT";
         //CL.HeaderText = "Payment Mode";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(12, CL);

         //CL = new BoundField();
         //CL.DataField = "CLARBY";
         //CL.HeaderText = "Clarification Sent By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(13, CL);

         //CL = new BoundField();
         //CL.DataField = "CLARON";
         //CL.HeaderText = "Clarification Sent On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(14, CL);

         //CL = new BoundField();
         //CL.DataField = "REJBY";
         //CL.HeaderText = "Rejected By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(15, CL);

         //CL = new BoundField();
         //CL.DataField = "REJON";
         //CL.HeaderText = "Rejected On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(16, CL);

         //CL = new BoundField();
         //CL.DataField = "ACCBY";
         //CL.HeaderText = "Accepted By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(17, CL);

         //CL = new BoundField();
         //CL.DataField = "ACCON";
         //CL.HeaderText = "Accepted On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(18, CL);

         //CL = new BoundField();
         //CL.DataField = "FSOASS";
         //CL.HeaderText = "FSO Assigned";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(19, CL);

         //CL = new BoundField();
         //CL.DataField = "FSOASSON";
         //CL.HeaderText = "FSO Assigned On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(20, CL);

         //CL = new BoundField();
         //CL.DataField = "INSBY";
         //CL.HeaderText = "Inspected By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(21, CL);

         //CL = new BoundField();
         //CL.DataField = "INSON";
         //CL.HeaderText = "Inspected On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(22, CL);

         //CL = new BoundField();
         //CL.DataField = "LICBY";
         //CL.HeaderText = "License Issued By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(23, CL);

         //CL = new BoundField();
         //CL.DataField = "LICON";
         //CL.HeaderText = "License Issued On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(24, CL);

         //CL = new BoundField();
         //CL.DataField = "LICCANBY";
         //CL.HeaderText = "License Cancelled By";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(25, CL);

         //CL = new BoundField();
         //CL.DataField = "LICCANON";
         //CL.HeaderText = "License Cancelled On";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(26, CL);

         //CL = new BoundField();
         //CL.DataField = "LICVDUPTO";
         //CL.HeaderText = "License Valid Upto";
         //CL.DataFormatString = "{0:dd/MM/yyyy}";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(27, CL);

         //CL = new BoundField();
         //CL.DataField = "LICTIMETAKEN";
         //CL.HeaderText = "Total Time Taken For License Generation (In Days)";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(28, CL);

         //CL = new BoundField();
         //CL.DataField = "REMARKS";
         //CL.HeaderText = "Remarks";
         //CL.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
         //CL.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
         //GVExcel.Columns.Insert(29, CL);
         #endregion

         try
         {

             if (dtcaste.Rows.Count > 0)
             {
                 string attachment = "attachment; filename=MIS_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xls";
                 Response.ClearContent();
                
                 Response.AddHeader("content-disposition", attachment);
                 Response.ContentType = "application/ms-excel";
                 string style = @"<style> TD { mso-number-format:\@;} .tagheader{ background-color: #E38C2D; color: #FFFFFF; font-weight: bold; font-size: 14px;font-family: Verdana;padding-top: 4px;padding-bottom: 4px;border-bottom: 1px solid #666666;padding-left: 5px;}.gridheader{background-color: #739240;font-family: Verdana;color: #FFFFFF;font-weight: bold;font-size: 12px;padding-left: 5px;padding-top: 4px;padding-bottom: 4px;}.row1{border: 0px;background-color: #D5D0B0;font-family: Verdana;font-family: 12PX;}.row2{border: 0px;background-color: #FFFFFF;font-family: Verdana;font-family: 12PX;}</style> ";
                 Response.Write(style);
               

                 Response.Write("<table width=\"100%\">");
                 //Response.Write("<tr><td align=\"left\"><b>Report Date & Time : " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + " <b></td></tr>");
                 GVExcel.DataSource = dtcaste;
                 GVExcel.DataBind();
                //Response.Write("<tr><td align=\"left\"><br/> Total Record(s) - " + dtcaste.Rows.Count + "</b></td></tr>");
                 Response.Write("</table>");
                 StringWriter sw = new StringWriter();
                 HtmlTextWriter htw = new HtmlTextWriter(sw);
                 GVExcel.RenderControl(htw );
                 string styletxt = @"<style> .textmode { mso-number-format:\@; } </style>";
                 Response.Write(styletxt);
                 Response.Output.Write(sw.ToString());
                 Response.Flush();
                 Response.End();
                 GVExcel.Dispose();
             }


         }
         catch (Exception Ex)
         {
            
         }
         finally
         {
            
         }
     }

     protected void grd_Report_PageIndexChanging(object sender, GridViewPageEventArgs e)
     {
         grd_Report.PageIndex = e.NewPageIndex;
         System.Data.DataTable dt = (System.Data.DataTable)Session["Records"];
         grd_Report.DataSource = dt;
         grd_Report.DataBind();
     }
   

     
}

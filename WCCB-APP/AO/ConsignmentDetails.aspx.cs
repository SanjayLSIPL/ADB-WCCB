using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using DALClassLibraryLogicsoft;
using System.Data;
using System.IO;

using System.Data;
using iTextSharp.text;
using System.IO;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Data.SqlClient;
 

public partial class AO_ConsignmentDetails : System.Web.UI.Page
{
    EMitraEncryption EMEncry = new EMitraEncryption();
    string Conn = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    CommonFunction cmf = new CommonFunction();
    string Search = "";
    string ConsignmentID = "", Country = "", HSCode = "", CHAName = "", ImpName = "", Product = "", LabName = "", Inspector = "", Sampleid = "",AppRecDate="",AppRecToDate="",AppNOCDate="",AppNOCToDate="",BOE="", status="";
    
    public AO_ConsignmentDetails()
     {
        
         //TODO: Add constructor logic here
        
         Conn = EMEncry.Decrypt(Conn);
     }
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (!IsPostBack)
        {
           //ddlPort.DataSource= GetPort();
           //ddlPort.DataTextField = "port_name";
           //ddlPort.DataValueField = "port_id";
           //ddlPort.DataBind();
           //BindStatus();
            //if (Convert.ToInt32(Session["PendingSinceFiling"]) > 0)
            //{
            //    //AppRecDate = txtAppReceFrmDate.Text;
            //    //AppRecToDate = txtAppReceToDate.Text;
            //    Search = Search + "Time since Application Filing   : More than " + Session["PendingSinceFiling"].ToString() + " days ";
            //}
            //if (Convert.ToInt32(Session["PendingSinceLastStatus"]) > 0)
            //{
            //    //AppRecDate = txtAppReceFrmDate.Text;
            //    //AppRecToDate = txtAppReceToDate.Text;
            //    Search = Search + "Time since Last Action   : More than " + Session["PendingSinceLastStatus"].ToString() + " days ";
            //}

            if (Session["PortName"] != null)
            {
                Search = Search + " Port : " + Session["PortName"].ToString();
                Search = Search + ", Pending With : " + Session["PendingWith"].ToString();
            }

            if (Session["Status"] != null)
            {
                Search = Search + ", Consignment Current Status : " + Session["Status"].ToString();
                //Search = Search + ", Pending With : " + Session["PendingWith"].ToString();
            }
            if (Session["pendingstatus"] != null)
            {
                LblPendingstatus.Text = Session["pendingstatus"].ToString();
            }
            BindDetails();

            lblResult.Text = Search;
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


    //void BindStatus()
    //{
        
    //    string myconnection = Conn;
    //    int Querytype = 0; // for Query type i.e. parameter or SP
    //    string SPName = "Search_Details";
    //    int qtype = 4;
    //    string[,] MySPValues = new string[,]
    //        {
    //           {"@qtype",qtype.ToString()} 
              
              
    //        };

    //    DataSet ds = new DataSet();
    //    ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //    ddlStatus.DataSource = ds;
    //    ddlStatus.DataTextField = "status";
    //    ddlStatus.DataValueField = "Consignment_StatusId";
    //    ddlStatus.DataBind();
        
    //}

    //public DataSet GetPort()
    //{
       
    //    string myconnection = Conn;
    //    int Querytype = 0; // for Query type i.e. parameter or SP
    //    string SPName = "Search_Details";
    //    int qtype = 2;
    //    string[,] MySPValues = new string[,]
    //        {
    //           {"@qtype",qtype.ToString()} 
              
              
    //        };

    //    DataSet ds = new DataSet();
    //    ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //    return ds;

    //}

    public DataSet GetConsignMentDetails()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) detail for dash board.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>

        string myconnection = Conn;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "PENDING_APP_DASHBOARD";
        int qtype = 6;
        string status="";
        string AppFilingDate_To = "", AppFilingDate_Frm = "", LastActionDate_Frm = "", LastActionDate_To="";
        //if (!string.IsNullOrEmpty(Convert.ToString(ViewState["FlagNOC"])))
        //{
        //    if(Convert.ToString(ViewState["FlagNOC"])=="Y")
        //    {
        //        qtype = 3;
        //    }
        //}
        if (Session["Status"]!=null)
        {
            status = Session["Status"].ToString();
        }
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AppFilingDate_To"])))
            AppFilingDate_To = Session["AppFilingDate_To"].ToString();
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AppFilingDate_Frm"])))
            AppFilingDate_Frm = Session["AppFilingDate_Frm"].ToString();
        if (!string.IsNullOrEmpty(Convert.ToString(Session["LastActionDate_Frm"])))
            LastActionDate_Frm = Session["LastActionDate_Frm"].ToString();
        if (!string.IsNullOrEmpty(Convert.ToString(Session["LastActionDate_To"])))
            LastActionDate_To = Session["LastActionDate_To"].ToString();
      
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()} 
                //,{"@AppRecDate",AppRecDate}
                //,{"@AppRecToDate",AppRecToDate}
                //,{"@AppNOCDate",AppNOCDate}
                //,{"@AppNOCToDate",AppNOCToDate}
                ,{"@Port",Session["PortID"].ToString()}
                ,{"@PendingSince1", Session["PendingSinceFiling"].ToString()}
                ,{"@PendingSince2", Session["PendingSinceLastStatus"].ToString()} 
                ,{"@PendingWith", Session["PendingWith"].ToString()}
                ,{"@AppFiling_Frm", AppFilingDate_Frm}
                ,{"@AppFiling_To", AppFilingDate_To}
                ,{"@LastAction_Frm",LastActionDate_Frm}
                ,{"@LastAction_To", LastActionDate_To}
                  //,{"@ConsignmentID",ConsignmentID.Replace("'", "")}
                  // ,{"@Country",Country.Replace("'", "")}
                  //  ,{"@HSCode",HSCode.Replace("'", "")}
                  //   ,{"@CHAName",CHAName.Replace("'", "")}
                  //   ,{"@ImpName",ImpName.Replace("'", "")}
                  //   ,{"@Product",Product.Replace("'", "")}
                  //   ,{"@LabName",LabName.Replace("'", "")}
                  //   ,{"@Inspector",Inspector.Replace("'", "")}
                  //    ,{"@Sampleid",Sampleid.Replace("'", "")}
                //,{"@BOE",BOE.Replace("'", "")}
                
                ,{"@Status",status}

              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    protected void linkExportExcel_Click(object sender, EventArgs e)
    {
        // DataListItem item = (DataListItem) DatalistDetials.Items[1] ;
        // HiddenField hdnLab = (HiddenField)item.FindControl("hdnLabId");


        //hdnLab.Visible = false;
        //DatalistDetials.Visible = true;
        grd_AllNew.Visible = true;
        Response.Clear();
        Response.ClearHeaders();
        string attachment = "attachment; filename=PaymentDetails.xls";
        Response.Charset = "UTF-8";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        grd_AllNew.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
        grd_AllNew.Visible = false;
        //DatalistDetials.Visible = false;
    }


    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=Sample.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        //Set AllowPaginf false to export the full data
        grd_AllNew.AllowPaging = false;
        grd_AllNew.DataBind();
        //Start the rendering of control here
        grd_AllNew.RenderBeginTag(hw);
        grd_AllNew.HeaderRow.RenderControl(hw);
        foreach (GridViewRow row in grd_AllNew.Rows)
        {
            row.RenderControl(hw);
        }
        grd_AllNew.FooterRow.RenderControl(hw);
        grd_AllNew.RenderEndTag(hw);
        //Apply some style settimgs
        grd_AllNew.Caption = "Your caption";
        grd_AllNew.Style.Add("width", "400px");
        grd_AllNew.HeaderRow.Style.Add("font-size", "12px");
        grd_AllNew.HeaderRow.Style.Add("font-weight", "bold");
        grd_AllNew.Style.Add("border", "1px solid black");
        grd_AllNew.Style.Add("text-decoration", "none");
        grd_AllNew.Style.Add("font-family", "Arial, Helvetica, sans-serif;");
        grd_AllNew.Style.Add("font-size", "8px");
        StringReader sr = new StringReader(sw.ToString());
        //creating new pdf document
        Document pdfDoc = new Document(PageSize.A4, 7f, 7f, 7f, 0f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();
        Response.Clear();  

    }


    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }

    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                GridView gvAppointment = (GridView)e.Row.FindControl("grd_Products");

                HiddenField hdncon = (HiddenField)e.Row.FindControl("hdncon");
                //LinkButton lnk = (LinkButton)e.Row.FindControl("lnk_View");
                HyperLink lnk = (HyperLink)e.Row.FindControl("HyperLink");

                DataTable AppntDetails = (DataTable)ViewState["Details"];
                DataTable dt = new DataTable();
                DataRow[] foundrows = AppntDetails.Select(" C = '" + hdncon.Value + "'  ");

                DataColumn PRD = new DataColumn("PRD");
                dt.Columns.Add(PRD);
                DataColumn qty = new DataColumn("qty");
                dt.Columns.Add(qty);
                DataColumn InvoiceValue = new DataColumn("InvoiceValue");
                dt.Columns.Add(InvoiceValue);


                DataColumn HSCode = new DataColumn("HSCode");
                dt.Columns.Add(HSCode);

                DataColumn SampleID = new DataColumn("SampleID");
                dt.Columns.Add(SampleID);

                DataColumn APLCNT = new DataColumn("APLCNT");
                dt.Columns.Add(APLCNT);

                DataColumn Country_Name = new DataColumn("Country_Name");
                dt.Columns.Add(Country_Name);

                DataColumn LabName = new DataColumn("LabName");
                dt.Columns.Add(LabName);

                DataColumn InspOfficerName = new DataColumn("InspOfficerName");
                dt.Columns.Add(InspOfficerName);

                DataColumn nocStatus = new DataColumn("nocStatus");
                dt.Columns.Add(nocStatus);

                DataColumn NOCDate = new DataColumn("NOCDate");
                dt.Columns.Add(NOCDate);

                DataColumn port_name = new DataColumn("port_name");
                dt.Columns.Add(port_name);

                DataColumn Consignment_Status = new DataColumn("Consignment_Status");
                dt.Columns.Add(Consignment_Status);

                DataColumn IMP = new DataColumn("IMP");
                dt.Columns.Add(IMP);

                DataColumn BoE = new DataColumn("BoE");
                dt.Columns.Add(BoE);


                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["PRD"].ToString(), foundrows[i]["qty"].ToString(), foundrows[i]["InvoiceValue"].ToString() ,foundrows[i]["HSCode"].ToString(), foundrows[i]["SampleID"].ToString(),
                    foundrows[i]["APLCNT"].ToString(), foundrows[i]["Country_Name"].ToString(), foundrows[i]["LabName"].ToString(),
                    foundrows[i]["InspOfficerName"].ToString(), foundrows[i]["nocStatus"].ToString(), foundrows[i]["NOCDate"].ToString(), foundrows[i]["port_name"].ToString(),
                    foundrows[i]["Consignment_Status"].ToString(), foundrows[i]["IMP"].ToString(),foundrows[i]["BoE"].ToString());
                }

                gvAppointment.DataSource = dt;
                gvAppointment.DataBind();
            }
            catch (Exception ex)
            {

            }


        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
       // ViewState["FlagNOC"] = null;
        //if (ddlAppType.SelectedValue == "1")
        //{
        //    AppRecDate = txtAppReceFrmDate.Text;
        //    AppRecToDate = txtAppReceToDate.Text;
        //    Search = Search + "Application(s) Received From Date  : " + AppRecDate + ", To Date : " + AppRecToDate;
        //}
        //if (ddlAppType.SelectedValue == "2")
        //{
        //    AppNOCDate = txtAppReceFrmDate.Text;
        //    AppNOCToDate = txtAppReceToDate.Text;
        //    Search = Search + "Application(s) NOC issued From Date  : " + AppNOCDate + ", To Date : " + AppNOCToDate;
        //    if (ddlAppType.SelectedValue == "2" && AppNOCDate != "")
        //    {
        //        ViewState["FlagNOC"] = "Y";
        //    }


        //}
        //if(Convert.ToInt32(Session["PendingSinceFiling"])>0)
        //{
        //    //AppRecDate = txtAppReceFrmDate.Text;
        //    //AppRecToDate = txtAppReceToDate.Text;
        //    Search = Search + "Time since Application Filing   : More than" + Session["PendingSinceFiling"].ToString() + "days " ;
        //}
        //if (Convert.ToInt32(Session["PendingSinceLastStatus"]) > 0)
        //{
        //    //AppRecDate = txtAppReceFrmDate.Text;
        //    //AppRecToDate = txtAppReceToDate.Text;
        //    Search = Search + "Time since Last Action   : More than" + Session["PendingSinceLastStatus"].ToString() + "days ";
        //}

        //if (Session["PortName"] != null)
        //{
        //    Search = Search + ", Port : " + Session["PortName"].ToString();
        //    Search = Search + ", Pending With : " + Session["PendingWith"].ToString();
        //}
        //if (drp_Search.SelectedValue == "IMP")
        //{
        //    ImpName = txt_Search.Text.Trim();
        //    Search = Search + ", Importer : ";
        //}
        //if (drp_Search.SelectedValue == "CID")
        //{
        //    ConsignmentID = txt_Search.Text.Trim();
        //    Search = Search + ", ConsignmentID : ";
        //}
        //if (drp_Search.SelectedValue == "SID")
        //{
        //    Sampleid = txt_Search.Text.Trim();
        //    Search = Search + ", SampleID : ";
        //}
        //if (drp_Search.SelectedValue == "SRC")
        //{
        //    Country = txt_Search.Text.Trim();
        //    Search = Search + ", Export Country : ";
        //}
        //if (drp_Search.SelectedValue == "PRD")
        //{
        //    Product = txt_Search.Text.Trim();
        //    Search = Search + ", Product : ";
        //}
        //if (drp_Search.SelectedValue == "HSC")
        //{
        //    HSCode = txt_Search.Text.Trim();
        //    Search = Search + ", HSCode : ";
        //}
        //if (drp_Search.SelectedValue == "Lab")
        //{
        //    LabName = txt_Search.Text.Trim();
        //    Search = Search + ", LabName : ";
        //}
        //if (drp_Search.SelectedValue == "CHA")
        //{
        //    CHAName = txt_Search.Text.Trim();
        //    Search = Search + ", CHA : ";
        //}
        //if (drp_Search.SelectedValue == "INS")
        //{
        //    Inspector = txt_Search.Text.Trim();
        //    Search = Search + ", Inspector : ";
        //}
        //if (drp_Search.SelectedValue == "BOE")
        //{
        //    BOE = txt_Search.Text.Trim();
        //    Search = Search + ", Bill of Entry : ";
        //}

        //if (ddlStatus.SelectedValue != "")
        //{
        //    status = ddlStatus.SelectedItem.Text;
        //    Search = Search + ", Status : " + ddlStatus.SelectedItem.Text;
        //}

        //BindDetails();
        //lblResult.Text = Search;
    }

    void BindDetails()
    {
        
        DataSet ds = new DataSet();
        ds = GetConsignMentDetails();
        ViewState["Details"] = ds.Tables[1];
        grd_AllNew.DataSource = ds.Tables[0];
        grd_AllNew.DataBind();
        //if (grd_AllNew.Rows.Count >= 1)
        //{
        //    linkExportExcel.Visible = true;
        //    lblResult.Text = " Diplaying search result(s) for " + Search + txt_Search.Text;
        //    lblResult.Visible = true;
        //}
        //else
        //{
        //    linkExportExcel.Visible = false;
        //}
    }

   


 //   [System.Web.Script.Services.ScriptMethod()]
 //   [System.Web.Services.WebMethod]
 //   public static List<string> SearchConsignments(string prefixText, int count, string contextKey)
 //   {
 //       List<string> customers = new List<string>();
 //       try
 //       {
 //           using (SqlConnection conn = new SqlConnection())
 //           {
 //               conn.ConnectionString = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
 //               using (SqlCommand cmd = new SqlCommand())
 //               {
 //                   string cmdText = "";
 //                   if (contextKey == "IMP")
 //                   {
 //                       cmdText = "select Comapnyname from Importer_Master where " +
 //                     "Comapnyname like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }
 //                   if (contextKey == "SRC")
 //                   {
 //                       cmdText = "select Country_Name from CountryMaster where " +
 //                     "Country_Name like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }

 //                   if (contextKey == "PRD")
 //                   {
 //                       cmdText = "select distinct ItemDesc from ConsignmentDetails where " +
 //                     "ItemDesc like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }
 //                   if (contextKey == "HSC")
 //                   {
 //                       cmdText = "select HSCODE from Products_master where " +
 //                     "HSCODE like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }
 //                   if (contextKey == "Lab")
 //                   {
 //                       cmdText = "select LABNAME from Laboratory_Master where " +
 //                     "LABNAME like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }
 //                   if (contextKey == "CHA")
 //                   {
 //                       cmdText = "select ComapnyName from cha_master where " +
 //                     "ComapnyName like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }
 //                   if (contextKey == "INS")
 //                   {
 //                       cmdText = "select InspOfficerName from Inspection_Officer_Master where " +
 //                     "InspOfficerName like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }

 //if (contextKey == "BOE")
 //                   {
 //                       cmdText = "select distinct BillofEntry from ConsignmentDetails where " +
 //                     "BillofEntry like @SearchText + '%'";
 //                       cmd.Parameters.AddWithValue("@SearchText", prefixText);
 //                   }

 //                   //if (contextKey != "0")
 //                   //{
 //                   //    cmdText += " and Country = @Country";
 //                   //    cmd.Parameters.AddWithValue("@Country", contextKey);
 //                   //}
 //                   cmd.CommandText = cmdText;
 //                   cmd.Connection = conn;
 //                   conn.Open();
                    
 //                   using (SqlDataReader sdr = cmd.ExecuteReader())
 //                   {
 //                       while (sdr.Read())
 //                       {
 //                           customers.Add(sdr[0].ToString());
 //                       }
 //                   }
 //                   conn.Close();
 //                   return customers;
 //               }
 //           }
 //       }
 //       catch (Exception e)
 //       {
 //           return customers;
 //       }
 //       //return customers;

 //   }
}   

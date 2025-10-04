using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
using System.Web.UI.WebControls.WebParts;
using AdminReport;
using System.IO;
using FSSAI_AdminRole;
using FSSAI_ImportLogin;


public partial class Admin_Port_Performance_Weekly : System.Web.UI.Page
{
    string PortID, PortName;
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            PortID = Session["PortID"].ToString();
            PortName = Session["port_name"].ToString();
            if (!IsPostBack)
            {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            WeeklyReport(PortID);
            }
    }

    public void WeeklyReport(string Port)
    {
        /// <summary>
        /// Purpose : FUNCTION TO BIND WEEKLY REPORT OF THE APPLICATION
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet ds = new DataSet();
            DataTable DT_Report = new DataTable();
            DataTable wk = new DataTable();
            ds = client.GetWkly_Port_PerformenceReport(Port);
            if (ds.Tables[0].Rows.Count > 0)
            {
                btn_Excel.Visible = true;

                DataColumn DT = new DataColumn("DT");
                DT_Report.Columns.Add(DT);

                DataColumn SC_DAYS = new DataColumn("SC_DAYS");
                DT_Report.Columns.Add(SC_DAYS);

                DataColumn SC_HRS = new DataColumn("SC_HRS");
                DT_Report.Columns.Add(SC_HRS);

                //DataColumn SC_MINS = new DataColumn("SC_MINS");
                //DT_Report.Columns.Add(SC_MINS);

                DataColumn SCR_APPS = new DataColumn("SCR_APPS");
                DT_Report.Columns.Add(SCR_APPS);



                DataColumn INS_DAYS = new DataColumn("INS_DAYS");
                DT_Report.Columns.Add(INS_DAYS);

                DataColumn INS_HRS = new DataColumn("INS_HRS");
                DT_Report.Columns.Add(INS_HRS);

                //DataColumn INS_MINS = new DataColumn("INS_MINS");
                //DT_Report.Columns.Add(INS_MINS);

                DataColumn INS_APPS = new DataColumn("INS_APPS");
                DT_Report.Columns.Add(INS_APPS);




                DataColumn ANA_DAYS = new DataColumn("ANA_DAYS");
                DT_Report.Columns.Add(ANA_DAYS);

                DataColumn ANA_HRS = new DataColumn("ANA_HRS");
                DT_Report.Columns.Add(ANA_HRS);

                //DataColumn ANA_MINS = new DataColumn("ANA_MINS");
                //DT_Report.Columns.Add(ANA_MINS);

                DataColumn ANA_APPS = new DataColumn("ANA_APPS");
                DT_Report.Columns.Add(ANA_APPS);



                DataColumn NOC_DAYS = new DataColumn("NOC_DAYS");
                DT_Report.Columns.Add(NOC_DAYS);

                DataColumn NOC_HRS = new DataColumn("NOC_HRS");
                DT_Report.Columns.Add(NOC_HRS);

                //DataColumn NOC_MINS = new DataColumn("NOC_MINS");
                //DT_Report.Columns.Add(NOC_MINS);

                DataColumn NOC_APPS = new DataColumn("NOC_APPS");
                DT_Report.Columns.Add(NOC_APPS);




                DataColumn TOT_DAYS = new DataColumn("TOT_DAYS");
                DT_Report.Columns.Add(TOT_DAYS);

                DataColumn TOT_HRS = new DataColumn("TOT_HRS");
                DT_Report.Columns.Add(TOT_HRS);

                //DataColumn TOT_MINS = new DataColumn("TOT_MINS");
                //DT_Report.Columns.Add(TOT_MINS);

                DataColumn TOT_APPS = new DataColumn("TOT_APPS");
                DT_Report.Columns.Add(TOT_APPS);



                //for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                //{
                //    DT_Report.Rows.Add(ds.Tables[0].Rows[i]["DT"].ToString(), ds.Tables[0].Rows[i]["SC_DAYS"].ToString(), ds.Tables[0].Rows[i]["SC_HRS"].ToString(), ds.Tables[0].Rows[i]["SC_MINS"].ToString(), ds.Tables[0].Rows[i]["SCR_APPS"].ToString(), ds.Tables[1].Rows[i]["INS_DAYS"].ToString(), ds.Tables[1].Rows[i]["INS_HRS"].ToString(), ds.Tables[1].Rows[i]["INS_MINS"].ToString(), ds.Tables[1].Rows[i]["INS_APPS"].ToString(), ds.Tables[2].Rows[i]["ANA_DAYS"].ToString(), ds.Tables[2].Rows[i]["ANA_HRS"].ToString(), ds.Tables[2].Rows[i]["ANA_MINS"].ToString(), ds.Tables[2].Rows[i]["ANA_APPS"].ToString());
                //}


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    int DAYS1 = int.Parse(ds.Tables[0].Rows[i]["SC_DAYS"].ToString());
                    int HRS1 = int.Parse(ds.Tables[0].Rows[i]["SC_HRS"].ToString());

                    if (HRS1 > 23)
                    {
                        int a = HRS1 / 24;
                        DAYS1 += a;
                        HRS1 = HRS1 - (a * 24);
                    }

                    int DAYS2 = int.Parse(ds.Tables[1].Rows[i]["INS_DAYS"].ToString());
                    int HRS2 = int.Parse(ds.Tables[1].Rows[i]["INS_HRS"].ToString());

                    if (HRS2 > 23)
                    {
                        int a = HRS2 / 24;
                        DAYS2 += a;
                        HRS2 = HRS2 - (a * 24);
                    }

                    int DAYS3 = int.Parse(ds.Tables[2].Rows[i]["ANA_DAYS"].ToString());
                    int HRS3 = int.Parse(ds.Tables[2].Rows[i]["ANA_HRS"].ToString());

                    if (HRS3 > 23)
                    {
                        int a = HRS3 / 24;
                        DAYS3 += a;
                        HRS3 = HRS3 - (a * 24);
                    }

                    int DAYS4 = int.Parse(ds.Tables[3].Rows[i]["NOC_DAYS"].ToString());
                    int HRS4 = int.Parse(ds.Tables[3].Rows[i]["NOC_HRS"].ToString());

                    if (HRS4 > 23)
                    {
                        int a = HRS4 / 24;
                        DAYS4 += a;
                        HRS4 = HRS4 - (a * 24);
                    }

                    int DAYS5 = int.Parse(ds.Tables[4].Rows[i]["TOT_DAYS"].ToString());
                    int HRS5 = int.Parse(ds.Tables[4].Rows[i]["TOT_HRS"].ToString());

                    if (HRS5 > 23)
                    {
                        int a = HRS5 / 24;
                        DAYS5 += a;
                        HRS5 = HRS5 - (a * 24);
                    }

                    DT_Report.Rows.Add(ds.Tables[0].Rows[i]["DT"].ToString(), DAYS1.ToString(), HRS1.ToString(), ds.Tables[0].Rows[i]["SCR_APPS"].ToString(), DAYS2.ToString(), HRS2.ToString(), ds.Tables[1].Rows[i]["INS_APPS"].ToString(), DAYS3.ToString(), HRS3.ToString(), ds.Tables[2].Rows[i]["ANA_APPS"].ToString(), DAYS4.ToString(), HRS4.ToString(), ds.Tables[3].Rows[i]["NOC_APPS"].ToString(), DAYS5.ToString(), HRS5.ToString(), ds.Tables[4].Rows[i]["TOT_APPS"].ToString());
                }

                lbl_Portname.Text = PortName;
                GV_WKLY_Report.DataSource = DT_Report;
                GV_WKLY_Report.DataBind();
            }
            else
            {
                btn_Excel.Visible = false;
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

    protected void GV_WKLY_Report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }
    }

    

    protected void GV_WKLY_Report_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;

            GridViewRow HeaderRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            TableCell Cell_Header0 = new TableCell();

            Cell_Header0.Text = "Time Span";
            Cell_Header0.HorizontalAlign = HorizontalAlign.Center;
            // Cell_Header0.RowSpan = 2;
            Cell_Header0.ColumnSpan = 1;
            Cell_Header0.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header0.ForeColor = System.Drawing.Color.White;
            Cell_Header0.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            HeaderRow.Cells.Add(Cell_Header0);


            TableCell Cell_Header1 = new TableCell();

            Cell_Header1.Text = "Average Time Taken For Scrutiny by AO";

            Cell_Header1.HorizontalAlign = HorizontalAlign.Center;

            Cell_Header1.ColumnSpan = 3;
            Cell_Header1.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header1.ForeColor = System.Drawing.Color.White;
            //Cell_Header1.BorderColor = System.Drawing.ColorTranslator.FromHtml("#525252");
            Cell_Header1.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            HeaderRow.Cells.Add(Cell_Header1);
            GV_WKLY_Report.Controls[0].Controls.AddAt(0, HeaderRow);


            TableCell Cell_Header2 = new TableCell();

            Cell_Header2.Text = "Average Time Taken for Sample Collection by Inspector";

            Cell_Header2.HorizontalAlign = HorizontalAlign.Center;

            Cell_Header2.ColumnSpan = 3;
            Cell_Header2.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header2.ForeColor = System.Drawing.Color.White;
            //Cell_Header2.BorderColor = System.Drawing.ColorTranslator.FromHtml("#525252");
            Cell_Header2.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            HeaderRow.Cells.Add(Cell_Header2);
            GV_WKLY_Report.Controls[0].Controls.AddAt(0, HeaderRow);


            TableCell Cell_Header3 = new TableCell();

            Cell_Header3.Text = "Average Time Taken for Analysis & Result Update by Laboratory";

            Cell_Header3.HorizontalAlign = HorizontalAlign.Center;

            Cell_Header3.ColumnSpan = 3;
            Cell_Header3.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header3.ForeColor = System.Drawing.Color.White;
            //Cell_Header3.BorderColor = System.Drawing.ColorTranslator.FromHtml("#525252");
            Cell_Header3.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            HeaderRow.Cells.Add(Cell_Header3);
            GV_WKLY_Report.Controls[0].Controls.AddAt(0, HeaderRow);



            TableCell Cell_Header4 = new TableCell();

            Cell_Header4.Text = "Average Time Taken for NOC Generation by AO";

            Cell_Header4.HorizontalAlign = HorizontalAlign.Center;

            Cell_Header4.ColumnSpan = 3;
            Cell_Header4.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header4.ForeColor = System.Drawing.Color.White;
            //Cell_Header4.BorderColor = System.Drawing.ColorTranslator.FromHtml("#525252");
            Cell_Header4.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            HeaderRow.Cells.Add(Cell_Header4);
            GV_WKLY_Report.Controls[0].Controls.AddAt(0, HeaderRow);


            TableCell Cell_Header5 = new TableCell();

            Cell_Header5.Text = "Average Total Time Taken from Submission of Application - NOC Generation";

            Cell_Header5.HorizontalAlign = HorizontalAlign.Center;
            Cell_Header5.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header5.ForeColor = System.Drawing.Color.White;
            //Cell_Header5.BorderColor = System.Drawing.ColorTranslator.FromHtml("#525252");
            Cell_Header5.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            Cell_Header5.ColumnSpan = 3;

            HeaderRow.Cells.Add(Cell_Header5);
            GV_WKLY_Report.Controls[0].Controls.AddAt(0, HeaderRow);
        }
    }
    protected void btn_Excel_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : FUNCTION TO EXPORT GRID DATA TO EXCEL SHEET
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        try
        {

            Response.Clear();
            Response.ClearHeaders();
            string attachment = "attachment; filename=TrackerReport.xls";
            Response.Charset = "UTF-8";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            WeeklyReport(PortID);
            GV_WKLY_Report.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();

        }
        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error occurred while exporting to excel, Please try again later.')", true);

        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
}

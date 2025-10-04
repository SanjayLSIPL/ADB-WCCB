using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using FSSAI_ImportLogin;
using AdminReport;
using FSSAI_AdminRole;

public partial class Admin_DailyStatusReport : System.Web.UI.Page
{
    DataSet ds = new DataSet();
    int Col1 = 0;
    int Col2 = 0;
    int Col3 = 0;
    int Col4 = 0;
    int Col5 = 0;
    int Col6 = 0;
    int Col7 = 0;
    int Col8 = 0;
    int Col9 = 0;
    int Col10 = 0;
    int Col11 = 0;
    int Col12 = 0;

    string Date = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Report();
        }
    }

    void Report()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet DailyReport = new DataSet();
            DailyReport = client.GetDaily_Status_Report();
            Date = DateTime.Today.AddDays(-1).ToString("dd/MM/yyyy");
            StringBuilder myMail = new StringBuilder();
            myMail.AppendFormat("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\"><tr style=\"background-color: #3B5998; color:White;\"><td style=\"border: 1px solid #000000; width: 100px; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF;\" align=\"center\">Location</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC App(s) Submitted Online Today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC App(s) Submitted Online from 1<sup>st</sup> Jun, 2011 till today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC App(s) Processed Today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC App(s) Processed from 1<sup>st</sup> Jun, 2011 till today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">Sample(s) Collected Today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\"> Sample(s) Collected from 1<sup>st</sup> Jun, 2011 till today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">Analysis Result Declared Today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">Analysis Result Declared from 1<sup>st</sup> Jun, 2011 till today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC/Non Conformance Certificate Issued Today</td><td style=\"border-style: solid solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 9pt; font-weight: bold; color: #FFFFFF; border-width: 1px; border-color: #000000\"align=\"center\">NOC/Non Conformance Certificate Issued from 1<sup>st</sup> Jun, 2011 till today</td></tr>");
            foreach (DataRow r in DailyReport.Tables[0].Rows)
            {
                myMail.AppendFormat("<tr><td style=\"border-style: none solid solid solid; width: 100px; font-family: 'Times New Roman', Times, serif;font-size: small; font-weight: bolder; font-style: normal; color: #000000; font-variant: normal;background-color: #3B5998; color:White; border-width: 1px; border-color: #000000;\" align=\"left\">" + r[0].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[1].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[2].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[3].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[4].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[5].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[6].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + r[7].ToString() + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000\" align=\"center\">" + r[8].ToString() + "</td><td style=\"border-style: none solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-width: 1px; border-color: #000000\"align=\"right\"><table><tr><td style=\"text-align:left;\">" + r[9].ToString() + "</td><td style=\"text-align:right;\">" + "/" + r[10].ToString() + "&nbsp;&nbsp;&nbsp;&nbsp;" + "</td></tr></table></td><td style=\"border-style: none solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-width: 1px; border-color: #000000\"align=\"right\"><table><tr><td style=\"text-align:left;\">" + r[11].ToString() + "</td><td style=\"text-align:right;\">" + "/" + r[12].ToString() + "&nbsp;&nbsp;&nbsp;&nbsp;" + "</td></tr></table></td></tr>");
                Col1 += Convert.ToInt32(r[1].ToString());
                Col2 += Convert.ToInt32(r[2].ToString());
                Col3 += Convert.ToInt32(r[3].ToString());
                Col4 += Convert.ToInt32(r[4].ToString());
                Col5 += Convert.ToInt32(r[5].ToString());
                Col6 += Convert.ToInt32(r[6].ToString());
                Col7 += Convert.ToInt32(r[7].ToString());
                Col8 += Convert.ToInt32(r[8].ToString());
                Col9 += Convert.ToInt32(r[9].ToString());
                Col10 += Convert.ToInt32(r[10].ToString());
                Col11 += Convert.ToInt32(r[11].ToString());
                Col12 += Convert.ToInt32(r[12].ToString());
            }
            myMail.AppendFormat("<tr><td style=\"border-style: none solid solid solid; width: 100px; font-family: 'Times New Roman', Times, serif;font-size: small; font-weight: bolder; font-style: normal; color: #000000; font-variant: normal;background-color: #3B5998; color:White; border-width: 1px; border-color: #000000;\" align=\"left\">" + "Total" + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col1 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col2 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col3 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col4 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col5 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col6 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000;\" align=\"center\">" + Col7 + "</td><td style=\"border-style: none solid solid none; border-width: 1px; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-color: #000000\" align=\"center\">" + Col8 + "</td><td style=\"border-style: none solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-width: 1px; border-color: #000000\"align=\"right\"><table><tr><td style=\"text-align:left;\">" + Col9 + "</td><td style=\"text-align:right;\">" + "/" + Col10 + "&nbsp;&nbsp;&nbsp;&nbsp;" + "</td></tr></table></td><td style=\"border-style: none solid solid none; font-family: 'Times New Roman', Times, serif;font-size: 10pt; font-weight: bold; color: #000000; border-width: 1px; border-color: #000000\"align=\"right\"><table><tr><td style=\"text-align:left;\">" + Col11 + "</td><td style=\"text-align:right;\">" + "/" + Col12 + "&nbsp;&nbsp;&nbsp;&nbsp;" + "</td></tr></table></td></tr>");
            myMail.AppendFormat("</tr></table>");
            DIV_DSR.InnerHtml = myMail.ToString();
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
}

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
using FSSAI_Officer;
using System.Web.UI.DataVisualization.Charting;


public partial class AO_MIS_ConVsPrdCategory : System.Web.UI.Page
{
    string AOID = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["AOID"] = "AO000008";
        AOID = Session["AOID"].ToString();
        ChartTAB2(AOID);

    }
    void ChartTAB2(string AOID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet DS = client.ReportAO_ConVsCat(AOID);
            client.Close();
            Chart1.ChartAreas["ChartArea1"].AxisX.Title = "Date";
            Chart1.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            Chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            Chart1.ChartAreas["ChartArea1"].AxisY.Title = "Consignment(s)";
            Chart1.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
            Chart1.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
            //Chart1.ChartAreas["ChartArea1"].AxisY.LineColor = System.Drawing.Color.Gray;

            Chart1.DataSource = DS.Tables[0];
            Chart1.Series["Categories"].IsValueShownAsLabel = true;
            Chart1.Series["Categories"].IsVisibleInLegend = true;
            Chart1.ChartAreas["ChartArea1"].AxisX.Interval = 1;
            Chart1.Series["Categories"].XValueMember = "CNT";
            Chart1.Series["Categories"].YValueMembers = "NOS";
            Chart1.DataBind();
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

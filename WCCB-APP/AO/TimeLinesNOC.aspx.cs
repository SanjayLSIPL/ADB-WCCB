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
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using System.IO;
using System.Reflection;

public partial class AO_TimeLinesNOC : System.Web.UI.Page
{
    DataSet ds = new DataSet();
   
    string AO, Port, From, To = null;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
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

            GetReport();
            lbl_SampleCol.Text = "Displaying Report From The Begining Of Online System Till Today";
            lbl_Timelines.Text = "Displaying Report From The Begining Of Online System Till Today";
        }
    }
    void GetReport()
    {

         FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ER.Visible = false;
            lbl_ER.Text = "";
          
            AO = Session["AOID"].ToString();
            Port = Session["PortID"].ToString();
            Client.Open();
            if ((!string.IsNullOrEmpty (Convert.ToString(From))) &&  (!string.IsNullOrEmpty (Convert.ToString(To))))
            ds = Client.GetWeeklyReport(AO, Port, Convert.ToDateTime(From).ToString("dd/MM/yyyy"), Convert.ToDateTime(To).ToString("dd/MM/yyyy"));
            else
             ds = Client.GetWeeklyReport(AO, Port, From,To);
            Client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                btn_Excel.Visible = true;
            }
            else
            {
                btn_Excel.Visible = false;
            }
            grd_TimelineRep.DataSource = ds.Tables[0];
            grd_TimelineRep.DataBind();
            grd_SampleColData.DataSource = ds.Tables[1];
            grd_SampleColData.DataBind();
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error has occurred while loading the page, Please try again later";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }
       
    
    }
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        CheckDate();    //******************Added by jitendra as on 03.06.2014

       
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
            CheckDate();    //******************Added by jitendra as on 03.06.2014
           Response.Clear();
           Response.ClearHeaders();
           string attachment = "attachment; filename=TrackerReport.xls";
           Response.Charset = "UTF-8";
           Response.ClearContent();
           Response.AddHeader("content-disposition", attachment);
           Response.ContentType = "application/ms-excel";
           StringWriter sw = new StringWriter();
           HtmlTextWriter htw = new HtmlTextWriter(sw);
           // GetReport();
           Export.RenderControl(htw);
           //grd_TimelineRep.RenderControl(htw);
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
    //******************Added by jitendra as on 03.06.2014
    public void CheckDate()
    {
        DateTime dt1 = new DateTime();
        DateTime dt2 = new DateTime();
        DateTime dt3 = new DateTime();

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        dt1 = Convert.ToDateTime(txt_FromDt.Text, format);
        dt2 = Convert.ToDateTime(txt_ToDT.Text.Trim(), format);
        dt3 = Convert.ToDateTime(DateTime.Today.ToShortDateString());
        if (dt1 > dt2)
        {
            ER.Visible = true;
            lbl_ER.Text = "From date can NOT be greater To Date";
        }
        else if (dt1 > dt3)
        {
            ER.Visible = true;
            lbl_ER.Text = "From date can NOT be greater then today";
        }
        else if (dt2 > dt3)
        {
            ER.Visible = true;
            lbl_ER.Text = "To date can NOT be greater then today";
        }
        else
        {
            AO = Session["AOID"].ToString();
            Port = Session["PortID"].ToString();
            From = dt1.ToString();
            To = dt2.ToString();
            GetReport();
            lbl_SampleCol.Text = "Displaying Report From " + txt_FromDt.Text + " To " + txt_ToDT.Text;
            lbl_Timelines.Text = "Displaying Report From " + txt_FromDt.Text + " To " + txt_ToDT.Text;
        }
    }
}

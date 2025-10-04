using System;
using System.Data;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AdminReport;
using FSSAI_ImportLogin;
public partial class Admin_CertificateReport : System.Web.UI.Page
{
    ReportDocument rptDoc = null;
    CertHeader CertHdr = null;
    protected void Page_Init(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
Session["CertHeader"] = null;
            BindReport();
        }
        else
        {
            SearchDetails();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["CertHeader"] = null;
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //DataTable dt = new DataTable();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "2";
            MyProp.Port = drpPort.SelectedItem.Value;
            MyProp.FromDate = txtFromDt.Text.Trim();
            MyProp.ToDate = txtToDt.Text.Trim();
            MyProp.NocStatus = drpAppSts.SelectedValue;
            MyProp.NoOfDays = GetNOofDays();
            //MyProp.AppSubmitType = radDate.SelectedValue;
            MyProp.AppStsDtType = radDate.SelectedValue;
            MyProp.AppSubmitType = radAppSubmit.SelectedValue;
            Client.Open();
            DataSet Ds = Client.GetNOCRpt(MyProp);
            Client.Close();
            DataTable dt = new DataTable();
            dt = Ds.Tables[1];
            Session["dtlsCertificate"] = Ds.Tables[1];
            rptDoc = new ReportDocument();
            PortStatus ds = new PortStatus(); // .xsd file name          
            // Just set the name of data table
            dt.TableName = "dtNOC";
            ds.Tables[1].Merge(dt);
            rptDoc.Load(Server.MapPath("Report/Certificate.rpt"));
            //set dataset to the report viewer.
            rptDoc.SetDataSource(ds);
            CrystalRptCert.ReportSource = rptDoc;
            BindReportHeader();
            if (dt.Rows.Count == 0)
            {
                rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
                rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
                rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;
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
    protected void btnSearchAll_Click(object sender, EventArgs e)
    {
        Session["CertHeader"] = null;
        txtFromDt.Text = "";
        txtToDt.Text = "";
        drpAppSts.SelectedIndex = 0;
        BindReport();
        radDate.SelectedIndex = 0;
        //radAppSubmit.SelectedValue = "1";
        radAppSubmit.SelectedValue = "1";
        BindReportHeader();
       
    }
    private void BindReport()
    {
        rptDoc = new ReportDocument();
        PortStatus ds = new PortStatus(); // .xsd file name
        DataTable dt = new DataTable();
        // Just set the name of data table
        dt.TableName = "dtNOC";
        dt = BindCertReport();
        ds.Tables[1].Merge(dt);
        rptDoc.Load(Server.MapPath("Report/Certificate.rpt"));
        // rptDoc.Load(Server.MapPath("Report/AdminCert.rpt"));
        //set dataset to the report viewer.
        rptDoc.SetDataSource(ds);
        CrystalRptCert.ReportSource = rptDoc;
        //rptDoc.SetParameterValue(0, drpPort.SelectedItem.Text);
        //rptDoc.ParameterFields.
        BindReportHeader();
        if (dt.Rows.Count == 0)
        {
            rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;
        }
    }
    private DataTable BindCertReport()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataTable dt = new DataTable();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "2";
            //MyProp.Port = drpPort.SelectedValue;
            MyProp.AppStsDtType = radDate.SelectedValue;
            MyProp.AppSubmitType = radAppSubmit.SelectedValue;
            MyProp.NoOfDays = AppSubmitDays.fortNight.ToString();
            Client.Open();
            DataSet Ds = Client.GetNOCRpt(MyProp);
            Client.Close();
            Session["dtlsCertificate"] = Ds.Tables[1];
            drpPort.DataSource = Ds.Tables[0];
            //drpPort.DataTextField = "port_name";
            //drpPort.DataValueField = "port_id";
            drpPort.DataBind();
            drpPort.Items.Insert(0, "All");
            dt = Ds.Tables[1];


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
        return dt;

    }
    private void SearchDetails()
    {
        DataTable dt = new DataTable();
        rptDoc = new ReportDocument();
        PortStatus ds = new PortStatus(); // .xsd file name          
        dt = (DataTable)Session["dtlsCertificate"];
        dt.TableName = "dtNOC";
        ds.Tables[1].Merge(dt);
        rptDoc.Load(Server.MapPath("Report/Certificate.rpt"));
        // rptDoc.Load(Server.MapPath("Report/AdminCert.rpt"));
        //set dataset to the report viewer.
        rptDoc.SetDataSource(ds);
        CrystalRptCert.ReportSource = rptDoc;
    }
    private string GetNOofDays()
    {
        switch (radAppSubmit.SelectedItem.Value)
        {
            case "1":
                return "-15";
            case "2":
                return "-30";
            case "3":
                return "-90";
            case "4":
                return "-180";
            default:
                return "-15";

        }

    }

    private void BindReportHeader()
    {
      
        TextObject TextObjDateTyp = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextDateType"];
        TextObject TextObjPort = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextPortName"];
        TextObject TextObjAppSts = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextAppStatus"];
        TextObject TextObjAppSubmitIn = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextAppSubmit"];
        TextObject TextObjFrom = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextFrom"];
        TextObject TextObjTo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextTo"];
        if (Session["CertHeader"] == null)
        {
            TextObjPort.Text = drpPort.SelectedItem.Text;
            TextObjAppSubmitIn.Text = radAppSubmit.SelectedItem.Text;
            TextObjFrom.Text = txtFromDt.Text.Trim();
            TextObjTo.Text = txtToDt.Text.Trim();
            TextObjAppSts.Text = drpAppSts.SelectedItem.Text;
            TextObjDateTyp.Text = radDate.SelectedItem.Text;
            CertHdr = new CertHeader();
            CertHdr.PortName = drpPort.SelectedItem.Text;
            CertHdr.AppSubmittedOn = radAppSubmit.SelectedItem.Text;
            CertHdr.FromDt = txtFromDt.Text;
            CertHdr.ToDt = txtToDt.Text;
            CertHdr.AppDtType = radDate.SelectedItem.Text;
            CertHdr.AppStatus = drpAppSts.SelectedItem.Text;
            Session["CertHeader"] = CertHdr;
        }
        else
        {
            CertHdr = new CertHeader();
            CertHdr = (CertHeader)Session["CertHeader"];
            TextObjPort.Text = CertHdr.PortName;
            TextObjAppSubmitIn.Text = CertHdr.AppSubmittedOn;
            TextObjFrom.Text = CertHdr.FromDt;
            TextObjTo.Text = CertHdr.ToDt;
            TextObjDateTyp.Text = CertHdr.AppDtType;
            TextObjAppSts.Text = CertHdr.AppStatus;
        }



        if (TextObjFrom.Text == "")
        {
            TextObjFrom.ObjectFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["LblFromDt"].ObjectFormat.EnableSuppress = true;
        }

        if (TextObjTo.Text == "")
        {
            TextObjTo.ObjectFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["LblToDt"].ObjectFormat.EnableSuppress = true;
        }
    }
}

class CertHeader
{
    internal string PortName { get; set; }
    internal string AppStatus { get; set; }
    internal string AppSubmittedOn { get; set; }
    internal string FromDt { get; set; }
    internal string ToDt { get; set; }
    internal string AppDtType { get; set; }
}
public static class AppSubmitDays
{
    public const int fortNight = -15;
    public const int oneMonth = -30;
    public const int threeMonth = -90;
    public const int sixMonth = -180;
}

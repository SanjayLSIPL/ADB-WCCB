using System;
using System.Data;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared.Interop;
using AdminReport;
using FSSAI_ImportLogin;

public partial class Admin_PortStatus : System.Web.UI.Page
{
    ReportDocument rptDoc = null;
    PortHeader PortHdr = null;
    protected void Page_init(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {  
        Session["ReportHeader"] = null;         
            BindReport();            
        }
        else
        {
            SearchDetails();           
        }

        if (radAppSubmit.SelectedValue == "5")
        {
            
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    BindReport();
        //}
        //else
        //{
        //    BindReport();
        //}
        
       

    }
    private void BindReport()
    {
        rptDoc = new ReportDocument();
        PortStatus ds = new PortStatus(); // .xsd file name
        DataTable dt = new DataTable();
        // Just set the name of data table
        dt.TableName = "DataTable1";
        dt = BindPortStatus();
        ds.Tables[0].Merge(dt);
        rptDoc.Load(Server.MapPath("Report/PortStatus.rpt"));
        //set dataset to the report viewer.
        rptDoc.SetDataSource(ds);       
        CrystalRptPortSts.ReportSource = rptDoc;
        BindReportHeader();
        if (dt.Rows.Count == 0)
        {
            rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;
            rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["GroupHeaderSection1"].SectionFormat.EnableSuppress = true;
        }
    }
    #region Bind Port Status
    /// <summary>
    ///Purpose: This Function is used to bind the port Status
    ///Created By: Saroj
    ///Created On: 15th May 2013
    /// </summary>
    private DataTable BindPortStatus()
    {
        //FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataTable dt = new DataTable();
        try
        {
           
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "1";
            MyProp.NoOfDays = AppSubmitDays.fortNight.ToString();
            MyProp.AppSubmitType = "0";
            Client.Open();
            DataSet Ds = Client.GetPortStatus(MyProp);
            Client.Close();
            Session["DtlsPortSts"] = Ds.Tables[1];
            drpPort.DataSource = Ds.Tables[0];
            drpPort.DataTextField = "port_name";
            drpPort.DataValueField = "port_id";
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
    #endregion
    /// <summary>
    /// Search the details according to the options selected by the end user
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["ReportHeader"] = null;
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //DataTable dt = new DataTable();
        try
        {
            ReportProp MyProp = new ReportProp();
            if (radAppSubmit.SelectedItem.Value == "5")
            {
                MyProp.AppSubmitType = "1";
            }
            else
            {
                MyProp.AppSubmitType = "0";
            }
            MyProp.ConsignSts = drpConsStatus.SelectedItem.Value;   
            
            MyProp.QType = "1";
            MyProp.ConsignmentID = txtConsID.Text.Trim();
            MyProp.Port = drpPort.SelectedItem.Value;
            MyProp.NoOfDays = GetNOofDays();
            MyProp.FromDate = txtFromDt.Text.Trim();
            MyProp.ToDate = txtToDt.Text.Trim();
            Client.Open();
            DataSet Ds = Client.GetPortStatus(MyProp);
            Client.Close();
            DataTable dt = new DataTable();
            dt = Ds.Tables[1];
            Session["DtlsPortSts"] = Ds.Tables[1];
            rptDoc = new ReportDocument();
            PortStatus ds = new PortStatus(); // .xsd file name          
            // Just set the name of data table
            dt.TableName = "DataTable1";
            ds.Tables[0].Merge(dt);
            rptDoc.Load(Server.MapPath("Report/PortStatus.rpt"));
            //set dataset to the report viewer.
            rptDoc.SetDataSource(ds);
            CrystalRptPortSts.ReportSource = rptDoc;
            if (dt.Rows.Count ==0)
            {
                rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;
                rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
                rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
                rptDoc.ReportDefinition.Sections["GroupHeaderSection1"].SectionFormat.EnableSuppress = true;
            }
            BindReportHeader();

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
        Session["ReportHeader"] = null;       
        txtConsID.Text = "";
        txtFromDt.Text = "";
        txtToDt.Text = "";
        drpConsStatus.SelectedIndex = 0;
        BindReport();
        radAppSubmit.SelectedValue = "1";
    }
    private void SearchDetails()
    {
        DataTable dt = new DataTable();
        rptDoc = new ReportDocument();
        PortStatus ds = new PortStatus(); // .xsd file name          
        dt = (DataTable) Session["DtlsPortSts"];
        dt.TableName = "DataTable1";
        ds.Tables[0].Merge(dt);
        rptDoc.Load(Server.MapPath("Report/PortStatus.rpt"));
        //set dataset to the report viewer.
        rptDoc.SetDataSource(ds);
        CrystalRptPortSts.ReportSource = rptDoc;
        BindReportHeader();
    }
    /// <summary>
    /// Purpose: This function is used to Get the Number of Days from the Consignment Creation Date
    /// </summary>
    /// <returns>int</returns>
    private string GetNOofDays()
    { 
        switch(radAppSubmit.SelectedItem.Value)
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
        TextObject TextObjConsID = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextConsID"];
        TextObject TextObjPort = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextPortName"];
        TextObject TextObjConsSts = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextConsStatus"];
        TextObject TextObjAppSubmitIn = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextAppSubmit"];
        TextObject TextObjFrom = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextFrom"];
        TextObject TextObjTo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextTo"];
        if (Session["ReportHeader"] == null)
        {
            TextObjPort.Text = drpPort.SelectedItem.Text;
            TextObjConsID.Text = txtConsID.Text.Trim();
            TextObjConsSts.Text = drpConsStatus.SelectedItem.Text;
            TextObjAppSubmitIn.Text = radAppSubmit.SelectedItem.Text;
            TextObjFrom.Text = txtFromDt.Text.Trim();
            TextObjTo.Text = txtToDt.Text.Trim();
            PortHdr = new PortHeader();
            PortHdr.PortName = drpPort.SelectedItem.Text;
            PortHdr.ConsignmentID = txtConsID.Text.Trim();
            PortHdr.ConsingmentSts = drpConsStatus.SelectedItem.Text;
            PortHdr.AppSubmittedOn = radAppSubmit.SelectedItem.Text;
            PortHdr.FromDt = txtFromDt.Text;
            PortHdr.ToDt = txtToDt.Text;
            Session["ReportHeader"] = PortHdr;
        }
        else
        {
            PortHdr = new PortHeader();
            PortHdr = (PortHeader)Session["ReportHeader"];
            TextObjPort.Text = PortHdr.PortName;
            TextObjConsID.Text = PortHdr.ConsignmentID;
            TextObjConsSts.Text = PortHdr.ConsingmentSts;
            TextObjAppSubmitIn.Text = PortHdr.AppSubmittedOn;
            TextObjFrom.Text = PortHdr.FromDt;
            TextObjTo.Text = PortHdr.ToDt;
        }       
     
        if (TextObjConsID.Text == "")
        {         
            TextObjConsID.ObjectFormat.EnableSuppress = true;
            rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["LblConsignID"].ObjectFormat.EnableSuppress = true;          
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

class PortHeader
{
    internal string PortName { get; set; }
    internal string ConsignmentID { get; set; }
    internal string ConsingmentSts { get; set; }
    internal string AppSubmittedOn { get; set; }
    internal string FromDt { get; set; }
    internal string ToDt { get; set; }
}
public static class AppSubmitDays
{
    public const int fortNight = -15;
    public const int oneMonth = -30;
    public const int threeMonth = -90;
    public const int sixMonth = -180;
}


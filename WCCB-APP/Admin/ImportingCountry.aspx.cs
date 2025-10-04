using System;
using System;
using System.Data;
using System.Web.Script.Services;
using System.Web.Services;
using AdminReport;
using FSSAI_ImportLogin;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;


public partial class Admin_ImportingCountry : System.Web.UI.Page
{
    
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Session["CountryHeader"] = null;
            BindReport();
        }
        else
        {
            SearchDetails();
        }
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static List<object> GetChartData()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        List<object> chartData = new List<object>();

        ReportProp MyProp = new ReportProp();
        MyProp.QType = "3";
        MyProp.Unit = "MTs";
        MyProp.Id = "5";
        Client.Open();
        DataSet Ds = Client.GetImportingCountryRpt(MyProp);
        Client.Close();

        chartData.Add(new object[]
    {
        "Country", "TotQty‎"
    });
        for (int i = 0; i < Ds.Tables[1].Rows.Count; i++)
        {
            chartData.Add(new object[]
                    {
                        Ds.Tables[1].Rows[i]["Country_Name"], Ds.Tables[1].Rows[i]["TotQty"]
                    });

        }
        return chartData;


    }


    [WebMethod]
    public static List<object> GetChartDataIM()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        List<object> chartData = new List<object>();

        ReportProp MyProp = new ReportProp();
        MyProp.QType = "3";
        MyProp.Unit = "MTs";
        MyProp.Id = "5";
        Client.Open();
        DataSet Ds = Client.GetImportingCountryRpt(MyProp);
        Client.Close();

        chartData.Add(new object[]
    {
        "Country", "TotValue‎"
    });
        for (int i = 0; i < Ds.Tables[1].Rows.Count; i++)
        {
            chartData.Add(new object[]
                    {
                        Ds.Tables[2].Rows[i]["COUNTRY"], Ds.Tables[2].Rows[i]["TotValue"]
                    });

        }
        return chartData;


    }


    [WebMethod]
    public static List<object> GetChartDatanew(string port, string frdate, string todate, string unit, string top)
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        List<object> chartData = new List<object>();

        ReportProp MyProp = new ReportProp();
        MyProp.QType = "3";
        MyProp.Port = port;
        MyProp.FromDate = frdate;
        MyProp.ToDate = todate;
        MyProp.Unit = unit;
        MyProp.Id = top;
        Client.Open();
        DataSet Ds = Client.GetImportingCountryRpt(MyProp);
        Client.Close();

        chartData.Add(new object[]
    {
        "Country‎", "TotQty‎"
    });
        for (int i = 0; i < Ds.Tables[1].Rows.Count; i++)
        {
            chartData.Add(new object[]
                    {
                        Ds.Tables[1].Rows[i]["Country_Name"], Ds.Tables[1].Rows[i]["TotQty"]
                    });

        }
        return chartData;


    }

    [WebMethod]
    public static List<object> GetChartDataIMNew(string port, string frdate, string todate, string unit, string top)
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        List<object> chartData = new List<object>();

        ReportProp MyProp = new ReportProp();
        MyProp.QType = "3";
        MyProp.Port = port;
        MyProp.FromDate = frdate;
        MyProp.ToDate = todate;
        MyProp.Unit = unit;
        MyProp.Id = top;
        Client.Open();
        DataSet Ds = Client.GetImportingCountryRpt(MyProp);
        Client.Close();

        chartData.Add(new object[]
    {
        "Country‎", "TotValue‎"
    });
        for (int i = 0; i < Ds.Tables[1].Rows.Count; i++)
        {
            chartData.Add(new object[]
                    {
                        Ds.Tables[2].Rows[i]["COUNTRY"], Ds.Tables[2].Rows[i]["TotValue"]
                    });

        }
        return chartData;


    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["CountryHeader"] = null;
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //DataTable dt = new DataTable();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "3";
            MyProp.Port = drpPort.SelectedItem.Value;
            MyProp.FromDate = txtFromDt.Text.Trim();
            MyProp.ToDate = txtToDt.Text.Trim();
            MyProp.Unit = drpUnit.SelectedValue;
            MyProp.Id = drpTop.SelectedValue;
            Client.Open();
            DataSet Ds = Client.GetImportingCountryRpt(MyProp);
            Client.Close();
            DataTable dt = new DataTable();
            dt = Ds.Tables[1];

            DataTable dt2 = Ds.Tables[2];
            DataColumn dc1 = new DataColumn("Country");
            DataColumn dc2 = new DataColumn("TotValue", typeof(Int64));
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                dt.Rows[i]["Country"] = dt2.Rows[i]["Country"];
                dt.Rows[i]["TotValue"] = dt2.Rows[i]["TotValue"];
            }

            Session["dtlsImportCountry"] = dt;
            //rptDoc = new ReportDocument();
            //PortStatus ds = new PortStatus(); // .xsd file name          
            // Just set the name of data table
            dt.TableName = "dtImportCountry";
            //ds.Tables["ImportingCountry"].Merge(dt);
            //rptDoc.Load(Server.MapPath("Report/ImportingCountry.rpt"));
            //set dataset to the report viewer.
            //rptDoc.SetDataSource(ds);
            //CrystalRptImportCntry.ReportSource = rptDoc;
            BindReportHeader();
            if (dt.Rows.Count == 0)
            {
                //rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
                //rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
                //rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;
                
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
        Session["CountryHeader"] = null;
        txtFromDt.Text = "";
        txtToDt.Text = "";
        drpUnit.SelectedIndex = 0;
        BindReport();
        
    }
    private void BindReport()
    {
        //rptDoc = new ReportDocument();
        //PortStatus ds = new PortStatus(); // .xsd file name
        DataTable dt = new DataTable();
        // Just set the name of data table
        dt.TableName = "dtImportCountry";
        dt = BindImportingCountry();
        //ds.Tables[2].Merge(dt);
        //ds.Tables["ImportingCountry"].Merge(dt);
        //rptDoc.Load(Server.MapPath("Report/ImportingCountry.rpt"));
        //set dataset to the report viewer.
        //rptDoc.SetDataSource(ds);
        //CrystalRptImportCntry.ReportSource = rptDoc;
        BindReportHeader();
        if (dt.Rows.Count == 0)
        {
            //rptDoc.ReportDefinition.Sections["Section2"].SectionFormat.EnableSuppress = true;
            //rptDoc.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
            //rptDoc.ReportDefinition.Sections["Section4"].SectionFormat.EnableSuppress = false;

        }
    }
    private DataTable BindImportingCountry()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataTable dt = new DataTable();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "3";
            MyProp.Unit = "MTs";
            MyProp.Id = "5";
            Client.Open();
            DataSet Ds = Client.GetImportingCountryRpt(MyProp);
            Client.Close();           
            //Session["dtlsImportCountry"] = Ds.Tables[1];
            drpPort.DataSource = Ds.Tables[0];
            drpPort.DataBind();
            drpPort.Items.Insert(0, "All");
            dt = Ds.Tables[1];
            DataTable dt2=Ds.Tables[2];  

            DataColumn dc1 = new DataColumn("Country");           
            DataColumn dc2 = new DataColumn("TotValue",typeof(Int64));
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);                   
            for (int i = 0; i < dt2.Rows.Count; i++ )
            {
                dt.Rows[i]["Country"] = dt2.Rows[i]["Country"];               
                dt.Rows[i]["TotValue"] = dt2.Rows[i]["TotValue"];
            }
            Session["dtlsImportCountry"] = dt;
             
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
        //rptDoc = new ReportDocument();
        //PortStatus ds = new PortStatus(); // .xsd file name          
        dt = (DataTable)Session["dtlsImportCountry"];
        dt.TableName = "dtImportCntry";
        //ds.Tables["ImportingCountry"].Merge(dt);
        //rptDoc.Load(Server.MapPath("Report/ImportingCountry.rpt"));
        //set dataset to the report viewer.
        //rptDoc.SetDataSource(ds);
        //CrystalRptImportCntry.ReportSource = rptDoc;
        BindReportHeader();

    }
    private void BindReportHeader()
    {       
        //TextObject TextObjPort = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextPortName"];
        //TextObject TextObjUnits = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextUnits"];       
        //TextObject TextObjFrom = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextFrom"];
        //TextObject TextObjTo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["TextTo"];
        //TextObject txtTopRec = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtTopRec"];
        //TextObject txtUnitBot = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtUnitBot"];

        //if (Session["CountryHeader"] == null)
        //{
        //    TextObjPort.Text = drpPort.SelectedItem.Text;          
        //    TextObjFrom.Text = txtFromDt.Text.Trim();
        //    TextObjTo.Text = txtToDt.Text.Trim();
        //    TextObjUnits.Text = drpUnit.SelectedItem.Text;
        //    txtTopRec.Text = drpTop.SelectedValue;
        //    CountryHdr = new ImportCountryHeader();
        //    CountryHdr.PortName = drpPort.SelectedItem.Text;
        //    CountryHdr.Units = drpUnit.SelectedItem.Text;
        //    CountryHdr.NOCIssueDtFrom = txtFromDt.Text;
        //    CountryHdr.NOCIssueDtTo = txtToDt.Text;
        //    CountryHdr.TopRec = drpTop.SelectedValue;
        //    Session["CountryHeader"] = CountryHdr;
        //}
        //else
        //{
        //    CountryHdr = new ImportCountryHeader();
        //    CountryHdr = (ImportCountryHeader)Session["CountryHeader"];
        //    TextObjPort.Text = CountryHdr.PortName;
        //    TextObjFrom.Text = CountryHdr.NOCIssueDtFrom;
        //    TextObjTo.Text = CountryHdr.NOCIssueDtTo;
        //    TextObjUnits.Text = CountryHdr.Units;
        //    txtTopRec.Text = CountryHdr.TopRec;
        //}
        //txtUnitBot.Text = TextObjUnits.Text;
        //if (TextObjFrom.Text == "")
        //{
        //    TextObjFrom.ObjectFormat.EnableSuppress = true;
        //    rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["LblFromDt"].ObjectFormat.EnableSuppress = true;
        //}

        //if (TextObjTo.Text == "")
        //{
        //    TextObjTo.ObjectFormat.EnableSuppress = true;
        //    rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["LblToDt"].ObjectFormat.EnableSuppress = true;
        //}
    }
}

class ImportCountryHeader
{
    internal string PortName { get; set; }
    internal string Units { get; set; }
    internal string NOCIssueDtFrom { get; set; }
    internal string NOCIssueDtTo { get; set; }
    internal string TopRec { get; set; }
}

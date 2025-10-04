using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: If you change the interface name "IAdminReport" here, you must also update the reference to "IAdminReport" in Web.config.
[ServiceContract]
public interface IAdminReport
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    string RejectProduct(string srno, string Remarks, string UpdatedBy);
    [OperationContract]
    DataSet GetSamplingPercentageReport(string From, string To);
    [OperationContract]
    DataSet GetImportValueReport();
    [OperationContract]
    DataSet GetProductCatReport(string Port, string from, string To);
    [OperationContract]
    DataSet GetSaMPLEReport();
    [OperationContract]
    DataSet GetQuantityReport();
    [OperationContract]
    DataSet GetSummary(string PortID);
    [OperationContract]
    string InsertProduct(string HScode, string Descr, string Remarks, string ReqBy, string srno, string UpdatedBy);
    [OperationContract]
    DataSet GetProductDetails(int SRNO);
    [OperationContract]
    DataSet GetProducts(string Qtype);
    [OperationContract]
    DataSet BindMonthReport(string Portid);
    [OperationContract]
    DataSet BindReport(ReportProp objFssai);

    [OperationContract]
    DataSet BindReportMonthly(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet BindPorts(int Mode);

    [OperationContract]
    DataSet BindReportBySampleCollection(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet BindYear(int Mode);

    [OperationContract]
    DataSet BindReportByQuantityofImport(int Mode, ReportProp objFssai);


    [OperationContract]
    DataSet GetAllImportProductforQntyUnit(int Mode, ReportProp prop);

    [OperationContract]
    DataSet Selectlabname(int Mode);

    [OperationContract]
    DataSet ShowReport(int Mode, ReportProp prop);


    [OperationContract]
    DataSet BindApprovedSample(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet BindApprovedNOC(int Mode, ReportProp objFssai);


    [OperationContract]
    DataSet fcoumtry_consignment(int qtype, ReportProp objFssai);

    [OperationContract]
    DataSet fcoumtry_consignmentLab(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet fcoumtry_consignmentProduct(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet fcoumtry_consignmentCountry(int Mode, ReportProp objFssai);

    [OperationContract]
    DataSet SelectCountry(int Mode);

    [OperationContract]
    DataSet GetLabsPorts();

    [OperationContract]
    DataSet ListOfProductsApproval();

    [OperationContract]
    DataSet GetProductdetailsForApprval(string SrNo, string HSCode);

    [OperationContract]
    DataSet GetApprovedRejectedPRoduct();


    [OperationContract]
    DataSet SelectFood_Category_Master();

    [OperationContract]
    DataSet Update_Food_Category_Master(ReportProp objReportProp);

    [OperationContract]
    string Delete_Food_Category_Master(string Id, string name);

    [OperationContract]
    DataSet SelectFood_Country_Master();

    [OperationContract]
    DataSet Insert_Consignment_details_master(ReportProp objReportProp);

    [OperationContract]
    DataSet Insert_SampleAckByLab(ReportProp objReportProp);

    [OperationContract]
    DataSet Bind_ddl_HsCode_Lab(string conId);

    [OperationContract]
    DataSet Update_HSCode(ReportProp objReportProp);

    [OperationContract]
    DataSet Insert_Admin_Food_Category(ReportProp objReportProp);

    [OperationContract]
    DataSet SelectFood_List(string search_HSCode, string search_Description);

    [OperationContract]
    DataSet GetConsignmentReport(string PortID);

    [OperationContract]
    DataSet SearchConsignmentsDetails(ReportProp MyProp);

    [OperationContract]
    DataSet GetPortStatus(ReportProp myProp);
    [OperationContract]
    DataSet GetNOCRpt(ReportProp myProp);
    [OperationContract]
    DataSet GetImportingCountryRpt(ReportProp myProp);
    [OperationContract]
    DataSet GetImportingProduct(ReportProp myProp);
    [OperationContract]
    DataSet GetTopImporterDtls(ReportProp myProp);
    [OperationContract]
    DataSet GetHSCodeDetails(ReportProp myProp);
    [OperationContract]
    int SaveFoodCategory(ReportProp myProp);
    [OperationContract]
    DataSet GetFoodCategoryDetails(ReportProp myProp);
    [OperationContract]
    int UpdateFoodCategoryDetails(ReportProp myProp);
    [OperationContract]
    DataSet GetTestDetails(ReportProp myProp);

    [OperationContract]
    DataSet View_HSCodeCatHistory(ReportProp objReportProp);
    //**********Added By Jitendra as on 14.06.2016****************************//
     [OperationContract]
    DataSet Insert_TempConsignment_details_master(ReportProp objReportProp);

}

[DataContract]
public class ReportProp
{

    public string _IECode, _CHA_IECode, _Result, _Name, _HsCode_New, _Description, _Food_Category, _Id, _Food_Country_Origin;

    [DataMember]
    public string Food_Country_Origin
    {
        get { return _Food_Country_Origin; }
        set { _Food_Country_Origin = value; }
    }

    [DataMember]
    public string Food_Category
    {
        get { return _Food_Category; }
        set { _Food_Category = value; }
    }

    [DataMember]
    public string Description
    {
        get { return _Description; }
        set { _Description = value; }
    }

    [DataMember]
    public string Id
    {
        get { return _Id; }
        set { _Id = value; }
    }

    [DataMember]
    public string HsCode_New
    {
        get { return _HsCode_New; }
        set { _HsCode_New = value; }
    }

    [DataMember]
    public string Name
    {
        get { return _Name; }
        set { _Name = value; }
    }


    [DataMember]
    public string Result
    {
        get { return _Result; }
        set { _Result = value; }
    }


    [DataMember]
    public string CHA_IECode
    {
        get { return _CHA_IECode; }
        set { _CHA_IECode = value; }
    }


    [DataMember]
    public string IECode
    {
        get { return _IECode; }
        set { _IECode = value; }
    }

    private string _FromDate;
    [DataMember]
    public string FromDate
    {
        get { return _FromDate; }
        set { _FromDate = value; }
    }

    private string _ToDate;
    [DataMember]
    public string ToDate
    {
        get { return _ToDate; }
        set { _ToDate = value; }
    }

    private string _Port;
    [DataMember]
    public string Port
    {
        get { return _Port; }
        set { _Port = value; }
    }


    private string _Year;
    [DataMember]
    public string Year
    {
        get { return _Year; }
        set { _Year = value; }
    }

    private string _LabID;
    [DataMember]
    public string LabID
    {
        get { return _LabID; }
        set { _LabID = value; }
    }

    private string _Hscode;
    [DataMember]
    public string Hscode
    {
        get { return _Hscode; }
        set { _Hscode = value; }
    }

    private string _Months;
    [DataMember]
    public string Months
    {
        get { return _Months; }
        set { _Months = value; }
    }

    private string _AOID;
    [DataMember]
    public string AOID
    {
        get { return _AOID; }
        set { _AOID = value; }
    }

    private string _Country;
    [DataMember]
    public string Country
    {
        get { return _Country; }
        set { _Country = value; }
    }

    private string _NOCIssuefrmDate;
    [DataMember]
    public string NOCIssuefrmDate
    {
        get { return _NOCIssuefrmDate; }
        set { _NOCIssuefrmDate = value; }
    }

    private string _NOCIssueToDate;
    [DataMember]
    public string NOCIssueToDate
    {
        get { return _NOCIssueToDate; }
        set { _NOCIssueToDate = value; }
    }

    private string _ConsignmentID;
    [DataMember]
    public string ConsignmentID
    {
        get { return _ConsignmentID; }
        set { _ConsignmentID = value; }
    }

    private string _BillOfEntry;
    [DataMember]
    public string BillOfEntry
    {
        get { return _BillOfEntry; }
        set { _BillOfEntry = value; }
    }

    private string _ApplicationCreateFrmDate;
    [DataMember]
    public string ApplicationCreateFrmDate
    {
        get { return _ApplicationCreateFrmDate; }
        set { _ApplicationCreateFrmDate = value; }
    }

    private string _ApplicationCreateToDate;
    [DataMember]
    public string ApplicationCreateToDate
    {
        get { return _ApplicationCreateToDate; }
        set { _ApplicationCreateToDate = value; }
    }
    [DataMember]
    public string QType { get; set; }
    [DataMember]
    public string AppSubmitOn { get; set; }
    [DataMember]
    public string NoOfDays { get; set; }
    [DataMember]
    public string AppSubmitType { get; set; }
    [DataMember]
    public string NocStatus { get; set; }
    [DataMember]
    public string ConsignSts { get; set; }
    [DataMember]
    public string Unit { get; set; }
    [DataMember]
    public string AppStsDtType { get; set; }
    [DataMember]
    public List<string> CountryName { get; set; }
    [DataMember]
    public string FlagStatus { get; set; }
    [DataMember]
    public string PmtType { get; set; }

    [DataMember]
    public List<string> HSCodes { get; set; }
    
    [DataMember]
    public string Manf_Name { get; set; }

    //******ADDED BY JITENDRA AS ON 14.06.2016
    private string _BoEDt;
    [DataMember]
    public string BoEDt
    {
        get { return _BoEDt; }
        set { _BoEDt = value; }
    }

    private string _CreatedBy;
    [DataMember]
    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }

    }

    private string _ConRefNo;
    [DataMember]
    public string ConRefNo
    {
        get { return _ConRefNo; }
        set { _ConRefNo = value; }
    }
    private string _IGM;
    [DataMember]
    public string IGM
    {
        get { return _IGM; }
        set { _IGM = value; }
    }
}

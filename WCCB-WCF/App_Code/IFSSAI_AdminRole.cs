using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Xml;
using DALClassLibraryLogicsoft;
// NOTE: If you change the interface name "IFSSAI_AdminRole" here, you must also update the reference to "IFSSAI_AdminRole" in Web.config.
[ServiceContract]
public interface IFSSAI_AdminRole
{
    [OperationContract]
    void DoWork();

    [OperationContract]
    AddNew CreateNewUser(AddNew myInputData);
    [OperationContract]
    int UpdateUserLoginDetails(AddNew objFSSAI);
    [OperationContract]
    bool GetUserExist(string UserID);
    [OperationContract]
    DataSet BindAllUsers(AddNew objFSSAI);
    [OperationContract]
    DataSet BindAoOfficers();
    [OperationContract]
    AddNew CreateNewInspectionUser(AddNew myInputData);
    [OperationContract]
    int UpdateInspectorLoginDetails(AddNew objFSSAI);
    [OperationContract]
    DataSet BindAllInspectionUsers();
    [OperationContract]
    AddNew CreateNewLabUser(AddNew myInputData);
    [OperationContract]
    int UpdateLabLoginDetails(AddNew objFSSAI);
    [OperationContract]
    DataSet BindAllLabUsers(AddNew objFSSAI);
    [OperationContract]
    DataSet GetAllInspectorsForApp();

    /// <summary>
    /// Admin Property Created By Sharad
    /// </summary>
    /// <param name="objFSSAI"></param>
    /// <returns></returns>

    [OperationContract]
    string ActivateDeactivateUser(AddNew objFSSAI);

    [OperationContract]
    string ActivateDeactivateLab(AddNew objFSSAI);

    [OperationContract]
    string UpdateUser(AddNew objFSSAI);

    [OperationContract]
    string UpdateLabUser(AddNew objFSSAI);


    /// <summary>
    /// Created By Sharad 21MAR2011
    /// </summary>
    /// <returns></returns>

    [OperationContract]
    DataSet GetApplicationByDate(string FromDT, string ToDT, string License, string chaname, string company);

    [OperationContract]
    DataSet BindApplicationForPayment(string SearchValue);


    [OperationContract]
    DataSet BindApprovedNOCBySearch(string AppID, string CHA, string fromdate, string Todate);

    [OperationContract]
    DataSet BindAppListForInspected(string SearchVal);

    [OperationContract]
    DataSet BindAppListForInspectedView(string AppID, string FromDT, string ToDT);

    [OperationContract]
    DataSet BindAppsForPaymentofLab();

    [OperationContract]
    DataSet BindAppsDetailsForPaymentofLab(string APPID);

    [OperationContract]
    string UpdateLabPayment(AddNew objFSSAI);


    [OperationContract]
    DataSet BindAppListForNOTInspected(string SearchVal);

    [OperationContract]
    DataSet BindPassedSampleListSubmittedToLabSearch(string AppID, string Prd, string Company, string FromDT, string ToDT);

    [OperationContract]
    DataSet BindFailSampleListSubmittedToLabSearch(string AppID, string Prd, string Company, string FromDT, string ToDT);

    [OperationContract]
    string AddDoc(AddNew objFSSAI);

    [OperationContract]
    string UpdateDoc(AddNew objFSSAI);

    [OperationContract]
    string DeleteDoc(AddNew objFSSAI);

    [OperationContract]
    DataSet BindRejectedApplicationForNOCSearch(string AppID, string CHA, string fromdate, string Todate);

    [OperationContract]
    DataSet BindApplicationForPendingPayment(string SearchValue);

    [OperationContract]
    DataSet BindAppListForNOTInspectedView(string AppID, string FromDT, string ToDT);

    [OperationContract]
    DataSet BindDocumentMaster();

    [OperationContract]
    string ActivateDeactivateInspector(AddNew objFSSAI);

    [OperationContract]
    DataSet BindInspectorUser(AddNew objFSSAI);

    [OperationContract]
    DataSet GetRejectApplicationByDate(string FromDT, string ToDT, string License, string chaname, string company);


    [OperationContract]
    DataSet BindApprovedApplicationForNOCSearch(string AppID, string CHA, string fromdate, string Todate);

    [OperationContract]
    DataSet BindRejectedNOCBySearch(string AppID, string CHA, string fromdate, string Todate);


    [OperationContract]
    DataSet BindPort(int Mode);

    [OperationContract]
    DataSet BindYear();

    [OperationContract]
    DataSet BindMonths(int Mode);

    [OperationContract]
    DataSet BindAPPSummary(int Mode, AddNew objFssai);



    [OperationContract]
    DataSet BindRejectedApplicationForNOC(AddNew objFssai);

    [OperationContract]
    DataSet BindFailSampleListSubmittedToLab(AddNew objFssai, string SearchVal);

    [OperationContract]
    DataSet BindRejectedNOC(AddNew objFssai);

    [OperationContract]
    DataSet RejectCHAApps(AddNew objFssai);

    [OperationContract]
    DataSet BindPassedSampleListSubmittedToLab(AddNew objFssai, string SearchVal);

    [OperationContract]
    DataSet BindApprovedApplicationForNOC(AddNew objFssai);

    [OperationContract]
    DataSet BindApprovedNOC(AddNew objFssai);

    [OperationContract]
    DataSet ApprovedCHAApps(AddNew objFssai);


    [OperationContract]
    string UpdateUserInsp(AddNew objFSSAI);

    [OperationContract]
    DataSet BindAPPStatus(AddNew objFSSAI);

    [OperationContract]
    DataSet GetWkly_Port_PerformenceReport(string Port);

    [OperationContract]
    DataSet GetDaily_Status_Report();

    [OperationContract]
    DataSet ApprovedCHAReg(AddNew objFSSAI);

    [OperationContract]
    DataSet ListAcceptApps(AddNew objFSSAI);

    [OperationContract]
    DataSet ListPassedSamples(AddNew objFSSAI);

    [OperationContract]
    DataSet ListIssuedNOC(AddNew objFSSAI);

    [OperationContract]
    DataSet RejectedCHAReg(AddNew objFSSAI);

    [OperationContract]
    DataSet ListRejectApps(AddNew objFSSAI);

    [OperationContract]
    DataSet ListFailedSamples(AddNew objFSSAI);

    [OperationContract]
    DataSet ListRejectedNOC(AddNew objFSSAI);

    [OperationContract]
    DataSet BindProduct(string Alpha);

    [OperationContract]
    DataSet BindCategory();

    [OperationContract]
    string TempProductInsert(string[] ProductName, AddNew objProp);

    [OperationContract]
    DataSet BindProductDetails(string SCatID);

    [OperationContract]
    string UpdateDetails(AddNew objProp);

    [OperationContract]
    DataSet ListProductCategory();

    [OperationContract]
    string InsertNewProductCategory(AddNew objProp);

    [OperationContract]
    int UpdateProductCategory(AddNew objFSSAI);

    [OperationContract]
    DataSet BindLabParameters(string Alpha, string SCatID);

    [OperationContract]
    DataSet Bind_TestParaVSCategoryDetails(string SCatID);

    [OperationContract]
    string Insert_TestVsCategory(string[] TestName, string[] TestCode, string[] TestMethod, string[] StandardVal, AddNew objProp);

    [OperationContract]
    string Update_TestParameterDetails(AddNew objProp);

    [OperationContract]
    string Delete_TestParameterDetails(AddNew objProp);

    [OperationContract]
    DataSet BindLaboratories();

    [OperationContract]
    DataSet Bind_LabVSTestScope();

    [OperationContract]
    //string Insert_LabVsTestingScope(string[] LABID, AddNew objProp);
    string Insert_LabVsTestingScope(string[] LABID, string[] Chem, string[] Bio, AddNew objProp);

    [OperationContract]
    string Update_LabVsTestingScope(AddNew objProp);

    [OperationContract]
    string Insert_LabVsTestingCategories(AddNew objProp);

    [OperationContract]
    DataSet BindCategoryVSLabs(string LABID);

    [OperationContract]
    DataSet BindSelectedCategorytoLabs(string LABID);

    [OperationContract]
    string Delete_LabVsTestingCategories(AddNew objProp);

    [OperationContract]
    string Update_Chem_LabVsTestingScope(AddNew objProp);

    [OperationContract]
    string Update_Bio_LabVsTestingScope(AddNew objProp);

    [OperationContract]
    DataSet BindTestCategory();

    [OperationContract]
    DataSet BindLabs(AddNew objProp);
    //tej
    [OperationContract]
    DataSet ListProductSubCategory();

    [OperationContract]
    string InsertNewSubProductCategory(string CCATID, string CSUBCATID, string SubCategoryName);

    [OperationContract]
    int UpdateProductSubCategory(string CCATID, string CSUBCATID, string SubCategoryName);

    [OperationContract]
    DataSet ListAO_Officers();

    [OperationContract]
    DataSet BindAllUsers_Inspection(AddNew objFSSAI);

    [OperationContract]
    AddNew CreateNewUser_InspectionOfficer(AddNew myInputData);

    [OperationContract]
    int UpdateUserLoginDetails_InspectionOfficer(AddNew objFSSAI);

    [OperationContract]
    string ActivateDeactivateUser_InspOfficer(AddNew objFSSAI);

    [OperationContract]
    string UpdateUser_InspectionOfficer(AddNew objFSSAI);

    [OperationContract]
    DataSet Fetch_alrets_inFIPS(string HSCode, string IECODE, string Cntry, string FrmDate, string ToDate);

    [OperationContract]
    DataSet Fetch_CountryList();

    [OperationContract]
    string Insert_alrets_inFIPS(string HSCode, string IECODE, string Cntry, string AlType, string FrmDate, string ToDate);

    [OperationContract]
    string Update_alrets_inFIPS(string ID, string Status);
    
    [OperationContract]
    int InsertForumDetails(AddNew ForumDtl);
    [OperationContract]
    DataSet GetUniqueId();
    [OperationContract]
    DataSet GetForumDtls(AddNew ForumDtl);
    [OperationContract]
    int UpdateForumDetails(AddNew ForumDtl);
    [OperationContract]
    DataSet SearchForumDetails(AddNew ForumDtl);
}

[DataContract]
public class AddNew
{
    private string _AOID;

    [DataMember]
    public string AOID
    {
        get { return _AOID; }
        set { _AOID = value; }
    }

    private string _ID;

    [DataMember]
    public string ID
    {
        get { return _ID; }
        set { _ID = value; }
    }

    private string _LabID;

    [DataMember]
    public string LabID
    {
        get { return _LabID; }
        set { _LabID = value; }
    }


    private string _initial;

    [DataMember]
    public string initial
    {
        get { return _initial; }
        set { _initial = value; }
    }

    private string _AOName;

    [DataMember]
    public string AOName
    {
        get { return _AOName; }
        set { _AOName = value; }
    }

    private string _Designation;

    [DataMember]
    public string Designation
    {
        get { return _Designation; }
        set { _Designation = value; }
    }

    private string _City;

    [DataMember]
    public string City
    {
        get { return _City; }
        set { _City = value; }

    }


    private string _StateCode;

    [DataMember]
    public string StateCode
    {
        get { return _StateCode; }
        set { _StateCode = value; }
    }

    private string _Email;

    [DataMember]
    public string Email
    {
        get { return _Email; }
        set { _Email = value; }
    }

    private string _Phone;

    [DataMember]
    public string Phone
    {
        get { return _Phone; }
        set { _Phone = value; }
    }
    private string _Mobile;

    [DataMember]
    public string Mobile
    {
        get { return _Mobile; }
        set { _Mobile = value; }
    }

    private string _Portid;

    [DataMember]
    public string Portid
    {
        get { return _Portid; }
        set { _Portid = value; }
    }

    private string _Messageoutput;

    [DataMember]
    public string Messageoutput
    {
        get { return _Messageoutput; }
        set { _Messageoutput = value; }
    }
    private string _UserID;
    [DataMember]
    public string UserID
    {
        get { return _UserID; }
        set { _UserID = value; }
    }
    private string _Pwd;
    [DataMember]
    public string Password
    {
        get { return _Pwd; }
        set { _Pwd = value; }
    }

    private string _Passwordold;
    [DataMember]
    public string Passwordold
    {
        get { return _Passwordold; }
        set { _Passwordold = value; }
    }

    private string _Ininitial;

    [DataMember]
    public string Ininitial
    {
        get { return _Ininitial; }
        set { _Ininitial = value; }
    }

    private string _InspOfficerName;

    [DataMember]
    public string InspOfficerName
    {
        get { return _InspOfficerName; }
        set { _InspOfficerName = value; }
    }

    private string _InDesignation;

    [DataMember]
    public string InDesignation
    {
        get { return _InDesignation; }
        set { _InDesignation = value; }
    }

    private string _InCity;

    [DataMember]
    public string InCity
    {
        get { return _InCity; }
        set { _InCity = value; }

    }


    private string _InStateCode;

    [DataMember]
    public string InStateCode
    {
        get { return _InStateCode; }
        set { _InStateCode = value; }
    }

    private string _InEmail;

    [DataMember]
    public string InEmail
    {
        get { return _InEmail; }
        set { _InEmail = value; }
    }

    private string _InPhone;

    [DataMember]
    public string InPhone
    {
        get { return _InPhone; }
        set { _InPhone = value; }
    }
    private string _InMobile;

    [DataMember]
    public string InMobile
    {
        get { return _InMobile; }
        set { _InMobile = value; }
    }

    private string _InAO_Officer;

    [DataMember]
    public string InAO_Officer
    {
        get { return _InAO_Officer; }
        set { _InAO_Officer = value; }
    }

    private string _LabName;

    [DataMember]
    public string LabName
    {
        get { return _LabName; }
        set { _LabName = value; }
    }

    private string _LabAddress;

    [DataMember]
    public string LabAddress
    {
        get { return _LabAddress; }
        set { _LabAddress = value; }
    }

    private string _LabCity;

    [DataMember]
    public string LabCity
    {
        get { return _LabCity; }
        set { _LabCity = value; }
    }

    private string _LabState;

    [DataMember]
    public string LabState
    {
        get { return _LabState; }
        set { _LabState = value; }

    }


    private string _LabPin;

    [DataMember]
    public string LabPin
    {
        get { return _LabPin; }
        set { _LabPin = value; }
    }

    private string _LabTel;

    [DataMember]
    public string LabTel
    {
        get { return _LabTel; }
        set { _LabTel = value; }
    }

    private string _LabFax;

    [DataMember]
    public string LabFax
    {
        get { return _LabFax; }
        set { _LabFax = value; }
    }
    private string _LabMobile;

    [DataMember]
    public string LabMobile
    {
        get { return _LabMobile; }
        set { _LabMobile = value; }
    }

    private string _LabEmail;

    [DataMember]
    public string LabEmail
    {
        get { return _LabEmail; }
        set { _LabEmail = value; }
    }
    private string _LabLogo;

    [DataMember]
    public string LabLogo
    {
        get { return _LabLogo; }
        set { _LabLogo = value; }
    }
    private string _LabShortName;

    [DataMember]
    public string LabShortName
    {
        get { return _LabShortName; }
        set { _LabShortName = value; }
    }

    private string _NablLogo;

    [DataMember]
    public string NablLogo
    {
        get { return _NablLogo; }
        set { _NablLogo = value; }
    }
    private string _NablCertNo;

    [DataMember]
    public string NablCertNo
    {
        get { return _NablCertNo; }
        set { _NablCertNo = value; }
    }

    private string _USERTYPE;

    [DataMember]
    public string USERTYPE
    {
        get { return _USERTYPE; }
        set { _USERTYPE = value; }
    }

    private string _XMLPayment;

    [DataMember]
    public string XMLPayment
    {
        get { return _XMLPayment; }
        set { _XMLPayment = value; }
    }


    private string _ApplicationID;

    [DataMember]
    public string ApplicationID
    {
        get { return _ApplicationID; }
        set { _ApplicationID = value; }
    }

    private string _Flag;

    [DataMember]
    public string Flag
    {
        get { return _Flag; }
        set { _Flag = value; }
    }

    private string _Sample;
    [DataMember]
    public string Sample
    {
        get { return _Sample; }
        set { _Sample = value; }
    }

    private string _AmountPaid;
    [DataMember]
    public string AmountPaid
    {
        get { return _AmountPaid; }
        set { _AmountPaid = value; }
    }

    private string _DDNo;
    [DataMember]
    public string DDNo
    {
        get { return _DDNo; }
        set { _DDNo = value; }
    }

    private string _DDDate;
    [DataMember]
    public string DDDate
    {
        get { return _DDDate; }
        set { _DDDate = value; }
    }

    private string _Bank;
    [DataMember]
    public string Bank
    {
        get { return _Bank; }
        set { _Bank = value; }
    }

    private string _Branch;
    [DataMember]
    public string Branch
    {
        get { return _Branch; }
        set { _Branch = value; }
    }

    private string _InspOfficerID;

    [DataMember]
    public string InspOfficerID
    {
        get { return _InspOfficerID; }
        set { _InspOfficerID = value; }
    }

    private string _InsID;

    [DataMember]
    public string InsID
    {
        get { return _InsID; }
        set { _InsID = value; }
    }

    private string _DocsID;

    [DataMember]
    public string DocsID
    {
        get { return _DocsID; }
        set { _DocsID = value; }
    }

    private string _Docs;

    [DataMember]
    public string Docs
    {
        get { return _Docs; }
        set { _Docs = value; }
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

    private string _Months;

    [DataMember]
    public string Months
    {
        get { return _Months; }
        set { _Months = value; }
    }

    private string _CategoryName;
    [DataMember]
    public string CategoryName
    {
        get { return _CategoryName; }
        set { _CategoryName = value; }
    }

    private string _HSCode;
    [DataMember]
    public string HSCode
    {
        get { return _HSCode; }
        set { _HSCode = value; }
    }

    private string _Product;
    [DataMember]
    public string Product
    {
        get { return _Product; }
        set { _Product = value; }
    }

    private string _CCATID;
    [DataMember]
    public string CCATID
    {
        get { return _CCATID; }
        set { _CCATID = value; }
    }

    private string _MCATID;
    [DataMember]
    public string MCATID
    {
        get { return _MCATID; }
        set { _MCATID = value; }
    }

    private string _TestID;
    [DataMember]
    public string TestID
    {
        get { return _TestID; }
        set { _TestID = value; }
    }

    private string _LABID;
    [DataMember]
    public string LABID
    {
        get { return _LABID; }
        set { _LABID = value; }
    }

    private string _Chem;
    [DataMember]
    public string Chem
    {
        get { return _Chem; }
        set { _Chem = value; }
    }

    private string _Bio;
    [DataMember]
    public string Bio
    {
        get { return _Bio; }
        set { _Bio = value; }
    }



    private string _StandardVal;
    [DataMember]
    public string StandardVal
    {
        get { return _StandardVal; }
        set { _StandardVal = value; }
    }

    private string _TestMethod;
    [DataMember]
    public string TestMethod
    {
        get { return _TestMethod; }
        set { _TestMethod = value; }
    }





    private string _SCatID;
    [DataMember]
    public string SCatID
    {
        get { return _SCatID; }
        set { _SCatID = value; }
    }

    private string _STID;
    [DataMember]
    public string STID
    {
        get { return _STID; }
        set { _STID = value; }
    }
    [DataMember]
    public int QType { get; set; }
    [DataMember]
    public string Topic { get; set; }
    [DataMember]
    public string Remark { get; set; }
    [DataMember]
    public string FileAttach { get; set; }
    [DataMember]
    public string TopicId { get; set; }
    [DataMember]
    public string TranId { get; set; }
}
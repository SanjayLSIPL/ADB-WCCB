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
// NOTE: If you change the interface name "IIMPORTER" here, you must also update the reference to "IIMPORTER" in Web.config.
[ServiceContract]
public interface IIMPORTER
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    ImporterDataTypes CreateNewUser(ImporterDataTypes myInputData);
    [OperationContract]
    DataSet BindStates();
    [OperationContract]
    DataSet BindDistrict(string state);
    [OperationContract]
    ImporterDataTypes UpdateAOPersons(ImporterDataTypes MyProp);
    [OperationContract]
    int DeleteAOPersons(string Importer_AuthPerson);
    [OperationContract]
    bool GetIECODEExist(string iecode);
    [OperationContract]
    int UpdateImporterLoginDetails(ImporterDataTypes objFSSAI);

    [OperationContract]
    DataSet BindApplicationListForClarifation(string IECODE, string SearchValue);

    /// <summary>
    /// Importer By Sharad
    /// </summary>
    /// <param name="IECode"></param>
    /// <returns></returns>

    [OperationContract]
    DataSet BindImporterApplicationForPayment(string IECode);

    [OperationContract]
    DataSet BindImporterProfile(string IECode);

    [OperationContract]
    DataSet BindReceipt(string ID);

    [OperationContract]
    DataSet BindAppOnHomePage(string IECode);

    [OperationContract]
    DataSet BindIMPDetails(string ConsignmentID, string LicenseNo);

    [OperationContract]
    DataSet BindMasterDetails_forApp(string IECODE, string RefNo);

    [OperationContract]
    DataSet GetTempDetails(string IECODE, string RefNo);

    [OperationContract]
    DataSet GetDocsDetails(string IECODE, string RefNo);

    [OperationContract]
    DataSet GetDocsDetails_IMP(string IECODE, string RefNo, string ConsignmentID);
    [OperationContract]
    string insert_Application(ImporterDataTypes MyProp);

    [OperationContract]
    DataSet BindApplications_NOC_Issued(string IECODE);

    [OperationContract]
    DataSet BindApplications_NOC_Rejected(string IECODE);

    [OperationContract]
    DataSet IMP_HOMEPAGE(string IECODE);

    [OperationContract]
    DataSet BindApplicationStatus(string IECODE);

    [OperationContract]
    DataSet Bind_AssignedInspApplications(string IECODE);

    [OperationContract]
    string insert_TempApplication(ImporterDataTypes MyProp);

    [OperationContract(Name = "GetDocumentDetails")]
    DataSet GetDocumentDetails(string UserId);

    [OperationContract(Name = "GetDocumentDetailsbyDocId")]
    DataSet GetDocumentDetails(ImporterDataTypes myProp);


    [OperationContract]
    int InsertDocDetails(ImporterDataTypes myProp);
    [OperationContract]
    int InsertComDocument(ImporterDataTypes myProp);
    [OperationContract]
    int DeleteDocument(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetAcknowledgeAppointments(ImporterDataTypes myProp);
    [OperationContract]
    int UpdateAckAppointments(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetAppointmentDtls(ImporterDataTypes myProp);
    [OperationContract]
    int UpdateNewAppointment(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetAcknowledgedAppointments(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetClarificationDoc(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetComDocDtls(ImporterDataTypes myProp);
    [OperationContract]
    int InsertDocforClarification(ImporterDataTypes myProp);
    [OperationContract]
    int DeleteDocforClarification(ImporterDataTypes myProp);
    [OperationContract]
    int UpdateDocforClarification(ImporterDataTypes myProp);
    [OperationContract]
    int UpdtComDocforClarification(ImporterDataTypes myProp);
    [OperationContract]
    DataSet BindApplications_NOC_IssuedSearch(ImporterDataTypes MyProp);
    [OperationContract]
    DataSet BindApplications_NOC_RejectedSearch(ImporterDataTypes MyProp);
    [OperationContract]
    int InsertNewNocAppByImp(ImporterDataTypes MyProp);
    [OperationContract]
    DataSet GetRectDiscrepancy(ImporterDataTypes myProp);
    [OperationContract]
    int UpdateDiscDetails(ImporterDataTypes myProp);
    [OperationContract]
    DataSet GetRejectedApp(ImporterDataTypes myProp);

    [OperationContract]
    DataSet GetAppForClarify(string AppID);

    [OperationContract]
    int ClearifiedByUser(ImporterDataTypes MyProp);

    [OperationContract]
    DataSet ApplicationTracker(string IECODE);

    //************Added By jitendra as on 04.08.2014********************//
    [OperationContract]
    int UpdateRejNewAppointment(ImporterDataTypes myProp);
    [OperationContract]
    int UpdateRejAckAppointments(ImporterDataTypes myProp);

    //***************************  Created by nandan rai date 05/02/2016
    [OperationContract]
    DataSet CkeckIECODE(string IECODE);
    [OperationContract]
    DataSet insert_Importer(ImporterDataTypes MyProp);
    [OperationContract]
    DataSet Bind_Importer(ImporterDataTypes MyProp);
    [OperationContract]
    DataSet GetCFSLocation(string PortId);

   

}

[DataContract]
public class ImporterDataTypes
{

    private string _PasswordOrg;
    [DataMember]
    public string PasswordOrg
    {
        get { return _PasswordOrg; }
        set { _PasswordOrg = value; }
    }

    private string _IECODE;
    [DataMember]
    public string IECODE
    {
        get { return _IECODE; }
        set { _IECODE = value; }
    }

    private string _DateofIssue;
    [DataMember]
    public string DateofIssue
    {
        get { return _DateofIssue; }
        set { _DateofIssue = value; }
    }

    private string _ValidUpto;
    [DataMember]
    public string ValidUpto
    {
        get { return _ValidUpto; }
        set { _ValidUpto = value; }

    }

    private string _IssueLocation;
    [DataMember]
    public string IssueLocation
    {
        get { return _IssueLocation; }
        set { _IssueLocation = value; }
    }

    private string _ImporterName;
    [DataMember]
    public string ImporterName
    {
        get { return _ImporterName; }
        set { _ImporterName = value; }
    }

    private string _ComapnyName;
    [DataMember]
    public string ComapnyName
    {
        get { return _ComapnyName; }
        set { _ComapnyName = value; }
    }


    private string _ImpAdd1;
    [DataMember]
    public string ImpAdd1
    {
        get { return _ImpAdd1; }
        set { _ImpAdd1 = value; }
    }


    private string _City;
    [DataMember]
    public string City
    {
        get { return _City; }
        set { _City = value; }
    }

    private string _State;
    [DataMember]
    public string State
    {
        get { return _State; }
        set { _State = value; }
    }

    private string _PIN;
    [DataMember]
    public string PIN
    {
        get { return _PIN; }
        set { _PIN = value; }
    }
    private string _Email;
    [DataMember]
    public string Email
    {
        get { return _Email; }
        set { _Email = value; }
    }

    private string _Mobile;
    [DataMember]
    public string Mobile
    {
        get { return _Mobile; }
        set { _Mobile = value; }
    }

    private string _VatNo;
    [DataMember]
    public string VatNo
    {
        get { return _VatNo; }
        set { _VatNo = value; }
    }
    private string _CSTNo;
    [DataMember]
    public string CSTNo
    {
        get { return _CSTNo; }
        set { _CSTNo = value; }
    }

    private string _PANNo;
    [DataMember]
    public string PANNo
    {
        get { return _PANNo; }
        set { _PANNo = value; }
    }

    private string _Importer_AuthPerson;
    [DataMember]
    public string Importer_AuthPerson
    {
        get { return _Importer_AuthPerson; }
        set { _Importer_AuthPerson = value; }
    }

    private string _Importer_Designation;
    [DataMember]
    public string Importer_Designation
    {
        get { return _Importer_Designation; }
        set { _Importer_Designation = value; }
    }
    private string _AOMobile;
    [DataMember]
    public string AOMobile
    {
        get { return _AOMobile; }
        set { _AOMobile = value; }
    }

    private string _AOEmail;
    [DataMember]
    public string AOEmail
    {
        get { return _AOEmail; }
        set { _AOEmail = value; }
    }
    private string _AOCity;
    [DataMember]
    public string AOCity
    {
        get { return _AOCity; }
        set { _AOCity = value; }
    }
    private string _XMLRCMC_Branch;
    [DataMember]
    public string XMLRCMC_Branch
    {
        get { return _XMLRCMC_Branch; }
        set { _XMLRCMC_Branch = value; }
    }

    private string _Std_Code;
    [DataMember]
    public string Std_Code
    {
        get { return _Std_Code; }
        set { _Std_Code = value; }
    }
    private string _TelePhone;
    [DataMember]
    public string TelePhone
    {
        get { return _TelePhone; }
        set { _TelePhone = value; }
    }
    private string _date_of_Estd;
    [DataMember]
    public string date_of_Estd
    {
        get { return _date_of_Estd; }
        set { _date_of_Estd = value; }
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

    private string _ModeofEntry, _PortofEntry, _IGMNumber, _Description, _TransitCountry, _TotalContainer, _TotalQuantity, _ContNo;
    [DataMember]
    public string ModeofEntry
    {
        get { return _ModeofEntry; }
        set { _ModeofEntry = value; }
    }
    [DataMember]
    public string PortofEntry
    {
        get { return _PortofEntry; }
        set { _PortofEntry = value; }
    }
    [DataMember]
    public string IGMNumber
    {
        get { return _IGMNumber; }
        set { _IGMNumber = value; }
    }
    [DataMember]
    public string Description
    {
        get { return _Description; }
        set { _Description = value; }
    }
    [DataMember]
    public string TransitCountry
    {
        get { return _TransitCountry; }
        set { _TransitCountry = value; }
    }
    [DataMember]
    public string TotalContainer
    {
        get { return _TotalContainer; }
        set { _TotalContainer = value; }
    }
    [DataMember]
    public string TotalQuantity
    {
        get { return _TotalQuantity; }
        set { _TotalQuantity = value; }
    }
    [DataMember]
    public string ContainerNo
    {
        get { return _ContNo; }
        set { _ContNo = value; }
    }

    private string _TelNoOff;
    [DataMember]
    public string TelNoOff
    {
        get { return _TelNoOff; }
        set { _TelNoOff = value; }
    }

    private string _TelNoRes;
    [DataMember]
    public string TelNoRes
    {
        get { return _TelNoRes; }
        set { _TelNoRes = value; }
    }

    private string _FaxNo;
    [DataMember]
    public string FaxNo
    {
        get { return _FaxNo; }
        set { _FaxNo = value; }
    }

    private string _ImportPurpose;
    [DataMember]
    public string ImportPurpose
    {
        get { return _ImportPurpose; }
        set { _ImportPurpose = value; }
    }

    private string _AppType;
    [DataMember]
    public string AppType
    {
        get { return _AppType; }
        set { _AppType = value; }
    }

    private string _ManufacturerDetails;
    [DataMember]
    public string ManufacturerDetails
    {
        get { return _ManufacturerDetails; }
        set { _ManufacturerDetails = value; }
    }
    private string _TelSTDoff;
    [DataMember]
    public string TelSTDoff
    {
        get { return _TelSTDoff; }
        set { _TelSTDoff = value; }
    }

    private string _FaxSTD;
    [DataMember]
    public string FaxSTD
    {
        get { return _FaxSTD; }
        set { _FaxSTD = value; }
    }

    private string _DocsUpload;
    [DataMember]
    public string DocsUpload
    {
        get { return _DocsUpload; }
        set { _DocsUpload = value; }
    }

    private string _ImportPurposeDetils;
    [DataMember]
    public string ImportPurposeDetils
    {
        get { return _ImportPurposeDetils; }
        set { _ImportPurposeDetils = value; }
    }

    private string _UserType;
    [DataMember]
    public string UserType
    {
        get { return _UserType; }
        set { _UserType = value; }
    }

    private string _DDIssuedate;
    [DataMember]
    public string DDIssuedate
    {
        get { return _DDIssuedate; }
        set { _DDIssuedate = value; }
    }

    private string _DDIssueBank;
    [DataMember]
    public string DDIssueBank
    {
        get { return _DDIssueBank; }
        set { _DDIssueBank = value; }
    }

    private string _DDBranchName;
    [DataMember]
    public string DDBranchName
    {
        get { return _DDBranchName; }
        set { _DDBranchName = value; }
    }

    private string _xmlContainer;
    [DataMember]
    public string xmlContainer
    {
        get { return _xmlContainer; }
        set { _xmlContainer = value; }
    }

    private string _RepName;
    [DataMember]
    public string RepName
    {
        get { return _RepName; }
        set { _RepName = value; }
    }

    private string _RepAddress;
    [DataMember]
    public string RepAddress
    {
        get { return _RepAddress; }
        set { _RepAddress = value; }
    }

    private string _RepContactNo;
    [DataMember]
    public string RepContactNo
    {
        get { return _RepContactNo; }
        set { _RepContactNo = value; }
    }

    private string _RepRollinCHA;
    [DataMember]
    public string RepRollinCHA
    {
        get { return _RepRollinCHA; }
        set { _RepRollinCHA = value; }
    }

    private string _PrefferedDateForSampling;
    [DataMember]
    public string PrefferedDateForSampling
    {
        get { return _PrefferedDateForSampling; }
        set { _PrefferedDateForSampling = value; }
    }

    private string _PrefferedTimeForSampling;

    [DataMember]
    public string PrefferedTimeForSampling
    {
        get { return _PrefferedTimeForSampling; }
        set { _PrefferedTimeForSampling = value; }
    }

    private string _SecurityQuestion;
    [DataMember]
    public string SecurityQuestion
    {
        get { return _SecurityQuestion; }
        set { _SecurityQuestion = value; }
    }

    private string _SecurityAnswer;
    [DataMember]
    public string SecurityAnswer
    {
        get { return _SecurityAnswer; }
        set { _SecurityAnswer = value; }
    }

    private string _InvoiceValue;
    [DataMember]
    public string InvoiceValue
    {
        get { return _InvoiceValue; }
        set { _InvoiceValue = value; }
    }

    private string _ExRate;
    [DataMember]
    public string ExRate
    {
        get { return _ExRate; }
        set { _ExRate = value; }
    }

    private string _ScanCopy;
    [DataMember]
    public string ScanCopy
    {
        get { return _ScanCopy; }
        set { _ScanCopy = value; }
    }

    private string _SourceCountry;

    [DataMember]
    public string SourceCountry
    {
        //function to get country list : MK
        get { return _SourceCountry; }
        set { _SourceCountry = value; }
    }


    private string _ConsignmentID, _BillofEntry, _HSCode, _Qty, _ItemDesc, _Unit, _NoofContainer, _CFSLocation, _SlNo, _SubSlNo, _CreatedOn, _CreatedBy;
    [DataMember]
    public string ConsignmentID
    {
        get { return _ConsignmentID; }
        set { _ConsignmentID = value; }
    }
    [DataMember]
    public string BillofEntry
    {
        get { return _BillofEntry; }
        set { _BillofEntry = value; }
    }
    [DataMember]
    public string HSCode
    {
        get { return _HSCode; }
        set { _HSCode = value; }
    }
    [DataMember]
    public string Qty
    {
        get { return _Qty; }
        set { _Qty = value; }
    }
    [DataMember]
    public string ItemDesc
    {
        get { return _ItemDesc; }
        set { _ItemDesc = value; }
    }
    [DataMember]
    public string Unit
    {
        get { return _Unit; }
        set { _Unit = value; }
    }
    [DataMember]
    public string NoofContainer
    {
        get { return _NoofContainer; }
        set { _NoofContainer = value; }
    }
    [DataMember]
    public string CFSLocation
    {
        get { return _CFSLocation; }
        set { _CFSLocation = value; }
    }
    [DataMember]
    public string SlNo
    {
        get { return _SlNo; }
        set { _SlNo = value; }
    }
    [DataMember]
    public string SubSlNo
    {
        get { return _SubSlNo; }
        set { _SubSlNo = value; }
    }
    [DataMember]
    public string CreatedOn
    {
        get { return _CreatedOn; }
        set { _CreatedOn = value; }
    }
    [DataMember]
    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    private string _BillofEntryDate;


    [DataMember]
    public string BillofEntryDate
    {
        get { return _BillofEntryDate; }
        set { _BillofEntryDate = value; }
    }

    private string _ConRefNo;
    [DataMember]
    public string ConRefNo
    {
        get { return _ConRefNo; }
        set { _ConRefNo = value; }
    }

    private int _docId;
    [DataMember]
    public int DocId
    {

        get { return _docId; }
        set { _docId = value; }

    }



    private string _validFrom;
    [DataMember]
    public string ValidFrom
    {

        get { return _validFrom; }
        set { _validFrom = value; }

    }

    private string _validTill;
    [DataMember]
    public string ValidTill
    {

        get { return _validTill; }
        set { _validTill = value; }


    }
    private string _fileName;
    [DataMember]
    public string FileName
    {

        get { return _fileName; }
        set { _fileName = value; }

    }

    private string _qType;
    [DataMember]
    public string QType
    {

        get { return _qType; }
        set { _qType = value; }


    }

    private string _docNm;
    [DataMember]
    public string DocName
    {

        get { return _docNm; }
        set { _docNm = value; }

    }

    private string _docFile;
    [DataMember]
    public string DocFile
    {

        get { return _docFile; }
        set { _docFile = value; }


    }

    private string _uploadBy;
    [DataMember]
    public string UploadedBy
    {

        get { return _uploadBy; }
        set { _uploadBy = value; }

    }

    private string _fileUploadDt;
    [DataMember]
    public string FileUploadDt
    {

        get { return _fileUploadDt; }
        set { _fileUploadDt = value; }


    }

    private string _appointmentDt;
    [DataMember]
    public string AppointmentDt
    {

        get { return _appointmentDt; }
        set { _appointmentDt = value; }

    }
    private string _appntTime;
    [DataMember]
    public string AppointmntTime
    {

        get { return _appntTime; }
        set { _appntTime = value; }

    }

    private string _updateBy;
    [DataMember]
    public string UpdatedBy
    {

        get { return _updateBy; }
        set { _updateBy = value; }

    }
    private string _userRemark;
    [DataMember]
    public string UserRemark
    {

        get { return _userRemark; }
        set { _userRemark = value; }


    }

    private string _reImpPurpose;
    [DataMember]
    public string ReImpPurpose
    {
        get { return _reImpPurpose; }
        set { _reImpPurpose = value; }
    }
    private string _reImpReason;
    [DataMember]
    public string ReImpReason
    {
        get { return _reImpReason; }
        set { _reImpReason = value; }

    }
    private string _discStatus;
    [DataMember]
    public string DiscStatus
    {

        get { return _discStatus; }
        set { _discStatus = value; }

    }
    private string _discDate;
    [DataMember]
    public string DiscDate
    {

        get { return _discDate; }
        set { _discDate = value; }

    }

    private string _SubImportPurpose;
    [DataMember]
    public string SubImportPurpose
    {
        get { return _SubImportPurpose; }
        set { _SubImportPurpose = value; }
    }

    private string _OtherImportPurpose;
    [DataMember]
    public string OtherImportPurpose
    {
        get { return _OtherImportPurpose; }
        set { _OtherImportPurpose = value; }
    }

    [DataMember]
    public string ItemCode { get; set; }

     [DataMember]
    public string NextDay { get; set; }

     //by vaseem on 02-01-014 for kboe
     [DataMember]
     public string IsKachaBOE { get; set; }
     [DataMember]
     public string BOEDocFile { get; set; }
    //End

     //by Jitendra as on 25-09-014 

     private string _AppointmentType;
     [DataMember]
     public string AppointmentType
     {
         get { return _AppointmentType; }
         set { _AppointmentType = value; }
     }
     // For Shelf Life Calculation
    private string _IGMDate;
    [DataMember]
    public string IGMDate
    {
        get { return _IGMDate; }
        set { _IGMDate = value; }
    }

    private string _ManfDate;
    [DataMember]
    public string ManfDate
    {
        get { return _ManfDate; }
        set { _ManfDate = value; }
    }
    private string _BBDate;
    [DataMember]
    public string BBDate
    {
        get { return _BBDate; }
        set { _BBDate = value; }
    }

    private string _INVOICE_SR_NO;
    [DataMember]
    public string INVOICE_SR_NO
    {
        //function to get country list : MK
        get { return _INVOICE_SR_NO; }
        set { _INVOICE_SR_NO = value; }
    }


    private string _MDComapnyName;
    [DataMember]
    public string MDComapnyName
    {
        get { return _MDComapnyName; }
        set { _MDComapnyName = value; }
    }

    private string _MDImpName;
    [DataMember]
    public string MDImpName
    {
        get { return _MDImpName; }
        set { _MDImpName = value; }
    }

    private string _MDDateEST;
    [DataMember]
    public string MDDateEST
    {
        get { return _MDDateEST; }
        set { _MDDateEST = value; }
    }

    private string _MDAddress;
    [DataMember]
    public string MDAddress
    {
        get { return _MDAddress; }
        set { _MDAddress = value; }
    }

    private string _MDStd;
    [DataMember]
    public string MDStd
    {
        get { return _MDStd; }
        set { _MDStd = value; }
    }

    private string _MDTelephone;
    [DataMember]
    public string MDTelephone
    {
        get { return _MDTelephone; }
        set { _MDTelephone = value; }
    }

    private string _MDCity;
    [DataMember]
    public string MDCity
    {
        get { return _MDCity; }
        set { _MDCity = value; }
    }

    private string _MDState;
    [DataMember]
    public string MDState
    {
        get { return _MDState; }
        set { _MDState = value; }
    }

    private string _MDState_Code;
    [DataMember]
    public string MDState_Code
    {
        get { return _MDState_Code; }
        set { _MDState_Code = value; }
    }

    private string _MDPIN;
    [DataMember]
    public string MDPIN
    {
        get { return _MDPIN; }
        set { _MDPIN = value; }
    }

    private string _MDPANNo;
    [DataMember]
    public string MDPANNo
    {
        get { return _MDPANNo; }
        set { _MDPANNo = value; }
    }

    private string _MDEmail;
    [DataMember]
    public string MDEmail
    {
        get { return _MDEmail; }
        set { _MDEmail = value; }
    }

    private string _MDMobile;
    [DataMember]
    public string MDMobile
    {
        get { return _MDMobile; }
        set { _MDMobile = value; }
    }

    private string _MDVAT;
    [DataMember]
    public string MDVAT
    {
        get { return _MDVAT; }
        set { _MDVAT = value; }
    }
    private string _MDCST;
    [DataMember]
    public string MDCST
    {
        get { return _MDCST; }
        set { _MDCST = value; }
    }

}
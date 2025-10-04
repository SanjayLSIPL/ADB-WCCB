using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: If you change the interface name "IReTest" here, you must also update the reference to "IReTest" in Web.config.
[ServiceContract]
public interface IReTest
{
    [OperationContract]
    void DoWork();

    [OperationContract]
    string ApplyForReTest(string ConsignmentID, string BOE, string HSCode, string Item, string SampleID, string Remarks, string User);

    [OperationContract]
    DataSet BindNewReTestCase(string AOID, string ConsignmentID, string ImporterName, string HsCode, string BOE);

    [OperationContract]
    string UpdateAO_Approval(string ConsignmentID, string BOE, string HSCode, string AO_Decision, string Remarks, string ItemCode, string User);

    [OperationContract]
    DataSet BindReTestCase_forPayment(string CHA);

    [OperationContract]
    int Insert_PaymentViaDD_details(ReTestProperties MyProp);

    [OperationContract]
    int Update_PaymentViaDD_details(ReTestProperties MyProp);

    [OperationContract]
    DataSet BindReTestCase_forPaymentApproval(string AOID, string ConsignmentID, string SourceC, string DDAmount, string DDIssuedBank, string DraftNo, string DDIssueFrmDate, string DDIssueToDate);

    [OperationContract]
    DataSet BindApplicationForDraftPaymentDetails(string AppID, string ItemCode);

    [OperationContract]
    string ApprovedDraftPayment(string ConsID, string AOID, string PGNumber, string Remark,string ItemCode);

    [OperationContract]
    string ClarifyDraftPayment(string ConsID, string AOID, string PGNumber, string Remark,string ItemCode);

    [OperationContract]
    string RejectDraftPayment(string ConsID, string AOID, string PGNumber, string Remark,string ItemCode);

    [OperationContract]
    DataSet BindSample_forForwarding_toLab(string AOID, string ConsignmentID, string SampleID, string Applicant, string Importer);

    [OperationContract]
    DataSet BindSample_Details(string SampleID);

    [OperationContract]
    int ForwardSampletoLab(string SamID, string ConsID, string Lab, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks);

    [OperationContract]
    DataSet BindaApplicationsInLab(string LabID);

    [OperationContract]
    DataSet BindSample_DetailsForAckn(string SampleID);

    [OperationContract]
    string InsertSampleAck(ReTestProperties Property);

    [OperationContract]
    DataSet BindPendingResults(string LabID);

    [OperationContract]
    DataSet BindPendingResults1(string LabID, string SampleID);

    [OperationContract]
    DataSet BindTestToPerform(string SampleID);

    [OperationContract]
    string InsertFileName(ReTestProperties Property);

    [OperationContract]
    string InsertResultFinal(ReTestProperties Property);

    [OperationContract]
    DataSet BindSample_forIssue_ofNOC(string AOID, string ConsignmentID, string SampleID, string Applicant, string Importer);

    [OperationContract]
    DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode, string SAM);

    [OperationContract]
    DataSet BindNOCCerificate(string AppID, string HSCode, string BOE);

    [OperationContract]
    DataSet Bind_Issued_NOC(string AOID, string ConsignmentID, string BOE, string Applicant, string Importer);


    [OperationContract]
    DataSet Bind_Rejected_NOC(string AOID, string ConsignmentID, string BOE, string Applicant, string Importer);

    [OperationContract]
    string ReTest_InserParameter(string sampleid, string parametername, string value, string result, string method, string remarks);
    [OperationContract]
    DataSet ReTest_GetTestedPara(string SampleID);
    [OperationContract]
    string ReTest_DelTestPara(string sampleid, string Paratested, string value, string result, string method);

    [OperationContract]
    DataSet BindPaymentDetails(string AppID, string ItemCode);

    [OperationContract]
    DataSet ReTestBindAllTestedForUploadFile(string LabID);

    [OperationContract]
    int Insert_SignedPDFReTest(string FileName, string SampleID, string LabID);

    [OperationContract]
    int Delele_SignedPDFReTest(string SampleID, string LabID);

    [OperationContract]
    DataSet ReTestBindAllDetails(string SampleID);

    [OperationContract]
    DataSet ReTestBindChemTestedDetails(string SampleID, string HS);

    [OperationContract]
    DataSet ReTestBindBioTestedDetails(string SampleID, string HS);

    [OperationContract]
    DataSet BindPendingResults1_Retest(string LabID, string SampleID);

    [OperationContract]
    DataSet BindSampleListSubmittedToLab(string AOID);

    [OperationContract]
    DataSet BindSampleListSubmittedToLabSearch(ReTestProperties MyProp);

    [OperationContract]
    DataSet RetestBinSampleDetails(string ConignmentID, string ItemCode);

    [OperationContract]
    int InsertPayment_Retest(ReTestProperties MyProp);

    //************Added By jitendra as on 05.12.2014********************//
  
    [OperationContract]
    DataSet CheckPaymentTimeStatus(string ConsiID, string ItemCode, string RetestFlag);
}

[DataContract]
public class ReTestProperties
{

    private string _SampleID;
    [DataMember]
    public string SampleID
    {

        get { return _SampleID; }
        set { _SampleID = value; }
    }

    private string _ConsignmentID;
    [DataMember]
    public string ConsignmentID
    {

        get { return _ConsignmentID; }
        set { _ConsignmentID = value; }
    }
    private string _SampleReceiptDate;
    [DataMember]
    public string SampleReceiptDate
    {

        get { return _SampleReceiptDate; }
        set { _SampleReceiptDate = value; }
    }
    private string _TypeofPacking;
    [DataMember]
    public string TypeofPacking
    {

        get { return _TypeofPacking; }
        set { _TypeofPacking = value; }
    }

    private string _PackingCondition;
    [DataMember]
    public string PackingCondition
    {

        get { return _PackingCondition; }
        set { _PackingCondition = value; }
    }

    private string _AnalysisStartDate;
    [DataMember]
    public string AnalysisStartDate
    {

        get { return _AnalysisStartDate; }
        set { _AnalysisStartDate = value; }
    }

    private string _TestResult;
    [DataMember]
    public string TestResult
    {

        get { return _TestResult; }
        set { _TestResult = value; }
    }

    private string _CreatedBy;
    [DataMember]
    public string CreatedBy
    {

        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    private string _CreatedOn;
    [DataMember]
    public string CreatedOn
    {

        get { return _CreatedOn; }
        set { _CreatedOn = value; }
    }

    private string _AnalysisEndDate;
    [DataMember]
    public string AnalysisEndDate
    {

        get { return _AnalysisEndDate; }
        set { _AnalysisEndDate = value; }
    }

    private string _ResultDeclarationdate;
    [DataMember]
    public string ResultDeclarationdate
    {

        get { return _ResultDeclarationdate; }
        set { _ResultDeclarationdate = value; }
    }

    private string _Remarks_If_Failed;
    [DataMember]
    public string Remarks_If_Failed
    {

        get { return _Remarks_If_Failed; }
        set { _Remarks_If_Failed = value; }
    }

    private string _ReportID;
    [DataMember]
    public string ReportID
    {

        get { return _ReportID; }
        set { _ReportID = value; }
    }

    private string _LabCodeNo;
    [DataMember]
    public string LabCodeNo
    {

        get { return _LabCodeNo; }
        set { _LabCodeNo = value; }
    }

    private string _SampleCondition;
    [DataMember]
    public string SampleCondition
    {
        get { return _SampleCondition; }
        set { _SampleCondition = value; }
    }

    private string _XMLPFAVALUE;
    [DataMember]
    public string XMLPFAVALUE
    {
        get { return _XMLPFAVALUE; }
        set { _XMLPFAVALUE = value; }
    }


    private string _SampleReceiptTime;
    [DataMember]
    public string SampleReceiptTime
    {
        get { return _SampleReceiptTime; }
        set { _SampleReceiptTime = value; }
    }

    private string _ExpectedAnalysisStart;
    [DataMember]
    public string ExpectedAnalysisStartDate
    {
        get { return _ExpectedAnalysisStart; }
        set { _ExpectedAnalysisStart = value; }
    }

    private string _ExpectedAnalysisEnd;
    [DataMember]
    public string ExpectedAnalysisEndDate
    {
        get { return _ExpectedAnalysisEnd; }
        set { _ExpectedAnalysisEnd = value; }
    }

    private string _DispatchDate;
    [DataMember]
    public string DispatchDate
    {
        get { return _DispatchDate; }
        set { _DispatchDate = value; }
    }

    private string _RemarkSC;
    [DataMember]
    public string RemarkSC
    {
        get { return _RemarkSC; }
        set { _RemarkSC = value; }
    }

    private string _RemarkPC;
    [DataMember]
    public string RemarkPC
    {
        get { return _RemarkPC; }
        set { _RemarkPC = value; }
    }

    private string _ItemCode;

    [DataMember]
    public string ItemCode
    {
        //function to get country list : MK
        get { return _ItemCode; }
        set { _ItemCode = value; }
    }


    private string _PrimaryPort;

    [DataMember]
    public string PrimaryPort
    {
        get { return _PrimaryPort; }
        set { _PrimaryPort = value; }
    }

    private string _ServiceTaxAmt;

    [DataMember]
    public string ServiceTaxAmt
    {
        //function to get country list : MK
        get { return _ServiceTaxAmt; }
        set { _ServiceTaxAmt = value; }
    }

    private string _NetAmount;

    [DataMember]
    public string NetAmount
    {
        //function to get country list : MK
        get { return _NetAmount; }
        set { _NetAmount = value; }
    }

    private string _Payment;

    [DataMember]
    public string Payment
    {
        //function to get country list : MK
        get { return _Payment; }
        set { _Payment = value; }
    }

    private string _Sample;

    [DataMember]
    public string Sample
    {
        //function to get country list : MK
        get { return _Sample; }
        set { _Sample = value; }
    }

    private string _CHA_LicenceNo;

    [DataMember]
    public string CHA_LicenceNo
    {
        get { return _CHA_LicenceNo; }
        set { _CHA_LicenceNo = value; }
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


    private string _port_id;
    [DataMember]
    public string port_id
    {
        get { return _port_id; }
        set { _port_id = value; }
    }

    private string _IssueLocation;

    [DataMember]
    public string IssueLocation
    {
        get { return _IssueLocation; }
        set { _IssueLocation = value; }
    }

    private string _CHAName;

    [DataMember]
    public string CHAName
    {
        get { return _CHAName; }
        set { _CHAName = value; }
    }

    private string _ComapnyName;

    [DataMember]
    public string ComapnyName
    {
        get { return _ComapnyName; }
        set { _ComapnyName = value; }
    }


    private string _CHAAdd1;

    [DataMember]
    public string CHAAdd1
    {
        get { return _CHAAdd1; }
        set { _CHAAdd1 = value; }
    }

    private string _CHAAdd2;

    [DataMember]
    public string CHAAdd2
    {
        get { return _CHAAdd2; }
        set { _CHAAdd2 = value; }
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

    private string _AOApproval;

    [DataMember]
    public string AOApproval
    {
        get { return _AOApproval; }
        set { _AOApproval = value; }
    }
    private string _AORemark;

    [DataMember]
    public string AORemark
    {
        get { return _AORemark; }
        set { _AORemark = value; }
    }

    private string _AOApprovedBy;

    [DataMember]
    public string AOApprovedBy
    {
        get { return _AOApprovedBy; }
        set { _AOApprovedBy = value; }
    }
    private string _AOApprovedOn;

    [DataMember]
    public string AOApprovedOn
    {
        get { return _AOApprovedOn; }
        set { _AOApprovedOn = value; }
    }


    private string _CHA_AuthPerson;

    [DataMember]
    public string CHA_AuthPerson
    {
        get { return _CHA_AuthPerson; }
        set { _CHA_AuthPerson = value; }
    }

    private string _Designation;

    [DataMember]
    public string Designation
    {
        get { return _Designation; }
        set { _Designation = value; }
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

    private string _SourceCountry;

    [DataMember]
    public string SourceCountry
    {
        //function to get country list : MK
        get { return _SourceCountry; }
        set { _SourceCountry = value; }
    }


    /// <summary>
    /// Property for Payment Gateway By Sharad
    /// </summary>

    private string _PGNo;

    [DataMember]
    public string PGNo
    {
        //function to get country list : MK
        get { return _PGNo; }
        set { _PGNo = value; }
    }
    private string _XMLRCMC_Port;
    [DataMember]
    public string XMLRCMC_Port
    {
        get { return _XMLRCMC_Port; }
        set { _XMLRCMC_Port = value; }
    }




    private string _BillofEntry, _HSCode, _Qty, _ItemDesc, _Unit, _NoofContainer, _CFSLocation, _SlNo, _SubSlNo;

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

    private string _IECODE, _BillofEntryDate, _imp_name;

    [DataMember]
    public string IECODE
    {
        get { return _IECODE; }
        set { _IECODE = value; }
    }

    [DataMember]
    public string BillofEntryDate
    {
        get { return _BillofEntryDate; }
        set { _BillofEntryDate = value; }
    }

    [DataMember]
    public string ImporterName
    {
        get { return _imp_name; }
        set { _imp_name = value; }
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
    /// <summary>
    /// 
    /// </summary>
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
    private string _AppliedBy;
    [DataMember]
    public string AppliedBy
    {
        get { return _AppliedBy; }
        set { _AppliedBy = value; }
    }
    private string _Inspector;
    [DataMember]
    public string Inspector
    {
        get { return _Inspector; }
        set { _Inspector = value; }
    }
    private string _PaymentType;
    [DataMember]
    public string PaymentType
    {
        get{ return _PaymentType; }
        set{ _PaymentType = value; }
    }

    //Added By ASAD as on 16/09/2014
    private string _UserID;
    [DataMember]
    public string UserID
    {
        get { return _UserID; }
        set { _UserID = value; }
    }

    private string _AdjustedAmount;
    [DataMember]
    public string AdjustedAmount
    {
        get { return _AdjustedAmount; }
        set { _AdjustedAmount = value; }
    }

    private string _VerifyStatus;
    [DataMember]
    public string VerifyStatus
    {
        get { return _VerifyStatus; }
        set { _VerifyStatus = value; }
    }

    private string _TxnRefID;
    [DataMember]
    public string TxnRefID
    {
        get { return _TxnRefID; }
        set { _TxnRefID = value; }
    }

    private string _TxnNo;
    [DataMember]
    public string TxnNo
    {
        get { return _TxnNo; }
        set { _TxnNo = value; }
    }

    private string _TxnResponseCode;
    [DataMember]
    public string TxnResponseCode
    {
        get { return _TxnResponseCode; }
        set { _TxnResponseCode = value; }
    }

    private string _TxnStatus;
    [DataMember]
    public string TxnStatus
    {
        get { return _TxnStatus; }
        set { _TxnStatus = value; }
    }


   //Added by Vaseem Ahmad on 11-4-2013 Start
    [DataMember]
    public string ManufactureDate { get; set; }
    [DataMember]
    public string BestbeforeDate { get; set; }
    [DataMember]
    public string RemarksVg_Nvg { get; set; }
    [DataMember]
    public string RemarksIngredients { get; set; }
    [DataMember]
    public string RemarksNI { get; set; }
    [DataMember]
    public string RemarksFA { get; set; }
    [DataMember]
    public string InstructionForUse { get; set; }
    [DataMember]
    public string LotBatchNo { get; set; }
    [DataMember]
    public string LabelDetailsSufficeint { get; set; }
    [DataMember]
    public string RefNo { get; set; }
    [DataMember]
    public string VolAndWeight { get; set; }

    [DataMember]
    public string PortId { get; set; }
    //End

    //ADDED BY JITENDRA AS ON 26.05.2014
    private string _PhysicalAppearance;
    [DataMember]
    public string PhysicalAppearance
    {
        get { return _PhysicalAppearance; }
        set { _PhysicalAppearance = value; }
    }
    //ADDED BY JITENDRA AS ON 03.06.2014
    private string _RegulationNo;
    [DataMember]
    public string RegulationNo
    {
        get { return _RegulationNo; }
        set { _RegulationNo = value; }
    }

 
    //ADDED BY JITENDRA AS ON 05.06.2014
    private string _RemarkSCforNotFIT;
    [DataMember]
    public string RemarkSCforNotFIT
    {
        get { return _RemarkSCforNotFIT; }
        set { _RemarkSCforNotFIT = value; }
    }

    private string _ReTestFlag;
    [DataMember]
    public string ReTestFlag
    {
        get { return _ReTestFlag; }
        set { _ReTestFlag = value; }
    }

    //********Added By Jitendra as on 29.10.2015************//
    [DataMember]
    public string ManufactureDetails { get; set; }
 
    //*************End*************************************//

    private string _MANF_FLAG;
    [DataMember]
    public string MANF_FLAG
    {

        get { return _MANF_FLAG; }
        set { _MANF_FLAG = value; }
    }

}
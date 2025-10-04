using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
// NOTE: If you change the interface name "ICHA" here, you must also update the reference to "ICHA" in Web.config.
[ServiceContract]
public interface ICHA
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    DataSet CHA_HOMEPAGE(string ChaLicense);
    [OperationContract]
    CompositeDataTypes CreateNewUser(CompositeDataTypes myInputData);
    [OperationContract]
    DataSet BindStates();
    [OperationContract]
    DataSet BindSourceCountry();
    [OperationContract]
    DataSet BindDistrict(string state);
    [OperationContract]
    DataSet BindPort();
    [OperationContract]
    DataSet BindImportPurpose();
    [OperationContract]
    DataSet GetAuthrisedPersonDetails(string CHALicense);
    [OperationContract]
    CompositeDataTypes UpdateAOPersons(CompositeDataTypes MyProp);
    [OperationContract]
    DataSet BindPortEntry(string PortID);
    [OperationContract]
    DataSet GetCHA_Details(string LicenseNo);
    [OperationContract]
    DataSet GetAllProductsForApp();
    [OperationContract]
    int DeleteAOPersons(string CHA_Auth_Person);
    [OperationContract]
    DataSet GetCFSAgnstPortForApp(string Portid);
    [OperationContract]
    string InsertTempDetails(CompositeDataTypes MyProp);
    [OperationContract]
    DataSet GetUnits();
    [OperationContract]
    DataSet GetTempDetails(string UserID, string ConRefNo);
    [OperationContract]
    DataSet Bind_Document(string UserID, string RefNo, string IECode);
    [OperationContract]
    string Get_DocumentID();
    [OperationContract]
    int insert_DocumentDetails(string DocID, string DocName, string FileName, string User, string IECODE, string DocType, string RefNo);
    [OperationContract]
    int insert_DocumentDetails_IMP(string ConsignmentID, string DocID, string DocName, string FileName,
         string IECODE, string DocType, string BillofEntry, string User, string RefNo);
    [OperationContract]
    string insert_TempApplication(CompositeDataTypes MyProp);
    [OperationContract]
    int Update_ImporterMaster(string IECODE, string importerName, string impAddress, string impPin, string impEmail, string impPhone);
    [OperationContract]
    DataSet Check_ImporterMaster(string IECODE);
    [OperationContract]
    bool GetCHALicenseExist(string CHA_LicenceNo);
    [OperationContract]
    DataSet BindApplicationForPayment(string CHA_LicenceNo, string SearchValue);
    [OperationContract]
    DataSet BindApplicationAtHomePage(string CHA_LicenceNo);
    [OperationContract]
    DataSet BindTotalSampleAtHomePage(string AppID);
    [OperationContract]
    DataSet BindCHAImportPermit(string CHA_LicenceNo);
    [OperationContract]
    int insert_CHAImportPermit(string CHALicenseNo, string ImportPermit, string PermitNo, string Permitdate);
    // By Sharad For Payment

    [OperationContract]
    int Insert_Payment_details(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet BindApplicationListForClarifation(string CHA_LicenceNo);

    [OperationContract]
    DataSet BindApplicationForClarifation(string AppID);

    [OperationContract]
    DataSet BindReceipt(string ID);

    [OperationContract]
    DataSet BindAmendedDoc(string AppID);

    [OperationContract]
    int ClarifyApplication(string AppID, string Remark, string Item, string CHA_Lic,string INVOICE_SR_NO);

    [OperationContract]
    int Update_DocumentDetails(string AppID, string DocID, string DocName, string FileName, string User, string IECODE, string CommonDocument);

    [OperationContract]
    int DeleteTempProductForGeneralApp(string CHA_Lic, string HSCODE, string ItemCode, string ConRefNo);

    [OperationContract]
    int DeleteTempProductForBulkApp(string CHA_Lic, string HSCODE, string IECODE, string BOE, string ConRefNo);

    [OperationContract]
    DataSet BindCHAApplicationCycle(string AppID);

    [OperationContract]
    DataSet BindCHAProfile(string ID);

    [OperationContract]
    DataSet BindApplications_NOC_Issued(string ChaLicenseNo);

    [OperationContract]
    int Insert_PaymentViaDD_details(CompositeDataTypes MyProp);

    [OperationContract]
    int Update_PaymentViaDD_details(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet BindPaymentOfDraft(string ConsignmentID);

    [OperationContract]
    DataSet BindApplicationAtHomePageHistory(string CHA_LicenceNo);

    [OperationContract]
    string insert_Application(string CHA_LicenceNo, string RefNo);

    [OperationContract]
    int insert_BOE_DocumentDetails(string DocID, string DocName, string FileName, string User, string BOE, string ConRefNo, string IECode, string PADR);

    [OperationContract]
    int Delete_BOE_TempDocumentDetails(string User, string ConRefNo);

    [OperationContract]
    DataSet BindImporterNameByIECODE(string IECODE);

    [OperationContract]
    DataSet BindManufacturerName(string CountryOPM);

    [OperationContract]
    string BindItemDescByHSCODE(string HSCODE);

    [OperationContract]
    int insert_CHARepresentative(string CHALicenseNo, string RepName, string RepAddress, string RepContactNos, string RepDesignation, string RepIDProof, string ConRefNo);

    [OperationContract]
    DataSet BindCHARepresentative(string CHA_LicenceNo, string ConRefNo);

    [OperationContract]
    int Delete_EO_TempDocumentDetails(string User, string ConRefNo);

    [OperationContract]
    int DeleteCHARepresentative(string CHA_Auth_Person, string CHA_LicenceNo, string ConRefNo);

    [OperationContract]
    DataSet BindAppDetailsFull(string AppID);

    [OperationContract]
    DataSet Check_ProductMaster(string HSCode);

    [OperationContract]
    DataSet BindReprsentative(string Name, string License);

    [OperationContract]
    DataSet BindApplications_NOC_Rejected(string ChaLicenseNo);

    [OperationContract]
    int Update_CHA_License(string fileName, string CHA_Lic);

    [OperationContract]
    int Update_CHA_PhotoID(string fileName, string CHA_Lic);

    [OperationContract]
    string insert_HSCode_Details(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet BindAppDetailsForCHA(string ConignmentID, string License);

    [OperationContract]
    DataSet Get_CHA_App_DocDetails(string AppID, string DocID, string DocName);

    [OperationContract]
    DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    int DeleteDocument(string CreatedBy, string DocID, string DocName);

    [OperationContract]
    DataSet BindApplicationStatus(string ChaLicenseNo);

    [OperationContract]
    DataSet Bind_AssignedInspApplications(string ChaLicenseNo);

    [OperationContract]
    DataSet GetAppClarify(string ConignmentID, string ChaLicenseNo);

    [OperationContract]
    int Delete_BOE_DocumentDetails(string CID);

    [OperationContract]
    int Delete_EO_DocumentDetails(string CID);

    [OperationContract]
    int insert_BOE_DocDetails(string DocID, string DocName, string FileName, string CID, string BOE);

    [OperationContract]
    int DeleteProductForGeneralApp(string CID, string HSCODE, string ItemCode);

    [OperationContract]
    CompositeDataTypes InsertProductDetails(CompositeDataTypes MyProp);

    [OperationContract]
    int DeleteCHARep(string CHA_Auth_Person, string CID);

    [OperationContract]
    int InsertCHARepresentative(string CID, string RepName, string RepAddress, string RepContactNos, string RepDesignation, string RepIDProof, string ChaLicense);

    [OperationContract]
    string Update_ClarifiedApplication(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet BindCHARepresentativeCL(string ConsignmentID, string CHA_LicenceNo);

    [OperationContract]
    int Insert_MPaymentViaDD_details(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet Get_PaidAppDetails(string CHA_LicenceNo);

    [OperationContract]
    int Update_MPaymentViaDD_details(CompositeDataTypes MyProp);

    [OperationContract]
    int Delete_PaymentViaDD_details(CompositeDataTypes MyProp);

    [OperationContract]
    DataSet Get_DraftApplications(string CHA_LicenceNo, string BOE);

    [OperationContract]
    DataSet Get_RefNo(string CHA_LicenceNo);

    [OperationContract]
    DataSet Delete_RefNoApplication(string CHA_LicenceNo, string ConRefNo);

    [OperationContract]
    DataSet Get_StorageTypes();

    [OperationContract]
    DataSet GetdeadApplication(string CreatedBy);

    [OperationContract]
    DataSet GetdeadApplication_INS(string CreatedBy);

    [OperationContract]
    int Delete_EUB_TempDocumentDetails(string User, string ConRefNo);
    [OperationContract]
    DataSet GetAcknowledgeAppointments(CompositeDataTypes myProp);
    [OperationContract]
    int UpdateAckAppointments(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetAppointmentDtls(CompositeDataTypes myProp);
    [OperationContract]
    int UpdateNewAppointment(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetAcknowledgedAppointments(CompositeDataTypes myProp);

    [OperationContract]
    DataSet GetRectDiscrepancy(CompositeDataTypes myProp);

    [OperationContract]
    int UpdateDiscDetails(CompositeDataTypes myProp);

    [OperationContract]
    DataSet BindApplications_NOC_IssuedSearch(CompositeDataTypes MyProp);
    [OperationContract]
    DataSet BindApplications_NOC_RejectedSearch(CompositeDataTypes MyProp);
    [OperationContract]
    DataSet Get_PaidAppDetailsSearch(CompositeDataTypes MyProp);
    [OperationContract]
    DataSet GetRejectedApp(CompositeDataTypes myProp);
    [OperationContract]
    int DeletTempDocDetails(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetAppntDtls(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetIECodeforDoc(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetComDocDtlsOfCHA(CompositeDataTypes myProp);
    [OperationContract]
    DataSet GetDocDtlsByIECode(CompositeDataTypes myProp);
    [OperationContract]
    DataSet BindDetailsforProduct(CompositeDataTypes myProp);

    //Edit Product
    [OperationContract]
    int Update_ProductDetails(CompositeDataTypes myProp);
    [OperationContract]
    DataSet BindDetailsforProductInBulk(CompositeDataTypes myProp);
    [OperationContract]
    int Delete_DocumentInClarificatin(CompositeDataTypes myProp);
    [OperationContract]
    int Update_ImporterInClarificatin(CompositeDataTypes myProp);


    [OperationContract]
    bool CheckDuplicateDraftNo(string DDNumber, string DDIssueDate);

    // Return second Sample
    [OperationContract]
    DataSet ListReturnSample(string Createdby);
    [OperationContract]
    DataSet ReturnSampleProcess(string SampleID);
    [OperationContract]
    int UpdateSampeCollect(string SampleId, string Remarks);
    [OperationContract]
    DataSet ListReturnSampleSearch(CompositeDataTypes MyProp);

    //By Vaseem Ahamad On 24-12-2013
    [OperationContract]
    int insert_ProductVsDocument(string strRefNo, string strItemCode, string strDocId, string strDocName, string strDocFile, string strIECode, string strUploadedBy);
    [OperationContract]
    int Delete_TempProductDocument(string User, string ConRefNo, string stritemcode);
    [OperationContract]
    int Delete_ProductDocument(string strCId, string stritemcode);
    [OperationContract]
   int Update_ProductVsDocument(string strCId,string strItemCode ,string strDocId,string strDocName,string strDocFile, string strIECode,string strUploadedBy);
    [OperationContract]
    bool CheckDuplicateBOE(string strBOE, string POE, string IGMNO, string BOEDt);// modify by jitendra as on 30/05/2014
    //End

    //Added by jitendra as on 25-feb-2014******//
    [OperationContract]
    int UpdateDocforClarificationInBulk(string ConsID, string DOCFile, string DocId, string DocName, string Ser_Num);
    [OperationContract]
    DataSet GetAppClarifyByConsId(string ConignmentID, string ChaLicenseNo);

    //**********************************//

    //by vaseem for kboe on 01-01-2014
    [OperationContract]
    DataSet BindListToUpdateKBE(string strCreatedBy);
    [OperationContract]
    DataSet Select_KBOE_LogByCID(string strConsignmentId);
    [OperationContract]
    void Insert_BillOfentry_Log(string strConsignmentId, string strBOENo, string strDocFile, string strCreadtedBy, string strBillOfEntryDate, string strRemarks);
    //end

    // Added By Vishwa For without Bill of entry On 20-02-2014

    [OperationContract]
    DataSet BindListWithoutBOE(string strCreatedBy);
    [OperationContract]
    DataSet GetBOEBYConsignmnetId(string strConsignmentId);
    [OperationContract]
    string UpdateBOE_Log(string strConsignmentId, string IECODE, string strBOENo, string strDocFile, string strCreadtedBy, string strBillOfEntryDate, string strRemarks, string Sr_NUM, string qtype);
    [OperationContract]
    DataSet BOEForClarification(string strCreatedBy);
    [OperationContract]
    DataSet BindPGDetailsForConsignment(string ConsId);
    [OperationContract]
    DataSet BindReceiptPG(string ID);

    //Added by jitendra as on 25-Apr-2014******//
    [OperationContract]
    int DeleteMerchantLogDetails(CompositeDataTypes MyProp);
    [OperationContract]
    int Insert_MerchantTranLog_details(CompositeDataTypes MyProp);

    //added by jitendra as on 05-05-2014
    [OperationContract]
    int Insert_SBIMerchantTranLog_details(CompositeDataTypes MyProp);

    //added by jitendra as on 30-05-2014
    [OperationContract]
    // bool CheckDuplicateBOEByConsID(string strBOE, string ConsigmentID);
    bool CheckDuplicateBOEByConsID(string strBOE, string ConsigmentID, string IGMNo, string PortID, string BOEDt);


    //added by jitendra as on 21-07-2014
    [OperationContract]
    DataSet CheckCHALicenceValidity(string LicenseNo);

    //added by jitendra as on 23-07-2014
    [OperationContract]
    DataSet CHAApplicationForApprovalRejection(string CHA_Lic, string status);
    //added by jitendra as on 24-07-2014
    [OperationContract]
    CompositeDataTypes UpdateUserProfile(CompositeDataTypes MyInputData);

    //*** Added by jitendra as on 25-07-2014**//
    [OperationContract]
    DataSet BindEditInfoDtls(string Cha_LicenseNo);
    [OperationContract]
    int InsertEditInfoDtls(string EditInfoID, string CHA_LicenseNo, string AOApproval, string LicenseIncrementId);
    //************************************//

    //Added by Asad (25072014)
    [OperationContract]
    int DeleteIGMDoc(string DOCID, string CONSIGNMENTID);

    [OperationContract]
    int Insert_IGM_Log(string strConsignmentId, string IGM, string strDocFile, string strDocFile1, string strCreadtedBy, string IGMDate, string strRemarks);

    //************Added By jitendra as on 05.08.2014********************//
    [OperationContract]
    DataSet Bind_Port_Active();
    [OperationContract]
    string Insert_Cha_Port(string Licenceno, string Portid, string ChangeRequestID);
    [OperationContract]
    string Delete_Cha_Port(string Licenceno, string Portid);
    //************Added By jitendra as on 14.08.2014********************//
    [OperationContract]
    DataSet CheckCHAProfileUpdateRequest(string LicenseNo);
    //***********Added by Asad as on 16-09-2014*************
    [OperationContract]
    int InsertPayment(CompositeDataTypes MyProp);

    //************Added By jitendra as on 01.08.2014********************//
    [OperationContract]
    int UpdateRejNewAppointment(CompositeDataTypes myProp);
    [OperationContract]
    int UpdateRejAckAppointments(CompositeDataTypes myProp);
    //************Added By jitendra as on 05.12.2014********************//
    [OperationContract]
    int CheckPayStatus(string ConsignID, string ItemCode, string RetestFlag);
    [OperationContract]
    DataSet CheckPaymentTimeStatus(string ConsiID, string ItemCode, string RetestFlag);
    [OperationContract]
    DataSet InsertGSTStatus(string ConsiID, string GSTNumber, string GSTHolderName, string Address);

    //************Added By jitendra as on 05.12.2014********************//
    [OperationContract]
    DataSet BindDetailsforTempProduct(CompositeDataTypes myProp);
    //************Added By jitendra as on 09.01.2015********************//
    [OperationContract]
    string UpdateTempDetails(CompositeDataTypes MyProp);


    [OperationContract]
    bool CheckCustomBOE(string strBOE, string POE, string IGMNO, string BOEDt, string Createdby);

    [OperationContract]
    DataSet CheckVIFeeStatus(string ConsignmentID);

    [OperationContract]
    DataSet AddVIFee(string ConsignmentID);

    [OperationContract]
    DataSet UpdateVIFee(string ConsignmentID);


    //************Added By jitendra as on 14.04.2015********************//
    [OperationContract]
    DataSet BindImporterMailID(string ConsignmentID);
    //**************End*************************************************//

    // CHA Upload Documents to get Appointment // added by vishwa

    [OperationContract]
    int InsertSupportingDocs(string ConsignmentID, string CFSLocation, string DocName, string DocumentPath);

    [OperationContract]
    DataSet GetSupportingDocs(string ConsignmentID, string CFSLocation);

    [OperationContract]
    int DeleteDoc(string DocID);

    [OperationContract]
    int DeleteClrDoc(string DocID);

    [OperationContract]
    int SubmitDoc(string ConsignmentID, string CFSLocation, string Remark);

    [OperationContract]
    int SubmitClrDoc(string ConsignmentID, string CFSLocation, string Remark);

    //************Added By jitendra as on 23.06.2015********************//
    [OperationContract]
    DataSet BindRejectedAppForProcessSearch(CompositeDataTypes MyProp);

    [OperationContract]
    int InsertPaymentVeriFication_Log(CompositeDataTypes MyProp); //************Added By jitendra on 04.01.2016 to insert payment verification time********************//

    [OperationContract]
    int Update_PaymentVeriFication_Log(string ConID, string TxnNO, string RespMsg, string RespCode); //************Added By Asad on 04.01.2016 to update payment verification response********************//


    //************Added By jitendra as on 30.01.2016********************//
    [OperationContract]
    string Update_PADR_ClarifiedApp(CompositeDataTypes MyProp);

    //*********************************************   Added By nandan Rai date 13/01/2016 *************************************  //
    [OperationContract]
    int insert_Specimen_Copy(int Qtype, string DocID, string ItemCode, string DocName, string FileName, string User, string ConRefNo, string IECODE);

    [OperationContract]
    int Delete_Specimen_Copy(string User, string ConRefNo, string docType);
    [OperationContract]
    int Delete_ProductVsDocuments(string strCId, string strItemCode, string strDocFile);

    // *************************************************   End Nandan Rai *****************************************************//
    //*********************************************   Added By nandan Rai date 01/05/2016 *************************************  //
    [OperationContract]
    DataSet GetAutoCompleteData(string CountryCode, string ManfName);
  
    [OperationContract]
    DataSet BOEUpdateFIPS(string qtype, string CHA_LicenceNo, string SearchValue);
  
    // *************************************************   End Nandan Rai *****************************************************//

    [OperationContract]
    bool Check_DupliacteBoE_Draft(string strBOE, string POE, string IGMNO, string BOEDt);// To check duplicate BoE for Draft Applications filed by AO (Added on: 22-06-2016)

    [OperationContract]
    DataSet BindHomePageDetails();
}
[DataContract]
public class CompositeDataTypes
{

    /// <summary>
    /// by vaseem on 01-01-02013
    /// </summary>
    /// 
    //Added By nadnan Rai date(01/02/2016)
    [DataMember]
    public string Expected_Date_Arrival { get; set; }

    [DataMember]
    public string PADR { get; set; }
    // End Nandan Rai

    [DataMember]
    public string IsKachaBOE { get; set; }

    [DataMember]
    public string IsWithoutBOE { get; set; }

    private string _upLoadBy;
    [DataMember]
    public string UploadBy
    {
        get { return _upLoadBy; }
        set { _upLoadBy = value; }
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

    private string _CountryImport;
    [DataMember]
    public string CountryImport
    {
        get { return _CountryImport; }
        set { _CountryImport = value; }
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

    private string _PGNoM;

    [DataMember]
    public string PGNoM
    {
        //function to get country list : MK
        get { return _PGNoM; }
        set { _PGNoM = value; }
    }

    private string _PType;

    [DataMember]
    public string PType
    {
        //function to get country list : MK
        get { return _PType; }
        set { _PType = value; }
    }

    private string _XMLRCMC_Port;
    [DataMember]
    public string XMLRCMC_Port
    {
        get { return _XMLRCMC_Port; }
        set { _XMLRCMC_Port = value; }
    }




    private string _ConsignmentID, _BillofEntry, _HSCode, _Qty, _ItemDesc, _Unit, _NoofContainer, _CFSLocation, _SlNo, _SubSlNo, _ItemDescAsOnBOE, _CreatedOn, _CreatedBy;
    [DataMember]
    public string ItemDescAsOnBOE
    {
        get { return _ItemDescAsOnBOE; }
        set { _ItemDescAsOnBOE = value; }

    }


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

    private string _ExporterDetails;
    [DataMember]
    public string ExporterDetails
    {
        get { return _ExporterDetails; }
        set { _ExporterDetails = value; }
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

    //For HSCode Request

    private string _HScode;
    [DataMember]
    public string HScode
    {
        get { return _HScode; }
        set { _HScode = value; }
    }

    private string _Product_Desc;
    [DataMember]
    public string Product_Desc
    {
        get { return _Product_Desc; }
        set { _Product_Desc = value; }
    }

    private string _Telephone;
    [DataMember]
    public string Telephone
    {
        get { return _Telephone; }
        set { _Telephone = value; }
    }

    private string _HSDoc1;
    [DataMember]
    public string HSDoc1
    {
        get { return _HSDoc1; }
        set { _HSDoc1 = value; }
    }

    private string _HSDoc2;
    [DataMember]
    public string HSDoc2
    {
        get { return _HSDoc2; }
        set { _HSDoc2 = value; }
    }

    private string _HSDoc3;
    [DataMember]
    public string HSDoc3
    {
        get { return _HSDoc3; }
        set { _HSDoc3 = value; }
    }

    private string _HSDoc4;
    [DataMember]
    public string HSDoc4
    {
        get { return _HSDoc4; }
        set { _HSDoc4 = value; }
    }

    private string _HSDoc5;
    [DataMember]
    public string HSDoc5
    {
        get { return _HSDoc5; }
        set { _HSDoc5 = value; }
    }

    private string _HSRemarks;
    [DataMember]
    public string HSRemarks
    {
        get { return _HSRemarks; }
        set { _HSRemarks = value; }
    }

    private string _RequestedBy;
    [DataMember]
    public string RequestedBy
    {
        get { return _RequestedBy; }
        set { _RequestedBy = value; }
    }

    private string _CHA_LicNumber;
    [DataMember]
    public string CHA_LicNumber
    {
        get { return _CHA_LicNumber; }
        set { _CHA_LicNumber = value; }
    }

    private string _Imp_IECode;
    [DataMember]
    public string Imp_IECode
    {
        get { return _Imp_IECode; }
        set { _Imp_IECode = value; }
    }

    private string _Your_Name;
    [DataMember]
    public string Your_Name
    {
        get { return _Your_Name; }
        set { _Your_Name = value; }
    }

    private string _ConRefNo;
    [DataMember]
    public string ConRefNo
    {
        get { return _ConRefNo; }
        set { _ConRefNo = value; }
    }

    private string _StorageCondition;
    [DataMember]
    public string StorageCondition
    {
        get { return _StorageCondition; }
        set { _StorageCondition = value; }
    }

    private string _SubImportPurpose;
    [DataMember]
    public string SubImportPurpose
    {
        get { return _SubImportPurpose; }
        set { _SubImportPurpose = value; }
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

    private string _qType;
    [DataMember]
    public string QType
    {

        get { return _qType; }
        set { _qType = value; }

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

    private string _PkgngType;
    [DataMember]
    public string PkgngType
    {
        get { return _PkgngType; }
        set { _PkgngType = value; }
    }

    private string _PkgsNo;
    [DataMember]
    public string PkgsNo
    {
        get { return _PkgsNo; }
        set { _PkgsNo = value; }
    }

    private string _COPM;
    [DataMember]
    public string COPM
    {
        get { return _COPM; }
        set { _COPM = value; }
    }
    private string _docId;
    [DataMember]
    public string DocId
    {
        get { return _docId; }
        set { _docId = value; }
    }


    private string _DDName;
    [DataMember]
    public string DDName
    {
        get { return _DDName; }
        set { _DDName = value; }
    }
    [DataMember]
    public string NextDay { get; set; }

    //Added By Jitendra as on 25/04/2014

   private string _MerchantTxnId;
    [DataMember]
    public string MerchantTxnId
    {
        get { return _MerchantTxnId; }
        set { _MerchantTxnId = value; }
    }


    //*****Added by Jitendra as on 24.07.2014********//

    private string _SupportingDOC1;
    [DataMember]
    public string SupportingDOC1
    {
        get { return _SupportingDOC1; }
        set { _SupportingDOC1 = value; }
    }


    private string _SupportingDOC2;
    [DataMember]
    public string SupportingDOC2
    {
        get { return _SupportingDOC2; }
        set { _SupportingDOC2 = value; }
    }

    private string _EditID;
    [DataMember]
    public string EditID
    {
        get { return _EditID; }
        set { _EditID = value; }
    }

    //*******ADDED BY ASAD FOR PAYMNET MODULE CHANGES 16-09-2014********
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

    //Added By Jitendra as on 18/06/2014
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
    private string _ReTestFlag;
    [DataMember]
    public string ReTestFlag
    {
        get { return _ReTestFlag; }
        set { _ReTestFlag = value; }
    }

    //********Added By jitendra ass on 23.06.2015***************//
    private string _Country;
    [DataMember]
    public string Country
    {
        get { return _Country; }
        set { _Country = value; }
    }

    private string _BOE;
    [DataMember]
    public string BOE
    {
        get { return _BOE; }
        set { _BOE = value; }
    }

    private string _BOEFromDate;
    [DataMember]
    public string BOEFromDate
    {
        get { return _BOEFromDate; }
        set { _BOEFromDate = value; }
    }

    private string _BOEToDate;
    [DataMember]
    public string BOEToDate
    {
        get { return _BOEToDate; }
        set { _BOEToDate = value; }
    }

    private string _AppliedFDate;
    [DataMember]
    public string AppliedFDate
    {
        get { return _AppliedFDate; }
        set { _AppliedFDate = value; }
    }


    private string _AppliedTDate;
    [DataMember]
    public string AppliedTDate
    {
        get { return _AppliedTDate; }
        set { _AppliedTDate = value; }
    }

    private string _Flag;
    [DataMember]
    public string Flag
    {
        get { return _Flag; }
        set { _Flag = value; }
    }
    //*********Added by Jitendra as on 14.01.2015
    private string _XmlAppInsert;
    [DataMember]
    public string XmlAppInsert
    {
        get { return _XmlAppInsert; }
        set { _XmlAppInsert = value; }
    }

    private string _PADRClr_Required;
    [DataMember]
    public string PADRClr_Required
    {
        get { return _PADRClr_Required; }
        set { _PADRClr_Required = value; }
    }
    private string _AirWayBillNO;
    [DataMember]
    public string AirWayBillNO
    {
        get { return _AirWayBillNO; }
        set { _AirWayBillNO = value; }
    }
    //**************End*******************************//
    // ******************  Added by Nandan Rai date(26/05/2016) for Manufacturing date in month and year only
    private string _ManfDate_Flag;
    [DataMember]
    public string ManfDate_Flag
    {
        get { return _ManfDate_Flag; }
        set { _ManfDate_Flag = value; }
    }
    //  End Nandan Rai

    // ******************  Added by mansi date(30/07/2018) for Product End Usage Details
    private string _EndUsageType;
    [DataMember]
    public string EndUsageType
    {
        get { return _EndUsageType; }
        set { _EndUsageType = value; }
    }

    // ******************  Added by mansi date(30/07/2018) for Product End Usage Details
    private string _EndUsageTypeOthers;
    [DataMember]
    public string EndUsageTypeOthers
    {
        get { return _EndUsageTypeOthers; }
        set { _EndUsageTypeOthers = value; }
    }
    //  End mansi

    private string _InvoiceNo;
    [DataMember]
    public string InvoiceNo
    {
        get { return _InvoiceNo; }
        set { _InvoiceNo = value; }
    }

    private string _InvoiceDate;
    [DataMember]
    public string InvoiceDate
    {
        get { return _InvoiceDate; }
        set { _InvoiceDate = value; }
    }
    private string _DescOfAnimal;
    [DataMember]
    public string DescOfAnimal
    {
        get { return _DescOfAnimal; }
        set { _DescOfAnimal = value; }
    }
    private string _ScientificName;
    [DataMember]
    public string ScientificName
    {
        get { return _ScientificName; }
        set { _ScientificName = value; }
    }
    private string _GrossQty;
    [DataMember]
    public string GrossQty
    {
        get { return _GrossQty; }
        set { _GrossQty = value; }
    }

    private string _GrossUnit;
    [DataMember]
    public string GrossUnit
    {
        get { return _GrossUnit; }
        set { _GrossUnit = value; }
    }

    private string _NetUnit;
    [DataMember]
    public string NetUnit
    {
        get { return _NetUnit; }
        set { _NetUnit = value; }
    }

    private string _ImportPermit;
    [DataMember]
    public string ImportPermit
    {
        get { return _ImportPermit; }
        set { _ImportPermit = value; }
    }
    private string _PermitNo;
    [DataMember]
    public string PermitNo
    {
        get { return _PermitNo; }
        set { _PermitNo = value; }
    }

    private string _PermitDate;
    [DataMember]
    public string PermitDate
    {
        get { return _PermitDate; }
        set { _PermitDate = value; }
    }

    //private string PermitDate;
    //[DataMember]
    //public string _PermitDate
    //{
    //    get { return PermitDate; }
    //    set { PermitDate = value; }
    //}

    private string _ImporterAddress;
    [DataMember]
    public string ImporterAddress
    {
        get { return _ImporterAddress; }
        set { _ImporterAddress = value; }
    }


    private string _ManufacturerAddress;
    [DataMember]
    public string ManufacturerAddress
    {
        get { return _ManufacturerAddress; }
        set { _ManufacturerAddress = value; }
    }

    private string _INVOICE_SR_NO;
    [DataMember]
    public string INVOICE_SR_NO
    {
        get { return _INVOICE_SR_NO; }
        set { _INVOICE_SR_NO = value; }
    }
}
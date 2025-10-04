using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

// NOTE: If you change the interface name "ILaboratory" here, you must also update the reference to "ILaboratory" in Web.config.
[ServiceContract]
public interface ILaboratory
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    DataSet BindApplicationdetails(string LabID, string AppID);
    [OperationContract]
    DataSet BindSampleSentForPayement(string LabID);
    [OperationContract]
    DataSet BindSampleForPayment(string LabID);
    [OperationContract]
    DataSet BindAllTested(string LabID);
    [OperationContract]
    DataSet BindaApplicationsInLab(string LabID);
    [OperationContract]
    DataSet BindPackType();
    [OperationContract]
    string InsertSampleAck(MyProperties Property);
    [OperationContract]
    DataSet BindPendingResults(string LabID);
    [OperationContract]
    DataSet BindPendingResults1(string LabID, string SampleID);
    [OperationContract]
    DataSet BindTestToPerform(string SampleID, string strCId, string strItemCode);
    [OperationContract]
    string InsertFileName(MyProperties Property);
    [OperationContract]
    string InsertResultFinal(MyProperties Property);
    [OperationContract]
    string NewPaymentApplication(string[] SamID, string[] ConID, string LabID, string AO_Name, double TotalPayment);

    [OperationContract]
    DataSet BindSampleNotFit(string LabID);
    [OperationContract]
    DataSet BindSampleNotFitDetails(string LabID, string SampleReceiptDate, string SampleID);
    [OperationContract]
    string InserParameter(string sampleid, string parametername, string value, string result, string method, string remarks);
    [OperationContract]
    DataSet GetTestedPara(string SampleID);
    [OperationContract]
    string DelTestPara(string sampleid, string Paratested, string value, string result, string method);

    [OperationContract]
    DataSet BindDocs(string SampleID);

    [OperationContract]
    DataSet AddParameterAdvance(string SampleID);

    [OperationContract]
    DataSet GetProfileDetails(string LabID);

    [OperationContract]
    int UpdateProfile(MyProperties MyInputData);

    [OperationContract]
    DataSet BindDeshBoard(string LabID);

    //Altaf 31-12-2012

    [OperationContract]
    int Insert_SignedPDF(string FileName, string SampleID, string LabID);

    [OperationContract]
    int Delele_SignedPDF(string SampleID, string LabID);

    [OperationContract]
    DataSet BindaApplicationsInLabsearch(MyProperties MyProp);

    [OperationContract]
    DataSet BindAllTestedSearch(MyProperties MyProp);

    [OperationContract]
    DataSet BindPendingResultsSearch(MyProperties MyProp);

    [OperationContract]
    DataSet BindAllTestedForUploadFile(string LabID);

    [OperationContract]
    DataSet GetLabClarificationDtls(MyProperties myProp);

    [OperationContract]
    DataSet GetChemDtlsforClarify(MyProperties myProp);

    [OperationContract]
    DataSet GetBioDtlsforClarify(MyProperties myProp);

    [OperationContract]
    int UpdateTestDetails(string[] ResultValue, string[] Remark, string[] unqId, MyProperties myProp);
    [OperationContract]
    DataSet GetAnalysisRpt(MyProperties myProp);
    [OperationContract]
    DataSet InsertlabRpt(MyProperties myProp);
    [OperationContract]
    DataSet GetLabClarifiedDtls(MyProperties myProp);
    [OperationContract]
    int UpdtClarificationDtls(MyProperties myProp);

    [OperationContract]
    string InserParameter_Old(string sampleid, string parametername, string value, string result, string method, string remarks);

    [OperationContract]
    string DelTestPara_Old(string sampleid, string Paratested, string value, string result, string method);

    [OperationContract]
    DataSet GetTestedPara_Old(string SampleID);

    [OperationContract]
    DataSet BindPendingResults1_Retest(string LabID, string SampleID);

    [OperationContract]
    DataSet BindPendingResults1_SentClarification(string LabID, string SampleID);
    [OperationContract]
    DataSet GetGeneratedAnalysisRpt(string LabID);
    [OperationContract]
    int UpdateParmeterResult(MyProperties myProp);
    [OperationContract]
    DataSet GetReTestedPara_Old(MyProperties myProp);
    //Added by Jitendra as on 09.07.2014
    [OperationContract]
    DataSet GetRetestTestedPara_Old(string SampleID);
    //

    //created by nandan rai (28/10/2015)
    [OperationContract]
    DataSet BindPandingAcknowledagement(string Labid);
    // end nandan rai
}

[DataContract]
public class MyProperties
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

    private string _Address;
    [DataMember]
    public string Address
    {
        get { return _Address; }
        set { _Address = value; }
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

    private string _FaxNumber;
    [DataMember]
    public string FaxNumber
    {
        get { return _FaxNumber; }
        set { _FaxNumber = value; }
    }

    private string _LabID;
    [DataMember]
    public string LabID
    {
        get { return _LabID; }
        set { _LabID = value; }
    }


    //-------------Search Penal------------------//
    private string _HSCode;
    [DataMember]
    public string HSCode
    {
        get { return _HSCode; }
        set { _HSCode = value; }
    }

    private string _DispatchFrmDate;
    [DataMember]
    public string DispatchFrmDate
    {
        get { return _DispatchFrmDate; }
        set { _DispatchFrmDate = value; }
    }

    private string _DispatchToDate;
    [DataMember]
    public string DispachToDate
    {
        get { return _DispatchToDate; }
        set { _DispatchToDate = value; }
    }

    private string _Result;
    [DataMember]
    public string Result
    {
        get { return _Result; }
        set { _Result = value; }
    }


    private string _ResultDeclaredfrmDate;
    [DataMember]
    public string ResultDeclaredfrmDate
    {
        get { return _ResultDeclaredfrmDate; }
        set { _ResultDeclaredfrmDate = value; }
    }


    private string _ResultDeclaredToDate;
    [DataMember]
    public string ResultDeclaredToDate
    {
        get { return _ResultDeclaredToDate; }
        set { _ResultDeclaredToDate = value; }
    }

    private string _SampleReceiptFromDate;
    [DataMember]
    public string SampleReceiptFromDate
    {
        get { return _SampleReceiptFromDate; }
        set { _SampleReceiptFromDate = value; }
    }

    private string _SampleReceiptToDate;
    [DataMember]
    public string SampleReceiptToDate
    {
        get { return _SampleReceiptToDate; }
        set { _SampleReceiptToDate = value; }
    }
    private string _qType;
    [DataMember]
    public string QType
    {
        get { return _qType; }
        set { _qType = value; }
    }

    private string _clarifyRmk;
    [DataMember]
    public string ClarifyRmk
    {
        get { return _clarifyRmk; }
        set { _clarifyRmk = value; }
    }
    [DataMember]
    public string ParameterName { get; set; }
    [DataMember]
    public string FssValue { get; set; }
    [DataMember]
    public string ResultValue { get; set; }
    [DataMember]
    public string Method { get; set; }
    [DataMember]
    public string ParamRemark { get; set; }
    [DataMember]
    public string UniqueId { get; set; }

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

    private string _Unit;
    [DataMember]
    public string Unit
    {
        get { return _Unit; }
        set { _Unit = value; }
    }
    //********Added By Jitendra as on 29.10.2015************//
    [DataMember]
    public string ManufactureDetails { get; set; }
    [DataMember]
    public string ItemCode { get; set; }
    //*************End*************************************//

    private string _MANF_FLAG;
    [DataMember]
    public string MANF_FLAG
    {

        get { return _MANF_FLAG; }
        set { _MANF_FLAG = value; }
    }
}


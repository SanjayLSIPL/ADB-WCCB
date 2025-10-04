using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

// NOTE: If you change the interface name "IInspectionOfficer" here, you must also update the reference to "IInspectionOfficer" in Web.config.
[ServiceContract]
public interface IInspectionOfficer
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    DataSet BindSampleGeneratedInForm1(string InsID, string ConID);
    [OperationContract]

    DataSet BindSampleGeneratedInForm(string InsID, string ConID, string ItemCode);
    [OperationContract]
    DataSet BindaAppAckByAO(string InsID);
    [OperationContract]
    CompositeDataTypes1 InsertSampleID(CompositeDataTypes1 MyInputData);
    [OperationContract]
    DataSet GetLastSampleid();
    [OperationContract]
    DataSet BindDropDowns();
    [OperationContract]
    DataSet BindAppforUpdateVisualInsp(string InsID);
    [OperationContract]
    DataSet BindSampleforUpdateVisualInsp(string InsID);

    [OperationContract]
    DataSet BindSampleforUpdateVisualInsp_BHQ();
    [OperationContract]
    DataSet BindUpdatedVisualInsp(string InsID);
    [OperationContract]
    DataSet BindUpdatedVisualInsp_BHQ();
    [OperationContract]
    int InsertVisual(CompositeDataTypes1 MyInputData);

    /// <summary>
    /// Sample Created on 25MAR2011
    /// </summary>
    /// <param name="InspID"></param>
    /// <param name="SearchVal"></param>
    /// <returns></returns>

    [OperationContract]
    DataSet BindSampleListForSumissionToLab(string InspID);

    [OperationContract]
    DataSet BindSampleForSumissionToLab(string ConsID, string SamID, string Item);

    [OperationContract]
    int ForwardSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DateDispatch, string CreatedBy, string TestToPerform, string Remarks);

    [OperationContract]
    DataSet BindSampleListSubmittedToLab(string InspID);

    [OperationContract]
    DataSet BindSampleForSubmittedToLab(string ConsID, string SamID);

    [OperationContract]
    DataSet BindAppDetailsForAppointinInspOfficer(string AppID, string ConID);


    [OperationContract]
    DataSet BindVisualInspection(string ConsID, string SamID, string Item);

    [OperationContract]
    DataSet BindSampleResendToLab(string ConsID, string SamID, string Item);

    [OperationContract]
    DataSet BindLabDetails(string ConsID, string SamID, string Item);

    [OperationContract]
    int ResendSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DateDispatch, string CreatedBy, string TestToPerform, string Remarks);

    [OperationContract]
    int SamplingNotDone(string ConsID, string DateDispatch, string CreatedBy, string Remarks);

    [OperationContract]
    DataSet InspectionLog(string InsID);

    [OperationContract]
    DataSet BindSampleGeneratedInFormNew(string InspOfficerID, string ConID, string ItemCode);

    [OperationContract]
    DataSet BindProfileDetailsForUpdate(string InspOfficerID, string InsOffCity);

    [OperationContract]
    int UpdateProfile(CompositeDataTypes1 MyInputData);

    [OperationContract]
    int UpdatePassword(CompositeDataTypes1 MyInputData);

    [OperationContract]
    DataSet INSPHome(string InspOfficerID);
    [OperationContract]
    DataSet GetAcknowledgedAppointments(CompositeDataTypes1 myProp);

    //Altaf 28-12-2012

    [OperationContract]
    int InsCFS_NotVisited(CompositeDataTypes1 objProp);

    [OperationContract]
    int InsSampleNotCollected(CompositeDataTypes1 objProp);

    [OperationContract]
    int InsRejRecom(CompositeDataTypes1 objProp);

    [OperationContract]
    int InsAllDetails(CompositeDataTypes1 objProp, string InspTime);

    //For Lab

    [OperationContract]
    DataSet AnalysisAndLabDetailsManual(CompositeDataTypes1 objProp);

    [OperationContract]
    DataSet AnalysisAndLabDetailsAuto(CompositeDataTypes1 objProp);

    [OperationContract]
    int InsertLabAuto(string portID, string[] SamID, string[] ConsID, string[] TransportMode, string DispatchDate, string InspOfficerID, string Remarks, string[] DisDate, string EndUsesRemarks);

    [OperationContract]
    DataSet BindAssignedLabGrid(string InspOfficerID, string ConsignmentID);
    [OperationContract]
    int InsertLabManual(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string[] TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks);

    [OperationContract]
    DataSet BindDescripencyDetai(CompositeDataTypes1 objProp);
    [OperationContract]
    DataSet ViewDescripencyDetail(CompositeDataTypes1 objProp);
    [OperationContract]
    DataSet BindFixedDescripencyDetail(CompositeDataTypes1 objProp);
    [OperationContract]
    DataSet GetDiscDetails(CompositeDataTypes1 myProp);
    [OperationContract]
    int UpdateDiscDetails(CompositeDataTypes1 myProp);
    [OperationContract]
    DataSet BindDescripencyDetaiLSearch(CompositeDataTypes1 objProp);
    [OperationContract]
    DataSet BindFixedDescripencyDetailSearch(CompositeDataTypes1 objProp);
    [OperationContract]
    DataSet GetPrdSampDtls(CompositeDataTypes1 myProp);
    [OperationContract]
    int GenerateSample(CompositeDataTypes1 myProp);
    [OperationContract]
    DataSet GetSampleDtls(CompositeDataTypes1 myProp);
    [OperationContract]
    DataSet GetSampleDtlsforSubToLab(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet GetAcknowledgedAppointmentsSearch(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet BindSampleforUpdateVisualInspSearch(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet GetDiscDetailsSearch(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet BindSampleListForSumissionToLabSearch(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet BindSampleListSubmittedToLabSearch(CompositeDataTypes1 MyProp);

    [OperationContract]
    DataSet BindUpdatedVisualInspSearch(CompositeDataTypes1 MyProp);

    [OperationContract]
    DataSet BindSelectedLab(string PortID);

    [OperationContract]
    DataSet InsertLabManual_OLD(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks, string LabsbySystem, string[] LabChangeReason);
    //int InsertLabManual_OLD(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks);

    [OperationContract]
    DataSet GetSampDtlsCFSLocWise(CompositeDataTypes1 myProp);

    [OperationContract]
    DataSet GetContainerDtls(CompositeDataTypes1 myProp);

    [OperationContract]
    int InsertInspPrdDetails(string xmlData);

    [OperationContract]
    DataSet Search(string Qtype, string ConsignmentID, string Sampleid, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string NOC, string InspID);

    // Reject Recommendation Clarification

    [OperationContract]
    DataSet RejRecommClarification(string CreatedBy);

    [OperationContract]
    int UpdateRejRecommClarification(string Remark, string Doc, string id, string ConsignmentId, string Itemcode);

    //

    // Reject Recommendation Assignment

    [OperationContract]
    DataSet GetRejRecAppointment(string InspID);

    [OperationContract]
    DataSet GetRejRecProduct(string Inspector, string ConsignmentID, string CFSLocation, string Itemcodes);

    [OperationContract]
    int CFS_NOT_Visited(string ConsignmentID, string Remark, string InspectionDate, string CreatedBy, string CFSLocation, string itemCode);
    [OperationContract]
    int VI_NOT_DONE(string ConsignmentID, string ReasonsSmplNotCol, string OthersNOT_INS, string InspectionDate, string CreatedBy, string CFSLocation, string itemCode);
    [OperationContract]
    int GererateSampleID(string ConsignmentID, string CFSLocation, string itemCode, string port, string inspector);

    [OperationContract]
    DataSet CheckLabSelectionLog(string AppID, string InsId);

    [OperationContract]
    int InsertLabSelection(string ConsID, string Lab, string InspOfficerID, string IP, string PortID);

    // for shelf life
    [OperationContract]
    DataSet BindPrdforUpdateDates(string InsID, string ConsId, string SampleID);

    [OperationContract]
    int Insert_LabelsDate_Log(string ConsId, string SampleId, string ManfDateOld, string ManfDateNew, string ExpDateOld, string ExpDateNew, string CreatedBy, string Filename, string Remark);

    // Forward Second Sample

    [OperationContract]
    int ForwardSecondSample(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks, string LabsbySystem, string[] LabChangeReason);

    // Application Assigned to TO for Scrutiny

    [OperationContract]
    DataSet BindApplicationForScrutiny(string InspectorID);

    [OperationContract]
    DataSet BindApplicationForScrutiny_BHQ();

    [OperationContract]
    DataSet BindApplicationForScrutinySearch(string AppId, string BOE, string Inspector);

    [OperationContract]
    int TO_DenyApplication(string ConsignmentID, string InspOfficerID, string INS_Remark);

    [OperationContract]
    int CheckRecalledApp(string Qtype, string ConsignmentID);

    //*****Added By Jitendra as on 23.06.2015*******************//

    [OperationContract]
    DataSet BindListNOC(string InspOfficerID);

    [OperationContract]
    DataSet SearchBindListNOC(CompositeDataTypes1 MyProp);

    [OperationContract]
    DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode, string Sr_Num, string InspOfficerID);

    [OperationContract]
    int SentSampForClarification(CompositeDataTypes1 myProp);

    [OperationContract]
    int RecommTONOC_NCC(string ConsID, string SampleID, string Status, string Remark, string InspOffID);

    [OperationContract]
    DataSet BindListSampleForNOC(string InspOfficerID);

    [OperationContract]
    DataSet SearchSampleListForNOC(CompositeDataTypes1 MyProp);

    [OperationContract]
    int InsertNOCLOG(string IPADDRESS, string USER, string BTN_CLICK, string CONSIGNMENTID, string BOE, string ITEMCODE, string STATUS, string REMARK);

    [OperationContract]
    int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode);

    [OperationContract]
    DataSet BindUserDetailsForMailMsg(string AppID);

    [OperationContract]
    DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet BindApprovedNOC(string InspID);

    [OperationContract]
    DataSet SearchBindApprovedNOC(CompositeDataTypes1 MyProp);

    [OperationContract]
    bool CheckSampleStatus(string Sampleid);
    //********End***********************************************//
    //*****Added By Nandan as on 28.10.2015*******************//
    [OperationContract]
    bool CheckSampleRecondedNOCStatus(string Sampleid);
    //********End***********************************************//
    [OperationContract]
    DataSet BindPortName(string portID);
    [OperationContract]
    DataSet BindUpdatedVisualInsp_INS(string InsID);
    [OperationContract]
    DataSet BindSampleforUpdateVisualInsp_INS(string InsID);
    [OperationContract]
    DataSet BindApplicationForScrutiny_AO(string InspectorID);
}

[DataContract]
public class CompositeDataTypes1
{
    private string _ItemCode;
    [DataMember]
    public string ItemCode
    {

        get { return _ItemCode; }
        set { _ItemCode = value; }
    }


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

    private string _InspOfficerID;
    [DataMember]
    public string InspOfficerID
    {

        get { return _InspOfficerID; }
        set { _InspOfficerID = value; }
    }

    private string _HSCode;
    [DataMember]
    public string HSCode
    {

        get { return _HSCode; }
        set { _HSCode = value; }
    }

    private string _Createdby;
    [DataMember]
    public string Createdby
    {

        get { return _Createdby; }
        set { _Createdby = value; }
    }

    private string _NoOfSMPL;
    [DataMember]
    public string NoOfSMPL
    {

        get { return _NoOfSMPL; }
        set { _NoOfSMPL = value; }
    }
    private string _SpecialConditions;
    [DataMember]
    public string SpecialConditions
    {

        get { return _SpecialConditions; }
        set { _SpecialConditions = value; }
    }

    private string _RemarksSpecialConditions;
    [DataMember]
    public string RemarksSpecialConditions
    {

        get { return _RemarksSpecialConditions; }
        set { _RemarksSpecialConditions = value; }
    }
    private string _Damages;
    [DataMember]
    public string Damages
    {

        get { return _Damages; }
        set { _Damages = value; }
    }

    private string _RemarksDamages;
    [DataMember]
    public string RemarksDamages
    {

        get { return _RemarksDamages; }
        set { _RemarksDamages = value; }
    }
    private string _Labeling;
    [DataMember]
    public string Labeling
    {

        get { return _Labeling; }
        set { _Labeling = value; }
    }
    private string _RemarksLabeling;
    [DataMember]
    public string RemarksLabeling
    {

        get { return _RemarksLabeling; }
        set { _RemarksLabeling = value; }
    }
    private string _PhysicalItems;
    [DataMember]
    public string PhysicalItems
    {

        get { return _PhysicalItems; }
        set { _PhysicalItems = value; }
    }

    private string _RemarkPhysicalItems;
    [DataMember]
    public string RemarkPhysicalItems
    {

        get { return _RemarkPhysicalItems; }
        set { _RemarkPhysicalItems = value; }
    }

    private string _Remarks;
    [DataMember]
    public string Remarks
    {

        get { return _Remarks; }
        set { _Remarks = value; }
    }

    private string _BOE;
    [DataMember]
    public string BillofEntry
    {

        get { return _BOE; }
        set { _BOE = value; }
    }

    private string _PackingType;
    [DataMember]
    public string PackingType
    {

        get { return _PackingType; }
        set { _PackingType = value; }
    }

    private string _PackingCondition;
    [DataMember]
    public string PackingCondition
    {

        get { return _PackingCondition; }
        set { _PackingCondition = value; }
    }

    private string _SamDate;
    [DataMember]
    public string SamDate
    {

        get { return _SamDate; }
        set { _SamDate = value; }
    }

    private string _SamTime;
    [DataMember]
    public string SamTime
    {

        get { return _SamTime; }
        set { _SamTime = value; }
    }

    private string _NSample;
    [DataMember]
    public string NSample
    {

        get { return _NSample; }
        set { _NSample = value; }
    }

    private string _RSample;
    [DataMember]
    public string RSample
    {

        get { return _RSample; }
        set { _RSample = value; }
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

    private string _City;
    [DataMember]
    public string City
    {

        get { return _City; }
        set { _City = value; }
    }


    private string _EncptPassword;
    [DataMember]
    public string EncptPassword
    {

        get { return _EncptPassword; }
        set { _EncptPassword = value; }
    }

    private string _Password;
    [DataMember]
    public string Password
    {

        get { return _Password; }
        set { _Password = value; }
    }

    private string _ID;
    [DataMember]
    public string ID
    {

        get { return _ID; }
        set { _ID = value; }
    }


    private string _UserType;
    [DataMember]
    public string UserType
    {

        get { return _UserType; }
        set { _UserType = value; }
    }

    private string _qType;
    [DataMember]
    public string QType
    {

        get { return _qType; }
        set { _qType = value; }

    }

    private string _portId;
    [DataMember]
    public string PortId
    {
        get { return _portId; }
        set { _portId = value; }
    }

    //Altaf 28-12-2012

    //private string _CFSVisitedY;
    //[DataMember]
    //public string CFSVisitedY
    //{
    //    get { return _CFSVisitedY; }
    //    set { _CFSVisitedY = value; }
    //}

    private string _CFSVisitedN;
    [DataMember]
    public string CFSVisitedN
    {
        get { return _CFSVisitedN; }
        set { _CFSVisitedN = value; }
    }

    private string _CFSRemarkNOTVisited;
    [DataMember]
    public string CFSRemarkNOTVisited
    {
        get { return _CFSRemarkNOTVisited; }
        set { _CFSRemarkNOTVisited = value; }
    }

    private string _ReqNewAppDT;
    [DataMember]
    public string ReqNewAppDT
    {
        get { return _ReqNewAppDT; }
        set { _ReqNewAppDT = value; }
    }



    private string _ReasonsSmplNotCol;
    [DataMember]
    public string ReasonsSmplNotCol
    {
        get { return _ReasonsSmplNotCol; }
        set { _ReasonsSmplNotCol = value; }
    }

    private string _OthersNOT_INS;
    [DataMember]
    public string OthersNOT_INS
    {
        get { return _OthersNOT_INS; }
        set { _OthersNOT_INS = value; }
    }

    private string _InspDate;
    [DataMember]
    public string InspDate
    {
        get { return _InspDate; }
        set { _InspDate = value; }
    }

    private string _SampleNotCollected_drp;
    [DataMember]
    public string SampleNotCollected_drp
    {
        get { return _SampleNotCollected_drp; }
        set { _SampleNotCollected_drp = value; }
    }

    private string _DetNonRec_txt;
    [DataMember]
    public string DetNonRec_txt
    {
        get { return _DetNonRec_txt; }
        set { _DetNonRec_txt = value; }
    }

    private string _RejRecomm_drp;
    [DataMember]
    public string RejRecomm_drp
    {
        get { return _RejRecomm_drp; }
        set { _RejRecomm_drp = value; }
    }

    private string _RemSampleNotDone_txt;
    [DataMember]
    public string RemSampleNotDone_txt
    {
        get { return _RemSampleNotDone_txt; }
        set { _RemSampleNotDone_txt = value; }
    }

    private string _AnyRectDisc;
    [DataMember]
    public string AnyRectDisc
    {
        get { return _AnyRectDisc; }
        set { _AnyRectDisc = value; }
    }

    private string _SpecialCondition;
    [DataMember]
    public string SpecialCondition
    {
        get { return _SpecialCondition; }
        set { _SpecialCondition = value; }
    }

    private string _RemarkSpclCond;
    [DataMember]
    public string RemarkSpclCond
    {
        get { return _RemarkSpclCond; }
        set { _RemarkSpclCond = value; }
    }

    private string _Damage;
    [DataMember]
    public string Damage
    {
        get { return _Damage; }
        set { _Damage = value; }
    }

    private string _RemarksDam;
    [DataMember]
    public string RemarksDam
    {
        get { return _RemarksDam; }
        set { _RemarksDam = value; }
    }

    private string _RemarksLabel;
    [DataMember]
    public string RemarksLabel
    {
        get { return _RemarksLabel; }
        set { _RemarksLabel = value; }
    }

    private string _PhysicalItemFound;
    [DataMember]
    public string PhysicalItemFound
    {
        get { return _PhysicalItemFound; }
        set { _PhysicalItemFound = value; }
    }

    private string _RemarksPhys;
    [DataMember]
    public string RemarksPhys
    {
        get { return _RemarksPhys; }
        set { _RemarksPhys = value; }
    }

    private string _PackagingType;
    [DataMember]
    public string PackagingType
    {
        get { return _PackagingType; }
        set { _PackagingType = value; }
    }

    private string _PackagingConditions;
    [DataMember]
    public string PackagingConditions
    {
        get { return _PackagingConditions; }
        set { _PackagingConditions = value; }
    }

    private string _SampleCollectionDate;
    [DataMember]
    public string SampleCollectionDate
    {
        get { return _SampleCollectionDate; }
        set { _SampleCollectionDate = value; }
    }

    private string _DiscDetails;
    [DataMember]
    public string DiscDetails
    {
        get { return _DiscDetails; }
        set { _DiscDetails = value; }
    }

    private string _RemDisc;
    [DataMember]
    public string RemDisc
    {
        get { return _RemDisc; }
        set { _RemDisc = value; }
    }

    private string _RemarkPackCond;
    [DataMember]
    public string RemarkPackCond
    {
        get { return _RemarkPackCond; }
        set { _RemarkPackCond = value; }
    }

    private DateTime _Time;
    [DataMember]
    public DateTime Time
    {
        get { return _Time; }
        set { _Time = value; }
    }
    private string _verifyRemark;
    [DataMember]
    public string VerifyRemark
    {

        get { return _verifyRemark; }
        set { _verifyRemark = value; }

    }

    private string _rectifyRemark;
    [DataMember]
    public string RectifyRemark
    {
        get { return _rectifyRemark; }
        set { _rectifyRemark = value; }

    }

    private string _discStatus;
    [DataMember]
    public string DiscStatus
    {

        get { return _discStatus; }
        set { _discStatus = value; }

    }

    private string _Country;
    [DataMember]
    public string Country
    {

        get { return _Country; }
        set { _Country = value; }

    }

    private string _ImporterName;
    [DataMember]
    public string ImporterName
    {

        get { return _ImporterName; }
        set { _ImporterName = value; }

    }

    private string _InspOfficerName;
    [DataMember]
    public string InspOfficerName
    {

        get { return _InspOfficerName; }
        set { _InspOfficerName = value; }

    }



    private string _AppointmentFromDate;
    [DataMember]
    public string AppointmentFromDate
    {

        get { return _AppointmentFromDate; }
        set { _AppointmentFromDate = value; }

    }

    private string _AppointmentToDate;
    [DataMember]
    public string AppointmentToDate
    {

        get { return _AppointmentToDate; }
        set { _AppointmentToDate = value; }

    }

    private string _AppliedBy;
    [DataMember]
    public string AppliedBy
    {

        get { return _AppliedBy; }
        set { _AppliedBy = value; }

    }

    private string _CfsLocation;
    [DataMember]
    public string CfsLocation
    {

        get { return _CfsLocation; }
        set { _CfsLocation = value; }

    }

    private string _VerFrmDate;
    [DataMember]
    public string VerFrmDate
    {

        get { return _VerFrmDate; }
        set { _VerFrmDate = value; }

    }

    private string _VerToDate;
    [DataMember]
    public string VerToDate
    {

        get { return _VerToDate; }
        set { _VerToDate = value; }

    }

    private string _ContainerNo;
    [DataMember]
    public string ContainerNo
    {

        get { return _ContainerNo; }
        set { _ContainerNo = value; }

    }

    private string _ContainerNoRemarks;
    [DataMember]
    public string ContainerNoRemarks
    {

        get { return _ContainerNoRemarks; }
        set { _ContainerNoRemarks = value; }

    }
    [DataMember]
    public string NotGroundContainer { get; set; }

    //*****Added By Jitendra as on 03.03.2015*******************//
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

    private string _InspectedBy;
    [DataMember]
    public string InspectedBy
    {

        get { return _InspectedBy; }
        set { _InspectedBy = value; }
    }

    private string _labCode;
    [DataMember]
    public string LabCode
    {
        get { return _labCode; }
        set { _labCode = value; }
    }

    private string _LabID;
    [DataMember]
    public string LabID
    {
        get { return _LabID; }
        set { _LabID = value; }
    }

    private string _remark;
    [DataMember]
    public string Remark
    {

        get { return _remark; }
        set { _remark = value; }

    }

   
}

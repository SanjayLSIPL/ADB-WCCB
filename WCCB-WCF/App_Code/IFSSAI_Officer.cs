using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;


// NOTE: If you change the interface name "IFSSAI_Officer" here, you must also update the reference to "IFSSAI_Officer" in Web.config.
[ServiceContract]
public interface IFSSAI_Officer
{
    [OperationContract]
    DataSet ReportAO_ConVsCat(string AOID);
    [OperationContract]
    DataSet Chart2(string AOID);
    [OperationContract]
    void DoWork();
    [OperationContract]
    string MarkAsDead(string ConssignmentID);

    [OperationContract]
    DataSet GetConsignmentDocsForLab(string ConsignmentID);

    [OperationContract]
    DataSet Search(string ConsignmentID, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string Port, string NOC);

    [OperationContract]
    DataSet GetWeeklyReport(string AOID, string Port, string FromDate, string Todate);
    [OperationContract]
    DataSet ChartFWDSmplToLab(string AOID);

    [OperationContract]
    DataSet BindAnalysisDetails(string ConsignmentID);

    [OperationContract]
    DataSet BindVisualInsPection(string ConsignmentID);

    [OperationContract]
    DataSet BindSampleGeneratedInForm1(string AOID, string ConID);

    [OperationContract]
    DataSet GetProductsForScrutiny(string ConsignmentID);

    [OperationContract]
    DataSet BindNONConCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet ChartClar_VS_Pending(string AOID);
    [OperationContract]
    DataSet BindAppScrutiny(string AppID);

    [OperationContract]
    DataSet GetCHA_REP(string ConsignmentID);
    [OperationContract]
    DataSet GetSamplingLabTestsDetails(string ConsignmentID, string AOID);

    [OperationContract]
    DataSet SearchEngin(FSSAIProperty myprop);
    [OperationContract]
    DataSet ImportDistributionReport(string FromDate, string ToDate);

    [OperationContract]
    DataSet ChartREJ_VS_NEW_ACCEPTED(string AOID);

    [OperationContract]
    DataSet BindWaitPaymentAppS(string AOID);

    [OperationContract]
    DataSet GetProducts(string ConsignmentID);

    [OperationContract]
    DataSet SampleCollectionDataProducttype(string FromDate, string ToDate);

    [OperationContract]
    DataSet BindRejected_Scrutiny(string AOID);

    [OperationContract]
    DataSet TimelinesIssuenoc(string FromDate, string ToDate);

    [OperationContract]
    DataSet SamplecollectionData(string FromDate, string ToDate);

    [OperationContract]
    DataSet GetSamplingDetails(string ConsignmentID);

    [OperationContract]
    DataSet FICSUpdatesReport();

    [OperationContract]
    DataSet QuantityInvoiceValue();
    [OperationContract]
    DataSet QuantityInvoiceValueIn();
    [OperationContract]
    DataSet BindPost();
    [OperationContract]
    DataSet GetConsignmentLabDocs(string ConsignmentID);
    [OperationContract]
    DataSet MonthlyStatusReport();
    [OperationContract]
    int VisibleToLab_YN(string ConID, string DocID, char Flag);
    [OperationContract]
    DataSet GetLabs(string AOID);
    [OperationContract]
    DataSet GetConsignmentDocs(string ConsignmentID);
    [OperationContract]
    DataSet BindInsreassign(string AOID);
    [OperationContract]
    DataSet BindChaApplicationForApproval(string portID, string ChaLNo, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate);
    [OperationContract]
    DataSet GetRecordsP(string AOID, string FromDT, string ToDT, string LabID);

    [OperationContract]
    DataSet ApprovedCHAView(string PortID, string ChaLicenSeNo, string ChaName, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate);

    [OperationContract]
    DataSet GetApplicationByDate(string FromDT, string ToDT, string AOID);

    [OperationContract]
    DataSet ApprovedCHAVFullView(string LicenseNo);

    [OperationContract]
    DataSet SearchChaApplicationForApproval(string portID, string CHA_Lic);

    [OperationContract]
    DataSet CHAApplicationForApprovalRejection(string CHA_Lic, string status);

    [OperationContract]
    int ApproveRejectApplication(FSSAIProperty objFSSAI);

    [OperationContract]
    int UpdateCHALoginDetails(FSSAIProperty objFSSAI);

    [OperationContract]
    int InsertVisualInsp(FSSAIProperty myprop);

    [OperationContract]
    DataSet BindNewAppForProcess(string InspOfficerID);

    [OperationContract]
    DataSet BindNewAppDetailsForProcess(string AOID);

    [OperationContract]
    DataSet BindAppDetailsForProcess(string AppID);

    [OperationContract]
    int ForwardApplication(FSSAIProperty objFSSAI);

    [OperationContract]
    DataSet BindAppListForAppointinInspOfficer(string AOID);
    [OperationContract]
    DataSet SearchApplistForAppointinInspOfficer(string AOID, string consignmentID, string SourceCountry, string BOES, string IECODES, string BOEFdate, string BOEToDate, string FromDate, string Todate);
    [OperationContract]
    DataSet BindAppDetailsForAppointinInspOfficer(string ConignmentID, string AOID);

    [OperationContract]
    DataSet BindAppDetailsForAppointinInspOfficer_BHQ(string ConignmentID);

    [OperationContract]
    int UpdateAppForAppointInspOfficer(string ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks);

    [OperationContract]
    DataSet BindSampleListForSumissionToLab(string AOID);

    [OperationContract]
    DataSet BindSampleForSumissionToLab(string ConsID, string SamID, string Item);

    [OperationContract]
    int ForwardSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks);

    [OperationContract]
    DataSet BindAmenedAppListForProcess(string AOID);

    [OperationContract]
    DataSet BindAmenedAppForProcess(string AppID);

    [OperationContract]
    DataSet GetVIHistory(string ConsignmentID);

    [OperationContract]
    DataSet GetScrutinyDetails(string ConsignmentID);

    [OperationContract]
    int InsertVisualInspNotDone(FSSAIProperty myprop);

    [OperationContract]
    int ForwardAmendedApplication(FSSAIProperty objFSSAI);

    [OperationContract]
    DataSet BindAppListForAppointedInspOfficer(string AOID);

    [OperationContract]
    DataSet BindSampleListSubmittedToLab(string AOID);

    [OperationContract]
    DataSet BindAppDetailsForAppointedInspOfficer(string ConignmentID, string AOID);

    [OperationContract]
    DataSet BindSampleForSubmittedToLab(string ConsID, string SamID);

    [OperationContract]
    DataSet BindListNOC(string AOID);

    [OperationContract]
    DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode, string Sr_Num);

    [OperationContract]
    int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode, string INVOICE_SR_NO);

    [OperationContract]
    DataSet BindApprovedNOC(string AOID);


    [OperationContract]
    DataSet BindApprovedNOCRDD(string AOID);

    [OperationContract]
    DataSet BindApprovedNOC_BHQ();

    [OperationContract]
    DataSet BindRejectedNOC(string AOID);

    [OperationContract]
    DataSet BindRejectedNOCRDD(string AOID);

    [OperationContract]
    DataSet BindRejectedNOC_BHQ();
    [OperationContract]
    DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet BindAOHOMEStatus(string AOID, string Year);

    [OperationContract]
    DataSet BindClarificationAppForProcess(string AOID, string SearchVal);

    [OperationContract]
    DataSet BindClarificationAppDetailsForProcess(string AOID);

    [OperationContract]
    DataSet BindRejectedAppForProcess(string AOID);

    [OperationContract]
    DataSet BindRejectedAppForProcess_BHQ();

    [OperationContract]
    DataSet BindRejectedAppDetailsForProcess(string AOID);


    [OperationContract]
    DataSet BindResubmitAppDetailsForProcess(string InspOfficerID);

    [OperationContract]
    DataSet BindAppWaitingForPayment(string AOID);


    [OperationContract]
    DataSet BindWaitPaymentAppDetailsForProcess(string AOID);

    [OperationContract]
    DataSet BindAppDetailsForCHA(string ConignmentID);

    [OperationContract]
    DataSet BindAppDetailsForCHAConsignment(string ConignmentID);

    [OperationContract]
    DataSet BindApplicationForDraftPayment(string AOID, string ConsignmentID, string SourceC, string DDAmount, string DDIssuedBank, string DraftNo, string DDIssueFrmDate, string DDIssueToDate, string BOE);

    [OperationContract]
    DataSet BindApplicationForDraftPaymentDetails(string AppID);

    [OperationContract]
    string ApprovedDraftPayment(string ConsID, string AOID, string PGNumber, string Remark);

    [OperationContract]
    string ClarifyDraftPayment(string ConsID, string AOID, string PGNumber, string Remark);

    [OperationContract]
    string RejectDraftPayment(string ConsID, string AOID, string PGNumber, string Remark);

    [OperationContract]
    DataSet BindApplicationAtHomePageHistory(string AIOD);

    [OperationContract]
    DataSet BindAppsForPaymentofLab(string AOID, string InvoiceNo, string Labname);

    [OperationContract]
    DataSet BindAppsDetailsForPaymentofLab(string AOID, string APPID);

    [OperationContract]
    string UpdateLabPayment(FSSAIProperty objFSSAI);

    [OperationContract]
    DataSet BindCHADetails(string License);

    [OperationContract]
    DataSet BindYearAtHome(string AOID);

    [OperationContract]
    DataSet BindApplicationStatus(string AOID);

    [OperationContract]
    DataSet BindApplicationStatusDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindApplicationIssuedNocDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindClarificationAppListDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindScrutinyRejectedAppDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindSampleNotFitForAnalysis(string AOID);

    [OperationContract]
    string UpdateAppForAppointInspOfficerGrid(FSSAIProperty objFSSAI);

    [OperationContract]
    DataSet BindSampleAcknowledgeByLab(string AOID);


    [OperationContract]
    DataSet BindFilters();

    [OperationContract]
    DataSet BindReportLabSample(FSSAIProperty Prop);

    [OperationContract]
    DataSet BindNewAppForProcess3(string AOID);

    [OperationContract]
    DataSet BindNewAppForProcessALL(string AOID);

    [OperationContract]
    DataSet BindNewAppForProcessACCEPT(string AOID);

    [OperationContract]
    int UpdateBulkAppForAppointInspOfficer(string[] ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks);

    [OperationContract]
    int ForwardSampleInBulk_toLab(string portID, string[] SamID, string Lab, string[] ConsID, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks);

    [OperationContract]
    DataSet BindPendingAppointmentDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindRejectedNOCDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindApplicationHistoryDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindNewAppForProcessDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet GetListOfApplicationForResubmissionDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindAmenedAppListForProcessDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindRejectedAppForProcessDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindListAllNOCRejectFreshApps_INSDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet GetAcknowledgedAppointmentsDetails(string AOID, string ConsignmentID);

    [OperationContract]
    DataSet BindAppforUpdateVisualInspDetails(string AOID, string ConsignmentID);

    [OperationContract]
    int ForwardApplicationInBulk(FSSAIProperty objFSSAI);

    [OperationContract]
    DataSet BindReSubPending(string AOID);

    [OperationContract]
    DataSet BindReSubClarified(string AOID);

    [OperationContract]
    DataSet BindPendingAppforAssignment(string AOID);

    [OperationContract]
    DataSet bindPendingAppforNOC(string AOID);

    [OperationContract]
    DataSet bindAppIssuedNOC(string AOID);

    [OperationContract]
    DataSet bindAppRejNOC(string AOID);

    [OperationContract]
    DataSet bindPendingDraftApp(string AOID);

    [OperationContract]
    DataSet bindAppCHARegApproved(string AOID);

    [OperationContract]
    DataSet bindAppCHARegRejected(string AOID);

    [OperationContract]
    DataSet BindAppWaitForSample(string PortID);

    [OperationContract]
    DataSet BindAppForForwardToLab(string PortID);

    [OperationContract]
    DataSet BindForwardedToLabApp(string PortID);

    [OperationContract]
    DataSet BindNotFitforAnalysisHome(string PortID);

    [OperationContract]
    DataSet BindSampleAckHome(string PortID);

    [OperationContract]
    DataSet BindImporterforProfile(string PortID);

    [OperationContract]
    DataSet BindParam(string SampleID);

    [OperationContract]
    int ForwardSampleInSingleWithRadiation1(string portID, string[] SamID, string[] ConsID, string[] TransportMode, string DispatchDate, string CreatedBy, string Remarks, string[] DisDate, string EndUsesRemarks);

    [OperationContract]
    int ForwardSampleInSingleWithRadiation(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string[] TestToPerform, string DispatchDate, string CreatedBy, string Remarks, string EndUsesRemarks);


    [OperationContract]
    DataSet BindApplicationForGenerationofSampleID(string AOID);

    [OperationContract]
    FSSAIProperty InsertSampleID(FSSAIProperty MyInputData);

    [OperationContract]
    DataSet BindSampleGeneratedInForm(string AOID, string ConID, string ItemCode);

    [OperationContract]
    DataSet BindAppforUpdateVisualInsp(string AOID, string SearchVal);

    [OperationContract]
    DataSet BindSampleforUpdateVisualInsp(string AOID);

    [OperationContract]
    int NewPost(string aoid, string Post, char active);

    [OperationContract]
    string Insert_TransLog(FSSAIProperty Prop);

    [OperationContract]
    DataSet GetApplicationForDuplicateBOE(string BOE);

    [OperationContract]
    DataSet GetWkly_Port_PerformenceReport(string Port);


    [OperationContract]
    DataSet ChartForDraftPayment(string AOID);

    [OperationContract]
    DataSet SearchReportData(string portID, FSSAIProperty objProp);

    [OperationContract]
    int ForwardSampleInBulk_toLab1(string portID, string[] SamID, string[] ConsID, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks);


    //[OperationContract]
    //int ForwardSampleInSingleWithRadiation1(string portID, string[] SamID, string[] ConsID, string[] TransportMode, string DispatchDate, string CreatedBy, string Remarks, string[] DisDate);

    [OperationContract]
    DataSet BindReportData(string portID, FSSAIProperty objProp);

    [OperationContract]
    DataSet GetdeadApplication(string AOID);

    [OperationContract]
    string MakeActive_DeadApps(string ConID, string userid, string Chk, string App_status, string Appinactive_status);

    [OperationContract]
    DataSet BindNONConCerificatePreview(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet BindUserDetailsForMailMsg(string AppID);

    [OperationContract]
    DataSet GetUserDetailsForINSMailMsg(string InspID);
    [OperationContract]
    int InsertInspectionApointmntDtls(string[] ConsID, string[] cfsLoc, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointmentFrmDate, string AppointmentToDate, string PortID);
    [OperationContract]
    int InsertSingleInspAppointmntDtls(string ConsID, string cfsLocation, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointmentFrmDate, string AppointmentToDate, string PortID);
    [OperationContract]
    DataSet GetAppointmentRequests(FSSAIProperty myProp);
    [OperationContract]
    int UpdateAppointmentDtls(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate);
    [OperationContract]
    int UpdateMultiInspectionApointmntDtls(string[] ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string updatedBy);
    [OperationContract]
    int AssignAppointmentDtls(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate);
    [OperationContract]
    int AssignAppntRqstByInsp(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate);

    //Altaf 24122012

    [OperationContract]
    DataSet BindAssignedLab123(string AOID, string ConsignmentID);

    //[OperationContract]
    //DataSet BindAssignedLab(string[] ConsID);

    [OperationContract]
    DataSet BindDetails(string HSCode);

    [OperationContract]
    DataSet BindBiologicalDetails(string HSCode);

    [OperationContract]
    DataSet UpdateChemTestDetail(string HSCODE);

    [OperationContract]
    DataSet UpdateBioTestDetail(string HSCODE);

    [OperationContract]
    int InsertTestDetails(string[] TestSubCatCode, string[] Discipline, string[] TestParamCode, string[] ResultValue, string[] Remark, string[] StndrdVal, string[] TstMthod, FSSAIProperty objProp);

    [OperationContract]
    DataSet BindAllDetails(string SampleID);

    [OperationContract]
    DataSet BindChemTestedDetails(string SampleID, string HS);

    [OperationContract]
    DataSet BindBioTestedDetails(string SampleID, string HS);
    [OperationContract]
    DataSet GetNotVisitedAppointents(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetInspector(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetPendingAppointments(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetDiscrepanciesStatus(FSSAIProperty myProp);
    [OperationContract]
    int InsertVerificationDtls(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetDiscApp(string AOID);

    [OperationContract]
    DataSet GetRejRecommApps(FSSAIProperty myProp);

    [OperationContract]
    DataSet ChartForLabPayment(string AOID);

    [OperationContract]
    DataSet ChartForNOCTobeGenerate(string AOID);
    [OperationContract]
    DataSet ChartForNOCGenerated(string AOID);
    [OperationContract]
    DataSet ChartForNOCRejected(string AOID);

    //Altaf 10-01-2012

    [OperationContract]
    DataSet BindCategory(FSSAIProperty objProp);
    [OperationContract]
    int InsertProduct(FSSAIProperty objProp);
    [OperationContract]
    int DeleteProduct(FSSAIProperty objProp);
    [OperationContract]
    DataSet BindAssignedCategory(FSSAIProperty objProp);
    [OperationContract]
    DataSet GetAOHomeStatus(string AOID);
    [OperationContract]
    DataSet GetPendingAppointmentSearch(FSSAIProperty Myprop);
    [OperationContract]
    DataSet GetNotVisitedAppointentSearch(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetAppointmentRequestSearch(FSSAIProperty myProp);
    [OperationContract]
    DataSet BindAppListForAppointedInspOfficerSearch(FSSAIProperty MyProp);
    [OperationContract]
    DataSet BindSampleListForSumissionToLabSearch(FSSAIProperty MyProp);
    [OperationContract]
    DataSet BindSampleListSubmittedToLabSearch(FSSAIProperty MyProp);
    [OperationContract]
    DataSet BindSampleNotFitForAnalysisSearch(FSSAIProperty MyProp);
    [OperationContract]
    DataSet BindSampleAcknowledgeByLabSearch(FSSAIProperty MyProp);
    [OperationContract]
    DataSet GetRejRecommAppsSearch(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetPaymentDtls(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetRejectDtls(FSSAIProperty myProp);
    [OperationContract]
    int SentSampForClarification(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetAppsforLabClarification(FSSAIProperty myProp);
    [OperationContract]
    DataSet GetLabClarifiedDetails(FSSAIProperty myProp);

    [OperationContract]
    DataSet BindLaboratorySearch(string AOID);

    [OperationContract]
    DataSet BindLaboratorySearch_Details(string AOID, string Labcode, string Fromdate, string Todate);

    [OperationContract]
    DataSet Bind_AO_Details(string AOID);

    [OperationContract]
    DataSet GetSamplingDate(FSSAIProperty myProp);

    [OperationContract]
    int ReTest_InsertTestDetails(string[] TestSubCatCode, string[] Discipline, string[] TestParamCode, string[] ResultValue, string[] Remark, string[] StndrdVal, string[] TstMthod, FSSAIProperty objProp);

    [OperationContract]
    DataSet SearchBindListNOC(FSSAIProperty MyProp);

    [OperationContract]
    DataSet SearchBindApprovedNOC(FSSAIProperty MyProp);

    [OperationContract]
    DataSet SearchBindRejectedNOC(FSSAIProperty MyProp);

    [OperationContract]
    DataSet GetdeadApplicationSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet GetDiscAppSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindNewAppForProcessSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindAmenedAppListForProcessSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindResubmitAppDetailsForProcessSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindRejectedAppForProcessSearch(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindWaitPaymentAppSSearch(FSSAIProperty MyProp);

    [OperationContract]
    int InsertTestDetails_Old(FSSAIProperty objProp);

    [OperationContract]
    int InsertRe_TestDetails_Old(FSSAIProperty objProp);

    [OperationContract]
    DataSet GetPrdDtlsCFSLocWise(FSSAIProperty myProp);

    [OperationContract]
    DataSet GetDtlsForGenerateNCC(FSSAIProperty myProp);

    [OperationContract]
    int GenerateNCC(FSSAIProperty myProp);

    [OperationContract]
    int IssueNCCToNOC(string ConsID, string HSCode, string BillofEntry, string NOCStatus, string Remark, string NOCBy, string ItemCode, string NCCToNOCAprvlFile);

    [OperationContract]
    DataSet Retest_BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet Retest_BindNONConCerificate(string AppID, string HSCode, string BOE, string ItemCode);

    [OperationContract]
    DataSet GetAppforAssignedInsp(FSSAIProperty MyProp);

    [OperationContract]
    DataSet GetlistSampleReturn(string AOID);

    [OperationContract]
    int ApprovSampleReturn(FSSAIProperty MyProp);

    [OperationContract]
    DataSet GetlistSampleReturnSearch(FSSAIProperty MyProp);

    [OperationContract]
    int InsertInspDtls(string[] ConsID, string[] cfsLoc, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointFrmDate, string AppointToDate,string PortID);

    [OperationContract]
    DataSet GetSampleReturnedDtls(FSSAIProperty MyProp);

    //lab B format
    [OperationContract]
    DataSet Bind_Bformat(string SampleID);

    [OperationContract]
    DataSet Bind_Analyst_Details(string lab_ID);

    [OperationContract]
    DataSet Bind_labDetails(string lab_ID);


    [OperationContract]
    int update_labEmployee(string employee_ID, string action);

    [OperationContract]
    int insert_labEmployee(string Lab_Code, string Employee_name, string contact_no, string Email_ID, string designation);
    [OperationContract]
    DataSet Bind_BformatPDF(string SampleID);
    //

    //*** Added by jitendra as on 19-feb-2014**//
    [OperationContract]
    int InsertEditInfoDtls(string EditInfoID, string ConsID, string Status, string ItemCode, string BOE, string ConsIncrementId);
     [OperationContract]
     DataSet GetInsp_CHA_AckHistoryDtls(FSSAIProperty myProp);

    //************************************//
        //*** Added by jitendra as on 21-feb-2014**//
    [OperationContract]
     DataSet BindEditInfoDtls(string ConsID);
    //************************************//

    // START - ADDED BY VISHWA  NOC LOG

    [OperationContract]
    int InsertNOCLOG(string IPADDRESS, string USER, string BTN_CLICK, string CONSIGNMENTID, string BOE, string ITEMCODE, string STATUS, string REMARK);

    //END



    // Added by vishwa Application View

    [OperationContract]
    DataSet GetNOCDetails(string ConsignmentID);

    [OperationContract]
    DataSet GetLabDetails(string ConsignmentID);

    [OperationContract]
    DataSet GetLabClarification(string ConsignmentID);



    //*** Added by jitendra as on 24-July-2014**//
    [OperationContract]
    DataSet BindChaProfileUpdateForApproval(string portID, string ChaLNo, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate);
    [OperationContract]
    DataSet CHAProfileUpdateForApprovalRejection(string CHA_Lic, string ID);
    [OperationContract]
    DataSet BindAuthPerson(string CHA_Lic);

    [OperationContract]
    int ApproveRejectCHA_ProfileUpdate(FSSAIProperty objFSSAI);
    //*** Added by jitendra as on 12-Aug-2014**//
    [OperationContract]
    int ApproveRejectCHA_Prot(FSSAIProperty objFSSAI);
    [OperationContract]
    int UpdateCHA_AuthLoginDetails(FSSAIProperty objFSSAI);

    // AO Seek Reject Recommendation Clarification

    [OperationContract]
    int SeekClarification(string ConsignmentId, string Itemcode, string AORemark, string CreatedBy);

    [OperationContract]
    DataSet BindClarificationDetails(string ConsignmentId, string Itemcode);

    // Ends -----------------------------------

    // AO Re-assignment of Inspector For Reject Recommendation

    [OperationContract]
    int AssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy);

    [OperationContract]
    int ApproveUserAppointMent(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string CreatedBy, string AppointmentType);

    [OperationContract]
    int ReAssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy);

    [OperationContract]
    DataSet BindAfter11AMACK(string AOId);

    [OperationContract]
    int ApproveUserAppAfter11AM(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string CreatedBy, string AppointmentType);

    //*** Added by jitendra as on 21-feb-2014**//
    [OperationContract]
    DataSet BindAllReTest_Details(string SampleID);
    [OperationContract]
    DataSet Bind_ReTestBformat(string SampleID);
    [OperationContract]
    DataSet Bind_RetestBformatPDF(string SampleID);

    

    [OperationContract]
    DataSet SW_BindBOEDetails(string aoid, string boe);

    [OperationContract]
    int SW_RejItem(string BOE, string Hscode, string Item, string invoice, string uniqueid);

    [OperationContract]
    int SW_AcceptBE(string BOE,  string uniqueid);

    [OperationContract]
    int SW_RejectBE(string BOE, string uniqueid);

    [OperationContract]
    int InsertNOCStatusForCustomTables(string BillofEntry, string BillofEntryDate, string NOCStatus, string NOCNO, string NOCDate, string NOCBy, string HSCode, string Item);

    [OperationContract]
    DataSet GetNOCStatusForCustomTables(string appid, string BillofEntry, string BillofEntryDate, string HSCode, string Item, string NOCBy);

    //[OperationContract]
    //int SW_InsertfromCustomsToFicsTemp(string BOE, string uniqueid);

    [OperationContract]
    DataSet BindAcceptedBEDetails(string aoid);

    [OperationContract]
    DataSet BindAcceptedBEDetailsBHQ();

    //*******Added By Jitendra as on 07.04.2015****************************//
    [OperationContract]
   DataSet SearchAcceptedBEDetails(string AOID, string BOE, string AccptFrmDt, string AccptToDt);
    //******************End************************************************//

    // Added by Vishwa Assign Role to TO

    [OperationContract]
    int AssignRole(string Qtype, string Inspector, string PortId, string Roles, string CreatedBy, string Status, string Remark);

    [OperationContract]
    DataSet GetAllRoles(string Qtype, string PortId, string UserName);

    [OperationContract]
    DataSet GetDetails(string Qtype, string UserName, string Status, string PortId);

    [OperationContract]
    int AssignTO(string Qtype, string ConsignmentID, string Inspector, string AO_Remark, string CreatedBy,string PortID);

    [OperationContract]
    DataSet GetAllAssignedApp(string Qtype, string AOID);

    [OperationContract]
    DataSet BindRecallSearch(string AppId, string BOE, string AOID, string Fromdate, string Todate, string Status);



    // Limit Visual Inspection Appointment Added by Vishwa
    [OperationContract]
    DataSet GetViNotDoneApp(string AOID);

    [OperationContract]
    int ClrForLimitAss(string ConsignmentID, string CFSLocation, string AO_Remark);

    //*** Added by jitendra as on 23-Jun-2015**//
    [OperationContract]
   
    DataSet BindListNOCApproval(string AOID, string RecommFlag);

    [OperationContract]
    DataSet SearchBindListNOCApproval(FSSAIProperty MyProp);

    [OperationContract]
    int UpdateNOC_ClrByAO(string ConsID, string SampleID, string INSPID, string Remark);

    [OperationContract]
    int SampleAssignTO(string Qtype, string SampleID, string Inspector, string AO_Remark, string CreatedBy);

    [OperationContract]
    DataSet SearchBindRecallListNOC(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindListRecallNOC(string AOID);

    [OperationContract]
    int UpdateRecallStatus(string SampleID, string Remarks);

    [OperationContract]
    DataSet ShowLogDtails(String SampleId);

    [OperationContract]
    bool CheckSampleStatus(string Sampleid);

    [OperationContract]
    int UpdateScrItemStatus(string AOID, string ConID, string ClrAccepted, string IsSampleReq, string Item, string ClrReq, string HS, string SampleStatus, string AORemark, string NoofSample, string CTG, string RSamReq, string NoofRSamples);

    [OperationContract]
    int SW_UpdateRLOFileName(string Filename, string Rlono);

    //*****************END***********************************//

    //**************************************************Created by nandan rai(29/10/2015) **************************************************
    [OperationContract]
    DataSet BindtRecallRecondedNOC(string AOID);
    [OperationContract]
    DataSet SearchRecallRecondedNOC(FSSAIProperty MyProp);
    [OperationContract]
    bool CheckSampleRecondedNOCStatus(string Sampleid);
    //******************************************************End Nandan Rai*******************************************************************


    //Added By Jitendra as on 29.10.2015*********************//
    [OperationContract]
    DataSet BindListRecalledNOCApproval(string AOID, string RecommFlag);
    [OperationContract]
    int UpdateAssignNOCLog(string Qtype, string SampleID, string Inspector);
    [OperationContract]
    DataSet SearchListOfRecalledNOCApproval(FSSAIProperty MyProp);
    //***********************End*********************//

    //Added By Jitendra as on 30.01.2016*********************//
    [OperationContract]
    DataSet Bind_PADRBOE_Details(string AppID);
    [OperationContract]
    int PADR_ForwardAmendedApplication(FSSAIProperty objFSSAI);
    [OperationContract]
    DataSet BindAmenedAppListForProcess_PADR(string AOID);
    [OperationContract]
    DataSet PADR_BindAmenedAppListForProcessSearch(FSSAIProperty MyProp);
    //*****************End**********************************//

    //************Added By Jitendra as on 19.02.2016*******************//
    [OperationContract]
    DataSet GETHSCode(string ConsignmentID);
    [OperationContract]
    DataSet Get_FIPS_ReCommendation(string ConID, string HSCode);
    [OperationContract]
    DataSet BindFIPS_ReCommendation(string ConID);
    [OperationContract]
    DataSet GetFIPS_ReCommendation(FSSAIProperty MyProp);

    //*********************End*****************************************//

    //*************  Added BY NANDAN RAI DATE ON 18/02/2016 *******************************
    [OperationContract]
    DataSet ListNOC_FIPS(string AOID);
    [OperationContract]
    DataSet ListNOC_FIPS_Search(FSSAIProperty MyProp);
    //*****************  END NANDAN  RAI ***********************

     //************Added By Jitendra as on 02.05.2016*******************//
    [OperationContract]
    int Insert_FIPS_ReCommendation(string ConID);
    //*********************End*****************************************//
    //Following Method is created to update RLO details after NOC/NCC generation in SW_RELEASE_ORDER_MSG_FORMAT table(Asad,01052016)
    [OperationContract]
    int SW_InsertRLODetails(string Filename, string Rlono, string Rlodate, string Rlotype, string Itemno_sw, string Boe, string Boedate, string Aoid);

    //Following Method is created to get RLO details after NOC/NCC generation to generate RLO message(Asad,01052016)
    [OperationContract]
    DataSet GetNOCStatusForRLO(string AppID, string BillofEntry, string BillofEntryDate, string HSCode, string Item, string NOCBy);

    //************Added By Nandan as on 04.06.2016 for Binding Lab Active/ Inactive status due to delay in lab report*******************//
    [OperationContract]
    DataSet ActiveStatusBind(string qtype, string AOID, string LabId, string status);
    //*********************End*****************************************//

    [OperationContract]
    int SubmitPortDetails(string Qtype, string ConsignmentID, string PortId, string Port);



    [OperationContract]
    DataSet BindOfficers(string SuperAdminId);



    [OperationContract]
    DataSet BindBHQDetails(string ID);
    [OperationContract]
    DataSet BindPortName(string portID);

    [OperationContract]
    DataSet BindApplicationForScrutiny_BHQ();

    [OperationContract]
    DataSet BindPortName_BHQ();

    [OperationContract]
    DataSet BindRejectNOCApplication_INS(string AOID);
    [OperationContract]
    DataSet BindRejectNOCApplication_RDD(string AOID);
    [OperationContract]
    DataSet BindRejectNOCApplication_BHQ();
    [OperationContract]
    DataSet BindAllApplication_BHQ(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindAllApplication_RDD(FSSAIProperty MyProp);

    [OperationContract]
    DataSet BindAllApplication_INS(FSSAIProperty MyProp);
    [OperationContract]
    DataSet BindListNOC_RDD(string AOID);
}


[DataContract]
public class FSSAIProperty
{
    // ****************  Added by nandan rai date (19/01/2016) for PADR *******************
    private string _PADR;
    [DataMember]
    public string PADR
    {
        get { return _PADR; }
        set { _PADR = value; }
    }
    //***************  End nandan rai ***********************************

    private string _NoOfSMPL;
    [DataMember]
    public string NoOfSMPL
    {
        get { return _NoOfSMPL; }
        set { _NoOfSMPL = value; }
    }
    private string _HSCodeStr;
    [DataMember]
    public string HSCodeStr
    {
        get { return _HSCodeStr; }
        set { _HSCodeStr = value; }
    }
    private string _ItemCodeStr;
    [DataMember]
    public string ItemCodeStr
    {
        get { return _ItemCodeStr; }
        set { _ItemCodeStr = value; }
    }
    private string _ConsignmentID;
    [DataMember]
    public string ConsignmentID
    {
        get { return _ConsignmentID; }
        set { _ConsignmentID = value; }
    }

    private string[] _ClarificationAccepted;
    [DataMember]
    public string[] ClarificationAccepted
    {
        get { return _ClarificationAccepted; }
        set { _ClarificationAccepted = value; }
    }

    private string[] _ItemCode;
    [DataMember]
    public string[] ItemCode
    {
        get { return _ItemCode; }
        set { _ItemCode = value; }
    }

    private string[] _IsSampleRequired;
    [DataMember]
    public string[] IsSampleRequired
    {
        get { return _IsSampleRequired; }
        set { _IsSampleRequired = value; }
    }

    private string[] _ClarificationRequired;
    [DataMember]
    public string[] ClarificationRequired
    {
        get { return _ClarificationRequired; }
        set { _ClarificationRequired = value; }
    }

    private string[] _ClarificationStatus;
    [DataMember]
    public string[] ClarificationStatus
    {
        get { return _ClarificationStatus; }
        set { _ClarificationStatus = value; }
    }

    private string _appID;
    [DataMember]
    public string ApplicationID
    {
        get { return _appID; }
        set { _appID = value; }
    }

    private string _appno;
    [DataMember]
    public string CHALicNo
    {
        get { return _appno; }
        set { _appno = value; }
    }

    private string _ApprovedBy;
    [DataMember]
    public string ApprovedBy
    {
        get { return _ApprovedBy; }
        set { _ApprovedBy = value; }
    }

    private string _Remarks;
    [DataMember]
    public string Remarks
    {
        get { return _Remarks; }
        set { _Remarks = value; }
    }

    private string _ApprovedStatus;
    [DataMember]
    public string ApprovedStatus
    {
        get { return _ApprovedStatus; }
        set { _ApprovedStatus = value; }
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

    private string[] _DocID;
    [DataMember]
    public string[] DocID
    {
        get { return _DocID; }
        set { _DocID = value; }
    }
    private string[] _Verified;
    [DataMember]
    public string[] Verified
    {
        get { return _Verified; }
        set { _Verified = value; }
    }

    private string[] _NotVerified;
    [DataMember]
    public string[] NotVerified
    {
        get { return _NotVerified; }
        set { _NotVerified = value; }
    }

    private string[] _VerifiedNotOK;
    [DataMember]
    public string[] VerifiedNotOK
    {
        get { return _VerifiedNotOK; }
        set { _VerifiedNotOK = value; }
    }

    private string[] _DocRemark;
    [DataMember]
    public string[] DocRemark
    {
        get { return _DocRemark; }
        set { _DocRemark = value; }
    }

    private string[] _HSCODE;
    [DataMember]
    public string[] HSCODE
    {
        get { return _HSCODE; }
        set { _HSCODE = value; }
    }

    private string[] _FCategory;
    [DataMember]
    public string[] FoodCategory
    {
        get { return _FCategory; }
        set { _FCategory = value; }
    }

    private string[] _BillofEntry;
    [DataMember]
    public string[] BillofEntry
    {
        get { return _BillofEntry; }
        set { _BillofEntry = value; }
    }

    private string[] _Rad;
    [DataMember]
    public string[] RadiationSampleReq
    {
        get { return _Rad; }
        set { _Rad = value; }
    }


    private string[] _RadNo;
    [DataMember]
    public string[] RadiationSampleNos
    {
        get { return _RadNo; }
        set { _RadNo = value; }
    }

    private string[] _Sample;
    [DataMember]
    public string[] NoofSample
    {
        get { return _Sample; }
        set { _Sample = value; }
    }

    private string[] _Cont;
    [DataMember]
    public string[] ContanersToBeGrounded
    {
        get { return _Cont; }
        set { _Cont = value; }
    }
    private string[] _cfsLocArray;
    [DataMember]
    public string[] CFSLocArray
    {
        get { return _cfsLocArray; }
        set { _cfsLocArray = value; }

    }
    private string[] _containerArray;
    [DataMember]
    public string[] ContainerArray
    {
        get { return _containerArray; }
        set { _containerArray = value; }
    }
    private int _TotDoc;
    [DataMember]
    public int TotalDocument
    {
        get { return _TotDoc; }
        set { _TotDoc = value; }
    }

    private int _RadSam;
    [DataMember]
    public int RadSample
    {
        get { return _RadSam; }
        set { _RadSam = value; }
    }

    private int _TotSam;
    [DataMember]
    public int TotalSample
    {
        get { return _TotSam; }
        set { _TotSam = value; }
    }

    private string _TotalSample1;
    [DataMember]
    public string TotalSample1
    {
        get { return _TotalSample1; }
        set { _TotalSample1 = value; }
    }

    private string _AppStatus;
    [DataMember]
    public string AppStatus
    {
        get { return _AppStatus; }
        set { _AppStatus = value; }
    }

    private string _AppRemark;
    [DataMember]
    public string AppRemark
    {
        get { return _AppRemark; }
        set { _AppRemark = value; }
    }

    private string[] _AORemark;
    [DataMember]
    public string[] AORemark
    {
        get { return _AORemark; }
        set { _AORemark = value; }
    }

    private string[] _SampleStatus;
    [DataMember]
    public string[] SampleStatus
    {
        get { return _SampleStatus; }
        set { _SampleStatus = value; }
    }
    private string _PortID;
    [DataMember]
    public string PortID
    {
        get { return _PortID; }
        set { _PortID = value; }
    }

    

    private string _XMLLogin;
    [DataMember]
    public string XMLLogin
    {
        get { return _XMLLogin; }
        set { _XMLLogin = value; }
    }

    private string _XMLPayment;
    [DataMember]
    public string XMLPayment
    {
        get { return _XMLPayment; }
        set { _XMLPayment = value; }
    }

    private string _AOID;
    [DataMember]
    public string AOID
    {
        get { return _AOID; }
        set { _AOID = value; }
    }

    private string _XMLAssign;
    [DataMember]
    public string XMLAssign
    {
        get { return _XMLAssign; }
        set { _XMLAssign = value; }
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


    private string _LabID;
    [DataMember]
    public string LabID
    {
        get { return _LabID; }
        set { _LabID = value; }
    }

    private string[] _AppIDs;
    [DataMember]
    public string[] ApplicationIDs
    {
        get { return _AppIDs; }
        set { _AppIDs = value; }
    }

    private string _Payment;
    [DataMember]
    public string Payment
    {
        get { return _Payment; }
        set { _Payment = value; }
    }
    ////-------Insert Transection Log--------

    private string _UserType;
    [DataMember]
    public string UserType
    {
        get { return _UserType; }
        set { _UserType = value; }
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
    private string _SpecialConditions;
    [DataMember]
    public string SpecialConditions
    {
        get { return _SpecialConditions; }
        set { _SpecialConditions = value; }
    }
    private string _RemSpecialConditions;
    [DataMember]
    public string RemSpecialConditions
    {
        get { return _RemSpecialConditions; }
        set { _RemSpecialConditions = value; }
    }
    private string _PhysicalConditions;
    [DataMember]
    public string PhysicalConditions
    {
        get { return _PhysicalConditions; }
        set { _PhysicalConditions = value; }
    }
    private string _RemPhysicalConditions;
    [DataMember]
    public string RemPhysicalConditions
    {
        get { return _RemPhysicalConditions; }
        set { _RemPhysicalConditions = value; }
    }
    private string _Labelling;
    [DataMember]
    public string Labelling
    {
        get { return _Labelling; }
        set { _Labelling = value; }
    }
    private string _RemLabelling;
    [DataMember]
    public string RemLabelling
    {
        get { return _RemLabelling; }
        set { _RemLabelling = value; }
    }
    private string _PackingType;
    [DataMember]
    public string PackingType
    {
        get { return _PackingType; }
        set { _PackingType = value; }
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
    private string _SampleCollectionTime;
    [DataMember]
    public string SampleCollectionTime
    {
        get { return _SampleCollectionTime; }
        set { _SampleCollectionTime = value; }
    }
    private string _Damages;
    [DataMember]
    public string Damages
    {
        get { return _Damages; }
        set { _Damages = value; }
    }
    private string _RemDamages;
    [DataMember]
    public string RemDamages
    {
        get { return _RemDamages; }
        set { _RemDamages = value; }
    }
    private string _PhysicalItems;
    [DataMember]
    public string PhysicalItems
    {
        get { return _PhysicalItems; }
        set { _PhysicalItems = value; }
    }
    private string _IECode;
    [DataMember]
    public string IECode
    {
        get { return _IECode; }
        set { _IECode = value; }
    }
    private string _Importer;
    [DataMember]
    public string Importer
    {
        get { return _Importer; }
        set { _Importer = value; }
    }
    private string _CHACompany;
    [DataMember]
    public string CHACompany
    {
        get { return _CHACompany; }
        set { _CHACompany = value; }
    }
    private string _BOE;
    [DataMember]
    public string BOE
    {
        get { return _BOE; }
        set { _BOE = value; }
    }
    private string _BOED;
    [DataMember]
    public string BOED
    {
        get { return _BOED; }
        set { _BOED = value; }
    }
    private string _Country;
    [DataMember]
    public string Country
    {
        get { return _Country; }
        set { _Country = value; }
    }

    private string _IGM;
    [DataMember]
    public string IGM
    {
        get { return _IGM; }
        set { _IGM = value; }
    }
    private string _ScrutinyStatus;
    [DataMember]
    public string ScrutinyStatus
    {
        get { return _ScrutinyStatus; }
        set { _ScrutinyStatus = value; }
    }
    private string _ScrutinyDate;
    [DataMember]
    public string ScrutinyDate
    {
        get { return _ScrutinyDate; }
        set { _ScrutinyDate = value; }
    }
    private string _Inspector;
    [DataMember]
    public string Inspector
    {
        get { return _Inspector; }
        set { _Inspector = value; }
    }
    private string _SampleID;
    [DataMember]
    public string SampleID
    {
        get { return _SampleID; }
        set { _SampleID = value; }
    }
    private string _LabName;
    [DataMember]
    public string LabName
    {
        get { return _LabName; }
        set { _LabName = value; }
    }
    private string _NOCStatus;
    [DataMember]
    public string NOCStatus
    {
        get { return _NOCStatus; }
        set { _NOCStatus = value; }
    }
    private string _DDNumber;
    [DataMember]
    public string DDNumber
    {
        get { return _DDNumber; }
        set { _DDNumber = value; }
    }

    private string _HSCode;
    [DataMember]
    public string HSCode
    {
        get { return _HSCode; }
        set { _HSCode = value; }
    }

    private string _HSCode1;
    [DataMember]
    public string HSCode1
    {
        get { return _HSCode1; }
        set { _HSCode1 = value; }
    }

    private string _qType;
    [DataMember]
    public string QType
    {

        get { return _qType; }
        set { _qType = value; }


    }
    private string _appointmentDt;
    [DataMember]
    public string AppointmentDt
    {

        get { return _appointmentDt; }
        set { _appointmentDt = value; }


    }
    private string _fromTime;
    [DataMember]
    public string FromTime
    {

        get { return _fromTime; }
        set { _fromTime = value; }

    }

    private string _toTime;
    [DataMember]
    public string ToTime
    {

        get { return _toTime; }
        set { _toTime = value; }


    }

    private string _remark;
    [DataMember]
    public string Remark
    {

        get { return _remark; }
        set { _remark = value; }

    }

    private string _updatedBy;
    [DataMember]
    public string UpdatedBy
    {

        get { return _updatedBy; }
        set { _updatedBy = value; }

    }

    private string _appointTime;
    [DataMember]
    public string AppointmentTime
    {

        get { return _appointTime; }
        set { _appointTime = value; }


    }

    private string _verifyDt;
    [DataMember]
    public string VerifyDate
    {

        get { return _verifyDt; }
        set { _verifyDt = value; }

    }

    private string _verifyTime;
    [DataMember]
    public string VerifyTime
    {

        get { return _verifyTime; }
        set { _verifyTime = value; }

    }

    private string _discrepancy;
    [DataMember]
    public string Discrepancy
    {

        get { return _discrepancy; }
        set { _discrepancy = value; }

    }

    private string _cfsLoc;
    [DataMember]
    public string CfsLocation
    {

        get { return _cfsLoc; }
        set { _cfsLoc = value; }

    }

    private string _createdBy;
    [DataMember]
    public string CreatedBy
    {
        get { return _createdBy; }
        set { _createdBy = value; }
    }

    //Altaf 31122012


    private string _AnalysisStartDate;
    [DataMember]
    public string AnalysisStartDate
    {
        get { return _AnalysisStartDate; }
        set { _AnalysisStartDate = value; }
    }


    private string _AnalysisEndDate;
    [DataMember]
    public string AnalysisEndDate
    {
        get { return _AnalysisEndDate; }
        set { _AnalysisEndDate = value; }
    }

    private string _TestResult;
    [DataMember]
    public string TestResult
    {
        get { return _TestResult; }
        set { _TestResult = value; }
    }



    private string _ProductCategory;
    [DataMember]
    public string ProductCategory
    {
        get { return _ProductCategory; }
        set { _ProductCategory = value; }
    }

    private string _MasterProductCategory;
    [DataMember]
    public string MasterProductCategory
    {
        get { return _MasterProductCategory; }
        set { _MasterProductCategory = value; }
    }

    private string _Chemical;
    [DataMember]
    public string Chemical
    {
        get { return _Chemical; }
        set { _Chemical = value; }
    }

    private string _Biological;
    [DataMember]
    public string Biological
    {
        get { return _Biological; }
        set { _Biological = value; }
    }
    //Bhanu

    private string _AppliedBy;
    [DataMember]
    public string AppliedBy
    {
        get { return _AppliedBy; }
        set { _AppliedBy = value; }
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

    private string _HSCodePrdct;
    [DataMember]
    public string HSCodePrdct
    {
        get { return _HSCodePrdct; }
        set { _HSCodePrdct = value; }
    }
    private string _labCode;
    [DataMember]
    public string LabCode
    {
        get { return _labCode; }
        set { _labCode = value; }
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

    private string _searchType;
    [DataMember]
    public string SearchType
    {
        get { return _searchType; }
        set { _searchType = value; }
    }


    private string _SampleCollectedBy;
    [DataMember]
    public string SampleCollectedBy
    {
        get { return _SampleCollectedBy; }
        set { _SampleCollectedBy = value; }

    }

    private string _SampleColectedDate;
    [DataMember]
    public string SampleColectedDate
    {
        get { return _SampleColectedDate; }
        set { _SampleColectedDate = value; }

    }

    private string _SampleReturnApprovedRemark;
    [DataMember]
    public string SampleReturnApprovedRemark
    {
        get { return _SampleReturnApprovedRemark; }
        set { _SampleReturnApprovedRemark = value; }

    }

    private string _SampleReturnApprovBy;
    [DataMember]
    public string SampleReturnApprovBy
    {
        get { return _SampleReturnApprovBy; }
        set { _SampleReturnApprovBy = value; }

    }

    private string _FoodAnalyst;
    [DataMember]
    public string FoodAnalyst
    {
        get { return _FoodAnalyst; }
        set { _FoodAnalyst = value; }
    }
    private string _FoodAnalystQualification;
    [DataMember]
    public string FoodAnalystQualification
    {
        get { return _FoodAnalystQualification; }
        set { _FoodAnalystQualification = value; }
 }

    // Added by Jitendra

    private string _RegulationNo;
    [DataMember]
    public string RegulationNo
    {
        get { return _RegulationNo; }
        set { _RegulationNo = value; }
    }

    //Added By jitendra as on 25/04/2014

   private  string _AdjustedAmount;
   [DataMember]
    public string AdjustedAmount
    {
        get { return _AdjustedAmount; }
        set { _AdjustedAmount = value; }
    }
   private  string _CreatedOn;
   [DataMember]
    public string CreatedOn
    {
        get { return _CreatedOn; }
        set { _CreatedOn = value; }
    }
      private  string _VerifyStatus;
   [DataMember]
    public string VerifyStatus
    {
        get { return _VerifyStatus; }
        set { _VerifyStatus = value; }
    }

   //********Added by jitendra as on 25.07.2014************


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
   private string _DocsUpload;
   [DataMember]
   public string DocsUpload
   {
       get { return _DocsUpload; }
       set { _DocsUpload = value; }
   }

   private string _ChangeRequestID;
   [DataMember]
   public string ChangeRequestID
   {
       get { return _ChangeRequestID; }
       set { _ChangeRequestID = value; }
   }

   private string _RmrkToLab;
   [DataMember]
   public string ShowRmrkToLab
   {
       get { return _RmrkToLab; }
       set { _RmrkToLab = value; }
   }

   private string _RmrkToInsp;
   [DataMember]
   public string ShowRmrkToInsp
   {
       get { return _RmrkToInsp; }
       set { _RmrkToInsp = value; }
   }
    //End

   //*****Added By Jitendra as on 06.06.2015
   private string _SubmissionFrmDt;
   [DataMember]
   public string SubmissionFrmDt
   {
       get { return _SubmissionFrmDt; }
       set { _SubmissionFrmDt = value; }
   }

   private string _SubmissionTDt;
   [DataMember]
   public string SubmissionTDt
   {
       get { return _SubmissionTDt; }
       set { _SubmissionTDt = value; }
   }

   //*****Added By Jitendra as on 30.12.2015
   private string _HS;
   [DataMember]
   public string HS
   {
       get { return _HS; }
       set { _HS = value; }
   }

   //*****Added By Jitendra as on 30.01.2016
   private string _PADR_ClrRequired;
   [DataMember]
   public string PADR_ClrRequired
   {
       get { return _PADR_ClrRequired; }
       set { _PADR_ClrRequired = value; }
   }
  

   //*****Added By Jitendra as on 17.02.2016
   private string[] _FIPS_RCMDN;
   [DataMember]
   public string[] FIPS_RCMDN
   {
       get { return _FIPS_RCMDN; }
       set { _FIPS_RCMDN = value; }
   }
   private string[] _SlotNo;
   [DataMember]
   public string[] SlotNo
   {
       get { return _SlotNo; }
       set { _SlotNo = value; }
   }
   private string[] _RepetitionNo;
   [DataMember]
   public string[] RepetitionNo
   {
       get { return _RepetitionNo; }
       set { _RepetitionNo = value; }
   }
   private string[] _SeqNo;
   [DataMember]
   public string[] SeqNo
   {
       get { return _SeqNo; }
       set { _SeqNo = value; }
   }

   private string[] _Type;
   [DataMember]
   public string[] Type
   {
       get { return _Type; }
       set { _Type = value; }
   }

   //***********Added by jitendra as on 02.03.2016*************//

   private string[] _IE_CODE;
   [DataMember]
   public string[] IE_CODE
   {
       get { return _IE_CODE; }
       set { _IE_CODE = value; }
   }

   private string[] _CoO;
   [DataMember]
   public string[] CoO
   {
       get { return _CoO; }
       set { _CoO = value; }
   }

   private string[] _MANF;
   [DataMember]
   public string[] MANF
   {
       get { return _MANF; }
       set { _MANF = value; }
   }
   //***********Added by jitendra as on 07.03.2016*************//
   private string[] _AlertMsg;
   [DataMember]
   public string[] AlertMsg
   {
       get { return _AlertMsg; }
       set { _AlertMsg = value; }
   }

   //*********************End**********************************//
   //***********Added by jitendra as on 19.03.2016*************//
   private string _XmlAppInsert;
   [DataMember]
   public string XmlAppInsert
   {
       get { return _XmlAppInsert; }
       set { _XmlAppInsert = value; }
   }
    //*********************End**********************************//
   private string[] _IsPhyRequired;
   [DataMember]
   public string[] IsPhyRequired
   {
       get { return _IsPhyRequired; }
       set { _IsPhyRequired = value; }
   }


    private string _ItemDesc;
    [DataMember]
    public string ItemDesc
    {
        get { return _ItemDesc; }
        set { _ItemDesc = value; }
    }



    private string _TCountry;
    [DataMember]
    public string TCountry
    {
        get { return _TCountry; }
        set { _TCountry = value; }
    }

    private string[] _INVOICE_SR_NO;
    [DataMember]
    public string[] INVOICE_SR_NO
    {
        get { return _INVOICE_SR_NO; }
        set { _INVOICE_SR_NO = value; }
    }


}


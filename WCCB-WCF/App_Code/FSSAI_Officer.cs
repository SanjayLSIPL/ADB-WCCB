using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using DALClassLibraryLogicsoft;
using System.Data;

// NOTE: If you change the class name "FSSAI_Officer" here, you must also update the reference to "FSSAI_Officer" in Web.config.
public class FSSAI_Officer : IFSSAI_Officer
{
    CommonFunction cmf = new CommonFunction();
    MyConnectionString objcon = new MyConnectionString();
    Email email;
    public void DoWork()
    {
    }
    public DataSet Chart2(string AOID)
    {
        //Code fragment to get the values for charting comparision between all new NOC applications and applications Accepted in scrutiny.
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    public DataSet ChartFWDSmplToLab(string AOID)
    {
        //Code fragment to get the values for charting comparision between all new NOC applications and applications Accepted in scrutiny.
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_4";
        int qtype = 11;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    public DataSet ChartREJ_VS_NEW_ACCEPTED(string AOID)
    {
        //Code fragment to get the values for charting comparision between all new NOC applications and applications Accepted in scrutiny.
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet ReportAO_ConVsCat(string AOID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_REPORTS";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
        
                  
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindRejected_Scrutiny(string AOID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
        
                  
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet ImportDistributionReport(string FromDate, string ToDate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 1;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               ,{"@FromDate",FromDate.ToString()} 
               ,{"@ToDate",ToDate.ToString()} 

              
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    public DataSet SampleCollectionDataProducttype(string FromDate, string ToDate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 2;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               ,{"@FromDate",FromDate.ToString()} 
               ,{"@ToDate",ToDate.ToString()} 

              
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet TimelinesIssuenoc(string FromDate, string ToDate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 3;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               ,{"@FromDate",FromDate.ToString()} 
               ,{"@ToDate",ToDate.ToString()} 

              
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet SamplecollectionData(string FromDate, string ToDate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 4;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               ,{"@FromDate",FromDate.ToString()} 
               ,{"@ToDate",ToDate.ToString()} 

              
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet FICSUpdatesReport()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 5;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet QuantityInvoiceValue()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 6;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    public DataSet QuantityInvoiceValueIn()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Sample_Weekly_report";
        int qtype = 7;
        string[,] MySPValues = new string[,]
           {
               {"@qtype",qtype.ToString()}
               
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Bhanu on Aug,2012. 
    /// </summary>

    public DataSet BindChaApplicationForApproval(string portID, string ChaLNo, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate)
    {
        // Function to retrieve the list of Applications waiting for Approval of AO. 
        // This function has been used on page: AO/CHA_ApplicationForApproval.aspx in subfunction named: BindRcacAppForApproval().
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE4";
            int qtype = 4;// 2, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
               ,{"@ChaLicenSeNo",ChaLNo.ToString()} 
               ,{"@ChaAppliedfrmDate",ChaAppliedfrmDate.ToString()} 
               ,{"@ChaAppliedToDate",ChaAppliedToDate.ToString()} 
               ,{"@DateOfIssueFrmDate",DateOfIssueFrmDate.ToString()} 
               ,{"@DateOfIssueToDate",DateOfIssueToDate.ToString()} 

              
            };

            ds = new DataSet();
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindChaApplicationForApproval");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet SearchChaApplicationForApproval(string portID, string CHA_Lic)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
               ,{"@CHA_Lic",CHA_Lic.ToString()}                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public DataSet CHAApplicationForApprovalRejection(string CHA_Lic, string status)
    {
        // Function to retrieve the list of CHA's Registration(s) with full details for approval or rejection. 
        // This function has been used on page: AO/ApprovedCHAFullDetails.aspx in subfunction named: BindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE11";
        int qtype = 5;//Auth_Officer ,4
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",CHA_Lic.ToString()} 
               ,{"@AppStatus",status}
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet ApprovedCHAView(string PortID, string ChaLicenSeNo, string ChaName, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE10";
        int qtype = 5; //7
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
               ,{"@ChaLicenSeNo",ChaLicenSeNo.ToString()} 
               ,{"@ChaAppliedfrmDate",ChaAppliedfrmDate.ToString()} 
               ,{"@ChaAppliedToDate",ChaAppliedToDate.ToString()} 
               ,{"@DateOfIssueFrmDate",DateOfIssueFrmDate.ToString()} 
               ,{"@DateOfIssueToDate",DateOfIssueToDate.ToString()} 
               ,{"@ChaCompName",ChaName.ToString()} 
               
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet ApprovedCHAVFullView(string LicenseNo)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",LicenseNo.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet GetApplicationByDate(string FromDT, string ToDT, string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 9;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@FromDT",FromDT.ToString()} 
               ,{"@ToDT",ToDT.ToString()}
               ,{"@AOID",AOID.ToString()}
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNewAppForProcess(string InspOfficerID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",InspOfficerID.ToString()} 
                                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNewAppDetailsForProcess(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 15;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppDetailsForProcess(string AppID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 16;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet BindAppDetailsForAppointinInspOfficer(string ConignmentID, string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()} 
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppDetailsForAppointinInspOfficer_BHQ(string ConignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}
               //,{"@AOID",AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet BindSampleForSumissionToLab(string ConsID, string SamID, string Item)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 24;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
               ,{"@ItemCode",Item.ToString()} 
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public int ForwardSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 25;
        int j = 0;
        for (int i = 0; i < SamID.Length; i++)
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@SampleID", SamID[i]} 
               ,{"@ConsignmentID", ConsID} 
               ,{"@LabID", Lab} 
               ,{"@TransportMode", TransportMode} 
               ,{"@AOID", CreatedBy}       
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
            };
            j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        }
        return j;
    }
    public DataSet BindAmenedAppListForProcess(string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the list of applications for which clarification has been given by the applicant.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History
        /// In Use : YES
        /// Page : ListClarified.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_2";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@InspOfficerID",AOID.ToString()} 
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }



    public DataSet BindSampleListSubmittedToLab(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE10";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppDetailsForAppointedInspOfficer(string ConignmentID, string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 33;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()} 
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindSampleForSubmittedToLab(string ConsID, string SamID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 34;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindListNOC(string AOID)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 1;// 35 ,Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               , {"@AOID",AOID.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode, string Sr_Num)
    {
        // Function to retrieve the list of Applications for issue NOC. 
        // This function has been used on page: FSSAI_AO/NOC.aspx in subfunction named: BindNOCForm().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 2;//Auth_Officer 36
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
                , {"@ItemCode",ItemCode}
                , {"@Sr_Num",Sr_Num}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode, string INVOICE_SR_NO)
    {
        // Function to Proccess Application for NOC. 
        // This function has been used on page: FSSAI_AO/NOC.aspx in subfunction named: ProcessNOC().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 3;//Auth_Officer,37
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@HSCODE", HSCode} 
               ,{"@BillofEntry", BillofEntry} 
               ,{"@ReportReceivedOn", ReportReceivedOn}       
               ,{"@NOCStatus", NOCStatus}       
               ,{"@Remark", Remark} 
               ,{"@AOID",NOCBy}
               ,{"@ItemCode",ItemCode}
               ,{"@INVOICE_SR_NO",INVOICE_SR_NO}
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
        return i;
    }
    /// <summary>
    /// Purpose : To get the all Issued NOC application.
    /// Used Location : bindApplication funation in ListIssuedNOC page in AO module.
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Bhanu on Sep,2012.
    /// </summary>
    public DataSet BindApprovedNOC(string AOID)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype = 4; // Auth_Officer, 38
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}                            
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }


    }

    public DataSet BindApprovedNOCRDD(string AOID)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype = 25; // Auth_Officer, 38
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }


    }

    public DataSet BindApprovedNOC_BHQ()
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype = 31; // Auth_Officer, 38
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                //, {"@AOID",AOID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }


    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindRejectedNOC(string AOID)
    {
        // Function to Retrive the List of Applications of Rejected NOC. 
        // This function has been used on page: FSSAI_AO/ListRejNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 5;//Auth_Officer, 39
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}
               
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedNOCRDD(string AOID)
    {
        // Function to Retrive the List of Applications of Rejected NOC. 
        // This function has been used on page: FSSAI_AO/ListRejNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 26;//Auth_Officer, 39
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}

            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedNOC_BHQ()
    {
        // Function to Retrive the List of Applications of Rejected NOC. 
        // This function has been used on page: FSSAI_AO/ListRejNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 28;//Auth_Officer, 39
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
              //  , {"@AOID",AOID.ToString()}

            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {
        // Function to Retrive the Details of Applications issued NOC. 
        // This function has been used on page: AO/NOC_Certificate.aspx in subfunction named: BindNOCForm().


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 1;//40,Auth_Officer
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
                , {"@ItemCode",ItemCode.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindAOHOMEStatus(string AOID, string Year)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 41;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}
                , {"@Year",Year.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindClarificationAppForProcess(string AOID, string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 42;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               ,{"@ConsignmentID",SearchVal.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindClarificationAppDetailsForProcess(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 43;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindRejectedAppForProcess(string AOID)
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
        // Function to retrieve the list of Rejected Application(s). 
        // This function has been used on page: FSSAI_AO/ListofRejectedNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",AOID.ToString()}  
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedAppForProcess_BHQ()
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
        // Function to retrieve the list of Rejected Application(s). 
        // This function has been used on page: FSSAI_AO/ListofRejectedNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 18;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               // ,{"@InspOfficerID",AOID.ToString()}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindResubmitAppDetailsForProcess(string InspOfficerID)
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",InspOfficerID.ToString()} 
               
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppWaitingForPayment(string AOID)
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindRejectedAppDetailsForProcess(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 45;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindWaitPaymentAppS(string AOID)
    {
        //MK- FRAGMENT TO FETCH THE LIST OF APPLICATIONS FOR WHICH SCRUTINY IS DONE AND PAYMENT IS YET TO BE RECEIVED.
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 1;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()} 
                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindWaitPaymentAppDetailsForProcess(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 47;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppDetailsForCHA(string ConignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 48;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppDetailsForCHAConsignment(string ConignmentID)
    {
        // USER CONTROL CONSIGNMENT BASIC DETAILS
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_3";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public DataSet BindApplicationForDraftPayment(string AOID, string ConsignmentID, string SourceC, string DDAmount, string DDIssuedBank, string DraftNo, string DDIssueFrmDate, string DDIssueToDate, string BOE)
    {

        // Function to retrieve the list of Application(s) which is/are waiting for approval of draft payment
        // This function has been used on page: FSSAI_AO/ListofDraftPayment.aspx in subfunction named: BindAppForApprovalofDraftPayment().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE11";
            int qtype = 2;// 50, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}
                ,{"@SourceC",SourceC.ToString()}
                ,{"@DDAmount",DDAmount.ToString()}
                ,{"@DDIssuedBank",DDIssuedBank.ToString()}
                ,{"@DraftNo",DraftNo.ToString()}
                ,{"@DDIssueFrmDate",DDIssueFrmDate.ToString()}
                ,{"@DDIssueToDate",DDIssueToDate.ToString()}
                ,{"@BillofEntry",BOE.ToString()}
              
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApplicationForDraftPayment");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindApplicationForDraftPaymentDetails(string AppID)
    {
        // Function to retrieve the list of Application(s) for draft payment Details.
        // This function has been used on page: FSSAI_AO/DraftPaymentProcess.aspx in subfunction named: BindAppForApprovalofDraftPayment().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 4;//51, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApplicationForDraftPaymentDetails");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public string ApprovedDraftPayment(string ConsID, string AOID, string PGNumber, string Remark)
    {
        // Function to Insert and update draft payment details
        // This function has been used on page: FSSAI_AO/DraftPaymentProcess.aspx in Event named: BtnApprove_Click().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string i = "0";
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 5;//Auth_Officer, 52
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID}
               ,{"@AOID", AOID} 
               ,{"@Number", PGNumber} 
               ,{"@Remark", Remark} 
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedDraftPayment");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    /// 
    public string ClarifyDraftPayment(string ConsID, string AOID, string PGNumber, string Remark)
    {
        // Function to Insert and update for Clarify draft payment details
        // This function has been used on page: FSSAI_AO/DraftPaymentProcess.aspx in Event named: Btn_Clairify_Click().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        string i = "0";
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE16";
            int qtype = 1;//53, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@AOID", AOID}  
               ,{"@Number", PGNumber} 
               ,{"@Remark", Remark} 
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ClarifyDraftPayment");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public string RejectDraftPayment(string ConsID, string AOID, string PGNumber, string Remark)
    {
        // Function to Insert and update for Reject draft payment details
        // This function has been used on page: FSSAI_AO/DraftPaymentProcess.aspx in Event named: BtnReject_Click().
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string i = "0";
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE16";
            int qtype = 2;//54, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID}
               ,{"@AOID", AOID}  
               ,{"@Number", PGNumber} 
               ,{"@Remark", Remark} 
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function RejectDraftPayment");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    public DataSet BindApplicationAtHomePageHistory(string AIOD)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 55;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AIOD.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindAppsForPaymentofLab(string AOID, string InvoiceNo, string Labname)
    {
        // Function to retrieve the list of Applications for which payment has been done but not processed yet. 
        // This function has been used on page: FSSAI_AO/MyHome.aspx in subfunction named: bindAppforLabPayment().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;// for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE11";
            int qtype = 7;//56 Auth_Officer
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",AOID.ToString()}
                    ,{"@InvoiceNo",InvoiceNo.ToString()}
                    ,{"@LabName",Labname.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindAppsForPaymentofLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;
        }

    }
    public DataSet BindAppsDetailsForPaymentofLab(string AOID, string APPID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;// for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 57;
        string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                   ,{"@AOID",AOID.ToString()}
                   ,{"@ApplicationID",APPID.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    public string UpdateLabPayment(FSSAIProperty objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 58;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@XmlStatus", objFSSAI.XMLPayment}
               ,{"@AOID", objFSSAI.AOID}
               ,{"@ApplicationID", objFSSAI.ApplicationID}
               ,{"@AmountApproved", objFSSAI.Payment}
               ,{"@AcceptSample", objFSSAI.NoofSample.Length.ToString()}

            };
        string j = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        qtype = 85;
        for (int i = 0; i < objFSSAI.NoofSample.Length; i++)
        {
            MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@SampleID", objFSSAI.NoofSample[i]}
               ,{"@AOID", objFSSAI.AOID}
               ,{"@ApplicationID", objFSSAI.ApplicationID}

            };
            j = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        return j;
    }
    public DataSet BindCHADetails(string License)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 59;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",License.ToString()}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindYearAtHome(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 60;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindApplicationStatus(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 64;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindSampleNotFitForAnalysis(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE10";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public string MarkAsDead(string ConssignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 101;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}    
               ,{"@ConsignmentID",ConssignmentID}    
            };
        string i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return i;
    }
    public string UpdateAppForAppointInspOfficerGrid(FSSAIProperty objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 62;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}    
               ,{"@XMLAssign", objFSSAI.XMLAssign}    
            };
        string i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return i;
    }
    public DataSet BindSampleAcknowledgeByLab(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE10";
        int qtype = 4;//63 Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}              
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindFilters()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 65;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindNewAppForProcess3(string AOID)
    {
        //    CommonFunction cmf = new CommonFunction();
        //    MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 1;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNewAppForProcessALL(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 68;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNewAppForProcessACCEPT(string AOID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindReSubPending(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 70;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindReSubClarified(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 71;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindPendingAppforAssignment(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 72;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindPendingAppforNOC(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 73;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindAppIssuedNOC(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 74;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindAppRejNOC(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 75;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindPendingDraftApp(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 76;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindAppCHARegApproved(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 77;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet bindAppCHARegRejected(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 78;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppWaitForSample(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 79;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppForForwardToLab(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 80;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindForwardedToLabApp(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 81;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNotFitforAnalysisHome(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 82;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindSampleAckHome(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 83;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",PortID.ToString()} 
                      
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindImporterforProfile(string portID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 84;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public DataSet BindParam(string SampleID)
    {
        // Function to retrieve the list of Parameters which Lab has been tested of Sample.
        // This function has been used on page: FSSAI_AO/ViewParam.aspx in subfunction named: BindParam().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE18";
            int qtype = 3;//87, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@SampleID",SampleID.ToString()} 
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }

        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindParam");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }


    public DataSet BindSampleGeneratedInForm(string AOID, string ConID, string ItemCode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_5";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",ConID.ToString()}
                ,{"@ItemCode",ItemCode.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }


    public DataSet BindSampleforUpdateVisualInsp(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 93;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@AOID",AOID.ToString()}
                
               
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    public DataSet BindInsreassign(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 94;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@AOID",AOID.ToString()}
               
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    public DataSet GetConsignmentDocsForLab(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of DOCUMENTS uploaded with a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl Documents List
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 12;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetConsignmentDocs(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of DOCUMENTS uploaded with a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl Documents List
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindPost()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 95;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
              
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetLabs(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 98;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()}          
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet GetConsignmentLabDocs(string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 99;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet MonthlyStatusReport()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Monthly_status_report";
        int qtype = 1;
        string[,] MySPValues = new string[,]
           {
               {"@Qtype",qtype.ToString()}
              
          };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public int ApproveRejectApplication(FSSAIProperty objFSSAI)
    {
        // Function to Update the CHA's Registration(s) for Approve or Reject.
        // This function has been used on page: FSSAI_AO/Process_CHARegApp.aspx in subfunction named: ProcessApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE12";
            int qtype = 1;// 5, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",objFSSAI.CHALicNo.ToString()} 
               ,{"@CHAApprovedBy",objFSSAI.ApprovedBy.ToString()} 
               ,{"@CHAApproval",objFSSAI.ApprovedStatus.ToString()} 
               ,{"@Remark",objFSSAI.Remarks.ToString()} 
               ,{"@PortID",objFSSAI.PortID.ToString()} 
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>

    public int UpdateCHALoginDetails(FSSAIProperty objFSSAI)
    {
        // Function to Update the CHA's registration Details.
        // This function has been used on page: FSSAI_AO/Process_CHARegApp.aspx in subfunction named: UpdateLoginDetails().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE12";
            int qtype = 2;//6, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@XML_Login", objFSSAI.XMLLogin.ToString()}
                ,{"@CHA_Lic",objFSSAI.CHALicNo.ToString()} 
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {

            return i;


        }
        finally
        {
            cmf = null;
            objcon = null;

        }

    }

    public string Insert_TransLog(FSSAIProperty Prop)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SP_mail";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@UserType",Prop.UserType}
                ,{"@UserID",Prop.UserID}
                ,{"@ConsignmentID",Prop.ConsignmentID}
                ,{"@TxnRefID",Prop.TxnRefID}
                ,{"@TxnNo",Prop.TxnNo}
                ,{"@TxnResponseCode",Prop.TxnResponseCode}
                ,{"@TxnStatus",Prop.TxnStatus}
                ,{"@AdjustedAmount",Prop.AdjustedAmount}
                ,{"@CreatedOn",Prop.CreatedOn}
                ,{"@VerifyStatus",Prop.VerifyStatus}
            };
        //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
        //return MyInputData;

        string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

        return outputmessage;
    }
    public int NewPost(string aoid, string Post, char active)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 96;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@AOID", aoid}
                ,{"@Post",Post} 
                ,{"@Active",active.ToString()} 
              
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }


    public int ForwardApplicationInBulk(FSSAIProperty objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Auth_Officer";
        int qtype = 17;
        for (int i = 0; i < objFSSAI.TotalDocument; i++)
        {
            string[,] MySPValuesDocs = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID} 
               ,{"@DocID",objFSSAI.DocID[i]} 
               ,{"@Verified",objFSSAI.Verified[i]} 
               ,{"@VerifiedNotOK",objFSSAI.VerifiedNotOK[i]} 
               ,{"@NotVerified",objFSSAI.NotVerified[i]} 
              
            };
            cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesDocs, "");
        }

        qtype = 18;
        for (int i = 0; i < objFSSAI.HSCODE.Length; i++)
        {
            string[,] MySPValuesSample = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationIDs[i]} 
               ,{"@HSCODE",objFSSAI.HSCODE[i]} 
               ,{"@SampleStatus",objFSSAI.SampleStatus[0]} 
               ,{"@AORemark",objFSSAI.AORemark[0]} 
               ,{"@NoofSample",objFSSAI.NoofSample[i]} 
               ,{"@ItemCode",objFSSAI.ItemCode[i]} 
               ,{"@ClarificationRequired",objFSSAI.ClarificationRequired[0]} 
               ,{"@IsSampleRequired",objFSSAI.IsSampleRequired[0]} 
               ,{"@ClarificationAccepted",objFSSAI.ClarificationAccepted[0]} 
               ,{"@ContanersToBeGrounded",objFSSAI.ContanersToBeGrounded[i]}     
               ,{"@AOID",objFSSAI.UserID} 
            };
            cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
        }

        qtype = 19;
        //string[] AppID = objFSSAI.ApplicationIDs.
        for (int i = 0; i < objFSSAI.HSCODE.Length; i++)
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationIDs[i]} 
               ,{"@AppRemark",objFSSAI.AppRemark} 
               ,{"@AppStatus",objFSSAI.AppStatus} 
               ,{"@Remark",objFSSAI.Remarks} 
               ,{"@AOID",objFSSAI.UserID} 
            };
            cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        }
        return 1;
    }
    public DataSet GetProducts(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of products with a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl Products List
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetCHA_REP(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the details of CHA Representative for sampling..
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl CHA Representative
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }

    }
    public DataSet BindAmenedAppForProcess(string AppID)
    {
        /// <summary>
        /// Purpose : To fetch the clarification history for a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl CHA Representative
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()}                              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }

    }
    public DataSet BindAppScrutiny(string AppID)
    {
        /// <summary>
        /// Purpose : To fetch the products for scrutiny.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl Scrutiny
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()}                              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }

    }
    public DataSet BindAppListForAppointinInspOfficer(string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",AOID.ToString()}                    
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet SearchApplistForAppointinInspOfficer(string AOID, string consignmentID, string SourceCountry, string BOES, string IECODES, string BOEFdate, string BOEToDate, string FromDate, string Todate)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 16;
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",AOID.ToString()} 
                    ,{"@ConsignmentID",consignmentID.ToString()} 
                    ,{"@SourceC",SourceCountry.ToString()} 

                    ,{"@BOENo",BOES.ToString()} 
                    ,{"@IECODE",IECODES.ToString()}
                    ,{"@BOEFrmDate",BOEFdate.ToString()} 
                    ,{"@BOEToDate",BOEToDate.ToString()}

                    ,{"@FrmDate",FromDate.ToString()} 
                    ,{"@ToDate",Todate.ToString()} 
              
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }


    public int UpdateBulkAppForAppointInspOfficer(string[] ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks)
    {
        int j = 0; ;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 4;

            for (int i = 0; i < ConsID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@InspectionOfficer", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@AppointmentTime", AppointmentTime}  
               ,{"@AppointmentTimeTo", AppointmentTimeTo}    
               ,{"@Remarks", AppointmentTimeTo}    
            };
                j += cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }

            return j;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            j = 100;
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public int UpdateAppForAppointInspOfficer(string ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks)
    {
        int i;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@InspectionOfficer", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@AppointmentTime", AppointmentTime}  
               ,{"@AppointmentTimeTo", AppointmentTimeTo}    
               ,{"@Remarks", Remarks}    
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            i = 100;
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindAppListForAppointedInspOfficer(string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
              
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindSampleListForSumissionToLab(string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public int ForwardSampleInBulk_toLab(string portID, string[] SamID, string Lab, string[] ConsID, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks)
    {
        /// <summary>
        /// Purpose : To insert the sample records forwarded to lab and corresponding tests. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : FwdSampleToLab.aspx
        /// </summary>
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 8;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               ,{"@LabID", Lab} 
               ,{"@TransportMode", TransportMode} 
               ,{"@AOID", CreatedBy}       
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public int VisibleToLab_YN(string ConID, string DocID, char Flag)
    {
        /// <summary>
        /// Purpose : To update the document status if its visible to laboratory or not. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        int i = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConID.ToString()} 
               ,{"@DocID",DocID.ToString()} 
               ,{"@Flag",Flag.ToString()} 
           
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet GetSamplingDetails(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the sampling details for a consiognment
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()} 
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetSamplingLabTestsDetails(string ConsignmentID, string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the sampling details for a consiognment
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : UserControl : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()} 
               ,{"@AOID",AOID.ToString()}
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public int ForwardSampleInSingleWithRadiation(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string[] TestToPerform, string DispatchDate, string CreatedBy, string Remarks, string EndUsesRemarks)
    {
        /// <summary>
        /// Purpose : To insert the sample records forwarded to lab and corresponding tests. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : FwdSampleToLab.aspx
        /// </summary>
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 8;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@portID",portID.ToString()} 
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               ,{"@LabID", Lab[i]} 
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@AOID", CreatedBy}       
               ,{"@DateDispatch", DispatchDate}       
               ,{"@TestToPerform", TestToPerform[i]} 
               ,{"@Remarks", Remarks} 
               ,{"@EndUsesRemark", EndUsesRemarks} 
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public int ForwardSampleInSingleWithRadiation1(string portID, string[] SamID, string[] ConsID, string[] TransportMode, string DispatchDate, string CreatedBy, string Remarks, string[] DisDate, string EndUsesRemarks)
    {
        //string[] Lab,string[] TestToPerform,
        /// <summary>
        /// Purpose : To insert the sample records forwarded to lab and corresponding tests. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : FwdSampleToLab.aspx
        /// </summary>
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 11;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}
               ,{"@portID", portID}
               //,{"@LabID", Lab[i]} 
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@AOID", CreatedBy}       
               //,{"@DateDispatch", DispatchDate}       
               //,{"@TestToPerform", TestToPerform[i]} 
               ,{"@Remarks", Remarks} 
              ,{"@EndUsesRemark", EndUsesRemarks} 
               ,{"@DisDate",DisDate[i]}
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;

        }

        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet GetProductsForScrutiny(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the PRODUCTS DETAILS OF A CONSIGNMENT FOR SCRUTINY
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()} 
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public int ForwardApplication(FSSAIProperty objFSSAI)
    {   /// <summary>
        /// Purpose : To update the scrutiny status of NOC applications. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx
        /// </summary>

        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            int qtype = 0;
            string SPName = "AO_PROCEDURE_5";
            int TotalSample = Convert.ToInt32(objFSSAI.TotalSample1);
            if (!string.IsNullOrEmpty(objFSSAI.QType.ToString()))
            {
                qtype = Convert.ToInt16(objFSSAI.QType);
                // objFSSAI.TotalSample = 1;

                for (int i = 0; i < TotalSample; i++)
                {
                    string[,] MySPValuesSample = new string[,]
                {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID}
               ,{"@HSCODE",objFSSAI.HSCODE[i]}
               ,{"@SampleStatus",objFSSAI.SampleStatus[i]}
               ,{"@AORemark",objFSSAI.AORemark[i]}
               ,{"@NoofSample",objFSSAI.NoofSample[i]}
               ,{"@ItemCode",objFSSAI.ItemCode[i]}
               ,{"@ClarificationRequired",objFSSAI.ClarificationRequired[i]}
               ,{"@IsSampleRequired",objFSSAI.IsSampleRequired[i]}
               ,{"@IsPhyRequired",objFSSAI.IsPhyRequired[i]}
               ,{"@ClarificationAccepted",objFSSAI.ClarificationAccepted[i]}
               ,{"@ContanersToBeGrounded",objFSSAI.ContanersToBeGrounded[i]}
               ,{"@IsRadSampleRequired",objFSSAI.RadiationSampleReq[i]}
               ,{"@NoofRadSample",objFSSAI.RadiationSampleNos[i]}
              ,{"@AOID",objFSSAI.UserID}
              ,{"@CreatedByTO",objFSSAI.CreatedBy}
              ,{"@FLAG",objFSSAI.AppStatus}
               // *************  Added By Nandan Rai date (20/01/2016) for PADR Status //
              //,{"@PADR_STAUS",objFSSAI.PADR}
              //***************  End Nandan Rai ***************
              //*******Added By Jitendra as on 19.02.2016*********************//
              ,{"@FIPS_RCMDN",objFSSAI.FIPS_RCMDN[i]}
              ,{"@SlotNo",objFSSAI.SlotNo[i]}
              ,{"@RepetitionNo",objFSSAI.RepetitionNo[i]}
              ,{"@SeqNo",objFSSAI.SeqNo[i]}
              ,{"@Type",objFSSAI.Type[i]}
              //*****************End*****************************************//

              //*******Added By Jitendra as on 02.03.2016*********************//
              ,{"@IECODE",objFSSAI.IE_CODE[i]}
              ,{"@CoO",objFSSAI.CoO[i]}
              ,{"@MANF",objFSSAI.MANF[i]}
            
              //*****************End*****************************************//

              ,{"@AlertMsg",objFSSAI.AlertMsg[i]}
              ,{"@INVOICE_SR_NO",objFSSAI.INVOICE_SR_NO[i]}
             // ,{"@QuantitySample",objFSSAI.FoodCategory[i]}
              ,{"@FoodCategory","1"}
             
                };
                    cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
                }
            }
            else
            {
                qtype = 1;
                for (int i = 0; i < TotalSample; i++)
                {
                    string[,] MySPValuesSample = new string[,]
                {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID}
               ,{"@HSCODE",objFSSAI.HSCODE[i]}
               ,{"@SampleStatus",objFSSAI.SampleStatus[i]}
               ,{"@AORemark",objFSSAI.AORemark[i]}
               ,{"@NoofSample",objFSSAI.NoofSample[i]}
               ,{"@ItemCode",objFSSAI.ItemCode[i]}
               ,{"@ClarificationRequired",objFSSAI.ClarificationRequired[i]}
               ,{"@IsSampleRequired",objFSSAI.IsSampleRequired[i]}
               ,{"@IsPhyRequired",objFSSAI.IsPhyRequired[i]}
               ,{"@ClarificationAccepted",objFSSAI.ClarificationAccepted[i]}
               ,{"@ContanersToBeGrounded",objFSSAI.ContanersToBeGrounded[i]}
               ,{"@IsRadSampleRequired",objFSSAI.RadiationSampleReq[i]}
               ,{"@NoofRadSample",objFSSAI.RadiationSampleNos[i]}
              ,{"@AOID",objFSSAI.UserID}
              ,{"@CreatedByTO",objFSSAI.CreatedBy}
              ,{"@FLAG",objFSSAI.AppStatus}
               // *************  Added By Nandan Rai date (20/01/2016) for PADR Status //
              //,{"@PADR_STAUS",objFSSAI.PADR}
              //***************  End Nandan Rai ***************
              //*******Added By Jitendra as on 19.02.2016*********************//
              ,{"@FIPS_RCMDN",objFSSAI.FIPS_RCMDN[i]}
              ,{"@SlotNo",objFSSAI.SlotNo[i]}
              ,{"@RepetitionNo",objFSSAI.RepetitionNo[i]}
              ,{"@SeqNo",objFSSAI.SeqNo[i]}
              ,{"@Type",objFSSAI.Type[i]}
             // ,{"@QuantitySample",objFSSAI.FoodCategory[i]}
              
              //*****************End*****************************************//

              //*******Added By Jitendra as on 02.03.2016*********************//
              ,{"@IECODE",objFSSAI.IE_CODE[i]}
              ,{"@CoO",objFSSAI.CoO[i]}
              ,{"@MANF",objFSSAI.MANF[i]}
            
              //*****************End*****************************************//

              ,{"@AlertMsg",objFSSAI.AlertMsg[i]}

                };
                    cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
                }
            }



            qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID}
               ,{"@Remarks",objFSSAI.Remark}
               ,{"@ShowRmrkToInsp",objFSSAI.ShowRmrkToInsp}
               ,{"@ShowRmrkToLab",objFSSAI.ShowRmrkToLab}


            };
            cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

            return 1;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return 0;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }













    public int ForwardAmendedApplication(FSSAIProperty objFSSAI)
    {
        /// <summary>
        /// Purpose : To update the scrutiny status of NOC applications. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx
        /// </summary>

        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            int qtype = 0;
            string SPName = "AO_PROCEDURE_5";
            if (!string.IsNullOrEmpty(objFSSAI.QType.ToString()))
            {
                qtype = 16;
                for (int i = 0; i < objFSSAI.TotalSample; i++)
                {
                    string[,] MySPValuesSample = new string[,]
                {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID}
               ,{"@HSCODE",objFSSAI.HSCODE[i]}
               ,{"@SampleStatus",objFSSAI.SampleStatus[i]}
               ,{"@AORemark",objFSSAI.AORemark[i]}
               ,{"@NoofSample",objFSSAI.NoofSample[i]}
               ,{"@ContanersToBeGrounded",objFSSAI.ContanersToBeGrounded[i]}
               ,{"@ItemCode",objFSSAI.ItemCode[i]}
               ,{"@ClarificationRequired",objFSSAI.ClarificationRequired[i]}
               ,{"@ClarificationAccepted",objFSSAI.ClarificationAccepted[i]}
               ,{"@IsSampleRequired",objFSSAI.IsSampleRequired[i]}
               ,{"@IsPhyRequired",objFSSAI.IsPhyRequired[i]}
               ,{"@IsRadSampleRequired",objFSSAI.RadiationSampleReq[i]}
               ,{"@NoofRadSample",objFSSAI.RadiationSampleNos[i]}
               ,{"@AOID",objFSSAI.UserID} 
               //--To Save AO scrutiny special Remark(Asad - 28052015)
               ,{"@Remarks",objFSSAI.Remark}
               ,{"@ShowRmrkToInsp",objFSSAI.ShowRmrkToInsp}
               ,{"@ShowRmrkToLab",objFSSAI.ShowRmrkToLab}
                //*******Added By Jitendra as on 01.03.2016*********************//
              ,{"@FIPS_RCMDN",objFSSAI.FIPS_RCMDN[i]}
              ,{"@SlotNo",objFSSAI.SlotNo[i]}
              ,{"@RepetitionNo",objFSSAI.RepetitionNo[i]}
              ,{"@SeqNo",objFSSAI.SeqNo[i]}
              ,{"@Type",objFSSAI.Type[i]}
              ,{"@IECODE",objFSSAI.IE_CODE[i]}
              ,{"@CoO",objFSSAI.CoO[i]}
              ,{"@MANF",objFSSAI.MANF[i]}
              ,{"@AlertMsg",objFSSAI.AlertMsg[i]}
              //*****************End*****************************************//
              ,{"@FoodCategory",objFSSAI.FoodCategory[i]}
                };
                    cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
                }
            }
            else
            {
                qtype = 3;
                for (int i = 0; i < objFSSAI.TotalSample; i++)
                {
                    string[,] MySPValuesSample = new string[,]
                {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",objFSSAI.ApplicationID}
               ,{"@HSCODE",objFSSAI.HSCODE[i]}
               ,{"@SampleStatus",objFSSAI.SampleStatus[i]}
               ,{"@AORemark",objFSSAI.AORemark[i]}
               ,{"@NoofSample",objFSSAI.NoofSample[i]}
               ,{"@ContanersToBeGrounded",objFSSAI.ContanersToBeGrounded[i]}
               ,{"@ItemCode",objFSSAI.ItemCode[i]}
               ,{"@ClarificationRequired",objFSSAI.ClarificationRequired[i]}
               ,{"@ClarificationAccepted",objFSSAI.ClarificationAccepted[i]}
               ,{"@IsSampleRequired",objFSSAI.IsSampleRequired[i]}
               ,{"@IsPhyRequired",objFSSAI.IsPhyRequired[i]}
               ,{"@IsRadSampleRequired",objFSSAI.RadiationSampleReq[i]}
               ,{"@NoofRadSample",objFSSAI.RadiationSampleNos[i]}
               ,{"@AOID",objFSSAI.UserID} 
               //--To Save AO scrutiny special Remark(Asad - 28052015)
               ,{"@Remarks",objFSSAI.Remark}
               ,{"@ShowRmrkToInsp",objFSSAI.ShowRmrkToInsp}
               ,{"@ShowRmrkToLab",objFSSAI.ShowRmrkToLab}
                //*******Added By Jitendra as on 01.03.2016*********************//
              ,{"@FIPS_RCMDN",objFSSAI.FIPS_RCMDN[i]}
              ,{"@SlotNo",objFSSAI.SlotNo[i]}
              ,{"@RepetitionNo",objFSSAI.RepetitionNo[i]}
              ,{"@SeqNo",objFSSAI.SeqNo[i]}
              ,{"@Type",objFSSAI.Type[i]}
              ,{"@IECODE",objFSSAI.IE_CODE[i]}
              ,{"@CoO",objFSSAI.CoO[i]}
              ,{"@MANF",objFSSAI.MANF[i]}
              ,{"@AlertMsg",objFSSAI.AlertMsg[i]}
              //*****************End*****************************************//              
                };
                    cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
                }
            }

            return 1;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return 0;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }


    public DataSet BindApplicationForGenerationofSampleID(string AOID)
    {
        /// <summary>
        /// Purpose : To fetch the LIST OF APPLICATIONS TO GENERATE SAMPLE IDS
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {

                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID} 
              
            };

            ds = new DataSet();
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;

        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public FSSAIProperty InsertSampleID(FSSAIProperty MyInputData)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_5";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@NoofSample",MyInputData.NoOfSMPL}
                ,{"@ConsignmentID",MyInputData.ConsignmentID}
                ,{"@AOID",MyInputData.AOID}
                ,{"@HSCode",MyInputData.HSCodeStr}
                ,{"@ItemCode",MyInputData.ItemCodeStr} 
                ,{"@NoofRadSample",MyInputData.RadSample.ToString()}
            };
        //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
        //return MyInputData;

        string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

        return MyInputData;
    }
    public DataSet ChartClar_VS_Pending(string AOID)
    {
        //Code fragment to get the values for charting comparision between all new NOC applications and applications Accepted in scrutiny.
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindAppforUpdateVisualInsp(string AOID, string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_5";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",SearchVal.ToString()}
               
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    public DataSet BindReportLabSample(FSSAIProperty Prop)
    {
        /// <summary>
        /// Purpose : CODE FRAGMENT TO GENERATE THE LABORATORY SAMPLE TRACKER
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AdminReports_Procedure4";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@Year",Prop.Year.ToString()}
                ,{"@Months",Prop.Months.ToString()}
                ,{"@LabID",Prop.LabID.ToString()}
                ,{"@AOID",Prop.AOID}
                ,{"@SampleStatus",Prop.SampleStatus[0]}
            };

            ds = new DataSet();
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetRecordsP(string AOID, string FromDT, string ToDT, string LabID)
    {
        /// <summary>
        /// Purpose : TO FETCH THE LIST OF PAYMENTS MADE BY CHAs OR IMPORTERS FOR A SPECIFIC TIME AND LAB OR ALL
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// 
        /// Change History : Comments added by Saurabh on Aug,2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AdminReports_Procedure4";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
               ,{"@FromDate",FromDT.ToString()}
               ,{"@ToDate",ToDT.ToString()}
               ,{"@LabID",LabID.ToString()}
            };

            ds = new DataSet();
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public int InsertVisualInsp(FSSAIProperty myprop)
    {
        /// <summary>
        /// Purpose : To update the visual inspection details for a consignment. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        int i = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsigmentID",myprop.ConsignmentID.ToString()} 
               ,{"@AOID", myprop.AOID}
               ,{"@SpecialCondition",myprop.SpecialConditions}
               ,{"@RemarkSpclCond",myprop.RemSpecialConditions} 
               ,{"@Labeling",myprop.Labelling}
               ,{"@RemarksLabel",myprop.RemLabelling} 
               ,{"@Damage",myprop.Damages} 
               ,{"@RemarksDam",myprop.RemDamages}
               ,{"@PhysicalItemFound",myprop.PhysicalConditions} 
               ,{"@RemarksPhys",myprop.RemPhysicalConditions} 
               ,{"@PackagingType",myprop.PackingType}
               ,{"@PackagingConditions",myprop.PackagingConditions} 
               ,{"@SampleCollectionDate",myprop.SampleCollectionDate} 
               ,{"@SampleCollectionTime",myprop.SampleCollectionTime}
               ,{"@Remarks",myprop.Remarks}

           
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public int InsertVisualInspNotDone(FSSAIProperty myprop)
    {
        /// <summary>
        /// Purpose : To update the visual inspection NOT DONE details for a consignment. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        int i = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 7;
            string[,] MySPValues = new string[,]
        {
            {"@Qtype",qtype.ToString()}
           ,{"@ConsigmentID",myprop.ConsignmentID.ToString()} 
           ,{"@AOID", myprop.AOID}
           ,{"@Remark", myprop.Remarks}
           ,{"@SampleCollectionDate", myprop.SampleCollectionDate}
        };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet GetVIHistory(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the visual inspection history for a consignment
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 8;
            string[,] MySPValues = new string[,]
        {
            {"@Qtype",qtype.ToString()}
           ,{"@ConsignmentID",ConsignmentID.ToString()} 
          
                         
        };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetScrutinyDetails(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the scrutiny details for a consignment
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ScrutinyIn.aspx : 
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 8;
            string[,] MySPValues = new string[,]
        {
            {"@Qtype",qtype.ToString()}
           ,{"@ConsignmentID",ConsignmentID.ToString()} 
          
                         
        };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet SearchEngin(FSSAIProperty myprop)
    {
        /// <summary>
        /// Purpose : To search consignments. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        DataSet DS = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FICS_SEARCH";
            int qtype = 1;
            string[,] MySPValues = new string[,]
        {
            {"@Qtype",qtype.ToString()}
           ,{"@ConsignmentID",myprop.ConsignmentID} 
           ,{"@IECOE", myprop.IECode}
           ,{"@IMPNAME", myprop.Importer}
           ,{"@CHA_L", myprop.CHALicNo}
           ,{"@CHA_C", myprop.CHACompany}
           ,{"@BOE", myprop.BOE}
           ,{"@BOED", myprop.BOED}
           ,{"@COUNTRY", myprop.Country}
           ,{"@IGM", myprop.IGM}
           ,{"@SCR_STT", myprop.ScrutinyStatus}
           ,{"@SCR_DT", myprop.ScrutinyDate}
           ,{"@INS_NAME", myprop.Inspector}
           ,{"@SAMID", myprop.SampleID}
           ,{"@LAB", myprop.LabName}
           ,{"@NOC", myprop.NOCStatus}
           ,{"@PGNumber", myprop.DDNumber}
           ,{"@HS", myprop.HSCode1}
           ,{"@AOID", myprop.AOID}
          
        };
            DS = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return DS;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return DS;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindNONConCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {
        /// <summary>
        /// Purpose : To bind non conformance certificate. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 6;//40,Auth_Officer
            string[,] MySPValues = new string[,]
        {
              {"@Qtype",qtype.ToString()}
            , {"@ConsignmentID",AppID.ToString()}
            , {"@HSCODE",HSCode.ToString()}
            , {"@BillofEntry",BOE.ToString()}
            , {"@ItemCode",ItemCode.ToString()}
        };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindSampleGeneratedInForm1(string AOID, string ConID)
    {
        /// <summary>
        /// Purpose : To bind sample receipts for already generated samples. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",ConID.ToString()}
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindVisualInsPection(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()} 
              
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindAnalysisDetails(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the analysis details for a consignment
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsigmentID",ConsignmentID.ToString()}            
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetApplicationForDuplicateBOE(string BOE)
    {
        /// <summary>
        /// Purpose : To Get all application which having the same BOE
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@BOE",BOE.ToString()} 
              
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetWkly_Port_PerformenceReport(string Port)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int QueryType = 0;
            string SPName = "PORT_PERFORMANCE1";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                 {"@qtype", qtype.ToString()},
                 {"@PORT", Port}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    //Altaf 15112012

    public DataSet ChartForDraftPayment(string AOID)
    {

        // Function to retrieve the list of Application(s) which is/are waiting for approval of draft payment
        // This function has been used on page: FSSAI_AO/ListofDraftPayment.aspx in subfunction named: BindAppForApprovalofDraftPayment().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE11";
        int qtype = 6;// 50, Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
              
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    //public DataSet BindReportData(string portID)
    //{
    //    CommonFunction cmf = new CommonFunction();
    //    MyConnectionString objcon = new MyConnectionString();
    //    string myconnection = objcon.Constring;
    //    int Querytype = 0; // for Query type i.e. parameter or SP
    //    string SPName = "AdminReports_Procedure1";
    //    int qtype = 3;
    //    string[,] MySPValues = new string[,]
    //        {
    //            {"@qtype",qtype.ToString()}
    //           ,{"@Port",portID.ToString()}                              
    //        };

    //    DataSet ds = new DataSet();
    //    ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //    return ds;
    //}

    public DataSet SearchReportData(string portID, FSSAIProperty objProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports_Procedure1";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
                ,{"@Port",portID.ToString()}
                ,{"@Importer",objProp.Importer.ToString()} 
                ,{"@IECode",objProp.IECode.ToString()}
                ,{"@Country",objProp.Country.ToString()}
               
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public int ForwardSampleInBulk_toLab1(string portID, string[] SamID, string[] ConsID, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks)
    {
        //string Lab, as a parameter
        /// <summary>
        /// Purpose : To insert the sample records forwarded to lab and corresponding tests. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : FwdSampleToLab.aspx
        /// </summary>
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 12;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               //,{"@LabID", Lab} Altaf 19112012
               ,{"@portID", portID}
               ,{"@TransportMode", TransportMode} 
               ,{"@AOID", CreatedBy}       
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public DataSet BindReportData(string portID, FSSAIProperty objProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports_Procedure1";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
               ,{"@Port",portID.ToString()} 
               ,{"@AOID",objProp.AOID.ToString()}                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetdeadApplication(string AOID)
    {
        /// <summary>
        /// Purpose : To Get all dead application.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE18";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public string MakeActive_DeadApps(string ConID, string userid, string Chk, string App_status, string Appinactive_status)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string i = "0";
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE18";
            int qtype = 8;//Auth_Officer, 52
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConID}
               ,{"@UserID", userid}
               ,{"@CHK", Chk}
               ,{"@AppStatus", App_status}
               ,{"@AppInactive_status", Appinactive_status}
              
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function MakeActive_DeadApps");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public DataSet BindUserDetailsForMailMsg(string AppID)
    {
        /// <summary>
        /// Purpose : To Bind the details for the users which applid for NOC
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : Multiple pages
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE18";
            int qtype = 9;//40,Auth_Officer
            string[,] MySPValues = new string[,]
        {
              {"@Qtype",qtype.ToString()}
            , {"@ConsignmentID",AppID.ToString()}          
        };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetUserDetailsForINSMailMsg(string InspID)
    {
        /// <summary>
        /// Purpose : To Bind the details for the users which applid for NOC
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : Multiple pages
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE18";
            int qtype = 10;//40,Auth_Officer
            string[,] MySPValues = new string[,]
         {
              {"@Qtype",qtype.ToString()}
            , {"@InsOfficerID",InspID.ToString()}          
         };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public int InsertSingleInspAppointmntDtls(string ConsID, string cfsLocation, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointmentFrmDate, string AppointmentToDate,string PortID)
    {

        /// <summary>
        /// Purpose : To Insert the Single Inspection Appointment Details
        /// Created by : Saroj
        /// Created on : 10th Dec 2012
        /// 
        /// Change History :
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        int i;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@cfsLoc",cfsLocation}
               ,{"@ConsignmentID", ConsID} 
               ,{"@InspectionOfficer", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@AppointmentTime", AppointmentTime}  
               ,{"@AppointmentTimeTo", AppointmentTimeTo}    
               ,{"@Remarks", Remarks},
                {"@createdBy",createdBy},
                {"@AppointmentFrmDate",AppointmentFrmDate},
                {"@AppointmentToDate",AppointmentToDate},
                {"@PortId",PortID}

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            i = 100;
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }

    }
    /// <summary>
    /// Purpose : To Insert the Inspection Appointment Details
    /// Created by : Saroj
    /// Created on : 10th Dec 2012
    /// 
    /// Change History :
    /// In Use : YES
    /// Page : ListAssignInsp.aspx
    /// </summary>
    public int InsertInspectionApointmntDtls(string[] ConsID, string[] cfsLoc, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointmentFrmDate, string AppointmentToDate,string PortID)
    {


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 4;

            for (int i = 0; i < ConsID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@cfsLoc",cfsLoc[i]}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@InspectionOfficer", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@AppointmentTime", AppointmentTime}  
               ,{"@AppointmentTimeTo", AppointmentTimeTo}    
               ,{"@Remarks", Remarks},
               {"@createdBy",createdBy},
               {"@AppointmentFrmDate",AppointmentFrmDate},
                {"@AppointmentToDate",AppointmentToDate},
                {"@PortID" ,PortID}
            };
                j += cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }

            // return j;


        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");


        }

        finally
        {

            cmf = null;
            objcon = null;


        }

        return j;



    }

    public DataSet BindNONConCerificatePreview(string AppID, string HSCode, string BOE, string ItemCode)
    {
        /// <summary>
        /// Purpose : To bind non conformance certificate. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 7;//40,Auth_Officer
            string[,] MySPValues = new string[,]
        {
              {"@Qtype",qtype.ToString()}
            , {"@ConsignmentID",AppID.ToString()}
            , {"@HSCODE",HSCode.ToString()}
            , {"@BillofEntry",BOE.ToString()}
            , {"@ItemCode",ItemCode.ToString()}
        };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// Purpose : To Get the Appointment details 
    /// Created by : FICS Development Team
    /// Created on : DEC 2012
    /// 
    /// Change History : SAROJ : comments and try catch added
    /// In Use : YES
    /// Page : AO_ViApptStatus.aspx
    /// </summary>
    public DataSet GetAppointmentRequests(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            //int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@AOID",myProp.AOID},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLocation",myProp.CfsLocation}
                
              
                             
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    //string AOID, string consignmentID, string SourceCountry, string FromDate, string Todate
    /// <summary>
    /// Purpose : To fetch the list of application for which inspector is to be appointed
    /// Created by : FICS Development Team
    /// Created on : Sep 2012
    /// 
    /// Change History : Mukesh : comments and try catch added
    /// In Use : YES
    /// Page :  AO_ViApptStatus.aspx
    /// </summary>
    public int UpdateAppointmentDtls(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate)
    {

        int rtnVal = 0;

        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            //int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@AOID",myProp.AOID},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@TimeFrom",myProp.FromTime},
                {"@TimeTo",myProp.ToTime},
                {"@AppointmentDate",myProp.AppointmentDt},
                {"@updatedBy",myProp.UpdatedBy},
                {"@Inspector",myProp.Inspector},
                {"@Remark",myProp.Remarks},
                {"@CFSLocation",myProp.CfsLocation}, 
                {"@AppointmentFrmDate",AppointmentFrmDate},
                {"@AppointmentToDate",AppointmentToDate} 
              
                             
            };


            // ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");


        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");

        }
        finally
        {
            cmf = null;
            objcon = null;

        }

        return rtnVal;


    }

    public int AssignAppointmentDtls(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate)
    {

        int rtnVal = 0;

        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";
            //int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@AOID",myProp.AOID},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@TimeFrom",myProp.FromTime},
                {"@TimeTo",myProp.ToTime},
                {"@AppointmentDate",myProp.AppointmentDt},
                {"@updatedBy",myProp.UpdatedBy},
                {"@Inspector",myProp.Inspector},
                {"@Remark",myProp.Remarks},
                {"@AppointmentTime",myProp.AppointmentTime},
                {"@CFSLocation",myProp.CfsLocation},

                 {"@AppointmentFrmDate",AppointmentFrmDate},
                 {"@AppointmentToDate",AppointmentToDate}

            
              
                             
            };


            // ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");


        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");

        }
        finally
        {
            cmf = null;
            objcon = null;

        }

        return rtnVal;






    }

    public int UpdateMultiInspectionApointmntDtls(string[] ConsID, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string updatedBy)
    {


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            int qtype = 4;

            for (int i = 0; i < ConsID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@ConsignmentID", ConsID[i]} 
               ,{"@Inspector", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@TimeFrom", AppointmentTime}  
               ,{"@TimeTo", AppointmentTimeTo}    
               ,{"@Remark", Remarks},
               {"@updatedBy",updatedBy}
            };
                j += cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");


        }

        finally
        {

            cmf = null;
            objcon = null;


        }

        return j;
    }

    public DataSet BindAssignedLab123(string AOID, string ConsignmentID)
    {
        /// <summary>
        /// Purpose                     : To Bind Sample ID's Which Lab has Assigned For This Consignment ID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : FwdSampleToLabIn.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 1;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
              
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    //test
    //public DataSet BindAssignedLab(string[] ConsID)
    //{
    //    CommonFunction cmf = new CommonFunction();
    //    MyConnectionString objcon = new MyConnectionString();
    //    DataSet ds = new DataSet();

    //    string myconnection = objcon.Constring;
    //    int Querytype = 0; // for Query type i.e. parameter or SP
    //    string SPName = "AO_PROCEDURE_4";
    //    int qtype = 13;
    //    string[,] MySPValues = new string[,]
    //        {
    //            {"@Qtype",qtype.ToString()}              
    //           //,{"@MyConsign",str1}

    //        };
    //    ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //    return ds;
    //}

    public DataSet BindDetails(string HSCode)
    {
        /// <summary>
        /// Purpose                     : To Bind Chemical Parameters Details To Be Tested.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : LabTestDetails.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@HSCODE",HSCode}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindBiologicalDetails(string HSCode)
    {
        /// <summary>
        /// Purpose                     : To Bind Biological Parameters Details To Be Tested.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : LabTestDetails.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@HSCODE",HSCode}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet UpdateChemTestDetail(string HSCODE)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@HSCODE",HSCODE}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet UpdateBioTestDetail(string HSCODE)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@HSCODE",HSCODE}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public int InsertTestDetails(string[] TestSubCatCode, string[] Discipline, string[] TestParamCode, string[] ResultValue, string[] Remark, string[] StndrdVal, string[] TstMthod, FSSAIProperty objProp)
    {
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_6";
            int qtype = 6;
            for (int i = 0; i < TestParamCode.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@LabID",objProp.LabID.ToString()} 
                //,{"@ConsignmentID",objProp.ConsignmentID.ToString()} 
                ,{"@SampleID",objProp.SampleID.ToString()}
                ,{"@Discipline",Discipline[i]} 
                ,{"@TestSubCatCode",TestSubCatCode[i]} 
                ,{"@TestParamCode",TestParamCode[i]} 
                ,{"@ResultValue",ResultValue[i]} 
                ,{"@Remarks", Remark[i]}   
                ,{"@StandardValue", StndrdVal[i]}   
                ,{"@TestMethod", TstMthod[i]}   
                ,{"@AnalysisStartDate",objProp.AnalysisStartDate.ToString()}
                ,{"@AnalysisEndDate",objProp.AnalysisEndDate.ToString()}
                ,{"@TestResult",objProp.TestResult.ToString()}
               
           };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    public DataSet BindAllDetails(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindChemTestedDetails(string SampleID, string HS)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
                ,{"@HSCODE",HS.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindBioTestedDetails(string SampleID, string HS)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 9;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
                ,{"@HSCODE",HS.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetNotVisitedAppointents(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;


    }

    public DataSet GetInspector(FSSAIProperty myProp)
    {
        /// <summary>
        /// Purpose                     : To View The Application
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID},
               {"@PortID",myProp.PortID}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;


    }

    public DataSet GetPendingAppointments(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;


    }
    public DataSet GetDiscrepanciesStatus(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;


    }

    public int InsertVerificationDtls(FSSAIProperty myProp)
    {

        /// <summary>
        /// Purpose                     : To Insert Verification Details
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>

        int rtnVal = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE21";


            string[,] MySPValues = new string[,]
           {
              
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@Discrepancy",myProp.Discrepancy},
               {"@Inspector",myProp.Inspector},
               {"@VerificationDt",myProp.VerifyDate},
               {"@VerficationTime",myProp.VerifyTime},
               {"@Remark",myProp.Remark},
               {"@createdBy",myProp.CreatedBy},
               {"@cfsLoc",myProp.CfsLocation},
               {"@ItemCode",myProp.ItemCodeStr}
           };

            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
        }

        catch (Exception Ex)
        {
            //string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;
    }

    public int AssignAppntRqstByInsp(FSSAIProperty myProp, string AppointmentFrmDate, string AppointmentToDate)
    {
        int rtnVal = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE21";

            string[,] MySPValues = new string[,]
           {
              
               {"@Qtype",myProp.QType},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@cfsLoc",myProp.CfsLocation},
               {"@appointDate",myProp.AppointmentDt},
               {"@appntTimeFrom",myProp.FromTime},
               {"@appntTimeTo",myProp.ToTime},
               {"@Inspector",myProp.Inspector},
               {"@Remarks",myProp.Remarks},
               {"@createdBy",myProp.UpdatedBy},
               {"@AppointmentFrmDate",AppointmentFrmDate},   
               {"@AppointmentToDate",AppointmentToDate} ,
               {"@AppointmentType",myProp.AppRemark} ,
               {"@ItemCode",myProp.ItemCodeStr} ,
               {"@PortID",myProp.PortID}


           };

            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
        }

        catch (Exception Ex)
        {
            //string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }

        return rtnVal;
    }


    public DataSet GetDiscApp(string AOID)
    {
        /// <summary>
        /// Purpose : 
        /// Created by : FICS Development Team
        /// Created on : Dec 2012
        /// 
        /// Change History : Comments added by Saroj on Dec,2012.
        /// </summary>

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE21";
        int qtype = 3;// 35 ,Auth_Officer
        try
        {

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}              
                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;
    }

    public DataSet GetWeeklyReport(string AOID, string Port, string FromDate, string Todate)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SummaryReport";
        int qtype = 7;// 35 ,Auth_Officer
        try
        {

            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}
                , {"@PortID",Port.ToString()}
                , {"@Fromdt1",FromDate}
                , {"@ToDate1",Todate}
                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;
    }

    public DataSet GetRejRecommApps(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE21";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;



    }
    //Bhanu
    public DataSet ChartForLabPayment(string AOID)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE11";
        int qtype = 8;
        try
        {
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return ds;
    }
    //Chart for noc to be issued
    public DataSet ChartForNOCTobeGenerate(string AOID)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 7;
        try
        {
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }
    //Chart for noc Issued
    public DataSet ChartForNOCGenerated(string AOID)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 8;
        try
        {
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }
    public DataSet ChartForNOCRejected(string AOID)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_2";
        int qtype = 9;
        try
        {
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID.ToString()}                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }

    public DataSet BindCategory(FSSAIProperty objProp)
    {
        /// <summary>
        /// Purpose                     : To Bind Product Categories From Which Lab's Will Assign Their Scope of Category Testing.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_7";
            int qtype = 1;
            string[,] MySPValues = new string[,]
           {                
               {"@Qtype",qtype.ToString()},
               {"@LabID",objProp.LabID.ToString()}           
           };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {
            //string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }

    public int InsertProduct(FSSAIProperty objProp)
    {
        /// <summary>
        /// Purpose                     : To Add Product Categories.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        int rtnVal = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_7";
            int qtype = 2;
            string[,] MySPValues = new string[,]
           {              
               {"@Qtype",qtype.ToString()},
               {"@LabID",objProp.LabID.ToString()}, 
               {"@ProductCategory",objProp.ProductCategory.ToString()}, 
               {"@MasterProductCategory",objProp.MasterProductCategory.ToString()},  
               {"@Chemical",objProp.Chemical.ToString()},
               {"@Biological",objProp.Biological.ToString()}
           };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;
    }

    public int DeleteProduct(FSSAIProperty objProp)
    {
        /// <summary>
        /// Purpose                     : To Delete Product Categories From Assigned Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>


        int rtnVal = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_7";
            int qtype = 3;
            string[,] MySPValues = new string[,]
           {              
               {"@Qtype",qtype.ToString()},
               {"@LabID",objProp.LabID.ToString()}, 
               {"@ProductCategory",objProp.ProductCategory.ToString()}, 
               {"@MasterProductCategory",objProp.MasterProductCategory.ToString()}               
           };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;
    }

    public DataSet BindAssignedCategory(FSSAIProperty objProp)
    {
        /// <summary>
        /// Purpose                     : To Bind Assigned Product Categories With Lab Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_7";
            int qtype = 4;
            string[,] MySPValues = new string[,]
           {                
               {"@Qtype",qtype.ToString()},
               {"@LabID",objProp.LabID.ToString()}           
           };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }

    public DataSet GetAOHomeStatus(string AOID)
    {
        /// <summary>
        /// Purpose                     : To Bind Status Details for Home Page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_Home";
            int qtype = 1;
            string[,] MySPValues = new string[,]
           {                
               {"@Qtype",qtype.ToString()},
               {"@AOID",AOID}           
           };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }
    public DataSet GetPendingAppointmentSearch(FSSAIProperty Myprop)
    {

        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";
            string Qtype = "6";
            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",Qtype},
               {"@AOID",Myprop.AOID},
               {"@ConsignmentID",Myprop.ConsignmentID},
               {"@SourceCountry",Myprop.Country},
               {"@AppliedBy",Myprop.AppliedBy},
               {"@CFSLocation",Myprop.CfsLocation}
           };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }

        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;

        }

    }

    public DataSet GetNotVisitedAppointentSearch(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            email = new Email();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE20";
            string QType = "7";
            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",QType},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@SourceCountry",myProp.Country},
               {"@Inspector",myProp.Inspector},
               {"@CFSLocation",myProp.CfsLocation},
               {"@FrmDate",myProp.AppliedFDate},
               {"@ToDate",myProp.AppliedTDate},
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;

        }

        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;

        }
    }
    public DataSet GetAppointmentRequestSearch(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            string QType = "6";
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",QType},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@SourceC",myProp.Country},
               {"@AppliedBy",myProp.AppliedBy},
               {"@CFSLocation",myProp.CfsLocation}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetAppointmentRequestSearch");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindAppListForAppointedInspOfficerSearch(FSSAIProperty MyProp)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            string QType = "14";
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",QType},
               {"@AOID",MyProp.AOID},
               {"@ConsignmentID",MyProp.ConsignmentID},
               {"@SourceC",MyProp.Country},
               {"@AppliedBy",MyProp.AppliedBy},
               {"@CFSLocation",MyProp.CfsLocation}         
                             
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindSampleListForSumissionToLabSearch(FSSAIProperty MyProp)
    {
        /// <summary>
        /// Purpose : To fetch the list of application for which inspector is to be appointed
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : ListAssignInsp.aspx
        /// </summary>
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 15;
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString ()},
               {"@AOID",MyProp.AOID},
               {"@ConsignmentID",MyProp.ConsignmentID},
               {"@SourceC",MyProp.Country},
               {"@AppliedBy",MyProp.AppliedBy},
               {"@InspOffcerName",MyProp.Inspector},
               {"@BOENo",MyProp.BOE}                 
                             
            };

            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindSampleListSubmittedToLabSearch(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 11;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID.ToString()} 
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@SourceC",MyProp .Country} 
                ,{"@AppliedBy",MyProp.AppliedBy}
                ,{"@InspOfcerName",MyProp.Inspector}
		        ,{"@BillofEntry",MyProp.BOE}   
                 ,{"@LabID",MyProp.LabName}
                ,{"@FromDate",MyProp.SubmissionFrmDt} 
                ,{"@ToDate",MyProp.SubmissionTDt}           
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindSampleNotFitForAnalysisSearch(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 12;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID.ToString()} 
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@HSCODE",MyProp.HSCodePrdct} 
                ,{"@AppliedBy",MyProp.AppliedBy}
                ,{"@InspOfcerName",MyProp.Inspector} 
 		,{"@BillofEntry",MyProp.BOE}                             
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindSampleAcknowledgeByLabSearch(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE10";
            int qtype = 13;//63 Auth_Officer
            string[,] MySPValues = new string[,]
            {
             
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID.ToString()} 
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@HSCODE",MyProp.HSCodePrdct} 
                ,{"@AppliedBy",MyProp.AppliedBy}
                ,{"@InspOfcerName",MyProp.Inspector} 
		,{"@BillofEntry",MyProp.BOE}  
                             
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindSampleAcknowledgeByLabSearch");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetRejRecommAppsSearch(FSSAIProperty MyProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE21";
            int QType = 6;
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@AOID",MyProp.AOID},
               {"@ConsignmentID",MyProp.ConsignmentID},
               {"@SourceC",MyProp.Country},
               {"@ImpoterName",MyProp.Importer},
               {"@InspectedBy",MyProp.Inspector},
               {"@BOE",MyProp.BOE}
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }
    public DataSet Search(string ConsignmentID, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string Port, string NOC)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_HomeSearch";
            int QType = 1;
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@ConsignmentID",ConsignmentID},
               {"@IECode",IECode},
               {"@IMPName",ImpName},
               {"@Country",Country},
               {"@Product",Product},
               {"@HSCode",HSCode},
               {"@BOE",BOE},
               {"@CHAName",CHA},
               {"@Port", Port},
               {"@NOCNo", NOC}
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }
    /// <summary>
    /// Purpose : To Get the Payment Details of the consignment
    /// Created by : FICS Development Team
    /// Created on : Sep 2012
    /// 
    /// Change History : Mukesh : comments and try catch added
    /// In Use : YES
    /// Page : ListAssignInsp.aspx
    /// </summary>
    public DataSet GetPaymentDtls(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE22";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},               
               {"@ConsignmentID",myProp.ConsignmentID}               
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }


    }

    public DataSet GetRejectDtls(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE22";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},               
               {"@ConsignmentID",myProp.ConsignmentID}               
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }



    }
    /// <summary>
    /// Purpose : Insert Sample clarfication details forwarded by AO
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// 
    /// Change History : Saroj : comments and try catch added
    /// In Use : YES
    /// Page : AO/NOC.aspx
    /// </summary>
    public int SentSampForClarification(FSSAIProperty myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int rtnVal = 0;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE22";

            string[,] MySPValues = new string[,]
           {              
               {"@Qtype",myProp.QType},
               {"@sampId",myProp.SampleID},
               {"@labCode",myProp.LabCode},
               {"@labId",myProp.LabID},               
               {"@aoRemark",myProp.Remark}                              
           };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");


        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }

        return rtnVal;


    }

    /// <summary>
    /// Purpose : Get the List of Applications sent for clarification to Lab
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// 
    /// Change History : Saroj : comments and try catch added
    /// In Use : YES
    /// Page : AO/ListLabClar.aspx
    /// </summary>
    public DataSet GetAppsforLabClarification(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE22";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID}
                           
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();

        }
        return ds;

    }
    /// <summary>
    /// Purpose : Get the List of Applications Clarified by Lab
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// 
    /// Change History : Saroj : comments and try catch added
    /// In Use : YES
    /// Page : AO/ListLabClarified.aspx
    /// </summary>

    public DataSet GetLabClarifiedDetails(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE23";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},
               {"@AOID",myProp.AOID}
                           
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();

        }
        return ds;
    }

    //tej
    /// <summary>
    /// Purpose : Bind Laboratory according to Ao Name
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// 
    ///
    /// In Use : YES
    /// Page : AO/LabFwdNote.aspx
    /// </summary>
    public DataSet BindLaboratorySearch(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE23";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    //tej
    /// <summary>
    /// Purpose : Search Considnment according to lab and ao officer
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// In Use : YES
    /// Page : AO/LabFwdNote.aspx
    /// </summary>
    /// 
    public DataSet BindLaboratorySearch_Details(string AOID, string Labcode, string Fromdate, string Todate)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE23";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               ,{"@labCode",Labcode.ToString()} 
               ,{"@fromdate",Fromdate.ToString()} 
               ,{"@todate",Todate.ToString()}     
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }



    /// <summary>
    /// Purpose : Bind Ao officer details
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// In Use : YES
    /// Page : AO/LabFwdNote.aspx
    /// </summary>
    public DataSet Bind_AO_Details(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE23";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Purpose : Get Preferred Sampling Date and Time
    /// Created by : FICS Development Team
    /// Created on : March 2013 
    /// In Use : YES
    /// Page : AO/AssignInsp.aspx
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetSamplingDate(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE23";
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",myProp.QType},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@CFSLocation",myProp.CfsLocation}
              
                           
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();

        }
        return ds;


    }

    public int ReTest_InsertTestDetails(string[] TestSubCatCode, string[] Discipline, string[] TestParamCode, string[] ResultValue, string[] Remark, string[] StndrdVal, string[] TstMthod, FSSAIProperty objProp)
    {
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_6";
            int qtype = 10;
            for (int i = 0; i < TestParamCode.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@LabID",objProp.LabID.ToString()} 
                //,{"@ConsignmentID",objProp.ConsignmentID.ToString()} 
                ,{"@SampleID",objProp.SampleID.ToString()}
                ,{"@Discipline",Discipline[i]} 
                ,{"@TestSubCatCode",TestSubCatCode[i]} 
                ,{"@TestParamCode",TestParamCode[i]} 
                ,{"@ResultValue",ResultValue[i]} 
                ,{"@Remarks", Remark[i]}   
                ,{"@StandardValue", StndrdVal[i]}   
                ,{"@TestMethod", TstMthod[i]}   
                ,{"@AnalysisStartDate",objProp.AnalysisStartDate.ToString()}
                ,{"@AnalysisEndDate",objProp.AnalysisEndDate.ToString()}
                ,{"@TestResult",objProp.TestResult.ToString()}
               
           };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public DataSet SearchBindListNOC(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 6;// 35 ,Auth_Officer
        string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BOE}
                ,{"@SampleID",MyProp.SampleID}
               
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet SearchBindApprovedNOC(FSSAIProperty MyProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();

        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype =19; //7;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate} 
 		, {"@BillofEntry",MyProp.BOE}               
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet SearchBindRejectedNOC(FSSAIProperty MyProp)
    {
        // Function to Retrive the List of Applications of Rejected NOC. 
        // This function has been used on page: FSSAI_AO/ListRejNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
  		       ,{"@BillofEntry",MyProp.BOE}
                ,{"@PortID",MyProp.PortID}

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function SearchBindRejectedNOC");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetdeadApplicationSearch(FSSAIProperty MyProp)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID} 
                ,{"@ConsignmentID",MyProp.ConsignmentID} 
                ,{"@SourceC",MyProp.Country } 
                ,{"@BOE",MyProp.BOE} 
                ,{"@ImporterName",MyProp.Importer} 
                ,{"@FrmDate",MyProp.AppliedFDate} 
                ,{"@ToDate",MyProp .AppliedTDate}                              
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetDiscAppSearch(FSSAIProperty MyProp)
    {
        /// <summary>
        /// Purpose : 
        /// Created by : FICS Development Team
        /// Created on : Dec 2012
        /// 
        /// Change History : Comments added by Saroj on Dec,2012.
        /// </summary>

        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE21";
        int qtype = 7;

        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
                    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetDiscAppSearch");
            return ds = null;

        }

        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;

        }

    }
    //**//
    public DataSet BindNewAppForProcessSearch(FSSAIProperty MyProp)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_1";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",MyProp.AOID} 
               ,{"@ConsignmentID",MyProp.ConsignmentID} 
               ,{"@SourceC",MyProp.Country} 
               ,{"@BOENo",MyProp.BOE} 
               ,{"@IECODE",MyProp.IECode} 
                ,{"@BOEFrmDate",MyProp.BOEFromDate} 
               ,{"@BOEToToDate",MyProp.BOEToDate}  
               ,{"@FrmDate",MyProp.AppliedFDate} 
               ,{"@ToDate",MyProp.AppliedTDate}  
                ,{"@PADR",MyProp.PADR}  // ***********************  Added by nandan rai date (19/01/2016) for PADR ******************
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNewAppForProcessSearch");
            return ds = null;
        }

        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;

        }

    }

    public DataSet BindAmenedAppListForProcessSearch(FSSAIProperty MyProp)
    {
        /// <summary>
        /// Purpose : To fetch the list of applications for which clarification has been given by the applicant.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History
        /// In Use : YES
        /// Page : ListClarified.aspx
        /// </summary>
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_2";
            int qtype = 10;
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",MyProp.AOID} 
                    ,{"@ConsignmentID",MyProp.ConsignmentID} 
                    ,{"@SourceC",MyProp.Country} 
                    ,{"@BOE",MyProp.BOE} 
                    ,{"@IECODE",MyProp.IECode}  
                    ,{"@BOEFrmDate",MyProp.BOEFromDate} 
                    ,{"@BOEToDate",MyProp.BOEToDate}  
                    ,{"@FrmDate",MyProp.AppliedFDate} 
                    ,{"@ToDate",MyProp.AppliedTDate} 
                     //***************  Added By nandan rai date (20/01/2016) for PADR search ****************
                    ,{"@PADR",MyProp.PADR}
                    //*************  End nandan rai ***************************************************
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindAmenedAppListForProcessSearch");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;
        }
    }

    public DataSet BindResubmitAppDetailsForProcessSearch(FSSAIProperty MyProp)
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_2";
            int qtype = 11;
            string[,] MySPValues = new string[,]
            {

            {"@Qtype",qtype.ToString()}
            ,{"@AOID",MyProp.AOID} 
            ,{"@ConsignmentID",MyProp.ConsignmentID} 
            ,{"@SourceC",MyProp.Country} 
            ,{"@FrmDate",MyProp.AppliedFDate} 
            ,{"@ToDate",MyProp.AppliedTDate} 
            ,{"@IECODE",MyProp.IECode} 
            ,{"@BOE",MyProp.BOE} 
            ,{"@BOEFrmDate",MyProp.BOEFromDate} 
            ,{"@BOEToDate",MyProp.BOEToDate} 

            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindResubmitAppDetailsForProcessSearch");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;
        }
    }

    public DataSet BindRejectedAppForProcessSearch(FSSAIProperty MyProp)
    {
        //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
        // Function to retrieve the list of Rejected Application(s). 
        // This function has been used on page: FSSAI_AO/ListofRejectedNOC.aspx in subfunction named: bindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_2";
            int qtype = 12;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID} 
                ,{"@ConsignmentID",MyProp.ConsignmentID} 
                ,{"@SourceC",MyProp.Country} 
                ,{"@BOE",MyProp .BOE} 
                ,{"@IECODE",MyProp.IECode}  
                ,{"@BOEFrmDate",MyProp.BOEFromDate} 
                ,{"@BOEToDate",MyProp.BOEToDate}  
                ,{"@FrmDate",MyProp.AppliedFDate} 
                ,{"@ToDate",MyProp.AppliedTDate}                                            
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindResubmitAppDetailsForProcessSearch");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;
        }

    }

    public DataSet BindWaitPaymentAppSSearch(FSSAIProperty MyProp)
    {
        //MK- FRAGMENT TO FETCH THE LIST OF APPLICATIONS FOR WHICH SCRUTINY IS DONE AND PAYMENT IS YET TO BE RECEIVED.
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_2";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID} 
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@SourceC",MyProp.Country}
                ,{"@BOE",MyProp.BOE}
                ,{"@IECODE",MyProp.IECode}  
                ,{"@BOEFrmDate",MyProp.BOEFromDate}
                ,{"@BOEToDate",MyProp.BOEToDate} 
                ,{"@FrmDate",MyProp.AppliedFDate}
                ,{"@ToDate",MyProp.AppliedTDate} 
                ,{"@PADR",MyProp.PADR}// Added By Nandan Rai date(03/02/2016) for Search from PADS
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
            email = null;
        }
    }

    // Old Lab Process

    public int InsertTestDetails_Old(FSSAIProperty objProp)
    {
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 1;

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@LabID",objProp.LabID.ToString()} 
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()} 
                ,{"@SampleID",objProp.SampleID.ToString()}
                //,{"@Discipline",Discipline[i]} 
                //,{"@TestSubCatCode",TestSubCatCode[i]} 
                //,{"@TestParamCode",TestParamCode[i]} 
                //,{"@ResultValue",ResultValue[i]} 
                //,{"@Remarks", Remark[i]}   
                //,{"@StandardValue", StndrdVal[i]}   
                //,{"@TestMethod", TstMthod[i]}   
                ,{"@AnalysisStartDate",objProp.AnalysisStartDate.ToString()}
                ,{"@AnalysisEndDate",objProp.AnalysisEndDate.ToString()}
                ,{"@TestResult",objProp.TestResult.ToString()}
                ,{"@FoodAnalyst",objProp.FoodAnalyst.ToString()}
                // ,{"@FoodAnalystQualification",objProp.FoodAnalystQualification.ToString()}
                //,{"@RegulationNo",objProp.RegulationNo.ToString()}
                ,{"@Remarks",objProp.Remark.ToString()} //**********************Added by jitendra as on 21.06.2014*************//

            };

            j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

            return j;
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int InsertRe_TestDetails_Old(FSSAIProperty objProp)
    {
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 8;

            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                ,{"@LabID",objProp.LabID.ToString()} 
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()} 
                ,{"@SampleID",objProp.SampleID.ToString()}
                //,{"@Discipline",Discipline[i]} 
                //,{"@TestSubCatCode",TestSubCatCode[i]} 
                //,{"@TestParamCode",TestParamCode[i]} 
                //,{"@ResultValue",ResultValue[i]} 
                //,{"@Remarks", Remark[i]}   
                //,{"@StandardValue", StndrdVal[i]}   
                //,{"@TestMethod", TstMthod[i]}   
                ,{"@AnalysisStartDate",objProp.AnalysisStartDate.ToString()}
                ,{"@AnalysisEndDate",objProp.AnalysisEndDate.ToString()}
                ,{"@TestResult",objProp.TestResult.ToString()}
                ,{"@FoodAnalyst",objProp.FoodAnalyst.ToString()}
                ,{"@Remarks",objProp.Remark.ToString()}
            };

            j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

            return j;
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Purpose : Gets the Product Details CFSLocation wise
    /// Created by : FICS Development Team
    /// Created on : 28th March 2013
    /// 
    /// Change History
    /// In Use : YES
    /// Page : UserControl/ProducDtlsCFSLocWise.ascx
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetPrdDtlsCFSLocWise(FSSAIProperty myProp)
    {
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLocation",myProp.CfsLocation}

               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }

    public DataSet GetDtlsForGenerateNCC(FSSAIProperty myProp)
    {
        /// <summary>
        /// Purpose : Gets the Product Details CFSLocation wise
        /// Created by : FICS Development Team
        /// Created on : 3rd April 2013
        /// 
        /// Change History
        /// In Use : YES
        /// Page : AO/NCC.ascx
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLocation",myProp.CfsLocation},
                {"@ItemCode",myProp.ItemCodeStr}
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;

    }

    public int GenerateNCC(FSSAIProperty myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int rtnVal = 0;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";

            string[,] MySPValues = new string[,]
           {              
               {"@Qtype",myProp.QType},                         
               {"@Remark",myProp.Remark},
               {"@CFSLocation",myProp.CfsLocation},
               {"@NOCStatus",myProp.NOCStatus},
               {"@AOID",myProp.AOID},
               {"@ConsignmentID",myProp.ConsignmentID},
               {"@ItemCode",myProp.ItemCodeStr}                  
											
	              
           };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");
        }

        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
        }

        finally
        {
            cmf = null;
            objcon = null;
        }

        return rtnVal;

    }

    public int IssueNCCToNOC(string ConsID, string HSCode, string BillofEntry, string NOCStatus, string Remark, string NOCBy, string ItemCode, string NCCToNOCAprvlFile)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE24";
        int qtype = 4;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@HSCODE", HSCode} 
               ,{"@BillofEntry", BillofEntry} 
               ,{"@NOCStatus", NOCStatus}       
               ,{"@Remark", Remark} 
               ,{"@AOID",NOCBy}
               ,{"@ItemCode",ItemCode}
               ,{"@NCCToNOCAprvlFile",NCCToNOCAprvlFile}

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public DataSet Retest_BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {
        // Function to Retrive the Details of Applications issued NOC. 
        // This function has been used on page: AO/NOC_Certificate.aspx in subfunction named: BindNOCForm().


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 8;//40,Auth_Officer
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
                , {"@ItemCode",ItemCode.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet Retest_BindNONConCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {
        /// <summary>
        /// Purpose : To bind non conformance certificate. 
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// 
        /// Change History : Mukesh : Comments and try catch added
        /// In Use : YES
        /// Page : usercontorl : ConsignmentDocLab.ascx
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE15";
            int qtype = 9;//40,Auth_Officer
            string[,] MySPValues = new string[,]
        {
              {"@Qtype",qtype.ToString()}
            , {"@ConsignmentID",AppID.ToString()}
            , {"@HSCODE",HSCode.ToString()}
            , {"@BillofEntry",BOE.ToString()}
            , {"@ItemCode",ItemCode.ToString()}
        };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose : Gets the List of Application(s) for which Inspector was Assigned
    /// Created by : FICS Development Team
    /// Created on : 02nd May 2013
    /// Change History
    /// In Use : YES
    /// Page : AO/AssignedInsp.aspx
    /// </summary>
    /// <param name="MyProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetAppforAssignedInsp(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",MyProp.QType},
                {"@AOID",MyProp.AOID},
                {"@ConsignmentID",MyProp.ConsignmentID},
                {"@SearchType",MyProp.SearchType},
                {"@CFSLocation",MyProp.CfsLocation},
                {"@InspId",MyProp.Inspector},
                {"@InspDate",MyProp.AppointmentDt}
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;

    }


    public DataSet GetlistSampleReturn(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@AOID",AOID},               
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }
    public int ApprovSampleReturn(FSSAIProperty MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int rtnVal = 0;
        int qtype = 6;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@SampleId",MyProp.SampleID},    
                {"@SamplecollectedBy",MyProp.SampleCollectedBy},
                {"@SampleColectedDate",MyProp.SampleCollectionDate},
                {"@SampleReturnApprovedRemark",MyProp.SampleReturnApprovedRemark},
                {"@SampleReturnApprovBy",MyProp.SampleReturnApprovBy}                
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in FSSAI_Officer-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the FSSAI_Officer-WCF function  : ApprovSampleReturn");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;

    }
    public DataSet GetlistSampleReturnSearch(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@IECode",MyProp.IECode},               
                {"@SampleId",MyProp.SampleID}, 
                {"@BillofEntry",MyProp.BOE}, 
                {"@ConsignmentID",MyProp.ConsignmentID}, 
                {"@AOID", MyProp.CreatedBy}   
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }
    public int InsertInspDtls(string[] ConsID, string[] cfsLoc, string InspOfficer, string AppointmentDate, string AppointmentTime, string AppointmentTimeTo, string Remarks, string createdBy, string AppointFrmDate, string AppointToDate,string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 17;

            for (int i = 0; i < ConsID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@cfsLoc",cfsLoc[i]}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@InspectionOfficer", InspOfficer} 
               ,{"@AppointmentDate", AppointmentDate} 
               ,{"@AppointmentTime", AppointmentTime}  
               ,{"@AppointmentTimeTo", AppointmentTimeTo}    
               ,{"@Remarks", Remarks}
               ,{"@createdBy",createdBy}
               ,{"@AppointmentFrmDate",AppointFrmDate}
               ,{"@AppointmentToDate",AppointToDate}
                ,{"@PortID",PortID}
            };
                j += cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }

            // return j;

        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return j;
    }
    public DataSet GetSampleReturnedDtls(FSSAIProperty MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE24";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",MyProp.QType},                
                {"@PortId",MyProp.PortID},
                {"@ConsignmentID",MyProp.ConsignmentID},
                {"@SampleId",MyProp.SampleID}
            
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in FSSAI_Officer-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the FSSAI_Officer-WCF function  : ApprovSampleReturn");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }

    //public DataSet GetInspDeatils(string ConsignmentID)
    //{
    //    /// <summary>
    //    /// Purpose : To fetch the visual inspection history for a consignment
    //    /// Created by : FICS Development Team
    //    /// Created on : 19 FEB 2012
    //    /// 
    //    /// Change History : JITENDRA : comments and try catch added
    //    /// In Use :  not YES
       
    //    /// </summary>
    //    DataSet ds = new DataSet();
    //    try
    //    {
    //        CommonFunction cmf = new CommonFunction();
    //        MyConnectionString objcon = new MyConnectionString();
    //        string myconnection = objcon.Constring;
    //        int Querytype = 0; // for Query type i.e. parameter or SP
    //        string SPName = "AO_PROCEDURE10";
    //        int qtype = 14;
    //        string[,] MySPValues = new string[,]
    //    {
    //        {"@Qtype",qtype.ToString()}
    //       ,{"@ConsigmentID",ConsignmentID.ToString()} 
          
                         
    //    };

    //        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //        return ds;
    //    }
    //    catch (Exception Ex)
    //    {
    //        //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
    //        //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
    //        return ds;
    //    }
    //    finally
    //    {
    //        cmf = null;
    //        objcon = null;
    //        ds.Dispose();
    //        ds = null;
    //    }
    //}
    /// <summary>
    /// Purpose : TO INSERT THE EDIT INORMATION BY CONSIGNMENT ID
    /// Created by : FICS Development Team
    /// Created on : 20 FEB 2012
    /// 
    /// Change History : JITENDRA : comments and try catch added
    /// In Use : YES

    /// </summary>
    public int InsertEditInfoDtls(string EditInfoID, string ConsID, string Status, string ItemCode, string BOE, string ConsIncrementId)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 11;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@EditInfoId",EditInfoID}
               ,{"@ConsignmentID", ConsID} 
               ,{"@SampleStatus", Status} 
               ,{"@itemscode", ItemCode} 
               ,{"@BOE", BOE} 
               ,{"@ConsIncrementId",ConsIncrementId} 
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;

        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return j;
    }

    /// <summary>
    /// Purpose : To Get the Appointment details 
    /// Created by : FICS Development Team
    /// Created on : 20-FEB-2014
    /// 
    /// Change History : JITENDRA : comments and try catch added
    /// In Use : YES
    /// Page   :   VisualInspectionHistory.ascx.cs
    /// </summary>
    public DataSet GetInsp_CHA_AckHistoryDtls(FSSAIProperty myProp)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE19";
            //int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@AOID",myProp.AOID},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLocation",myProp.CfsLocation}
             };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }


    /// <summary>
    /// Purpose : TO SHOW THE EDIT INORMATION BY CONSIGNMENT ID
    /// Created by : FICS Development Team
    /// Created on : 21 FEB 2012
    /// 
    /// Change History : JITENDRA : comments and try catch added
    /// In Use : YES

    /// </summary>
    public DataSet BindEditInfoDtls(string ConsID)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_5";
            int qtype = 12;
       string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@ConsignmentID", ConsID} 
             
            };
          ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
          return ds;
         }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return ds;
        }

        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
       
    }
    public DataSet Bind_labDetails(string lab_ID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",lab_ID}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public int update_labEmployee(string employee_ID, string action)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 14;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@employeeID", employee_ID} 
               ,{"@Action", action} 
               

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }
    public int insert_labEmployee(string Lab_Code, string Employee_name, string contact_no, string Email_ID, string designation)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 15;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@Employee_name", Employee_name} 
               ,{"@Lab_Code", Lab_Code} 
               ,{"@contact_no", contact_no} 
               ,{"@Email_ID", Email_ID} 
               ,{"@designation", designation} 
               

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }
    //For B format New
    public DataSet Bind_Bformat(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 11;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet Bind_BformatPDF(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 16;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet Bind_Analyst_Details(string lab_ID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 12;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",lab_ID}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    //


    // START - ADDED BY VISHWA  NOC LOG

    public int InsertNOCLOG(string IPADDRESS, string USER, string BTN_CLICK, string CONSIGNMENTID, string BOE, string ITEMCODE, string STATUS, string REMARK)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 9;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@IPADDRESS", IPADDRESS} 
                ,{"@USER", USER} 
                ,{"@BTN_CLICK", BTN_CLICK} 
                ,{"@ConsignmentID", CONSIGNMENTID} 
                ,{"@BillofEntry" ,BOE} 
                ,{"@ItemCode",ITEMCODE} 
                ,{"@NOCStatus", STATUS} 
                ,{"@Remark", REMARK} 

               

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }


    public DataSet GetNOCDetails(string ConsignmentID)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetLabDetails(string ConsignmentID)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 14;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }


    public DataSet GetLabClarification(string ConsignmentID)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_3";
            int qtype = 15;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
              
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : July 2014
    /// 
    /// Change History : Comments added by Jitendra on July,2014. 
    /// </summary>

    public DataSet BindChaProfileUpdateForApproval(string portID, string ChaLNo, string ChaAppliedfrmDate, string ChaAppliedToDate, string DateOfIssueFrmDate, string DateOfIssueToDate)
    {
        // Function to retrieve the list of Applications waiting for Approval of AO. 
        // This function has been used on page: AO/CHA_ApplicationForApproval.aspx in subfunction named: BindRcacAppForApproval().
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE4";
            int qtype = 7;// 2, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
               ,{"@ChaLicenSeNo",ChaLNo.ToString()} 
               ,{"@ChaAppliedfrmDate",ChaAppliedfrmDate.ToString()} 
               ,{"@ChaAppliedToDate",ChaAppliedToDate.ToString()} 
               ,{"@DateOfIssueFrmDate",DateOfIssueFrmDate.ToString()} 
               ,{"@DateOfIssueToDate",DateOfIssueToDate.ToString()} 

              
            };

            ds = new DataSet();
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindChaApplicationForApproval");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet CHAProfileUpdateForApprovalRejection(string CHA_Lic, string ID)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE11";
        int qtype = 9;//Auth_Officer ,4
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",CHA_Lic.ToString()} 
               ,{"@UserID",ID.ToString()} 
             };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    //***************Added by Jitendra as on 25.07.2014********************//

    public DataSet BindAuthPerson(string CHA_Lic)
    {
        // Function to retrieve the list of CHA's Registration(s) with full details for approval or rejection. 
        // This function has been used on page: AO/ApprovedCHAFullDetails.aspx in subfunction named: BindApplication().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE11";
        int qtype = 10;//Auth_Officer ,4
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",CHA_Lic.ToString()} 
              
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : July 2014
    /// 
    /// Change History : Comments added by Jitendra as on 25.07.2014
    /// </summary>

    public int ApproveRejectCHA_ProfileUpdate(FSSAIProperty objFSSAI)
    {
        // Function to Update the CHA's Profile(s) for Approve or Reject.


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE12";
            int qtype = 6;// 5, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",objFSSAI.CHALicNo.ToString()} 
               ,{"@CHAApproval",objFSSAI.ApprovedStatus.ToString()} 
               ,{"@AORemark",objFSSAI.Remarks.ToString()} 
               ,{"@ComapnyName",objFSSAI.CHACompany.ToString()} 
               ,{"@DateofIssue",objFSSAI.DateofIssue.ToString()} 
               ,{"@ValidUpto",objFSSAI.ValidUpto.ToString()}
               ,{"@UploadLicencee",objFSSAI.DocsUpload.ToString()} 
               ,{"@CHAAdd1",objFSSAI.CHAAdd1.ToString()}
               ,{"@CITY",objFSSAI.City.ToString()} 
               ,{"@State",objFSSAI.State.ToString()}
               ,{"@ChangeRequestID",objFSSAI.ChangeRequestID.ToString()}
               ,{"@PINCODE",objFSSAI.PIN}
               ,{"@AOID",objFSSAI.ApprovedBy}
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// 
    /// Change History : Comments added by Jitendra as on 12.08.2014
    /// </summary>

    public int ApproveRejectCHA_Prot(FSSAIProperty objFSSAI)
    {



        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE12";
            int qtype = 7;// 5, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_Lic",objFSSAI.CHALicNo.ToString()} 
               ,{"@CHAApproval",objFSSAI.ApprovedStatus.ToString()} 
               ,{"@AORemark",objFSSAI.Remarks.ToString()} 
               ,{"@ChangeRequestID",objFSSAI.ChangeRequestID.ToString()}
               ,{"@PortID",objFSSAI.PortID}
               ,{"@AOID",objFSSAI.ApprovedBy}
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }



    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by jitendra on Aug,2014.
    /// </summary>

    public int UpdateCHA_AuthLoginDetails(FSSAIProperty objFSSAI)
    {
        // Function to Update the CHA's Auth Person registration Details.


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE12";
            int qtype = 8;//6, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@XML_Login", objFSSAI.XMLLogin.ToString()}
                ,{"@CHA_Lic",objFSSAI.CHALicNo.ToString()} 
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {

            return i;


        }
        finally
        {
            cmf = null;
            objcon = null;

        }

    }

    #region--// AO Seek Reject Recommendation Clarification


    public int SeekClarification(string ConsignmentId, string Itemcode, string AORemark, string CreatedBy)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "RejectRecomm_Clarification";
        int qtype = 1;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentId", ConsignmentId} 
               ,{"@ItemCode", Itemcode} 
               ,{"@Remark", AORemark} 
                ,{"@CreatedBy", CreatedBy} 
             };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public DataSet BindClarificationDetails(string ConsignmentId, string Itemcode)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "RejectRecomm_Clarification";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype","4"},
               {"@ConsignmentId",ConsignmentId},
               {"@ItemCode",Itemcode}
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;



    }

    #endregion------------------



    #region --- AO Re-assignment of Inspector For Reject Recommendation

    public int AssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "RejectRecomm_Clarification";
        int qtype = 1;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", "5"}
               ,{"@ConsignmentId", ConsignmentId} 
               ,{"@ItemCode", Itemcode} 
               ,{"@Remark", Remark} 
                ,{"@CreatedBy", CreatedBy} 
                ,{"@CFSLocation", CFSLocation} 
                ,{"@Inspector", Inspector} 
                ,{"@AppointFromDateTime", AppointFromDateTime} 
                ,{"@AppointToDateTime", AppointToDateTime} 
                ,{"@AppointmentType", AppointmentType} 
             };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }




    public int ApproveUserAppointMent(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string CreatedBy, string AppointmentType)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "RejectRecomm_Clarification";
        int qtype = 10;
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", "10"}
               ,{"@ConsignmentId", ConsignmentId} 
               ,{"@ItemCode", Itemcode} 
               ,{"@Remark", Remark} 
                ,{"@CreatedBy", CreatedBy} 
                ,{"@CFSLocation", CFSLocation} 
                ,{"@Inspector", Inspector} 
                ,{"@AppointFromDateTime", AppointFromDateTime} 
                ,{"@AppointToDateTime", AppointToDateTime} 
                ,{"@AppointmentType", AppointmentType} 
                
             };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }


    public int ReAssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "RejectRecomm_Clarification";
        int qtype = 1;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", "11"}
               ,{"@ConsignmentId", ConsignmentId} 
               ,{"@ItemCode", Itemcode} 
               ,{"@Remark", Remark} 
                ,{"@CreatedBy", CreatedBy} 
                ,{"@CFSLocation", CFSLocation} 
                ,{"@Inspector", Inspector} 
                ,{"@AppointFromDateTime", AppointFromDateTime} 
                ,{"@AppointToDateTime", AppointToDateTime} 
                ,{"@AppointmentType", AppointmentType} 
             };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }


    public DataSet BindAfter11AMACK(string AOId)
    {

        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "RejectRecomm_Clarification";


            string[,] MySPValues = new string[,]
           {
                
               {"@Qtype","12"},
               {"@CreatedBy",AOId}
              
           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {

            string Msg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return ds;



    }


    public int ApproveUserAppAfter11AM(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string CreatedBy, string AppointmentType)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "RejectRecomm_Clarification";
        int qtype = 10;
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", "13"}

               ,{"@ConsignmentId", ConsignmentId} 
               ,{"@ItemCode", Itemcode} 
               ,{"@Remark", Remark} 
                ,{"@CreatedBy", CreatedBy} 
                ,{"@CFSLocation", CFSLocation} 
                ,{"@Inspector", Inspector} 
                ,{"@AppointFromDateTime", AppointFromDateTime} 
                ,{"@AppointToDateTime", AppointToDateTime} 
                ,{"@AppointmentType", AppointmentType} 
                
             };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
            return i;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    #endregion---------------

    #region //*****Added  by Jitendra as on 09.07.2014**********************//

    public DataSet BindAllReTest_Details(string SampleID)
    {
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 17;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    //For Retest B format New
    public DataSet Bind_ReTestBformat(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 18;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet Bind_RetestBformatPDF(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_6";
        int qtype = 19;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    #endregion---------------


     public DataSet SW_BindBOEDetails(string aoid, string boe)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 16;// 35 ,Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",aoid}
                ,{"@BOENoNEW",boe}
             };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public int SW_RejItem(string BOE, string Hscode, string Item, string invoice, string uniqueid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "SingleWindow_Procedure";
            int qtype = 17;//6, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@BOENoNEW", BOE}
                ,{"@HSCODE",Hscode} 
                 ,{"@ItemCode",Item} 
                  ,{"@INVNO",invoice} 
                   ,{"@UniqueID",uniqueid} 
                   
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {

            return i;


        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public int SW_AcceptBE(string BOE, string uniqueid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "SingleWindow_Procedure";
            int qtype = 18;//6, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@BOENoNEW", BOE}
                ,{"@UniqueID",uniqueid} 
                   
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {

            return i;


        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public int SW_RejectBE(string BOE, string uniqueid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "SingleWindow_Procedure";
            int qtype = 19;//6, Auth_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@BOENoNEW", BOE}
                ,{"@UniqueID",uniqueid} 
                   
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {

            return i;


        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public int InsertNOCStatusForCustomTables(string BillofEntry, string BillofEntryDate, string NOCStatus, string NOCNO, string NOCDate, string NOCBy, string HSCode, string Item)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 10;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@BOENoNEW", BillofEntry} 
               ,{"@BOEDate", BillofEntryDate} 
               ,{"@NOCStatus", NOCStatus} 
               ,{"@NOCNo", NOCNO} 
               ,{"@NOCDate", NOCDate} 
               ,{"@AOID",NOCBy}
               ,{"@HSCode",HSCode}
               ,{"@ItemCode",Item}
               
              

            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
            return i;

        }
        finally
        {
            cmf = null;
            objcon = null;
            //email = null;
        }
    }
    public DataSet GetNOCStatusForCustomTables(string AppID, string BillofEntry, string BillofEntryDate, string HSCode, string Item, string NOCBy)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 11;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@BOENoNEW", BillofEntry} 
               ,{"@BOEDate", BillofEntryDate} 
               ,{"@AOID",NOCBy}
               ,{"@HSCode",HSCode}
               ,{"@ItemCode",Item}
               ,{"@ConsID",AppID}
               
              

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

   
    public DataSet BindAcceptedBEDetails(string aoid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 23;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@AOID",aoid}
               
              

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindAcceptedBEDetailsBHQ()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 31;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
              // ,{"@AOID",aoid}



            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet SearchAcceptedBEDetails(string AOID, string BOE, string AccptFrmDt, string AccptToDt)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "SingleWindow_Procedure";
        int qtype = 24;//Auth_Officer, 107
        int i = 0;
        try
        {
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@BOENoNEW", BOE} 
               ,{"@AOID",AOID}
               ,{"@AcceptFrmDt",AccptFrmDt}
               ,{"@AcceptToDt",AccptToDt}
              

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
            return ds = null;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }


     #region-- Assign Role to TO ---

     public int AssignRole(string Qtype, string Inspector, string PortId, string Roles, string CreatedBy, string Status, string Remark)
     {



         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         int i = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";
             int qtype = 1;// 5, Auth_Officer
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@Inspector",Inspector} 
               ,{"@PortId",PortId} 
               ,{"@CreatedBy",CreatedBy} 
               ,{"@Status",Status}
               ,{"@Roles",Roles}
                ,{"@AO_Remark",Remark}

            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             return i;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }


     public DataSet GetAllRoles(string Qtype, string PortId, string UserName)
     {

         DataSet ds = new DataSet();
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";


             string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",Qtype},
               {"@PortId",PortId},
               {"@UserName",UserName}
              
           };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

         }

         catch (Exception Ex)
         {

             string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


         }

         finally
         {
             cmf = null;
             objcon = null;

         }

         return ds;



     }


     public DataSet GetDetails(string Qtype, string UserName, string Status, string PortId)
     {

         DataSet ds = new DataSet();
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";


             string[,] MySPValues = new string[,]
           {
                
               {"@Qtype",Qtype},
               {"@UserName",UserName},
                {"@Status",Status},
                 {"@PortId",PortId}
              
           };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

         }

         catch (Exception Ex)
         {

             string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


         }

         finally
         {
             cmf = null;
             objcon = null;

         }

         return ds;



     }


     public int AssignTO(string Qtype, string ConsignmentID, string Inspector, string AO_Remark, string CreatedBy,string PortID)
     {



         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         int i = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";

             string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
               ,{"@Inspector",Inspector} 
               ,{"@AO_Remark",AO_Remark} 
               ,{"@Status",CreatedBy}
                ,{"@PortID",PortID}


            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             return i;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }

     public DataSet GetAllAssignedApp(string Qtype, string AOID)
     {

         DataSet ds = new DataSet();
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";
             string[,] MySPValues = new string[,]
            {
                
               {"@Qtype",Qtype},
               {"@AOID",AOID}
              
           };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

         }

         catch (Exception Ex)
         {

             string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


         }

         finally
         {
             cmf = null;
             objcon = null;

         }

         return ds;



     }

     public DataSet BindRecallSearch(string AppId, string BOE, string AOID, string Fromdate, string Todate, string Status)
     {

         DataSet ds = new DataSet();
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";


             string[,] MySPValues = new string[,]
           {
                
               {"@Qtype","11"},
               {"@ConsignmentID",AppId},
               {"@BOE",BOE},
               {"@AOID",AOID},
               {"@Fromdate",Fromdate},
               {"@Todate",Todate},
               {"@Status",Status}
              
           };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

         }

         catch (Exception Ex)
         {

             string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");


         }

         finally
         {
             cmf = null;
             objcon = null;

         }

         return ds;



     }

     #endregion-----


     // Limit Visual Inspection Appointment Added by Vishwa

     public DataSet GetViNotDoneApp(string AOID)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "CHA_AppSupportingDOC";
         int qtype = 5;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",AOID}
                
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public int ClrForLimitAss(string ConsignmentID, string CFSLocation, string AO_Remark)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "CHA_AppSupportingDOC";
         int qtype = 6;//Auth_Officer,37
         string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsignmentID} 
               ,{"@CFSLocation", CFSLocation} 
               ,{"@Remark", AO_Remark}
               
              
            };
         int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
         return i;
     }
     #region *************Added By Jitendra as on 23.06.2015********************//
     /// <summary>
     /// Purpose : 
     /// Created by : FICS Development Team
     /// Created on : Mar,2015
     /// 
     /// Change History : Comments added by jitendra as on 05 Mar,2015.
     /// </summary>
     public DataSet BindListNOCApproval(string AOID, string RecommFlag)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 11;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               , {"@AOID",AOID.ToString()}
               , {"@RecommFlag",RecommFlag.ToString()}
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public DataSet SearchBindListNOCApproval(FSSAIProperty MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 12;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BOE}
                ,{"@SampleID",MyProp.SampleID}
                ,{"@RecommFlag",MyProp.SearchType}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public int UpdateNOC_ClrByAO(string ConsID, string SampleID, string INSPID, string Remark)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 13;//Auth_Officer,37
         string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@SampleID", SampleID} 
               ,{"@InspOffID", INSPID}
               ,{"@AORemark", Remark} 
              
            };
         int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
         return i;
     }
     public int SampleAssignTO(string Qtype, string SampleID, string Inspector, string AO_Remark, string CreatedBy)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         int i = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE14";

             string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype}
               ,{"@SampleID",SampleID} 
               ,{"@UserID",Inspector} 
               ,{"@AORemark",AO_Remark} 
               ,{"@AOID",CreatedBy}
               

            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             return i;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }
     public DataSet SearchBindRecallListNOC(FSSAIProperty MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 15;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BOE}
                 ,{"@SampleID",MyProp.SampleID}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public DataSet BindListRecallNOC(string AOID)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 16;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID}
              
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public int UpdateRecallStatus(string SampleID, string Remarks)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 17;//Auth_Officer,37
         string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@SampleID", SampleID} 
                ,{"@Remark",Remarks}
               
              
            };
         int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
         return i;
     }
     public DataSet ShowLogDtails(String SampleId)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 18;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@SampleID",SampleId}
                
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public bool CheckSampleStatus(string Sampleid)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         int rtnVal = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "INSP_Officer_PROC6";
             string[,] MySPValues = new string[,]
            {
                {"@Qtype","15"},
                {"@SampleIDs",Sampleid},
              
            };
             rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             if (rtnVal > 0)
             {
                 return true;
             }
             else
             {
                 return false;
             }

         }
         catch (Exception Ex)
         {
             return false;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }
     public int UpdateScrItemStatus(string AOID, string ConID, string ClrAccepted, string IsSampleReq, string Item, string ClrReq, string HS, string SampleStatus, string AORemark, string NoofSample, string CTG, string RSamReq, string NoofRSamples)
     {
         /// <summary>
         /// Purpose : To update the scrutiny status of NOC applications. 
         /// Created by : FICS Development Team
         /// Created on : Jun 2015
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
         /// Page : Process_RejRecommAfterScr.aspx
         /// </summary>

         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_5";
             int qtype = 3;

             string[,] MySPValuesSample = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConID} 
               ,{"@HSCODE",HS} 
               ,{"@SampleStatus",SampleStatus} 
               ,{"@AORemark",AORemark} 
               ,{"@NoofSample",NoofSample} 
               ,{"@ContanersToBeGrounded",CTG}
               ,{"@ItemCode",Item} 
               ,{"@ClarificationRequired",ClrReq} 
               ,{"@ClarificationAccepted",ClrAccepted} 
               ,{"@IsSampleRequired",IsSampleReq} 
               ,{"@IsRadSampleRequired",RSamReq}
               ,{"@NoofRadSample",NoofRSamples}
               ,{"@AOID",AOID} 
            };
             cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");


             return 1;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return 0;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }
     #endregion


     public int SW_UpdateRLOFileName(string Filename, string Rlono)
     {
        
         int ret = 0;
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "SingleWindow_Procedure";
         int qtype = 26;//Auth_Officer, 107
         try
         {
             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@AckFileName", Filename} 
               ,{"@NOCNo", Rlono} 
              
             };
             ret = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return ret;

         }
         catch (Exception Ex)
         {
             return ret;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }
     #region------Added By Jitendra as on 29.10.2015*****************************//
     public DataSet BindListRecalledNOCApproval(string AOID, string RecommFlag)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 21;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               , {"@AOID",AOID.ToString()}
               , {"@RecommFlag",RecommFlag.ToString()}
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public int UpdateAssignNOCLog(string Qtype, string SampleID, string Inspector)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         int i = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE14";

             string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype}
               ,{"@SampleID",SampleID} 
               ,{"@UserID",Inspector} 
            
            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             return i;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }

     }

     public DataSet SearchListOfRecalledNOCApproval(FSSAIProperty MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 24;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BOE}
                ,{"@SampleID",MyProp.SampleID}
                ,{"@RecommFlag",MyProp.SearchType}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     #endregion
     //**************************************************Created by nandan rai(10/10/2015) **************************************************
     public DataSet BindtRecallRecondedNOC(string AOID)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 20;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID}
              
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public DataSet SearchRecallRecondedNOC(FSSAIProperty MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 22;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@AOID",MyProp.AOID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.Inspector}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BOE}
                 ,{"@SampleID",MyProp.SampleID}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public bool CheckSampleRecondedNOCStatus(string Sampleid)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         int rtnVal = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "INSP_Officer_PROC6";
             string[,] MySPValues = new string[,]
            {
                {"@Qtype","16"},
                {"@SampleIDs",Sampleid},
              
            };
             rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             if (rtnVal > 0)
             {
                 return true;
             }
             else
             {
                 return false;
             }

         }
         catch (Exception Ex)
         {
             return false;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }

    //**************************************************End Nandan Rai **************************************************

     //*******************Added by jitendra as on 30.01.2016**********************************************************//
     public DataSet Bind_PADRBOE_Details(string AppID)
     {
         /// <summary>
         /// Purpose : To fetch the products for scrutiny.
         /// Created by : FICS Development Team
         /// Created on : jan 2016
         /// 
         /// Change History : jitendra : comments and try catch added
         /// In Use : YES
         /// Page   :  Scrutiny BOE Details
         /// </summary>
         DataSet ds = new DataSet();
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_4";
             int qtype = 18;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()}                              
            };


             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }

     }
     public int PADR_ForwardAmendedApplication(FSSAIProperty objFSSAI)
     {
         /// <summary>
         /// Purpose : To update the scrutiny status of NOC applications. 
         /// Created by : FICS Development Team
         /// Created on : Jan 2016
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
         /// Page : Scrutiny_BOE_Details.aspx
         /// </summary>

         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_5";
             int qtype = 13;

             string[,] MySPValuesSample = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",objFSSAI.ApplicationID} 
                ,{"@SampleStatus",objFSSAI.ScrutinyStatus} 
                ,{"@AOID",objFSSAI.UserID} 
                ,{"@AORemark",objFSSAI.Remark}
                ,{"@PADRClr_Required",objFSSAI.PADR_ClrRequired}
           };
             cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
             return 1;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return 0;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }

     public DataSet BindAmenedAppListForProcess_PADR(string AOID)
     {
         /// <summary>
         /// Purpose : To fetch the list of PADR applications for which clarification has been given by the applicant.
         /// Created by : FICS Development Team
         /// Created on : Jan 2016
         /// 
         /// Change History
         /// In Use : YES
         /// Page : ListClarified_PADR.aspx
         /// </summary>
         DataSet ds = new DataSet();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_2";
             int qtype = 13;
             string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",AOID.ToString()} 
                             
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }
     //*******************************End*****************************************************************************//

     //***************Added by jitendra as on 30.01.2016***********************************************************//
     public DataSet PADR_BindAmenedAppListForProcessSearch(FSSAIProperty MyProp)
     {
         /// <summary>
         /// Purpose : To fetch the list of applications for which clarification has been given by the applicant.
         /// Created by : FICS Development Team
         /// Created on : Jan 2016
         /// 
         /// Change History
         /// In Use : YES
         /// Page : ListClarified_PADR.aspx
         /// </summary>
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_2";
             int qtype = 14;
             string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",MyProp.AOID} 
                    ,{"@ConsignmentID",MyProp.ConsignmentID} 
                    ,{"@SourceC",MyProp.Country} 
                    ,{"@BOE",MyProp.BOE} 
                    ,{"@IECODE",MyProp.IECode}  
                    ,{"@BOEFrmDate",MyProp.BOEFromDate} 
                    ,{"@BOEToDate",MyProp.BOEToDate}  
                    ,{"@FrmDate",MyProp.AppliedFDate} 
                    ,{"@ToDate",MyProp.AppliedTDate}    
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function PADR_BindAmenedAppListForProcessSearch");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
             email = null;
         }
     }


    //****************************End*****************************************************************************//

     //***************Added by jitendra as on 19.02.2016***********************************************************//
     public DataSet Get_FIPS_ReCommendation(string ConID, string HSCode)
     {
         /// <summary>
         /// Purpose : To get the list of FIPS parameters.
         /// Created by : FICS Development Team
         /// Created on : Feb 2016
         /// 
         /// Change History
         /// In Use : YES
         /// Page : FeshApps.aspx
         /// </summary>
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "FIPS_Logic_New";
            // int qtype = 20;
             string[,] MySPValues = new string[,]
            {
               
                {"@ConsignmentID",ConID} 
                //,{"@HSCode",HSCode}  
                     
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function PADR_BindAmenedAppListForProcessSearch");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
             email = null;
         }
     }

     public DataSet GETHSCode(string ConsignmentID)
     {
         /// <summary>
         /// Purpose :TO get the HSCode consignment wise.
         /// Created by : jitendra 
         /// Created on : 17 Feb 2016
         /// 
         /// Change History
         /// In Use : YES

         /// </summary>
         DataSet ds = new DataSet();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_2";
             int qtype = 15;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConsignmentID} 
                             
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }
    //****************************End*****************************************************************************//

     //*************  Added BY NANDAN RAI DATE ON 18/02/2016 *******************************
     public DataSet ListNOC_FIPS(string AOID)
     {
         //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
         // Function to retrieve the list of Rejected Application(s). 
         // This function has been used on page: FSSAI_AO/ListofRejectedNOC.aspx in subfunction named: bindApplication().

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE_2";
         int qtype = 16;
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()}  
            };

         DataSet ds = new DataSet();
         ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public DataSet ListNOC_FIPS_Search(FSSAIProperty MyProp)
     {
         //MK CODE TO FETCH THE LIST OF APPLICATIONS WHICH AER REJECTED IN SCRUTINY.
         // Function to retrieve the list of Rejected Application(s). 
         // This function has been used on page: FSSAI_AO/ListofRejectedNOC.aspx in subfunction named: bindApplication().

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_2";
             int qtype = 17;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID} 
                ,{"@ConsignmentID",MyProp.ConsignmentID} 
                ,{"@SourceC",MyProp.Country} 
                ,{"@BOE",MyProp .BOE} 
                ,{"@IECODE",MyProp.IECode}  
                ,{"@BOEFrmDate",MyProp.BOEFromDate} 
                ,{"@BOEToDate",MyProp.BOEToDate}  
                ,{"@FrmDate",MyProp.AppliedFDate} 
                ,{"@ToDate",MyProp.AppliedTDate}                                            
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindResubmitAppDetailsForProcessSearch");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
             email = null;
         }

     }
    // ****************  END NANDAN RAI ************************************************

     //***************Added by jitendra as on 07.03.2016***********************************************************//
     public DataSet BindFIPS_ReCommendation(string ConID)
     {
         /// <summary>
         /// Purpose : To get the list of FIPS parameters.
         /// Created by : FICS Development Team
         /// Created on : Mar 2016
         /// 
         /// Change History
         /// In Use : YES
         /// Page : FeshApps.aspx
         /// </summary>
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_3";
             int qtype = 20;
             string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}  
                ,{"@ConsignmentID",ConID} 
                //,{"@HSCode",HSCode}  
                     
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function PADR_BindAmenedAppListForProcessSearch");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
             email = null;
         }
     }

     
     //**************Added By Jitendra as on 19.03.2016************************************************//
     public DataSet GetFIPS_ReCommendation(FSSAIProperty MyProp)
     {
         /// <summary>
         /// Purpose :TO get the HSCode consignment wise.
         /// Created by : jitendra 
         /// Created on : 19 Feb 2016
         /// 
         /// Change History
         /// In Use : YES

         /// </summary>
         DataSet ds = new DataSet();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_5";
             int qtype = 14;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",MyProp.ApplicationID}
                ,{"@XMLContainers",MyProp.XmlAppInsert} 
                             
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {

             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }
    //*******************************End*********************************************************//

     //**************Added By Jitendra as on 02.05.2016************************************************//

     public int Insert_FIPS_ReCommendation(string ConID)
     {
         /// <summary>
         /// Purpose : To insert fips Recommendation of NOC applications. 
         /// Created by : FICS Development Team
         /// Created on : May 2016
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
        
         /// </summary>

         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_5";
             int qtype = 15;

             string[,] MySPValuesSample = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConID} 
            
           };
             cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValuesSample, "");
             return 1;
         }
         catch (Exception Ex)
         {
            return 0;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }
    //*******************************End*********************************************************//

     //Following Method is created to update RLO details after NOC/NCC generation in SW_RELEASE_ORDER_MSG_FORMAT table(Asad,01052016)
     public int SW_InsertRLODetails(string Filename, string Rlono, string Rlodate, string Rlotype, string Itemno_sw, string Boe, string Boedate, string Aoid)
     {
         /// <summary>
         /// Purpose : To insert RLO details in RLO table. 
         /// Created by : FICS Development Team
         /// Created on : May 2016
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
         int ret = 0;
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "SingleWindow_Procedure";
         int qtype = 29;//Auth_Officer, 107
         try
         {
             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@AckFileName", Filename} 
               ,{"@NOCNo", Rlono} 
               ,{"@NOCDate", Rlodate} 
               ,{"@NOCStatus", Rlotype} 
               ,{"@ITEM_SNO", Itemno_sw} 
               ,{"@BOENoNEW", Boe} 
               ,{"@BOEDate", Boedate} 
               ,{"@AOID", Aoid} 
              
             };
             ret = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return ret;

         }
         catch (Exception Ex)
         {
             return ret;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }

     //Following Method is created to get RLO details after NOC/NCC generation to generate RLO message(Asad,01052016)
     public DataSet GetNOCStatusForRLO(string AppID, string BillofEntry, string BillofEntryDate, string HSCode, string Item, string NOCBy)
     {
         /// <summary>
         /// Purpose : To get NOC details to generate RLO message. 
         /// Created by : FICS Development Team
         /// Created on : May 2016
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "SingleWindow_Procedure";
         int qtype = 30;//Auth_Officer, 107
         int i = 0;
         try
         {
             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ////,{"@ConsignmentID", ConsID} 
               ,{"@BOENoNEW", BillofEntry} 
               ,{"@BOEDate", BillofEntryDate} 
               ,{"@AOID",NOCBy}
               ,{"@HSCode",HSCode}
               ,{"@ItemCode",Item}
               ,{"@ConsID",AppID}
               
              

            };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function GetlistSampleReturn");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }
     }

     //  ***************************   Added By Nandan Rai date (04/06/2016) for Binding Lab Active/ Inactive status due to delay in lab report ********************//
     public DataSet ActiveStatusBind(string qtype, string AOID, string LabId, string status)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE_1";
         // int qtype = 5;
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
               ,{"@LabID",LabId.ToString()}
               ,{"@STATUS",status.ToString()}
                                
            };

         DataSet ds = new DataSet();
         ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
    //  ----------------------  End Nandan Rai  ----------------------------------
     public int SubmitPortDetails(string Qtype, string ConsignmentID, string PortId, string Port)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         int i = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE_1";

             string[,] MySPValues = new string[,]
           {
                {"@Qtype",Qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID}
               ,{"@AOID",PortId}
               ,{"@Port",Port}

           };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return i;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApproveRejectApplication");
             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }







     public DataSet BindOfficers(string PortId)
     {
         //CommonFunction cmf = new CommonFunction();
         //MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE_1";
         int qtype = 16;
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",PortId.ToString()}

            };

         DataSet ds = new DataSet();
         ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }

     public DataSet BindBHQDetails(string ID)
     {
         //CommonFunction cmf = new CommonFunction();
         //MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE_1";
         int qtype = 16;
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",ID.ToString()}

            };

         DataSet ds = new DataSet();
         ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }


    public DataSet BindPortName(string portID)
    {
            DataSet ds = new DataSet();
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_4";
            int qtype = 19;
            string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@portID",portID.ToString()}

            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }

    public DataSet BindApplicationForScrutiny_BHQ()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AssignRole_TO";
            int qtype = 15;//4,INSP_Officer
            string[,] MySPValues = new string[,]
           {
                {"@Qtype",qtype.ToString()}
               // ,{"@Inspector",InspectorID}

           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }



    public DataSet BindPortName_BHQ()
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_4";
        int qtype = 20;
        string[,] MySPValues = new string[,]
        {
                    {"@Qtype",qtype.ToString()}
                   

        };


        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindRejectNOCApplication_INS(string AOID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 18;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectNOCApplication_RDD(string AOID)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 19;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectNOCApplication_BHQ()
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 20;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               //,{"@AOID",AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAllApplication_BHQ(FSSAIProperty myProp)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@FrmDate",myProp.AppliedFDate}
                ,{"@ToDate",myProp.AppliedTDate}
                ,{"@ConsignmentID",myProp.ConsignmentID}
                ,{"@BOE",myProp.BOE}
                ,{"@HSCODE",myProp.HS}
                ,{"@ItemDesc",myProp.ItemDesc}
                ,{"@BOEDate",myProp.BOED}
                ,{"@Country",myProp.Country}
                ,{"@TCountry",myProp.TCountry}
                ,{"@PortName",myProp.PortID}
                ,{"@IECODE",myProp.Importer}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAllApplication_RDD(FSSAIProperty myProp)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 22;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@FrmDate",myProp.AppliedFDate}
                ,{"@ToDate",myProp.AppliedTDate}
                ,{"@ConsignmentID",myProp.ConsignmentID}
                ,{"@BOE",myProp.BOE}
                ,{"@HSCODE",myProp.HS}
                ,{"@ItemDesc",myProp.ItemDesc}
                ,{"@BOEDate",myProp.BOED}
                ,{"@Country",myProp.Country}
                ,{"@TCountry",myProp.TCountry}
                ,{"@PortName",myProp.PortID}
                ,{"@IECODE",myProp.Importer}
               ,{"@AOID",myProp.AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAllApplication_INS(FSSAIProperty myProp)
    {
        //CommonFunction cmf = new CommonFunction();
        //MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE_1";
        int qtype = 23;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@FrmDate",myProp.AppliedFDate}
                ,{"@ToDate",myProp.AppliedTDate}
                ,{"@ConsignmentID",myProp.ConsignmentID}
                ,{"@BOE",myProp.BOE}
               ,{"@HSCODE",myProp.HS}
                ,{"@ItemDesc",myProp.ItemDesc}
                ,{"@BOEDate",myProp.BOED}
                ,{"@Country",myProp.Country}
                ,{"@TCountry",myProp.TCountry}
                ,{"@PortName",myProp.PortID}
                ,{"@IECODE",myProp.Importer}
               ,{"@AOID",myProp.AOID.ToString()}

            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet BindListNOC_RDD(string AOID)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE14";
        int qtype = 32;// 35 ,Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               , {"@AOID",AOID.ToString()}


            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApplicationStatusDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "CHA_HOMEPAGE";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicense",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApplicationIssuedNocDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "IMPORTER_PROCEDURE_01";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IECODE",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindClarificationAppListDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "CHA_Procedure_06";
        int qtype = 12;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindScrutinyRejectedAppDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "IMPORTER_PROCEDURE_07";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@CreatedBy",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindPendingAppointmentDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AssignRole_TO";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedNOCDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "IMPORTER_PROCEDURE_01";
        int qtype = 9;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IECODE",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApplicationHistoryDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "CHA_Procedure_02";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindNewAppForProcessDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_1";
        int qtype = 24;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetListOfApplicationForResubmissionDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_2";
        int qtype = 19;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAmenedAppListForProcessDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_2";
        int qtype = 20;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedAppForProcessDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_2";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindListAllNOCRejectFreshApps_INSDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_1";
        int qtype = 25;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetAcknowledgedAppointmentsDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "INSP_Officer_PROC3";
        int qtype = 9;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InsPectorID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppforUpdateVisualInspDetails(string AOID, string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "INSP_Officer_PROC1";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InsPectorID",AOID.ToString()}
                ,{"@ConsignmentID",ConsignmentID.ToString()}

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

}




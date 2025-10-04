using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using DALClassLibraryLogicsoft;
using System.Data;

// NOTE: If you change the class name "ReTest" here, you must also update the reference to "ReTest" in Web.config.
public class ReTest : IReTest
{
    Email email = new Email();
    CommonFunction cmf;
    MyConnectionString objcon;
    public void DoWork()
    {
    }

    /// <summary>
    /// Purpose : Function to apply rejected NOC application for ReTest case. 
    /// This function has been used on page: CHA_Module/ApplyForReTest.aspx in Event named: btnReTest_Click().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    public string ApplyForReTest(string ConsignmentID, string BOE, string HSCode, string Item, string SampleID, string Remarks, string User)
    {
        string OUT = "0";
        try
        {
            cmf = new CommonFunction();
            objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure1";
            int qtype = 1;//1;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConsignmentID}
                ,{"@BOE",BOE}
                ,{"@HSCODE",HSCode}
                ,{"@ItemCode",Item}
                ,{"@Remarks",Remarks}
                ,{"@SampleID",SampleID}
                ,{"@Createdby",User}
            };
            OUT = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return OUT;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return OUT;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string ReTest_DelTestPara(string sampleid, string Paratested, string value, string result, string method)
    {
        // Function to delete the parameters
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:BindSampleForSumissionToLab().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure3";
        int qtype = 5;//23, LABORATORY
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",sampleid}
                ,{"@ParameterName",Paratested}
                ,{"@Value",value}
                ,{"@ResultValue",result}
                ,{"@Method",method}
              
            };
        string Delete = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Delete;
    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string ReTest_InserParameter(string sampleid, string parametername, string value, string result, string method, string remarks)
    {

        // Function to get all samples not fit for analysys.
        // This function has been used on page: Labs/ListNotFit.aspx.cs in Function named:BindSampleForSumissionToLab().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure3";
        int qtype = 4;// 22 LABORATORY
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",sampleid}
                ,{"@ParameterName",parametername}
                ,{"@Value",value}
                ,{"@ResultValue",result}
                ,{"@Method ",method}
                ,{"@PRemarks",remarks}
               
            };
        string Insert = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Insert;

    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>
    public DataSet ReTest_GetTestedPara(string SampleID)
    {
        // Function to get all test parameter for the samples.
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:BindPFADetailsGrid().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure3";
        int qtype = 3;//24 LABORATORY
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID}
              
              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }




    /// <summary>
    /// Function Name : BindReTestCase_forPayment
    /// Parameters : Single - Property
    /// Purpose : This function used to get Application List for Retest case.
    /// Page Name : ..CHA\List_Retest_Payment.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>
    public DataSet BindReTestCase_forPayment(string CHA)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure1";
            int qtype = 2;//4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@CHA",CHA.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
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

    public int Insert_PaymentViaDD_details(ReTestProperties MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure1";
            int qtype = 3;// ReTestProcess, 5

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@Number",MyProp.PGNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@ServiceTaxAmt",MyProp.ServiceTaxAmt}
                , {"@Sample",MyProp.Sample}
                , {"@Payment",MyProp.Payment}
                , {"@UserType",MyProp.UserType}
                , {"@DDIssueDate",MyProp.DDIssuedate}
                , {"@DDIssueBank",MyProp.DDIssueBank}
                , {"@DDBranchName",MyProp.DDBranchName}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@HSCODE",MyProp.HSCode}
                , {"@ItemCode", MyProp.ItemCode}
                , {"@DocUpload", MyProp.DocsUpload}
                , {"@PaymentType", MyProp.PaymentType}//added by jitendra as on 02/04/2014
                , {"@PaymentDate",MyProp.CreatedOn}//Added by jitendra as on 25/04/2014
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception)
        {
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int Update_PaymentViaDD_details(ReTestProperties MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            //string SPName = "ReTestProcess";
            //int qtype = 6;
            string SPName = "ReTest_Procedure1";
            int qtype = 4;// ReTestProcess, 6 
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@Number",MyProp.PGNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@ServiceTaxAmt",MyProp.ServiceTaxAmt}
                , {"@Sample",MyProp.Sample}
                , {"@Payment",MyProp.Payment}
                , {"@UserType",MyProp.UserType}
                , {"@DDIssueDate",MyProp.DDIssuedate}
                , {"@DDIssueBank",MyProp.DDIssueBank}
                , {"@DDBranchName",MyProp.DDBranchName}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@HSCODE",MyProp.HSCode}
                , {"@ItemCode", MyProp.ItemCode}
                , {"@DocUpload", MyProp.DocsUpload}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception)
        {
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }





    public string ApprovedDraftPayment(string ConsID, string AOID, string PGNumber, string Remark, string ItemCode)
    {
        /// <summary>
        /// Purpose : PROCESS TO APPROVE THE DD PAYMENT REQUEST. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        string i = string.Empty;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID}
               ,{"@AOID", AOID} 
               ,{"@Number",PGNumber} 
               ,{"@Remarks",Remark} 
               ,{"@ItemCode",ItemCode} 
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public string ClarifyDraftPayment(string ConsID, string AOID, string PGNumber, string Remark, string ItemCode)
    {
        /// <summary>
        /// Purpose : PROCESS TO SEND THE DD PAYMENT REQUEST FOR CLARIFICATION. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        string i = string.Empty;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@AOID", AOID}  
               ,{"@Number", PGNumber} 
               ,{"@Remarks", Remark} 
               ,{"@ItemCode",ItemCode} 
            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public string RejectDraftPayment(string ConsID, string AOID, string PGNumber, string Remark, string ItemCode)
    {
        /// <summary>
        /// Purpose : PROCESS TO REJECT THE DD PAYMENT REQUEST. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        string i = string.Empty;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID}
               ,{"@AOID", AOID}  
               ,{"@Number", PGNumber} 
               ,{"@Remarks", Remark} 
               ,{"@ItemCode", ItemCode} 

            };
            i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }



    public DataSet BindSample_Details(string SampleID)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTestProcess";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@SampleID",SampleID.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }



    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>
    public DataSet BindaApplicationsInLab(string LabID)
    {
        // Function to get all sample for ReTest.
        // This function has been used on page: Labs/ReTest_SamRec.aspx.cs in Function named:BindApplications().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure2";
        int qtype = 1;// 15,ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindSample_DetailsForAckn(string SampleID)
    {
        // Function to get all samples details for the ReTest Sample.
        // This function has been used on page: Labs/ReTest_LabTestDetails.aspx.cs in Function named:BindSample_Details().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure2";
        int qtype = 2;// 16, ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
              
              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>
    public string InsertSampleAck(ReTestProperties Property)
    {
        // Function to insert the sample details.
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:InsertSampleAck().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure2";
        int qtype = 3;// 17,ReTestProcess
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@ConsignmentID",Property.ConsignmentID}
                ,{"@SampleCondition",Property.SampleCondition}
                ,{"@LabCodeNo",Property.LabCodeNo}
                ,{"@SampleReceiptDate",Property.SampleReceiptDate}
                ,{"@TypeofPacking",Property.TypeofPacking}
                ,{"@PackingCondition",Property.PackingCondition}
                ,{"@CreatedBy",Property.CreatedBy}
                ,{"@SampleRTime",Property.SampleReceiptTime}
                ,{"@AnalysisExpStartDate",Property.ExpectedAnalysisStartDate}
                ,{"@AnalysisExpEndDate",Property.ExpectedAnalysisEndDate}
                ,{"@DispatchDate",Property.DispatchDate}
                ,{"@RemarkSC",Property.RemarkSC}
                ,{"@RemarkPC",Property.RemarkPC}
                    //Added by Vaseem Ahamad
                ,{"@DateOfMan",Property.ManufactureDate}
                ,{"@BestBfreUsgDate",Property.BestbeforeDate}
                ,{"@RemarksOfVegAndNonVeg",Property.RemarksVg_Nvg}
                ,{"@ListOfIngredients",Property.RemarksIngredients}
                ,{"@NutritionalInfo",Property.RemarksNI}
                ,{"@RemarksOfFoodAdditives",Property.RemarksFA}
                ,{"@InstrForUse",Property.InstructionForUse}
                ,{"@LotBatchNo",Property.LotBatchNo}
                ,{"@LabelDetailSufficient",Property.LabelDetailsSufficeint}
                ,{"@RefNo",Property.RefNo}
                ,{"@VolAndWeight",Property.VolAndWeight}
                //Added by jitendra as on 03.06.2014
                ,{"@PhysicalAppearance",Property.PhysicalAppearance}
                ,{"@RegulationNo",Property.RegulationNo}
                ,{"@Unit",Property.Unit}//  

                  //Added by jitendra as on 04.06.2014
                  ,{"@RemarkSCforNotFIT",Property.RemarkSCforNotFIT}
                  //
                  //Added by jitendra as on 29.10.2015
                ,{"@ManufacturerDetails",Property.ManufactureDetails}
              
                //
                ,{"@MANF_MANTH_FLAG",Property.MANF_FLAG}//****************** Added by Nandan rai Date 29/10/2015 *******************************
                
            };
        //string OUT = "@Output";
        return (cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));


    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults(string LabID)
    {
        // Function to get the pending result for the samples
        // This function has been used on page: Labs/Retest_TestResult.aspx.cs in Function named:InsertSampleAck().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure2";
        int qtype = 4;// 18,ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults1(string LabID, string SampleID)
    {
        // Function to get the pending sample details 
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:BindPendingResults1().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure2";
        int qtype = 5;//19, ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }

    public DataSet BindTestToPerform(string SampleID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTestProcess";
        int qtype = 20;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
              
              
            };


        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string InsertFileName(ReTestProperties Property)
    {
        // Function used to insert the upload file name.
        // This function has been used on page: Labs/Retest_ResultUpdate.cs in Function named:Upload();

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure3";
        int qtype = 1;//21,ReTestProcess
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@ReportID",Property.ReportID}
                
                
                
            };
        return (cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));


    }
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>
    public string InsertResultFinal(ReTestProperties Property)
    {
        // Function to get all samples not fit for analysys.
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:InsertResultFinals().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure3";
        int qtype = 2;// 22, ReTestProcess
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@AnalysisStartDate",Property.AnalysisStartDate}
                ,{"@AnalysisEndDate",Property.AnalysisEndDate}
                ,{"@TestResult",Property.TestResult}
                ,{"@Remarks",Property.Remarks_If_Failed}
                ,{"@ResultDecDate",Property.ResultDeclarationdate}
                ,{"@xmlDocPFA",Property.XMLPFAVALUE}
            };
        string Insert = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Insert;
    }


    public DataSet BindSample_forIssue_ofNOC(string AOID, string ConsignmentID, string SampleID, string Applicant, string Importer)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_RETEST";
        int qtype = 10;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
               ,{"@AppliedBy",Applicant.ToString()}
               ,{"@ImporterName",Importer.ToString()}
              
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }



    public int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode,string SAM)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTestProcess";
        int qtype = 25;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@HSCODE", HSCode} 
               ,{"@BillofEntry", BillofEntry} 
               ,{"@ReportReceivedOn", ReportReceivedOn}       
               ,{"@NOCStatus", NOCStatus}       
               ,{"@Remarks", Remark} 
               ,{"@AOID",NOCBy}
               ,{"@ItemCode",ItemCode}
               ,{"@SampleID",SAM}
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }

    public DataSet BindNOCCerificate(string AppID, string HSCode, string BOE)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTestProcess";
        int qtype = 26;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet Bind_Issued_NOC(string AOID, string ConsignmentID, string BOE, string Applicant, string Importer)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_RETEST";
        int qtype = 12;//27 ReTestProcess.
        string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                    ,{"@AOID",AOID.ToString()}
                    ,{"@ConsignmentID",ConsignmentID.ToString()}
                    ,{"@AppliedBy",Applicant.ToString()}
                    ,{"@BOE",BOE.ToString()}
                    ,{"@ImporterName",Importer.ToString()}
             
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    public DataSet Bind_Rejected_NOC(string AOID, string ConsignmentID, string BOE, string Applicant, string Importer)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_RETEST";
        int qtype = 13;//28 ,ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
               ,{"@BOE",BOE.ToString()}
               ,{"@AppliedBy",Applicant.ToString()}
               ,{"@ImporterName",Importer.ToString()}
             
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindNewReTestCase(string AOID, string ConsignmentID, string ImporterName, string HsCode, string BOE)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF APPLICATIONS FOR RETESTING. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            cmf = new CommonFunction();
            objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@AOID",AOID.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
               ,{"@ImporterName",ImporterName.ToString()}
               ,{"@HSCODE",HsCode.ToString()}
               ,{"@BOE",BOE.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public string UpdateAO_Approval(string ConsignmentID, string BOE, string HSCode, string AO_Decision, string Remarks, string ItemCode, string User)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF APPLICATIONS FOR RETESTING. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        string a = string.Empty;
        try
        {
            cmf = new CommonFunction();
            objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTestProcess";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConsignmentID}
                ,{"@BOE",BOE}
                ,{"@HSCODE",HSCode}
                ,{"@AO_Decision",AO_Decision}
                ,{"@Remarks",Remarks}
                ,{"@Createdby",User}
                ,{"@ItemCode",ItemCode}


            };
            //string OUT = "@Output";
            a = (cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return a;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return a;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindReTestCase_forPaymentApproval(string AOID, string ConsignmentID, string SourceC, string DDAmount, string DDIssuedBank, string DraftNo, string DDIssueFrmDate, string DDIssueToDate)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF RETEST APPLICATIONS FOR WHICH PAYMENTS IS TO BE APPROVED. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            cmf = new CommonFunction();
            objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 3;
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
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindApplicationForDraftPaymentDetails(string AppID,string ItemCode)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF RETEST APPLICATIONS FOR WHICH PAYMENTS IS TO BE APPROVED. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AO_RETEST";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()}
               ,{"@ItemCode",ItemCode}

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindSample_forForwarding_toLab(string AOID, string ConsignmentID, string SampleID, string Applicant, string Importer)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF RETEST APPLICATIONS FOR WHICH PAYMENTS IS TO BE APPROVED. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()}

               ,{"@ConsignmentID",ConsignmentID.ToString()}
               ,{"@AppliedBy",Applicant.ToString()}
               ,{"@SampleID",SampleID.ToString()}
               ,{"@ImporterName",Importer.ToString()}

            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public int ForwardSampletoLab(string SamID, string ConsID, string Lab, string TransportMode, string DispatchDate, string CreatedBy, string TestToPerform, string Remarks)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF APPLICATIONS FOR RETESTING. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        int j = 0;

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 9;

            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@SampleID", SamID} 
               ,{"@ConsignmentID", ConsID} 
               ,{"@LabID", Lab} 
               ,{"@TransportMode", TransportMode} 
               ,{"@AOID", CreatedBy}       
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

            return j;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }
    public DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF APPLICATIONS FOR RETESTING. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Bhanu on July 2012.
        /// </summary>
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_RETEST";
            int qtype = 11;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BOE",BOE.ToString()}
                , {"@ItemCode",ItemCode}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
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


    public DataSet BindPaymentDetails(string AppID,string ItemCode)
    {
        /// <summary>
        /// Purpose : WCF Layer Functions TO FETCH THE LIST OF APPLICATIONS FOR RETESTING. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added FICS Technical Team
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure4";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}              
                , {"@ItemCode",ItemCode}   
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the ReTest-WCF function BindPaymentDetails");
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
    //*******New*******//
    public DataSet ReTestBindAllTestedForUploadFile(string LabID)
    {
        // Function to get the all tested sampleid and details.
        // This function has been used on page: Labs/AllTested.aspx.cs in Function named: BindAllTested().


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE3";
            int qtype = 8;// LABORATORY 10
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}              
              
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function BindAllTested");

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

    public int Insert_SignedPDFReTest(string FileName, string SampleID, string LabID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int i;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 7; // LABORATORY 19
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@FileName",FileName.ToString ()}
                ,{"@SampleID",SampleID.ToString ()} 
                ,{"@LabID",LabID.ToString()}  
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function Insert_SignedPDF");
            return i = 0;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public int Delele_SignedPDFReTest(string SampleID, string LabID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int i;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 8; // LABORATORY 19
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",SampleID.ToString ()} 
                ,{"@LabID",LabID.ToString()}  
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function Delele_SignedPDF");
            return i = 0;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public DataSet ReTestBindAllDetails(string SampleID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure4";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function ReTestBindAllDetails");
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


    public DataSet ReTestBindChemTestedDetails(string SampleID, string HS)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure4";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
                ,{"@HSCODE",HS.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function BindChemTestedDetails");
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

    public DataSet ReTestBindBioTestedDetails(string SampleID, string HS)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure4";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
                ,{"@HSCODE",HS.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in Retest Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the Retest function BindBioTestedDetails");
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
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults1_Retest(string LabID, string SampleID)
    {
        // Function to get the pending sample details 
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:BindPendingResults1().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Lab_PROCEDURE_Old_1";
        int qtype = 7;//19, ReTestProcess
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
              
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }

    public DataSet BindSampleListSubmittedToLab(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure4";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",AOID.ToString()} 
               
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindSampleListSubmittedToLabSearch(ReTestProperties MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure4";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@AOID",MyProp.AOID.ToString()} 
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@SourceC",MyProp.Country} 
                ,{"@AppliedBy",MyProp.AppliedBy}
                ,{"@InspOfcerName",MyProp.Inspector}                              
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
    //public DataSet RetestBinSampleDetails(string ConignmentID,string ItemCode)
    //{

    //    CommonFunction cmf = new CommonFunction();
    //    MyConnectionString objcon = new MyConnectionString();
    //    DataSet ds = new DataSet();
    //    email = new Email();
    //    try
    //    {
    //        string myconnection = objcon.Constring;
    //        int Querytype = 0; // for Query type i.e. parameter or SP
    //        string SPName = "ReTest_Procedure4";
    //        int qtype = 7;
    //        string[,] MySPValues = new string[,]
    //        {
    //            {"@Qtype",qtype.ToString()}
    //           ,{"@ConsignmentID",ConignmentID.ToString()}                              
    //           ,{"@ItemCode",ItemCode}                               
    //        };

    //        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //        return ds;
    //    }
    //    catch (Exception Ex)
    //    {
    //        email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
    //        email.SendSMSWCF("A transport level Error has occurred in FICS while executing the RETEST-WCF function RetestBinSampleDetails");
    //        return ds = null;
    //    }
    //    finally
    //    {
    //        cmf = null;
    //        objcon = null;
    //        ds.Dispose();
    //        ds = null;
    //    }

    //}


    public DataSet RetestBinSampleDetails(string ConignmentID, string ItemCode)
    {
        // Function to get the pending sample details 
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx.cs in Function named:BindPendingResults1().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ReTest_Procedure4";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
               // {"@Qtype",qtype.ToString()} 
               //,{"@LabID",LabID.ToString()}
               //,{"@SampleID",SampleID.ToString()}

                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}                              
               ,{"@ItemCode",ItemCode}   
              
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public int InsertPayment_Retest(ReTestProperties MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ReTest_Procedure1";
            int qtype = 5;// ReTestProcess, 5

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@Number",MyProp.PGNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@ServiceTaxAmt",MyProp.ServiceTaxAmt}
                , {"@Sample",MyProp.Sample}
                , {"@Payment",MyProp.Payment}
                , {"@UserType",MyProp.UserType}
                , {"@DDIssueDate",MyProp.DDIssuedate}
                , {"@DDIssueBank",MyProp.DDIssueBank}
                , {"@DDBranchName",MyProp.DDBranchName}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@HSCODE",MyProp.HSCode}
                , {"@ItemCode", MyProp.ItemCode}
                , {"@DocUpload", MyProp.DocsUpload}
                , {"@PaymentType", MyProp.PaymentType}//added by jitendra as on 02/04/2014
                , {"@PaymentDate",MyProp.CreatedOn}//Added by jitendra as on 25/04/2014


                //******Added by jitendra as on 18.06.2014***************//
                     
                ,{"@UserID",MyProp.UserID}
                ,{"@TxnNo",MyProp.TxnNo}
                ,{"@TxnResponseCode",MyProp.TxnResponseCode}
                ,{"@TxnStatus",MyProp.TxnStatus}
                ,{"@AdjustedAmount",MyProp.AdjustedAmount}
                ,{"@VerifyStatus",MyProp.VerifyStatus}

                //*******************************************************//

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception)
        {
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Added By Jitendra as on 21.07.2014************************
    /// </summary>
    public DataSet CheckPaymentTimeStatus(string ConsiID, string ItemCode, string RetestFlag)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsiID.ToString()}
               ,{"@ItemCode",ItemCode.ToString()}
               ,{"@RetestFlag",RetestFlag.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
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
}

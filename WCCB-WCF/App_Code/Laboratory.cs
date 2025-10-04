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

// NOTE: If you change the class name "Laboratory" here, you must also update the reference to "Laboratory" in Web.config.
public class Laboratory : ILaboratory
{
    MyConnectionString objcon;
    CommonFunction cmf;
    Email email;
    public void DoWork()
    {
    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindaApplicationsInLab(string LabID)
    {
        // Function to show all Sample(s) Received.
        // This function has been used on page: Labs/LabHome.aspx.cs in Function named: BindApplications().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 1;//LABORATORY ,1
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindaApplicationsInLab");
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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPackType()
    {
        // Function to Bind the packing type for dropdown list.
        // This function has been used on page: Labs/LabTestDetails.aspx.cs in Function named: BindPackType().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 2;//LABORATORY 2
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}                
              
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPackType");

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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string InsertSampleAck(MyProperties Property)
    {
        // Function to insert the sample acknowledgement.
        // This function has been used on page: Labs/LabTestDetails.aspx.cs in Function named: InsertSampleAck().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string rtn = "0";

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 3;// LABORATORY ,3
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@ConsigmentID",Property.ConsignmentID}
                ,{"@SampleCondition",Property.SampleCondition}
                ,{"@LabCodeNo",Property.LabCodeNo}
                ,{"@SampleReceiptDate",Property.SampleReceiptDate}
                ,{"@TypeofPacking",Property.TypeofPacking}
                ,{"@PackingCondition",Property.PackingCondition}
                ,{"@AnalysisStartDate",Property.AnalysisStartDate}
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

                     //Added by jitendra as on 29.10.2015
                ,{"@ManufacturerDetails",Property.ManufactureDetails}
                ,{"@itemCode",Property.ItemCode}
                //
                ,{"@MANF_MANTH_FLAG",Property.MANF_FLAG}//****************** Added by Nandan rai Date 29/10/2015 *******************************
                
                
            };
            //string OUT = "@Output";
            return (cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InsertSampleAck");
            return rtn;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults(string LabID)
    {
        // Function to show the all Bind BindPendingResults.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindApplication().
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 4;// LABORATORY, 4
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

            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResults");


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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults1(string LabID, string SampleID)
    {
        // Function to show details of the perticuller sample to update.
        // This function has been used on page: Labs/LResultUpdate.aspx.cs in Function named: bindApplication().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 5;// LABORATORY 5
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResults1");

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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindTestToPerform(string SampleID,string strCId,string strItemCode)
    {
        // Function to get TestToPerform to the dropdown.
        // This function has been used on page: Labs/LabTestDetails.aspx.cs in Function named: BindTests().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE2";
            int qtype = 1; // LABORATORY 6
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@SampleID",SampleID.ToString()}
               ,{"@ConsigmentID",strCId}
               ,{"@AppID",strItemCode}
              
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindTestToPerform");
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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>
    public string InsertFileName(MyProperties Property)
    {
        // Function to insert the attach file name in the database.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: Upload().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string rtn = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE2";
            int qtype = 2;// LABORATORY ,7
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@ReportID",Property.ReportID}
                
                
                
            };
            return (cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InsertFileName");
            return rtn;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string DelTestPara(string sampleid, string Paratested, string value, string result, string method)
    {
        // Function to delete test parameters.
        // This function has been used on page: Labs/Resultupdate.aspx.cs in Function named: Result().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string Delete = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE2";
            int qtype = 4;// LABORATORY 20
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",sampleid}
                ,{"@ParameterName",Paratested}
                ,{"@Value",value}
                ,{"@ResultValue",result}
                ,{"@Method",method}
              
            };
            Delete = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Delete;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function DelTestPara");
            return Delete;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string InsertResultFinal(MyProperties Property)
    {
        // Function to insert the test result.
        // This function has been used on page: Labs/Resultupdate.aspx.cs in Function named: Result().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string Insert = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE2";
            int qtype = 3; // LABORATORY 8
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",Property.SampleID}
                ,{"@AnalysisStartDate",Property.AnalysisStartDate}
                ,{"@AnalysisEndDate",Property.AnalysisEndDate}
                ,{"@TestResult",Property.TestResult}
                ,{"@Remarks",Property.Remarks_If_Failed}
                ,{"@ResultDecDate",Property.ResultDeclarationdate}
                //,{"@xmlDocPFA",Property.XMLPFAVALUE}
            };
            Insert = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Insert;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InsertResultFinal");
            return Insert;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string InserParameter(string sampleid, string parametername, string value, string result, string method, string remarks)
    {
        // Function to insert parameters in database.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: AddParameters().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string Insert = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE2";
            int qtype = 5; // LABORATORY 19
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
            Insert = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Insert;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InserParameter");
            return Insert;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }


    }


    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet GetTestedPara(string SampleID)
    {
        // Function to get the tested parameters.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindPFADetailsGrid().


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE3";
            int qtype = 1;// LABORATORY 21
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function GetTestedPara");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindAllTested(string LabID)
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
            int qtype = 2;// LABORATORY 10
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindAllTested");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindSampleForPayment(string LabID)
    {
        // Function to get the BindSampleForPayment.
        // This function has been used on page: Labs/AllTested.aspx.cs in Function named: BindSampleForPayment().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE3";
            int qtype = 3;// LABORATORY  ,11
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindSampleForPayment");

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

    //public int ForwardSampletoLab(string[] SamID,string LabID)
    //{
    //    CommonFunction cmf = new CommonFunction();
    //    MyConnectionString objcon = new MyConnectionString();
    //    string myconnection = objcon.Constring;
    //    int Querytype = 0; // for Query type i.e. parameter or SP
    //    string SPName = "Auth_Officer";
    //    int qtype = 25;
    //    int j = 0;
    //    for (int i = 0; i < SamID.Length; i++)
    //    {
    //        string[,] MySPValues = new string[,]
    //        {
    //            {"@Qtype", qtype.ToString()}
    //           ,{"@SampleID", SamID[i]} 
    //           ,{"@LabID", LabID} 

    //        };
    //        j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
    //    }
    //    return j;
    //}
    //============================================================================
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public string NewPaymentApplication(string[] SamID, string[] ConID, string LabID, string AO_Name, double TotalPayment)
    {
        // Function to get the btn_PaymentReq_Click.
        // This function has been used on page: Labs/PaymentRequest.aspx.cs in Function named: tn_PaymentReq_Click().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string AppID = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE3";
            int qtype = 4;// LABORATORY ,12
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@NoofSample",SamID.Length.ToString()}
                ,{"@AOName",AO_Name}
                ,{"@LabID",LabID}   
                ,{"@TotalPayment",TotalPayment.ToString()}
            };
            AppID = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            qtype = 5;//13
            for (int i = 0; i < SamID.Length; i++)
            {
                MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@AppID",AppID}
                ,{"@SampleID",SamID[i]} 
                ,{"@ConsigmentID",ConID[i]}
            };

                cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            }

            return AppID;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindSampleForPayment");
            return AppID;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindSampleSentForPayement(string LabID)
    {
        // Function to get the SampleSentForPayement.
        // This function has been used on page: Labs/LabHomeAll.aspx.cs in Function named: BindSampleSentForPayment().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE4";
            int qtype = 1; // LABORATORY ,14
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindSampleSentForPayement");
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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindApplicationdetails(string LabID, string AppID)
    {
        // Function to get all details for the application details.
        // This function has been used on page: Labs/ViewPayApplication.aspx.cs in Function named:BindApplicationDetails().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE4";
            int qtype = 2;// LABORATORY, 16
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@AppID",AppID.ToString()}
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindApplicationdetails");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindSampleNotFit(string LabID)
    {
        // Function to get all samples not fit for analysys.
        // This function has been used on page: Labs/ListNotFit.aspx.cs in Function named:BindSampleForSumissionToLab().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE4";
            int qtype = 3;// LABORATORY , 17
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindSampleNotFit");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindSampleNotFitDetails(string LabID, string SampleReceiptDate, string SampleID)
    {
        // Function to used to get all samples details which not fit for analysys
        // This function has been used on page: Labs/viewNotFit.aspx.cs in Function named:BindSampleDetails().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE4";
            int qtype = 4; // LABORATORY ,18
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}    
               ,{"@SampleReceiptDate",SampleReceiptDate.ToString()}    
               ,{"@SampleID",SampleID.ToString()}    
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindSampleNotFitDetails");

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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindDocs(string SampleID)
    {
        // Function to get the Document which is attach to the perculler sample.
        // This function has been used on page: Labs/ListNotFit.aspx.cs in Function named:BindDocs().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();

        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE4";
            int qtype = 5; // LABORATORY, 25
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindDocs");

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
    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet AddParameterAdvance(string SampleID)
    {
        // Function To Get the Most Frequent Tested Parameter(s) List For Product Bases.
        // This function has been used on page: Labs/Retest_ResultUpdate.aspx, ResultUpdate.aspx in Function named:BindDocs().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();

        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 1; // New Functionality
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the Lab-WCF function AddParameterAdvance");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet GetProfileDetails(string LabID)
    {
        // Function To Get the personal details for Lab.
        // This function has been used on page: Labs/UpdateProfile.aspx, ResultUpdate.aspx in Function named:BindDocs().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 2; // New Functionality
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the Lab-WCF function GetProfileDetails");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public int UpdateProfile(MyProperties MyInputData)
    {
        // Function to insert parameters in database.
        // This function has been used on page: Labs/UpdateProfil.aspx.cs in Function named: AddParameters().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int i;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 3; // LABORATORY 19
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Address",MyInputData.Address.ToString ()}
                ,{"@Email",MyInputData.Email.ToString ()}
                ,{"@Phone",MyInputData.Phone.ToString ()}
                ,{"@Mobile",MyInputData.Mobile.ToString ()}
                ,{"@FaxNumber ",MyInputData.FaxNumber.ToString ()}
                ,{"@LabID ",MyInputData.LabID.ToString ()}            
               
            };
            //i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function UpdateProfile");
            return i = 0;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }


    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>


    public DataSet BindDeshBoard(string LabID)
    {
        // Function To Get the personal details for Lab.
        // This function has been used on page: Labs/UpdateProfile.aspx, ResultUpdate.aspx in Function named:BindDocs().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE5";
            int qtype = 4; // New Functionality
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the Lab-WCF function GetProfileDetails");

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

    public int Insert_SignedPDF(string FileName, string SampleID, string LabID)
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
            int qtype = 5; // LABORATORY 19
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
            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function Insert_SignedPDF");
            return i = 0;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public int Delele_SignedPDF(string SampleID, string LabID)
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
            int qtype = 6; // LABORATORY 19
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
            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function Delele_SignedPDF");
            return i = 0;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }
    // public DataSet BindaApplicationsInLab(string LabID)
    //{
    //    // Function to show all Sample(s) Received.
    //    // This function has been used on page: Labs/LabHome.aspx.cs in Function named: BindApplications().

    //    cmf = new CommonFunction();
    //    objcon = new MyConnectionString();
    //    email = new Email();
    //    DataSet ds = new DataSet();
    //    try
    //    {
    //        string myconnection = objcon.Constring;
    //        int Querytype = 0; // for Query type i.e. parameter or SP
    //        string SPName = "LAB_PROCEDURE1";
    //        int qtype = 1;//LABORATORY ,1
    //        string[,] MySPValues = new string[,]
    //        {
    //            {"@Qtype",qtype.ToString()} 
    //           ,{"@LabID",LabID.ToString()}


    //        };

    //        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //        return ds;
    //    }
    //    catch (Exception Ex)
    //    {
    //        //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
    //        //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindaApplicationsInLab");
    //        return ds;
    //    }
    //    finally
    //    {
    //        cmf = null;
    //        objcon = null;
    //        email = null;
    //        ds.Dispose();
    //        ds = null;
    //    }
    //}
    //search
    public DataSet BindaApplicationsInLabsearch(MyProperties MyProp)
    {
        // Function to show all Sample(s) Received.
        // This function has been used on page: Labs/LabHome.aspx.cs in Function named: BindApplications().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 6;//LABORATORY ,1
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",MyProp.LabID.ToString ()}
               ,{"@HSCode",MyProp.HSCode.ToString()}
               ,{"@DispatchFrmDate",MyProp.DispatchFrmDate.ToString()}
               ,{"@DispatchToDate",MyProp.DispachToDate.ToString ()}
               ,{"@SampleID",MyProp.SampleID.ToString()}
               
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindaApplicationsInLab");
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

    //
    public DataSet BindAllTestedSearch(MyProperties MyProp)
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
            int qtype = 6;// LABORATORY 10
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",MyProp.LabID.ToString()} 
               ,{"@SampleID",MyProp.SampleID.ToString()} 
               ,{"@ResultDeclaredfrmDate",MyProp.ResultDeclaredfrmDate.ToString()} 
               ,{"@ResultDeclaredToDate",MyProp.ResultDeclaredToDate.ToString()} 
               ,{"@Result",MyProp.Result.ToString()} 
                ,{"@LabCodeNo", MyProp.LabCodeNo} 
               ,{"@PortId",MyProp.PortId} 
              
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindAllTestedSearch");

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

    public DataSet BindPendingResultsSearch(MyProperties MyProp)
    {
        // Function to show the all Bind BindPendingResults.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindApplication().
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE1";
            int qtype = 7;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",MyProp.LabID}
               ,{"@SampleID",MyProp.SampleID}
               ,{"@HSCode",MyProp.HSCode}
               ,{"@SampleRecieptFrmDate",MyProp.SampleReceiptFromDate}
               ,{"@SampleRecieptToDate",MyProp.SampleReceiptToDate}             
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// 
    /// </summary>
    /// <param name="LabID"></param>
    /// <returns>Dataset</returns>
    public DataSet BindAllTestedForUploadFile(string LabID)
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
            int qtype = 7;// LABORATORY 10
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindAllTested");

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
    /// <summary>
    /// Purpose :  Functions used to get the Samples sent for Clarification  by AO
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// Modification History : Comments Added By Saroj on March 2013
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>dataset</returns>
    public DataSet GetLabClarificationDtls(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE6";
            //int qtype = 1;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@LabID",myProp.LabID}                  
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// Purpose :  Functions used to get the Chemical Details for Clarification
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// Modification History : Comments Added By Saroj on March 2013
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>dataset</returns>
    public DataSet GetChemDtlsforClarify(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE6";
            //int qtype = 1;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@LabID",myProp.LabID},
                {"@SampleId",myProp.SampleID} 
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// Purpose :  Functions used to get the Biological Details for Clarification
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// Modification History : Comments Added By Saroj on March 2013
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>dataset</returns>
    public DataSet GetBioDtlsforClarify(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE6";
            //int qtype = 1;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@LabID",myProp.LabID},
                {"@SampleId",myProp.SampleID} 
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// Purpose :  Functions used to Update the Analysis result by LAB
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// </summary>
    /// <param name="ResultValue"></param>
    /// <param name="Remark"></param>
    /// <param name="myProp"></param>
    /// <returns>INT</returns>
    public int UpdateTestDetails(string[] ResultValue, string[] Remark, string[] unqId, MyProperties myProp)
    {
        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE6";
            int qtype = 4;
            for (int i = 0; i < ResultValue.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} ,                                         
                 {"@ResultValue",ResultValue[i]}, 
                 {"@Remarks", Remark[i]},                 
                 {"@TestResult",myProp.TestResult},
                 {"@UnId",unqId[i]}               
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
    /// <summary>
    /// Purpose :  Function used to Get the Analysis Report of Particular Sample Id 
    /// Created by : FICS Development Team
    /// Created on : March 2013
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetAnalysisRpt(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE6";
            //int qtype = 1;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},                 
                {"@SampleId",myProp.SampleID}               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// Purpose :  Function used to Insert the New labTest Report 
    /// Created by : FICS Development Team
    /// Created on : March 2013 
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>DATASET</returns>
    public DataSet InsertlabRpt(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        //int rtnVal = 0;
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE7";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()}, 
                {"@SampleId",myProp.SampleID},
                {"@RpdId",myProp.ReportID}
            
            };
            //rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;

    }
    /// <summary>
    /// Purpose :  Function used to Get the Clarified Samples by Lab
    /// Created by : FICS Development Team
    /// Created on : March 2013 
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetLabClarifiedDtls(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE7";
            //int qtype = 1;//New Search
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},                 
                {"@LabID",myProp.LabID}               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResultsSearch");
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
    /// Purpose :  Function used to Get the Clarified Samples by Lab
    /// Created by : FICS Development Team
    /// Created on : March 2013 
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>INT</returns>
    public int UpdtClarificationDtls(MyProperties myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE7";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@SampleId",myProp.SampleID},
                {"@RmkByLab",myProp.ClarifyRmk}
               
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");

        }
        catch (Exception Ex)
        {


        }

        finally
        {

            cmf = null;
            objcon = null;

        }
        return rtnVal;

    }

    // Old Lab Process

    public string InserParameter_Old(string sampleid, string parametername, string value, string result, string method, string remarks)
    {
        // Function to insert parameters in database.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: AddParameters().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string Insert = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 2; // LABORATORY 19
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
            Insert = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Insert;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InserParameter");
            return Insert;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public string DelTestPara_Old(string sampleid, string Paratested, string value, string result, string method)
    {
        // Function to delete test parameters.
        // This function has been used on page: Labs/Resultupdate.aspx.cs in Function named: Result().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string Delete = "0";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 3;// LABORATORY 20
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SampleID",sampleid}
                ,{"@ParameterName",Paratested}
                ,{"@Value",value}
                ,{"@ResultValue",result}
                ,{"@Method",method}
              
            };
            Delete = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Delete;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function DelTestPara");
            return Delete;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }
    }

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet GetTestedPara_Old(string SampleID)
    {
        // Function to get the tested parameters.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindPFADetailsGrid().


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 4;// LABORATORY 21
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function GetTestedPara");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults1_Retest(string LabID, string SampleID)
    {
        // Function to show details of the perticuller sample to update.
        // This function has been used on page: Labs/LResultUpdate.aspx.cs in Function named: bindApplication().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";//"LAB_PROCEDURE1";
            int qtype = 7;//5;// LABORATORY 5
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResults1");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2011
    /// Modification History : Comments Added By Bhanu on July 2012.
    /// </summary>

    public DataSet BindPendingResults1_SentClarification(string LabID, string SampleID)
    {
        // Function to show details of the perticuller sample to update.
        // This function has been used on page: Labs/LResultUpdate.aspx.cs in Function named: bindApplication().

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 9;// LABORATORY 5
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@LabID",LabID.ToString()}
               ,{"@SampleID",SampleID.ToString()}
              
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindPendingResults1");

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

    public DataSet GetGeneratedAnalysisRpt(string LabID)
    {
        /// <summary>
        /// Purpose : To Get the Generated Analysis Report 
        /// Created by : FICS Development Team
        /// Created on : June 2013
        /// Modification History : Comments Added By Saroj on June 2013.
        /// </summary>
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "LAB_PROCEDURE7";
            int qtype = 5;// LABORATORY 10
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function BindAllTested");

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

    public int UpdateParmeterResult(MyProperties myProp)
    {
        /// <summary>
        /// Purpose : To Update the Parameter List 
        /// Created by : FICS Development Team
        /// Created on : June, 2013
        /// Modification History : Comments Added By Saroj on June 2013.
        /// </summary>
        /// 
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";           
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",myProp.QType}
                ,{"@SampleID",myProp.SampleID}
                ,{"@ParameterName",myProp.ParameterName}
                ,{"@FssValue",myProp.FssValue}
                ,{"@ResultValue",myProp.ResultValue}
                ,{"@Method",myProp.Method}
                ,{"@PRemarks",myProp.ParamRemark}
                ,{"@uniqId",myProp.UniqueId}
               
            };
            //rtnVal = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@OutVal");

        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function InserParameter");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return rtnVal;
    }

    public DataSet GetReTestedPara_Old(MyProperties myProp)
    {
        // Function to get the tested parameters.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindPFADetailsGrid().


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";         
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType} 
               ,{"@SampleID",myProp.SampleID}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function GetTestedPara");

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

    /// <summary>
    /// Purpose : WCF Layer Functions for Laboratory module, Details are in function comments lines. 
    /// Created by : FICS Development Team
    /// Created on : July, 2014
    /// Modification History : Comments Added By Jitendra on July 2014.
    /// </summary>

    public DataSet GetRetestTestedPara_Old(string SampleID)
    {
        // Function to get the tested parameters.
        // This function has been used on page: Labs/ResultUpdate.aspx.cs in Function named: BindPFADetailsGrid().


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 12;// LABORATORY 21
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
            //email.Mail("fics@fssai.gov.in", "Error Occourred in LAB-WCF Layer.", Ex.ToString());
            //email.SendSMS("", "A transport level Error has occurred in FICS while executing the LAB-WCF function GetTestedPara");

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

    // ********************************** created by nandan rai (28/10/2015)****************************************
    public DataSet BindPandingAcknowledagement(string Labid)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "LAB_PROCEDURE2";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} ,
                {"@LabID",Labid.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    //*********************************** End Nandan rai ****************************************************
}

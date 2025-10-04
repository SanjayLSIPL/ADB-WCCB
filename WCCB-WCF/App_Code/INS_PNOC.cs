using DALClassLibraryLogicsoft;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "INS_PNOC" in code, svc and config file together.
public class INS_PNOC : IINS_PNOC
{
    MyConnectionString objcon;
    CommonFunction cmf;
    Email email;
    public DataSet BindSampleListForPrintPNOC(CompositeDataTypesPNOC myProp)
    {


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PNOC";
            int qtype = 1;// 9, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",myProp.InspOfficerID} 
               ,{"@ConsignmentID",myProp.ConsignmentID}
               ,{"@AOID",myProp.AOID} 
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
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
    public DataSet BindSampleListForPrintPNOCSearch(CompositeDataTypesPNOC myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PNOC";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",myProp.InspOfficerID} 
               ,{"@ConsignmentID",myProp.ConsignmentID} 
               ,{"@AppliedBy",myProp.AppliedBy} 
 		,{"@SampleID",myProp.SampleID}
                ,{"@BOE",myProp.BillofEntry}
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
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
    public int IssuePNOC(string ConsID, string HSCode, string BillofEntry, string NOCBy, string ItemCode)
    {
        // Function to Proccess Application for P-NOC. 
        // This function has been used on page: FSSAI_INS/PrintPNOC.aspx in subfunction named: ProcessPNOC().

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "INSP_Officer_PNOC";
        int qtype = 3;//Auth_Officer,37
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@HSCODE", HSCode} 
               ,{"@BillofEntry", BillofEntry} 
               ,{"@InspOfficerID",NOCBy}
               ,{"@ItemCode",ItemCode}
               
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
        return i;
    }
    public DataSet BindPNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PNOC";
            int qtype = 4;//40,Auth_Officer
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
    public DataSet BindGeneratedPNOCSearch(CompositeDataTypesPNOC myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PNOC";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",myProp.AOID} 
               ,{"@ConsignmentID",myProp.ConsignmentID} 
               ,{"@AppliedBy",myProp.AppliedBy} 
 		       ,{"@SampleID",myProp.SampleID}
                ,{"@BOE",myProp.BillofEntry}
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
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
    public DataSet CheckPNOCStatus(CompositeDataTypesPNOC myProp)
    {


        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PNOC";
            int qtype = 6;// 9, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",myProp.InspOfficerID} 
               ,{"@ConsignmentID",myProp.ConsignmentID}
               
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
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
}

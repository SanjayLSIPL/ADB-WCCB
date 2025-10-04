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
using System.Data.SqlClient;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "ShortPayment" in code, svc and config file together.
public class ShortPayment : IShortPayment
{
    Email email = new Email();
    MyConnectionString objcon;
    CommonFunction cmf;
	public void DoWork()
	{
	}
    public DataSet BindApplicationForPayment(string CHA_LicenceNo, string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            int qtype=0;
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Proc_Short_Payment";
            if(SearchValue=="CHA")
                qtype = 1;
            else if(SearchValue=="IMP")
                qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                , {"@ConsignmentID",SearchValue.ToString()}
                //, {"@PortID",SearchValue.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationForPayment");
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

    public DataSet BindPGDetailsForShortPayment(string Location)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Proc_Short_Payment";
            int qtype = 2;//FSSAI_CHA, 25
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                
                , {"@Location",Location}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationForPayment");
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

    public int Insert_TranLog_SP(CompositeDataTypes_SP MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Proc_Short_Payment";
            int qtype = 3;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@TransactionID",MyProp.MerchantTxnId}
                , {"@Location",MyProp.Location}
                , {"@ChaLicencse",MyProp.CHA_LicenceNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@XMLData",MyProp.xmlData}
                //, {"@ItemCode",MyProp.ItemCode}
                //, {"@RetestFlag",MyProp.ReTestFlag}
             
            };

            //cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Insert_PaymentViaDD_details");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    public int InsertPayment_SP(CompositeDataTypes_SP MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Proc_Short_Payment";
            int qtype = 4;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@PGNumber",MyProp.PGNo}
                , {"@NetAmount",MyProp.NetAmount}
                //, {"@ServiceTaxAmt",MyProp.ServiceTaxAmt}
                //, {"@Sample",MyProp.Sample}
                , {"@Payment",MyProp.Payment}
                , {"@UserType",MyProp.UserType}
                //, {"@DDIssueDate",MyProp.DDIssuedate}
                //, {"@DDIssueBank",MyProp.DDIssueBank}
                //, {"@DDBranchName",MyProp.DDBranchName}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                //, {"@PMNTType",MyProp.PType}
                //, {"@PGNoM",MyProp.PGNoM}
                //, {"@DDName",MyProp.DDName}
                //, {"@PaymentDate",MyProp.CreatedOn}//Added by jitendra as on 25/04/2014

                //******Added by jitendra as on 18.06.2014***************//
                     
                //,{"@UserID",MyProp.UserID}
                ,{"@TxnNo",MyProp.TxnNo}
                ,{"@TxnResponseCode",MyProp.TxnResponseCode}
                ,{"@TxnStatus",MyProp.TxnStatus}
                ,{"@AdjustedAmount",MyProp.AdjustedAmount}
                //,{"@VerifyStatus",MyProp.VerifyStatus}

                //*******************************************************//



            };

            //cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Insert_PaymentViaDD_details");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public DataSet VerifyShortPayment(string Location, string LicenceNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            int qtype = 0;
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Proc_Short_Payment";
            qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",LicenceNo}
                , {"@Location",Location}
                //, {"@PortID",SearchValue.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationForPayment");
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

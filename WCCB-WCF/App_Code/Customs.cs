using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using DALClassLibraryLogicsoft;
using System.Data;

// NOTE: If you change the class name "Customs" here, you must also update the reference to "Customs" in Web.config.
public class Customs : ICustoms
{
    CommonFunction cmf = new CommonFunction();
    MyConnectionString objcon = new MyConnectionString();
	public void DoWork()
	{
	}
    public DataSet GetNOCList(string Portid, string BOE, string BOEDT)
    {
        /// <summary>
        /// Purpose : To fetch the list of NOC/NC for a partucular potr
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : NocStatus.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
               ,{"@BOE",BOE.ToString()}
               ,{"@BOEDT",BOEDT.ToString()}              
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
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetNOC1List(string Portid, string BOE)
    {
        /// <summary>
        /// Purpose : To fetch the list of NOC for a partucular potr
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : NocStatus.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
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
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetNOC2List(string Portid, string BOE)
    {
        /// <summary>
        /// Purpose : To fetch the list of NCC for a partucular potr
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : NocStatus.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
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
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetRECENTList(string Portid)
    {
        /// <summary>
        /// Purpose : To fetch the list of RECENT NOC/NCC for a partucular port
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : NocStatus.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
              
                           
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
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetNOCPList(string Portid, string BOE)
    {
        /// <summary>
        /// Purpose : To fetch the list of pending application for a partucular potr
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : NocStatus.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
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
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet GetNOCByBOE(string Portid, string BOE, string PNOCNo)
    {
        /// <summary>
        /// Purpose : To fetch the list of NOC for a partucular potr
        /// Created by : Mukesh Kumar
        /// Created on : Oct 26, 2012
        /// 
        /// Change History : --
        /// In Use : YES
        /// Page : Search.aspx
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid.ToString()} 
               ,{"@BOE",BOE.ToString()}
               // Added By Nandan Rai date(14/04/2016) 
               ,{"@PNOCNo",PNOCNo.ToString()}
                           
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
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// Created By Vaseem Ahmad On 03-12-2013 for search by NOC BO.
    /// </summary>
    /// <param name="strPortId"></param>
    /// <param name="strNocNo"></param>
    /// <returns></returns>
    public DataSet GetNOCByNOCNO(string strPortId, string strNocNo)
    {
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",strPortId} 
               ,{"@NocNo",strNocNo}
                           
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
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// By Vaseem on 05-12-2013
    /// </summary>
    /// <param name="strPortId"></param>
    /// <returns></returns>
    public DataSet GetAllAppByPortId(string strPortId)
    {
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",strPortId}                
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
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet CheckApplicationStatus(string Cid, string HSCode, string ItemCode)
    {
        /// <summary>
        /// Purpose : To check the status of application as Not In Scope.
        /// Created by : Deepak Tyagi
        /// Created on : March 15, 2017
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0;  //for Query type i.e. parameter or SP
            string SPName = "CUSTOMS";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Cid",Cid.ToString()}
               ,{"@HSCode",HSCode.ToString()}
               ,{"@ItemCode",ItemCode.ToString()}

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
}

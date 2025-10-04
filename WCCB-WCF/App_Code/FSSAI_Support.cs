using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using DALClassLibraryLogicsoft;
using System.Data;
using System.Data.SqlClient;


// NOTE: If you change the class name "FSSAI_Support" here, you must also update the reference to "FSSAI_Support" in Web.config.
public class FSSAI_Support : IFSSAI_Support
{
    Email email = new Email();// Added by jitendra  as on 18-Feb-2014
    MyConnectionString objcon;
    CommonFunction cmf;


    /// <summary>
    /// Function Name : Search CHA 
    /// Parameters : Multiple
    /// Purpose : This function is use to SERACH CHA list.
    /// Page Name : ..support\support.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>

    public DataSet Search_CHA_List(string Licenceno)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
                ,{"@Licenceno",Licenceno.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }

    ///<summary>
    /// Function Name : Search IMPORTER 
    /// Parameters : Multiple
    /// Purpose : This function is use to Search Importer list.
    /// Page Name : ..support\support.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 26/02/2013 : Comments Added By Tej
    ///</Summary>

    public DataSet Search_IMPORTER_List(string IECODE)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
                ,{"@IECODE",IECODE.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            
        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }

    /// <summary>
    /// Function Name : Bind_CHA_Single
    /// Parameters : Multiple
    /// Purpose : This function is use to Bind single Cha.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>

    public DataSet Bind_CHA_Single(string Licenceno)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
                ,{"@Licenceno",Licenceno.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");

        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }


    /// <summary>
    /// Function Name : Bind_Port_Active
    /// Parameters : Multiple
    /// Purpose : This function is use to Bind Actice port.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>

    public DataSet Bind_Port_Active()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
               
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");

        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }


    /// <summary>
    /// Function Name : Insert_Cha_Port
    /// Parameters : Multiple
    /// Purpose : This function is use to Add new port for cha.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>
    public string Insert_Cha_Port(string Licenceno,string Portid)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 5;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Licenceno",Licenceno.Trim()}
                ,{"@PortID",Portid.Trim()}
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// Function Name : Delete_Cha_Port
    /// Parameters : Multiple
    /// Purpose : This function is use to Delete port for cha.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>
    public string Delete_Cha_Port(string Licenceno, string Portid)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 6;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Licenceno",Licenceno.Trim()}
                ,{"@PortID",Portid.Trim()}
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_Cha_Master_Contact
    /// Parameters : Multiple
    /// Purpose : This function is use to update cha contact details.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>
    public string Update_Cha_Master_Contact(string Licenceno, string email,string phone,string phonestd,string fax,string faxstd,string mobile)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 7;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Licenceno",Licenceno.Trim()}
                ,{"@Email",email.Trim()}
                ,{"@Phone",phone.Trim()}
                ,{"@PhoneStd",phonestd.Trim()}
                ,{"@Fax",fax.Trim()}
                ,{"@FaxStd",faxstd.Trim()}
                ,{"@Mobile",mobile.Trim()}
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// Function Name : Update_Cha_Master_Contact
    /// Parameters : Multiple
    /// Purpose : This function is use to update cha contact details.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>
    public string Update_Cha_password(string Licenceno, string Password, string PasswordOld)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 8;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Licenceno",Licenceno.Trim()}
                ,{"@Password",Password.Trim()}
                ,{"@OldPassword",PasswordOld.Trim()}
                
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Bind_CHA_Single
    /// Parameters : Multiple
    /// Purpose : This function is use to Bind single Cha.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Tej
    /// </summary>

    public DataSet Bind_Importer_Single(string IECODE)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support_1";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
                ,{"@IECODE",IECODE.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");

        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }

    /// <summary>
    /// Function Name : Update_Importer_Contact
    /// Parameters : Multiple
    /// Purpose : This function is use to update Importer contact details.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 28/02/2013 : Comments Added By Tej
    /// </summary>
    public string Update_Importer_Contact(string Iecode, string email, string phone, string phonestd,string mobile)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support_1";
            int qtype = 2;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@IECODE",Iecode.Trim()}
                ,{"@Email",email.Trim()}
                ,{"@Phone",phone.Trim()}
                ,{"@PhoneStd",phonestd.Trim()}               
                ,{"@Mobile",mobile.Trim()}
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    public DataSet Search(string ConsignmentID, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
      
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support_1";
            int QType = 3;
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
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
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

    /// <summary>
    /// Function Name : Bind_Importer_Security
    /// Parameters : Multiple
    /// Purpose : This function is use to show security section details.

    /// Procedure Name : FSSAI_Support_1
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 06/02/2013 : Comments Added By jitendra
    /// </summary>

    public DataSet Bind_Importer_Security(string IECODE)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support_1";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}  
                ,{"@IECODE",IECODE.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");

        }
        finally
        {
            cmf = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
        return ds;
    }

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team,
    /// Created on : Feb 2014
    /// 
    /// Change History : Comments added by JITENDRA on Aug,2014.
    /// </summary>


    public int UpdateBasicConsigmentDetail(string ConsID, string IGMNo, string ConDetails, string BOENo, string BOED, string IECODE, string CFSLocation, string ContainerNo, string Country,string USERID ,string EditDetails)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Support";
        int qtype = 11;//Auth_Officer,37
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID.ToString()}
               , {"@IGMNo",IGMNo.ToString()}
              , {"@CONSDetail",ConDetails.ToString()}
              , {"@BOE",BOENo.ToString()}
              , {"@BOEDATE",BOED.ToString()}
              , {"@IECODE",IECODE}
              , {"@CFSLoc",CFSLocation} 
              , {"@Container",ContainerNo} 
              , {"@CountryCode",Country} 
               , {"@USERID",USERID} 
              , {"@EditDetails",EditDetails} 
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }

    /// <summary>
    /// By : JITENDRA AS  On 10-02-2014
    /// </summary>
    /// <param name="strBOE"></param>
    /// <returns></returns>
    public int Update_PartialProductDetails(FSSAISupportProperty myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int updated = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_21";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ItemDesc",myProp.ItemDesc}    
                , {"@Quantity",myProp.Qty}    
                , {"@CFSLoc",myProp.CFSLocation}    
                , {"@InvoiceValue",myProp.InvoiceValue}    
                , {"@ItemCode",myProp.ItemCode}    
                ,{"@ConsignmentID",myProp.ConsignmentID}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            updated = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return updated;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_ProductDetails");
            return updated;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    /// <summary>
    /// By : Vaseem Ahamad On 12-12-2013
    /// </summary>
    /// <param name="strBOE"></param>
    /// <returns></returns>
    public bool CheckDuplicateBOEByConsID(string strBOE, string ConsigmentID, string IGMNo, string PortID, string BOEDt)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "FSSAI_Support";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","15"},
                {"@BillOfEntry",strBOE},
                {"@ConsignmentID",ConsigmentID},
                {"@IGMNO",IGMNo},
                {"@PortofEntry",PortID},
                {"@BOEDt",BOEDt}
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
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
    /// <summary>
    /// By : Vjitendra as on 02.09.2014
    /// </summary>
    /// <param name="strBOE"></param>
    /// <returns></returns>
    public DataSet GetCFSByConsID(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of products with a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2014
        /// 
        /// Change History : Jitendra : comments and try catch added
        /// In Use : YES
        /// Page : UserControl EditCFSLocations List
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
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
    /// Function Name : Update_CFSLocation
    /// Parameters : Multiple
    /// Purpose : This function is use to update  CFS details.
    /// Page Name : ..support\support_cha.aspx
    /// Procedure Name : AO_PROCEDURE_3
    /// Created by : FICS Development Team
    /// Created on : SEP 2014
    /// Change History : ----
    /// 02/09/2014 : Comments Added By Jitendra
    /// </summary>
    public string Update_CFSLocation(string ConsID, string ExTCFS, string CFS,string USERID,string EditDetails)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 10;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConsID.Trim()}
                ,{"@ExtCfsLoc",ExTCFS.Trim()}
                ,{"@CFSLoc",CFS.Trim()}
                ,{"@USERID",USERID}
                ,{"@EditDetails",EditDetails}
            
            };

            Category = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return Category;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Category;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    public DataSet GetProducts(string ConsignmentID)
    {
        /// <summary>
        /// Purpose : To fetch the list of products with a consignment.
        /// Created by : FICS Development Team
        /// Created on : Sep 2014
        /// 
        /// Change History : jitendra : comments and try catch added
        /// In Use : YES
        /// Page : UserControl Products List
        /// 03/09/2014 : Comments Added By Jitendra
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 9;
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

    public DataSet BindDetailsforProduct(FSSAISupportProperty myProp)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 13;
            string SPName = "FSSAI_Support";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@ItemCode",myProp.ItemCode},
                {"@HSCode",myProp.HSCode},
                {"@BOE",myProp.BOENo},
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : CheckDuplicateDraftNo()");

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }

    public int Update_ProductDetails(FSSAISupportProperty myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int updated = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype =14;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ItemDesc",myProp.ItemDesc}    
                , {"@Container",myProp.ContainerNo}    
                , {"@ConsignmentID",myProp.ConsignmentID}    
                , {"@ItemCode",myProp.ItemCode}  
                , {"@BOE",myProp.BOENo}
                , {"@CountryOPM",myProp.COPM}
                , {"@HSCode",myProp.HSCode}
                , {"@EXTContainer",myProp.EXTContainerNo}
                , {"@SplitConNo",myProp.SplitConNo}
                , {"@USERID",myProp.UserID}
                , {"@EditDetails",myProp.EditDetails}
                
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            updated = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return updated;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_ProductDetails");
            return updated;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    public DataSet BindAppDetailsForCHAConsignment(string ConignmentID)
    {
         cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "FSSAI_Support";
            int qtype = 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}                              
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
    /// <summary>
    /// Function Name : BindSourceCountry
    /// Parameters : Multiple - Property
    /// Purpose : This function used to get Exporting Country.

    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : SEP 2014
    /// Change History : ----
    /// 04/09/2014 : Comments Added By JITENDRA
    /// </summary>

    public DataSet BindSourceCountry()
    {
        //function to get country list : MK
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Support";
            int qtype = 17;//FSSAI_CHA, 9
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


    // **********************************  Add by nandan Rai date 04/11/2015//************************************
    public DataSet Re_Assign(string ConignmentID,string cfslocation)
    {
        // USER CONTROL CONSIGNMENT BASIC DETAILS
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_3";
        int qtype = 17;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}
               ,{"@CfsLocation",cfslocation.ToString()}               
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindDuplicateBoe(string Cons)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_3";
        int Qtype = 18;
        string[,] Myvalues = new string[,]{
            {"@Qtype",Qtype.ToString()},
            {"@ConsignmentID",Cons.ToString()}

        };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, Myvalues);
        return ds;

    }
    public int InsertDuplicateBOE(string CONS, string BOENO, string BOEDATE, string IGMNO, string PORTID, string DuplicateBOE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "AO_PROCEDURE_3";
        int Qtype = 19;
        string[,] Myvalues = new string[,]{
             {"@Qtype",Qtype.ToString()},
             {"@ConsignmentID",CONS}
            ,{"@BOE",BOENO}
            ,{"@IGMNo",IGMNO}
            ,{"@portID",PORTID}
            ,{"@BOEDATE",BOEDATE}
            ,{"@DuplicateBOE",DuplicateBOE}
        };
        DataSet ds = new DataSet();
        Querytype = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, Myvalues));
        return Querytype;
    }
    // ****************************************  End nandan Rai ********************************************
}

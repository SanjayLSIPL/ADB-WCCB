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

// NOTE: If you change the class name "CHA" here, you must also update the reference to "CHA" in Web.config.
public class CHA : ICHA
{
    Email email = new Email();
    MyConnectionString objcon;
    CommonFunction cmf;
    public void DoWork()
    {

    }

    /// <summary>
    /// Function Name : CreateNewUser
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the CHA details in to Database.
    /// Page Name : ..CHA\Registration.aspx
    /// Procedure Name : CHA_Procedure_01
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Mukesh
    /// </summary>


    public CompositeDataTypes CreateNewUser(CompositeDataTypes MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";//"FSSAI_CHA";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",MyInputData.CHA_LicenceNo.ToString()}
                ,{"@DateofIssue",MyInputData.DateofIssue.ToString()}
                ,{"@ValidUpto ",MyInputData.ValidUpto.ToString()}
                ,{"@IssueLocation ",MyInputData.IssueLocation.ToString()}
                ,{"@CHAName ",MyInputData.CHAName.ToString()}
                ,{"@ComapnyName ",MyInputData.ComapnyName.ToString()}
                ,{"@CHAAdd1 ",MyInputData.CHAAdd1.ToString()}
                ,{"@City ",MyInputData.City.ToString()}
                ,{"@State ",MyInputData.State.ToString()}
                ,{"@PIN ",MyInputData.PIN.ToString()}
                ,{"@Email ",MyInputData.Email.ToString()}
                ,{"@Mobile ",MyInputData.Mobile.ToString()}
                ,{"@VatNo ",MyInputData.VatNo.ToString()}
                ,{"@CSTNo ",MyInputData.CSTNo.ToString()}
                ,{"@PANNo ",MyInputData.PANNo.ToString()}
                ,{"@PrimaryPort ",MyInputData.PrimaryPort.ToString()}
                ,{"@Portid ",MyInputData.port_id.ToString()}
                ,{"@TelSTDoff ",MyInputData.TelSTDoff.ToString()}
                ,{"@FaxSTD ",MyInputData.FaxSTD.ToString()}
                ,{"@TelNoOff ",MyInputData.TelNoOff.ToString()}
                ,{"@FaxNo ",MyInputData.FaxNo.ToString()}
                ,{"@ScanCopy ",MyInputData.ScanCopy}
                ,{"@SecurityQuestion ",MyInputData.SecurityQuestion.ToString()}
                ,{"@SecurityAnswer ",MyInputData.SecurityAnswer.ToString()}
                ,{"@DocsUpload",MyInputData.DocsUpload.ToString()}
                ,{"@XMLRCMC_Branch",MyInputData.XMLRCMC_Branch.ToString()}
                ,{"@XMLRCMC_Port",MyInputData.XMLRCMC_Port.ToString()}
            };
            //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
            // return MyInputData;

            string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

            return MyInputData;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : CreateNewUser");
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : CHA_HOMEPAGE()
    /// Parameters : Multiple - Qtype, ChaLicense;
    /// Purpose : To get the Details of all NewApps, Payments, Clarifications for Home Page. 
    /// Page Name : ..CHA\CHAHome.aspx
    /// Procedure Name : CHA_HOMEPAGE
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public DataSet CHA_HOMEPAGE(string ChaLicense)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0;
            string SPName = "CHA_HOMEPAGE";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
            {"@QType",      qtype.ToString()}
           ,{"@ChaLicense",ChaLicense.ToString()}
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
    /// Function Name : GetAuthrisedPersonDetails()
    /// Parameters : Multiple - Qtype, ChaLicense;
    /// Purpose : To get the details of CHA Authorized Person. 
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_12
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public DataSet GetAuthrisedPersonDetails(string CHALicense)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_12";//"FSSAI_CHA";
            int qtype = 3;//5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",CHALicense}
                               
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : GetAuthrisedPersonDetails");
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
    /// Function Name : BindStates()
    /// Parameters : Single - Qtype
    /// Purpose : To get the list of all states. 
    /// Page Name : ..CHA\Registration.aspx
    /// Procedure Name : CHA_Procedure_02
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public DataSet BindStates()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_02";
            int qtype = 1;//2;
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

    /// <summary>
    /// Function Name : BindSourceCountry
    /// Parameters : Multiple - Property
    /// Purpose : This function used to get Exporting Country.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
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
            string SPName = "CHA_Procedure_10";
            int qtype = 3;//FSSAI_CHA, 9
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

    /// <summary>
    /// Function Name : BindPortEntry
    /// Purpose : This function is used to bind the port of entry on bases on CHA.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindPortEntry(string port_id)
    {
        //function to get country list : MK
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_10";
            int qtype = 4;// FSSAI_CHA, 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
              ,{"@ChaLicencse",port_id.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindPortEntry");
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
    /// Purpose : To get the list of all Ports. 
    /// This function has been used on page: CHA/Registration.aspx in Function named: BindPorts().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 30-08-2012.
    /// </summary>
    public DataSet BindPort()
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_02";
            int qtype = 2;//4;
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
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindPort");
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
    /// Function Name : BindDistrict
    /// Purpose : This function is used to bind the Districts on bases on CHA.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>
    public DataSet BindDistrict(string state)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_12";//FSSAI_CHA";
            int qtype = 4;// 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@State_code",state}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindDistrict");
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

    // Not in use
    public CompositeDataTypes UpdateAOPersons(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_CHA";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {  
                {"@Qtype",qtype.ToString()}
                ,{"@CHA_AuthPerson",MyProp.CHA_AuthPerson.ToString()}
                ,{"@Designation",MyProp.Designation.ToString()}
                ,{"@AOEmail",MyProp.AOEmail.ToString()}
                ,{"@AOMobile",MyProp.AOMobile.ToString()}
                ,{"@AOCity",MyProp.AOCity.ToString()}
               
            };
            string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));
            //MyProp.oputmessage = RCMCNO;
            return MyProp;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : UpdateAOPersons");
            return MyProp;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteAOPersons()
    /// Parameters : Multiple - variable
    /// Purpose : To delete Authorized Person.
    /// Page Name : ..CHA\Registration.aspx
    /// Procedure Name : CHA_Procedure_02
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public int DeleteAOPersons(string CHA_Auth_Person)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_02";
            int qtype = 4;//7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_AuthPerson",CHA_Auth_Person.ToString()}
            };

            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteAOPersons");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : To check the CHA License is already exist or not.
    /// This function has been used on page: CHA/Registration.aspx in Function named: CheckToCHAData().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 30-08-2012.
    /// </summary>
    public bool GetCHALicenseExist(string CHA_LicenceNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_02";
            int qtype = 3;//8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse", CHA_LicenceNo.ToString() }
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            if (ds.Tables[0].Rows.Count > 0)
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
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
            return false;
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
    /// Not in use
    /// </summary>
    public DataSet GetCHA_Details(string LicenseNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_CHA";
            int qtype = 11;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ChaLicencse",LicenseNo.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    /// <summary>
    /// Function Name : BindImportPurpose
    /// Purpose : This function is used to Bind Import Purpose.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindImportPurpose()
    {
        //function to get import purpose list : MK
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_10";
            int qtype = 5;// FSSAI_CHA, 12;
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
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindImportPurpose");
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
    /// Function Name : GetAllProductsForApp
    /// Purpose : This function is used to Bind Products.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_13
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet GetAllProductsForApp()
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_13";
            int qtype = 1;//14;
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

    /// <summary>
    /// Function Name : GetCFSAgnstPortForApp
    /// Purpose : This function is used to Bind CFS Locations.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_13
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet GetCFSAgnstPortForApp(string Portid)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_13";
            int qtype = 2;// 15;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Portid",Portid}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    /// <summary>
    /// Function Name : InsertTempDetails
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to Insert Temp Details of the consignment.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_11
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string InsertTempDetails(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string outputmessage = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SPk;
            string SPName = "CHA_Procedure_11";
            int qtype = 3;// FSSAI_CHA, 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ModeofEntry",MyProp.ModeofEntry}
               ,{"@PortofEntry",MyProp.PortofEntry}
               ,{"@IGMNumber",MyProp.IGMNumber}
               ,{"@Description",MyProp.Description}
               ,{"@SourceCountry",MyProp.SourceCountry}
               ,{"@TransitCountry",MyProp.TransitCountry}
               ,{"@ImportPurpose",MyProp.ImportPurpose}
               ,{"@SubImportPurpose",MyProp.SubImportPurpose}
               ,{"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
               ,{"@TotalQuantity",MyProp.TotalQuantity}
               ,{"@IECODE",MyProp.IECODE}
               ,{"@ImporterName",MyProp.ImporterName}
               ,{"@ImporterAddress",MyProp.ImporterAddress}
               ,{"@BOE",MyProp.BillofEntry}
               ,{"@BOEDate",MyProp.BillofEntryDate}
               ,{"@CreatedBy",MyProp.CreatedBy}
               ,{"@HSCode",MyProp.HSCode}               
               ,{"@Qty",MyProp.Qty}
               ,{"@NetUnit",MyProp.NetUnit}
               ,{"@ItemDesc",MyProp.ItemDesc}
               ,{"@ItemCode",MyProp.ItemCode}
               ,{"@Unit",MyProp.Unit}
               ,{"@NoofCont",MyProp.NoofContainer}
               ,{"@CFSLocation",MyProp.CFSLocation}
               ,{"@InvoiceValue",MyProp.InvoiceValue}
               //,{"@ExRate",MyProp.ExRate}
               ,{"@ApplicationType",MyProp.AppType}
               ,{"@ManufacturerDetails",MyProp.ManufacturerDetails}
               ,{"@ManufacturerAddress",MyProp.ManufacturerAddress}
               ,{"@ExporterDetails",MyProp.ExporterDetails}
               ,{"@StorageCondition",MyProp.StorageCondition}
               ,{"@XMLContainers",MyProp.xmlContainer}
               ,{"@ConRefNo",MyProp.ConRefNo}
               ,{"@reImpPurpose",MyProp.ReImpPurpose}
               ,{"@reImpReason",MyProp.ReImpReason}
               ,{"@PkgngType",MyProp.PkgngType}
               ,{"@PkgsNo",MyProp.PkgsNo}
               ,{"@CountryOPM",MyProp.COPM}
               ,{"@IsKachaBOE",MyProp.IsKachaBOE}
               ,{"@IsWithoutBOE",MyProp.IsWithoutBOE}
               //---------Added by Asad(28072014) for Shelf life calculation
               ,{"@IGMDate",MyProp.IGMDate}
               ,{"@ManfDate",MyProp.ManfDate}
               ,{"@BBDate",MyProp.BBDate}
               //--------------------------------------------------------

                  // *********Added by Nandan Rai (14/01/2016) for Expected date of arrival Insertion
               ,{"@ExpectedDOA",MyProp.Expected_Date_Arrival}
               ,{"@PADR",MyProp.PADR}
                  //************  End Nandan Rai ***********************
              ,{"@ManfDate_Flag",MyProp.ManfDate_Flag}// for manuf. date in month and year

                                  // *********Added by mansi date(30/07/2018) for Product End Usage Details
               ,{"@EndUsageType",MyProp.EndUsageType}
               ,{"@EndUsageTypeOthers",MyProp.EndUsageTypeOthers}

                  //************  End Mansi ***********************
                   ,{"@InvoiceNo",MyProp.InvoiceNo}
                    ,{"@InvoiceDate",MyProp.InvoiceDate}
                     ,{"@DescOfAnimal",MyProp.DescOfAnimal}
                      ,{"@ScientificName",MyProp.ScientificName}
                       ,{"@GrossQty",MyProp.GrossQty}
                         ,{"@GrossUnit",MyProp.GrossUnit}
                        ,{"@ImportPermit",MyProp.ImportPermit}
                         ,{"@Permitno",MyProp.PermitNo}
                          ,{"@PermitDate",MyProp.PermitDate}
                           
              
            };

            outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ProductItemCode"));
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : InsertTempDetails");
            //return MyProp;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return outputmessage;
    }

    /// <summary>
    /// Function Name : GetUnits
    /// Purpose : This function is used to get the all units and port .
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet GetUnits()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            //string SPName = "FSSAI_CHA";
            //int qtype = 17;
            string SPName = "CHA_Procedure_08";
            int qtype = 1;// FSSAI_CHA, 17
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
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : GetUnits");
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
    /// Function Name : GetTempDetails
    /// Purpose : This function is used to get the themp details of the consignment.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_11
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet GetTempDetails(string UserID, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 1;//FSSAI_CHA 18;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CreatedBy",UserID}
               ,{"@ConRefNo",ConRefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : GetTempDetails");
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
    /// Function Name : Bind_Document
    /// Parameters : Multiple - Property
    /// Purpose : This function is get the document list.
    /// Page Name : ..CHA\Registration.aspx,NewApplication.aspx
    /// Procedure Name : CHA_Procedure_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet Bind_Document(string UserID, string RefNo, string IECode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_05";
            int qtype = 1;// FSSAI_CHA, 19
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@CreatedBy",UserID}
                ,{"@ConRefNo",RefNo}
                ,{"@IECODE",IECode}
            };


            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    /// <summary>
    /// Function Name : Get_DocumentID
    /// Parameters :No
    /// Purpose : This function is use to get the DocumentID..
    /// Page Name : ..Multiple Pages in the CHA module.
    /// Procedure Name : CHA_Procedure_01
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string Get_DocumentID()
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string DOCID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 4;//20;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
            };
            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            DOCID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return DOCID;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
            return DOCID;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_DocumentDetails
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the document in the temp table.
    /// Page Name : ..CHA_Module\CHA_Registration.aspx,NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public int insert_DocumentDetails(string DocID, string DocName, string FileName, string User, string IECODE, string DocType, string RefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_05";
            int qtype = 3;// FSSAI_CHA, 21

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@IECODE",IECODE.ToString()}
                , {"@CommonDocument",DocType.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo", RefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_DocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int insert_DocumentDetails_IMP(string ConsignmentID, string DocID, string DocName, string FileName, 
         string IECODE, string DocType, string BillofEntry, string User, string RefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_05";
            int qtype = 10;// FSSAI_CHA, 21

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",ConsignmentID.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@IECODE",IECODE.ToString()}
                , {"@DocType",DocType.ToString()}
                , {"@BOE",BillofEntry.ToString()}
                , {"@CommonDocument",DocType.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo", RefNo}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_DocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_TempApplication
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to insert the temp application.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string insert_TempApplication(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_08";
            int qtype = 3; // FSSAI_CHA, 22
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",MyProp.CHA_LicenceNo}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@PortofEntry",MyProp.PortofEntry}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@Description",MyProp.Description}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@ImportPurpose",MyProp.ImportPurpose}
                , {"@SubImportPurpose",MyProp.SubImportPurpose}
                , {"@ImportPurposeDetils",MyProp.ImportPurposeDetils}
                , {"@StorageCondition",MyProp.StorageCondition}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@ContainerNo",MyProp.ContainerNo}
                , {"@ApplicationType",MyProp.AppType}
                , {"@TotalQuantity ",MyProp.TotalQuantity}
                , {"@IECODE",MyProp.IECODE}
                , {"@ImporterName",MyProp.ImporterName}
                , {"@ImporterAddress",MyProp.ImporterAddress}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@ManufacturerDetails",MyProp.ManufacturerDetails}
                , {"@ItemDesc",MyProp.ItemDesc}
                , {"@HSCode",MyProp.HSCode}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                , {"@ConRefNo",MyProp.ConRefNo}
                ,{"@reImpPurpose",MyProp.ReImpPurpose}
                ,{"@ReImpReason",MyProp.ReImpReason}

                ,{"@PkgngType",MyProp.PkgngType}
                ,{"@PkgsNo",MyProp.PkgsNo}
                ,{"@CountryOPM",MyProp.COPM}
                ,{"@IsKachaBOE",MyProp.IsKachaBOE}
                ,{"@IGMDate",MyProp.IGMDate}
                ,{"@ManfDate",MyProp.ManfDate}
                ,{"@BBDate",MyProp.BBDate}
                
                   // *********Added by Nandan Rai (14/01/2016) for Expected date arrival Insert
               ,{"@ExpectedDOA",MyProp.Expected_Date_Arrival}
               ,{"@PADR",MyProp.PADR}
                  //************  End Nandan Rai ***********************

               // *********Added by mansi date(30/07/2018) for Product End Usage Details
               ,{"@EndUsageType",MyProp.EndUsageType}
               ,{"@EndUsageTypeOthers",MyProp.EndUsageTypeOthers}
               //   //************  End Mansi ***********************

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return AppID;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_TempApplication");
            return AppID;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    //KBOe start on 01-01-2014
    /// <summary>
    /// Created By Vaseem Ahamad On 17-12-2013 for take KBOE application
    /// </summary>
    /// <param name="strCreatedBy"></param>
    /// <returns></returns>
    public DataSet BindListToUpdateKBE(string strCreatedBy)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";
            string[,] MySPValues = new string[,]
            {
                {"@QType","2"},
                {"@Createdby",strCreatedBy}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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
    /// Created By Vaseem Ahamad On 17-12-2013 for take KBOE application
    /// </summary>
    /// <param name="strConsignmentId"></param>
    /// <returns></returns>
    public DataSet Select_KBOE_LogByCID(string strConsignmentId)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";
            string[,] MySPValues = new string[,]
            {
                {"@QType","7"},
                {"@CId",strConsignmentId}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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
    /// Created By Vaseem ahamad On 18-12-2013
    /// </summary>
    /// <param name="strConsignmentId"></param>
    /// <param name="strBOENo"></param>
    /// <param name="strDocFile"></param>
    /// <param name="strCreadtedBy"></param>
    public void Insert_BillOfentry_Log(string strConsignmentId, string strBOENo, string strDocFile, string strCreadtedBy, string strBillOfEntryDate, string strRemarks)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";

            string[,] MySPValues = new string[,]
            {
                  {"@QType","3"}
                , {"@CId",strConsignmentId}
                , {"@BillOfEntry",strBOENo}
                , {"@DocFile",strDocFile}
                , {"@CreatedBy",strCreadtedBy}            
                , {"@BillOfEntryDate",strBillOfEntryDate} 
                , {"@Remarks",strRemarks} 
            };
            AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        }
        catch (Exception Ex)
        {
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    //End



    //Application Without Bill of Entry
    /// <summary>
    /// Created By Vishwa On 20-02-2014  Listing Application without BOE
    /// </summary>
    /// <param name="strCreatedBy"></param>
    /// <returns></returns>
    public DataSet BindListWithoutBOE(string strCreatedBy)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";
            string[,] MySPValues = new string[,]
            {
                {"@QType","8"},
                {"@Createdby",strCreatedBy}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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

    public DataSet BOEForClarification(string strCreatedBy)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";
            string[,] MySPValues = new string[,]
            {
                {"@QType","12"},
                {"@Createdby",strCreatedBy}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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

    //DataSet BOEForClarification(string strCreatedBy)

    //Application Without Bill of Entry
    /// <summary>
    /// Created By Vishwa On 20-02-2014  Get Details of  Consignment without BOE
    /// </summary>
    /// <param name="strCreatedBy"></param>
    /// <returns></returns>
    public DataSet GetBOEBYConsignmnetId(string strConsignmentId)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";
            string[,] MySPValues = new string[,]
            {
                {"@QType","9"},
                {"@CId",strConsignmentId}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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


    public string UpdateBOE_Log(string strConsignmentId, string IECODE, string strBOENo, string strDocFile, string strCreadtedBy, string strBillOfEntryDate, string strRemarks, string Sr_NUM, string qtype)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";

            string[,] MySPValues = new string[,]
            {
                  {"@QType",qtype}
                , {"@CId",strConsignmentId}
                , {"@IECODE",IECODE}
                , {"@BillOfEntry",strBOENo}
                , {"@DocFile",strDocFile}
                , {"@CreatedBy",strCreadtedBy}            
                , {"@BillOfEntryDate",strBillOfEntryDate} 
                , {"@Remarks",strRemarks}, 
                 {"@Sr_NUM",Sr_NUM.ToString()} 
            };
            AppID = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@Flage"));

        }
        catch (Exception Ex)
        {
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return AppID;
    }

    /// <summary>
    /// Function Name : Update_ImporterMaster
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to insert Importer details in importer master.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_11
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Update_ImporterMaster(string IECODE, string importerName, string impAddress, string impPin, string impEmail, string impPhone)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 4;// FSSAI_CHA, 23;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@IECODE",IECODE.ToString()}
                , {"@ImporterName",importerName.ToString()}
                //Added by jitendra as on 06-Mar-2014**//
                , {"@ImpAddress",impAddress.ToString()}
                , {"@PIN",impPin.ToString()}
                , {"@Email",impEmail.ToString()}
                , {"@TelePhone",impPhone.ToString()}
                //--------------------------------------//
            };
            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_ImporterMaster");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Check_ImporterMaster
    /// Purpose : This function is used to Check Importer from the master table.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet Check_ImporterMaster(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            //string SPName = "FSSAI_CHA";
            //int qtype = 24;
            string SPName = "CHA_Procedure_08";
            int qtype = 4;// FSSAI_CHA, 24
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IECODE",IECODE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Check_ImporterMaster");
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
    /// Function Name : BindApplicationForPayment
    /// Parameters : Multiple - variables
    /// Purpose : This function is used to bind Bind Application For Payment.
    /// Page Name : ..CHA_Module\Payment.aspx
    /// Procedure Name : CHA_Procedure_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public DataSet BindApplicationForPayment(string CHA_LicenceNo, string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 3;//FSSAI_CHA, 25
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                , {"@ConsignmentID",SearchValue.ToString()}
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

    /// <summary>
    /// Insert Procedure for Payment By Sharad
    /// not in use
    /// </summary>
    /// <param name="MyProp"></param>
    /// <returns></returns>

    public int Insert_Payment_details(CompositeDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_13";
            int qtype = 3;// 26;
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
                , {"@CreatedBy",MyProp.CHA_LicenceNo}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindApplicationAtHomePage
    /// Purpose : This function is use to bind the data for cha home page.
    /// Page Name : Not in use
    /// Procedure Name : CHA_Procedure_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindApplicationAtHomePage(string CHA_LicenceNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_05";
            int qtype = 5;// FSSAI_CHA, 27 
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationAtHomePage");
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

    //Not in use
    public DataSet BindTotalSampleAtHomePage(string AppID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_CHA";
            int qtype = 28;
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

    /// <summary>
    /// Function Name : BindApplicationListForClarifation
    /// Parameters : Multiple - Variables
    /// Purpose : This function is used to bind the Application For Clarifation.
    /// Page Name : ..CHA\List_Clarification.aspx.
    /// Procedure Name : CHA_Procedure_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindApplicationListForClarifation(string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 2;// FSSAI_CHA, 30
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",CHA_LicenceNo.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationListForClarifation");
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
    /// Purpose : To get the history of all Applications Filled by CHA for which NOC has been issued. 
    /// This function has been used on page: CHA_Module/Clarification.aspx in Function named: bindApplication().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 03-09-2012.
    /// </summary>
    public DataSet BindApplicationForClarifation(string AppID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_03";
            int qtype = 1;//31;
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
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationForClarifation");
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
    /// Function Name : BindReceipt
    /// Purpose : The function used to show the payment redeipt.
    /// Page Name : ..CHA_Module\PaymentMessage.aspx.
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindReceipt(string ID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 1;// FSSAI_CHA,29
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",ID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindReceipt");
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
    /// Function Name : Update_DocumentDetails
    /// Purpose : The function used to Update Document List.
    /// Page Name : ..CHA\Clarification.aspx.
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Update_DocumentDetails(string AppID, string DocID, string DocName, string FileName, string User, string IECODE, string CommonDocument)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "CHA_Procedure_13";
        int qtype = 4;// 33;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@IECODE",IECODE.ToString()}
                , {"@CommonDocument",CommonDocument.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }

    /// <summary>
    /// Function Name : ClarifyApplication
    /// Purpose : The function used to Calrify Application.
    /// Page Name : ..CHA\Clarification.aspx.
    /// Procedure Name : CHA_Procedure_14
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>
    /// 
    public int ClarifyApplication(string AppID, string Remark, string Item, string CHA_Lic, string INVOICE_SR_NO)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 1;//34;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@ItemCode",Item.ToString()}
                , {"@Remark",Remark.ToString()}
                , {"@ChaLicencse",CHA_Lic.ToString()}
                , {"@INVOICE_SR_NO",INVOICE_SR_NO.ToString()}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ClarifyApplication");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : To get Importer Name and the List of Amended Doc.
    /// This function has been used on page: CHA_Module/Clarification.aspx in Function named: bind_Documents().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 03-09-2012.
    /// </summary>
    public DataSet BindAmendedDoc(string AppID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_03";
            int qtype = 3;//35;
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
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindAmendedDoc");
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
    /// Function Name : DeleteTempProductForGeneralApp
    /// Parameters : Multiple - Parameters
    /// Purpose : This function is used to delete Product which is temprary added.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int DeleteTempProductForGeneralApp(string CHA_Lic, string HSCODE, string ItemCode, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 5;// FSSAI_CHA, 37
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_Lic.ToString()}
                , {"@HSCode",HSCODE.ToString()}
                , {"@ItemCode",ItemCode.ToString()}
                , {"@ConRefNo",ConRefNo}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteTempProductForGeneralApp");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteTempProductForBulkApp
    /// Purpose : This function is used to Delete Temp Product For BulkApp.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int DeleteTempProductForBulkApp(string CHA_Lic, string HSCODE, string IECODE, string BOE, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_09";
            int qtype = 1;// FSSAI_CHA, 38
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_Lic.ToString()}
                , {"@HSCode",HSCODE.ToString()}
                , {"@IECODE",IECODE.ToString()}
                , {"@BOE",BOE.ToString()}
                , {"@ConRefNo", ConRefNo}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteTempProductForBulkApp");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : Function to retrive All the process details of Application Cycle. 
    /// This function has been used on page: CHA_Module/AppView.aspx in Event named: Page_Load().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 27-08-2012.
    /// </summary>
    public DataSet BindCHAApplicationCycle(string AppID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 2;//39;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@ConsignmentID",AppID.ToString()}
            };

            //cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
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
    /// Purpose : To get License Detail of CHA Profile. 
    /// This function has been used on page: CHA_Module/CHA_Profile.aspx in Event named: BindCHAProfile().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>

    public DataSet BindCHAProfile(string ID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 3;//32;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ChaLicencse",ID.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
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
    /// Function Name : BindApplications_NOC_Issued
    /// Purpose : Bind Applications Issued NOC.
    /// Page Name : ..CHA_Module\NOC_Certificate.aspx
    /// Procedure Name : CHA_Procedure_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindApplications_NOC_Issued(string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 5;// FSSAI_CHA, 40   CHA_Procedure_06
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ChaLicencse",ChaLicenseNo.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Insert_PaymentViaDD_details");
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
    /// Function Name : Insert_PaymentViaDD_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the payment details.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Insert_PaymentViaDD_details(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 3;// FSSAI_CHA, 41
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
                , {"@PMNTType",MyProp.PType}
                , {"@PGNoM",MyProp.PGNoM}
                , {"@DDName",MyProp.DDName}
                , {"@PaymentDate",MyProp.CreatedOn}//Added by jitendra as on 25/04/2014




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

    /// <summary>
    /// Function Name : Update_PaymentViaDD_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to update payment details.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public int Update_PaymentViaDD_details(CompositeDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 4;// FSSAI_CHA, 42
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

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_PaymentViaDD_details");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindPaymentOfDraft
    /// Purpose : This function used to bind the payment details at load event.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public DataSet BindPaymentOfDraft(string ConsignmentID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 2;// FSSAI_CHA , 43
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;

        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindPaymentOfDraft");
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
    /// Purpose : To get the history of all Applications Filled by CHA for which NOC has been issued. 
    /// This function has been used on page: CHA_Module/CHAApplicationHistory.aspx in Function named: bindApplication().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 03-09-2012.
    /// </summary>
    public DataSet BindApplicationAtHomePageHistory(string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_02";
            int qtype = 5;//44;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplicationAtHomePageHistory");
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
    /// Function Name : insert_Application
    /// Purpose : This function is inserting the new application in the database.
    /// Page Name : ..CHA\Docs_Entry.aspx
    /// Procedure Name : CHA_Procedure_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string insert_Application(string CHA_LicenceNo, string RefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_05";
            int qtype = 4;// FSSAI_CHA, 45 
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@CreatedBy",CHA_LicenceNo}            
                , {"@ConRefNo",RefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return AppID;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_Application");
            return AppID;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Function Name : insert_BOE_DocumentDetails
    /// Parameters : Multiple - Parameters 
    /// Purpose : This function is used to insert the BOE details.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int insert_BOE_DocumentDetails(string DocID, string DocName, string FileName, string User, string BOE, string ConRefNo, string IECode, string PADR)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 2;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@BOE",BOE.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo", ConRefNo}
                  // ******  Added by nandan rai date (21/01/2016) for insert PADR Values
                , {"@PADR", PADR.ToString()}
                , {"@IECODE", IECode.ToString()}//*****Added By Jitendra as on 05.02.2016
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_BOE_DocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Delete_BOE_TempDocumentDetails
    /// Purpose : This function is used to Delete BOE after attached.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Delete_BOE_TempDocumentDetails(string User, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_09";
            int qtype = 2;// FSSAI_CHA, 47
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CreatedBy",User.ToString()}
               ,{"@ConRefNo", ConRefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_BOE_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindImporterNameByIECODE
    /// Purpose : This function is used to Bind Importer Name By IECODE.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindImporterNameByIECODE(string IECODE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_09";
            int qtype = 4;// FSSAI_CHA, 48
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IECODE",IECODE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindImporterNameByIECODE");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    public DataSet BindManufacturerName(string CountryOPM)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 15;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@CountryOPM",CountryOPM.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindManufacturerName");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    /// <summary>
    /// Function Name : BindItemDescByHSCODE
    /// Purpose : This function is used to Bind Item Desc By HSCODE.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string BindItemDescByHSCODE(string HSCODE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string Item = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_09";
            int qtype = 5;// FSSAI_CHA, 49
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@HSCode",HSCODE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Item = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Item;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindItemDescByHSCODE");
            return Item;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_CHARepresentative
    /// Purpose : This function is used insert the CHA Representative.
    /// Parameters : Multiple - parameters.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int insert_CHARepresentative(string CHALicenseNo, string RepName, string RepAddress, string RepContactNos, string RepDesignation, string RepIDProof, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_10";
            int qtype = 2;// FSSAI_CHA, 50
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHALicenseNo}
                , {"@RepName",RepName}
                , {"@RepAddress",RepAddress}
                , {"@RepContactNos",RepContactNos}
                , {"@RepDesignation",RepDesignation}
                , {"@RepIDProof",RepIDProof}
                , {"@CreatedBy", CHALicenseNo}
                , {"@ConRefNo",ConRefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_CHARepresentative");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }




    /// <summary>
    /// Function Name : BindCHARepresentative
    /// Purpose : This function is used to bind the port of entry on bases on CHA.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet BindCHARepresentative(string CHA_LicenceNo, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_08";
            int qtype = 2;// FSSAI_CHA, 51
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                , {"@ConRefNo",ConRefNo}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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


    public DataSet BindCHAImportPermit(string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_08";
            int qtype = 6;// FSSAI_CHA, 51
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                 
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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

    public int insert_CHAImportPermit(string CHALicenseNo, string ImportPermit, string PermitNo, string Permitdate)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_08";
            int qtype = 7;// FSSAI_CHA, 50
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHALicenseNo}
                , {"@ImportPermit",ImportPermit}
                , {"@PermitNo",PermitNo}
                , {"@Permitdate",Permitdate}
                , {"@CreatedBy", CHALicenseNo}
                 
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_CHARepresentative");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// Function Name : Delete_EO_TempDocumentDetails
    /// Purpose : This function is used to delete the Examination order after attached.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Delete_EO_TempDocumentDetails(string User, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_09";
            int qtype = 3;// FSSAI_CHA, 52
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo",ConRefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteCHARepresentative
    /// Purpose : This function is Delete CHA Representative after temporary added.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int DeleteCHARepresentative(string CHA_Auth_Person, string CHA_LicenceNo, string ConRefNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_10";
            int qtype = 1;// FSSAI_CHA, 53
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_AuthPerson",CHA_Auth_Person.ToString()}
               ,{"@ChaLicencse",CHA_LicenceNo.ToString()}
               ,{"@ConRefNo",ConRefNo}
            };

            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteCHARepresentative");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteCHARepresentative
    /// Purpose :
    /// Page Name : Not in use
    /// Procedure Name : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>
    /// 
    public DataSet BindAppDetailsFull(string AppID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_CHA";
            int qtype = 54;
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

    /// <summary>
    /// Function Name : Check_ProductMaster
    /// Purpose : This function is used to check the product.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public DataSet Check_ProductMaster(string HSCode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_08";
            int qtype = 5;// FSSAI_CHA, 55
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@HSCode",HSCode.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Check_ProductMaster");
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

    public DataSet BindReprsentative(string Name, string License)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 5;// FSSAI_CHA,56
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@RepName",Name.ToString()}
                , {"@ChaLicencse",License.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindReprsentative");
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
    /// Function Name : BindApplications_NOC_Rejected
    /// Purpose : This function used to Bind Applications for Rejected NOC.
    /// Page Name : ..CHA_Module\ListRejNOC.aspx
    /// Procedure Name : CHA_Procedure_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public DataSet BindApplications_NOC_Rejected(string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 4;//FSSAI_CHA, 57
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ChaLicencse",ChaLicenseNo.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplications_NOC_Rejected");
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
    /// Purpose : Function to Update License of CHA. 
    /// This function has been used on page: CHA_Module/CHA_Profile.aspx in Event named: BtnAttached_Click().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public int Update_CHA_License(string fileName, string CHA_Lic)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 5;//58;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@DocFile",fileName}               
                , {"@ChaLicencse",CHA_Lic}  
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : Function to Update PhotoID of CHA. 
    /// This function has been used on page: CHA_Module/CHA_Profile.aspx in Event named: BtnAttachedID_Click().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public int Update_CHA_PhotoID(string fileName, string CHA_Lic)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_03";
            int qtype = 5;//59;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@DocFile",fileName}               
                , {"@ChaLicencse",CHA_Lic}  
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_HSCode_Details
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the HSCode Details.
    /// Page Name : ..CHA_Module\HSCode_Approval_Request.aspx
    /// Procedure Name : CHA_Procedure_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string insert_HSCode_Details(CompositeDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 1;// FSSAI_CHA, 62
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@HScode",MyProp.HSCode}
                , {"@Product_Desc",MyProp.Product_Desc}
                , {"@Your_Name",MyProp.Your_Name}
                , {"@RequestedBy",MyProp.RequestedBy}
                , {"@CHA_LicNumber",MyProp.CHA_LicNumber}
                , {"@Imp_IECode",MyProp.Imp_IECode}
                , {"@Email",MyProp.Email}
                , {"@Mobile",MyProp.Mobile}
                , {"@Landline",MyProp.Telephone}
                , {"@Doc1",MyProp.HSDoc1}
                , {"@Doc2",MyProp.HSDoc2}
                , {"@Doc3",MyProp.HSDoc3}
                , {"@Doc4",MyProp.HSDoc4}
                , {"@Doc5",MyProp.HSDoc5}
                , {"@RemarksByRequester",MyProp.HSRemarks}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return AppID;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_HSCode_Details");
            return AppID;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Purpose : Function to Fetch the CHA Details. 
    /// This function has been used on page: CHA_Module/CHADetails.ascx in Event named: BindCHA_Details().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public DataSet BindAppDetailsForCHA(string ConignmentID, string License)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "CHA_Procedure_04";
        int qtype = 1;//48;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConignmentID.ToString()}     
               ,{"@ChaLicencse",License.ToString()}               
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : Function to Fetch the Document details. 
    /// This function has been used on page: CHA_Module/CHADetails.ascx in Event named: BindCHA_Details().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Modification History : Comments Added By Saurabh on 29-08-2012.
    /// </summary>
    public DataSet Get_CHA_App_DocDetails(string AppID, string DocID, string DocName)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "CHA_Procedure_04";
        int qtype = 2;
        string[,] MySPValues = new string[,]
        {
                {"@Qtype",qtype.ToString()}
               ,{"@AppID",AppID.ToString()}           
               ,{"@DocID",DocID.ToString()}           
               ,{"@DocName",DocName.ToString()}           
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Purpose : Function to Retrive the Details of Applications issued NOC
    /// This function has been used on page: FSSAI_AO/NOC_Certificate.aspx in subfunction named: BindNOCForm().
    /// This function has been used on page: CHA_Module/ApplyForReTest.aspx in subfunction named: BindNOCForm().
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// 
    /// Change History : Comments added by Saurabh on Aug,2012.
    /// </summary>
    public DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode)
    {
        // . 
        // 

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_04";// "AO_PROCEDURE15";
            int qtype = 3;//40;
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
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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
    public int DeleteDocument(string CreatedBy, string DocID, string DocName)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_12";
            int qtype = 1;//FSSAI_CHA, 64 
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CreatedBy",CreatedBy.ToString()}
               ,{"@DocID",DocID.ToString()}
               ,{"@DocName",DocName.ToString()}
            };

            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public DataSet BindApplicationStatus(string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_HOMEPAGE";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicense",ChaLicenseNo}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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

    public DataSet Bind_AssignedInspApplications(string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_HOMEPAGE";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicense",ChaLicenseNo}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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

    public DataSet GetAppClarify(string ConignmentID, string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",ChaLicenseNo}
                , {"@ConsignmentID",ConignmentID}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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
    /// Function Name : Delete_BOE_DocumentDetails
    /// Purpose : This function is used to Delete BOE after attached.
    /// Page Name : ..CHA_Module\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_14
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int Delete_BOE_DocumentDetails(string CID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",CID.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_BOE_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Delete_EO_TempDocumentDetails
    /// Purpose : This function is used to delete the Examination order after attached.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_09
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Delete_EO_DocumentDetails(string CID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",CID.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_BOE_DocumentDetails
    /// Parameters : Multiple - Parameters 
    /// Purpose : This function is used to insert the BOE details.
    /// Page Name : ..CHA_Module\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_10
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int insert_BOE_DocDetails(string DocID, string DocName, string FileName, string CID, string BOE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 5;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",CID.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@BOE",BOE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_BOE_DocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteTempProductForGeneralApp
    /// Parameters : Multiple - Parameters
    /// Purpose : This function is used to delete Product which is temprary added.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int DeleteProductForGeneralApp(string CID, string HSCODE, string ItemCode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 1;// FSSAI_CHA, 37
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",CID.ToString()}
                , {"@HSCode",HSCODE.ToString()}
                , {"@ItemCode",ItemCode.ToString()}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteTempProductForGeneralApp");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : InsertProductDetails
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to Insert Temp Details of the consignment.
    /// Page Name : ..CHA\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public CompositeDataTypes InsertProductDetails(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 2;// FSSAI_CHA, 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@IECODE",MyProp.IECODE}
               ,{"@ImporterName",MyProp.ImporterName}
               ,{"@BOE",MyProp.BillofEntry}
               ,{"@BOEDate",MyProp.BillofEntryDate}
               ,{"@ConsignmentID",MyProp.ConsignmentID}
               ,{"@ChaLicencse",MyProp.CHA_LicenceNo}
               ,{"@HSCode",MyProp.HSCode}               
               ,{"@Qty",MyProp.Qty}
               ,{"@ItemDesc",MyProp.ItemDesc}
               ,{"@ItemCode",MyProp.ItemCode}
               ,{"@Unit",MyProp.Unit}
               ,{"@NoofCont",MyProp.NoofContainer}
               ,{"@CFSLocation",MyProp.CFSLocation}
               ,{"@InvoiceValue",MyProp.InvoiceValue}
               ,{"@ExRate",MyProp.ExRate}
               ,{"@ApplicationType",MyProp.AppType}
               ,{"@ManufacturerDetails",MyProp.ManufacturerDetails}
               ,{"@XMLContainers",MyProp.xmlContainer}
            };

            string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));
            return MyProp;

        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : InsertTempDetails");
            return MyProp;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : DeleteCHARep
    /// Purpose : This function is Delete CHA Representative after added.
    /// Page Name : ..CHA\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int DeleteCHARep(string CHA_Auth_Person, string CID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int i = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CHA_AuthPerson",CHA_Auth_Person.ToString()}
               , {"@ConsignmentID",CID.ToString()}
            };

            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeleteCHARepresentative");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : insert_CHARepresentative
    /// Purpose : This function is used insert the CHA Representative.
    /// Parameters : Multiple - parameters.
    /// Page Name : ..CHA\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int InsertCHARepresentative(string CID, string RepName, string RepAddress, string RepContactNos, string RepDesignation, string RepIDProof, string ChaLicense)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",CID}
                , {"@ChaLicencse",ChaLicense}
                , {"@RepName",RepName}
                , {"@RepAddress",RepAddress}
                , {"@RepContactNos",RepContactNos}
                , {"@RepDesignation",RepDesignation}
                , {"@RepIDProof",RepIDProof}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_CHARepresentative");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_ClarifiedApplication
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to insert the temp application.
    /// Page Name : ..CHA_Module\Cha_Clarification.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string Update_ClarifiedApplication(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string i = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 5; // FSSAI_CHA, 22
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@ChaLicencse",MyProp.CHA_LicenceNo}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@PortofEntry",MyProp.PortofEntry}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@Description",MyProp.Description}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@ImportPurpose",MyProp.ImportPurpose}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@ContainerNo",MyProp.ContainerNo}
                , {"@ApplicationType",MyProp.AppType}
                , {"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
                , {"@TotalQuantity ",MyProp.TotalQuantity}
                , {"@IECODE",MyProp.IECODE}
                , {"@ImporterName",MyProp.ImporterName}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@ManufacturerDetails",MyProp.ManufacturerDetails}
                , {"@ExporterDetails",MyProp.ExporterDetails}
                , {"@ItemDesc",MyProp.ItemDesc}
                , {"@HSCode",MyProp.HSCode}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                , {"@IGMDate",MyProp.IGMDate}
                , {"@ManfDate_Flag",MyProp.ManfDate_Flag}//  Added By Nandan Rai date(27/05/2016) for update flag for manufacturing date in mnth and year only
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            i = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_TempApplication");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindCHARepresentative
    /// Purpose : This function is used to bind the port of entry on bases on CHA.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindCHARepresentativeCL(string ConsignmentID, string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_16";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                , {"@ConsignmentID",ConsignmentID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    /// Function Name : Insert_PaymentViaDD_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the payment details.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public int Insert_MPaymentViaDD_details(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_16";
            int qtype = 2;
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
                , {"@PMNTType",MyProp.PType}
                , {"@PGNoM",MyProp.PGNoM}
                , {"@DDName",MyProp.DDName}
                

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

    /// <summary>
    /// Function Name : Get_PaidAppDetails
    /// Purpose : This function is used to bind all the applications for which payment has been deposited through demand draft.
    /// Page Name : ..CHA\Paid_List.aspx
    /// Procedure Name : CHA_Procedure_12
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Get_PaidAppDetails(string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_12";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    /// Function Name : Update_PaymentViaDD_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to update payment details.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public int Update_MPaymentViaDD_details(CompositeDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_16";
            int qtype = 3;// FSSAI_CHA, 42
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

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_PaymentViaDD_details");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : delete_PaymentViaDD_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to update payment details.
    /// Page Name : ..CHA_Module\PaymentthroughDemandDraft.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>


    public int Delete_PaymentViaDD_details(CompositeDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_16";
            int qtype = 4;// FSSAI_CHA, 42
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@Number",MyProp.PGNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_PaymentViaDD_details");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Get_DraftApplications
    /// Purpose : This function is used to bind all the draft applications which are waiting for final submission.
    /// Page Name : ..CHA\DraftApplications.aspx
    /// Procedure Name : CHA_Procedure_16
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Get_DraftApplications(string CHA_LicenceNo, string BOE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_16";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",CHA_LicenceNo.ToString()},
                 {"@BOE",BOE.ToString()},// created by nandan rai(29/07/2015)
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    /// Function Name : Get_RefNo
    /// Purpose : This function is used to get all reference number.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_13
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Get_RefNo(string CHA_LicenceNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_13";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",CHA_LicenceNo.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    /// Function Name : Delete_RefNoApplication
    /// Purpose : This function is used to draft Application.
    /// Page Name : ..CHA\DraftApplication.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Delete_RefNoApplication(string CHA_LicenceNo, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_17";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",CHA_LicenceNo.ToString()}
                ,{"@ConRefNo", ConRefNo}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    /// Function Name : Get_StorageTypes
    /// Purpose : This function is used to Fetch Storage Conditions.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Get_StorageTypes()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_17";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindCHARepresentative");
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
    public DataSet GetdeadApplication(string CreatedBy)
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
            string SPName = "CHA_Procedure_17";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CreatedBy",CreatedBy.ToString()} 
                             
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

    public DataSet GetdeadApplication_INS(string CreatedBy)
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
            string SPName = "CHA_Procedure_17";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CreatedBy",CreatedBy.ToString()}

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
    /// Function Name : Delete_EO_TempDocumentDetails
    /// Purpose : This function is used to delete the Examination order after attached.
    /// Page Name : ..CHA_Module\NewApplicationBulk.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public int Delete_EUB_TempDocumentDetails(string User, string ConRefNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_18";
            int qtype = 5;// FSSAI_CHA, 52
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo",ConRefNo}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to get the Acknowledge Appointments viewed by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 11/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAcknowledgeAppointments(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_17";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@ConsignmentID",myProp.ConsignmentID}
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {



        }

        finally
        {

            cmf = null;
            objcon = null;

        }

        return ds;

    }

    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to get the Appointment Details
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 12/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAppointmentDtls(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_18";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLocation",myProp.CFSLocation}
                
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {



        }

        finally
        {

            cmf = null;
            objcon = null;

        }

        return ds;


    }


    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the Acknowledge Appointments viewed by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 11/12/2012 : Comments Added By Saroj
    /// </summary>
    public int UpdateAckAppointments(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_17";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@createdBy",myProp.CreatedBy},
                {"@appointmentDt",myProp.AppointmentDt},
                {"@CFSLocation",myProp.CFSLocation},
                {"@NextDayFlag",myProp.NextDay}
            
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
    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the New Appointment by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public int UpdateNewAppointment(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_18";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.UpdatedBy},
                {"@appntmntDt",myProp.AppointmentDt},
                {"@appntmntTime",myProp.AppointmntTime},
                {"@userRemark",myProp.UserRemark},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@CFSLocation",myProp.CFSLocation}

                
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

    /// <summary>
    /// Function Name : GetAcknowledgedAppointments
    /// Purpose : This function is used to get the Acknowledged Appointments viewed by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAcknowledgedAppointments(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_18";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ChaLicencse",myProp.CHA_LicenceNo}
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception Ex)
        {



        }

        finally
        {

            cmf = null;
            objcon = null;

        }

        return ds;

    }

    public DataSet GetRectDiscrepancy(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_19";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLoc",myProp.CFSLocation},
                {"@ItemCode",myProp.ItemCode}
            
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplications_NOC_IssuedSearch");
            return ds = null;
        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }
    public int UpdateDiscDetails(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_19";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@discDate",myProp.DiscDate},
                {"@discStatus",myProp.DiscStatus},
                {"@userRemark",myProp.UserRemark},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLoc",myProp.CFSLocation},
                {"@ItemCode",myProp.ItemCode}
            
                
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");

        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : UpdateDiscDetails");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;
    }
    public DataSet BindApplications_NOC_IssuedSearch(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 6;// FSSAI_CHA, 40  - CHA_Procedure_06
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ChaLicencse",MyProp.CHA_LicenceNo.ToString () .Trim() }
               ,{"@HSCode",MyProp.HSCode.ToString () .Trim() }
               ,{"@IECODE",MyProp.IECODE.ToString () .Trim ()}
               ,{"@ConsignmentID",MyProp.ConsignmentID.ToString ().Trim ()}
               ,{"@BOE",MyProp .BillofEntry.ToString () .Trim ()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplications_NOC_IssuedSearch");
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
    public DataSet BindApplications_NOC_RejectedSearch(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 7;//FSSAI_CHA, 57
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ChaLicencse",MyProp.CHA_LicenceNo.ToString () .Trim() }
               ,{"@HSCode",MyProp.HSCode.ToString () .Trim() }
               ,{"@IECODE",MyProp.IECODE.ToString () .Trim ()}
               ,{"@ConsignmentID",MyProp.ConsignmentID.ToString ().Trim ()}
               ,{"@BOE",MyProp .BillofEntry.ToString () .Trim ()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindApplications_NOC_RejectedSearch");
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
    public DataSet Get_PaidAppDetailsSearch(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_12";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ChaLicencse",MyProp.CHA_LicenceNo.ToString () .Trim()}
               ,{"@HSCode",MyProp.HSCode.ToString () .Trim()}
               ,{"@IECODE",MyProp.IECODE.ToString () .Trim ()}
               ,{"@ConsignmentID",MyProp.ConsignmentID.ToString ().Trim ()}
               ,{"@BOE",MyProp .BillofEntry.ToString () .Trim ()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Get_PaidAppDetailsSearch");
            return ds;
        }
        finally
        {
            cmf = null;
            email = null;
            objcon = null;
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Function Name : GetRejectedApp
    /// Purpose : This function is used to get the Applications rejected by AO
    /// Page Name : ..CHA\LstRejNOC.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 04/02/2013 : Comments Added By Saroj
    /// </summary>
    public DataSet GetRejectedApp(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_19";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@CreatedBy",myProp.CreatedBy}
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }

    /// <summary>
    /// Function Name : DeletTempDocDetails
    /// Purpose : This function is used to Delete the Document Details from the Temporary table
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_20
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 25/02/2013 : Comments Added By Saroj
    /// </summary>
    public int DeletTempDocDetails(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_20";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@docId",myProp.DocId},
                {"@ConRefNo",myProp.ConRefNo},
                {"@CreatedBy",myProp.CreatedBy}           
                
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");

        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : UpdateDiscDetails");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;


    }

    public DataSet GetAppntDtls(CompositeDataTypes myProp)
    {


        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_20";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLoc",myProp.CFSLocation}
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }

    public DataSet GetIECodeforDoc(CompositeDataTypes myProp)
    {
        /// <summary>
        /// Function Name : GetAppntDtls
        /// Purpose : This function is used to Get the IECode from the Temporary Tables
        /// Page Name : ..CHA\Docs_Entry.aspx
        /// Procedure Name : CHA_Procedure_20
        /// Created by : FICS Development Team
        /// Created on : April 2013
        /// Change History : ----
        /// 04/04/2013 : Comments Added By Saroj
        /// </summary>
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_20";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@CreatedBy",myProp.CreatedBy},
                {"@ConRefNo",myProp.ConRefNo}
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }
    /// <summary>
    /// Function Name : GetComDocDtlsOfCHA
    /// Purpose : This function is used to Get the Document Details According to IECode
    /// Page Name : ..CHA\Docs_Entry.aspx
    /// Procedure Name : CHA_Procedure_20
    /// Created by : FICS Development Team
    /// Created on : April 2013
    /// Change History : ----
    /// 04/04/2013 : Comments Added By Saroj
    /// </summary>
    public DataSet GetComDocDtlsOfCHA(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_20";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@UploadedBy",myProp.UploadBy},
                {"@docId",myProp.DocId},
                {"@conRefNo",myProp.ConRefNo},
                {"@IECODE",myProp.IECODE}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }
    /// <summary>
    /// Function Name : GetDocDtlsByIECode
    /// Purpose : This function is used to Get the Document Details According to IECode of CHA
    /// Page Name : ..CHA\Docs_Entry.aspx
    /// Procedure Name : CHA_Procedure_20
    /// Created by : FICS Development Team
    /// Created on : April 2013
    /// Change History : ----
    /// 04/04/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetDocDtlsByIECode(CompositeDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_21";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@docId",myProp.DocId},
                {"@IECODE",myProp.IECODE}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }

    public bool CheckDuplicateDraftNo(string DDNumber, string DDIssueDate)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_21";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString() },
                {"@DDNumber",DDNumber},
                {"@DDIssueDate",DDIssueDate},
               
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


        if (ds.Tables[0].Rows.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    public int Update_ProductDetails(CompositeDataTypes myProp)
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
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@HSCode",myProp.HSCode}               
                , {"@ItemDesc",myProp.ItemDesc}    
                , {"@PkgsNmbr",myProp.PkgsNo}    
                , {"@PkgngType",myProp.PkgngType}    
                , {"@Expdetails",myProp.ExporterDetails}    
                , {"@Menudetails",myProp.ManufacturerDetails}    
                , {"@Quantity",myProp.Qty}    
                , {"@Unit",myProp.Unit}    
                , {"@Container",myProp.ContainerNo}    
                , {"@CFSLoc",myProp.CFSLocation}    
                , {"@StorageCondition",myProp.StorageCondition}   
                , {"@CountryOPM",myProp.COPM}    
                , {"@InvoiceValue",myProp.InvoiceValue}    
                , {"@ConsignmentID",myProp.ConsignmentID}    
                , {"@ItemCode",myProp.ItemCode}   
                , {"@ManfDate",myProp.ManfDate}
                , {"@BBDate",myProp.BBDate}
                 ,{"@ManfDate_Flag",myProp.ManfDate_Flag}//  Added By Nandan Rai date(27/05/2016) for update flag for Manufacturing date in month and year only flag
                , {"@ManufacturerAddress",myProp.ManufacturerAddress}
                , {"@ScientificName",myProp.ScientificName}
                , {"@DescOfAnimal",myProp.DescOfAnimal}
                , {"@InvoiceNo",myProp.InvoiceNo}
                , {"@InvoiceDate",myProp.InvoiceDate}
                , {"@PermitNo",myProp.PermitNo}
                , {"@PermitDate",myProp.PermitDate}
                , {"@ImportPermit",myProp.ImportPermit}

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
    public DataSet BindDetailsforProductInBulk(CompositeDataTypes myProp)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 5;
            string SPName = "CHA_Procedure_21";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@IECODE",myProp.IECODE}    
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindDetailsforProduct()");

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }
    public int Delete_DocumentInClarificatin(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int deleted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_21";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",myProp.ConsignmentID}    
                , {"@IECODE",myProp.IECODE}  
                , {"@docId",myProp.DocId} 
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            deleted = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return deleted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_DocumentInClarificatin");
            return deleted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    public int Update_ImporterInClarificatin(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int update = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_21";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",myProp.ConsignmentID}    
                , {"@IECODE",myProp.IECODE} 
 
                , {"@BOE",myProp.BillofEntry} 
                , {"@BOEDate",myProp.BillofEntryDate} 
                , {"@Quantity",myProp.Qty} 
                , {"@Unit",myProp.Unit} 
                , {"@CFSLoc",myProp.CFSLocation} 
                , {"@InvoiceValue",myProp.InvoiceValue} 
                , {"@Container",myProp.ContainerNo}                
              
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            update = (int)Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return update;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_DocumentInClarificatin");
            return update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public DataSet BindDetailsforProduct(CompositeDataTypes myProp)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 3;
            string SPName = "CHA_Procedure_21";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@ItemCode",myProp.ItemCode},
                {"@HSCode",myProp.HSCode},
                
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
    public DataSet ListReturnSample(string Createdby)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@Createdby",Createdby}               
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSample");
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
    public DataSet ReturnSampleProcess(string SampleID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@SampleId",SampleID}               
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ReturnSampleProcess");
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
    public int UpdateSampeCollect(string SampleId, string Remarks)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int rtnVal = 0;
        int qtype = 3;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_22";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@SampleId",SampleId},    
                {"@SamReqRemark",Remarks}
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : DeletTempDocDetails");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return rtnVal;

    }
    public DataSet ListReturnSampleSearch(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",MyProp.ConsignmentID},               
                {"@SampleId",MyProp.Sample},
                {"@BillOfEntry",MyProp.BillofEntry},
                {"@IECode",MyProp.IECODE},
                {"@Createdby",MyProp.CreatedBy}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : ListReturnSampleSearch");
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
    /// Created By vaseem on 24-12-2013
    /// </summary>
    /// <param name="strCID"></param>
    /// <param name="strItemCode"></param>
    /// <param name="strDocId"></param>
    /// <param name="strDocName"></param>
    /// <param name="strDocFile"></param>
    /// <param name="strIECode"></param>
    /// <param name="strUploadedBy"></param>
    /// <returns></returns>
    public int insert_ProductVsDocument(string strRefNo, string strItemCode, string strDocId, string strDocName, string strDocFile, string strIECode, string strUploadedBy)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 6;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConRefNo",strRefNo}
                , {"@ItemCode", strItemCode}
                , {"@DocID",strDocId}
                , {"@DocFile",strDocFile}
                , {"@DocName",strDocName}
                , {"@IECODE",strIECode}
                , {"@CreatedBy",strUploadedBy}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// By Vaseem on 24-12-2013
    /// </summary>
    /// <param name="User"></param>
    /// <param name="ConRefNo"></param>
    /// <returns></returns>
    public int Delete_TempProductDocument(string User, string ConRefNo, string stritemcode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 7;// FSSAI_CHA, 52
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo",ConRefNo}
                , {"@ItemCode",stritemcode}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// By Vaseem on 24-12-2013
    /// </summary>
    /// <param name="User"></param>
    /// <param name="ConRefNo"></param>
    /// <returns></returns>
    public int Delete_ProductDocument(string strCId, string stritemcode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 7;// FSSAI_CHA, 52
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",strCId}
                , {"@ItemCode",stritemcode}
            };
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    /// <summary>
    /// Created By vaseem on 28-12-2013
    /// </summary>
    /// <param name="strCID"></param>
    /// <param name="strItemCode"></param>
    /// <param name="strDocId"></param>
    /// <param name="strDocName"></param>
    /// <param name="strDocFile"></param>
    /// <param name="strIECode"></param>
    /// <param name="strUploadedBy"></param>
    /// <returns></returns>
    public int Update_ProductVsDocument(string strCId, string strItemCode, string strDocId, string strDocName, string strDocFile, string strIECode, string strUploadedBy)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 8;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",strCId}
                , {"@ItemCode", strItemCode}
                , {"@DocID",strDocId}
                , {"@DocFile",strDocFile}
                , {"@DocName",strDocName}
                , {"@IECODE",strIECode}
                , {"@CreatedBy",strUploadedBy}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// By : Vaseem Ahamad On 12-12-2013
    /// Modify by jitendra as on 30.05.2014
    /// </summary>
    /// <param name="strBOE"></param>
    /// <returns></returns>
    public bool CheckDuplicateBOE(string strBOE, string POE, string IGMNO, string BOEDt)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","5"},
                {"@BillOfEntry",strBOE},
                {"@PortofEntry",POE},
                {"@IGMNO",IGMNO},
                {"@BOEDt",BOEDt},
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
    /// Function Name : UpdateDocforClarificationInBulk
    /// Purpose : This function is used to insert and update the doc in case of billo entry is updated...
    /// Page Name : ..CHA\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2014
    /// Change History : ----
    /// 25/02/2014 : Comments Added By jitendra
    /// </summary>
    public int UpdateDocforClarificationInBulk(string ConsID, string DOCFile, string DocId, string DocName, string Ser_Num)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_05";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",ConsID.ToString()},
                {"@docFile",DOCFile.ToString()},
                {"@docId",DocId.ToString()},
                {"@docNm",DocName.ToString()},
                {"@Ser_Num",Ser_Num.ToString()},
                
            
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");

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
    /// <summary>
    /// Function Name :GetAppClarify
    /// Purpose : This function is used to show Consigment based clarification Details
    /// Page Name : ..CHA\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : Feb 2014
    /// Change History : ----
    /// 25/02/2014 : Comments Added By jitendra
    /// </summary>
    public DataSet GetAppClarifyByConsId(string ConignmentID, string ChaLicenseNo)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_14";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",ChaLicenseNo}
                , {"@ConsignmentID",ConignmentID}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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

    public DataSet BindPGDetailsForConsignment(string ConsId)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 8;//FSSAI_CHA, 25
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                
                , {"@ConsignmentID",ConsId.ToString()}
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

    public DataSet BindReceiptPG(string ID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 6;// FSSAI_CHA,29
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",ID.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindReceiptPG");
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
    /// Function Name : Check Payment Status
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the Merchant Transaction Log details.
    /// Page Name : ..BOBPGNET\VerifyPayment.aspx
    /// Procedure Name : CHA_Procedure_06
    /// Created by : FICS Development Team
    /// Created on : Apr 2014
    /// Change History : ----
    /// 22/04/2014 : Comments Added By jitendra
    /// </summary>

    public int DeleteMerchantLogDetails(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            int qtype = 10;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",MyProp.ConsignmentID}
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


    /// <summary>
    /// Function Name : Insert_MerchantTranLog_details
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the Merchant Transaction Log details.
    /// Page Name : ..CHA_Module\Paymentgateway.aspx
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : Apr 2014
    /// Change History : ----
    /// 04/04/2014 : Comments Added By jitendra
    /// </summary>

    public int Insert_MerchantTranLog_details(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 6;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@TransactionID",MyProp.MerchantTxnId}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@Sample",MyProp.Sample}
                , {"@ItemCode",MyProp.ItemCode}
                , {"@RetestFlag",MyProp.ReTestFlag}
             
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

    /// <summary>
    /// Function Name : Insert_SBIMerchantTranLog_details 
    /// Parameters : Multiple - Property
    /// Purpose : This function is inserting the Merchant Transaction Log details for SBI.
    /// Page Name : PG\PG_SSL1.aspx.cs
    /// Procedure Name : CHA_Procedure_07
    /// Created by : FICS Development Team
    /// Created on : MAy 2014
    /// Change History : ----
    /// 05/05/2014 : Comments Added By jitendra
    /// </summary>

    public int Insert_SBIMerchantTranLog_details(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                , {"@TransactionID",MyProp.MerchantTxnId}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@CreatedBy",MyProp.CHA_LicenceNo}
                , {"@NetAmount",MyProp.NetAmount}
                , {"@Sample",MyProp.Sample}
             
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

    /// <summary>
    /// By : jitendra kumar as On 30-05-2013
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
            string SPName = "CHA_Procedure_22";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","6"},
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
    /// Added By Jitendra as on 21.07.2014************************
    /// </summary>
    public DataSet CheckCHALicenceValidity(string LicenseNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ChaLicencse",LicenseNo.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : july 2014
    /// 
    /// Change History : Comments added by jitendra on July 2014.
    /// </summary>

    public DataSet CHAApplicationForApprovalRejection(string CHA_Lic, string status)
    {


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


    /// <summary>
    /// Function Name : CreateNewUser
    /// Parameters : Multiple - Property
    /// Purpose : This function is updating the CHA details in to Database.
    /// Page Name : ..CHA\Registration.aspx
    /// Procedure Name : CHA_Procedure_01
    /// Created by : FICS Development Team
    /// Created on : july 2014
    /// Change History : ----
    /// 24/07/2014 : Comments Added By jitendra
    /// </summary>
    public CompositeDataTypes UpdateUserProfile(CompositeDataTypes MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";//"FSSAI_CHA";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",MyInputData.CHA_LicenceNo.ToString()}
                ,{"@DateofIssue",MyInputData.DateofIssue.ToString()}
                ,{"@ValidUpto ",MyInputData.ValidUpto.ToString()}
               ,{"@IssueLocation ",MyInputData.IssueLocation.ToString()}
                ,{"@PrimaryPort ",MyInputData.PrimaryPort.ToString()}
              
                ,{"@ComapnyName ",MyInputData.ComapnyName.ToString()}
                ,{"@CHAAdd1 ",MyInputData.CHAAdd1.ToString()}
                ,{"@City ",MyInputData.City.ToString()}
                ,{"@State ",MyInputData.State.ToString()}
                ,{"@PIN ",MyInputData.PIN.ToString()}
                ,{"@Email ",MyInputData.Email.ToString()}
                ,{"@Mobile ",MyInputData.Mobile.ToString()}
                ,{"@ScanCopy ",MyInputData.ScanCopy}
               ,{"@DocsUpload",MyInputData.DocsUpload.ToString()}
                ,{"@XMLRCMC_Branch",MyInputData.XMLRCMC_Branch.ToString()}
                ,{"@XMLRCMC_Port",MyInputData.XMLRCMC_Port.ToString()}
                ,{"@SupportingDOC1 ",MyInputData.SupportingDOC1}
                ,{"@SupportingDOC2 ",MyInputData.SupportingDOC2}
                ,{"@EditID ",MyInputData.EditID}
                ,{"@CHARemarks ",MyInputData.UserRemark}

            };
            //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
            // return MyInputData;

            string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

            return MyInputData;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : CreateNewUser");
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Purpose : TO SHOW THE EDIT INORMATION BY CHA LICENSE No
    /// Created by : FICS Development Team
    /// Created on : 25 July 2014
    /// 
    /// Change History : JITENDRA : comments and try catch added
    /// In Use : YES

    /// </summary>
    public DataSet BindEditInfoDtls(string Cha_LicenseNo)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 8;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@ChaLicencse", Cha_LicenseNo.ToString()} 
             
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

    /// <summary>
    /// Purpose : TO INSERT THE EDIT INORMATION BY CHA LICENSE NO
    /// Created by : FICS Development Team
    /// Created on : 25 july 2014
    /// 
    /// Change History : JITENDRA : comments and try catch added
    /// In Use : YES

    /// </summary>
    public int InsertEditInfoDtls(string EditInfoID, string CHA_LicenseNo, string AOApproval, string ChangeRequestID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()},
                {"@EditInfoId",EditInfoID}
               ,{"@ChaLicencse", CHA_LicenseNo} 
               ,{"@AOApproval", AOApproval} 
               ,{"@ChangeRequestID",ChangeRequestID} 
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



    public int DeleteIGMDoc(string DOCID, string CONSIGNMENTID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "KachaBoe_Proc_1";
            int qtype = 10;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",CONSIGNMENTID}
                ,{"@DOCID",DOCID}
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

    //public DataSet BINDIGMDOC(string Consignmentid)
    //{

    //    cmf = new CommonFunction();
    //    objcon = new MyConnectionString();
    //    DataSet ds = new DataSet();
    //    try
    //    {
    //        string myconnection = objcon.Constring;
    //        int Querytype = 0; // for Query type i.e. parameter or SP
    //        string SPName = "KachaBoe_Proc_1";
    //        int qtype = 6;// FSSAI_CHA,29
    //        string[,] MySPValues = new string[,]
    //        {
    //              {"@Qtype",qtype.ToString()}
    //            , {"@ConsignmentID",Consignmentid}
    //        };
    //        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
    //        return ds;
    //    }
    //    catch (Exception Ex)
    //    {
    //        email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
    //        //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindReceiptPG");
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

    public int Insert_IGM_Log(string strConsignmentId, string IGM, string strDocFile, string strDocFile1, string strCreadtedBy, string IGMDate, string strRemarks)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int ret = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "KachaBoe_Proc_1";

            string[,] MySPValues = new string[,]
            {
                  {"@QType","14"}
                , {"@CId",strConsignmentId}
                , {"@IGMNO",IGM}
                , {"@DocFile",strDocFile}
                , {"@DocFile1",strDocFile1}
                , {"@CreatedBy",strCreadtedBy}            
                , {"@IGMDate",IGMDate} 
                , {"@Remarks",strRemarks} 
            };
            //ret = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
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



    /// <summary>
    /// Function Name : Bind_Port_Active
    /// Parameters : Multiple
    /// Purpose : This function is use to Bind Actice port.
    /// Page Name : ..CHA/Cha_LicenseRenewal.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 05/08/2014 : Comments Added By Jitendra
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
            string SPName = "CHA_Procedure_01";
            int qtype = 10;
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
    /// Page Name : .CHA/Cha_LicenseRenewal.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 05/08/2014 : Comments Added By jitendra
    /// </summary>
    public string Insert_Cha_Port(string Licenceno, string Portid, string ChangeRequestID)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 11;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",Licenceno.Trim()}
                ,{"@PortID",Portid.Trim()}
                ,{"@ChangeRequestID",ChangeRequestID} 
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
    /// Purpose : This function is use to Add new port for cha.
    /// Page Name : .CHA/Cha_LicenseRenewal.aspx
    /// Procedure Name : FSSAI_Support
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 05/08/2014 : Comments Added By jitendra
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
            string SPName = "CHA_Procedure_01";
            int qtype = 12;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ChaLicencse",Licenceno.Trim()}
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
    /// Added By Jitendra as on 14.08.2014************************
    /// </summary>
    public DataSet CheckCHAProfileUpdateRequest(string LicenseNo)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_01";
            int qtype = 13;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ChaLicencse",LicenseNo.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    public int InsertPayment(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 8;// FSSAI_CHA, 41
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
                , {"@PMNTType",MyProp.PType}
                , {"@PGNoM",MyProp.PGNoM}
                , {"@DDName",MyProp.DDName}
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
    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the New Appointment by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 04/08/2014 : Comments Added By Jitendra
    /// </summary>
    public int UpdateRejNewAppointment(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_18";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.UpdatedBy},
                {"@appntmntDt",myProp.AppointmentDt},
                {"@appntmntTime",myProp.AppointmntTime},
                {"@userRemark",myProp.UserRemark},
                {"@ChaLicencse",myProp.CHA_LicenceNo},
                {"@CFSLocation",myProp.CFSLocation},
                 {"@Itemcode",myProp.ItemCode}

                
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

    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the Acknowledge Appointments Rejected/NOT FIT viewed by CHA
    /// Page Name : ..CHA\Process_AckAppts_rejected.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 02/08/2014 : Comments Added By jitendra
    /// </summary>
    public int UpdateRejAckAppointments(CompositeDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_17";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@createdBy",myProp.CreatedBy},
                {"@appointmentDt",myProp.AppointmentDt},
                {"@CFSLocation",myProp.CFSLocation},
                {"@NextDayFlag",myProp.NextDay},
                {"@ItemCode",myProp.ItemCode},
                {"@AppointmentType",myProp.AppointmentType}
            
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
    /// <summary>
    /// By : Jitendra On 04-12-2014
    /// </summary>
    /// <param name="strBOE"></param>
    /// <returns></returns>
    public int CheckPayStatus(string ConsignID, string ItemCode, string RetestFlag)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_07";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","9"},
                {"@ConsignmentID",ConsignID},
                {"@ItemCode",ItemCode},
                {"@RetestFlag",RetestFlag},
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@DocIDOut");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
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

    public DataSet InsertGSTStatus(string ConsiID, string GSTNumber, string GSTHolderName, string Address)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 13;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsiID.ToString()}
                ,{"@GSTNumber",GSTNumber.ToString()}
                ,{"@GSTHolderName",GSTHolderName.ToString()}
                ,{"@GSTHolderAddress",Address.ToString()}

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


    #region     BindDetailsforTempProduct----***Aded by jitendra as on 05.01.2015****
    public DataSet BindDetailsforTempProduct(CompositeDataTypes myProp)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 9;
            string SPName = "CHA_Procedure_21";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@RefNo",myProp.ConRefNo},
                {"@ItemCode",myProp.ItemCode},
                {"@HSCode",myProp.HSCode},
                {"@INVOICE_SR_NO",myProp.INVOICE_SR_NO},
                {"@CreatedBy",myProp.CreatedBy},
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
    #endregion

    /// <summary>
    /// Function Name : UpdateTempDetails
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to Insert Temp Details of the consignment.
    /// Page Name : ..CHA\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_11
    /// Created by : FICS Development Team
    /// Created on : Jan 2015
    /// Change History : ----
    /// 09/01/2015 : Comments Added By Jitendra
    /// </summary>

    public string UpdateTempDetails(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string outputmessage = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SPk;
            string SPName = "CHA_Procedure_11";
            int qtype = 9;// FSSAI_CHA, 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ModeofEntry",MyProp.ModeofEntry}
               ,{"@PortofEntry",MyProp.PortofEntry}
               ,{"@IGMNumber",MyProp.IGMNumber}
               ,{"@Description",MyProp.Description}
               ,{"@SourceCountry",MyProp.SourceCountry}
               ,{"@TransitCountry",MyProp.TransitCountry}
               ,{"@ImportPurpose",MyProp.ImportPurpose}
               ,{"@SubImportPurpose",MyProp.SubImportPurpose}
               ,{"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
               ,{"@TotalQuantity",MyProp.TotalQuantity}
               ,{"@IECODE",MyProp.IECODE}
               ,{"@ImporterName",MyProp.ImporterName}
               ,{"@ImporterAddress",MyProp.ImporterAddress}
               ,{"@BOE",MyProp.BillofEntry}
               ,{"@BOEDate",MyProp.BillofEntryDate}
               ,{"@CreatedBy",MyProp.CreatedBy}
               ,{"@HSCode",MyProp.HSCode}               
               ,{"@Qty",MyProp.Qty}
               ,{"@ItemDesc",MyProp.ItemDesc}
               ,{"@ItemCode",MyProp.ItemCode}
               ,{"@Unit",MyProp.Unit}
               ,{"@NoofCont",MyProp.NoofContainer}
               ,{"@CFSLocation",MyProp.CFSLocation}
               ,{"@InvoiceValue",MyProp.InvoiceValue}
               //,{"@ExRate",MyProp.ExRate}
               ,{"@ApplicationType",MyProp.AppType}
               ,{"@ManufacturerDetails",MyProp.ManufacturerDetails}
               ,{"@ManufacturerAddress",MyProp.ManufacturerAddress}
               ,{"@ExporterDetails",MyProp.ExporterDetails}
               ,{"@StorageCondition",MyProp.StorageCondition}
               ,{"@XMLContainers",MyProp.xmlContainer}
               ,{"@ConRefNo",MyProp.ConRefNo}
               ,{"@reImpPurpose",MyProp.ReImpPurpose}
               ,{"@reImpReason",MyProp.ReImpReason}
               ,{"@PkgngType",MyProp.PkgngType}
               ,{"@PkgsNo",MyProp.PkgsNo}
               ,{"@CountryOPM",MyProp.COPM}
               ,{"@IsKachaBOE",MyProp.IsKachaBOE}
               ,{"@IsWithoutBOE",MyProp.IsWithoutBOE}
               ,{"@IGMDate",MyProp.IGMDate}
               ,{"@ManfDate",MyProp.ManfDate}
               ,{"@BBDate",MyProp.BBDate}
               ,{"@ManfDate_Flag",MyProp.ManfDate_Flag}//  Added By Nandan Rai date(27/05/2016) for update Manufacturing date flag for manuf. date in month and year only

                
                                  // *********Added by mansi date(30/07/2018) for Product End Usage Details
               ,{"@EndUsageType",MyProp.EndUsageType}
               ,{"@EndUsageTypeOthers",MyProp.EndUsageTypeOthers}
                  //************  End Mansi ***********************
                    ,{"@InvoiceNo",MyProp.InvoiceNo}
                    ,{"@InvoiceDate",MyProp.InvoiceDate}
                     ,{"@DescOfAnimal",MyProp.DescOfAnimal}
                      ,{"@ScientificName",MyProp.ScientificName}
                       ,{"@GrossQty",MyProp.GrossQty}
                        ,{"@ImportPermit",MyProp.ImportPermit}
                         ,{"@Permitno",MyProp.PermitNo}
                          ,{"@PermitDate",MyProp.PermitDate}
               
              
            };

            outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ProductItemCode"));
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : InsertTempDetails");
            //return MyProp;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
        return outputmessage;
    }

    public bool CheckCustomBOE(string strBOE, string POE, string IGMNO, string BOEDt, string Createdby)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","7"},
                {"@BillOfEntry",strBOE},
                {"@PortofEntry",POE},
                {"@IGMNO",IGMNO},
                {"@BOEDt",BOEDt},
                {"@Createdby",Createdby},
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

    public DataSet CheckVIFeeStatus(string ConsignmentID)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 7;
            string SPName = "CHA_Procedure_05";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",ConsignmentID},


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

    public DataSet AddVIFee(string ConsignmentID)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 8;
            string SPName = "CHA_Procedure_05";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",ConsignmentID},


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
    public DataSet UpdateVIFee(string ConsignmentID)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 9;
            string SPName = "CHA_Procedure_05";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",ConsignmentID},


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

    #region     BindIMP_Email----***Aded by jitendra as on 14.04.2015****
    public DataSet BindImporterMailID(string ConsignmentID)
    {
        email = new Email();
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            int qtype = 6;
            string SPName = "CHA_Procedure_05";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()},
                {"@ConsignmentID",ConsignmentID},
      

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
    #endregion



    // CHA Upload Documents to get Appointment // added by vishwa

    public int InsertSupportingDocs(string ConsignmentID, string CFSLocation, string DocName, string DocumentPath)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_AppSupportingDOC";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","1"},
                {"@ConsignmentID",ConsignmentID},
                {"@CFSLocation",CFSLocation},
                {"@DocName",DocName},
                 {"@DocumentPath",DocumentPath},
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@returnvalue");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    public DataSet GetSupportingDocs(string ConsignmentID, string CFSLocation)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_AppSupportingDOC";

            string[,] MySPValues = new string[,]
            {
                {"@Qtype","2"}
               ,{"@ConsignmentID",ConsignmentID}
               ,{"@CFSLocation",CFSLocation}
               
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

    public int DeleteDoc(string DocID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_AppSupportingDOC";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","3"},
                {"@DocID",DocID},
               
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@returnvalue");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int SubmitDoc(string ConsignmentID, string CFSLocation, string Remark)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_AppSupportingDOC";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","4"},
                {"@ConsignmentID",ConsignmentID},
                {"@CFSLocation",CFSLocation},
                {"@Remark",Remark},
               
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@returnvalue");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int DeleteClrDoc(string DocID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_AppSupportingDOC";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","8"},
                {"@DocID",DocID},
               
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@returnvalue");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int SubmitClrDoc(string ConsignmentID, string CFSLocation, string Remark)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_AppSupportingDOC";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","7"},
                {"@ConsignmentID",ConsignmentID},
                {"@CFSLocation",CFSLocation},
                {"@Remark",Remark},
               
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@returnvalue");
            if (rtnVal > 0)
            {
                return rtnVal;
            }
            else
            {
                return rtnVal;
            }

        }
        catch (Exception Ex)
        {
            return rtnVal;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    #region*****************Added By Jitendra as on 23.06.2015*********************//
    public DataSet BindRejectedAppForProcessSearch(CompositeDataTypes MyProp)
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
            string SPName = "CHA_Procedure_19";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@CreatedBy",MyProp.CreatedBy} 
                ,{"@ConsignmentID",MyProp.ConsignmentID} 
                ,{"@SourceC",MyProp.Country} 
                ,{"@BOE",MyProp.BOE} 
                ,{"@IECODE",MyProp.IECODE}  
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
    #endregion

    #region*****************Added By Jitendra as on 04.01.2016*********************//
    public int InsertPaymentVeriFication_Log(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 11;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@UserType",MyProp.UserType}
                ,{"@UserID",MyProp.UserID}
                ,{"@TxnNo",MyProp.TxnNo}
       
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
    #endregion

    #region*****************Added By Asad as on 04.01.2016*********************//
    //*********To update enquiry response after verification***********************//
    public int Update_PaymentVeriFication_Log(string ConID, string TxnNo, string RespMsg, string RespCode)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int Inserted = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_07";
            int qtype = 12;// FSSAI_CHA, 41
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ConsignmentID",ConID}
                ,{"@TxnNo",TxnNo}
                ,{"@TxnStatus",RespMsg}
                ,{"@ResponseCode",RespCode}
       
             };

            //cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            Inserted = Convert.ToInt32(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return Inserted;
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Update_PaymentVeriFication_Log");
            return Inserted;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    #endregion


    /// <summary>
    /// Function Name : Update_ClarifiedApplication
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to update the consignment details.
    /// Page Name : ..CHA_Module\UpdateBOE_PADR.aspx
    /// Procedure Name : CHA_Procedure_15
    /// Created by : FICS Development Team
    /// Created on : Jan 2016
    /// Change History : ----
    /// 30/01/2016 : Comments Added By jitendra
    /// </summary>
    public string Update_PADR_ClarifiedApp(CompositeDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string i = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_15";
            int qtype = 6; // FSSAI_CHA, 22
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@ApplicationType",MyProp.AppType}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@IGMDate",MyProp.IGMDate}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@AirWayBillNO",MyProp.AirWayBillNO}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                 , {"@ChaLicencse",MyProp.UserID}
                 , {"@Remark",MyProp.UserRemark}
                ,{"@XmlAppInsert",MyProp.XmlAppInsert}
                ,{"@PADRClr_Required",MyProp.PADRClr_Required}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            i = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_TempApplication");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    //******************************  Created by nandan rai date 13/01/2015 for insert speciment copy ***************************

    public int insert_Specimen_Copy(int Qtype, string DocID, string ItemCode, string DocName, string FileName, string User, string ConRefNo, string IECODE)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = Qtype;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@DocID",DocID.ToString()}
                , {"@DocName",DocName.ToString()}
                , {"@DocFile",FileName.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo", ConRefNo}
                , {"@ItemCode", ItemCode}
                ,{"@IECODE",IECODE}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_BOE_DocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    public int Delete_Specimen_Copy(string User, string ConRefNo, string docType)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 12;// FSSAI_CHA, 52
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@CreatedBy",User.ToString()}
                , {"@ConRefNo",ConRefNo}
                , {"@docType",docType}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : Delete_EO_TempDocumentDetails");
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    public int Delete_ProductVsDocuments(string strCId, string strItemCode, string strDocFile)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_11";
            int qtype = 13;// FSSAI_CHA  46;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",strCId}
                , {"@ItemCode", strItemCode}
                , {"@DocFile",strDocFile}
               

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return outputmessage;
        }
        catch (Exception Ex)
        {
            return outputmessage;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
    //***********************************  End Nandan Rai ************************************************************************************

    //***************  Added BY Nandan Rai date (01/05/2016) *******************
    public DataSet GetAutoCompleteData(string CountryCode, string ManfName)
    {
        //function to get country list : MK
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_10";
            int qtype = 6;//FSSAI_CHA, 9
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@CountryCode",CountryCode.ToString()}
                ,{"@ManufacturerDetails",ManfName.ToString()}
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
        }
    }


    public DataSet BOEUpdateFIPS(string qtype, string CHA_LicenceNo, string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_06";
            //int qtype = 11;//FSSAI_CHA, 25
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ChaLicencse",CHA_LicenceNo.ToString()}
                , {"@ConsignmentID",SearchValue.ToString()}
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
    //  End Nandan Rai
    public bool Check_DupliacteBoE_Draft(string strBOE, string POE, string IGMNO, string BOEDt)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "CHA_Procedure_22";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype","8"},
                {"@BillOfEntry",strBOE},
                {"@PortofEntry",POE},
                {"@IGMNO",IGMNO},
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

    public DataSet BindHomePageDetails()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE14";
            int qtype = 30;
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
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
        }
    }
}

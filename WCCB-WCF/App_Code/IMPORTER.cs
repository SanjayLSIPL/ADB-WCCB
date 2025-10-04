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
// NOTE: If you change the class name "IMPORTER" here, you must also update the reference to "IMPORTER" in Web.config.
public class IMPORTER : IIMPORTER
{
    MyConnectionString objcon;
    CommonFunction cmf;
    Email email;
    public void DoWork()
    {
    }



    public ImporterDataTypes CreateNewUser(ImporterDataTypes MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 1;
        string[,] MySPValues = new string[,]
                                              
       
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@IECODE",MyInputData.IECODE.ToString()}
                ,{"@DateofIssue",MyInputData.DateofIssue.ToString()}
                ,{"@ValidUpto ",MyInputData.ValidUpto.ToString()}
                ,{"@IssueLocation ",MyInputData.IssueLocation.ToString()}
                ,{"@ImporterName ",MyInputData.ImporterName.ToString()}
                ,{"@ComapnyName ",MyInputData.ComapnyName.ToString()}
                ,{"@ImpAdd1 ",MyInputData.ImpAdd1.ToString()}
                ,{"@City ",MyInputData.City.ToString()}
                ,{"@State ",MyInputData.State.ToString()}
                ,{"@PIN ",MyInputData.PIN.ToString()}
                ,{"@Email ",MyInputData.Email.ToString()}
                ,{"@Mobile ",MyInputData.Mobile.ToString()}
                ,{"@VatNo ",MyInputData.VatNo.ToString()}
                ,{"@CSTNo ",MyInputData.CSTNo.ToString()}
                ,{"@PANNo ",MyInputData.PANNo.ToString()}
                ,{"@XMLRCMC_Branch",MyInputData.XMLRCMC_Branch.ToString()}
                ,{"@Std ",MyInputData.Std_Code.ToString()}
                ,{"@TelePhone ",MyInputData.TelePhone.ToString()}
                ,{"@date_of_Estd",MyInputData.date_of_Estd.ToString()}


                ,{"@MDImporterName ",MyInputData.MDImpName.ToString()}
                ,{"@MDComapnyName ",MyInputData.MDComapnyName.ToString()}
                ,{"@MDImpAdd1 ",MyInputData.MDAddress.ToString()}
                ,{"@MDCity ",MyInputData.MDCity.ToString()}
                ,{"@MDState ",MyInputData.MDState.ToString()}
                ,{"@MDState_Code ",MyInputData.MDState_Code.ToString()}
                ,{"@MDPIN ",MyInputData.MDPIN.ToString()}
                ,{"@MDEmail ",MyInputData.MDEmail.ToString()}
                ,{"@MDMobile ",MyInputData.MDMobile.ToString()}
                ,{"@MDVatNo ",MyInputData.MDVAT.ToString()}
                ,{"@MDCSTNo ",MyInputData.MDCST.ToString()}
                ,{"@MDPANNo ",MyInputData.MDPANNo.ToString()}
                ,{"@MDStd ",MyInputData.MDStd.ToString()}
                ,{"@MDTelePhone ",MyInputData.MDTelephone.ToString()}
                ,{"@MDdate_of_Estd",MyInputData.MDDateEST.ToString()}


            };
        //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
        // return MyInputData;

        string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

        return MyInputData;
    }
    public DataSet BindStates()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
              
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;

    }


    public DataSet BindDistrict(string state)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@State_code",state}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;

    }
    public ImporterDataTypes UpdateAOPersons(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {  
                {"@Qtype",qtype.ToString()}
                ,{"@Importer_AuthPerson",MyProp.Importer_AuthPerson.ToString()}
                ,{"@Designation",MyProp.Importer_Designation.ToString()}
                ,{"@AOEmail",MyProp.AOEmail.ToString()}
                ,{"@AOMobile",MyProp.AOMobile.ToString()}
                ,{"@AOCity",MyProp.AOCity.ToString()}
               
            };
        string outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));
        //MyProp.oputmessage = RCMCNO;
        return MyProp;
    }
    public int DeleteAOPersons(string Importer_AuthPerson)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Importer_AuthPerson",Importer_AuthPerson.ToString()}
            };

        int i;
        i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }

    public bool GetIECODEExist(string iecode)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IECODE", iecode.ToString() }
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        if (ds.Tables[0].Rows.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public int UpdateImporterLoginDetails(ImporterDataTypes objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@IECODE",objFSSAI.IECODE.ToString()} 
               ,{"@IMPUserID",objFSSAI.UserID.ToString()} 
               ,{"@IMPPassword",objFSSAI.Password.ToString()} 
               ,{"@IMPPasswordOrg",objFSSAI.PasswordOrg.ToString()} 

               ,{"@SecQue",objFSSAI.SecurityQuestion} 
               ,{"@SecAns",objFSSAI.SecurityAnswer} 

              
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }

    /// <summary>
    /// Importer By Sharad
    /// </summary>
    /// <param name="IECode"></param>
    /// <returns></returns>

    public DataSet BindImporterApplicationForPayment(string IECode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IECode",IECode.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Function Name : BindImporterProfile
    /// Parameters : Single - Variables
    /// Purpose : This function is used to bind the Details of Importer.
    /// Page Name : ..Importer\ImpProfile.aspx.
    /// Procedure Name : IMPORTER_PROCEDURE_01
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindImporterProfile(string IECode)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 4;//9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IECode",IECode.ToString()}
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

    public DataSet BindReceipt(string ID)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 10;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",ID.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppOnHomePage(string IECode)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 11;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IECode",IECode.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet BindMasterDetails_forApp(string IECODE, string RefNo)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}    
                ,{"@IECODE",IECODE.ToString()} 
                ,{"@ConRefNo",RefNo}  
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetTempDetails(string IECODE, string RefNo)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 14;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@IECODE",IECODE.ToString()}    
               ,{"@ConRefNo",RefNo}           
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetDocsDetails(string IECODE, string RefNo)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 15;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@IECODE",IECODE.ToString()} 
               ,{"@ConRefNo", RefNo}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetDocsDetails_IMP(string IECODE, string RefNo,string ConsignmentID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 24;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@IECODE",IECODE.ToString()}
               ,{"@ConRefNo", RefNo}
                ,{"@ConsignmentID", ConsignmentID}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public string insert_Application(ImporterDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        string AppID;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Importer";
            int qtype = 16;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@PortofEntry",MyProp.PortofEntry}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@Description",MyProp.Description}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@ImportPurpose",MyProp.ImportPurpose}
                , {"@SubImportPurpose",MyProp.SubImportPurpose}
                , {"@ContainerNo",MyProp.ContainerNo}
                , {"@ApplicationType",MyProp.AppType}
                , {"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
                , {"@TotalQuantity ",MyProp.TotalQuantity}
                , {"@IECODE",MyProp.IECODE}
                , {"@ImporterName",MyProp.ImporterName}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@ManufacturerDetails",MyProp.ManufacturerDetails}
                , {"@ItemDesc",MyProp.ItemDesc}
                , {"@HSCode",MyProp.HSCode}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                , {"@ConRefNo",MyProp.ConRefNo}
                , {"@reImpPurpose",MyProp.ReImpPurpose}
                , {"@reImpReason",MyProp.ReImpReason}
                , {"@IsKachaBOE",MyProp.IsKachaBOE}
                , {"@BOEDocFile",MyProp.BOEDocFile}
                , {"@IGMDate",MyProp.IGMDate}

            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
            return AppID;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return AppID = "";
        }
        finally
        {
            cmf = null;
            objcon = null;

        }

    }


    public DataSet BindApplicationListForClarifation(string IECODE, string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 17;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IECODE",IECODE.ToString()}
                ,{"@ConsignmentID",SearchValue.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet BindIMPDetails(string ConsignmentID, string LicenseNo)
    {
        /// <summary>
        /// Purpose : To fetch the basic details of importer.
        /// Created by : FICS Development Team
        /// Created on : Sep 2012
        /// Change History
        /// In Use : YES
        /// Page : User Control : ImporterDet.ascx.cs
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID}     
               ,{"@IECODE",LicenseNo}               
            };

            ds = new DataSet();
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
    /// Purpose : To fetch the Issued NOC details for IMPORTER.
    /// Created by : FICS Development Team
    /// Created on : Sep 2012
    /// Change History
    /// In Use : YES
    /// Page : User Control : ImporterDet.ascx.cs
    /// </summary>
    public DataSet BindApplications_NOC_Issued(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 2;//18;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@IECODE",IECODE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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
    /// Purpose : To fetch the Rejected NOC details for IMPORTER.
    /// Created by : FICS Development Team
    /// Created on : Sep 2012
    /// Change History
    /// In Use : YES
    /// Page : User Control : ImporterDet.ascx.cs
    /// </summary>
    public DataSet BindApplications_NOC_Rejected(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 3;//19;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@IECODE",IECODE.ToString()}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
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

    public DataSet IMP_HOMEPAGE(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;

        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0;
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 5;
            string[,] MySPValues = new string[,]
        {
            {"@QType",qtype.ToString()}
           ,{"@IECODE",IECODE.ToString()}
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

    public DataSet BindApplicationStatus(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_02";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@IECODE",IECODE}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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

    public DataSet Bind_AssignedInspApplications(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_02";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@IECODE",IECODE}
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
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
    /// Function Name : insert_TempApplication
    /// Parameters : Multiple - Property
    /// Purpose : This function is used to insert the temp application.
    /// Page Name : ..Importer\NewApplication.aspx
    /// Procedure Name : CHA_Procedure_08
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    public string insert_TempApplication(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string AppID = "";
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Importer";
            int qtype = 20;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@PortofEntry",MyProp.PortofEntry}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@Description",MyProp.Description}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@ImportPurpose",MyProp.ImportPurpose}
                , {"@SubImportPurpose",MyProp.SubImportPurpose}
                , {"@CreatedBy",MyProp.IECODE}
                , {"@ContainerNo",MyProp.ContainerNo}
                , {"@ApplicationType",MyProp.AppType}
                , {"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
                , {"@TotalQuantity ",MyProp.TotalQuantity}
                , {"@IECODE",MyProp.IECODE}
                , {"@ImporterName",MyProp.ImporterName}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@ManufacturerDetails",MyProp.ManufacturerDetails}
                , {"@ItemDesc",MyProp.ItemDesc}
                , {"@HSCode",MyProp.HSCode}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                , {"@ConRefNo",MyProp.ConRefNo}
                , {"@reImpPurpose",MyProp.ReImpPurpose}
                , {"@reImpReason",MyProp.ReImpReason}
                , {"@IsKachaBOE",MyProp.IsKachaBOE}
                ,{"@IGMDate",MyProp.IGMDate}
                ,{"@ManfDate",MyProp.ManfDate}
                ,{"@BBDate",MyProp.BBDate}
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
    /// <summary>
    /// Function Name : GetDocumentDetails
    /// Parameters : UserId
    /// Purpose : This function is used to get  the  already uploded documents
    /// Page Name : ..Importer\DocBrief.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_02
    /// Created by : FICS Development Team
    /// Created on : November 2012
    /// Change History : ----
    /// 06/11/2012 : Comments Added By Saroj
    /// </summary>
    /// <returns>dataset</returns>
    public DataSet GetDocumentDetails(string UserId)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        //string AppID = "";

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_02";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
            {"@Qtype",qtype.ToString()},
            {"@userId",UserId}
            
            
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }

        catch (Exception ex)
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
    /// Function Name : GetDocumentDetails by document id wise
    /// Parameters : UserId
    /// Purpose : This function is used to get  the  already uploded documents
    /// Page Name : ..Importer\DocumentDetails.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_02
    /// Created by : FICS Development Team
    /// Created on : November 2012
    /// Change History : ----
    /// 06/11/2012 : Comments Added By Saroj
    /// </summary>
    /// <returns>dataset</returns>

    //string userId, int docId
    public DataSet GetDocumentDetails(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_02";
            //int qtype = 4;
            string[,] MySPValues = new string[,]
            {
            {"@Qtype",myProp.QType},
            {"@userId",myProp.UserID},
            {"@docId",myProp.DocId.ToString()},
            {"@conRefNo",myProp.ConRefNo},
            {"@IECODE",myProp.IECODE}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);


        }
        catch (Exception ex)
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
    /// Function Name : InsertDocDetails
    /// Parameters : UserId
    /// Purpose : This function is used insert document details
    /// Page Name : ..Importer\DocumentDetails.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_02
    /// Created by : FICS Development Team
    /// Created on : November 2012
    /// Change History : ----
    /// 06/11/2012 : Comments Added By Saroj
    /// </summary>
    /// <returns>int</returns>

    public int InsertDocDetails(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputmessage = 0;

        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_02";
            int qtype = 5;// 

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@docId",myProp.DocId.ToString()},
                {"@userId",myProp.UserID},
                {"@validFrom",myProp.ValidFrom},
                {"@validTill",myProp.ValidTill},
                {"@fileNm",myProp.FileName},
                {"@IECODE",myProp.IECODE}
                
                
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

        }
        catch (Exception ex)
        {

            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : insert_DocumentDetails");

        }

        finally
        {

            cmf = null;
            objcon = null;


        }

        return outputmessage;



    }

    /// <summary>
    /// Function Name : InsertComDocument
    /// Parameters : UserId
    /// Purpose : This function is used insert Common Document
    /// Page Name : ..Importer\DocumentList.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_03
    /// Created by : FICS Development Team
    /// Created on : November 2012
    /// Change History : ----
    /// 16/11/2012 : Comments Added By Saroj
    /// </summary>
    /// <returns>int</returns>

    public int InsertComDocument(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputVal = 0;


        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_03";

            string[,] MySPValues = new string[,]
            {
            {"@qType",myProp.QType},
            {"@ieCode",myProp.IECODE},
            {"@uploadedBy",myProp.UploadedBy},
            {"@docId",myProp.DocId.ToString()},
            {"@docNm",myProp.DocName},
            {"@docFile",myProp.DocFile},
            {"@conRefNo",myProp.ConRefNo}           
            
            };

            outputVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");

        }

        catch (Exception ex)
        {


        }

        finally
        {

            cmf = null;
            objcon = null;

        }


        return outputVal;
    }

    /// <summary>
    /// Function Name : DeleteDocument
    /// Parameters : UserId
    /// Purpose : This function is used to Delete the docuent details from ImportervsDocument Table
    /// Page Name : ..Importer\DocumentList.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_03
    /// Created by : FICS Development Team
    /// Created on : November 2012
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saroj
    /// </summary>
    /// <returns>int</returns>
    public int DeleteDocument(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputVal = 0;


        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_03";
            string[,] MySPValues = new string[,]
            {
            {"@qType",myProp.QType},
            {"@ieCode",myProp.IECODE},
            {"@uploadedBy",myProp.UploadedBy},
            {"@docId",myProp.DocId.ToString()},
            {"@docNm",myProp.DocName},
            {"@docFile",myProp.DocFile},
            {"@conRefNo",myProp.ConRefNo},
            {"@fileUploadDate",myProp.FileUploadDt},
             {"@ConsignmentID",myProp.ConsignmentID}

            };

            outputVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");
        }

        catch (Exception ex)
        {


        }

        finally
        {

            cmf = null;
            objcon = null;


        }

        return outputVal;

    }

    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to get the Acknowledge Appointments viewed by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_03
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAcknowledgeAppointments(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_03";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@iecode",myProp.IECODE}
                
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
    /// Procedure Name : IMPORTER_PROCEDURE_04
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAppointmentDtls(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@iecode",myProp.IECODE},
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
    /// Procedure Name : IMPORTER_PROCEDURE_04
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public int UpdateAckAppointments(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.CreatedBy},
                {"@CFSLocation",myProp.CFSLocation},
                {"@appntmntDt",myProp.AppointmentDt},
                {"@NextDayFlag",myProp.NextDay}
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
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the New Appointment by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_04
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public int UpdateNewAppointment(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.UpdatedBy},
                {"@appntmntDt",myProp.AppointmentDt},
                {"@appntmntTime",myProp.AppointmntTime},
                {"@userRemark",myProp.UserRemark},
                {"@ieCode",myProp.IECODE},
                {"@CFSLocation",myProp.CFSLocation}

            
                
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
    /// Function Name : GetAcknowledgedAppointments
    /// Purpose : This function is used to get the Acknowledged Appointments viewed by CHA
    /// Page Name : ..CHA\AckAppts.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_04
    /// Created by : FICS Development Team
    /// Created on : Dec 2012
    /// Change History : ----
    /// 13/12/2012 : Comments Added By Saroj
    /// </summary>
    public DataSet GetAcknowledgedAppointments(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@iecode",myProp.IECODE}
                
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
    public DataSet GetClarificationDoc(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "CHA_Procedure_03";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@UploadedBy",myProp.UploadedBy},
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
    /// Function Name : GetDocumentDetails
    /// Parameters : QType,UploadedBy,ConsignmentID,DocID
    /// Purpose : This function is used to get  the Common Document Details already Uploaded
    /// Page Name : ..Importer\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : JAN 2013
    /// Change History : ----
    /// 00/01/2013 : Comments Added By Saroj
    /// </summary>
    /// <returns>dataset</returns>
    public DataSet GetComDocDtls(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_05";
            //int qtype = 4;
            string[,] MySPValues = new string[,]
            {
            {"@Qtype",myProp.QType},
            {"@docId",myProp.DocId.ToString()},
            {"@uploadedBy",myProp.UploadedBy},            
            {"@ConsignmentID",myProp.ConsignmentID},
            {"@ieCode",myProp.IECODE}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);


        }
        catch (Exception ex)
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
    /// Function Name : InsertDocforClarification
    /// Parameters : Multiple
    /// Purpose : This function is used insert Common Document during Clarification by Importer/CHA
    /// Page Name : ..Importer\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : Jan 2013
    /// Change History : ----
    /// 16/01/2013 : Comments Added By Saroj
    /// </summary>
    /// <returns>int</returns>
    public int InsertDocforClarification(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_05";

            string[,] MySPValues = new string[,]
            {
            {"@qType",myProp.QType},
            {"@ieCode",myProp.IECODE},
            {"@uploadedBy",myProp.UploadedBy},
            {"@docId",myProp.DocId.ToString()},
            {"@docNm",myProp.DocName},
            {"@docFile",myProp.DocFile},
            {"@conRefNo",myProp.ConRefNo}           
            
            };
            outputVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");
        }

        catch (Exception ex)
        {


        }

        finally
        {

            cmf = null;
            objcon = null;

        }
        return outputVal;

    }
    /// <summary>
    /// Function Name : DeleteDocforClarification
    /// Parameters : Multiple
    /// Purpose : This function is used Delete Document during clarification by CHA/Importer
    /// Page Name : ..Importer\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : Jan 2013
    /// Change History : ----
    /// 17/01/2013 : Comments Added By Saroj
    /// </summary>
    /// <returns>int</returns>
    public int DeleteDocforClarification(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int outputVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_05";

            string[,] MySPValues = new string[,]
            {
            {"@qType",myProp.QType},
            {"@ieCode",myProp.IECODE},
            {"@uploadedBy",myProp.UploadedBy},
            {"@docId",myProp.DocId.ToString()},
            {"@docNm",myProp.DocName},
            {"@docFile",myProp.DocFile},
            {"@ConsignmentID",myProp.ConsignmentID}
            
            };
            outputVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");
        }

        catch (Exception ex)
        {


        }

        finally
        {

            cmf = null;
            objcon = null;

        }
        return outputVal;


    }
    /// <summary>
    /// Function Name : UpdateDocforClarification
    /// Purpose : This function is used to get the Acknowledged Appointments viewed by CHA
    /// Page Name : ..CHA\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_05
    /// Created by : FICS Development Team
    /// Created on : Jan 2013 2012
    /// Change History : ----
    /// 17/01/2013 : Comments Added By Saroj
    /// </summary>
    public int UpdateDocforClarification(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_05";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@docFile",myProp.DocFile},
                {"@docId",myProp.DocId.ToString()},
                {"@docNm",myProp.DocName}
                
            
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
    /// Function Name : UpdateDocforClarification
    /// Purpose : This function is used to Insert the common document details by CHA/Importer during clarification
    /// Page Name : ..CHA\Clarification.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_06
    /// Created by : FICS Development Team
    /// Created on : Jan 2013 
    /// Change History : ----
    /// 18/01/2013 : Comments Added By Saroj
    /// </summary>
    public int UpdtComDocforClarification(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_06";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@docFile",myProp.DocFile},
                {"@docId",myProp.DocId.ToString()},
                {"@IECODE",myProp.IECODE},
                {"@DocName",myProp.DocName},
                {"@CreatedBy",myProp.CreatedBy}           
          
            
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


    public DataSet BindApplications_NOC_IssuedSearch(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 6;//18;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@HSCode",MyProp.HSCode}
                ,{"@BOE",MyProp.BillofEntry}
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@SCountry",MyProp.SourceCountry}
                ,{"@IECODE",MyProp.IECODE}
             };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindApplications_NOC_IssuedSearch");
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

    public DataSet BindApplications_NOC_RejectedSearch(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_01";
            int qtype = 7;//19;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@HSCode",MyProp.HSCode}
                ,{"@BOE",MyProp.BillofEntry}
                ,{"@ConsignmentID",MyProp.ConsignmentID}
                ,{"@SCountry",MyProp.SourceCountry}
                ,{"@IECODE",MyProp.IECODE}
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function BindApplications_NOC_RejectedSearch");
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
    /// Function Name : InsertNewNocAppByImp
    /// Purpose : This function is used to Insert New NOC Application by IMPORTER
    /// Page Name : ..IMPORTER\NewApplication.aspx
    /// Procedure Name : FSSAI_Importer
    /// Created by : FICS Development Team
    /// Created on : Feb 2013 
    /// Change History : ----
    /// 21/02/2013 : Comments Added By Saroj
    /// </summary>
    public int InsertNewNocAppByImp(ImporterDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Importer";
        int qtype = 16;
        int rtnVal = 0;
        try
        {

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@PortofEntry",MyProp.PortofEntry}
                , {"@IGMNumber",MyProp.IGMNumber}
                , {"@Description",MyProp.Description}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@ImportPurpose",MyProp.ImportPurpose}
                , {"@ContainerNo",MyProp.ContainerNo}
                , {"@ApplicationType",MyProp.AppType}
                , {"@ImportPurposeDetils ",MyProp.ImportPurposeDetils}
                , {"@TotalQuantity ",MyProp.TotalQuantity}
                , {"@IECODE",MyProp.IECODE}
                , {"@ImporterName",MyProp.ImporterName}
                , {"@BOE",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@ManufacturerDetails",MyProp.ManufacturerDetails}
                , {"@ItemDesc",MyProp.ItemDesc}
                , {"@HSCode",MyProp.HSCode}
                , {"@PrefferedDateForSampling",MyProp.PrefferedDateForSampling}
                , {"@PrefferedTimeForSampling",MyProp.PrefferedTimeForSampling}
                , {"@ConRefNo",MyProp.ConRefNo}
                , {"@reImpPurpose",MyProp.ReImpPurpose}
                , {"@reImpReason",MyProp.ReImpReason}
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
        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        //string AppID = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        //return AppID;



    }
    /// <summary>
    /// Function Name : GetRectDiscrepancy
    /// Purpose : This function is used to Get the Discrepancy details occured during Visual Inspection
    /// Page Name : ..IMPORTER\RectDisc.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2013 
    /// Change History : ----
    /// 26/02/2013 : Comments Added By Saroj
    /// </summary>
    public DataSet GetRectDiscrepancy(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_06";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ieCode",myProp.IECODE},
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

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }
    /// <summary>
    /// Function Name : UpdateDiscDetails
    /// Purpose : This function is used to Update Discrepancy details by Importer
    /// Page Name : ..IMPORTER\RectDiscDetails.aspx
    /// Procedure Name : IMPORTER_PROCEDURE_06
    /// Created by : FICS Development Team
    /// Created on : Feb 2013 
    /// Change History : ----
    /// 26/02/2013 : Comments Added By Saroj
    /// </summary>
    public int UpdateDiscDetails(ImporterDataTypes myProp)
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
            string SPName = "IMPORTER_PROCEDURE_06";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ieCode",myProp.IECODE},
                {"@discDate",myProp.DiscDate},
                {"@discStatus",myProp.DiscStatus},
                {"@userRemark",myProp.UserRemark},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CFSLoc",myProp.CFSLocation},
                {"@ItemCode",myProp.ItemCode}
            
                
            };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");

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
    /// <summary>
    /// Function Name : GetRejectedApp
    /// Purpose : This function is used to get the Applications rejected by AO
    /// Page Name : ..IMPORTER\LstRejNOC.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 26/02/2013 : Comments Added By Saroj
    /// </summary>
    public DataSet GetRejectedApp(ImporterDataTypes myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_07";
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

    public DataSet GetAppForClarify(string AppID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_07";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",AppID}
                
            };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : GetAppForClarify");
            return ds = null;
        }

        finally
        {
            cmf = null;
            objcon = null;
            ds = null;
        }


    }

    public int ClearifiedByUser(ImporterDataTypes MyProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "IMPORTER_PROCEDURE_07";
        int qtype = 3;
        int rtnVal = 0;
        try
        {

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@IGMNO",MyProp.IGMNumber}
                , {"@port",MyProp.PortofEntry}
                , {"@ConDesc",MyProp.Description}
                , {"@ModeofEntry",MyProp.ModeofEntry}
                , {"@SourceCountry",MyProp.SourceCountry}
                , {"@TransitCountry",MyProp.TransitCountry}
                , {"@Importpurpose",MyProp.ImportPurpose}
                , {"@SubImportPrpse",MyProp.SubImportPurpose}
                , {"@OthersImportPurpose",MyProp.ImportPurposeDetils}
                , {"@BOE ",MyProp.BillofEntry}
                , {"@BOEDate",MyProp.BillofEntryDate}
                , {"@PfSampleDate",MyProp.PrefferedDateForSampling}
                , {"@PfSampleTime",MyProp.PrefferedTimeForSampling}  
                , {"@ReImportprpse",MyProp.ReImpPurpose}
                , {"@ReImportReasion",MyProp.ReImpReason}
                , {"@ConsignmentID ",MyProp.ConsignmentID}  
                , {"@IGMDate",MyProp.IGMDate}
                , {"@CFSLocation",MyProp.CFSLocation}
            };

            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");
        }

        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the IMPORTER-WCF function  : ClearifyByUser");

        }

        finally
        {
            cmf = null;
            objcon = null;

        }

        return rtnVal;
    }

    public DataSet ApplicationTracker(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_07";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ieCode",IECODE}
                
            };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the IMP-WCF function  : ApplicationTracker()");
            return ds = null;
        }

        finally
        {
            cmf = null;
            objcon = null;
            ds = null;
        }


    }

    /// <summary>
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the New Appointment by CHA
    /// Page Name : ..IMP\AckAppts.aspx
    /// Procedure Name : CHA_Procedure_18
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 04/08/2014 : Comments Added By Jitendra
    /// </summary>
    public int UpdateRejNewAppointment(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.UpdatedBy},
                {"@appntmntDt",myProp.AppointmentDt},
                {"@appntmntTime",myProp.AppointmntTime},
                {"@userRemark",myProp.UserRemark},
                {"@ieCode",myProp.IECODE},
                {"@CFSLocation",myProp.CFSLocation},
                 {"@ItemCode",myProp.ItemCode}

                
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
    /// Function Name : GetAcknowledgeAppointments
    /// Purpose : This function is used to update the Acknowledge Appointments Rejected/NOT FIT viewed by CHA
    /// Page Name : ..IMP\Process_AckAppts_rejected.aspx
    /// Procedure Name : CHA_Procedure_17
    /// Created by : FICS Development Team
    /// Created on : Aug 2014
    /// Change History : ----
    /// 04/08/2014 : Comments Added By jitendra
    /// </summary>
    public int UpdateRejAckAppointments(ImporterDataTypes myProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "IMPORTER_PROCEDURE_04";
            //int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@qType",myProp.QType.ToString()},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@updatedBy",myProp.CreatedBy},
               // {"@appointmentDt",myProp.AppointmentDt},
                {"@CFSLocation",myProp.CFSLocation},
                {"@NextDayFlag",myProp.NextDay},
                {"@ItemCode",myProp.ItemCode},
                {"@AppointmentType",myProp.AppointmentType}
            };
            // rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outputVal");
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
    // ********************************************   Added by Nandan Rai date(05/01/2016) for add importer of Admin ********************

    public DataSet CkeckIECODE(string IECODE)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Importer";
            int qtype = 21;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@IECODE",IECODE}
                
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
            // ds = null;
        }
        return ds;

    }
    public DataSet insert_Importer(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Importer";
            int qtype = 22;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@IECODE",MyProp.IECODE},
                {"@ComapnyName",MyProp.ComapnyName},
                {"@ImpAdd1",MyProp.ImpAdd1},
                {"@City",MyProp.City},
                {"@State",MyProp.State},
                {"@PIN",MyProp.PIN},
                {"@Email",MyProp.Email},
                {"@Mobile",MyProp.Mobile},
                {"@TelePhone",MyProp.TelePhone},
                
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
            // ds = null;
        }
        return ds;

    }
    public DataSet Bind_Importer(ImporterDataTypes MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Importer";
            int qtype = 23;
            string[,] MySPValues = new string[,]{
              {"@Qtype",qtype.ToString()},
              {"@IECODE",MyProp.IECODE},
              {"@ComapnyName",MyProp.ComapnyName},
        };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception ex)
        {

        }
        return ds;
    }

    public DataSet GetCFSLocation(string PortId)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;

        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0;
            string SPName = "FSSAI_Importer";
            int qtype = 25;
            string[,] MySPValues = new string[,]
        {
            {"@QType",qtype.ToString()}
           ,{"@portid",PortId.ToString()}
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
}

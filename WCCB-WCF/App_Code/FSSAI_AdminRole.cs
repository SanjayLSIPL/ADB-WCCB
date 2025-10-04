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
// NOTE: If you change the class name "FSSAI_AdminRole" here, you must also update the reference to "FSSAI_AdminRole" in Web.config.
public class FSSAI_AdminRole : IFSSAI_AdminRole
{
    MyConnectionString objcon;
    CommonFunction cmf;
    public void DoWork()
    {
    }

    /// <summary>
    /// Function Name : CreateNewUser
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Authorized Officer's Details.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 06/11/2012 : Comments Added By Saurabh
    /// </summary>
    public AddNew CreateNewUser(AddNew MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin1";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ID", MyInputData.ID.ToString() }
                ,{"@AOID", MyInputData.AOID.ToString() }
                ,{"@Initial", MyInputData.initial.ToString() }
                ,{"@AOName", MyInputData.AOName.ToString() }
                ,{"@Designation", MyInputData.Designation.ToString() }
                ,{"@City", MyInputData.City.ToString() }
                ,{"@StateCode", MyInputData.StateCode.ToString() }
                ,{"@Email", MyInputData.Email.ToString() }
                ,{"@Phone", MyInputData.Phone.ToString() }
                ,{"@Mobile", MyInputData.Mobile.ToString() }
                ,{"@Portid", MyInputData.Portid.ToString() }
            };

            MyInputData.Messageoutput = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

            return MyInputData;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    /// <summary>
    /// Function Name : UpdateUserLoginDetails
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Authorized Officer's UserID and Password Details.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 06/11/2012 : Comments Added By Saurabh
    /// </summary>
    public int UpdateUserLoginDetails(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin1";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@UserId",objFSSAI.UserID.ToString()} 
               ,{"@Pwd",objFSSAI.Password.ToString()} 
               ,{"@Pwdold",objFSSAI.Passwordold.ToString()} 
              
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }
    public bool GetUserExist(string UserID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@UserId", UserID.ToString() }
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

    /// <summary>
    /// Function Name : BindAllUsers
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch All Authorized Officer's Details for Edit and Activate / De-Activate.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 05/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet BindAllUsers(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin1";
            int qtype = 3;//4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",objFSSAI.AOID.ToString()}
               
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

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
    public DataSet BindAoOfficers()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
              
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;

    }

    public AddNew CreateNewInspectionUser(AddNew MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InInitial", MyInputData.Ininitial.ToString() }
                ,{"@InspOfficerName", MyInputData.InspOfficerName.ToString() }
                ,{"@InDesignation", MyInputData.InDesignation.ToString() }
                ,{"@InCity", MyInputData.InCity.ToString() }
                ,{"@InStateCode", MyInputData.InStateCode.ToString() }
                ,{"@InEmail", MyInputData.InEmail.ToString() }
                ,{"@InPhone", MyInputData.InPhone.ToString() }
                ,{"@InMobile", MyInputData.InMobile.ToString() }
                ,{"@InAO_Officer", MyInputData.InAO_Officer.ToString() }
            };

        MyInputData.Messageoutput = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

        return MyInputData;

    }

    public int UpdateInspectorLoginDetails(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@UserId",objFSSAI.UserID.ToString()} 
               ,{"@Pwd",objFSSAI.Password.ToString()} 
              
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }

    public DataSet BindAllInspectionUsers()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }

    /// <summary>
    /// Function Name : CreateNewLabUser
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Lab Details.
    /// Page Name : ..admin\Add_New_Lab.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 29/11/2012 : Comments Added By Saurabh
    /// </summary>

    public AddNew CreateNewLabUser(AddNew MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin7";
            int qtype = 2;// 9;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ID", MyInputData.ID.ToString() }
                ,{"@LabID", MyInputData.LABID.ToString() }
                ,{"@LabName", MyInputData.LabName.ToString() }
                ,{"@LabAddress", MyInputData.LabAddress.ToString() }
                ,{"@LabCity", MyInputData.LabCity.ToString() }
                ,{"@LabState", MyInputData.LabState.ToString() }
                ,{"@LabPin", MyInputData.LabPin.ToString() }
                ,{"@LabTel", MyInputData.LabTel.ToString() }
                ,{"@LabFax", MyInputData.LabFax.ToString() }
                ,{"@LabMobile", MyInputData.LabMobile.ToString() }
                ,{"@LabEmail", MyInputData.LabEmail.ToString() }
                ,{"@LabLogo", MyInputData.LabLogo.ToString() }
                ,{"@NABLLogo", MyInputData.NablLogo.ToString() }
                ,{"@NABLCertNo", MyInputData.NablCertNo.ToString() }
            };

            MyInputData.Messageoutput = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

            return MyInputData;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    /// <summary>
    /// Function Name : UpdateLabLoginDetails
    /// Parameters : No
    /// Purpose : This function is use to Insert Login Details of Lab.
    /// Page Name : ..admin\Add_New_Lab.aspx
    /// Procedure Name : FSSAI_Admin7
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 29/11/2012 : Comments Added By Saurabh
    /// </summary>
    /// 
    public int UpdateLabLoginDetails(AddNew objFSSAI)
    {
        int i = 0;
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin7";
            int qtype = 3;// 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@UserId",objFSSAI.UserID.ToString()} 
               ,{"@Pwd",objFSSAI.Password.ToString()} 
               ,{"@Pwdold",objFSSAI.Passwordold.ToString()} 
              
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindAllLabUsers
    /// Parameters : No
    /// Purpose : This function is use to get list of Laboratories with details
    /// Page Name : ..admin\Add_New_Lab.aspx
    /// Procedure Name : FSSAI_Admin7
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindAllLabUsers(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin7";
            int qtype = 1;// 11;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@LabID",objFSSAI.LABID.ToString()} 
               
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

    public DataSet GetAllInspectorsForApp()
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 12;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Master Maintainance By Sharad
    /// </summary>
    /// <param name="objFSSAI"></param>
    /// <returns></returns>

    public string ActivateDeactivateUser(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@AOID",objFSSAI.AOID.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAO = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAO;
    }

    public string UpdateUser(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 14;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@AOID", objFSSAI.AOID.ToString() }
                ,{"@initial", objFSSAI.initial.ToString() }
                ,{"@AOName", objFSSAI.AOName.ToString() }
                ,{"@Designation", objFSSAI.Designation.ToString() }
                ,{"@City", objFSSAI.City.ToString() }
                ,{"@StateCode", objFSSAI.StateCode.ToString() }
                ,{"@Email", objFSSAI.Email.ToString() }
                ,{"@Mobile", objFSSAI.Mobile.ToString() }
                ,{"@PortID", objFSSAI.Portid.ToString() }
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAO = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAO;
    }

    public string ActivateDeactivateLab(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 15;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@LabID",objFSSAI.LabID.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAOLab = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAOLab;
    }

    public string UpdateLabUser(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 16;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@LabID", objFSSAI.LABID.ToString() }
                ,{"@LabName", objFSSAI.LabName.ToString() }
                ,{"@LabAddress", objFSSAI.LabAddress.ToString() }
                ,{"@LabCity", objFSSAI.LabCity.ToString() }
                //,{"@LabState", objFSSAI.LabState.ToString() }
                //,{"@LabPin", objFSSAI.LabPin.ToString() }
                //,{"@LabTel", objFSSAI.LabTel.ToString() }
                //,{"@LabFax", objFSSAI.LabFax.ToString() }
                ,{"@LabMobile", objFSSAI.LabMobile.ToString() }
                ,{"@LabEmail", objFSSAI.LabEmail.ToString() }                
                ,{"@SelectFlag", objFSSAI.NablCertNo.ToString() }
            };

        string LabUpdate = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

        return LabUpdate;

    }


    /// <summary>
    /// Get Apps By Date 21-MAR-2011
    /// </summary>
    /// <param name="FromDT"></param>
    /// <param name="ToDT"></param>
    /// <param name="AOID"></param>
    /// <returns></returns>

    public DataSet GetApplicationByDate(string FromDT, string ToDT, string License, string chaname, string company)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 19;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@FromDT",FromDT.ToString()} 
               ,{"@ToDT",ToDT.ToString()}
               ,{"@ChaLicenseNo",License.ToString()} 
               ,{"@ChaName",chaname.ToString()}
               ,{"@Company",company.ToString()}
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApplicationForPayment(string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 20;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",SearchValue.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedNOCBySearch(string AppID, string CHA, string fromdate, string Todate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 22;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@ConsignmentID",AppID.ToString()}
                 ,{"@Company",CHA.ToString()}
                 ,{"@FromDT",fromdate.ToString()}
                 ,{"@ToDT",Todate.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppListForInspected(string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 23;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",SearchVal.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppListForInspectedView(string AppID, string FromDT, string ToDT)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 24;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()} 
               ,{"@FromDT",FromDT.ToString()}
               ,{"@ToDT",ToDT.ToString()}                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    /// <summary>
    /// Function Name : BindAppsForPaymentofLab
    /// Parameters : No
    /// Purpose : This function is use to Approval of Payment of Laboratory by Administrator.
    /// Page Name : ..admin\List_LabPaymentApproval.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 26/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindAppsForPaymentofLab()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0;// for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin6";//"FSSAI_AdminRoles";
            int qtype = 5;//46;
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

    public DataSet BindAppsDetailsForPaymentofLab(string APPID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;// for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 47;
        string[,] MySPValues = new string[,]
            {
                    {"@Qtype",qtype.ToString()}
                   ,{"@ApplicationID",APPID.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    public string UpdateLabPayment(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 48;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@XmlStatus", objFSSAI.XMLPayment}
               ,{"@Flag", objFSSAI.Flag}
               ,{"@Sample", objFSSAI.Sample}
               ,{"@User", objFSSAI.USERTYPE}
               ,{"@ApplicationID", objFSSAI.ApplicationID}
               ,{"@AmountPaid", objFSSAI.AmountPaid}
               ,{"@DDNo", objFSSAI.DDNo}
               ,{"@DDDate", objFSSAI.DDDate}
               ,{"@Bank", objFSSAI.Bank}
               ,{"@Branch", objFSSAI.Branch}

            };
        string i = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return i;
    }

    public DataSet BindAppListForNOTInspected(string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 32;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",SearchVal.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindPassedSampleListSubmittedToLabSearch(string AppID, string Prd, string Company, string FromDT, string ToDT)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 27;
        string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()} 
               ,{"@Prd",Prd.ToString()} 
               ,{"@Company",Company.ToString()} 
               ,{"@FromDT",FromDT.ToString()} 
               ,{"@ToDT",ToDT.ToString()} 
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindFailSampleListSubmittedToLabSearch(string AppID, string Prd, string Company, string FromDT, string ToDT)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 28;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()} 
               ,{"@Prd",Prd.ToString()} 
               ,{"@Company",Company.ToString()} 
               ,{"@FromDT",FromDT.ToString()} 
               ,{"@ToDT",ToDT.ToString()}                              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public string AddDoc(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 41;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@DocName", objFSSAI.Docs.ToString()}
            };

        string ADDDOC = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ADDDOC;

    }


    public string UpdateDoc(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 42;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@DocName", objFSSAI.Docs.ToString()}
                ,{"@DocID", objFSSAI.DocsID.ToString()}
            };

        string UPDATEDOC = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

        return UPDATEDOC;

    }

    public string DeleteDoc(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 43;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@DocID", objFSSAI.DocsID.ToString()}
            };

        string DELETEDOC = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

        return DELETEDOC;
    }

    public DataSet BindRejectedApplicationForNOCSearch(string AppID, string CHA, string fromdate, string Todate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 39;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@ConsignmentID",AppID.ToString()}
                 ,{"@Company",CHA.ToString()}
                 ,{"@FromDT",fromdate.ToString()}
                 ,{"@ToDT",Todate.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApplicationForPendingPayment(string SearchValue)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 31;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",SearchValue.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindAppListForNOTInspectedView(string AppID, string FromDT, string ToDT)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 33;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",AppID.ToString()} 
               ,{"@FromDT",FromDT.ToString()}
               ,{"@ToDT",ToDT.ToString()}                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public DataSet BindDocumentMaster()
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 40;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public string ActivateDeactivateInspector(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 44;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspID",objFSSAI.InspOfficerID.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactINSP = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactINSP;
    }

    public DataSet BindInspectorUser(AddNew objFSSAI)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 45;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspID",objFSSAI.InspOfficerID.ToString()}
               
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;
    }


    public DataSet GetRejectApplicationByDate(string FromDT, string ToDT, string License, string chaname, string company)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 30;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@FromDT",FromDT.ToString()} 
               ,{"@ToDT",ToDT.ToString()}
               ,{"@ChaLicenseNo",License.ToString()} 
               ,{"@ChaName",chaname.ToString()}
               ,{"@Company",company.ToString()}
              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedApplicationForNOCSearch(string AppID, string CHA, string fromdate, string Todate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 37;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@ConsignmentID",AppID.ToString()}
                 ,{"@Company",CHA.ToString()}
                 ,{"@FromDT",fromdate.ToString()}
                 ,{"@ToDT",Todate.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedNOCBySearch(string AppID, string CHA, string fromdate, string Todate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 35;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@ConsignmentID",AppID.ToString()}
                 ,{"@Company",CHA.ToString()}
                 ,{"@FromDT",fromdate.ToString()}
                 ,{"@ToDT",Todate.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    /// <summary>
    /// Function Name : BindPort
    /// Parameters : No
    /// Purpose : This function is use to Fetch PortNames.
    /// Page Name : ..admin\Port_Performance_Weekly.aspx
    /// Procedure Name : FSSAI_Admin2
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 07/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet BindPort(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : BindYear
    /// Parameters : No
    /// Purpose : This function is use to Fetch Months, Years and PortNames.
    /// Page Name : ..admin\Home.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 05/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet BindYear()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin1";
            int Qtype = 2;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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

    public DataSet BindMonths(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "FSSAI_AdminRoles";
        int Qtype = Mode;
        string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
        return ds;
    }

    public DataSet BindAPPSummary(int Mode, AddNew objFssai)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = Mode;// ;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Year",objFssai.Year.ToString()}
                ,{"@Month",objFssai.Months.ToString()}
                ,{"@Port",objFssai.Port.ToString()}
              
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        return ds;

    }


    public DataSet BindRejectedApplicationForNOC(AddNew objFssai)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 38;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@Year",objFssai.Year.ToString()}
                 ,{"@Month",objFssai.Months.ToString()}
                 ,{"@Port",objFssai.Port.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindFailSampleListSubmittedToLab(AddNew objFssai, string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 26;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",SearchVal.ToString()}
               ,{"@Year",objFssai.Year.ToString()}
               ,{"@Month",objFssai.Months.ToString()}
               ,{"@Port",objFssai.Port.ToString()}
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindRejectedNOC(AddNew objFssai)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 34;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@Year",objFssai.Year.ToString()}
                 ,{"@Month",objFssai.Months.ToString()}
                 ,{"@Port",objFssai.Port.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet RejectCHAApps(AddNew objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 29;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}                             
               ,{"@Year",objFssai.Year.ToString()}
               ,{"@Month",objFssai.Months.ToString()}
               ,{"@Port",objFssai.Port.ToString()}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindPassedSampleListSubmittedToLab(AddNew objFssai, string SearchVal)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 25;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",SearchVal.ToString()} 
               ,{"@Year",objFssai.Year.ToString()}
               ,{"@Month",objFssai.Months.ToString()}
               ,{"@Port",objFssai.Port.ToString()}
                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedApplicationForNOC(AddNew objFssai)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 36;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@Year",objFssai.Year.ToString()}
                 ,{"@Month",objFssai.Months.ToString()}
                 ,{"@Port",objFssai.Port.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedNOC(AddNew objFssai)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 21;
        string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                 ,{"@Year",objFssai.Year.ToString()}
                 ,{"@Month",objFssai.Months.ToString()}
                 ,{"@Port",objFssai.Port.ToString()}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet ApprovedCHAApps(AddNew objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 18;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}    
               ,{"@Year",objFssai.Year.ToString()}
               ,{"@Month",objFssai.Months.ToString()}
               ,{"@Port",objFssai.Port.ToString()}         
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public string UpdateUserInsp(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_AdminRoles";
        int qtype = 52;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IID", objFSSAI.InsID.ToString() }
                ,{"@InspID", objFSSAI.InspOfficerID.ToString() }
                ,{"@InspOfficerName", objFSSAI.InspOfficerName.ToString() }
                ,{"@Designation", objFSSAI.Designation.ToString() }
                ,{"@City", objFSSAI.City.ToString() }
                ,{"@Email", objFSSAI.Email.ToString() }
                ,{"@Mobile", objFSSAI.Mobile.ToString() }
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAO = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAO;
    }

    /// <summary>
    /// Function Name : BindAPPStatus
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Applications status for home page of ADMIN.
    /// Page Name : ..admin\Home.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 05/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet BindAPPStatus(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin1";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : GetWkly_Port_PerformenceReport
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Port Performance report of last 4 weeks.
    /// Page Name : ..admin\Port_Performance_Weekly.aspx
    /// Procedure Name : PORT_PERFORMANCE1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 07/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet GetWkly_Port_PerformenceReport(string Port)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int QueryType = 0;
            string SPName = "PORT_PERFORMANCE";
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

    public DataSet GetDaily_Status_Report()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int qtype = 2;// 41;
            string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()},
             //{"@SRNO", SRNO.ToString()}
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

    /// <summary>
    /// Function Name : ApprovedCHAReg
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Approved CHA's Registration Applications.
    /// Page Name : ..admin\List_Approved_CHA_Reg.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 08/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ApprovedCHAReg(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin3";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListAcceptApps
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Accepted Applications.
    /// Page Name : ..admin\List_Accepted_Apps.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 08/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListAcceptApps(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin3";
            int Qtype = 2;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListPassedSamples
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List of Passed Sample Details.
    /// Page Name : ..admin\List_Passed_Samples.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 16/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListPassedSamples(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin3";
            int Qtype = 3;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListIssuedNOC
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List of Issued NOC(s).
    /// Page Name : ..admin\List_NOC.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListIssuedNOC(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin3";
            int Qtype = 4;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : RejectedCHAReg
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Rejected CHA's Registration Applications.
    /// Page Name : ..admin\List_Rejected_CHA_Reg.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet RejectedCHAReg(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin3";
            int Qtype = 5;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListRejectApps
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Rejected Applications.
    /// Page Name : ..admin\List_Rejected_Apps.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListRejectApps(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin4";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListFailedSamples
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List of Failed Sample Details.
    /// Page Name : ..admin\List_Failed_Samples.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListFailedSamples(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin4";
            int Qtype = 2;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : ListRejectedNOC
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List of Rejected NOC(s).
    /// Page Name : ..admin\List_REJNOC.aspx
    /// Procedure Name : FSSAI_Admin3
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 19/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListRejectedNOC(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin4";
            int Qtype = 3;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
                ,{"@Port",objFSSAI.Port.ToString()}
                ,{"@Year",objFSSAI.Year.ToString()}
                ,{"@Month",objFSSAI.Months.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : BindProduct
    /// Parameters : No
    /// Purpose : This function is use to bind Products.
    /// Page Name : ..admin\.aspx
    /// Procedure Name : FSSAI_Admin2
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 08/11/2012 : Comments Added By Altaf
    /// </summary>

    public DataSet BindProduct(string Alpha)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int Qtype = 3;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@Alpha",Alpha.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : BindCategory
    /// Parameters : No
    /// Purpose : This function is use to bind Category.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin2
    /// Created by : FICS Development Team
    /// Created on : 08 Nov 2011
    /// </summary>

    public DataSet BindCategory()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int Qtype = 4;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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

    public string TempProductInsert(string[] ProductName, AddNew objProp)
    {
        string Product = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin2";
        int qtype = 5;
        for (int i = 0; i < ProductName.Length; i++)
        {
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@HSCODE",ProductName[i]}
                ,{"@SCatID",objProp.CategoryName.ToString()} 
            };

            Product = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        return Product;
    }

    public DataSet BindProductDetails(string SCatID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int Qtype = 6;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@SCatID",SCatID.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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

    public string UpdateDetails(AddNew objProp)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin2";
        int qtype = 7;

        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@HSCODE",objProp.HSCode.ToString()}
                ,{"@CategoryName",objProp.CategoryName.ToString()} 
            };

        string Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return Update;
    }

    /// <summary>
    /// Function Name : ListProductCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 20/11/2012 : Comments Added By Saurabh
    /// </summary>
    public DataSet ListProductCategory()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin4";
            int Qtype = 4;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : InsertNewProductCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 20/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string InsertNewProductCategory(AddNew objProp)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin4";
            int qtype = 5;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@CCATID",objProp.CCATID.ToString()}
                ,{"@CategoryName",objProp.CategoryName.ToString()}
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
    /// Function Name : UpdateProductCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Update Existing Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 20/11/2012 : Comments Added By Saurabh
    /// </summary>
    public int UpdateProductCategory(AddNew objFSSAI)
    {
        int i = 0;
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin5";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@CategoryName",objFSSAI.CategoryName.ToString()} 
               ,{"@CCATID",objFSSAI.CCATID.ToString()} 
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindLabParameters
    /// Parameters : No
    /// Purpose : This function is use to bind Lab Parameters.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindLabParameters(string Alpha, string SCatID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin5";
            int Qtype = 2;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@Alpha", Alpha}
               ,{"@SCatID", SCatID}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : Bind_TestParaVSCategoryDetails
    /// Parameters : No
    /// Purpose : This function is use to Fetch Lab Test Parameters Against Category.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Bind_TestParaVSCategoryDetails(string SCatID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin5";
            int Qtype = 3;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
               ,{"@SCatID",SCatID}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : Insert_TestVsCategory
    /// Parameters : No
    /// Purpose : This function is use to Insert Lab Test Parameters Against Category.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Insert_TestVsCategory(string[] TestName, string[] TestCode, string[] TestMethod, string[] StandardVal, AddNew objProp)
    {
        string TestPara = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin5";
            int qtype = 4;
            for (int i = 0; i < TestName.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@TESTID",TestName[i]}
                ,{"@TestCode",TestCode[i]}
                ,{"@TestMethod",TestMethod[i]}
                ,{"@StandardVal",StandardVal[i]}
                ,{"@SCATID",objProp.CategoryName.ToString()} 
            };

                TestPara = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            }
            return TestPara;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return TestPara;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_TestParameterDetails
    /// Parameters : No
    /// Purpose : This function is use to Update Lab Test Parameters Against Category.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Update_TestParameterDetails(AddNew objProp)
    {
        string Update = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin5";
            int qtype = 5;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@StandardVal",objProp.StandardVal.ToString()}
                ,{"@TestMethod",objProp.TestMethod.ToString()}
                ,{"@SCatID",objProp.SCatID.ToString()}
                ,{"@STID",objProp.STID.ToString()}
            };

            Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return Update;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_TestParameterDetails
    /// Parameters : No
    /// Purpose : This function is use to Update Lab Test Parameters Against Category.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Delete_TestParameterDetails(AddNew objProp)
    {
        string Update = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin5";
            int qtype = 6;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@SCatID",objProp.SCatID.ToString()}
                ,{"@STID",objProp.STID.ToString()}
            };

            Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return Update;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindLaboratories
    /// Parameters : No
    /// Purpose : This function is use to bind Laboratories.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 22/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet BindLaboratories()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin6";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : Bind_LabVSTestScope
    /// Parameters : No
    /// Purpose : This function is use to Fetch Laboratories Against Testing Scope.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 22/11/2012 : Comments Added By Saurabh
    /// </summary>

    public DataSet Bind_LabVSTestScope()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin6";
            int Qtype = 2;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : Insert_LabVsTestingScope
    /// Parameters : No
    /// Purpose : This function is use to Insert Laboratories Against Testing Scope.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Insert_LabVsTestingScope(string[] LABID, string[] Chem, string[] Bio, AddNew objProp)
    {
        string LABVSTEST = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin6";
            int qtype = 3;
            for (int i = 0; i < LABID.Length; i++)
            {
                string[,] MySPValues = new string[,]
                {
                     {"@Qtype",qtype.ToString()}
                    ,{"@LABID",LABID[i]}
                    ,{"@Chem",Chem[i]}
                    ,{"@Bio",Bio[i]}
                    ,{"@CCATID",objProp.CategoryName.ToString()} 
                };

                LABVSTEST = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            }
            return LABVSTEST;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return LABVSTEST;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_LabVsTestingScope
    /// Parameters : No
    /// Purpose : This function is use to Update Laboratories Against Testing Scope.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Update_LabVsTestingScope(AddNew objProp)
    {
        string Update = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin6";
            int qtype = 4;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@LABID",objProp.LABID.ToString()}
                ,{"@CategoryName",objProp.CategoryName.ToString()} 
                ,{"@CCATID",objProp.CCATID.ToString()} 
            };

            Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return Update;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Insert_LabVsTestingCategories
    /// Parameters : No
    /// Purpose : This function is use to Insert Laboratories Against Testing Scope.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Insert_LabVsTestingCategories(AddNew objProp)
    {
        string LABVSTEST = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin6";
            int qtype = 3;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@LABID",objProp.LABID.ToString()}
                ,{"@CCATID",objProp.CCATID.ToString()} 
            };

            LABVSTEST = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return LABVSTEST;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return LABVSTEST;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindCategoryVSLabs
    /// Parameters : No
    /// Purpose : This function is use to bind Category.
    /// Page Name : ..admin\Add_New_Lab.aspx
    /// Procedure Name : FSSAI_Admin7
    /// Created by : FICS Development Team
    /// Created on : 08 Nov 2011
    /// </summary>

    public DataSet BindCategoryVSLabs(string LABID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin7";
            int Qtype = 4;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()},
                {"@LABID",LABID.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : BindSelectedCategorytoLabs
    /// Parameters : No
    /// Purpose : This function is use to assigned categories to new lab.
    /// Page Name : ..admin\Add_New_Lab.aspx
    /// Procedure Name : FSSAI_Admin7
    /// Created by : FICS Development Team
    /// Created on : 08 Nov 2011
    /// </summary>

    public DataSet BindSelectedCategorytoLabs(string LABID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin7";
            int Qtype = 5;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()},
                {"@LABID",LABID.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : Delete_LabVsTestingCategories
    /// Parameters : No
    /// Purpose : This function is use to Insert Laboratories Against Testing Scope.
    /// Page Name : ..admin\Lab_Testing_Scope.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 21/11/2012 : Comments Added By Saurabh
    /// </summary>

    public string Delete_LabVsTestingCategories(AddNew objProp)
    {
        string LABVSTEST = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin8";
            int qtype = 1;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@LABID",objProp.LABID.ToString()}
                ,{"@CCATID",objProp.CCATID.ToString()} 
            };

            LABVSTEST = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);

            return LABVSTEST;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return LABVSTEST;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_Chem_LabVsTestingScope
    /// Parameters : No
    /// Purpose : This function is use to Update Chemical Parameter Against Testing Scope.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 03/12/2012 : Comments Added By Saurabh
    /// </summary>

    public string Update_Chem_LabVsTestingScope(AddNew objProp)
    {
        string Update = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin8";
            int qtype = 2;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@LABID",objProp.LABID.ToString()}
                ,{"@CCATID",objProp.CCATID.ToString()} 
                ,{"@Chem",objProp.Chem.ToString()} 
            };

            Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return Update;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update_Bio_LabVsTestingScope
    /// Parameters : No
    /// Purpose : This function is use to Update Biological Parameter Against Testing Scope.
    /// Page Name : ..admin\Lab_Para_Category.aspx
    /// Procedure Name : FSSAI_Admin6
    /// Created by : FICS Development Team
    /// Created on : Nov 2011   
    /// 03/12/2012 : Comments Added By Saurabh
    /// </summary>

    public string Update_Bio_LabVsTestingScope(AddNew objProp)
    {
        string Update = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin8";
            int qtype = 3;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@LABID",objProp.LABID.ToString()}
                ,{"@CCATID",objProp.CCATID.ToString()} 
                ,{"@Bio",objProp.Bio.ToString()} 
            };

            Update = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
            return Update;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return Update;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : BindTestCategory
    /// Parameters : No
    /// Purpose : This function is use to bind Category.
    /// Page Name : ..admin\Lab_para_category.aspx
    /// Procedure Name : FSSAI_Admin2
    /// Created by : FICS Development Team
    /// Created on : 08 Nov 2011
    /// </summary>

    public DataSet BindTestCategory()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin2";
            int Qtype = 8;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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

    public DataSet BindLabs(AddNew objProp)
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
            string SPName = "FSSAI_Admin8";
            int qtype = 4;
            string[,] MySPValues = new string[,]
           {                
               {"@Qtype",qtype.ToString()},
               {"@LabID",objProp.LABID.ToString()}      
           };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }

        catch (Exception Ex)
        {
            //string Msg = Ex.Message.ToString();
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

    /// <summary>
    /// Function Name : ListProductSubCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 19/02/2013 : Comments Added By tej
    /// </summary>
    public DataSet ListProductSubCategory()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin9";
            int Qtype = 1;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : InsertNewProductSubCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 19/02/2013 : Comments Added By tej
    /// </summary>

    public string InsertNewSubProductCategory(string CCATID, string CSUBCATID, string SubCategoryName)
    {
        string Category = "0";
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin9";
            int qtype = 2;

            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@CCATID",CCATID}
                ,{"@CSUBCATID",CSUBCATID}
                ,{"@SubCategoryName",SubCategoryName.ToString()}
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
    /// Function Name : UpdateProductSubCategory
    /// Parameters : Multiple
    /// Purpose : This function is use to Update Existing Product Category.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin5
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 19/02/2013 : Comments Added By tej
    /// </summary>
    public int UpdateProductSubCategory(string CCATID, string CSUBCATID, string SubCategoryName)
    {
        int i = 0;
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin9";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@SubCategoryName",SubCategoryName.ToString()} 
               ,{"@CCATID",CCATID} 
               ,{"@CSUBCATID",CSUBCATID}
            };
            i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return i;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return i;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }


    /// <summary>
    /// Function Name : ListAO_Officers
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch List of AO Officers.
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 21/02/2013 : Comments Added By tej
    /// </summary>
    public DataSet ListAO_Officers()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int QueryType = 0;
            string SPName = "FSSAI_Admin9";
            int Qtype = 4;
            string[,] MySpValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, QueryType, SPName, MySpValues);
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
    /// Function Name : BindAllUsers_Inspection
    /// Parameters : Multiple
    /// Purpose : This function is use to Bind all Inspection Officers .
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 21/02/2013 : Comments Added By tej
    /// </summary>
    public DataSet BindAllUsers_Inspection(AddNew objFSSAI)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin9";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@INID",objFSSAI.InspOfficerID.ToString()}
               
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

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
    /// Function Name : CreateNewUser_InspectionOfficer
    /// Parameters : Multiple
    /// Purpose : This function is use to Create new inspection officer .
    /// Page Name : ..admin\Add_Product_Category.aspx
    /// Procedure Name : FSSAI_Admin4
    /// Created by : FICS Development Team
    /// Created on : Feb 2013
    /// Change History : ----
    /// 22/02/2013 : Comments Added By tej
    /// </summary>

    public AddNew CreateNewUser_InspectionOfficer(AddNew MyInputData)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin10";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@ID", MyInputData.ID.ToString() }
                ,{"@INID", MyInputData.InspOfficerID.ToString() }
                ,{"@Initial", MyInputData.Ininitial.ToString() }
                ,{"@IN_Name", MyInputData.InspOfficerName.ToString() }
                ,{"@Designation", MyInputData.InDesignation.ToString() }
                ,{"@City", MyInputData.InCity.ToString() }
                ,{"@StateCode", MyInputData.InStateCode.ToString() }
                ,{"@Email", MyInputData.InEmail.ToString() }
                ,{"@Phone", MyInputData.InPhone.ToString() }
                ,{"@Mobile", MyInputData.InMobile.ToString() }
                ,{"@AOID", MyInputData.InAO_Officer.ToString() }
            };

            MyInputData.Messageoutput = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));

            return MyInputData;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

    }

    /// <summary>
    /// Function Name : UpdateUserLoginDetails of Inspection Officer
    /// Parameters : Multiple
    /// Purpose : This function is use to Insert New Authorized Officer's UserID and Password Details.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 22/02/2013 : Comments Added By Tej
    /// </summary>
    public int UpdateUserLoginDetails_InspectionOfficer(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin10";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@UserId",objFSSAI.UserID.ToString()} 
               ,{"@Pwd",objFSSAI.Password.ToString()} 
               ,{"@Pwdold",objFSSAI.Passwordold.ToString()} 
              
            };
        int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return i;
    }


    /// <summary>
    /// Function Name : ActivateDeactivateUser
    /// Parameters : Multiple
    /// Purpose : This function is use to Activate / Deactivate Inspection Officer.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 22/02/2013 : Comments Added By Tej
    /// </summary>
    public string ActivateDeactivateUser_InspOfficer(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin10";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@INID",objFSSAI.InspOfficerID.ToString()}
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAO = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAO;
    }

    /// <summary>
    /// Function Name : Update Inspection officer details
    /// Parameters : Multiple
    /// Purpose : This function is use to Activate / Deactivate Inspection Officer.
    /// Page Name : ..admin\Add_New_FSSAI_Officer.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team
    /// Created on : Feb 2011
    /// Change History : ----
    /// 22/02/2013 : Comments Added By Tej
    /// </summary>
    public string UpdateUser_InspectionOfficer(AddNew objFSSAI)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_Admin10";
        int qtype = 4;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@INID", objFSSAI.InspOfficerID.ToString() }
                ,{"@Initial", objFSSAI.Ininitial.ToString() }
                ,{"@IN_Name", objFSSAI.InspOfficerName.ToString() }
                ,{"@Designation", objFSSAI.InDesignation.ToString() }
                ,{"@City", objFSSAI.InCity.ToString() }
                ,{"@StateCode", objFSSAI.InStateCode.ToString() }
                ,{"@Email", objFSSAI.InEmail.ToString() }
                ,{"@Phone",objFSSAI.InPhone.ToString()}
                ,{"@Mobile", objFSSAI.InMobile.ToString() }
                ,{"@AOID", objFSSAI.InAO_Officer.ToString() }
            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string DeactAO = cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues);
        return DeactAO;
    }

    /// <summary>
    /// Function Name : Update Inspection officer details
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Alert Data (FIPS).
    /// Page Name : ..admin\FIPS_Set_Alerts.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team (Imtiyaz)
    /// Created on : May 2013
    /// Change History : ----
    /// </summary>
    public DataSet Fetch_alrets_inFIPS(string HSCode,string IECODE,string Cntry,string FrmDate,string ToDate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin11";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
                ,{"@HSCode", HSCode }
                ,{"@IECODE", IECODE }
                ,{"@Cntry", Cntry }
                ,{"@FrmDate", FrmDate }
                ,{"@ToDate", ToDate }
               
            };
            ds = cmf.Execute_DSSPQuery(MyConnection, Querytype, SPName, MySPValues);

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
    /// Function Name : Update Inspection officer details
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Alert Data (FIPS).
    /// Page Name : ..admin\FIPS_Set_Alerts.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team (Imtiyaz)
    /// Created on : May 2013
    /// Change History : ----
    /// </summary>
    public DataSet Fetch_CountryList()
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        DataSet ds = new DataSet();
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin11";
            int qtype = 2;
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
    /// Function Name : Update Inspection officer details
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Alert Data (FIPS).
    /// Page Name : ..admin\FIPS_Set_Alerts.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team (Imtiyaz)
    /// Created on : May 2013
    /// Change History : ----
    /// </summary>
    public string Insert_alrets_inFIPS(string HSCode, string IECODE, string Cntry, string AlType, string FrmDate, string ToDate)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin11";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
                ,{"@HSCode", HSCode }
                ,{"@IECODE", IECODE }
                ,{"@Cntry", Cntry }
                ,{"@AlType", AlType }
                ,{"@FrmDate", FrmDate }
                ,{"@ToDate", ToDate }
               
            };
            string DeactAO = cmf.Execute_InsUpScalarSPQuery(MyConnection, Querytype, SPName, MySPValues);
            return DeactAO;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return "0";
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }

    /// <summary>
    /// Function Name : Update Inspection officer details
    /// Parameters : Multiple
    /// Purpose : This function is use to Fetch Alert Data (FIPS).
    /// Page Name : ..admin\FIPS_Set_Alerts.aspx
    /// Procedure Name : FSSAI_Admin1
    /// Created by : FICS Development Team (Imtiyaz)
    /// Created on : May 2013
    /// Change History : ----
    /// </summary>
    public string Update_alrets_inFIPS(string ID, string Status)
    {

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_Admin11";
            int qtype = 4;
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
                ,{"@ID", ID }
                ,{"@Status", Status }
               
            };
            string DeactAO = cmf.Execute_InsUpScalarSPQuery(MyConnection, Querytype, SPName, MySPValues);
            return DeactAO;
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindSourceCountry()");
            return "0";
        }
        finally
        {
            cmf = null;
            objcon = null;
        }
    }
public int InsertForumDetails(AddNew ForumDtl)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        int rtnVal = 0;
        try
        {
            int Querytype = 0;
            string SPName = "AdminForum1";           
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",ForumDtl.QType.ToString()},
               {"@Topic",ForumDtl.Topic} ,
               {"@Remarks",ForumDtl.Remark} ,
               {"@FileAttach",ForumDtl.FileAttach} ,
               {"@UserId",ForumDtl.UserID},
               {"@TopicId",ForumDtl.TopicId},
               {"@CatId",ForumDtl.CCATID}
              
            };
            rtnVal = cmf.Execute_InsUpSPQuery(MyConnection, Querytype, SPName, MySPValues, "@OutputParam");           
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
        }
        return rtnVal;
    }
    public DataSet GetUniqueId()
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet  DsValues = null;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AdminForum1";
            string qType = "2";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qType}
            };           
            DsValues = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
           
        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");
           
        }
        finally
        {
            cmf = null;
            objcon = null;
        }

        return DsValues;
    }
    public DataSet GetForumDtls(AddNew ForumDtl)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet DsValues = null;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AdminForum1";          
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",ForumDtl.QType.ToString()},
                {"@TopicId",ForumDtl.TopicId}
            };
            DsValues = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }

        return DsValues;
    }
    public int UpdateForumDetails(AddNew ForumDtl)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string MyConnection = objcon.Constring;
        int rtnVal = 0;
        try
        {
            int Querytype = 0;
            string SPName = "AdminForum2";
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",ForumDtl.QType.ToString()},              
               {"@UserId",ForumDtl.UserID},
               {"@TranId",ForumDtl.TranId}
              
            };
            rtnVal = cmf.Execute_InsUpSPQuery(MyConnection, Querytype, SPName, MySPValues, "@OutputParam");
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
        }
        return rtnVal;
    }
    public DataSet SearchForumDetails(AddNew ForumDtl)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet DsValues = null;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AdminForum2";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",ForumDtl.QType.ToString()},
                {"@CatId",ForumDtl.CategoryName},
                {"@Topic",ForumDtl.Topic}
            };
            DsValues = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            //email.MailWCF("An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the CHA-WCF function  : BindStates");

        }
        finally
        {
            cmf = null;
            objcon = null;
        }

        return DsValues;
    }
}
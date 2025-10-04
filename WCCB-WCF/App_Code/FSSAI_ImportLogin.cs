using System;
using System.Collections.Generic;
using System.Collections;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using DALClassLibraryLogicsoft;
using System.Web;

// NOTE: If you change the class name "FSSAI_ImportLogin" here, you must also update the reference to "FSSAI_ImportLogin" in Web.config.
public class FSSAI_ImportLogin : IFSSAI_ImportLogin
{
    public void DoWork()
    {
    }
    /// <summary>
    /// Function Name : Chart
    /// Parameters : AOID
    /// Purpose : This function is fetching data for the chart on AO's home page, New NOC applications.
    /// Page Name : ..AO/MyHome.aspx
    /// Procedure Name : AO_PROCEDURE_1
    /// Created by : FICS Development Team
    /// Created on : July 2012
    /// Change History : ----
    /// 27/08/2012 : Comments Added By Parul
    /// 27/08/2012 : Try catch Block added in the following function.
    /// 
    /// </summary>
    public DataSet Chart(string AOID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_PROCEDURE_1";// FICS_REDESIGNED

            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@AOID",AOID} 
   
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail(TXEmail, "An Exception Occourred in CHA-WCF Layer.", Ex.StackTrace.ToString());
            //email.SendSMS(TXMobile, "A transport level Error has occurreUpdateUserPasswordd in FICS while executing the CHA-WCF function  : CreateNewUser");
            ds = null;
            return ds;
        }
        finally
        {

        }

    }
    public DataSet ValidateUser(string UserID, string Pwd)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        string HashingPwd = Pwd.Remove(Pwd.Length - 3);
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 1;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@UserID",UserID} 
               ,{"@Pwd",HashingPwd}                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }



    public DataSet BindUser(string UserType, string UniqueID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        string[,] MySPValues = new string[,]
            {
               {"@qtype",UserType} 
               ,{"@UniqueID",UniqueID}               
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetUserMenu(string UserType)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
                ,{"@UserType",UserType}
                
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public string ChangePassword(ICSLoginProperty obj)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";

        string[,] MySPValues = new string[,]
            {
                {"@qtype", "ChangePWD"}
                ,{"@UserID",obj.UserID}
                ,{"@UniqueID",obj.UniqueID}
                ,{"@Pwd",obj.Password}
                ,{"@OldPwd",obj.OldPassword}
                ,{"@PasswordOrg",obj.PasswordOrg}
                
            };

        DataSet ds = new DataSet();

        string Message = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Message;
    }

    public DataSet BindQuestion()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        string myconnection = objcon.Constring;
        try
        {
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "ForgotPassword";

            string[,] MySPValues = new string[,]
            {
                {"@qtype", "1"}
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

    public bool ValidateSecurityQuestion(string UID, string Question, string Answer)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        bool flag = true;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ForgotPassword";

        string[,] MySPValues = new string[,]
            {
                {"@qtype", "2"}
                ,{"@UserID", UID}
                ,{"@Question", Question}
                ,{"@Answer", Answer}
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        if (ds.Tables[0].Rows.Count > 0)
            flag = true;
        else
            flag = false;
        return flag;
    }



    public int UpdateUserPassword(string UID, string Password, string PasswordOrg)
    {
        string HPassword = Password.Remove(Password.Length - 3);
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "ForgotPassword";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@UserID",UID.ToString()}
                ,{"@Password",HPassword.ToString()}
                ,{"@PasswordOrg",PasswordOrg.ToString()}
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }

    public int EmailLog(string Email, string Subject, string Message, string status, string Error)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@Email",Email}
                ,{"@Subject",Subject}
                ,{"@Message",Message}
                ,{"@Status",status}
                ,{"@ErrorMsg",Error}
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }
    public int SMSLog(string Mobile, string Message, string Status, string Error)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 9;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@Mobile",Mobile}
                ,{"@Message",Message}
                ,{"@Status",Status}
                ,{"@ErrorMsg",Error}
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }

    public int IPtrack(string user, string time, string ip, string status, string Mac)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IP",ip}
                ,{"@USERNAME",user}
                ,{"@LOGINDATETIME",time}
                ,{"@LOGINSTATUS",status}
                ,{"@MacID",Mac}
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }
    public int IPtrackUp(string user, string ip, string time)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 6;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@IP",ip}
                ,{"@USERNAME",user}
                ,{"@LOGINDATETIME",time}
               
               
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }

    public DataSet GetLastLogin(string UserID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
               {"@qtype",qtype.ToString()} 
               ,{"@UserID",UserID.ToString()} 
                       
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public int ErrorLog(string PageName, string MethodName, string ExceptionMsg, string UserType)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 10;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@PageID",PageName}
                ,{"@MethodName",MethodName}
                ,{"@ExceptionMsg",ExceptionMsg}
                ,{"@UserType",UserType}
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }
    public DataSet ChartForRegistration(string portID)
    {
        // Function to retrieve the list of Applications waiting for Approval of AO. 
        // This function has been used on page: AO/CHA_ApplicationForApproval.aspx in subfunction named: BindRcacAppForApproval().
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE4";
        int qtype = 6;// 2, Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
              
            };

        ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet GetUserDetailsforchangePassword(string ID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        Email email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "FSSAI_ICS_Login";
            int qtype = 12;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()}, 
                {"@UniqueID",ID}                           
            };

            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in INSPECTION OFFICER-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the ImportLogins-WCF function GetUserDetailsforchangePassword");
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

    public DataSet ChartPreceesed_VS_Pending(string portID)
    {
        // Function to retrieve the list of Applications waiting for Approval of AO. 
        // This function has been used on page: AO/CHA_ApplicationForApproval.aspx in subfunction named: BindRcacAppForApproval().
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AO_PROCEDURE10";
        int qtype = 10;// 2, Auth_Officer
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@PortID",portID.ToString()} 
              
            };

        ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }




    public DataSet Consignment_ScoreResult(string ConID, string sourcecountry, string hscode, string Iecode, string Portcode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();


        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",ConID.ToString()},
                {"@SourceCountry",sourcecountry.ToString()},
                {"@HSCode",hscode.ToString()},
                {"@IECode",Iecode},
                {"@portcode",Portcode}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;


    }

    public string Consignment_InsertScorecard(string ConID, string hscode, string FicsScore, string freqSamePortIndia, string freqinOtherportIndia, string TestFailCurrImp, string TestFailOtherImp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "Scorecardgeneration";
        int qtype = 4;
        string[,] MySPValues = new string[,]
                {
                    {"@Qtype",qtype.ToString()},           
                    {"@ConsignmentID",ConID.ToString()},
                    {"@FicsScore",FicsScore},
                    {"@HSCode",hscode.ToString()},                  
                    {"@freqSamePortIndia",freqSamePortIndia},
                    {"@freqinOtherportIndia",freqinOtherportIndia},
                     {"@TestFailCurrImp",TestFailCurrImp},
                     {"@TestFailOtherImp",TestFailOtherImp},
                        

                };

        string aa = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return aa;
    }

    public DataSet GetNewConsignmentsHSCODE(string conid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FIPS_Algorithm";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},

                {"@ConsignmentID",conid},
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet Consignment_AllreadyScoreGenerated(string ConID, string hscode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",ConID.ToString()},               
                 {"@HSCode",hscode.ToString()},
                 
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindProductForConsignmentScorecard(string ConID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FIPS_Algorithm";
        int qtype = 14;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",ConID.ToString()},
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    public DataSet ScoreCardStatus()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 5;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
              
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    public string Update_ScoreCardStatus(string ScoreStatus)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "Scorecardgeneration";
        int qtype = 6;
        string[,] MySPValues = new string[,]
                {
                    {"@Qtype",qtype.ToString()},
                    {"@ScoreStatus",ScoreStatus.ToString()},                                         

                };

        string aa = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return aa;
    }

    public string Consignment_SamplingRequired(string ConID, string hscode, string Iecode, string SourceCountry)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();


        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 7;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConID",ConID.ToString()},               
                {"@HSCode",hscode.ToString()},
                {"@IECode",Iecode},
                {"@SourceCountry",SourceCountry},
               
            };

        string aa = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return aa;
    }

    public DataSet LastFiveTestRecord(string ConID, string hscode, string Iecode, string SourceCountry)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConID",ConID.ToString()},
               {"@HSCode",hscode},
                {"@IECode",Iecode},
                {"@SourceCountry",SourceCountry},
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }
    public DataSet GethelpDeskCount(string ModuleName, string UserId, string PortId)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "GetHelpDeskDetails";
        int qtype = 1;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@UserId",UserId},
                {"@Module",ModuleName},
                {"@PortId",PortId},                

            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

        //SELECT COUNT(*) FROM HELPDESK_FICS_2014..HelpDesk_Details WHERE ActionRequiredBy ='Authorized officer' AND LoginID ='anilmehta'
        //SELECT COUNT(*) FROM HELPDESK_FICS_2014..HelpDesk_Details WHERE ActionRequiredBy ='Operator' AND LoginID ='AAAFP0495QCH002'

    }

    public int SMSCount(string SMSFlag)//SMS COunter (Added on 15 Jan 2016)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        int qtype = 13;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@SMSFlag",SMSFlag}
                
            };
        int outputmessage = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
        return outputmessage;
    }

    #region ==================Added By Jitendra as on 25.02.2016============================

    public DataSet GetFIPS_RecommDetails(string ConID, string hscode, string Iecode, string Manf, string CoO)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Scorecardgeneration";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()},
                {"@ConID",ConID.ToString()},
                {"@HSCode",hscode},
                {"@IECode",Iecode},
                {"@Manf",Manf},
                {"@CoO",CoO},
            };
        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;

    }

    #endregion

    public DataSet BindSuperAdmin(string UserType, string UniqueID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "FSSAI_ICS_Login";
        string[,] MySPValues = new string[,]
            {
               {"@qtype",UserType}
               ,{"@UniqueID",UniqueID}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
}



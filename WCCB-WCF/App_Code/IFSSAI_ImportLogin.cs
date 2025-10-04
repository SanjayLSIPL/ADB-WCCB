using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: If you change the interface name "IFSSAI_ImportLogin" here, you must also update the reference to "IFSSAI_ImportLogin" in Web.config.
[ServiceContract]
public interface IFSSAI_ImportLogin
{
    /// <summary>
    /// Code Prepared By Manoj to calculate risk score for inbound consignments
    /// </summary>
    /// Starts Here
    [OperationContract]
    DataSet Consignment_ScoreResult(string ConsignmentID, string sourcecountry, string hscode, string Iecode, string Portcode);

    [OperationContract]
    string Consignment_InsertScorecard(string ConID, string hscode, string FicsScore, string freqSamePortIndia, string freqinOtherportIndia, string TestFailCurrImp, string TestFailOtherImp);

    [OperationContract]
    DataSet GetNewConsignmentsHSCODE(string conid);

    [OperationContract]
    DataSet Consignment_AllreadyScoreGenerated(string ConID, string hscode);

    [OperationContract]
    DataSet BindProductForConsignmentScorecard(string ConID);


    [OperationContract]
    DataSet ScoreCardStatus();

    [OperationContract]
    string Update_ScoreCardStatus(string ScoreStatus);


    //Ends here
    [OperationContract]
    void DoWork();
    [OperationContract]
    DataSet Chart(string AOID);
    [OperationContract]
    DataSet ValidateUser(string UserID, string Pwd);

    [OperationContract]
    DataSet BindUser(string UserType, string UniqueID);

    [OperationContract]
    DataSet GetUserMenu(string UserType);

    [OperationContract]
    string ChangePassword(ICSLoginProperty obj);

    [OperationContract]
    DataSet BindQuestion();

    [OperationContract]
    int ErrorLog(string PageName, string MethodName, string ExceptionMsg, string UserType);

    [OperationContract]
    bool ValidateSecurityQuestion(string UID, string Question, string Answer);

    [OperationContract]
    int UpdateUserPassword(string UID, string Password, string PasswordOrg);

    [OperationContract]
    int IPtrack(string user, string time, string ip, string status, string mac);
    [OperationContract]
    int IPtrackUp(string user, string ip, string time);

    [OperationContract]
    DataSet GetLastLogin(string UserID);

    [OperationContract]
    int EmailLog(string Email, string Subject, string Message, string status, string Error);

    [OperationContract]
    int SMSLog(string Mobile, string Message, string Status, string Error);

    [OperationContract]
    DataSet ChartForRegistration(string portID);

    [OperationContract]
    DataSet ChartPreceesed_VS_Pending(string portID);

    [OperationContract]
    DataSet GetUserDetailsforchangePassword(string ID);

    [OperationContract]
    string Consignment_SamplingRequired(string ConID, string hscode, string Iecode, string SourceCountry);

    [OperationContract]
    DataSet LastFiveTestRecord(string ConID, string hscode, string Iecode, string SourceCountry);

    [OperationContract]
    DataSet GethelpDeskCount(string ModuleName, string UserId,string PortId);


    [OperationContract]
    int SMSCount(string SMSFlag);

    //**************Added By Jitendra as 25.02.2016*****************************************************//
    [OperationContract]
    DataSet GetFIPS_RecommDetails(string ConID, string hscode, string Iecode, string Manf, string CoO);
    //*********************End***************************************************************************//
    [OperationContract]
    DataSet BindSuperAdmin(string UserType, string UniqueID);
}
[DataContract]
public class ICSLoginProperty
{

    private string _PasswordOrg;
    [DataMember]
    public string PasswordOrg
    {
        get { return _PasswordOrg; }
        set { _PasswordOrg = value; }
    }

    private string _UserID;
    [DataMember]
    public string UserID
    {
        get { return _UserID; }
        set { _UserID = value; }
    }

    private string _Pwd;
    [DataMember]
    public string Password
    {
        get { return _Pwd; }
        set { _Pwd = value; }
    }

    private string _UniqueID;
    [DataMember]
    public string UniqueID
    {
        get { return _UniqueID; }
        set { _UniqueID = value; }
    }

    private string _OldPwd;
    [DataMember]
    public string OldPassword
    {
        get { return _OldPwd; }
        set { _OldPwd = value; }
    }
}


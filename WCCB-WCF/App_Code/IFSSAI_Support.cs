using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using DALClassLibraryLogicsoft;

// NOTE: If you change the interface name "IFSSAI_Support" here, you must also update the reference to "IFSSAI_Support" in Web.config.
[ServiceContract]
public interface IFSSAI_Support
{
    [OperationContract]
    DataSet Search_CHA_List(string Licenceno);

    [OperationContract]
    DataSet Search_IMPORTER_List(string IECODE);

    [OperationContract]
    DataSet Bind_CHA_Single(string Licenceno);

    [OperationContract]
    DataSet Bind_Port_Active();

    [OperationContract]
    string Insert_Cha_Port(string Licenceno, string Portid);

    [OperationContract]
    string Delete_Cha_Port(string Licenceno, string portid);

    [OperationContract]
    string Update_Cha_Master_Contact(string Licenceno, string email, string phone, string phonestd, string fax, string faxstd, string mobile);

    [OperationContract]
    string Update_Cha_password(string Licenceno, string Password, string PasswordOld);

    [OperationContract]
    DataSet Bind_Importer_Single(string IECODE);

    [OperationContract]
    string Update_Importer_Contact(string Iecode, string email, string phone, string stdphone, string mobile);

    [OperationContract]
    DataSet Search(string ConsignmentID, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA);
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
    [OperationContract]
    DataSet Bind_Importer_Security(string IECODE);

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2014
    /// 
    /// Change History : Comments added by JITENDRA on Feb,2014.
    /// </summary>
    [OperationContract]
    int UpdateBasicConsigmentDetail(string ConsID, string IGMNo, string ConDetails, string BOENo, string BOED, string IECODE, string CFSLocation, string ContainerNo, string Country, string USERID, string EditDetails);
    //By Jitendra as On 10-02-2014
    [OperationContract]
    int Update_PartialProductDetails(FSSAISupportProperty myProp);

    /// <summary>
    /// Purpose : 
    /// Created by : FICS Development Team
    /// Created on : Feb 2014
    /// 
    /// Change History : Comments added by JITENDRA on Feb,2014.
    /// </summary>
    [OperationContract]
   // bool CheckDuplicateBOEByConsID(string strBOE, string ConsigmentID);
    bool CheckDuplicateBOEByConsID(string strBOE, string ConsigmentID, string IGMNo, string PortID, string BOEDt);
    //**********Added by Jitendra as on 02.09.2014******//
      [OperationContract]
    DataSet GetCFSByConsID(string ConsignmentID);
      [OperationContract]
      string Update_CFSLocation(string ConsID, string ExTCFS, string CFS, string USERID, string EditDetails);
    //**********************************************//

    //**********Added by Jitendra as on 03.09.2014******//
    [OperationContract]
    DataSet GetProducts(string ConsignmentID);
    [OperationContract]
    DataSet BindDetailsforProduct(FSSAISupportProperty myProp);
    [OperationContract]
    int Update_ProductDetails(FSSAISupportProperty myProp);
    [OperationContract]
    DataSet BindAppDetailsForCHAConsignment(string ConignmentID);
    [OperationContract]
    DataSet BindSourceCountry();
//**********************************************//
    // **********************************  Add by nandan Rai date 04/11/2015//************************************
    [OperationContract]
    DataSet Re_Assign(string ConignmentID, string cfslocation);
    [OperationContract]
    DataSet BindDuplicateBoe(string Cons);
    [OperationContract]
    int InsertDuplicateBOE(string CONS, string BOENO, string BOEDATE, string IGMNO, string PORTID, string DuplicateBOE);
    // **********************************  End Nandan Rai//************************************

}
    


/// <summary>
/// Purpose : 
/// Created by : FICS Development Team
/// Created on : Feb 2014
/// 
/// Change History : Comments added by JITENDRA on Feb,2014.
/// </summary>
    [DataContract]
public class FSSAISupportProperty
    {

        private string _ConDetails;
        [DataMember]
        public string ConDetailsendra
        {
            get { return _ConDetails; }
            set { _ConDetails = value; }

        }
  
        private string _IGMNo;
        [DataMember]
        public string IGMNo
        {
            get { return _IGMNo; }
            set { _IGMNo = value; }

        }

      private string _BOENo;
        [DataMember]
        public string BOENo
        {
            get { return _BOENo; }
            set { _BOENo = value; }

        }

       private string _ContainerNo;
        [DataMember]
        public string ContainerNo
        {
            get { return _ContainerNo; }
            set { _ContainerNo = value; }

        }
        private string _CFSLocation;
        [DataMember]
        public string CFSLocation
        {
            get { return _CFSLocation; }
            set { _CFSLocation = value; }
        }
        private string _ItemDesc;
        [DataMember]
        public string ItemDesc
        {
            get { return _ItemDesc; }
            set { _ItemDesc = value; }
        }
        private string _ConsignmentID;
        [DataMember]
        public string ConsignmentID
        {
            get { return _ConsignmentID; }
            set { _ConsignmentID = value; }
        }
        private string _InvoiceValue;
        [DataMember]
        public string InvoiceValue
        {
            get { return _InvoiceValue; }
            set { _InvoiceValue = value; }
        }
        private string _Qty;
        [DataMember]
        public string Qty
        {
            get { return _Qty; }
            set { _Qty = value; }
        }


        private string _ItemCode;

        [DataMember]
        public string ItemCode
        {
            //function to get country list : MK
            get { return _ItemCode; }
            set { _ItemCode = value; }
        }
        //*******Added By Jitendra as on 03.09.2014******//
        private string _HSCode;
        [DataMember]
        public string HSCode
        {
            get { return _HSCode; }
            set { _HSCode = value; }
        }

        private string _COPM;
        [DataMember]
        public string COPM
        {
            get { return _COPM; }
            set { _COPM = value; }
        }


        private string _EXTContainerNo;
        [DataMember]
        public string EXTContainerNo
        {
            get { return _EXTContainerNo; }
            set { _EXTContainerNo = value; }
        }


        private string _SplitConNo;
        [DataMember]
        public string SplitConNo
        {
            get { return _SplitConNo; }
            set { _SplitConNo = value; }
        }

        private string _UserID;
        [DataMember]
        public string UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        private string _EditDetails;
        [DataMember]
        public string EditDetails
        {
            get { return _EditDetails; }
            set { _EditDetails = value; }
        }
        //
    }


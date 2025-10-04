using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IShortPayment" in both code and config file together.
[ServiceContract]
public interface IShortPayment
{
	[OperationContract]
	void DoWork();

    [OperationContract]
    DataSet BindApplicationForPayment(string CHA_LicenceNo, string SearchValue);

    [OperationContract]
    DataSet BindPGDetailsForShortPayment(string Location);

    [OperationContract]
    int Insert_TranLog_SP(CompositeDataTypes_SP MyProp);

   [OperationContract]
    int InsertPayment_SP(CompositeDataTypes_SP MyProp);

   [OperationContract]
   DataSet VerifyShortPayment(string Location, string LicenceNo);
}

[DataContract]
public class CompositeDataTypes_SP
{
    [DataMember]
    public string xmlData { get; set; }

    [DataMember]
    public string MerchantTxnId { get; set; }

    [DataMember]
    public string CHA_LicenceNo { get; set; }

    [DataMember]
    public string NetAmount { get; set; }

    [DataMember]
    public string Location { get; set; }

    private string _TxnRefID;
    [DataMember]
    public string TxnRefID
    {
        get { return _TxnRefID; }
        set { _TxnRefID = value; }
    }

    private string _TxnNo;
    [DataMember]
    public string TxnNo
    {
        get { return _TxnNo; }
        set { _TxnNo = value; }
    }

    private string _TxnResponseCode;
    [DataMember]
    public string TxnResponseCode
    {
        get { return _TxnResponseCode; }
        set { _TxnResponseCode = value; }
    }

    private string _TxnStatus;
    [DataMember]
    public string TxnStatus
    {
        get { return _TxnStatus; }
        set { _TxnStatus = value; }
    }

    private string _UserID;
    [DataMember]
    public string UserID
    {
        get { return _UserID; }
        set { _UserID = value; }
    }

    private string _AdjustedAmount;
    [DataMember]
    public string AdjustedAmount
    {
        get { return _AdjustedAmount; }
        set { _AdjustedAmount = value; }
    }

    private string _PGNo;

    [DataMember]
    public string PGNo
    {
        //function to get country list : MK
        get { return _PGNo; }
        set { _PGNo = value; }
    }

   
    private string _Payment;

    [DataMember]
    public string Payment
    {
        //function to get country list : MK
        get { return _Payment; }
        set { _Payment = value; }
    }
    private string _UserType;
    [DataMember]
    public string UserType
    {
        get { return _UserType; }
        set { _UserType = value; }
    }

    
}

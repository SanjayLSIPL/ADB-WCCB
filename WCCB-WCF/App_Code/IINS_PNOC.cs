using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IINS_PNOC" in both code and config file together.
[ServiceContract]
public interface IINS_PNOC
{
    [OperationContract]
    DataSet BindSampleListForPrintPNOC(CompositeDataTypesPNOC myProp);
    [OperationContract]
    DataSet BindSampleListForPrintPNOCSearch(CompositeDataTypesPNOC myProp);
    [OperationContract]
    int IssuePNOC(string ConsID, string HSCode, string BillofEntry, string NOCBy, string ItemCode);
    [OperationContract]
    DataSet BindPNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode);
    [OperationContract]
    DataSet BindGeneratedPNOCSearch(CompositeDataTypesPNOC myProp);
    [OperationContract]
    DataSet CheckPNOCStatus(CompositeDataTypesPNOC myProp);
}
[DataContract]
public class CompositeDataTypesPNOC
{
    private string _ConsignmentID;
    [DataMember]
    public string ConsignmentID
    {

        get { return _ConsignmentID; }
        set { _ConsignmentID = value; }
    }
    private string _AppliedBy;
    [DataMember]
    public string AppliedBy
    {

        get { return _AppliedBy; }
        set { _AppliedBy = value; }

    }
    private string _InspOfficerID;
    [DataMember]
    public string InspOfficerID
    {

        get { return _InspOfficerID; }
        set { _InspOfficerID = value; }
    }
    private string _SampleID;
    [DataMember]
    public string SampleID
    {

        get { return _SampleID; }
        set { _SampleID = value; }
    }
    private string _BOE;
    [DataMember]
    public string BillofEntry
    {

        get { return _BOE; }
        set { _BOE = value; }
    }
    private string _AOID;
    [DataMember]
    public string AOID
    {
        get { return _AOID; }
        set { _AOID = value; }
    }




}

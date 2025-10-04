using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IAO_HomeSearch" in both code and config file together.
[ServiceContract]
public interface IAO_HomeSearch
{
	[OperationContract]
	void DoWork();

    [OperationContract]
    DataSet AOSearch(string QType, string ConsignmentID, string Sampleid, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string Port, string NOC,string ContainerID);
}

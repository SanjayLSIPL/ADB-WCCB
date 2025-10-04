using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: If you change the interface name "ICustoms" here, you must also update the reference to "ICustoms" in Web.config.
[ServiceContract]
public interface ICustoms
{
	[OperationContract]
	void DoWork();

    [OperationContract]
    DataSet GetNOCList(string Portid, string BOE, string BOEDT);

    [OperationContract]
    DataSet GetNOCByBOE(string Portid, string BOE, string PNOCNo);

    [OperationContract]
    DataSet GetNOC1List(string Portid, string BOE);

    [OperationContract]
    DataSet GetNOC2List(string Portid, string BOE);

    [OperationContract]
    DataSet GetRECENTList(string Portid);

    [OperationContract]
    DataSet GetNOCPList(string Portid, string BOE);
    
    /// <summary>
    /// Created By vaseem On 03-12-2013o
    /// </summary>
    /// <param name="strPortId"></param>
    /// <param name="strNocNo"></param>
    /// <returns></returns>
    [OperationContract]
    DataSet GetNOCByNOCNO(string strPortId, string strNocNo);
    /// <summary>
    /// by vaseem on 05-12-2013
    /// </summary>
    /// <param name="strPortId"></param>
    /// <returns></returns>
    [OperationContract]
    DataSet GetAllAppByPortId(string strPortId);

    [OperationContract]
    DataSet CheckApplicationStatus(string Cid, string HSCode, string ItemCode);
}

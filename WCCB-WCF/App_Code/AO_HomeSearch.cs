using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using DALClassLibraryLogicsoft;
using System.Data;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "AO_HomeSearch" in code, svc and config file together.
public class AO_HomeSearch : IAO_HomeSearch
{
    CommonFunction cmf = new CommonFunction();
    MyConnectionString objcon = new MyConnectionString();
    Email email;
	public void DoWork()
	{
	}
    public DataSet AOSearch(string QType, string ConsignmentID, string Sampleid, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string Port, string NOC,string ContainerID)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AO_HomeSearchNEW";
            // int QType = 1;
            string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@ConsignmentID",ConsignmentID},
               {"@sampleId",Sampleid},
               {"@IECode",IECode},
               {"@IMPName",ImpName},
               {"@Country",Country},
               {"@Product",Product},
               {"@HSCode",HSCode},
               {"@BOE",BOE},
               {"@CHAName",CHA},
               {"@Port", Port},
               {"@NOCNo", NOC},
               {"@ContainerID", ContainerID}
           };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            string Msg = Ex.Message.ToString();
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return ds = null;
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
}

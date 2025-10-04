using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

// NOTE: If you change the interface name "IEmail" here, you must also update the reference to "IEmail" in Web.config.
[ServiceContract]
public interface IEmail
{
	[OperationContract]
	void DoWork();
    [OperationContract]
    bool Mail(string ToEmailID, string subject, string message);
    [OperationContract]
    bool MailWCF(string subject, string message);
    [OperationContract]
    bool SendSMS(string Mobileno, string textmessage);
    [OperationContract]
    bool SendSMSWCF(string textmessage);
}

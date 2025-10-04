using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using AdminReport;
using CHA;
using FSSAI_AdminRole;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using InspectionOfficer;
using Laboratory;
using IMPORTER;
using ReTest;
using Customs;
using FSSAI_Support;
using Email;
using INS_PNOC;


/// <summary>
/// Summary description for CommonFunctions
/// </summary>
public class CommonFunctions
{
	public CommonFunctions()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    
 
    public void WCFProxyHandlingContracts(ref AdminReportClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close(); 
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref CHAClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref FSSAI_AdminRoleClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref FSSAI_ImportLoginClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref FSSAI_OfficerClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref IMPORTERClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref InspectionOfficerClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref LaboratoryClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref ReTestClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    public void WCFProxyHandlingContracts(ref CustomsClient  Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }
    //Below Two function Added by Bhanu.
    public void WCFProxyHandlingContracts(ref FSSAI_SupportClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }

    public void WCFProxyHandlingContracts(ref EmailClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }

    public void WCFProxyHandlingContracts(ref INS_PNOCClient Proxy)
    {
        try
        {
            if (Proxy.State != CommunicationState.Closed && Proxy.State != CommunicationState.Faulted)
            {
                Proxy.Close();
            }
            else
            {
                Proxy.Abort();
            }
        }
        catch (CommunicationException)
        {
            Proxy.Abort();
            throw;
        }
    }

}

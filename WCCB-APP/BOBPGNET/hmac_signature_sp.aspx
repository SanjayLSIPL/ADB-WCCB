<%@ Page Language="C#" AutoEventWireup="true" %>

<%
string key = Session["Seckey"].ToString();
string merchantId = Request["merchantId"];
string orderAmount = Request["orderAmount"];
string merchantTxnId = Request["merchantTxnId"];
string currency = Request["currency"];
%>

<%//----Added By Jitendra as o 25/04/2014-----------// %>

<%
    //ReTestClient retestclient = new ReTestClient();
    ShortPayment.ShortPaymentClient client = new ShortPayment.ShortPaymentClient();
    ShortPayment.CompositeDataTypes_SP myprop = new ShortPayment.CompositeDataTypes_SP();
    FSSAI_ImportLogin.FSSAI_ImportLoginClient LGN = new FSSAI_ImportLogin.FSSAI_ImportLoginClient();
    CommonFunctions CF = new CommonFunctions();
    //ReTestProperties a = new ReTestProperties();

try {
%>
<%
    myprop.MerchantTxnId = Request["merchantTxnId"] == null ? "" : Request["merchantTxnId"].ToString();
    //myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
    //myprop.CHA_LicenceNo = Session["USERNAME"] == null ? "" : Session["USERNAME"].ToString().Replace("'", "''");
     if (Session["USERTYPE"].ToString() == "CHA")
        myprop.CHA_LicenceNo = Session["LicenseNo"] == null ? "" : Session["LicenseNo"].ToString().Replace("'", "''");
    else
        myprop.CHA_LicenceNo = Session["USERNAME"] == null ? "" : Session["USERNAME"].ToString().Replace("'", "''");
    myprop.NetAmount = Session["AmountBOB_SP"] == null ? "" : Session["AmountBOB_SP"].ToString();
    myprop.Location = Session["SP_Location"] == null ? "" : Session["SP_Location"].ToString();
    myprop.xmlData = Session["SP_Sample"].ToString(); 
    //myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString();
    //myprop.ItemCode = Session["Item"] == null ? "" : Session["Item"].ToString();
    //myprop.ReTestFlag = Session["ReTest"] == null ? "" : Session["ReTest"].ToString();
    client.Open();
    int Status = client.Insert_TranLog_SP(myprop);
    client.Close();
%>
<%
}
catch (Exception Ex)
{
    string PageName = System.IO.Path.GetFileName(Request.Path);
    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    string ssn =Session["USERTYPE"]==null?"": Session["USERTYPE"].ToString();
    string MassageST = Ex.Message + " On " + Ex.StackTrace;
    LGN.Open();
    int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    LGN.Close();
    Response.Redirect("~/logout.aspx");
		
}
%>
<%
finally
{
   // CF.WCFProxyHandlingContracts(ref client);
    //CF.WCFProxyHandlingContracts(ref LGN);
}
%>

<%//------------------------------------------------------------// %>

<%
string data = merchantId + orderAmount + merchantTxnId + currency;
try {
%>
<%= CitrusPay.MerchantKit.Infrastructure.CitrusPaySignatureRequestor.GenerateHMAC(data, key)%>
<%
}catch(Exception e){
		
}
%>







 

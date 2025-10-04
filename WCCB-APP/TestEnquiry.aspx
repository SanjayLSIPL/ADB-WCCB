<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TestEnquiry.aspx.cs" Inherits="CHA_TestEnquiry" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html;CHARSET=iso-8859-1" />
    <title>Transaction Inquiry Details</title>
</head>
<body>
    <%
        string secretkey = "f84519368f543036e41a3efd5fa280a162fb949d"; //Need to change with your Secret Key
        string accesskey = "HTHCYY7I9FTSOYRBS7OR"; //Need to change with your Access Key
        string merchantTxnId = "2015050000034020150602143437"; //Need to change with your Merchant Txn ID

        CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = secretkey;
        System.Collections.Generic.IDictionary<string, object> enquiryData = new System.Collections.Generic.Dictionary<string, object>();
        enquiryData.Add("merchantAccessKey", accesskey);
        enquiryData.Add("transactionId", merchantTxnId);

        CitrusPay.MerchantKit.Services.CitrusPayEnquiryService enquiryService =
                                             new CitrusPay.MerchantKit.Services.CitrusPayEnquiryService();
        CitrusPay.MerchantKit.Entities.EnquiryCollection enquiryResult =
                                             enquiryService.Create(enquiryData);

        System.Diagnostics.Debug.WriteLine("PGSearchResponse received from payment gateway:" + enquiryResult.RespMsg);

        System.Collections.Generic.List<CitrusPay.MerchantKit.Entities.Enquiry> enqList = enquiryResult.Enquiry;
        if (enqList != null && enqList.Count != 0)
        {
    %>
    <div>
        <h3>Transaction History for Merchant Txn ID : <% Response.Write(merchantTxnId); %></h3>
        <ul>
            <%
            foreach (CitrusPay.MerchantKit.Entities.Enquiry enquiry in enqList)
            {				 
            %>
            <li>
                <div>
                    Response Code: <%
                Response.Write(enquiry.RespCode);
                    %>
                </div>
                <div>
                    Response Message: <%
                Response.Write(enquiry.RespMsg);
                    %>
                </div>
                <div>
                    Txn Id: <%
                Response.Write(enquiry.TxnId == null ? "" : enquiry.TxnId);
                    %>
                </div>
                <div>
                    PG Txn Id: <%
                Response.Write(enquiry.PgTxnId == null ? "" : enquiry.PgTxnId);
                    %>
                </div>
                <div>
                    Auth Id Code: <%
                Response.Write(enquiry.AuthIdCode == null ? "" : enquiry.AuthIdCode);
                    %>
                </div>
                <div>
                    Issuer Ref. No.: <%
                Response.Write(enquiry.RRN == null ? "" : enquiry.RRN);
                    %>
                </div>
                <div>
                    Txn Amount: <%
                Response.Write(enquiry.Amount == null ? "" : enquiry.Amount);
                    %>
                </div>
                <div>
                    Txn Type: <%
                Response.Write(enquiry.TxnType == null ? "" : enquiry.TxnType);
                    %>
                </div>
                <div>
                    Txn Date: <%
                Response.Write(enquiry.TxnDateTime == null ? "" : enquiry.TxnDateTime.Substring(0, 10));
                    %>
                </div>
            </li>
            <%
            }
            %>
        </ul>
    </div>
    <%
        }
        else
        {	
    %>
    <div>
        <%
            Response.Write(enquiryResult.RespCode);
        %>
    </div>
    <div>
        <%
            Response.Write(enquiryResult.RespMsg);
        %>
    </div>
    <%	
        }
    %>
</body>
</html>
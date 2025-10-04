<%@ Page Language="C#" AutoEventWireup="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="Server">
    <meta http-equiv="Content-Type" content="text/html;CHARSET=iso-8859-1">
    <title>Transaction Details Search</title>
    <link href="css/default.css" rel="stylesheet" type="text/css">
</head>
<body>
    <div id="page-header">
        <div class="page-wrap">
            <div class="logo-wrapper">
                <a href="/citruspay-admin-site/">
                    <img height="32" width="81" src="images/logo_citrus.png" alt="Citrus" />
                </a>
            </div>
        </div>
    </div>
    <div id="page-client-logo">
        &#160;</div>
    <div id="page-wrapper">
        <div class="box-white">
            <div class="page-content">
                <form name="frmSearch">
                <input type="hidden" name="actionchanged" value="">
                <div>
                    <h2>
                        Transaction Details Search</h2>
                </div>
                <div>
                    <ul class="form-wrapper add-merchant clearfix">
                        <li class="clearfix">
                            <label>
                                Merchant Access Key :</label>
                            <input type="text" name="MerchantID" size="20" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Txn Start Date:</label>
                            <input type="text" name="txtStartDate" size="20" class="text" maxlength="64" value="">&#160;(Please
                            enter date in YYYYMMDD format only)</li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Txn End Date:</label>
                            <input type="text" name="txtEndDate" size="20" class="text" maxlength="64" value="">&#160;(Please
                            enter date in YYYYMMDD format only. Txn End Date should be within one month of start
                            date)</li>
                        <li>
                            <label width="125px;">
                                &nbsp;</label>
                            <input type="button" class="btn-orange" name="btnSub" value="Search" onclick="JavaScript:onClk_Submit();"></li>
                    </ul>
                </div>
                </form>
                <%
                    if (String.Compare("Submit", Request["actionchanged"]) == 0)
                    {
                        //String key = "a071ad4f6cf52cf1bebcd9405601d41adf61e23e";
                        String key = "465869452badbc483ea96605dedfa7c3a4b06c09";
                        CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = key;
                        System.Collections.Generic.IDictionary<string, object> transactionSearchData = new System.Collections.Generic.Dictionary<string, object>(); ;
                        string merchantId = Request["MerchantID"];
                        string txnStartDate = Request["txtStartDate"];
                        string txnEndDate = Request["txtEndDate"];
                        transactionSearchData.Add("OUBUELUKL0KCOKV8HX9S", merchantId);
                        transactionSearchData.Add("txnStartDate", txnStartDate);
                        transactionSearchData.Add("txnEndDate", txnEndDate);
                        transactionSearchData.Add("bankName", "ABC BANK");

                        CitrusPay.MerchantKit.Services.CitrusPayTransactionSearchService transactionSearchService =
                                                new CitrusPay.MerchantKit.Services.CitrusPayTransactionSearchService();
                        CitrusPay.MerchantKit.Entities.TransactionSearchCollection trans =
                                                transactionSearchService.Create(transactionSearchData);

                        System.Diagnostics.Debug.WriteLine("Response Code: " + trans.RespCode);
                        System.Diagnostics.Debug.WriteLine("Response Message : " + trans.RespMsg);
                        int count = trans.Transaction == null ? 0 : trans.Transaction.Count;
                        System.Diagnostics.Debug.WriteLine("No of Transactions : " + count);
                %>
                <div>
                    <div>
                        <h3>
                            Transaction List</h3>
                        <ul class="tbl-wrapper clearfix" id="chkoutPageUserPramList">
                            <li class="tbl-header">
                                <div class="tbl-col col-11">
                                    Response Code</div>
                                <div class="tbl-col col-4">
                                    Response Message</div>
                                <div class="tbl-col col-4">
                                   Merchant Txn Id</div>
                                <div class="tbl-col col-4">
                                    Txn Id</div>
                                <div class="tbl-col col-4">
                                    Epg Txn Id</div>
                                <div class="tbl-col col-5">
                                    AuthIdCode:</div>
                                <div class="tbl-col col-3">
                                    Issuer Ref. No.</div>
                                <div class="tbl-col col-7">
                                    TxnType</div>
                                <div class="tbl-col col-11">
                                    Amount</div>
                                <div class="tbl-col col-7">
                                    Date</div>
                            </li>
                            <%
                        if (trans.Transaction != null && trans.Transaction.Count != 0)
                        {
                            foreach (CitrusPay.MerchantKit.Entities.TransactionSearch transaction in trans.Transaction)
                            {
                            %>
                            <li>
                                <div class="tbl-col col-11">
                                    <%
                                            Response.Write(transaction.RespCode);
                                    %>
                                </div>
                                <div class="tbl-col col-4">
                                    <%
                                            Response.Write(transaction.RespMsg == null ? "" : transaction.RespMsg);
                                    %>
                                </div>
                                <div class="tbl-col col-4">
                                    <%
                                        Response.Write(transaction.MerchantTxnId == null ? "" : transaction.MerchantTxnId);
                                    %>
                                </div>
                                <div class="tbl-col col-4">
                                    <%
                                            Response.Write(transaction.TxnId == null ? "" : transaction.TxnId);
                                    %>
                                </div>
                                <div class="tbl-col col-4">
                                    <%
                                            Response.Write(transaction.PgTxnId == null ? "" : transaction.PgTxnId);
                                    %>
                                </div>
                                <div class="tbl-col col-5">
                                    <%
                                            Response.Write(transaction.AuthIdCode == null ? "" : transaction.AuthIdCode);
                                    %>
                                </div>
                                <div class="tbl-col col-3">
                                    <%
                                            Response.Write(transaction.RRN == null ? "" : transaction.RRN);
                                    %>
                                </div>
                                <div class="tbl-col col-7">
                                    <%
                                            Response.Write(transaction.TxnType == null ? "" : transaction.TxnType);
                                    %>
                                </div>
                                <div class="tbl-col col-11">
                                    <%
                                            Response.Write(transaction.Amount == null ? "" : transaction.Amount);
                                    %>
                                </div>
                                <div class="tbl-col col-7">
                                    <%
                                            Response.Write(transaction.TxnDateTime == null
                                                                ? ""
                                                                : transaction.TxnDateTime.Substring(0, 10));
                                    %>
                                </div>
                            </li>
                            <%
                                        }
                                }
                                else
                                {
                            %>
                            <div class="tbl-col col-11">
                                <%
                                        Response.Write(trans.RespCode);	
                                %>
                            </div>
                            <div class="tbl-col col-2">
                                <%
                                        Response.Write(trans.RespMsg == null ? "" : trans.RespMsg);
                                %>
                            </div>
                            <%
										
                                    }
                            %>
                        </ul>
                    </div>
                    <%
                    }
                    %>
                    <script language="javascript">
                        function onClk_Submit() {

                            document.frmSearch.actionchanged.value = "Submit";
                            document.frmSearch.method = "POST";
                            document.frmSearch.submit();

                        }
                    </script>
                    <!-- end content -->
                </div>
            </div>
        </div>
    </div>
    <div style="padding-left: 800px; padding-bottom: 20px; padding-top: 20px;">
        <div>
            Copyrights © 2012 Citrus.</div>
    </div>
</body>
</html>

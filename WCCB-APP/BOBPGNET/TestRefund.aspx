<%@ Page Language="C#" AutoEventWireup="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html;CHARSET=iso-8859-1">
    <title>Refund</title>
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
                <!-- content goes here -->
                <form name="frmRelated">
                <input type="hidden" name="actionchanged" value="">
                <div>
                    <h2>
                        Refund</h2>
                </div>
                <div>
                    <ul class="form-wrapper add-merchant clearfix">
                        <li class="clearfix">
                            <label width="125px;">
                                Merchant Access Key :</label>
                            <input type="text" name="MerchantID" size="16" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Merchant Txn ID:</label>
                            <input type="text" name="MerchantTxnID" size="64" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Root Sys Ref No :</label>
                            <input type="text" name="RootSysRefNum" size="64" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Root RRN No :</label>
                            <input type="text" name="RootPRefNum" size="64" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Root Auth Code:</label>
                            <input type="text" name="RootAuthID" size="64" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter Curr Code :</label>
                            <input type="text" name="CurrCode" size="64" class="text" maxlength="64" value="INR"></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Enter the Amount:</label>
                            <input type="text" name="Amount" size="64" class="text" maxlength="64" value=""></li>
                        <li class="clearfix">
                            <label width="125px;">
                                Message Type:</label><label>Refund</label>
                            <input type="hidden" name="MessageType" id="MessageType" value="R" />
                        </li>
                        <li>
                            <label width="125px;">
                                &nbsp;</label>
                            <input type="button" class="btn-orange" name="btnSub" value="Submit" onclick="JavaScript:onClk_Submit();"></li>
                    </ul>
                </div>
                </form>
                <%
                    if (String.Compare("Submit", Request["actionchanged"]) == 0)
                    {
                        string key = "465869452badbc483ea96605dedfa7c3a4b06c09";
                        CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = key;
                        System.Collections.Generic.IDictionary<string, object> refundData = new System.Collections.Generic.Dictionary<string, object>(); 
                        refundData.Add("merchantAccessKey", Request["MerchantID"]);
                        refundData.Add("transactionId", Request["MerchantTxnID"]);
                        refundData.Add("pgTxnId", Request["RootSysRefNum"]);
                        refundData.Add("RRN", Request["RootPRefNum"]);
                        refundData.Add("authIdCode", Request["RootAuthID"]);
                        refundData.Add("currencyCode", Request["CurrCode"]);
                        refundData.Add("txnType", Request["MessageType"]);
                        refundData.Add("amount", Request["Amount"]);
                        refundData.Add("bankName", "ABC BANK");
                        CitrusPay.MerchantKit.Services.CitrusPayRefundService refundService = new CitrusPay.MerchantKit.Services.CitrusPayRefundService();
                        CitrusPay.MerchantKit.Entities.Refund refund = refundService.Create(refundData);
                %>
                <div>
                    <h3>
                        Transaction Refund Response</h3>
                    <ul class="tbl-wrapper clearfix" id="chkoutPageUserPramList">
						<li class="tbl-header">
							<div class="tbl-col col-1">Response Code</div>
							<div class="tbl-col col-2">Response Message</div>
							<div class="tbl-col col-3">Txn Id</div>
							<div class="tbl-col col-4">Epg Txn Id</div>
							<div class="tbl-col col-5">AuthIdCode:</div>
							<div class="tbl-col col-6">Issuer Ref. No.</div>
							<div class="tbl-col col-7">Txn Amount</div>
						</li>

						<li>
							<div class="tbl-col col-1">
								<%
										Response.Write(refund.RespCode);
									%>
							</div>
							<div class="tbl-col col-2">
								<%
										Response.Write(refund.RespMsg);
									%>
							</div>
							<div class="tbl-col col-3">
								<%
										Response.Write(refund.TxnId == null ? "" : refund.TxnId);
									%>
							</div>
							<div class="tbl-col col-4">
								<%
										Response.Write(refund.PgTxnId == null ? "" : refund.PgTxnId);
									%>
							</div>
							<div class="tbl-col col-5">
								<%
										Response.Write(refund.AuthIdCode == null ? "" : refund.AuthIdCode);
									%>
							</div>
							<div class="tbl-col col-6">
								<%
										Response.Write(refund.RRN == null ? "" : refund.RRN);
									%>
							</div>
							<div class="tbl-col col-7">
								<%
										Response.Write(refund.Amount == null ? "" : refund.Amount);
								%>
							</div>
						</li>
					</ul>
                </div>
                <%
                        }
                %>
                <script language="javascript">
                    function onClk_Submit() {

                        var mrtId = document.frmRelated.MerchantID.value;
                        var mrtTxnId = document.frmRelated.MerchantTxnID.value;
                        var TxnRefNo = document.frmRelated.RootSysRefNum.value;
                        var prevTxnRefNo = document.frmRelated.RootPRefNum.value;
                        var authId = document.frmRelated.RootAuthID.value;
                        var currcode = document.frmRelated.CurrCode.value;
                        var amt = document.frmRelated.Amount.value;

                        if (mrtId.length > 0 && mrtTxnId.length > 0
									&& TxnRefNo.length > 0
									&& prevTxnRefNo.length > 0
									&& authId.length > 0 && currcode.length > 0
									&& amt.length > 0) {

                            document.frmRelated.actionchanged.value = "Submit";
                            document.frmRelated.method = "POST";
                            document.frmRelated.submit();
                        } else {
                            alert("field is mandatory");
                            return;
                        }
                    }
                </script>
                <!-- end content -->
            </div>
        </div>
    </div>
    <div style="padding-left: 800px; padding-bottom: 20px; padding-top: 20px;">
        <div>
            Copyrights © 2012 Citrus.</div>
    </div>
</body>
</html>

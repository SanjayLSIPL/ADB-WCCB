<%@ Page Language="C#" AutoEventWireup="true"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html;CHARSET=iso-8859-1">
    <title>Transaction</title>
</head>
<body bgcolor="">
    <br>
    <%
        string key = "465869452badbc483ea96605dedfa7c3a4b06c09";
        CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = key;

        System.Collections.Generic.IDictionary<string, object> motoData = new System.Collections.Generic.Dictionary<string, object>(); 

        CitrusPay.MerchantKit.Entities.Card card = new CitrusPay.MerchantKit.Entities.Card();
        card.paymentMode = CitrusPay.MerchantKit.Entities.PaymentMode.NET_BANKING.ToString();

        //for credit card
        /*card.cardHolderName = "Avinash";
        card.cardNumber = "4335900000120054";
        //VISA for Visa Card MC for Master Card
        card.cardType = "VISA";
        card.cvvNumber = "111";
        card.expiryMonth = "12";
        card.expiryYear = "2015";
        card.paymentMode = CitrusPay.MerchantKit.Entities.PaymentMode.CREDIT_CARD.ToString();*/

        //for debit card
        /*card.cardHolderName = "Avinash";
        card.cardNumber = "4335900000120054";
        //VISA for Visa Card MC for Master Card
        card.cardType = "VISA"; 
        card.cvvNumber = "111";
        card.expiryMonth = "12";
        card.expiryYear = "2015"; 
        card.paymentMode = CitrusPay.MerchantKit.Entities.PaymentMode.DEBIT_CARD.ToString();*/

        CitrusPay.MerchantKit.Entities.Address address = new CitrusPay.MerchantKit.Entities.Address();
        address.addressCity = "PUNE";
        address.addressCountry = "India";
        address.addressState = "MH";
        address.addressStreet1 = "Test";
        address.addressStreet2 = "Test";
        address.addressZip = "411045";

        CitrusPay.MerchantKit.Entities.Customer cust = new CitrusPay.MerchantKit.Entities.Customer();
        cust.email = "test@test.com";
        cust.firstName = "Test";
        cust.lastName = "Test";
        cust.phoneNumber = "1234567890";

        motoData.Add("merchantAccessKey", "LIKH2H7VOL3S94O169WS");
        motoData.Add("bankName", "ICICI BANK");
		/*params.put("issuerCode", "ISS003"); */
        motoData.Add("transactionId", "11229900");
        motoData.Add("amount", "1250");
        motoData.Add("returnUrl", "http://localhost:64401/ICS/TestMotoResponse.aspx");

        motoData.Add("card", card);
        motoData.Add("customer", cust);
        motoData.Add("add", address);

        /* If any custom parameters has been defined, value can be passed by putting it in a dictionary
           where key for the dictionary is the name of the custom parameter and value will be the actual
           value.
           motoData.Add("custom param name", param value);
        */

        CitrusPay.MerchantKit.Services.CitrusPayTransactionService txtService =
                                        new CitrusPay.MerchantKit.Services.CitrusPayTransactionService();
        CitrusPay.MerchantKit.Entities.Transaction txn = txtService.Create(motoData);

        //resp code 200 OK
		if (String.Compare(txn.RespCode, "200") == 0 && txn.RedirectURL != null)
       // if (txn.RedirectURL != null)
        {
            String strRedirectionURL = txn.RedirectURL;
            System.Diagnostics.Debug.WriteLine("redirect url" + strRedirectionURL);
            Response.Redirect(strRedirectionURL);
            return;
        }
        else if (String.Compare(txn.RespCode, "400") == 0 || String.Compare(txn.RespCode, "401") == 0)
        { //resp code 400 BAD Request
            System.Diagnostics.Debug.WriteLine(txn.RespMsg);
            Response.Redirect("http://localhost:64401/ICS/TestMotoResponse.aspx?TxMsg=" + txn.RespMsg + "&TxStatus=FAIL" + "&TxId=" + txn.TransactionId);
            return;
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Error encountered");
        }
    %>
</body>
</html>

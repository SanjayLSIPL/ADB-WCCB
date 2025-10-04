<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/PaymentMaster.master" AutoEventWireup="true"
    CodeFile="PaymentGateway_SP.aspx.cs" Inherits="ShortPayment_PaymentGateway" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
           <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script type="text/javascript">
        function CheckPayStatus() {

            var ValConsID = document.getElementById('<%= hdnConID.ClientID %>').value;
            var ItemCode = document.getElementById('<%= hdnItemCode.ClientID %>').value;
            var ReTestFlag = document.getElementById('<%= hdnRetestFlag.ClientID %>').value;
            $.ajax({
                type: "POST",
                url: "PaymentGateway.aspx/CheckPayStatus",
                data: JSON.stringify({ ConsID: ValConsID, Itemcode: ItemCode, RetestFlag: ReTestFlag }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == '1') {
                        alert("This application has already been processed for the Payment. Please wait till the system completes the ongoing transaction.");

                    }
                    else if (msg.d == '2') {
                        alert("Payment has already been made for this application.");

                    }
                    else {
                        generateHMAC();
                    }
                }
            });
        }
        var reqObj = null;
        function generateHMAC() {
            //alert('hi');
            var merchantURLPart = document.getElementById('<%= hdnURL.ClientID %>').value;
           // alert(merchantURLPart);
            var vanityURLPart = "";
           
            if (window.XMLHttpRequest) {
                reqObj = new XMLHttpRequest();
            } else {
                reqObj = new ActiveXObject("Microsoft.XMLHTTP");
            }
            if (merchantURLPart.lastIndexOf("/") != -1) {
                vanityURLPart = merchantURLPart.substring(merchantURLPart.lastIndexOf("/") + 1)
            }
            //alert(vanityURLPart);
            var merchantTxnId = document.getElementById("merchantTxnId").value;
            var orderAmount = document.getElementById("orderAmount").value;
            var currency = document.getElementById("currency").value;
            var param = "merchantId=" + vanityURLPart + "&orderAmount=" + orderAmount
                + "&merchantTxnId=" + merchantTxnId + "&currency=" + currency;
            //alert(param);
            reqObj.onreadystatechange = process;
            reqObj.open("POST", "../BOBPGNET/hmac_signature_sp.aspx?" + param, false);
            reqObj.send(null);
            /*alert('merchantid-->' + vanityURLPart);
            alert('orderAmount-->' + orderAmount);
            alert('merchantTxnId-->' + merchantTxnId);*/
        }
        function process() {
            if (reqObj.readyState == 4) {
                document.getElementById("secSignature").value = reqObj.responseText;

                submitForm();
            }
        }

        function submitForm() {
            document.aspnetForm.action = document.getElementById('<%= hdnURL.ClientID %>').value; 
            document.aspnetForm.method = 'POST';
            document.aspnetForm.submit();
        }
    </script>
    <br /><br />
    <table width="100%" align="center" style="vertical-align: middle; height: 100%;"
        cellpadding="0" cellspacing="0">
        <tr><td align="left" style="font-weight: bold;">&nbsp;&nbsp;&nbsp;&nbsp;Pay Via Bank Of Baroda Gateway (Credit Card/Debit Card/Net Banking)</td></tr>
        <tr runat="server" visible="false"><td align="center" style="height: 31px"><table><tr><td align="left"><asp:RadioButtonList ID="rdlPayment" runat="server" OnSelectedIndexChanged="rdlpayment_SelectedIndexChanged" AutoPostBack="true" RepeatDirection="Vertical" CellPadding="2" Width="494px" >
                    <%--<asp:ListItem Text=" Pay Via SBI Gateway (Credit Card/Debit Card)" Value="1" />--%>
                    <asp:ListItem Text=" Pay Via Bank Of Baroda Gateway (Credit Card/Debit Card/Net Banking)" Value="2" Selected="True" />
                </asp:RadioButtonList></td></tr></table></td>
            </tr>
        <tr>
            <td>
                  <input type="hidden" ID="hdnURL" runat="server" />
                  <asp:HiddenField ID="hdnSecKey" runat="server" Value='<%#Bind("SECRETKEY")%>'/>
                  <%--<asp:HiddenField ID="hdnAccessKey" runat="server" Value='<%#Bind("ACCESSKEY")%>'/>--%>
                 <input type="hidden" id="currency" class="text" name="currency" value="INR"  />
                 <input type="hidden" ID="hdnConID" runat="server" />
                 <input type="hidden" ID="hdnItemCode" runat="server" />
                 <input type="hidden" ID="hdnRetestFlag" runat="server" />
                <fieldset runat="server" id="Fieldset1" class="login" visible="true">
                    <legend>Billing Information</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                       
                        <tr>
                            <td style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">No. of Samples
                                </td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: solid solid solid solid;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:Label ID="lblNoofsamples" runat="server"></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                Short payment charges </td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: solid solid solid solid;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                Rs.
                                <asp:Label ID="lblPayment" runat="server"></asp:Label> &nbsp;
                                <input type="hidden" id="orderAmount" class="text" name="orderAmount" value='<%=Session["AmountBOB_SP"].ToString() %>' />
                                 <input type="hidden" id="merchantTxnId" class="text" name="merchantTxnId" value='<%=Session["TransactionID_SP"].ToString() %>'  />
                            </td>
                        </tr>
          <%--              <tr runat="server" id="trSrtax" visible="false">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                Net Amount Payable with SBI Gateway
                                <br />
                                (Inclusive of 1.8% Transaction charges)</td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                Rs.
                                <asp:Label runat="server" ID="lbl_netAmount"></asp:Label>
                                
                            </td>
                        </tr>--%>
                        
                        <tr>
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                &nbsp;</td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                &nbsp;</td>
                        </tr>
                        
                        <tr runat="server" id="trBOBTxnCharges" visible="false">
                            <td style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; text-align: left; padding-left: 5px; font-size:9pt;font-weight:bold" align="left" colspan="2">
                                &nbsp;Credit/Debit card charges -  0.85% + Taxes as applicable per transaction<br /> &nbsp;Net banking charges - Rs. 9.75 + Taxes as applicable per transaction</td>
                           
                        </tr>
                        
       <%--                 
                        <tr runat="server" id="trSBIPay">
                            <td align="right" 
                                style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; width: 50%;">
                                <asp:Button runat="server" ID="btn_Pay" Text="Pay Via SBI Payment Gateway" CssClass="button" 
                                    OnClick="btn_Pay_Click" Width="180" />&nbsp; 
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px;
                                border-color: #C0C0C0">
                                &nbsp;<asp:Button runat="server" ID="Button1" Text="Cancel" CssClass="button" Width="100px"
                                    OnClick="btn_Cancel_Click" />
                            </td>

                        </tr> --%>    

                        <tr  runat="server" id="trBOBPay">
                            <td align="right" style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; width: 50%;">
                                <input type="button" value="Pay" class="button" onclick="generateHMAC()" style="width:150pt"/>&nbsp;
                                <%-- <input type="hidden" name="returnUrl" value="http://192.168.1.25/FICS_APPTEST/PG/PAYMENTMESSAGEBOB.aspx" />--%>
                                 <input type="hidden" name="returnUrl" value="http://fics.fssai.gov.in/PG/PAYMENTMESSAGE_SP.aspx" />
                                <input type="hidden" id="secSignature" name="secSignature" value="" />
                                <input type="hidden" name="reqtime" id="reqtime" value="<%=System.DateTime.Now.Ticks / 10000 %>" />
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px;
                                border-color: #C0C0C0">
                                &nbsp;<asp:Button runat="server" ID="btn_Cancel" Text="Cancel" CssClass="button" Width="100px"
                                    OnClick="btn_Cancel_Click" />
                            </td>

                        </tr>
                        <tr><td colspan="2" style="font-size:10pt;color:red;">Note - Do not make multiple payments in case of payment receipt is not generated in the first attempt. In case amount has been debited from your account and receipt is not generated, kindly send a mail on <a href="mailto:fics@fssai.gov.in">fics@fssai.gov.in</a> and wait for 24 hours before attempting for another payment.
                            <%--<li>If you pay through SBI gateway, addtional 1.8% Transaction charges will also apply.</li>
                                                                                              </ul>--%></td></tr>
                          <tr>
                            <td style="padding-bottom:30px;">
                              
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <a href="../Manual/User manual for making payments on FSSAI portal.pdf" target="_blank"><u><b>User manual for making payments on FSSAI portal</b></u></a>

                               <br />
                                <br />
                                <a href="../Manual/FAQs while making transactions on FSSAI portal.pdf" target="_blank"><u><b>FAQs while making transactions on FSSAI portal</b></u></a>

                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    <br /> <br /> <br /> <br /> <br /> <br /> <br /> <br /> <br /> <br />
</asp:Content>

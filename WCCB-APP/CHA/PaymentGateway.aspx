<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/PaymentMaster.master" AutoEventWireup="true"
    CodeFile="PaymentGateway.aspx.cs" Inherits="CHA_PaymentGateway" %>
<%@ Register Src="~/UserControl/EditCFSLocations.ascx" TagName="CFS" TagPrefix="ECFS" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
            <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script type="text/javascript">
        function CheckPayStatus() {
            var txtval = document.getElementById("<%=txtIGM.ClientID %>").value;
           
            if (txtval == null)
            {
                alert("Kindly enter IGM details");
                return false;
            }
           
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
            reqObj.open("POST", "../BOBPGNET/hmac_signature.aspx?" + param, false);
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
       
        
     
        <tr id="trCFS" runat="server">
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset10" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Edit CFS Location
                        <span style="text-align: center; font-weight: 300;"></span>

                    </legend>
                    <ECFS:CFS ID="EditCFS" runat="server" />

                </fieldset>
            </td>
        </tr>


        <tr>
            <td>
                <br />

            </td>
        </tr>


         <tr id="trIGMDtls" runat="server">
            <td>
                <table>
                    <tr>
                        <td style="width: 20%;">
                            <b>IGM No</b>&nbsp;</td>
                        <td style="width: 15%;">
                            <asp:TextBox CssClass="textEntry1" ID="txtIGM" runat="server" MaxLength="7"
                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>

                        </td>

                        <td><b>IGM Date</b>&nbsp;</td>
                        <td><asp:TextBox CssClass="textEntry1" ID="txtIGMDATE" runat="server" onkeypress="return false;"
                                    onpaste="return false;" onkeydown="return false;"  MaxLength="10"
                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                        <asp:RequiredFieldValidator ID="reqField2" runat="server"
                            ControlToValidate="txtIGM"
                            CssClass="Error" Display="Dynamic"
                            ErrorMessage="Enter IGM No."
                            Format="" ValidationGroup="BOEGA"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="BOEGA"
                                runat="server" ControlToValidate="txtIGM" ErrorMessage="IGM No. should be 7 numeric digits."
                                Display="Dynamic" ValidationExpression="\d{7}" CssClass="Error"></asp:RegularExpressionValidator>
                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtIGM"
                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 1234567">
                            </cc1:TextBoxWatermarkExtender>
                            </td>
                        <td></td>
                        <td><cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtIGMDATE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtIGMDATE"
                                    >
                                </cc1:CalendarExtender>
                                <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="BOEGA"
                                    Display="Dynamic" ControlToValidate="txtIGMDATE" ErrorMessage="Enter Bill of Entry Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            <b>Attach Out Check/Delivery Order/ Detention Memo</b>&nbsp;</td>
                        <td colspan="4">
                            <asp:FileUpload ID="inpFileIGM1" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                
                                <asp:Button ID="btnAttachIGM1" OnClick="btnAttachIGM1_Click" ValidationGroup="BOEGA1"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 3 MB" />
                            &nbsp;
                                <asp:HyperLink ID="hypDoc" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkAddDoc" runat="server" Text="Add More Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_AddMore_Click"
                                    ></asp:LinkButton>
                        </td>
                        
                    </tr>
                   
                    <tr>
                        <td></td>
                        <td colspan="3">
                            
                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileIGM1"
                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                        </td>
                    </tr>
                     <tr id="trDoc2" runat="server">
                          <td></td>
                         <td colspan="4"><table><tr> <td>
                            <b>&nbsp;</td>
                        <td colspan="4">
                            <asp:FileUpload ID="inpFileIGM2" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                
                                <asp:Button ID="btnAttachIGM2" OnClick="btnAttachIGM2_Click" ValidationGroup="BOEGA1"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 3 MB" />
                            &nbsp;
                                <asp:HyperLink ID="hypDoc1" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile1" runat="server" Text="Remove Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile1_Click"></asp:LinkButton></td>
                        </tr>
                             <tr>
                        <td></td>
                        <td colspan="4">
                            
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="inpFileIGM1"
                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:Label ID="lblErrBOEAttGA1" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                        </td>
                    </tr>

                                         </table></td>
                       
                    </tr>
                    
                    <tr>
<td style="width:25px;">
                              <b>Remarks</b>&nbsp;</td>
                            <td style="width:40%; text-align:left;">
                                  <asp:TextBox ID="txtremarks" Width="95%" Height="40px" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqFieldRemarks" runat="server" ValidationGroup="BOEGA"
                                ControlToValidate="txtremarks" ErrorMessage="Please Enter Remark."
                                Width="40%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                    </tr>
                </table>
            </td>
        </tr>

          <tr>

            <td>
                <div id="dverro" runat="server" style="width: 100%; text-align: center;" visible="false">
                    <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                </div>
            </td>
        </tr>
         <tr>
            <td>
                <br />

            </td>
        </tr>


        <tr>
            <td>
                <center>
                    <asp:Button runat="server" ValidationGroup="BOEGA" ID="btn_Update" Text="Update" Width="90px" CssClass="button" OnClick="btn_Update_Click" />
                   
                </center>
            </td>
        </tr>
        <tr>
            <td>
                <br />

            </td>
        </tr>
        <tr>
            <td>
                <br />

            </td>
        </tr>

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
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                Application ID</td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: solid solid solid solid;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:Label ID="lblAppid" runat="server"></asp:Label>
                                 <input type="hidden" id="merchantTxnId" class="text" name="merchantTxnId" value='<%=Session["TransactionID"].ToString() %>'  />
                            </td>
                        </tr>


                          <tr>
            <%--<td style="width: 100%; padding-left: 10px;">
                <asp:LinkButton ID="lnkCFSLoc" runat="server" PostBackUrl="~/Support/EditSupportView.aspx?ID=CFS" Text="Edit CFS Location" Width="150px" Font-Bold="True"></asp:LinkButton>
            </td>--%>
        </tr>
        
                        <tr>
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                width: 50%; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                Lab Analysis Charges (including applicable service tax) + Visual Inspection fee (Rs 2000)</td>
                            <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                Rs.
                                <asp:Label ID="lblPayment" runat="server"></asp:Label> &nbsp;
                                <input type="hidden" id="orderAmount" class="text" name="orderAmount" value='<%=Session["AmountBOB"].ToString() %>' />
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
                                <input type="button" value="Pay" class="button" onclick="CheckPayStatus()" style="width:150pt"/>&nbsp;
                                <%-- <input type="hidden" name="returnUrl" value="http://192.168.1.25/FICS_APPTEST/PG/PAYMENTMESSAGEBOB.aspx" />--%>
                                 <input type="hidden" name="returnUrl" value="http://fics.fssai.gov.in/PG/PAYMENTMESSAGEBOB.aspx" />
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

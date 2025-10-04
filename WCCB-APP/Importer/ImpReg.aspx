<%@ Page Language="C#" MasterPageFile="~/SiteNoLogin.master" AutoEventWireup="true"
    CodeFile="ImpReg.aspx.cs" Inherits="Importer_ImpReg" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <script type="text/javascript" language="javascript">
        function convertTomd5_processIMP() {
            if (document.forms[0].ctl00$MainContent$txtPass.value != "") {

                var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
                var string_length = 8;
                var randomstring = '';
                var randomstring1 = '';

                for (var i = 0; i < string_length; i++) {
                    var rnum = Math.floor(Math.random() * chars.length);
                    randomstring += chars.substring(rnum, rnum + 1);
                }
                for (var j = 0; j < string_length; j++) {
                    var rnum1 = Math.floor(Math.random() * chars.length);
                    randomstring1 += chars.substring(rnum1, rnum1 + 1);
                }
                var dsd = document.forms[0].challenge.value;
                var passstring = hex_hmac_md5(document.forms[0].ctl00$MainContent$txtPass.value, document.forms[0].challenge.value);
                document.forms[0].ctl00$MainContent$fssai.value = randomstring + passstring + randomstring1;
                return true;
            }
            else {
                return false;
            }


        }
    </script>
    <asp:ScriptManager runat="server" ID="scrmng">
    </asp:ScriptManager>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
    <%--<script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>--%>
   
     <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>
     <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.2/rollups/aes.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.9/sha256.js"></script>

   <script type="text/javascript">  
  
        function SubmitsEncry() {
            debugger; 
            var txtPancard = document.getElementById("<%=txtPanNo.ClientID %>").value.trim();  
            //alert(txtPancard);
           
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');  
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');  
  
                var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtPancard), key,
                {  
                    keySize: 128 / 8,  
                    iv: iv,  
                    mode: CryptoJS.mode.CBC,  
                    padding: CryptoJS.pad.Pkcs7  
                });
                document.getElementById("<%=hdnPanNo.ClientID %>").value = encryptedpassword;
                document.getElementById("<%=txtPanNo.ClientID %>").value = "";
            }  
          
    </script>
    <script type="text/javascript">
        function Captcha() {
            debugger;
            var captchatextBox = document.getElementById('ctl00_MainContent_txt_Captcha');
            captchatextBox.value = "";
            var img = document.getElementById('ctl00_MainContent_chapthca');
            img.src = "../JpegImage.aspx?id=" + Math.random();
        }
        function CaptchaIECODE() {
            debugger;
            var captchatextBox = document.getElementById('ctl00_MainContent_txtCaptchaIECODE');
            captchatextBox.value = "";
            var img = document.getElementById('ctl00_MainContent_ImgIECODE');
            img.src = "../JpegImage.aspx?id=" + Math.random();
        }
    </script>
    <style>
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <input id="fssai" runat="server" type="hidden" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <input id="txtPass" type="hidden" name="TxtPass" runat="server" />
    <table runat="server" id="tbl1" align="left" cellpadding="0" cellspacing="0" width="100%"
        style="margin-top: 0px">
        <tr>
            <td align="left">
                <table align="left" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td align="center" style="background-color: #E8E8E8; vertical-align: middle; width: 99%; height: 30px">
                            <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold"> Importer Registration Page</asp:Label>
                            <asp:HiddenField ID="hdn_fnd" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <fieldset runat="server" id="fld" class="login">
                                <legend>IMPORTER VALIDATION - DGFT Authentication</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="left" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px; vertical-align: top;">Enter IECODE &nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; vertical-align: top;">
                                            <asp:TextBox ID="txtIECODE1" MaxLength="10"
                                                CssClass="textEntry1" runat="server" Font-Bold="true" Width="200px"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtIECODE1"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABC1234567">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator runat="server" ID="req" ControlToValidate="txtIECODE1"
                                                Display="Dynamic" ErrorMessage="IE Code Required." ValidationGroup="IECODE" CssClass="Error"></asp:RequiredFieldValidator>
                                            <%-- <asp:RegularExpressionValidator ID="RExpV1" ValidationGroup="IECODE" runat="server"
                                                Display="Dynamic" ControlToValidate="txtIECODE1" ErrorMessage="IECODE should be 10 digit No."
                                                ValidationExpression="\d{10}" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px; vertical-align: top;">First 3 characters of Importer's Name&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left; vertical-align: top;">
                                            <asp:TextBox ID="txtNameThree" runat="server" CssClass="textEntry1" MaxLength="5"
                                                Font-Bold="true" Width="200px"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="txtNameThree"
                                                Display="Dynamic" ErrorMessage="First 3 characters of Importer's/Company Name Required."
                                                ValidationGroup="IECODE" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 100%">
                                            <asp:Button ID="btnWithDgft" runat="server" Text="Proceed with DGFT Authentication"
                                                ValidationGroup="IECODE" CssClass="button" ToolTip="Click to Proceed with DGFT Authentication"
                                                OnClick="btnWithDgft_Click1" />
                                            &nbsp;&nbsp;
                                            <asp:Button ID="Cancel" CssClass="button" Text="Cancel" OnClientClick="javascript:location.href='../Login.aspx'"
                                                runat="server" ToolTip="Click to cancle and go back to Login Page" OnClick="Cancel_Click" />
                                        </td>
                                    </tr>
                                </table>
                                <div align="center" style="width: 100%;">
                                    <br />
                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                                    </div>
                                </div>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <br />
    <table width="100%" id="tbl2" runat="server" visible="false" style="margin-top: 0px"
        align="center" cellpadding="0" cellspacing="0">
        <tr>
            <td align="center" style="background-color: #E8E8E8; vertical-align: middle; width: 99%; height: 30px">
                <asp:Label runat="server" ID="Label1" ForeColor="Black" Style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold"> Importer Registration Page</asp:Label>
            </td>
        </tr>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset6" class="login">
                    <legend>IMPORTER REGISTRATION</legend>
                    <table width="100%" style="margin-top: 0px" align="center" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="width: 100%">
                                <fieldset runat="server" id="Fieldset5" class="login">
                                    <legend>DGFT Registration Details</legend>
                                    <table cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="left" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">DGFT License No&nbsp;
                                            </td>
                                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;">&nbsp;
                                                <asp:TextBox ID="txtIECode" MaxLength="10" onkeypress="return false" Font-Bold="true"
                                                    CssClass="textEntry1" ToolTip=" Please Enter your DGFT License No For Ex-0019100633"
                                                    runat="server" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtIECode"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 0019100633">
                                                </cc1:TextBoxWatermarkExtender>
                                            </td>
                                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Date Of Issue&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;">&nbsp;
                                                <asp:TextBox runat="server" ID="txtIssueDate" MaxLength="10" onkeypress="return false;"
                                                    Font-Bold="true" onkeyup="return false;" CssClass="textEntry1" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtIssueDate"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/yyyy">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txtIssueDate"
                                                    OnClientDateSelectionChanged="checkDategreater">
                                                </cc1:CalendarExtender>
                                                &nbsp;<asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA02"
                                                    runat="server" ControlToValidate="txtIssueDate" ErrorMessage="<br/>Issue Date is Required"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Location from where License was Issued&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">&nbsp;
                                                <asp:TextBox ID="txtIssuedLocation" runat="server" onkeypress="return isCharKey(event);"
                                                    Font-Bold="true" MaxLength="50" CssClass="textEntry1" Width="200px"></asp:TextBox><br />
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtIssuedLocation"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA04" runat="server" ControlToValidate="txtIssuedLocation"
                                                    ErrorMessage="Please enter location from where the License was issued" Display="Dynamic"
                                                    CssClass="Error"></asp:RequiredFieldValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 50%; text-align: left; padding-left: 5px;"
                                                colspan="2"></td>
                                        </tr>
                                        <%-- <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%; height: 30px; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">
                                                FSSAI License No
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%; height: 30px; text-align: left;" align="left">
                                                <asp:Label runat="server" ID="lbl_FSSAILicNo"></asp:Label>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%; height: 30px; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">
                                                FSSAI License Validity
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%; height: 30px; text-align: left;" align="left">
                                                <asp:Label runat="server" ID="lbl_FSSAILicValidity"></asp:Label>
                                            </td>
                                        </tr>--%>
                                    </table>
                                    <div align="center" style="width: 100%;">
                                        <br />
                                        <div align="center" runat="server" id="ER2" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                            <asp:Label runat="server" ID="lbl_ER2"></asp:Label>
                                        </div>
                                    </div>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <fieldset runat="server" id="Fieldset2" class="login">
                                    <legend>Business Details</legend>
                                    <table cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Impoter/Company Name&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtCompyName" runat="server" ReadOnly="true" MaxLength="200" CssClass="textEntry1"
                                                    Font-Bold="true" Width="200px"></asp:TextBox><br />
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtCompyName"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: xyz shipping">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA06" runat="server"
                                                    ControlToValidate="txtCompyName" ErrorMessage="Please Enter Importer/Company Name"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Date of Estd&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtDateofEstd" onkeypress="return false;" onkeyup="return false;"
                                                    CssClass="textEntry1" Font-Bold="true" runat="server" MaxLength="10" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtDateofEstd"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/yyyy">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtDateofEstd"
                                                    OnClientDateSelectionChanged="checkDategreater">
                                                </cc1:CalendarExtender>
                                                <br />
                                                &nbsp;<asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="ReqDateEstd"
                                                    runat="server" ControlToValidate="txtDateofEstd" ErrorMessage="Please Enter Date of Estd."
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Address&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtImpoterAdd1" CssClass="textEntry1" runat="server" TextMode="MultiLine"
                                                    Font-Bold="true" MaxLength="200" Width="200px"></asp:TextBox><br />
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtImpoterAdd1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter your registered address">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA07" runat="server"
                                                    ControlToValidate="txtImpoterAdd1" ErrorMessage="Please Enter Address" Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Telephone&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left"> 
                                                <asp:TextBox ID="txtStd" runat="server" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                                    MaxLength="3" Width="40px" Font-Bold="true"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtStd"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="011">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ErrorMessage="Invalid STD No."
                                                     ValidationExpression="^([0-9]{3})$" ControlToValidate="txtStd" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                                -
                                                <asp:TextBox ID="txtTelephone" runat="server" onkeypress="return isNumberKey(event);"
                                                    Width="140px" Font-Bold="true" CssClass="textEntry1" MaxLength="7" ToolTip="Please Enter Your Telephone No For Ex:2222222"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtTelephone"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="2222222">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="ReqTel" runat="server"
                                                    ControlToValidate="txtTelephone" ErrorMessage="<BR/>Please Enter Telephone Number"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Invalid Telephone No."
                                                     ValidationExpression="^([0-9]{7})$" ControlToValidate="txtTelephone" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">City&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtCityName" onkeypress="return isCharKey(event);" CssClass="textEntry1"
                                                    Font-Bold="true" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtCityName"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                &nbsp;<asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA09"
                                                    runat="server" ControlToValidate="txtCityName" ErrorMessage="Please Enter City"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">State&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left; padding-left: 2px;"
                                                align="left"> 
                                                <asp:DropDownList ID="ddlState" Width="200px" Font-Names="Tahoma" runat="server"
                                                    Font-Bold="false" Font-Size="9pt" CssClass="textEntry1">
                                                </asp:DropDownList>
                                                <br />
                                                <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA10" runat="server"
                                                    ErrorMessage="Select State" Display="Dynamic" ControlToValidate="ddlState" InitialValue="0"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Pin Code&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left"> 
                                                <asp:TextBox ID="txtPinCode" runat="server" CssClass="textEntry1" MaxLength="6" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="txtPinCode"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 123456">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                &nbsp;<asp:RequiredFieldValidator CssClass="Error" ValidationGroup="CHA" ID="RFCHA11"
                                                    runat="server" ControlToValidate="txtPinCode" ErrorMessage="Please Enter Pin"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ErrorMessage="Invalid Pin Code."
                                                     ValidationExpression="^([0-9]{6})$" ControlToValidate="txtPinCode" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Pan Card No&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtPanNo" runat="server" CssClass="textEntry1" MaxLength="10" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <input id="hdnPanNo" runat="server" type="hidden"/>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtPanNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABCDE1234F">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                &nbsp;<asp:RegularExpressionValidator ID="RexpC5" CssClass="Error" ValidationGroup="CHA"
                                                    runat="server" ControlToValidate="txtPanNo" ErrorMessage="Pan number should be in correct format"
                                                    Display="Dynamic" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"></asp:RegularExpressionValidator><br />
                                                &nbsp;&nbsp;(e.g. ABCDE1234F)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">E Mail&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtEmail" runat="server" CssClass="textEntry1" MaxLength="50" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtEmail"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: abc@xyz.com">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                &nbsp;
                                                <asp:RequiredFieldValidator ValidationGroup="CHA" CssClass="Error" ID="RFCHA13" runat="server"
                                                    ControlToValidate="txtEmail" ErrorMessage="Please Enter Email" Display="Dynamic"></asp:RequiredFieldValidator><br />
                                                <asp:RegularExpressionValidator CssClass="Error" ID="RexpC3" ValidationGroup="CHA"
                                                    runat="server" ControlToValidate="txtEmail" ErrorMessage="Email-ID not in correct format."
                                                    Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Mobile No&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMobile" runat="server" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" MaxLength="10" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtMobile"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 9999999999">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA14" runat="server" ControlToValidate="txtMobile"
                                                    ErrorMessage="<BR/>Mobile No" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ErrorMessage="Invalid Mobile No."
                                                     ValidationExpression="^([0-9]{10})$" ControlToValidate="txtMobile" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">VAT No&nbsp;
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtVatNo" runat="server" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" CssClass="textEntry1" MaxLength="11" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1090" runat="server" TargetControlID="txtVatNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 12345678900">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RexpC6" CssClass="Error" runat="server" ControlToValidate="txtVatNo"
                                                    Display="Dynamic" ErrorMessage="VAT No. should be 13 digit number" ValidationExpression="\d{11}"
                                                    ValidationGroup="CHA"></asp:RegularExpressionValidator>
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">CST No&nbsp;
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left"> 
                                                <asp:TextBox ID="txtCstNo" CssClass="textEntry1" runat="server" MaxLength="50" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtCstNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Valid CST No.">
                                                </cc1:TextBoxWatermarkExtender>
                                            </td>
                                        </tr>
                                    </table>
                                    <div align="center" style="width: 100%;">
                                        <br />
                                        <div align="center" runat="server" id="ER3" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                            <asp:Label runat="server" ID="lbl_ER3"></asp:Label>
                                        </div>
                                    </div>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <fieldset runat="server" id="Fieldset3" class="login">
                                    <legend>Authorized Persons Details</legend>
                                    <table cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td>
                                                <asp:GridView ID="GVAuthorizedPersons" runat="server" CssClass="mGrid2" Width="100%"
                                                    AutoGenerateColumns="False" ShowFooter="True" OnRowCommand="GVAuthorizedPersons_RowCommand1"
                                                    OnRowDataBound="GVAuthorizedPersons_RowDataBound1">
                                                    <Columns>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="NAME">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblName" Text='<%#Eval("Importer_AuthPerson") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtName1" CssClass="textEntry1" onkeypress="return isCharKey(event);"
                                                                    MaxLength="100" runat="server" Font-Bold="true"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1995" runat="server" TargetControlID="txtName1"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Authorized Person Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <br />
                                                                <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="RCMCBank" ID="ReqFieldVal52"
                                                                    runat="server" ControlToValidate="txtName1" ErrorMessage="Name Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center" Width="20%" Height="10%"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" Height="10%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" Height="10%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="DESIGNATION">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesignamtion" Text='<%#Eval("Designation") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtAoDesignation1" CssClass="textEntry1" onkeypress="return isCharKey(event);"
                                                                    runat="server" MaxLength="250" Font-Bold="true"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1jk5" runat="server" TargetControlID="txtAoDesignation1"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <br />
                                                                <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                                    ControlToValidate="txtAoDesignation1" CssClass="Error" ErrorMessage="Designation Required"
                                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center" Width="15%"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="EMAIL">
                                                            <ItemTemplate>
                                                                <%--<asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>--%>
                                                                <asp:Label ID="lblEmail" Text='<%#Eval("Email") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtEmail1" CssClass="textEntry1" MaxLength="100" runat="server"
                                                                    Font-Bold="true"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1uiu5" runat="server" TargetControlID="txtEmail1"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="abc@xyz.com">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <br />
                                                                <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                                    CssClass="Error" ControlToValidate="txtEmail1" ErrorMessage="Email Required"
                                                                    Display="Dynamic"></asp:RequiredFieldValidator><br />
                                                                <asp:RegularExpressionValidator ID="RegExpVal73" ValidationGroup="RCMCBank" runat="server"
                                                                    CssClass="Error" ControlToValidate="txtEmail1" ErrorMessage="Email-ID not in correct format."
                                                                    Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center" Width="20%"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="MOBILE NO.">
                                                            <ItemTemplate>
                                                                <%-- <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>--%>
                                                                <asp:Label ID="lblPhone" Text='<%#Eval("Mobile") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtMobile1" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                                                    Font-Bold="true" runat="server" MaxLength="10"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1wew5" runat="server" TargetControlID="txtMobile1"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="9999999999">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <br />
                                                                <asp:RequiredFieldValidator ValidationGroup="RCMCBank" CssClass="Error" ID="ReqFieldVal31"
                                                                    runat="server" ErrorMessage="Mobile no. Required" Display="Dynamic" ControlToValidate="txtMobile1"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                                                        CssClass="Error" ID="RegExpVal151" ValidationGroup="RCMCPartner" runat="server"
                                                                        ControlToValidate="txtMobile1" ErrorMessage="Partner mobile No. should be 10 digits number"
                                                                        Display="Dynamic" ValidationExpression="\d{10}"></asp:RegularExpressionValidator>
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center" Width="15%"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="CITY">
                                                            <ItemTemplate>
                                                                <%-- <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>--%>
                                                                <asp:Label ID="lblCity" Text='<%#Eval("City") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtCity1" CssClass="textEntry1" onkeypress="return isCharKey(event);"
                                                                    Font-Bold="true" runat="server"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1345" runat="server" TargetControlID="txtCity1"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Delhi">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <br />
                                                                <asp:RequiredFieldValidator ValidationGroup="RCMCBank" CssClass="Error" ID="ReqFieldVal1"
                                                                    runat="server" ControlToValidate="txtCity1" ErrorMessage="City Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center" Width="20%"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderText="ACTION">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Font-Size="X-Small"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Text="Delete" OnClientClick="return confirm('Are you sure you want Delete?')"
                                                                    CommandArgument='<%#Eval("Importer_AuthPerson")+","+ Eval("Mobile")%>'></asp:LinkButton>
                                                            </ItemTemplate>
                                                            <%--   CommandArgument='<%#Eval("Mobile")%>'></asp:LinkButton></ItemTemplate>
                                                                      CommandArgument='<%#Eval("Importer_AuthPerson")%>'></asp:LinkButton></ItemTemplate>            commented by mansi --%>
                                                            <FooterTemplate>
                                                                <asp:Button ID="btnAOpersonAdd" OnClick="btnAOpersonAdd_Click" CssClass="button"
                                                                    ValidationGroup="RCMCBank" runat="server" Text=" Add " />
                                                                <asp:ValidationSummary ID="ValidationSummary2" ValidationGroup="RCMCBank" runat="server"
                                                                    HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False"
                                                                    CssClass="Error" />
                                                            </FooterTemplate>
                                                            <FooterStyle HorizontalAlign="Center"></FooterStyle>
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                                &nbsp;
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <fieldset runat="server" id="Fieldset1" class="login">
                                    <legend>Manufacturing Details,If any</legend>
                                    <table cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Impoter/Company Name&nbsp; 
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDCompanyName" runat="server"   MaxLength="200" CssClass="textEntry1"
                                                    Font-Bold="true" Width="200px"></asp:TextBox><br />
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtMDCompanyName"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: xyz shipping">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />

                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Date of Estd&nbsp; 
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDDateofEstd" onkeypress="return false;" onkeyup="return false;"
                                                    CssClass="textEntry1" Font-Bold="true" runat="server" MaxLength="10" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtMDDateofEstd"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/yyyy">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:CalendarExtender runat="server" ID="CalendarExtender2" Format="dd/MM/yyyy" TargetControlID="txtMDDateofEstd"
                                                    OnClientDateSelectionChanged="checkDategreater">
                                                </cc1:CalendarExtender>
                                                <br />
                                                
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Address&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDImpoterAdd1" CssClass="textEntry1" runat="server" TextMode="MultiLine"
                                                    Font-Bold="true" MaxLength="200" Width="200px"></asp:TextBox><br />
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtMDImpoterAdd1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter your registered address">
                                                </cc1:TextBoxWatermarkExtender>
                                                 <br />
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Telephone&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left"> 
                                                <asp:TextBox ID="txtMDStd" runat="server" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                                    MaxLength="3" Width="40px" Font-Bold="true"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtMDStd"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="011">
                                                </cc1:TextBoxWatermarkExtender>
                                                 <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ErrorMessage="Invalid STD No."
                                                     ValidationExpression="^([0-9]{3})$" ControlToValidate="txtMDStd" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                                -
                                                <asp:TextBox ID="txtMDTelephone" runat="server" onkeypress="return isNumberKey(event);"
                                                    Width="140px" Font-Bold="true" CssClass="textEntry1" MaxLength="7" ToolTip="Please Enter Your Telephone No For Ex:2222222"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="txtMDTelephone"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="2222222">
                                                </cc1:TextBoxWatermarkExtender>
                                                 <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat="server" ErrorMessage="Invalid Telephone No."
                                                     ValidationExpression="^([0-9]{7})$" ControlToValidate="txtMDTelephone" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">City&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDCityName" onkeypress="return isCharKey(event);" CssClass="textEntry1"
                                                    Font-Bold="true" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="txtMDCityName"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <br />
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">State&nbsp;
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left; padding-left: 2px;"
                                                align="left">
                                                <asp:DropDownList ID="ddlMDState" Width="200px" Font-Names="Tahoma" runat="server"
                                                    Font-Bold="false" Font-Size="9pt" CssClass="textEntry1">
                                                </asp:DropDownList>
                                                <br />
                                                 <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Pin Code&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDPinCode" runat="server" CssClass="textEntry1" MaxLength="6" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="txtMDPinCode"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 123456">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revMobNo1" runat="server" ErrorMessage="Invalid Pin Code."
                                                     ValidationExpression="^([0-9]{6})$" ControlToValidate="txtMDPinCode" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>

                                                 <br />
                                                
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Pan Card No&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDPanNo" runat="server" CssClass="textEntry1" MaxLength="10" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="txtMDPanNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABCDE1234F">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="CHA" runat="server"
                                            ControlToValidate="txtMDPanNo" ErrorMessage="Pan number should be in ABCDE1234F format"
                                            Display="Dynamic" ValidationExpression="[A-Za-z]{5}\d{4}[A-Za-z]{1}" CssClass="Error"></asp:RegularExpressionValidator>
                                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">E Mail&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDEmail" runat="server" CssClass="textEntry1" MaxLength="50" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="txtMDEmail"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: abc@xyz.com">
                                                </cc1:TextBoxWatermarkExtender>
                                             
                                                
                                                <asp:RegularExpressionValidator CssClass="Error" ID="RegularExpressionValidator1" ValidationGroup="CHA"
                                                    runat="server" ControlToValidate="txtMDEmail" ErrorMessage="Email-ID not in correct format."
                                                    Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                   <br />
                                                   <br />
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">Mobile No&nbsp; 
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDMobile" runat="server" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" MaxLength="10" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="txtMDMobile"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 9999999999">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator44" runat="server" ErrorMessage="Invalid Mobile No."
                                                     ValidationExpression="^([0-9]{10})$" ControlToValidate="txtMDMobile" ValidationGroup="CHA"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                                   <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">VAT No&nbsp;
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left">
                                                <asp:TextBox ID="txtMDVatNo" runat="server" onkeypress="return isNumberKey(event);"
                                                    Font-Bold="true" CssClass="textEntry1" MaxLength="11" Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="txtMDVatNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 12345678900">
                                                </cc1:TextBoxWatermarkExtender>
                                                
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" CssClass="Error" runat="server" ControlToValidate="txtMDVatNo"
                                                    Display="Dynamic" ErrorMessage="VAT No. should be 13 digit number" ValidationExpression="\d{11}"
                                                    ValidationGroup="CHA"></asp:RegularExpressionValidator>
                                                   <br />
                                                <br />
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                align="left">CST No&nbsp;
                                            </td>
                                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left;"
                                                align="left"> 
                                                <asp:TextBox ID="txtMDCstNo" CssClass="textEntry1" runat="server" MaxLength="50" Font-Bold="true"
                                                    Width="200px"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="txtMDCstNo"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Valid CST No.">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                            </td>
                                        </tr>
                                    </table>

                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <fieldset runat="server" id="Fieldset4" class="login">
                                    <legend>Account Recovery Detail(s)</legend>
                                    <table cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="left" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Security Question &nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td align="left" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">&nbsp;
                                                <asp:DropDownList ID="drpQuestion" runat="server" Width="345px" Font-Names="Tahoma"
                                                    Font-Bold="true">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ValidationGroup="CHA" InitialValue="0" CssClass="Error"
                                                    ID="RequiredFieldValidator3" runat="server" ControlToValidate="drpQuestion" ErrorMessage="<br/>Please select the question."
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Answer&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">&nbsp;
                                                <asp:TextBox ID="txtAnswer" CssClass="textEntry1" MaxLength="50" runat="server" Font-Bold="true">
                                                </asp:TextBox><br />
                                                <asp:RequiredFieldValidator ValidationGroup="CHA" CssClass="Error" ID="RequiredFieldValidator2"
                                                    runat="server" ControlToValidate="txtAnswer" ErrorMessage="<br/>Security Answer is Required"
                                                    Display="Dynamic"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                       <tr>
                                            <td align="left" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Please enter the characters visible &nbsp;<font size="1" color="red">*</font>
                                                <br />
                                                in the box
                                            </td>
                                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; height: 34px; text-align: left; padding-left: 5px;">&nbsp;
                                                <asp:TextBox ID="txt_Captcha" CssClass="textEntry1" runat="server" Font-Bold="true"></asp:TextBox><asp:RequiredFieldValidator
                                                    ID="RFV_Captcha" runat="server" ControlToValidate="txt_Captcha" CssClass="Error"
                                                    ErrorMessage="Please Enter the charcters visible in the box below" Display="Dynamic"
                                                    ValidationGroup="CreditCard"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr id="tr_Captha2" runat="server">
                                            <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">&nbsp;
                                            </td>
                                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                <img id="chapthca" runat="server" alt="Captcha" src="~/AO/JpegImage.aspx" />
                                                 <a href="javascript:void(0);" onclick="Captcha();" > 
                                           <img id="Img1" runat="server" alt="Captcha" src="~/Images/Refresh.ico" style="width:35px; height:35px" />
                                        </a>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                <asp:Button ID="Btn_Login" runat="server" Text="Go To the Login Page" CausesValidation="false"
                                                    CssClass="button" Visible="false" OnClick="Btn_Login_Click" />
                                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"
                                                    ValidationGroup="CHA" OnClientClick="convertTomd5_processIMP(); SubmitsEncry()" CssClass="button" />
                                                &nbsp;&nbsp;
                                                <input onclick="javascript: location.href = '../Home.aspx'" text="Cancel" id="btnCancel"
                                                    runat="server" type="button" value="Cancel" class="button" />
                                            </td>
                                        </tr>
                                    </table>
                                    <div align="center" style="width: 100%;">
                                        <br />
                                        <div align="center" runat="server" id="ER4" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                            <asp:Label runat="server" ID="lbl_ER4"></asp:Label>
                                        </div>
                                    </div>
                                    <div align="center" style="width: 100%;">
                                        <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                        </div>
                                    </div>
                                </fieldset>
                                <hr />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

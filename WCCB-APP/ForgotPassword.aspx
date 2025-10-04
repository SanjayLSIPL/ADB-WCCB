<%@ Page Title="" Language="C#" MasterPageFile="~/FP.master" AutoEventWireup="true"
    CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <script type="text/javascript" language="javascript">
        function convertTomd5Forgot() {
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
                //alert(randomstring + passstring + randomstring1);
                return true;
            }
            else {
                return false;
            }


        }
    </script>
        <%--security audit code--%>
    <script type="text/javascript">
        function Captcha() {
            debugger;
            var captchatextBox = document.getElementById('ctl00_MainContent_txt_Captcha');
            captchatextBox.value = "";
            var img = document.getElementById('ctl00_MainContent_chapthca');
            img.src = "JpegImage.aspx?id=" + Math.random();
        }
    </script>
    <script src="JS/encmd5.js" type="text/javascript"></script>

    <script src="JS/JScript.js" type="text/javascript"></script>
     <script src="JS/aes.js" type="text/javascript"></script>

    <script type="text/javascript">
        function CheckData() {

            var txtUserName = document.getElementById('ctl00_MainContent_txtUserName').value;

            if (txtUserName == "") {
                alert('Please enter User Name');
                return false;
            }
            var txt_Captcha = document.getElementById('ctl00_MainContent_txt_Captcha').value;

            if (txt_Captcha == "") {
                alert('Please enter Captcha Code');
                return false;
            }
            var txtAnswer = document.getElementById('ctl00_MainContent_txtAnswer').value;
            
            if (txtAnswer == "") {
                alert('Please enter Answer');
                return false;
            }
           
            else {
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');
                var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtAnswer), key,
                    { keySize: 128 / 8, iv: iv, mode: CryptoJS.mode.CBC, padding: CryptoJS.pad.Pkcs7 });
               
                document.getElementById('ctl00_MainContent_txtAnswer').value = encryptedlogin;
               
            }
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <input id="fssai" runat="server" type="hidden" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
           
            <td>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Forgot Password</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left" style="border: 1px solid #C0C0C0; height: 30px; font-family: Tahoma;
                                font-size: small; padding-left: 5px; font-weight: bold; text-align: left;">
                                Forgot Your Password ?
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; height: 30px; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small;
                                text-align: left;">
                                To reset your password kindly fill in the details below, after validating your details
                                you will be able to reset your password.
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%" align="right" id="tblSecDetails" runat="server" cellpadding="0"
                                    cellspacing="0">
                                    <tr>
                                        <td align="right" class="bold" style="border: 1px solid #C0C0C0; height: 30px; font-family: Tahoma;
                                            text-align: left; padding-left: 5px;">
                                            User Name
                                        </td>
                                        <td align="left" style="font-family: tahoma; text-align: left; height: 30px; border-style: solid solid solid none;
                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                                            <asp:TextBox ID="txtUserName" CssClass="textEntry" autocomplete="off" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="bold" style="font-family: tahoma; height: 30px; text-align: left;
                                            border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            padding-left: 5px">
                                            Security Question
                                        </td>
                                        <td align="left" style="font-family: tahoma; height: 30px; font-weight: bold; text-align: left;
                                            border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            padding-left: 5px">
                                            <asp:DropDownList ID="drpQuestion" runat="server" Width="350">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="bold" style="font-family: tahoma; height: 30px; text-align: left;
                                            border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            padding-left: 5px">
                                            Answer
                                        </td>
                                        <td align="left" style="font-family: tahoma; height: 30px; font-weight: bold; text-align: left;
                                            border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            padding-left: 5px">
                                            <asp:TextBox ID="txtAnswer" CssClass="textEntry" runat="server" autocomplete="off"></asp:TextBox>
                                        </td>
                                    </tr>
                                      <tr>
                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Please enter the character visible
                                        <br />
                                        in the box below&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txt_Captcha" CssClass="textEntry1" autocomplete="off" ValidationGroup="GP1" runat="server"
                                            ToolTip="Please enter here the numbers visible in the image below"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFV_Captcha" runat="server" ControlToValidate="txt_Captcha"
                                            ErrorMessage="Please Enter the charcters visible in the box below" Display="Dynamic"
                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
    
                                   <tr>
                                    <td align="center" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        &nbsp;
                                    </td>
                                    <td align="center" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <img id="chapthca" runat="server" alt="Captcha" src="~/JpegImage.aspx" />
                                          <a href="javascript:void(0);" onclick="Captcha();" > 
                                           <img id="Img1" runat="server" alt="Captcha" src="~/Images/Refresh.ico" style="width:35px; height:35px" />
                                        </a>
                                    </td>
                                </tr> 
                                  
                                 <tr>
                                        <td colspan="2" align="center" style="font-family: tahoma; height: 30px; border-style: none solid solid solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            <asp:Button ID="btnValidate" OnClientClick="CheckData()" runat="server" Text="Validate" OnClick="btnValidate_Click"
                                                CssClass="button" />
                                            &nbsp;&nbsp;&nbsp;
                                            <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" OnClick="btn_Cancel_Click"
                                                CssClass="button" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" style="font-family: tahoma; height: 30px; border-style: none solid solid solid;
                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%" align="right" id="tblNewPass" runat="server" visible="false"
                                    cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="right" class="bold" style="border-left: 1px solid #C0C0C0; height: 30px;
                                            border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;
                                            font-family: tahoma; text-align: left; padding-left: 5px; width: 224px; border-style: solid;">
                                            User Name
                                        </td>
                                        <td align="left" style="font-family: tahoma; text-align: left; height: 30px; border-style: none solid solid none;
                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                            <asp:Label ID="lblUserID" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="bold" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                                            height: 30px; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;
                                            font-family: tahoma; text-align: left; padding-left: 5px; width: 224px; border-style: none solid solid solid;">
                                            New Password
                                        </td>
                                        <td align="left" style="font-family: tahoma; text-align: left; height: 30px; border-style: none solid solid none;
                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                            <asp:TextBox ValidationGroup="gp1" CssClass="textEntry" TextMode="Password" ID="txtNewPass"
                                                runat="server"></asp:TextBox><cc2:PasswordStrength ID="PasswordStrength1" runat="server"
                                                    MinimumLowerCaseCharacters="1" MinimumNumericCharacters="1" MinimumSymbolCharacters="1"
                                                    MinimumUpperCaseCharacters="1" PreferredPasswordLength="6" TargetControlID="txtNewPass">
                                                </cc2:PasswordStrength>
                                            &nbsp;
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="gp1" runat="server"
                                                ControlToValidate="txtNewPass" Display="Dynamic" ErrorMessage="Enter New Password"
                                                CssClass="Error"></asp:RequiredFieldValidator>                                            <asp:Label runat="server" ID="lbl" Text="Password must have atleast eight characters including one number, one special character, one upper case character and one lowercase character." />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="bold" style="border-left: 1px none #C0C0C0; height: 30px;
                                            border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;
                                            font-family: tahoma; text-align: left; padding-left: 5px; width: 224px; border-style: none solid solid solid;">
                                            Confirm Password
                                        </td>
                                        <td align="left" style="font-family: tahoma; text-align: left; height: 30px; border-style: none solid solid none;
                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                            <asp:TextBox ID="txtConPass" CssClass="textEntry" ValidationGroup="gp1" runat="server"
                                                TextMode="Password"></asp:TextBox>
                                            &nbsp;
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtConPass"
                                                Display="Dynamic" ErrorMessage="Enter Confirm Password" CssClass="Error"></asp:RequiredFieldValidator>
                                            <asp:CompareValidator ID="CompareValidator1" ValidationGroup="gp1" runat="server"
                                                ControlToCompare="txtNewPass" ControlToValidate="txtConPass" Display="Dynamic"
                                                ErrorMessage="New Password And Confirm Password not Match" CssClass="Error"></asp:CompareValidator>
                                        </td>
                                    </tr>
                                   <tr>
                                        <td colspan="2" style="font-family: tahoma; height: 30px; border-style: none solid solid solid;
                                            border-width: 1px; border-color: #C0C0C0" align="center">
                                            <asp:Label ID="lblMsg1" runat="server" ForeColor="Red"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" style="border-style: none solid solid solid; height: 30px;
                                            border-width: 1px; border-color: #C0C0C0">
                                            <asp:Button ID="btnChagePassword" ValidationGroup="gp1" runat="server" Text="Change Password"
                                                OnClientClick="return convertTomd5Forgot();" OnClick="btnChagePassword_Click"
                                                CssClass="button" />&nbsp;&nbsp;&nbsp;
                                            <asp:Button ID="btn_Cancel1" ValidationGroup="gp2" runat="server" Text="Cancel" OnClick="btn_Cancel1_Click"
                                                CssClass="button" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table id="tblMsg" runat="server" visible="false" width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="center" style="font-family: tahoma; height: 30px; border-style: none solid solid solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            <span style="font-size: 11pt"><em>Password has been changed successfully.</em></span>
                                            <br />
                                            <br />
                                            <br />
                                            <a href="AOLogin.aspx" onclick="javascript:void(0);" style="font-size: X-Small; font-family: tahoma;
                                                color: #3B5998; font-weight: bold;">Return to Login</a>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

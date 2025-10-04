<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword" Title="" %>

<%@ Register Src="~/UserControl/ChangePassword.ascx" TagName="ChangePassword" TagPrefix="CNG" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

       <script language="javascript" type="text/javascript">

           function convertTomd5ChangePasswordComman() {
               var passw = /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9])(?!.*\s).{8,15}$/;
               if (document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value.match(passw)) {
                   if (document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtOldPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtConPwd.value != "") {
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

                       var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtOldPwd.value, document.forms[0].challenge.value);
                       document.forms[0].ctl00$ContentMainINSIDE$ucchange$fssai1.value = randomstring + passstring + randomstring1;

                       randomstring = '';
                       randomstring1 = '';
                       for (var i = 0; i < string_length; i++) {
                           var rnum = Math.floor(Math.random() * chars.length);
                           randomstring += chars.substring(rnum, rnum + 1);
                       }
                       for (var j = 0; j < string_length; j++) {
                           var rnum1 = Math.floor(Math.random() * chars.length);
                           randomstring1 += chars.substring(rnum1, rnum1 + 1);
                       }

                       var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value, document.forms[0].challenge.value);
                       document.forms[0].ctl00$ContentMainINSIDE$ucchange$fssai2.value = randomstring + passstring + randomstring1;

                       if (document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtOldPwd.value == document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value) {
                           alert("Old Password and New Password can not be Same.");
                           return false;
                       }
                       // security audit
                       else if (document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtConPwd.value != document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value) {
                           alert("New Password and Confirm Password does not Match.");
                           return false;
                       }
                       else { // security audit
                           document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtOldPwd.value = randomstring1;
                           document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtNewPwd.value = randomstring;
                           document.forms[0].ctl00$ContentMainINSIDE$ucchange$txtConPwd.value = randomstring;

                           return true;
                       }


                   }
                   else {
                       alert("Please enter Old Password, New Password and Confirm Password")

                       return false;
                   }
               }
               else {
                   alert('Password not in required format...!')
                   return false;
               }


           }

           function Captcha() {
               //debugger;
               var captchatextBox = document.getElementById('ctl00_ContentMainINSIDE_ucchange_txt_Captcha');
               captchatextBox.value = "";
               var img = document.getElementById('ctl00_ContentMainINSIDE_ucchange_chapthca');
               img.src = "../JpegImage.aspx?id=" + Math.random();
           }
       </script>

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>

    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Change Password</legend>
                    <CNG:ChangePassword ID="ucchange" runat="server" />
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

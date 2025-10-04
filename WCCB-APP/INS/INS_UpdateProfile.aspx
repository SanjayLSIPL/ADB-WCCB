<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="INS_UpdateProfile.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="INS_INS_UpdateProfile" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Src="~/UserControl/ChangePassword.ascx" TagName="Changepass" TagPrefix="Chapass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="javascript" type="text/javascript">

function convertTomd5ChangePasswordComman(){

    if (document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtOldPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtNewPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtConPwd.value != "") {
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

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtOldPwd.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$fssai1.value = randomstring + passstring + randomstring1;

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

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtNewPwd.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$fssai2.value = randomstring + passstring + randomstring1;

       if(document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtOldPwd.value==document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtNewPwd.value)
       {
        alert("Old Password and New Password can not be Same.");
       return false;
       }
       else
       {
        return true;
       }

         
    }
    else {
        alert("Please enter Old Password, New Password and Confirm Password")

        return false;
    }
}
    </script>

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px; margin-top: 20px;">
        <legend style="margin: 0;">Personal Details</legend>
        <table align="center" width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Name
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblName" runat="server"></asp:Label>
                </td>
                <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Designation
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblDesig" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;City
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblCity" runat="server"> </asp:Label>
                </td>
                <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;State
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblState" runat="server"> </asp:Label>
                </td>
            </tr>
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Email
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblEmail" runat="server"> </asp:Label>
                </td>
                <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Phone
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                    &nbsp;&nbsp;<asp:Label ID="lblPhone" runat="server"> </asp:Label>
                </td>
            </tr>
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Mobile
                </td>
                <td width="75%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;" colspan="3">
                    &nbsp;&nbsp;<asp:Label ID="lblMobile" runat="server"> </asp:Label>
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset runat="server" id="FldrofileUpdate" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Update Profile</legend>
        <table id="tblProfileUpdate" width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Email
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                    &nbsp;&nbsp;<asp:TextBox ID="txtEmail" autocomplete="off" runat="server"></asp:TextBox><asp:RequiredFieldValidator
                        ID="rfvemail" runat="server" ErrorMessage="Required Field." CssClass="Error"
                        ControlToValidate="txtEmail"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                            CssClass="Error" ID="rexpEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email-ID not in correct format."
                            Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </td>
                <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Phone
                </td>
                <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                    &nbsp;&nbsp;<asp:TextBox ID="txtPhone" runat="server"  autocomplete="off" onkeypress="return isNumberKey(event);"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                    width: 25%; height: 25px;" class="bold">
                    &nbsp;&nbsp;Mobile
                </td>
                <td width="75%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; padding-left: 5px; height: 25px;" colspan="3">
                    &nbsp;&nbsp;<asp:TextBox ID="txtMobile" autocomplete="off" runat="server" onkeypress="return isNumberKey(event);"></asp:TextBox><asp:RequiredFieldValidator
                        ID="rfvMobile" CssClass="Error" ControlToValidate="txtMobile" ErrorMessage="Required Field."
                        runat="server"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr id="TR_Error" visible="false" runat="server" style="height: 25px">
                <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                            background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_Error" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                            background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #006400;">
                            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="width: 50%; height: 35px;" colspan="2" align="right">
                    <asp:Button ID="btnPrfUpdate" runat="server" Text="Update Profile" Width="120px"
                        CssClass="button" OnClick="btnPrfUpdate_Click" />
                </td>
                <td style="width: 50%" colspan="2" align="left">
                    <asp:Button ID="btnResetUpdate" runat="server" Text="Reset" Width="70px" CssClass="button"
                        OnClick="btnResetUpdate_Click" />
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset runat="server" id="FldChangePass" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;" visible="false">
        <legend style="margin: 0;">Change Password</legend>
        <Chapass:Changepass runat="server" ID="UCChangepass" />
    </fieldset>
</asp:Content>

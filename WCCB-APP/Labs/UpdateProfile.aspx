<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" MaintainScrollPositionOnPostback="true"
    AutoEventWireup="true" CodeFile="UpdateProfile.aspx.cs" Inherits="Labs_UpdateProfile"
    Title="Untitled Page" %>

<%@ Register Src="~/UserControl/ChangePassword.ascx" TagName="Changepass" TagPrefix="Chapass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/Validations.js" type="text/javascript"></script>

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

    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend style="margin: 0;">Personal Details</legend>
                    <table align="center" width="100%" border="0" align="center" cellpadding="0" cellspacing="0">
                        <tr style="height: 25px">
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Name
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Email
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:Label ID="lblEmail" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px">
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Address
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:Label ID="lblAdd" runat="server"> </asp:Label>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab City
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:Label ID="lblcity" runat="server"> </asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px">
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;lab State
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:Label ID="lblState" runat="server"> </asp:Label>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;lab Phone
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:Label ID="lblPhone" runat="server"> </asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px">
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Mobile
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:Label ID="lblMobile" runat="server"> </asp:Label>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Fax Number
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:Label ID="lblFax" runat="server"> </asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset2" class="login">
                    <legend style="margin: 0;">Update Profile</legend>
                    <table align="center" width="100%" cellpadding="0" cellspacing="0" class="imagetable1">
                        <tr>
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Email
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvemail" runat="server" ErrorMessage="Required Field."
                                    CssClass="Error" ControlToValidate="txtEmail" ValidationGroup="G"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        CssClass="Error" ID="rexpEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email-ID not in correct format."
                                        Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Address
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Height="25px" Width="250"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="G" runat="server"
                                    ErrorMessage="Required Field." CssClass="Error" ControlToValidate="txtAddress"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;lab Phone
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
                                <asp:TextBox ID="txtPhone" runat="server" MaxLength="11" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="G" runat="server"
                                    ErrorMessage="Required Field." CssClass="Error" ControlToValidate="txtPhone"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Lab Mobile
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; height: 25px;">
                                <asp:TextBox ID="txtMobile" runat="server" MaxLength="11" onkeypress="return isNumberKey(event);"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;&nbsp;Fax Number
                            </td>
                            <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px; width: 75%; height: 25px;" colspan="3">
                                <asp:TextBox ID="txtFax" runat="server" MaxLength="11" onkeypress="return isNumberKey(event);"></asp:TextBox>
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
                            <td style="width: 50%; height: 35px; margin-right: 0; margin-top: 25px" colspan="2"
                                align="right">
                                <asp:Button ID="btnPrfUpdate" runat="server" Text="Update Profile" ValidationGroup="G"
                                    Width="120px" CssClass="button" OnClick="btnPrfUpdate_Click" />
                            </td>
                            <td style="width: 50%; margin-left: 0; margin-top: 25px" colspan="2" align="left">
                                <asp:Button ID="btnResetUpdate" runat="server" Text="Reset" Width="70px" CssClass="button"
                                    OnClick="btnResetUpdate_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset3" class="login">
                    <legend style="margin: 0;">Change Password</legend>
                    <Chapass:Changepass runat="server" ID="UCChangepass" />
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

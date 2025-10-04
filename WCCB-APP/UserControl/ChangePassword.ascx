<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.ascx.cs"
    Inherits="UserControl_ChangePassword" %>
<%--<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<link href="../CSS/default.css" rel="stylesheet" type="text/css" />--%>



<script language="javascript" type="text/javascript">
    function checkSpace(e) {
        if (e.keyCode == 32) {
            alert("Spacebar is restricted")
            return false;
        }
    };
      
</script>

<input id="fssai1" runat="server" type="hidden" />
<input id="fssai2" runat="server" type="hidden" />
<input id="fssai3" runat="server" type="hidden" />
<input name="challenge" type="hidden" value="$$CHALLENGE" />
<table width="100%" align="center" border="0" cellpadding="0" cellspacing="0">
    <tr>
        <td class="bold" style="border-style: solid solid none solid; height: 25px; border-width: 1px;
            border-color: #C0C0C0; width: 25%;">
            &nbsp;&nbsp;Logged In As
        </td>
        <td style="border-style: solid solid none none; height: 25px; border-width: 1px;
            border-color: #C0C0C0; width: 25%;">
            &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_LggdIn"></asp:Label>
        </td>
        <td class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
            border-width: 1px; border-color: #C0C0C0; ">
            &nbsp;&nbsp;Account Type
        </td>
        <td style="width: 25%; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;">
            &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_AccType"></asp:Label>
        </td>
    </tr>
    <tr style="height: 25px">
        <td height="20" align="left" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;"
            class="bold">
            &nbsp;&nbsp;Old Password
        </td>
        <td width="75%" colspan="3" align="left" style="border-style: solid solid solid none;
            border-width: 1px; border-color: #C0C0C0; height: 25px;">
            &nbsp;&nbsp;<asp:TextBox ID="txtOldPwd" runat="server" TextMode="Password" onkeypress="return checkSpace(event);"></asp:TextBox><asp:RequiredFieldValidator
                ID="rfvOldPass" runat="server" ControlToValidate="txtOldPwd" ErrorMessage="Required Field."
                ValidationGroup="ChgPass" CssClass="Error"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;"
            class="bold">
            &nbsp;&nbsp;New Password
        </td>
        <td width="75%" colspan="3" align="left" style="border-style: solid solid solid none;
            border-width: 1px; border-color: #C0C0C0; height: 25px;">
            &nbsp;&nbsp;<asp:TextBox ID="txtNewPwd" runat="server" TextMode="Password" onkeypress="return checkSpace(event);"></asp:TextBox><asp:RequiredFieldValidator
                ID="rfvNewPass" runat="server" ControlToValidate="txtNewPwd" ErrorMessage="Required Field."
                ValidationGroup="ChgPass" CssClass="Error"></asp:RequiredFieldValidator>
            <br /><asp:Label ForeColor="Red" runat="server" ID="lbl" Text="Password must have atleast eight characters including one number, one special character, one upper case character and one lowercase character." />
        </td>
    </tr>
    <tr style="height: 25px">
        <td height="20" align="left" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;"
            class="bold">
            &nbsp;&nbsp;Confirm Password
        </td>
        <td width="75%" colspan="3" align="left" style="border-style: solid solid solid none;
            border-width: 1px; border-color: #C0C0C0; height: 25px;">
            &nbsp;&nbsp;<asp:TextBox ID="txtConPwd" runat="server" TextMode="Password" onkeypress="return checkSpace(event);"></asp:TextBox><asp:RequiredFieldValidator
                ID="rfvConPass" runat="server" ControlToValidate="txtConPwd" ErrorMessage="Required Field."
                ValidationGroup="ChgPass" CssClass="Error"></asp:RequiredFieldValidator>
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
                                           <img id="Img1" draggable="false" runat="server" alt="Captcha" src="~/Images/Refresh.ico" style="width:35px; height:35px" />
                                        </a>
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
        <td style="width: 100%" colspan="4">
            <table width="100%" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 100%;" align="center">
                        <asp:Button ID="btnChgPass" runat="server" Text="Update Password" ValidationGroup="ChgPass"
                            OnClientClick="return convertTomd5ChangePasswordComman();" Width="120px" CssClass="button"
                            OnClick="btnChgPass_Click" />&nbsp;&nbsp;&nbsp;&nbsp
                            <asp:Button ID="btnCencel" Visible ="false" runat="server" Text="Cencel" Width="120px" CssClass="button"
                            OnClick="btnCencel_Click" />&nbsp;&nbsp&nbsp;&nbsp
                            <asp:Button ID="btnReset" runat="server" Text="Reset" Width="120px" CssClass="button"
                            OnClick="btnReset_Click" />
                    </td>
                    
                </tr>
            </table>
        </td>
        <%--<td align="left" style="width: 25%; font-weight: bold;">
        </td>
        <td align="left" style="width: 75%; font-weight: bold;">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button
                ID="btnChgPass" runat="server" Text="Update Password" ValidationGroup="ChgPass"
                OnClientClick="return convertTomd5Change();" Width="120px" CssClass="button"
                OnClick="btnChgPass_Click" />
            <asp:Button ID="btnCencel" runat="server" Text="Reset" Width="60px" CssClass="button"
                OnClick="btnCencel_Click" />
        </td>--%>
    </tr>
</table>

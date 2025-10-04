<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PaymentDD.aspx.cs" Inherits="CHA_PaymentDD" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="AppDetails" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("You cannot select a date greater than today!");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }

        }

    </script>

    <asp:ScriptManager ID="script" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td align="center" colspan="4">
                <fieldset runat="server" id="Fieldset2" class="login" style="margin-top: 0;">
                    <legend>Payment Through Demand Draft</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>
                                <fieldset runat="server" id="Fieldset1" class="login" style="margin-top: 0;">
                                    <legend>Consignment Details</legend>
                                    <uc:AppDetails ID="AppDetails" runat="server" />
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <fieldset runat="server" id="Fieldset3" class="login" style="margin-top: 0;">
                                    <legend>Demand Draft Detail(s)</legend>
                                    <table width="100%" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td height="25px" align="left" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                                                padding-left: 5px;" colspan="1">
                                                No. of Sample
                                            </td>
                                            <td height="25px" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                                border-color: #C0C0C0; width: 25%; padding-left: 5px;" colspan="1">
                                                <asp:Label ID="lblSample" runat="server"></asp:Label>
                                            </td>
                                            <td height="25px" style="border-style: solid solid solid none; border-width: 1px;
                                                border-color: #C0C0C0; width: 25%" align="left" colspan="1">
                                                &nbsp;
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: solid solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; font-weight: bold;">
                                                Total Amount
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                                <asp:Label ID="lblGross" runat="server"></asp:Label>&nbsp;<asp:Image runat="server"
                                                    ID="Img_R" ImageUrl="../Images/R.jpg" AlternateText="Img" Width="12" Height="12" />
                                                <asp:Label ID="lblNetAmount" Visible="false" runat="server"></asp:Label>
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; padding-left: 5px;">
                                                Demand Draft in Favour of
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                                <asp:Label ID="lblFavour" runat="server" Text="FSSAI" Font-Bold="true" Font-Size="10pt"></asp:Label>
                                                <asp:Label ID="lblService" Visible="false" Text="0" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; font-weight: bold;">
                                                Demand Draft No.
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                                <asp:TextBox ID="txtDDNumber" runat="server" MaxLength="6" Width="98%"></asp:TextBox><br />
                                                <asp:RequiredFieldValidator ID="RFVDDN" runat="server" Display="Dynamic" ErrorMessage="&lt;br/&gt;Please Enter DD Number "
                                                    ValidationGroup="Submit" ControlToValidate="txtDDNumber" Width="98%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="Submit" runat="server"
                                                    ControlToValidate="txtDDNumber" ErrorMessage="Demand Draft No. should be 6 numeric digits."
                                                    Display="Dynamic" ValidationExpression="\d{6}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; padding-left: 5px;">
                                                Issue Date
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;" onkeypress="return false;"
                                                onpaste="return false;">
                                                <asp:TextBox ID="txtDDDate" runat="server" MaxLength="10" Width="88%"></asp:TextBox>
                                                <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                                <cc1:CalendarExtender ID="cal" runat="server" Format="dd/MM/yyyy" PopupButtonID="img_Cal"
                                                    TargetControlID="txtDDDate" OnClientDateSelectionChanged="checkDate">
                                                </cc1:CalendarExtender>
                                                <br />
                                                <asp:RequiredFieldValidator ID="RFVDDD" runat="server" Display="Dynamic" ErrorMessage="&lt;BR/&gt;Please Enter Issue Date"
                                                    ValidationGroup="Submit" ControlToValidate="txtDDDate" Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; padding-left: 5px;">
                                                Issuing Bank
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                                <asp:TextBox ID="txtIssueBank" runat="server" MaxLength="50" Width="98%"></asp:TextBox><br />
                                                <asp:RequiredFieldValidator ID="RFVIB" runat="server" Display="Dynamic" ValidationGroup="Submit"
                                                    ErrorMessage="<BR/>Please Enter Issuing Bank" ControlToValidate="txtIssueBank"
                                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ValidationGroup="Submit"
                                                    runat="server" ControlToValidate="txtIssueBank" ErrorMessage="Issuing Bank Field should only have alphabets"
                                                    Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; padding-left: 5px;">
                                                Branch Name
                                            </td>
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                                <asp:TextBox ID="txtBranch" runat="server" MaxLength="50" Width="98%"></asp:TextBox><br />
                                                <asp:RequiredFieldValidator ID="RFVB" runat="server" ValidationGroup="Submit" Display="Dynamic"
                                                    ErrorMessage="<BR/>Please Enter Branch Name" ControlToValidate="txtBranch" Width="98%"
                                                    CssClass="Error"></asp:RequiredFieldValidator><br />
                                                <asp:RegularExpressionValidator ID="RegExpVal35" ValidationGroup="Submit" runat="server"
                                                    ControlToValidate="txtBranch" ErrorMessage="Branch Name Field should only have alphabets"
                                                    Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                            </td>
                                        </tr>
                                        <tr id="Tr_Remark" runat="server" visible="false">
                                            <td height="25px" align="left" colspan="1" style="border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; padding-left: 5px;">
                                                Remark
                                            </td>
                                            <td height="25px" align="left" colspan="3" style="border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                                <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%">
                                    <tr>
                                        <td height="25px" align="center">
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                                    background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                </div>
                                            </div>
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                    background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #006400;">
                                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                </div>
                                            </div>
                                            <asp:Button ID="BtnSubmit" runat="server" Text="Submit" OnClick="BtnSubmit_Click"
                                                CssClass="button" ValidationGroup="Submit" Width="10%" />
                                            &nbsp;
                                            <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="button" ValidationGroup="Submit"
                                                OnClick="BtnUpdate_Click" Width="10%" />
                                            &nbsp;
                                            <asp:Button ID="Btn_GoBack" CssClass="button" runat="server" Text=" Go Back " Visible="false"
                                                OnClick="BtnCancel_Click" Width="10%" />
                                            &nbsp;
                                            <asp:Button ID="BtnCancel" CssClass="button" runat="server" Text="Cancel" OnClick="BtnCancel_Click"
                                                Width="10%" />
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

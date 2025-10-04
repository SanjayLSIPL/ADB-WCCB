<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="CHALicenseRenewal.aspx.cs" Inherits="CHA_CHALicenseRenewal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%-- <asp:UpdatePanel ID="Upnl" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                        <ContentTemplate>--%>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Validations.js"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

 


    <script type="text/javascript">
        //var defaultText = "Enter your text here";
        function WaterMark(txt, evt, Content) {
            if (txt.value.length == 0 && evt.type == "blur") {
                txt.style.color = "gray";
                txt.value = Content;
            }
            if (txt.value == Content && evt.type == "focus") {
                txt.style.color = "black";
                txt.value = "";
            }
        }
    </script>
        <script type="text/javascript">
            //  // For Pin Code;
            function LengthValidation(Flag) {
                if (Flag == 'P') {
                    txtPinCode = document.getElementById("<%=txtPinCode.ClientID %>");

                if (txtPinCode.value != "") {
                    if (txtPinCode.value.length < 6) {
                        alert('Pin Code can not be less than 6 digits.');
                        //  document.getElementById("<%=txtPinCode.ClientID %>").value = "";
                        document.getElementById("<%=txtPinCode.ClientID %>").focus();
                        return false;
                    }
                    else { return true; }
                }
            }
            // For Mobile
            if (Flag == 'M') {
                txtMobile = document.getElementById("<%=txtMobile.ClientID %>");

                if (txtMobile.value != "") {
                    if (txtMobile.value.length < 10) {
                        alert('Mobile number can not be less than 10 digits.');
                        //  document.getElementById("<%=txtMobile.ClientID %>").value = "";
                        document.getElementById("<%=txtMobile.ClientID %>").focus();
                        return false;
                    }
                    else { return true; }
                }
            }

        }
    </script>
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }

        .auto-style1 {
            height: 123px;
        }
    </style>

       <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div id="dvmain" runat="server">
        <%--       <asp:UpdatePanel ID="UPNL" runat="server">
            <ContentTemplate>--%>
        <table width="100%" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <table align="left" cellpadding="5" cellspacing="5" width="100%">
                        <tr>
                            <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99%;">
                                <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold"> Custom House Agent Profile Update Page</asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td>

                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                                  <tr>
                            <td>

                        
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 30px;">

                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td height="20" align="right" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 20%; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent License No.
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 15%; text-align: left; padding-left: 5px;">
                                            <asp:Label ID="lblChaLicense" CssClass="textEntry1" runat="server"
                                                Width="97%" MaxLength="15" Font-Bold="False"></asp:Label>

                                        </td>
                                        <td align="right" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent (CHA)/Company Name
                                        </td>
                                        <td align="left" width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                            <asp:Label runat="server" CssClass="textEntry1" ID="lblCompyName"
                                                Width="97%"></asp:Label>


                                        </td>
                                    </tr>



                                </table>
                            </td>
                        </tr>

                        <tr>
                            <td class="auto-style1">
                                <fieldset runat="server" id="Fieldset4">
                                    <legend>Choose Which Detail You Want to Change/Update  </legend>

                                    <asp:CheckBoxList ID="chklst" runat="server" RepeatDirection="Horizontal" Width="100%" CellPadding="3" CellSpacing="3" RepeatColumns="4" OnSelectedIndexChanged="chklst_SelectedIndexChanged" AutoPostBack="True">
                                    </asp:CheckBoxList>
                                </fieldset>
                            </td>
            </tr>

            <tr id="trRegDetails" runat="server">
                <td>
                    <fieldset runat="server" id="fldRegDetails" class="login">
                        <legend>Customs Registration Detail(s)</legend>
                        <table width="100%" cellpadding="0" cellspacing="0">
                            <tr id="trChaLicenseNo" runat="server">
                                <td height="20" align="right" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent License No&nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px solid #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; padding-left: 5px" colspan="3">
                                    <asp:TextBox ID="txtChaLicense" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                        Width="97%" MaxLength="15"></asp:TextBox>
                                    <br />
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtChaLicense"
                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABCDE2345FGH001">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RegularExpressionValidator CssClass="Error" ID="RegularExpressionValidator1"
                                        ValidationGroup="GP1" runat="server" ControlToValidate="txtChaLicense" ErrorMessage="License no. format should be like ABCDE2345FGH001."
                                        Display="Dynamic" ValidationExpression="^[A-Za-z]{5}[0-9]{4}[A-Za-z]{3}[0-9]{3}$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator runat="server" ID="req" ControlToValidate="txtChaLicense"
                                        Display="Dynamic" ErrorMessage="CHA License Required." ValidationGroup="GP1"
                                        CssClass="Error"></asp:RequiredFieldValidator>
                                    &nbsp;
                                </td>
                            </tr>
                            <tr id="trCHAliceValidty" runat="server">
                                <td align="right" style="border-style: solid solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Date Of Issue&nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td align="left" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;padding-left: 5px">
                                    <asp:TextBox runat="server" ValidationGroup="GP1" CssClass="textEntry1" ID="txtIssueDate"
                                        MaxLength="10" onkeypress="return isBackDel(event);" onkeyup="return false;"
                                        Width="97%"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtIssueDate"
                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:CalendarExtender ID="CE_txtIssueDate" TargetControlID="txtIssueDate" Format="dd/MM/yyyy"
                                        OnClientDateSelectionChanged="checkDategreater" runat="server">
                                    </cc1:CalendarExtender>
                                    <br />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="txtIssueDate"
                                        Display="Dynamic" ErrorMessage="License issue date Required." ValidationGroup="GP1"
                                        CssClass="Error"></asp:RequiredFieldValidator>
                                </td>
                                <td height="20" align="right" style="border-style: solid solid solid solid; width: 25%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Valid Upto&nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td align="left" style="border-width: 1px; border-color: #C0C0C0; border-style: solid solid solid none; text-align: left;padding-left: 5px">
                                    <asp:TextBox runat="server" CssClass="textEntry1" ValidationGroup="GP1" ID="txtValidDate"
                                        MaxLength="10" onkeypress="return false;" onkeyup="return false;" Width="97%"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtValidDate"
                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtValidDate" OnClientDateSelectionChanged="checkDateless">
                                    </cc1:CalendarExtender>
                                    <br />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="txtValidDate"
                                        Display="Dynamic" ErrorMessage="License Valid upto date Required." ValidationGroup="GP1"
                                        CssClass="Error"></asp:RequiredFieldValidator>
                                </td>

                            </tr>
                            <tr id="trCHALicense" runat="server">
                                <td height="20" align="right" style="border-style: none solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; width: 400px;">Scanned Copy of CHA License&nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <asp:FileUpload ID="FlpChaLicences" CssClass="textEntry1" onkeypress="return false"
                                                Width="300px" runat="server" />
                                            <asp:Button ID="BtnAttached" CssClass="button" OnClick="BtnAttached_Click" runat="server"
                                                ValidationGroup="CHA2" Text="Attach" ToolTip="Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded."></asp:Button>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="BtnAttached" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:HyperLink ID="HypView" runat="server" Target="_blank" Text="View CHA License"
                                        Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        Font-Underline="false"></asp:HyperLink>

                                    <asp:LinkButton ID="HypDelete" runat="server" OnClick="HypDelete_Click" Visible="False"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want to delete this Document?');">Delete CHA License</asp:LinkButton>

                                    <asp:Label ID="lblChaLicenseMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>

                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" ControlToValidate="FlpChaLicences"
                                        Display="Dynamic" ErrorMessage="Attach Copy of CHA License."
                                        ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                    <%--<asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FlpChaLicences"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="CHA2" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                    <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FlpChaLicences"
                                        Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,pdf,gif,png,jpg,jpeg and txt files can be uploaded."
                                        ValidationExpression="[a-zA-Z\\].*(.pdf|.PDF|.doc|.DOC|.docx|.DOCX|.gif|.GIF|.png|.PNG|.jpg|.JPG|.jpeg|.JPEG)$"
                                         ValidationGroup="CHA2" CssClass="Error"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="trCHAPhoto" runat="server">
                                <td align="right" style="border-style: none solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">Scanned Copy of Photo ID Proof&nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                    <asp:FileUpload ID="FlpIDProof" onkeypress="return false" Width="300px" CssClass="textEntry1"
                                        runat="server" />
                                    <asp:Button ID="BtnAttachedID" runat="server" CssClass="button" OnClick="BtnAttachedID_Click"
                                        Text="Attach" ValidationGroup="CHA1" ToolTip="Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded."></asp:Button>
                                    <asp:HyperLink ID="hypViewID" Target="_blank" runat="server" Text="View ID Proof"
                                        Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        Font-Underline="false"></asp:HyperLink>
                                    &nbsp;
                                <asp:LinkButton ID="lnkDeleteID" runat="server" OnClick="lnkDeleteID_Click" Visible="False"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want to delete this Document?');">Delete ID Proof</asp:LinkButton>
                                    <asp:Label ID="lblErrAttachedID" runat="server" Visible="false" ForeColor="Red"></asp:Label><br />
                                    <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="FlpIDProof"
                                        Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded."
                                        ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG |.jpeg|.JPEG|.pdf|.PDF|.doc|.DOC|.docx|.DOCX)$"
                                        ValidationGroup="CHA1" CssClass="Error"></asp:RegularExpressionValidator>
                                </td>
                            </tr>

                            <asp:HiddenField ID="hdnIssuedLocation" runat="server" />
                            <asp:HiddenField ID="hdnportId" runat="server" />
                            <asp:HiddenField ID="hdnLicenseCopy" runat="server" />
                        </table>
                    </fieldset>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
        </td>
                    </tr>
                    <tr>
                        <td>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr id="trBDetails" runat="server">
                                    <td>
                                        <fieldset runat="server" id="Fieldset1" class="login">
                                            <legend>Business Detail(s)</legend>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr id="trChaName" runat="server">
                                                    <td align="right" style="border: 1px solid #C0C0C0; width: 35%; height: 20px; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent (CHA)/Company Name&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; height: 20px; text-align: left;">
                                                        <asp:TextBox ID="txtCompyName" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                                            Width="97%" MaxLength="200"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtCompyName"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABC Shipping">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="txtCompyName"
                                                            Display="Dynamic" ErrorMessage="Custom House Agent (CHA)/Company Name Required."
                                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td align="right" colspan="3" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; height: 20px; font-weight: bold; text-align: left; padding-left: 5px;">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr id="trChaRegAdd" runat="server">
                                                    <td height="20" align="right" style="border-style: solid solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Registered Address&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" colspan="2" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                                        <asp:TextBox ID="txtChaAdd1" Width="97%" CssClass="textEntry1" ValidationGroup="GP1"
                                                            TextMode="MultiLine" runat="server" MaxLength="180"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtChaAdd1"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Registered address which you provided in the license">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="txtChaAdd1"
                                                            Display="Dynamic" ErrorMessage="Registered Address Required." ValidationGroup="GP1"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td align="right" style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">City&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                                        <asp:TextBox ID="txtCityName" ValidationGroup="GP1" CssClass="textEntry1" onkeypress="return isCharKey(event);"
                                                            runat="server" MaxLength="50" Width="97%"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtCityName"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator7" ControlToValidate="txtCityName"
                                                            Display="Dynamic" ErrorMessage="City Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr id="trChaRegState" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; border-width: 1px; width: 27%; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">State&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        align="left">
                                                        <asp:DropDownList runat="server" ValidationGroup="GP1" ID="ddlState" CssClass="textEntry1"
                                                            Font-Names="tahoma" Width="99%" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B">
                                                        </asp:DropDownList>
                                                        <br />
                                                        <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="GP1" ID="RFCHA10" runat="server"
                                                            ErrorMessage="Select State" Display="Dynamic" ControlToValidate="ddlState" InitialValue="0"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td align="right" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%">Pin&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; height: 20px; text-align: left;">
                                                        <asp:TextBox ID="txtPinCode" ValidationGroup="GP1" CssClass="textEntry1" runat="server"
                                                            Width="97%" onkeypress="return isNumberKey(event);" MaxLength="6" ToolTip="Please enter here the pin number of your area" onblur="return LengthValidation('P');"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtPinCode"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 123456">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator8" ControlToValidate="txtPinCode"
                                                            Display="Dynamic" ErrorMessage="Pincode Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr id="trChaEmail" runat="server">
                                                    <td height="20" align="right" style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">E Mail&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        align="left">
                                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="textEntry1" ValidationGroup="GP1"
                                                            MaxLength="50" Width="97%"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtEmail"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: abc@xyz.com">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator9" ControlToValidate="txtEmail"
                                                            Display="Dynamic" ErrorMessage="Email Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator CssClass="Error" ID="RexpC3" ValidationGroup="CHA"
                                                            runat="server" ControlToValidate="txtEmail" ErrorMessage="Email-ID not in correct format."
                                                            Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                    </td>
                                                    <td align="right" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%"></td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"></td>
                                                </tr>

                                                <tr id="trChaMobile" runat="server">
                                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Mobile No&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        align="left">
                                                        <asp:TextBox ID="txtMobile" runat="server" CssClass="textEntry1" ValidationGroup="GP1"
                                                            onkeypress="return isNumberKey(event);" onblur="return LengthValidation('M');" MaxLength="10" Width="97%"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtMobile"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 9999999999">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator10" ControlToValidate="txtMobile"
                                                            Display="Dynamic" ErrorMessage="Mobile No. Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td align="right" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%"></td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"></td>
                                                </tr>
                                                <tr id="trCHAAdd1" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">Supporting Document 1&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" colspan="4" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:FileUpload ID="FUAddress1" onkeypress="return false" Width="300px" CssClass="textEntry1"
                                                            runat="server" />
                                                        <asp:Button ID="btnAdd1" runat="server" CssClass="button"
                                                            Text="Attach" ValidationGroup="CHA1" ToolTip="Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded." OnClick="btnAdd1_Click"></asp:Button>
                                                        <asp:HyperLink ID="HypViewAdd1" Target="_blank" runat="server" Text="View ID Proof"
                                                            Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            Font-Underline="false"></asp:HyperLink>
                                                        &nbsp;
                                <asp:LinkButton ID="lnkDeleteAdd1" runat="server" Visible="False"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want to delete this Document?');" OnClick="lnkDeleteAdd1_Click">Delete ID Proof</asp:LinkButton>
                                                        <asp:Label ID="lblAdd1" runat="server" Visible="false" ForeColor="Red"></asp:Label><br />


                                                      <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator11" ControlToValidate="FUAddress1"
                                                            Display="Dynamic" ErrorMessage="Attach Copy of Supporting Document1."
                                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="FUAddress1"
                                                            CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                            ValidationGroup="CHA1" Width="90%"></asp:RegularExpressionValidator>
                                                       <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="FUAddress1"
                                                            Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG |.jpeg|.JPEG|.pdf|.PDF|.doc|.DOC|.docx|.DOCX)$"
                                                            ValidationGroup="CHA1" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                                    </td>
                                                </tr>

                                                <tr id="trCHAAdd2" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">Supporting Document 2
                                                    </td>
                                                    <td align="left" colspan="4" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:FileUpload ID="FUAddress2" onkeypress="return false" Width="300px" CssClass="textEntry1"
                                                            runat="server" />
                                                        <asp:Button ID="btnAdd2" runat="server" CssClass="button"
                                                            Text="Attach" ValidationGroup="CHA1" ToolTip="Only pdf,gif,png,jpg and jpeg files can be uploaded." OnClick="btnAdd2_Click"></asp:Button>
                                                        <asp:HyperLink ID="HypViewAdd2" Target="_blank" runat="server" Text="View ID Proof"
                                                            Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            Font-Underline="false"></asp:HyperLink>
                                                        &nbsp;
                                <asp:LinkButton ID="lnkDeleteAdd2" runat="server" Visible="False"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want to delete this Document?');" OnClick="lnkDeleteAdd2_Click">Delete ID Proof</asp:LinkButton>
                                                        <asp:Label ID="lblAdd2" runat="server" Visible="false" ForeColor="Red"></asp:Label><br />
                                               <%--        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator12" ControlToValidate="FUAddress2"
                                                            Display="Dynamic" ErrorMessage="Attach Copy of Supporting Document2."
                                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="FUAddress2"
                                                            Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,doc,docx,gif,png,jpg and jpeg files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG |.jpeg|.JPEG|.pdf|.PDF|.doc|.DOC|.docx|.DOCX)$"
                                                            ValidationGroup="CHA1" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </td>
                                                </tr>

                                            </table>
                                        </fieldset>
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER2" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER2"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr runat="server" id="TR_PORT">
            <td colspan="4" >
                <fieldset style="margin: 0;" runat="server" id="Fieldset5">
                    <legend>PORTS ASSOCIATED To CUSTOM HOUSE AGENT'S ACCOUNT</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                         <tr>
                         <td style="border-style: Solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"
                                align="right" id="Td1" runat="server" width="25%" class="bold">
                             Active Ports
                            </td>
                            <td colspan="3" id="Td2"  align="left"  runat="server" style=" 
                                text-align: left; border-style: Solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:CheckBoxList ID="chkPort" runat="server" RepeatColumns="4"  
                                     
                                    RepeatDirection="Horizontal"  AutoPostBack="false"
                                    onselectedindexchanged="chkPort_SelectedIndexChanged" CellPadding="3" CellSpacing="3" Width="100%" >
                                </asp:CheckBoxList>
                                <br />
                                <asp:Label ID="lblMsg" runat="server" Text="* Master Port Can not be changed."  Visible="false"  ForeColor="red" Font-Size="Smaller"></asp:Label> 
                            </td>
                        </tr>           
                                
                    </table>
                </fieldset>
            </td>
        </tr>
                                <tr id="trAlreadyAddedAuth" runat="server">
                                    <td colspan="2">
                                        <asp:Panel runat="server" ID="Panel1">
                                            <fieldset runat="server" id="Fieldset3" class="login">
                                                <legend>Already Added Authorized Person's Detail(s)</legend>
                                                <asp:GridView ID="GVAlreadyAddedAuth" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                                    EmptyDataText="No Authorized person added by CHA.." EmptyDataRowStyle-HorizontalAlign="Center">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Name" DataField="CHA_AuthPerson" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                        <asp:BoundField HeaderText="Designation" DataField="Designation" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                        <asp:BoundField HeaderText="Email" DataField="Email" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                        <asp:BoundField HeaderText="Mobile" DataField="Mobile" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                        <asp:BoundField HeaderText="City" DataField="City" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                        <asp:BoundField HeaderText="Port" DataField="Port" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                            ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                    </Columns>
                                                </asp:GridView>
                                            </fieldset>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr id="trAuthPerDetails" runat="server">
                                    <td colspan="2">
                                        <asp:Panel runat="server" ID="pnl">
                                            <fieldset runat="server" id="Fieldset2" class="login">
                                                <legend>Authorized Person's Detail(s)</legend>
                                           <%--     <asp:UpdatePanel ID="gvauth" runat="server" UpdateMode="Always">
                                                    <ContentTemplate>--%>



                                                        <asp:GridView ID="GVAuthorizedPersons" runat="server" CssClass="mGrid1" Width="100%"
                                                            AutoGenerateColumns="False" ShowFooter="True" OnRowEditing="GVAuthorizedPersons_RowEditing"
                                                            OnRowCancelingEdit="GVAuthorizedPersons_RowCancelingEdit" OnRowUpdating="GVAuthorizedPersons_RowUpdating"
                                                            OnRowCommand="GVAuthorizedPersons_RowCommand" OnRowDataBound="GVAuthorizedPersons_RowDataBound">
                                                            <Columns>
                                                                <%--  <asp:TemplateField HeaderText="Sr No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>                                        
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    <FooterStyle HorizontalAlign="Center" Width="4%" />
                                </asp:TemplateField>--%>
                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdn_Srno" runat="server" Value='<%#Container.DataItemIndex+1 %>' />
                                                                        <asp:Label ID="lblName" Text='<%#Eval("CHA_AuthPerson") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:TextBox ID="txtName1" ValidationGroup="GP2" MaxLength="100" onkeypress="return isCharKey(event);"
                                                                            CssClass="textEntry1" ToolTip="Please enter here the name of your authorized person"
                                                                            runat="server"></asp:TextBox>
                                                                        <font size="1" color="red">*</font>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtName1"
                                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Name">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator15" ControlToValidate="txtName1"
                                                                            Display="Dynamic" ErrorMessage="Name Required." ValidationGroup="RCMCBank" CssClass="Error"></asp:RequiredFieldValidator>
                                                                    </FooterTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDesignamtion" Text='<%#Eval("Designation") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:TextBox ID="txtAoDesignation1" ValidationGroup="GP2" onkeypress="return isCharKey(event);"
                                                                            CssClass="textEntry1" runat="server" ToolTip="Please enter here the designation of your authorized person"
                                                                            MaxLength="50"></asp:TextBox><font size="1" color="red">*</font>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtAoDesignation1"
                                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator16" ControlToValidate="txtAoDesignation1"
                                                                            Display="Dynamic" ErrorMessage="Designation Required." ValidationGroup="RCMCBank"
                                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                                    </FooterTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Email">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                                                        <asp:Label ID="lblEmail" Text='<%#Eval("Email") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:TextBox ID="txtEmail1" ValidationGroup="GP2" MaxLength="100" CssClass="textEntry1"
                                                                            runat="server" ToolTip="Please enter here the email address of your authorized person"></asp:TextBox>
                                                                        <font size="1" color="red">*</font>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtEmail1"
                                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="abc@xyz.com">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator17" ControlToValidate="txtEmail1"
                                                                            Display="Dynamic" ErrorMessage="Email ID Required." ValidationGroup="RCMCBank"
                                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                                        <asp:RegularExpressionValidator ID="RegExpVal73" ValidationGroup="RCMCBank" runat="server"
                                                                            CssClass="Error" ControlToValidate="txtEmail1" ErrorMessage="Email-ID not in correct format."
                                                                            Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                                    </FooterTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Mobile">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                                                        <asp:Label ID="lblPhone" Text='<%#Eval("Mobile") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:TextBox ID="txtMobile1" ValidationGroup="GP2" onkeypress="return isNumberKey(event);"
                                                                            Width="90%" CssClass="textEntry1" runat="server" MaxLength="10" ToolTip="Please enter here the mobile number of your authorized person"></asp:TextBox>
                                                                        <font size="1" color="red">*</font>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="txtMobile1"
                                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="9999999999">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <br />
                                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator18" ControlToValidate="txtMobile1"
                                                                            Display="Dynamic" ErrorMessage="Mobile No. Required." ValidationGroup="RCMCBank"
                                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                                    </FooterTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="City">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                                                        <asp:Label ID="lblCity" Text='<%#Eval("City") %>' Width="60px" runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:TextBox ID="txtCity1" ValidationGroup="GP2" onkeypress="return isCharKey(event);"
                                                                            Width="90%" CssClass="textEntry1" MaxLength="50" runat="server" ToolTip="Please enter here the city of your authorized person"></asp:TextBox>
                                                                        <font size="1" color="red">*</font>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="txtCity1"
                                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Delhi">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <br />
                                                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator19" ControlToValidate="txtCity1"
                                                                            Display="Dynamic" ErrorMessage="City Required." ValidationGroup="RCMCBank" CssClass="Error"></asp:RequiredFieldValidator>
                                                                    </FooterTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Port Location">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="label6" runat="server" Visible="false">0</asp:Label>
                                                                        <asp:Label ID="lblPort" Text='<%#Eval("Port") %>' Width="100%" runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:ListBox ID="LstPort1" CssClass="textEntry1" ValidationGroup="GP2" Font-Names="tahoma"
                                                                            Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" Width="100%" runat="server"
                                                                            SelectionMode="Multiple" ToolTip="Select the port location for your authorized person, Press and hold CTRL key for multiple selection"></asp:ListBox>
                                                                        <font size="1" color="red">*</font>
                                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldValList" runat="server"
                                                                            ControlToValidate="LstPort1" CssClass="Error" ErrorMessage="Port Location" Display="Dynamic"></asp:RequiredFieldValidator>
                                                                    </FooterTemplate>
                                                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                                    <ItemStyle Width="20%" HorizontalAlign="Left" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Action">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                                            OnClick="lnkDelete_Click" ToolTip="Click here to DELETE this authorized person"
                                                                            OnClientClick="return confirm('Are you sure you want Delete?')" CommandArgument='<%#Eval("CHA_AuthPerson")%>'>
                                                                        </asp:LinkButton>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        &nbsp;&nbsp;
                                                <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" OnClick="btnAOpersonAdd_Click"
                                                    CssClass="button" Width="60px" runat="server" Text=" Add " />
                                                                        <%--   <asp:ValidationSummary ID="ValidationSummary2" ValidationGroup="RCMCBank" runat="server"
                                            HeaderText="The Following Field(s) are required :-" ShowMessageBox="false" ShowSummary="False"
                                            CssClass="Error" />--%>
                                                                    </FooterTemplate>
                                                                    <HeaderStyle Width="7%" HorizontalAlign="Center" />
                                                                    <ItemStyle Width="7%" HorizontalAlign="Center" />
                                                                    <FooterStyle HorizontalAlign="Center" Width="7%" />
                                                                </asp:TemplateField>
                                                                
                                                            </Columns>
                                                        </asp:GridView>
                                                         <div align="center" runat="server" id="Div3" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                     <asp:Label ID="lblCHARepresentative" runat="server" Text="Authorized Person's Detail(s) already added!!"></asp:Label>
                                              </div>-
                                          <%--          </ContentTemplate>

                                                </asp:UpdatePanel>--%>

                                             

                                            </fieldset>
                                        </asp:Panel>
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER3" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER3"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                      
                                <tr id="trRemarks" runat="server">
                                    <td style="padding: 5px;">
                                        <table width="100%" cellpadding="0" cellspacing="0">

                                            <tr>

                                                <td height="20" align="right" style="border-style: solid solid solid solid; width: 27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Remarks<font size="1" color="red">*</font>
                                                </td>
                                                <td colspan="3" align="center" style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <asp:TextBox ID="txtRemarks" Width="99%" CssClass="textEntry1" ValidationGroup="GP1"
                                                        TextMode="MultiLine" runat="server" MaxLength="180"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtRemarks"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remarks">
                                                    </cc1:TextBoxWatermarkExtender><br />
                                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="txtRemarks"
                                                        Display="Dynamic" ErrorMessage="Remarks Required." ValidationGroup="GP1"
                                                        CssClass="Error"></asp:RequiredFieldValidator>

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="trSubmit" runat="server">
                                    <td style="padding: 5px;">
                                        <table width="100%" cellpadding="0" cellspacing="0">

                                            <tr>
                                                <td colspan="2" align="center" style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">

                                                    <asp:Button ID="Btn_login" ValidationGroup="GP1" runat="server" Text="Go To The Login Page"
                                                        CssClass="button" Visible="false" OnClick="Btn_login_Click" CausesValidation="false" />
                                                    <asp:Button ID="btnSubmit" ValidationGroup="GP1" runat="server" Text="Submit" CssClass="button"
                                                        OnClick="btnSubmit_Click" />
                                                    <asp:Button Text="Cancel" runat="server" ID="btnCancel" CssClass="button" OnClick="btnCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>

                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER4" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER4"></asp:Label>
                                            </div>
                                        </div>


                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>

            <tr>
                <td>
                
                </td>

            </tr>
        </table>
     <%--       </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:PostBackTrigger ControlID="BtnAttached" />
                <asp:PostBackTrigger ControlID="BtnAttachedID" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </div>
     
    <div id="SC_DIV" visible="false" runat="server" align="center" style="width: 100%; padding-top: 100px; padding-bottom: 100px;">
        <div align="center" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label><br />
            <br />
            <asp:Button ID="Button1" ValidationGroup="GP1" runat="server" Text="Go To The Login Page"
                CssClass="button" Visible="false" OnClick="Btn_login_Click" CausesValidation="false" />
        </div>
    </div>

        <div id="DivLicEXPAlert" visible="false" runat="server" align="center" style="width: 100%; padding-top: 10px; padding-bottom: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr id="trExpAlert" runat="server">
                                        <td align="center">
                                            <asp:LinkButton ID="lnk_Alert" runat="server" Text="Your License has been Expired. Hence You are Unable to File a New Application. Click Here to Update Your License. "
                                           ForeColor="Red" Font-Bold="true" visible="true" Font-Size="Small" Font-Underline="false" OnClick="lnk_Alert_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
    </div>
       <div id="DivAlert" visible="false" runat="server" align="center" style="width: 100%; padding-top: 10px; padding-bottom: 100px;">
        <div align="center" style="border:  1px solid #FF3399; background-color:#FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color:red;">
            <asp:Label runat="server" ID="lbl_Alert" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label><br />
            <br />
              <asp:Panel runat="server" ID="Panel2">
                  <fieldset runat="server" id="Fieldset6" class="login">
                  <legend style=" color:black; text-align:left;"><b>Your Previous Request Details</b></legend>
            <asp:GridView ID="GVAppDetailOnline" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                AllowPaging="true" PageSize="5" EmptyDataText="There are no records available.."
                                EmptyDataRowStyle-HorizontalAlign="Center" PagerSettings-Mode="Numeric" 
                                AllowSorting="True" >
                                <EmptyDataRowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                    </asp:TemplateField>
                                
                                 <asp:BoundField HeaderText="Applied Date" DataField="Appdt" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                         />
                                   <asp:BoundField HeaderText="Type of Request" DataField="RequestType" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                         />
                                     <asp:BoundField HeaderText="Request Status" DataField="Status" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                         />
                                  </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                      </fieldset>
                  </asp:Panel>
            <asp:Button ID="Button2" ValidationGroup="GP1" runat="server" Text="Go To The Login Page"
                CssClass="button" Visible="false" OnClick="Btn_login_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>


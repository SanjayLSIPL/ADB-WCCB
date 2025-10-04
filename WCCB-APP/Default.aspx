<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="_Default" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div>

        <script src="../JS/Extension.min.js" type="text/javascript"></script>

        <asp:ScriptManager runat="server" ID="scrmng">
        </asp:ScriptManager>
        <table align="left" cellpadding="5" cellspacing="5" width="100%">
            <tr>
                <td>
                    <center>
                        <legend>Custom House Agent (CHA) Registration</legend>
                    </center>
                    <fieldset runat="server" id="fld" class="login">
                        <legend>Customs Registration Detail(s)</legend>
                        <table width="100%">
                            <tr>
                                <td height="20" align="right" style="width: 25%">
                                    Custom House Agent License No:<span style="color: Red;">*</span>
                                </td>
                                <td align="left" style="width: 25%;">
                                    <asp:TextBox ID="txtChaLicense" data-prompt-position="topRight:-70" CssClass="validate[required]"
                                        runat="server" ToolTip="Please enter here your license number, Its a 15 digit alphanumeric number e.g. ABCDE2345FGH001"
                                        MaxLength="15"></asp:TextBox>
                                </td>
                                <td align="right" style="width: 25%">
                                    Date Of Issue :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" width="25%">
                                    <asp:TextBox runat="server" CssClass="validate[required]" ID="txtIssueDate" MaxLength="10"
                                        onkeypress="return false;" onkeyup="return false;" ToolTip="Click on the calander to enter the issue date of license"></asp:TextBox>
                                    <asp:Image runat="server" ID="img_Cal" ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                    <%--  <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txtIssueDate"
                                    PopupButtonID="img_Cal">
                                </cc1:CalendarExtender>
                                <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA02" runat="server" ControlToValidate="txtIssueDate"
                                    ErrorMessage="<br/>Issue Date is Required" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 26%">
                                    Valid Upto :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" style="width: 25%">
                                    <asp:TextBox runat="server" CssClass="validate[required]" ID="txtValidDate" MaxLength="10"
                                        onkeypress="return false;" onkeyup="return false;" ToolTip="Click on the calnder to enter the valid upto date"></asp:TextBox>
                                    <asp:Image runat="server" ID="Image1" ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                    <%-- <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtValidDate"
                                    PopupButtonID="Image1">
                                </cc1:CalendarExtender>
                                <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA03" runat="server" ControlToValidate="txtValidDate"
                                    ErrorMessage="<br/>Valid Upto is Required" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                </td>
                                <td align="right" style="width: 13%">
                                    Issued Location :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" width="25%">
                                    <asp:TextBox ID="txtIssuedLocation" onkeypress="return isCharKey(event);" CssClass="textEntry1"
                                        runat="server" MaxLength="50" ToolTip="Please enter here license issue location"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA04" runat="server" ControlToValidate="txtIssuedLocation"
                                        ErrorMessage="<br/>Issued Location is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 26%; vertical-align: middle;">
                                    Scanned Copy of CHA License :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" colspan="3">
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 26%">
                                    Scanned Copy of Photo ID Proof :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" colspan="3">
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                            height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <fieldset runat="server" id="Fieldset1" class="login">
                        <legend>Business Detail(s)</legend>
                        <table width="95%">
                            <tr>
                                <td align="right" style="width: 25%; height: 20px;">
                                    Custom House Agent (CHA)/Company Name :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" style="width: 25%; height: 20px;">
                                    <asp:TextBox ID="txtCompyName" CssClass="textEntry1" runat="server" Width="200px"
                                        MaxLength="200" ToolTip="Please enter here the custom house agent name or custom house agent's company name"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA06" runat="server" ControlToValidate="txtCompyName"
                                        ErrorMessage="<br/>Company Name is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                                <td align="right" colspan="2" style="height: 20px">
                                </td>
                                <td align="left" width="25%" style="height: 20px">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 25%">
                                    Registered Address :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" colspan="2">
                                    <asp:TextBox ID="txtChaAdd1" Width="200px" CssClass="textEntry1" TextMode="MultiLine"
                                        runat="server" MaxLength="180" ToolTip="Please enter here the registered address which you provided in the license"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA07" runat="server" ControlToValidate="txtChaAdd1"
                                        ErrorMessage="<br/>Address is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                                <td align="right">
                                    City :<span style="color: Red;">*</span>
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtCityName" onkeypress="return isCharKey(event);" runat="server"
                                        CssClass="textEntry1" MaxLength="50" ToolTip="Please enter here the name of city"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA09" runat="server" ControlToValidate="txtCityName"
                                        ErrorMessage="<BR/>City is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 25%; height: 20px;">
                                    State :<span style="color: Red;">*</span>
                                </td>
                                <td style="width: 25%; height: 20px;" align="left">
                                    <asp:DropDownList runat="server" ID="ddlState" CssClass="textEntry1" Font-Names="tahoma"
                                        Width="200" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" ToolTip="Click here to select the state name">
                                    </asp:DropDownList>
                                </td>
                                <td align="right" style="height: 20px" colspan="2">
                                    Pin :<span style="color: Red;">*</span>
                                </td>
                                <td width="25%" align="left" style="height: 20px">
                                    <asp:TextBox ID="txtPinCode" runat="server" onkeypress="return isNumberKey(event);"
                                        CssClass="textEntry1" MaxLength="6" ToolTip="Please enter here the pin number of your area"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA11" runat="server" ControlToValidate="txtPinCode"
                                        ErrorMessage="Pin is Required" Display="Dynamic"></asp:RequiredFieldValidator><br />
                                    <asp:RegularExpressionValidator ID="RexpC2" ValidationGroup="CHA" runat="server"
                                        ControlToValidate="txtPinCode" ErrorMessage="Pin should be a 6 digit number"
                                        Display="Dynamic" ValidationExpression="\d{6}"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 25%">
                                    E Mail :<span style="color: Red;">*</span>
                                </td>
                                <td style="width: 25%" align="left">
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="textEntry1" ToolTip="Please enter here your email address here, Your login details will be sent to this email address"
                                        MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA13" runat="server" ControlToValidate="txtEmail"
                                        ErrorMessage="<BR/> Email is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RexpC3" ValidationGroup="CHA" runat="server"
                                        ControlToValidate="txtEmail" ErrorMessage="Email ID not in correct format." Display="Dynamic"
                                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </td>
                                <td align="right" style="width: 25%" colspan="2">
                                    Mobile No :<span style="color: Red;">*</span>
                                </td>
                                <td align="left" style="width: 25%">
                                    <asp:TextBox ID="txtMobile" runat="server" onkeypress="return isNumberKey(event);"
                                        CssClass="textEntry1" MaxLength="10" ToolTip="Please enter here you mobile number, Ten numeric digits e.g. 9999900000"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA14" runat="server" ControlToValidate="txtMobile"
                                        ErrorMessage="<BR/>Mobile No. is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    &nbsp;
                                    <asp:RegularExpressionValidator ID="RexpC4" ValidationGroup="CHA" runat="server"
                                        ControlToValidate="txtMobile" ErrorMessage="<br/>Mobile No. should be 10 numeric digits."
                                        Display="Dynamic" ValidationExpression="\d{10}"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 25%">
                                    Phone with STD Code :<span style="color: Red;">*</span>
                                </td>
                                <td style="width: 25%" align="left">
                                    <asp:TextBox ID="txtStdCodeOff" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                        runat="server" MaxLength="5" Width="50px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHASTD" runat="server" ControlToValidate="txtStdCodeOff"
                                        ErrorMessage="<BR/>STD Code is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ValidationGroup="CHA"
                                        runat="server" ControlToValidate="txtStdCodeOff" ErrorMessage="STD Code should only contain numeric value"
                                        Display="Dynamic" ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                    -
                                    <asp:TextBox ID="txtTelephone" onkeypress="return isNumberKey(event);" runat="server"
                                        CssClass="textEntry1" MaxLength="10" ToolTip="Please enter here your land line number with STD code e.g. 022 100000001"></asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RFCHA18" runat="server" ControlToValidate="txtTelephone"
                                        ErrorMessage="Telephone No. is Required" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                            ID="RegularEx4" ValidationGroup="CHA" runat="server" ControlToValidate="txtTelephone"
                                            ErrorMessage="Telephone No. should only contain numeric value" Display="Dynamic"
                                            ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                </td>
                                <td align="right" style="width: 25%" colspan="2">
                                    Fax with STD Code :
                                </td>
                                <td style="width: 25%" align="left">
                                    <asp:TextBox ID="txtSTdFax" onkeypress="return isNumberKey(event);" runat="server"
                                        CssClass="textEntry1" MaxLength="5" Width="50px"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ValidationGroup="CHA"
                                        runat="server" ControlToValidate="txtSTdFax" ErrorMessage="STD Code should only contain numeric value"
                                        Display="Dynamic" ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                    -
                                    <asp:TextBox ID="txtFax" onkeypress="return isNumberKey(event);" CssClass="textEntry1"
                                        runat="server" MaxLength="10" ToolTip="Please enter here your FAX number with STD code e.g. 022 100000"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RexC7" ValidationGroup="CHA" runat="server" ControlToValidate="txtFax"
                                        ErrorMessage="Fax No. should only contain numeric value" Display="Dynamic" ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 25%; height: 20px;">
                                    VAT No :
                                </td>
                                <td style="width: 25%; height: 20px;" align="left">
                                    <asp:TextBox ID="txtVatNo" runat="server" MaxLength="11" CssClass="textEntry1" ToolTip="Please enter here your VAT number, Its a 11 digit number"
                                        Rows="11"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RexpC6" runat="server" ControlToValidate="txtVatNo"
                                        Display="Dynamic" ErrorMessage="VAT No. should be 11 digit number" ValidationExpression="\d{11}"
                                        ValidationGroup="CHA"></asp:RegularExpressionValidator>
                                </td>
                                <td align="right" style="width: 25%; height: 20px;" colspan="2">
                                    CST No :
                                </td>
                                <td style="width: 25%; height: 20px;" align="left">
                                    <asp:TextBox ID="txtCstNo" runat="server" MaxLength="50" CssClass="textEntry1" ToolTip="Please enter here your CST number"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" align="right" style="width: 25%">
                                    PAN No :
                                </td>
                                <td style="width: 25%" align="left">
                                    <asp:TextBox ID="txtPanNo" CssClass="textEntry1" ToolTip="Please enter here your permanent account number PAN, Its a 10 digit number e.g. ABCDE1234F"
                                        runat="server" MaxLength="10"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RexpC5" ValidationGroup="CHA" runat="server"
                                        ControlToValidate="txtPanNo" ErrorMessage="Pan number should be in correct format"
                                        Display="Dynamic" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"></asp:RegularExpressionValidator>
                                    <br />
                                    (e.g. ABCDE1234F)
                                </td>
                                <td align="right" style="width: 25%" colspan="2">
                                    Primary Port Location:<span style="color: Red;">*</span>
                                </td>
                                <td align="left" style="width: 25%">
                                    <asp:DropDownList ID="ddlPPortLocation" runat="server" Font-Names="tahoma" Width="200"
                                        Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" AutoPostBack="True"
                                        ToolTip="Click here to select your primary port location">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblPortMessage" runat="server" CssClass="greengradiation" Visible="false"
                                        ForeColor="#FF3300"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 25%">
                                    Alternate Port Location :
                                </td>
                                <td align="left" style="width: 25%">
                                    <asp:ListBox ID="ddlPort" runat="server" SelectionMode="Multiple" Height="80" Font-Names="tahoma"
                                        Width="200" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" AutoPostBack="true"
                                        ToolTip="Click here to select your alternate port location, Press and hold the CTRL key for multiple selection">
                                    </asp:ListBox>
                                    <br />
                                    <font size="0.5" color="#2E2E2E">(Press and hold Ctrl Key to Select Multiple Port)</font>
                                </td>
                                <td height="20" style="width: 25%" align="right" colspan="2">
                                </td>
                                <td style="width: 25%" align="left">
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER2" visible="false" style="border: 1px solid #FF3399;
                            height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER2"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Panel runat="server" ID="pnl">
                        <fieldset runat="server" id="Fieldset2" class="login">
                            <legend>Authorized Person's Detail(s)</legend>
                            <table>
                                <tr>
                                    <td style="width: 100%;">
                                        <asp:GridView ID="GVAuthorizedPersons" runat="server" Width="100%" AutoGenerateColumns="False"
                                            ShowFooter="True" 
                                           
                                          >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" Text='<%#Eval("CHA_AuthPerson") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtName1" MaxLength="100" onkeypress="return isCharKey(event);"
                                                            CssClass="textEntry1" ToolTip="Please enter here the name of your authorized person"
                                                            runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal52" runat="server"
                                                            ControlToValidate="txtName1" ErrorMessage="Name" Display="Dynamic"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal35" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtName1" ErrorMessage="Name Field should only have alphabets"
                                                            Display="Dynamic" ValidationExpression="[a-zA-Z\s]*"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Designation">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesignamtion" Text='<%#Eval("Designation") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtAoDesignation1" onkeypress="return isCharKey(event);" CssClass="textEntry1"
                                                            runat="server" ToolTip="Please enter here the designation of your authorized person"
                                                            MaxLength="50"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                            ControlToValidate="txtAoDesignation1" ErrorMessage="Designation" Display="Dynamic"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal351" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtAoDesignation1" ErrorMessage="Designation Field should only have alphabets"
                                                            Display="Dynamic" ValidationExpression="[a-zA-Z\s]*"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Email">
                                                    <ItemTemplate>
                                                        <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                                        <asp:Label ID="lblEmail" Text='<%#Eval("Email") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtEmail1" MaxLength="100" CssClass="textEntry1" runat="server"
                                                            ToolTip="Please enter here the email address of your authorized person"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                            ControlToValidate="txtEmail1" ErrorMessage="Email" Display="Dynamic"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal73" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtEmail1" ErrorMessage="Email-ID not in correct format."
                                                            Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mobile">
                                                    <ItemTemplate>
                                                        <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                                        <asp:Label ID="lblPhone" Text='<%#Eval("Mobile") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtMobile1" onkeypress="return isNumberKey(event);" CssClass="textEntry1"
                                                            runat="server" MaxLength="10" ToolTip="Please enter here the mobile number of your authorized person"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal31" runat="server"
                                                            ErrorMessage="Enter your mobile number" Display="Dynamic" ControlToValidate="txtMobile1"
                                                            InitialValue="0"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegExpVal151"
                                                                ValidationGroup="RCMCBank" runat="server" ControlToValidate="txtMobile1" ErrorMessage="Mobile No. should be 10 numeric digits."
                                                                Display="Dynamic" ValidationExpression="\d{10}"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="City">
                                                    <ItemTemplate>
                                                        <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                                        <asp:Label ID="lblCity" Text='<%#Eval("City") %>' Width="60px" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtCity1" onkeypress="return isCharKey(event);" CssClass="textEntry1"
                                                            MaxLength="50" runat="server" ToolTip="Please enter here the city of your authorized person"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal1" runat="server"
                                                            ControlToValidate="txtCity1" ErrorMessage="City" Display="Dynamic"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal18" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtCity1" ErrorMessage="City should be in alphabets" Display="Dynamic"
                                                            ValidationExpression="[a-zA-Z\s]*"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Port Location">
                                                    <ItemTemplate>
                                                        <asp:Label ID="label6" runat="server" Visible="false">0</asp:Label>
                                                        <asp:Label ID="lblPort" Text='<%#Eval("Port") %>' Width="60px" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:ListBox ID="LstPort1" Font-Names="tahoma" Font-Size="X-Small" Font-Bold="true"
                                                            ForeColor="#3B3B3B" Width="100px" runat="server" SelectionMode="Multiple" ToolTip="Select the port location for your authorized person, Press and hold CTRL key for multiple selection">
                                                        </asp:ListBox>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldValList" runat="server"
                                                            ControlToValidate="LstPort1" ErrorMessage="Port Location" Display="Dynamic"></asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                            ToolTip="Click here to DELETE this authorized person" OnClientClick="return confirm('Are you sure you want Delete?')"
                                                            CommandArgument='<%#Eval("CHA_AuthPerson")%>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        &nbsp;&nbsp;
                                                        <asp:Button ID="btnAOpersonAdd" CssClass="button"
                                                            Width="80px" ValidationGroup="RCMCBank" runat="server" Text=" Add " />
                                                        <asp:ValidationSummary ID="ValidationSummary2" ValidationGroup="RCMCBank" runat="server"
                                                            HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False" />
                                                    </FooterTemplate>
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </asp:Panel>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER3" visible="false" style="border: 1px solid #FF3399;
                            height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER3"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <fieldset runat="server" id="Fieldset3" class="login">
                        <legend>Captcha & Account Recovery Detail(s)</legend>
                        <table>
                            <tr>
                                <td align="left" style="width: 25%">
                                    Security Question
                                </td>
                                <td align="left">
                                    <asp:DropDownList ID="drpQuestion" runat="server" Width="350" Font-Names="tahoma"
                                        Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 25%">
                                    Answer
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtAnswer" CssClass="textEntry1" MaxLength="50" runat="server">
                                    </asp:TextBox>
                                    <asp:RequiredFieldValidator ValidationGroup="CHA" ID="RequiredFieldValidator2" runat="server"
                                        ControlToValidate="txtAnswer" ErrorMessage="<br/>Security Answer is Required"
                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 25%">
                                    Please enter the character visible
                                    <br />
                                    in the box below
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txt_Captcha" CssClass="textEntry1" runat="server" ToolTip="Please enter here the numbers visible in the image below"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RFV_Captcha" runat="server" ControlToValidate="txt_Captcha"
                                        ErrorMessage="<BR/>Please Enter the charcters visible in the box below" Display="Dynamic"
                                        ValidationGroup="CreditCard"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    &nbsp;
                                </td>
                                <td align="left">
                                   
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                    <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                </td>
                            </tr>
                        </table>
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="ER4" visible="false" style="border: 1px solid #FF3399;
                                height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                                font-weight: bold; color: #CC0066;">
                                <asp:Label runat="server" ID="lbl_ER4"></asp:Label>
                            </div>
                        </div>
                    </fieldset>
                    <hr />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

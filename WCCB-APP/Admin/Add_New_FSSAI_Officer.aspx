<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Add_New_FSSAI_Officer.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Admin_Add_New_FSSAI_Officer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        function ValidateAll() {
            var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            var surname = document.getElementById('ctl00_ContentMainINSIDE_ddlInitial');
            var aoname = document.getElementById('ctl00_ContentMainINSIDE_txtAOName');            
            var Designation = document.getElementById('ctl00_ContentMainINSIDE_txtDesignation');
            var ddlport = document.getElementById('ctl00_ContentMainINSIDE_ddlPort');
            var city = document.getElementById('ctl00_ContentMainINSIDE_txtCityName');
            var state = document.getElementById('ctl00_ContentMainINSIDE_ddlState');
            var phone = document.getElementById('ctl00_ContentMainINSIDE_txtPhone');
            var mobile = document.getElementById('ctl00_ContentMainINSIDE_txtMobile');
            var email = document.getElementById('ctl00_ContentMainINSIDE_txtEmailID');
            var userid = document.getElementById('ctl00_ContentMainINSIDE_txtUserid');
            var password = document.getElementById('ctl00_ContentMainINSIDE_txtpwd');
            var cnfpassword = document.getElementById('ctl00_ContentMainINSIDE_txtcnfpwd');

            if (surname.value == "0") {
                alert('Please Select Sir name .');
                surname.focus();
                return false;
            }
           else if (aoname.value == "") {
                alert('Authorized Officer Name can not be blank .');
                aoname.focus();
                return false;
            }
            else if (Designation.value == "") {
                alert('Designation can not be blank .');
                Designation.focus();
                return false;
            }
            else if (ddlport.value == "0") {
                alert('Please Select port name .');
                ddlport.focus();
                return false;
            }
            else if (city.value == "") {
                alert('City Name can not be blank.');
                city.focus();
                return false;
            }
            else if (state.value == "0") {
            alert('Please Select State');
            state.focus();
            return false;
        }
            else if (phone.value == "") {
            alert('Phone number can not be blank.');
            phone.focus();
            return false;
        }
        else if (mobile.value == "") {
        alert('Mobile number can not be blank.');
            mobile.focus();
            return false;
        }
        else if (email.value == "") {
        alert('Email ID  can not be blank.');
            email.focus();
            return false;
        }
        else if (!filter.test(email.value)) {           
            
                alert('Please provide a valid email address');
                email.focus();
                return false;        
           
        }
        else if (userid.value == "") {
            alert('User ID  can not be blank.');
            userid.focus();
            return false;
        }
        else if (password.value == "") {
        alert('Password  can not be blank.');
            password.focus();
            return false;
        }
        else if (cnfpassword.value != password.value) {
        alert('Password does not match.');
            cnfpassword.focus();
            return false;
        }
            else {
                convertTomd5AdminAO();
            }
        }
    </script>

    <asp:HiddenField ID="hdn_pwd" runat="server" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <input id="fssai" runat="server" type="hidden" />
    <table width="100%">
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CREATE NEW FSSAI OFFICER</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left;
                                padding-left: 5px; width: 25%;">
                                Initial <span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:DropDownList ID="ddlInitial" runat="server">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                    <asp:ListItem Value="1">Mr.</asp:ListItem>
                                    <asp:ListItem Value="2">Ms.</asp:ListItem>
                                    <asp:ListItem Value="3">Mrs.</asp:ListItem>
                                </asp:DropDownList>
                                 <asp:RequiredFieldValidator ValidationGroup="CreateNew" ID="RequiredFieldValidator1" runat="server"
                                    ErrorMessage="Select Sir Name" Display="None" ControlToValidate="ddlInitial" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;
                                width: 25%;">
                                Authorized Officer's Name<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:TextBox ID="txtAOName" runat="server" Width="264px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO01" runat="server" ErrorMessage="Enter Officer Name"
                                    ControlToValidate="txtAOName" Display="None" ValidationGroup="CreateNew"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RexAO01" ValidationGroup="CreateNew" runat="server"
                                    ControlToValidate="txtAOName" ErrorMessage="Officer Name should only contain alphabets"
                                    Display="None" ValidationExpression="[a-zA-Z\s\.]*"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                Designation<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtDesignation" runat="server" Width="263px"> </asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO02" runat="server" ErrorMessage="Designation"
                                    ControlToValidate="txtDesignation" Display="None" ValidationGroup="CreateNew"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RexAO02" ValidationGroup="CreateNew" runat="server"
                                    ControlToValidate="txtDesignation" ErrorMessage="Inspector Designation should only contain alphabets"
                                    Display="None" ValidationExpression="[A-Za-z0-9\s\.\-\(\)\,\&]*"></asp:RegularExpressionValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                Port Name<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:DropDownList ID="ddlPort" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ValidationGroup="CreateNew" ID="RFAO08" runat="server"
                                    ErrorMessage="Select Port Name" Display="None" ControlToValidate="ddlPort" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                City<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtCityName" runat="server" Width="260px"> </asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO03" runat="server" ErrorMessage="City Name" ControlToValidate="txtCityName"
                                    ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RexAO03" ValidationGroup="CreateNew" runat="server"
                                    ControlToValidate="txtCityName" ErrorMessage="City Name should only contain alphabets"
                                    Display="None" ValidationExpression="[A-Za-z0-9\s\.\-\(\)\,\&]*"></asp:RegularExpressionValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                State<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:DropDownList ID="ddlState" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ValidationGroup="CreateNew" ID="RFAO04" runat="server"
                                    ErrorMessage="Select State" Display="None" ControlToValidate="ddlState" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                Phone<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtPhone" runat="server" Width="260px" onkeypress="return isNumberKey(event);"
                                    MaxLength="12"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO06" runat="server" ErrorMessage="Telephone NO."
                                    ControlToValidate="txtPhone" ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                Mobile<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtMobile" runat="server" Width="260px" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO07" runat="server" ErrorMessage="Mobile No."
                                    ControlToValidate="txtMobile" ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularEx4" ValidationGroup="CreateNew" runat="server"
                                    ControlToValidate="txtMobile" ErrorMessage="Mobile number should only 10 Digit numbers"
                                    Display="None" ValidationExpression="\d{10}"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">
                                E-mail ID<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtEmailID" runat="server" Width="260px"> </asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO05" runat="server" ErrorMessage="E-mail ID" ControlToValidate="txtEmailID"
                                    ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegEmail" ValidationGroup="CreateNew" runat="server"
                                    ControlToValidate="txtEmailID" ErrorMessage="Email-ID not in correct format."
                                    Display="None" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                            <td id="Td1" runat="server" colspan="2" style="border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0">
                                &nbsp;
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;"
                                align="right" id="Tr_User" runat="server">
                                User ID<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" id="Tr_User1" runat="server" style="font-weight: bold; font-family: tahoma;
                                text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtUserid" runat="server" Width="134px" MaxLength="20"> </asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO09" runat="server" ErrorMessage="User ID" ControlToValidate="txtUserid"
                                    ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;"
                                align="right" id="Tr_Pass" runat="server">
                                Password<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" id="Tr_Pass1" runat="server" style="font-weight: bold; font-family: tahoma;
                                text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtpwd" runat="server" TextMode="Password" Width="136px" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFAO10" runat="server" ErrorMessage="Password" ControlToValidate="txtpwd"
                                    ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;"
                                align="right" id="Tr_cnf" runat="server">
                                Confirm Password<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td id="Tr_cnfpwd"  align="left"  runat="server" style="font-weight: bold; font-family: tahoma;
                                text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtcnfpwd" runat="server" TextMode="Password" Width="136px" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFA011" runat="server" ErrorMessage="Password" ControlToValidate="txtpwd"
                                    ValidationGroup="CreateNew" Display="None"></asp:RequiredFieldValidator>
                            </td>
                            <td id="Tr_Free" runat="server" colspan="2" style="border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; font-family: tahoma; font-weight: bold; text-align: center">
                                <div align="center" runat="server" id="DIV_ER" visible="false" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                    font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lbl_Error" runat="server" Width="500px"></asp:Label></div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="font-family: tahoma; font-weight: bold; border-style: none solid solid solid;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="The following field(s) are required: -"
                                    ValidationGroup="CreateNew" ShowMessageBox="true" ShowSummary="false" />
                                <asp:Button ID="btnbutton" runat="server" CssClass="button" Text="Create User" ValidationGroup="CreateNew"
                                    OnClick="btnbutton_Click" Width="100px" OnClientClick="return ValidateAll();"></asp:Button>&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="Btn_Update" runat="server" CssClass="button" OnClick="Btn_Update_Click"
                                    ValidationGroup="CreateNew" Text="Update User"></asp:Button>&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="Btn_GOHOME" runat="server" CssClass="button" Text="Home" Width="70px"
                                    OnClick="Btn_GOHOME_Click"></asp:Button>
                                <asp:Label ID="lbl_AOID" runat="server" Visible="false"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>LIST OF FSSAI OFFICER(S) IN FSSAI</legend>
                    <table width="100%">
                        <tr>
                            <td colspan="2" align="center">
                                <asp:HiddenField runat="server" ID="Hdn_MaxAOID" Visible="false" Value="" />
                                <asp:GridView ID="GVUsersAvailable" runat="server" AutoGenerateColumns="false" OnRowCommand="GVUsersAvailable_RowCommand"
                                    Height="105px" CssClass="mGrid1" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                                    Width="100%" PageSize="10" AllowPaging="true" OnPageIndexChanging="GVUsersAvailable_PageIndexChanging"
                                    OnRowEditing="GVUsersAvailable_RowEditing" 
                                    onrowdatabound="GVUsersAvailable_RowDataBound">
                                    <Columns>
                                     <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                                    
                                        <asp:TemplateField HeaderText="FSSAI Officer Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblState" runat="server" Visible="false" Text='<%#Eval("StateCode") %>'> </asp:Label>
                                                <asp:Label ID="lblPort" runat="server" Visible="false" Text='<%#Eval("Portid") %>'> </asp:Label>
                                                <asp:Label ID="lblAOName" runat="server" Text='<%#Eval("AOName") %>'> </asp:Label>
                                                <asp:Label ID="lblID" runat="server" Visible="false" Text='<%#Eval("AOID") %>'> </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesignation" runat="server" Text='<%#Eval("Designation") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" runat="server" Text='<%#Eval("City") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmail" runat="server" Text='<%#Eval("Email") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMobile" runat="server" Text='<%#Eval("Mobile") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Active">
                                            <ItemTemplate>
                                                <asp:Label ID="lblActivationFlag" runat="server" Text='<%#Eval("ActivateFlag") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate >
                                                <asp:LinkButton ID="lnkEdit" CommandName="Edit" runat="server" Text="Edit" CommandArgument='<%#Eval("AOID") %>'
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                                &nbsp; | &nbsp;
                                                <asp:LinkButton ID="lnkBtnAction" CommandName="ActDct" runat="server" Text='<%#Eval("status") %>'
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" />
                                </asp:GridView>
                                <asp:Label ID="lblGVMessage" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

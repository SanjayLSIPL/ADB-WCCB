<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Add_New_Lab.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Admin_Add_New_Lab"
    Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <asp:HiddenField ID="hdn_pwd" runat="server" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <input id="fssai" runat="server" type="hidden" />
    <asp:ScriptManager runat="server" ID="SM">
    </asp:ScriptManager>
    <asp:UpdatePanel runat="server" ID="upnl_labs">
        <ContentTemplate>
            <table width="100%">
                <tr runat="server" id="tr_1">
                    <td>
                        <fieldset style="margin: 0;" runat="server" id="Fieldset2" class="login">
                            <legend>Create Lab User(s)</legend>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                                        <asp:HiddenField ID="hdn_LABID" runat="server" />
                                        <asp:HiddenField ID="hdn_NEWLABID" runat="server" />
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px">
                                        Laboratory Name
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabName" runat="server" Width="264px" onkeypress="return isCharKey(event);"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtLabName" runat="server"  Width="264px"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB01" runat="server" ErrorMessage="Lab Name cannot be blank"
                                            ControlToValidate="txtLabName" ValidationGroup="CreateNew" CssClass="Error" Width="264px"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                        <%--<asp:RegularExpressionValidator ID="Rexp1" ValidationGroup="CreateNew" runat="server"
                                ControlToValidate="txtLabName" ErrorMessage="Lab Name should only contain alphabets" CssClass="Error" 
                                 ValidationExpression="^([A-Z]{1}[a-z]{1,})$|^([A-Z]{1}[a-z]{1,}\040[A-Z]{1}[a-z]{1,})$|^([A-Z]{1}[a-z]{1,}\040[A-Z]{1}[a-z]{1,}\040[A-Z]{1}[a-z]{1,})$|^$"></asp:RegularExpressionValidator>--%>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Address
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabAddress" runat="server" Width="264px" TextMode="MultiLine"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtLabAddress"  runat="server" Width="263px"
                                TextMode="MultiLine"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB02" Width="264px" runat="server" ErrorMessage="Lab Address cannot be blank"
                                            ControlToValidate="txtLabAddress" ValidationGroup="CreateNew" CssClass="Error"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        City
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabCityName" runat="server" Width="264px" onkeypress="return isCharKey(event);"></asp:TextBox><br />
                                        <%-- <asp:TextBox ID="txtLabCityName"  runat="server" Width="260px"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB03" Width="264px" runat="server" ErrorMessage="City Name cannot be blank"
                                            ControlToValidate="txtLabCityName" CssClass="Error" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                        <%--<asp:RegularExpressionValidator ID="Rexp2" ValidationGroup="CreateNew" runat="server"
                                ControlToValidate="txtLabCityName" ErrorMessage="City Name should only contain alphabets"
                                Display="None" ValidationExpression="[A-Za-z0-9\s\.\-\(\)\,\&]*"></asp:RegularExpressionValidator>--%>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        State
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:DropDownList ID="ddlLabState" Width="264px" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                                            AutoPostBack="True">
                                        </asp:DropDownList>
                                        <br />
                                        <%--   <asp:DropDownList ID="ddlLabState" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                                AutoPostBack="True">
                            </asp:DropDownList>--%>
                                        <asp:RequiredFieldValidator ValidationGroup="CreateNew" ID="RFLAB04" runat="server"
                                            ErrorMessage="Select State" Width="264px" Display="Dynamic" CssClass="Error"
                                            ControlToValidate="ddlLabState" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Pin No.
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabPin" runat="server" Width="264px" MaxLength="6" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                        <%--  <asp:TextBox ID="txtLabPin"  runat="server" Width="260px" MaxLength="6"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB05" runat="server" ErrorMessage="Pin No. cannot be blank"
                                            ControlToValidate="txtLabPin" ValidationGroup="CreateNew" Display="Dynamic" Width="264px"
                                            CssClass="Error"></asp:RequiredFieldValidator>
                                        <%--<asp:RegularExpressionValidator ID="Rexp3" ValidationGroup="CreateNew" runat="server"
                                ControlToValidate="txtLabPin" ErrorMessage="Pin should be 6 digit number" Display="None"
                                ValidationExpression="\d{6}"></asp:RegularExpressionValidator>--%>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        E-mail ID
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabEmailID" runat="server" Width="264px"></asp:TextBox><br />
                                        <%-- <asp:TextBox ID="txtLabEmailID"  runat="server" Width="260px"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB06" Width="264px" runat="server" ErrorMessage="E-mail ID cannot be blank"
                                            ControlToValidate="txtLabEmailID" ValidationGroup="CreateNew" Display="Dynamic"
                                            CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegEmail" Width="264px" ValidationGroup="CreateNew"
                                            runat="server" ControlToValidate="txtLabEmailID" ErrorMessage="Email-ID not in correct format."
                                            Display="Dynamic" CssClass="Error" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Phone No.
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabPhone" runat="server" Width="264px" MaxLength="12"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtLabPhone"  runat="server" Width="260px" MaxLength="15"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB07" Width="264px" runat="server" ErrorMessage="Telephone No. cannot be blank"
                                            ControlToValidate="txtLabPhone" CssClass="Error" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Fax No.
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabFax" runat="server" Width="264px" MaxLength="12"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtLabFax"  runat="server" Width="260px" MaxLength="15"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB08" Width="264px" runat="server" ErrorMessage="Fax No. cannot be blank"
                                            ControlToValidate="txtLabFax" ValidationGroup="CreateNew" CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Mobile No.
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtLabMobile" runat="server" Width="264px" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtLabMobile"  runat="server" Width="260px" MaxLength="10"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB09" Width="264px" runat="server" ErrorMessage="Mobile No. cannot be blank"
                                            ControlToValidate="txtLabMobile" CssClass="Error" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="Rexp5" Width="264px" ValidationGroup="CreateNew"
                                            runat="server" ControlToValidate="txtLabMobile" CssClass="Error" ErrorMessage="Mobile number should only 10 Digit numbers"
                                            Display="Dynamic" ValidationExpression="\d{10}"></asp:RegularExpressionValidator>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        NABL Certificate No.
                                    </td>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtNablCertNo" runat="server" Width="264px" MaxLength="5" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtNablCertNo"  runat="server" Width="260px"
                                MaxLength="10"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB10" runat="server" ErrorMessage="Certificate No. cannot be blank"
                                            ControlToValidate="txtNablCertNo" Width="264px" CssClass="Error" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="Rexp6" Width="264px" ValidationGroup="CreateNew"
                                            runat="server" ControlToValidate="txtNablCertNo" CssClass="Error" ErrorMessage="Certificate number should only 5 Digit numbers"
                                            Display="Dynamic" ValidationExpression="\d{5}"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td id="Tr_User" runat="server" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        User ID
                                    </td>
                                    <td id="Tr_User1" runat="server" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtUserID" runat="server" Width="264px"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtUserID"  runat="server" Width="134px"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB11" Width="264px" CssClass="Error" runat="server"
                                            ErrorMessage="User ID cannot be blank" ControlToValidate="txtUserID" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                    </td>
                                    <td id="Tr_Pass" runat="server" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Password
                                    </td>
                                    <td id="Tr_Pass1" runat="server" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtpwd" runat="server" Width="264px" TextMode="Password"></asp:TextBox><br />
                                        <%--<asp:TextBox ID="txtPassword"  runat="server" TextMode="Password"
                                Width="136px"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="RFLAB12" Width="264px" CssClass="Error" runat="server"
                                            ErrorMessage="Password Field cannot be blank" ControlToValidate="txtpwd" ValidationGroup="CreateNew"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0">
                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="The following field(s) are required: -"
                                            ShowMessageBox="false" ShowSummary="false" ValidationGroup="CreateNew" />
                                        <asp:Button ID="btnbutton" runat="server" CssClass="button" Text="Create Lab User"
                                            ValidationGroup="CreateNew" OnClick="btnbutton_Click" OnClientClick="return convertTomd5AdminAO();">
                                        </asp:Button>
                                        &nbsp
                                        <asp:Button ID="Btn_Update" runat="server" Text="Update Lab User" CssClass="button"
                                            OnClick="Btn_Update_Click"></asp:Button>
                                        &nbsp
                                        <asp:Button ID="Btn_GOHOME" runat="server" Text="Home" CssClass="button" OnClick="Btn_GOHOME_Click">
                                        </asp:Button>
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600;
                                                background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                        <%--<asp:Button ID="btnbutton" runat="server" CssClass="button" Text="Create Lab User"
                                ValidationGroup="CreateNew" OnClick="btnbutton_Click" />
                            <asp:Button ID="Btn_Update" runat="server" Text="Update Lab User" CssClass="button"
                                OnClick="Btn_Update_Click" />
                            <asp:Button ID="Btn_GOHOME" runat="server" Text="Home" CssClass="button" OnClick="Btn_GOHOME_Click" />--%>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr runat="server" id="tr_4">
                    <td>
                        <fieldset style="margin: 0;" runat="server" id="Fieldset3" class="login">
                            <legend>List of Lab(s) in FSSAI</legend>
                            <table width="100%">
                                <tr>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblGVMessage" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="Tr_Grid">
                                    <td colspan="2">
                                        <asp:GridView ID="GVUsersAvailableNew" runat="server" AutoGenerateColumns="False"
                                            CssClass="mGrid1" OnRowCancelingEdit="GVUsersAvailableNew_RowCancelingEdit" OnRowCommand="GVUsersAvailableNew_RowCommand"
                                            OnRowDataBound="GVUsersAvailableNew_RowDataBound" OnRowDeleting="GVUsersAvailableNew_RowDeleting"
                                            OnRowEditing="GVUsersAvailableNew_RowEditing" OnRowUpdating="GVUsersAvailableNew_RowUpdating">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Lab Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblID" runat="server" Visible="false" Text='<%#Eval("LabID") %>'> </asp:Label>
                                                        <asp:Label ID="lblLabName" runat="server" Text='<%#Eval("LabName") %>'> </asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:HiddenField ID="hdnlabID" runat="server" Visible="false" Value='<%#Eval("LabID") %>' />
                                                        <asp:TextBox ID="txt_lab" runat="server" Text='<%#Eval("LabName") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Address">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("LabAddress") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txt_labAddress" runat="server" Text='<%#Eval("LabAddress") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="City">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCity" runat="server" Text='<%#Eval("LabCity") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txt_LabCity" runat="server" Text='<%#Eval("LabCity") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Email">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEmail" runat="server" Text='<%#Eval("LabEmail") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txt_LabEmail" runat="server" Text='<%#Eval("LabEmail") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mobile">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMobile" runat="server" Text='<%#Eval("LabMobile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txt_LabMobile" runat="server" Text='<%#Eval("LabMobile") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Lab Blocked ByAdmin">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblActivationFlag" runat="server" Text='<%#Eval("LabBlockedByAdmin") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:DropDownList runat="server" ID="DDL_ActiveFlag">
                                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <%--<asp:TextBox ID="txt_LabBlockedByAdmin" runat="server" Text='<%#Eval("LabBlockedByAdmin") %>'></asp:TextBox>--%>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" CommandName="Edit" runat="server" Text="Edit" CommandArgument='<%#Eval("LabID") %>'
                                                            Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                                        &nbsp; | &nbsp;
                                                        <asp:LinkButton ID="lnkBtnAction" CommandName="ActDct" runat="server" Text='<%#Eval("status") %>'
                                                            Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="lnk_update" CommandName="Update" runat="server" Text="Update"
                                                            CommandArgument='<%#Eval("LabID") %>' Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998"
                                                            Font-Size="X-Small"></asp:LinkButton>
                                                        &nbsp; | &nbsp;
                                                        <asp:LinkButton ID="lnk_cancel" CommandName="Cancel" runat="server" Text="Cancel"
                                                            Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                                    </EditItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

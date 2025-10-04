<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Lab_Employee.aspx.cs" Inherits="Labs_Lab_Employee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
      <asp:UpdatePanel ID="update_table" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
        <ContentTemplate>
    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable" id="tbl_Main">
        <tr><td>Employee Name <b style="color: #FF0000;">*</b></td><td> <asp:TextBox ID="txt_employeeName" runat="server"></asp:TextBox>
              <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txt_employeeName" CssClass="Error" ErrorMessage="Enter Employee Name"></asp:RequiredFieldValidator>
            </td></tr>
        <tr><td>Employee Contact No : +91</td><td> <asp:TextBox ID="txt_employeeMobile" runat="server" MaxLength="10"></asp:TextBox>
             <cc1:FilteredTextBoxExtender ID="FLTCONSIGNEETEL" runat="server" FilterType="Custom"
                                            TargetControlID="txt_employeeMobile" FilterMode="ValidChars" ValidChars="0123456789">
                                        </cc1:FilteredTextBoxExtender>
            </td></tr>
        <tr><td>Email ID</td><td> <asp:TextBox ID="txt_emailID" runat="server"></asp:TextBox>
            <asp:RegularExpressionValidator ID="rev_email" runat="server" ValidationGroup="gp1" Display="Dynamic"
                ControlToValidate="txt_emailID" ErrorMessage="Please enter valid E-Mail " 
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </td></tr>
        <tr><td>Designation <b style="color: #FF0000;">*</b></td><td><asp:DropDownList ID="ddl_designation" runat="server"></asp:DropDownList>
            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic" InitialValue="0"
                                            ValidationGroup="gp1" ControlToValidate="ddl_designation" CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
            </td></tr>
        <tr><td colspan="2" align="center"><asp:Button ID="btn_submit" runat="server" Text="Submit" ValidationGroup="gp1" OnClick="btn_saveclick" 
             OnClientClick="this.disabled = true;" UseSubmitBehavior="false" /></td></tr>
    </table>
            </ContentTemplate></asp:UpdatePanel>
  <asp:UpdatePanel ID="update_Grid" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
        <ContentTemplate>
    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable" id="Table1">
        <tr>
            <td colspan="2"><asp:Label ID="lbl_no" runat="server"></asp:Label>
                           <asp:GridView runat="server" ID="Grd_labdetails" ShowFooter="false"  AutoGenerateColumns="false"
                                BorderStyle="None" OnRowDataBound="Grd_labdetails_RowDataBound" >
                                <EmptyDataRowStyle HorizontalAlign="Left" />
                                <Columns>
                                    <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderText="Employee Name" >
                                        <ItemTemplate>
                                    <asp:label ID="lbl_employeename" runat="server" Text='<%#Eval("employee_name") %>'></asp:label>
                                        </ItemTemplate>
                                        <ControlStyle BorderStyle="None"></ControlStyle>                                        
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderText="Employee Designation">
                                        <ItemTemplate>
                                    <asp:label ID="lbl_employeeDesignation" runat="server" Text='<%#Eval("Designation_Name") %>'></asp:label>
                                            <asp:HiddenField ID="hdn_empid" runat="server" Value='<%#Eval("employee_ID") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                        <ControlStyle BorderStyle="None"></ControlStyle>                                        
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None"></ItemStyle>
                                    </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderText="Status">
                                        <ItemTemplate>
                                      <asp:Label ID="lbl_action" runat="server" Text='<%#Eval("Action") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle BorderStyle="None"></ControlStyle>                                        
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderText="Action">
                                        <ItemTemplate>
                                    <asp:LinkButton ID="lnk_action" runat="server" Text='<%#Eval("Action") %>' OnClientClick="return confirm('Are you sure that you want to change the status of this record ?')" OnClick="btn_Actionclick"></asp:LinkButton>
                                        </ItemTemplate>
                                        <ControlStyle BorderStyle="None"></ControlStyle>                                        
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None"></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle BorderStyle="None" />
                                <HeaderStyle BorderStyle="None" />
                                <AlternatingRowStyle BorderStyle="None" />
                            </asp:GridView>

            </td>
        </tr>
        </table>
            </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


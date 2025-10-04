<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="withoutBOEClarification.aspx.cs" Inherits="CHA_withoutBOEClarification" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
      <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - Without BOE Pending for Clarification</legend>

                    <div style="text-align:center;"><asp:Label ID="lblMsg" runat="server" Text="" ForeColor="Red" ></asp:Label></div>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                               <asp:GridView ID="GVLabPFA" runat="server" Width="100%" AutoGenerateColumns="False" EmptyDataText="No Application(s) Found..."
                                        ShowFooter="True" CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GVLabPFA_RowDataBound"
                                        OnRowEditing="GVLabPFA_RowEditing" DataKeyNames="Sr_Num"
                                        OnRowCancelingEdit="GVLabPFA_RowCancelingEdit"
                                        OnRowUpdating="GVLabPFA_RowUpdating">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Consignment ID">
                                                <ItemTemplate>

                                                    <asp:Label ID="ConsignmentID" Text='<%#Eval("ConsignmentID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Importer">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnIECODE" runat="server" Value='<%#Eval("IECODE") %>' />
                                                    <asp:Label ID="lblName" Text='<%#Eval("ComapnyName") %>' runat="server"></asp:Label>
                                                </ItemTemplate>


                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="NoofContainer">
                                                <ItemTemplate>

                                                    <asp:Label ID="NoofContainer" Text='<%#Eval("NoofContainer") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remark">
                                                <ItemTemplate>

                                                    <asp:Label ID="Remark" Text='<%#Eval("Remarks") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMethod" Text='<%#Eval("BOE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="txtBOE" runat="server" Text='<%#Eval("BOE") %>' MaxLength="7" TabIndex="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="flt" runat="server" FilterType="Numbers" TargetControlID="txtBOE"></cc1:FilteredTextBoxExtender>
                                                     <asp:RegularExpressionValidator ID="RegExp5" ValidationGroup="EditItem" runat="server"
                                    ControlToValidate="txtBOE" ErrorMessage="BOE should be 7 numeric digits."
                                    Display="Dynamic" ValidationExpression="\d{7}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                                    
                                                    <asp:RequiredFieldValidator ID="ReqBOE" ErrorMessage="Required Field" runat="server"
                                                        ControlToValidate="txtBOE" Display="Dynamic" ValidationGroup="EditItem">
                                                    </asp:RequiredFieldValidator>
                                                </EditItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOEDate">
                                                <ItemTemplate>

                                                    <asp:Label ID="lblCity" Text='<%#Eval("Date") %>' runat="server" Width="60px"></asp:Label>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="txtDate" runat="server" Text='<%#Eval("Date") %>' onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="ReqDatet" ErrorMessage="Required Field" runat="server"
                                                        ControlToValidate="txtDate" Display="Dynamic" ValidationGroup="EditItem">
                                                    </asp:RequiredFieldValidator>
                                                    <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtDate">
                                                    </cc1:CalendarExtender>
                                                </EditItemTemplate>

                                                <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                <FooterStyle Width="10%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE File">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFile" Text='<%#Eval("File") %>' runat="server"></asp:Label>
                                                    <asp:HyperLink ID="lnkFile" runat="server" Target="_blank" Text="View BOE" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:FileUpload ID="FileUpload" runat="server" />
                                                    <asp:RequiredFieldValidator ID="ReqFileUpload" ErrorMessage="Required Field" runat="server"
                                                        ControlToValidate="FileUpload" Display="Dynamic" ValidationGroup="EditItem">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FileUpload"
                                                        ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                        ValidationGroup="EditItem" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                                </EditItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnEdit" Text="Edit" runat="server" CommandName="Edit" Font-Bold="true" ToolTip="Update BOE Details" />
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="btnUpdate" Text="Update" runat="server" CommandName="Update" Font-Bold="true"
                                                        ValidationGroup="EditItem" />
                                                    <asp:LinkButton ID="btnCancel" Text="Cancel" runat="server" CommandName="Cancel" Font-Bold="true" />
                                                </EditItemTemplate>

                                                <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                <FooterStyle Width="10%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <RowStyle Wrap="true" />
                                    </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>


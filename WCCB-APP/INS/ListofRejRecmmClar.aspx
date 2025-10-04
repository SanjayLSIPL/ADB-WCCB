<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ListofRejRecmmClar.aspx.cs" Inherits="INS_ListofRejRecmmClar" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <fieldset>
        <legend id="Legend1" runat="server">List Of Non Rectifiable Discrepancies Product Pending for Clarification </legend>

        <div>
            <table width="100%" runat="server" id="Table1">
                <tr>
                    <td colspan="5">
                        <asp:GridView ID="GVLabPFA" runat="server" Width="100%" AutoGenerateColumns="False" EmptyDataText="No application(s) forwarded by authorized officer at this time..!"
                            ShowFooter="True" CssClass="mGrid1" PagerStyle-CssClass="pgr"
                            OnRowEditing="GVLabPFA_RowEditing" DataKeyNames="id,ConsignmentID,ItemCode"
                            OnRowCancelingEdit="GVLabPFA_RowCancelingEdit"
                            OnRowUpdating="GVLabPFA_RowUpdating">
                            <Columns>
                                 <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                           
                                <asp:TemplateField HeaderText="Consignment ID">
                                    <ItemTemplate>

                                        <asp:Label ID="ConsignmentID" Text='<%#Eval("ConsignmentID") %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    <FooterStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product">
                                    <ItemTemplate>

                                        <asp:Label ID="lblName" Text='<%#Eval("ItemDesc") %>' runat="server"></asp:Label>
                                    </ItemTemplate>


                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    <FooterStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remark BY AO">
                                    <ItemTemplate>

                                        <asp:Label ID="AORemark" Text='<%#Eval("AORemark") %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    <FooterStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Date">
                                    <ItemTemplate>

                                        <asp:Label ID="lblCity" Text='<%#Eval("CreatedOn") %>' runat="server" Width="60px"></asp:Label>
                                    </ItemTemplate>


                                    <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                    <ItemStyle Width="10%" HorizontalAlign="Center" />
                                    <FooterStyle Width="10%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Uploaded Document/Remarks">
                                    <ItemTemplate>

                                        <asp:Label ID="lblRemark" Text="Not Available" runat="server" Width="60px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:FileUpload ID="FileUpload" runat="server" /><br />
                                        <asp:TextBox ID="txtInspectorRemark" runat="server" TextMode="MultiLine" Width="100%" Height="80px" TabIndex="0"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="ReqFileUpload" ErrorMessage="Upload File" runat="server"
                                            ControlToValidate="FileUpload" Display="Dynamic" ValidationGroup="EditItem">
                                        </asp:RequiredFieldValidator>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="Please Enter Remark" runat="server"
                                            ControlToValidate="txtInspectorRemark" Display="Dynamic" ValidationGroup="EditItem">
                                        </asp:RequiredFieldValidator>
                                        
                                        
                                    </EditItemTemplate>

                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    <FooterStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnEdit" Text="Clarify" runat="server" CommandName="Edit" Font-Bold="true" ToolTip="Provide Clarification" />
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="btnUpdate" Text="Update" runat="server" CommandName="Update" Font-Bold="true"
                                            ValidationGroup="EditItem" />
                                        <cc1:ConfirmButtonExtender ID="confirm" runat="server" TargetControlID="btnUpdate" ConfirmText="Are You sure to save details"></cc1:ConfirmButtonExtender>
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
        </div>
        <div id="Div2" runat="server" align="center" visible="false">
            <asp:Label ID="Label1" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
        </div>
    </fieldset>
</asp:Content>


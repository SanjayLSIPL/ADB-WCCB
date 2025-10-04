<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="UpdateBOE.aspx.cs" Inherits="CHA_UpdateBOE" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD" TagPrefix="PRD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Basic Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                    <asp:HiddenField ID="hdnConsignID" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Product(s) Details </legend>
                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                </fieldset>
            </td>
        </tr>
        
        <tr>
            <td>
                <fieldset runat="server" id="fldKachaBOE" class="login">
                    <legend id="lgndKBOE" runat="server">BOE Detail(s), Alongwith Clarification(if any) </legend>
                    <div id="dvkboegrd" runat="server" visible="false">
                        <table width="100%" runat="server" id="tbKboe">
                            <tr>
                                <td colspan="5">
                                    <asp:GridView CssClass="mGrid1" ID="grdKBOEDetails"
                                        PagerSettings-Mode="Numeric" runat="server" Width="100%" AutoGenerateColumns="false" OnRowDataBound="grdKBOEDetails_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Application ID" DataField="ConsignmentId" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                            <asp:BoundField HeaderText="Importer" DataField="Importer" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Bill Of Entry No" DataField="BillOfEntryNo" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Bill Of Entry Date" DataField="BillOfEntryDate" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:TemplateField HeaderText="Bill Of Entry Document">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnDoc" runat="server" Value='<%# Bind("BOEDocFile") %>' />
                                                    <asp:HyperLink ID="lnkview" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Created On" DataField="CreatedOn" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Created By" DataField="CreatedBy" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Remarks" DataField="Remarks" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                           
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="dvlabl" runat="server" align="center" visible="false">
                        <asp:Label ID="lblboenotupdat" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>

        <tr>
            <td style=" width: 100%;text-align:center"><asp:Label ID="lblMsg" runat="server" ForeColor="Red" ></asp:Label></td>

        </tr>
        <tr>
            <td>
                <fieldset>
                    <legend id="Legend1" runat="server">Importer Vs BOE </legend>
                    <div>
                        <table width="100%" runat="server" id="Table1">
                            <tr>
                                <td colspan="5">
                                    <asp:GridView ID="GVLabPFA" runat="server" Width="100%" AutoGenerateColumns="False"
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
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMethod" Text='<%#Eval("BOE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="txtBOE" runat="server" Text='<%#Eval("BOE") %>' MaxLength="7"></asp:TextBox>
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
                                                    <asp:TextBox ID="txtDate" runat="server" Text='<%#Eval("BOEDate") %>' onkeypress="return false;"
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
                                                    <asp:Label ID="lblErrBOEAttGA1" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                                                </EditItemTemplate>

                                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnEdit" Text="Update BOE" runat="server" CommandName="Edit" Font-Bold="true"  ToolTip="Update BOE Details"/>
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
                    </div>
                    <div id="Div2" runat="server" align="center" visible="false">
                        <asp:Label ID="Label1" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>


   
       
        <tr>
            <td>
                <center>
                   
                    <asp:Button runat="server" ID="btn_Cancel" Text="GO BACK" Width="60px" CssClass="button" CausesValidation="false" OnClick="btn_Cancel_Click" />
                </center>
            </td>
        </tr>
    </table>
</asp:Content>


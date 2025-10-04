<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DocBrief.aspx.cs" Inherits="Importer_DocBrief" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset>
        <legend>Upload New Document</legend>
        <table id="Table1" cellpadding="3" cellspacing="0" width="100%" border="0">
            <tr>
                <td style="width: 50%; text-align: right;">
                    <asp:DropDownList ID="drpDocument" runat="server">
                    </asp:DropDownList>
                </td>
                <td style="width: 50%;">
                    &nbsp;&nbsp;
                    <asp:Button ID="btnUpload" runat="server" ValidationGroup="N" Text="Upload" Width="120px"
                        CssClass="button" OnClick="btnUpload_Click" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ValidationGroup="N" runat="server"
                        ControlToValidate="drpDocument" Display="Dynamic" ErrorMessage="Select File type to upload"
                        CssClass="Error" InitialValue="Select Document Type"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>Document(s) Briefcase</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td style="margin-left: 5px;" align="left">
                    <asp:GridView ID="gridDocDtl" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="false"
                        EmptyDataText="No Documents Found" EmptyDataRowStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:BoundField HeaderText="Documents name" DataField="DocNm" />
                            <asp:BoundField HeaderText="Files Count" DataField="fileNo" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Last Uploaded On" DataField="UploadedOn" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="linkView" runat="server" OnClick="linkView_Click" Text="View Document(s)"
                                        Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                         Font-Bold="True" CausesValidation="false"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocId")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>

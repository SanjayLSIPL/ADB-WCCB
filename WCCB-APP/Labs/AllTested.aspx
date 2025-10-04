<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AllTested.aspx.cs" Inherits="Labs_AllTested" Title="Summary of Sample(s) Tested"
    EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <%--  <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>--%>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Summary of Sample(s) Tested</legend>
                    <asp:GridView ID="grd_Summary" Width="100%" CssClass="mGrid1" PageSize="20" runat="server"
                        AllowPaging="true" AutoGenerateColumns="false" PagerStyle-CssClass="pgr" OnRowDataBound="grd_Summary_RowDataBound"
                        OnPageIndexChanging="grd_Summary_PageIndexChanging1">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" Height="25px" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" Height="25px" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="SID" HeaderText="Sample ID" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" />
                            <asp:BoundField DataField="LabCodeNo" HeaderText="Lab Code No" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField DataField="SRDT" HeaderText="Received On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                            <asp:BoundField DataField="ANSDT" HeaderText="Analysis Started On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                            <asp:BoundField DataField="ANEDT" HeaderText="Analysis Ended On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                            <asp:TemplateField HeaderText="Test Report">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Report" Visible="false" runat="server" Text='<%# Bind("SID") %>'></asp:Label>
                                    <asp:LinkButton ID="ReportHTMT" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Underline="true" Font-Bold="true" Text="HTML VERSION"
                                        OnClick="ReportHTMT_Click" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnSID" runat="server" Value='<%# Bind("SID") %>' />
                                    <asp:HiddenField ID="hdnNocProcess" runat="server" Value='<%# Bind("NOCProces") %>' />
                                    <asp:HiddenField ID="hdnRptID" runat="server" Value='<%# Bind("RPT") %>' />
                                    <br />
                                    <asp:FileUpload ID="inpFile" runat="server" Width="250px" ToolTip="File size should not Exceed than 3 MB" />
                                    <asp:Button ID="btnAttach" runat="server" CssClass="button" Text="Attach" OnClick="btnAttach_Click"
                                        Width="70px" ToolTip="File size should not Exceed than 3 MB" OnClientClick="aspnetForm.target ='_self'" />
                                    <asp:HyperLink ID="hypDoc" Font-Underline="true" runat="server" Target="_blank" Font-Size="X-Small"
                                        Font-Names="tahoma" Text="PDF VERSION" NavigateUrl='<%#Bind("RID") %>' ForeColor="#3B5998"
                                        Font-Bold="true" Visible="false"></asp:HyperLink>
                                    &nbsp;
                                    <asp:LinkButton ID="lnkRemovePDF" Font-Underline="true" Visible="false" runat="server"
                                        Text="DELETE PDF" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"
                                        OnClick="lnkRemovePDF_Click"></asp:LinkButton>
                                    <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                        ErrorMessage="File type not supported, Only pdf files can be uploaded."
                                        ValidationExpression="^.*\.(pdf|PDF)$"
                                        ValidationGroup="gp2"></asp:RegularExpressionValidator>
                                     <asp:Label id="lblMessageGA" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                    <%--<asp:HyperLink ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Target="_blank" Font-Bold="True">View Report</asp:HyperLink>
                                    <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Font-Size="X-Small"
                                        Visible="false" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                    <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>--%>
                                    <br />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                <ItemStyle HorizontalAlign="Center" Width="35%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="RDCDT" HeaderText="Result Declared On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                            <asp:TemplateField HeaderText="Result">
                                <ItemTemplate>
                                     <asp:HiddenField ID="hdn_resultdeclared" runat="server" Value='<%# Bind("CREATEDON") %>' />
                                   <%-- <asp:HiddenField ID="hdn_resultdeclared" runat="server" Value='<%# Bind("RDCDT") %>' />--%>
                                     <%--<asp:HiddenField ID="hdn_resultdeclared" runat="server" Value='<%# Bind("SRDT") %>' />--%>
                                    <asp:Label ID="lbl_Result" runat="server" Text='<%# Bind("RESULT") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8" />
                                <ItemStyle HorizontalAlign="Center" Width="8" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

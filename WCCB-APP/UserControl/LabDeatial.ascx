<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabDeatial.ascx.cs" Inherits="UserControl_LabDeatial" %>
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" ID="GV_Result" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                    EmptyDataText="No Application(s) Found..."  OnRowDataBound="GV_Result_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSampId" runat="server" Text='<%#Bind("Sample") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Laboratory" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabNm" runat="server" Text='<%#Bind("lab") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField HeaderText="Sample ID" DataField="Sample" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <%-- <asp:BoundField HeaderText="Laboratory" DataField="lab" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Sample Receipt Date" DataField="Date" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Lab Code" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabCode" runat="server" Text='<%#Bind("LabCode") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnLabId" runat="server" Value='<%#Bind("LabID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="Lab Code" DataField="LabCode" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="StartDate" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="EndDate" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Report Uploaded On" DataField="RprtOn" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Test Result" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTestResult" runat="server" Text='<%#Bind("Result") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField HeaderText="Not Fit Remarks" DataField="Not_Fit_Rmk" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Test Report">
                                            <ItemTemplate>
                                                <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>||
                                                <br />
                                                <asp:LinkButton ID="LinkViewParam" runat="server" Text="View Parameters" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" OnClick="LinkViewParam_Click" OnClientClick="aspnetForm.target ='_blank'" ForeColor="#3B5998">
                                                </asp:LinkButton>
                                                <%-- <asp:HyperLink runat="server" ID="lnk_Parameters" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Parameters" Target="_blank" NavigateUrl='<%# Bind("Para") %>'></asp:HyperLink>--%>
                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%# Bind("Report") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                            <ItemStyle Width="12%" />
                                        </asp:TemplateField>
                                       
                                    </Columns>
                                </asp:GridView>
        </td>
    </tr>
</table>
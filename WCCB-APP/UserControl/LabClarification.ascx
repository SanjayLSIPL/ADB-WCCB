<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabClarification.ascx.cs" Inherits="UserControl_LabClarification" %>
<asp:GridView Width="100%" ID="gridlabClarify" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                    EmptyDataText="No Application(s) Found..."  OnRowDataBound="gridlabClarify_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sample ID" DataField="SampleID" ItemStyle-HorizontalAlign="Center"
                                            HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Lab Name" DataField="LabName" ItemStyle-HorizontalAlign="Center"
                                            HeaderStyle-Width="30%" ItemStyle-Width="30%" />
                                        <asp:BoundField HeaderText="Test Result" ItemStyle-HorizontalAlign="Center" DataField="TestResult"
                                            HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:TemplateField HeaderText="Test Report">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypViewRpt" runat="server" Text='<%#Bind("ViewText") %>' Font-Bold="true"
                                                    Font-Names="tahoma" Font-Size="X-Small" NavigateUrl='<%#Bind("RptId") %>' Target="_blank"></asp:HyperLink>

                                            </ItemTemplate>
                                            <ItemStyle Width="15%" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                         <asp:BoundField HeaderText="AO/TO Remark" ItemStyle-HorizontalAlign="Center" DataField="RmrkByAO"
                                            HeaderStyle-Width="30%" ItemStyle-Width="30%" />
                                        <%--<asp:BoundField HeaderText="Test Report" ItemStyle-HorizontalAlign="Center" DataField="ReportID" HeaderStyle-Width="15%" ItemStyle-Width="15%" />--%>
                                        <asp:BoundField HeaderText="LAB Remark" ItemStyle-HorizontalAlign="Center" DataField="RmrkByLab"
                                            HeaderStyle-Width="30%" ItemStyle-Width="30%" />
                                    </Columns>
                                </asp:GridView>
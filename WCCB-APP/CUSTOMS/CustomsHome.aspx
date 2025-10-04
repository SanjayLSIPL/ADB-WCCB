<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CustomsHome.aspx.cs" Inherits="CUSTOMS_CustomsHome" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="left" cellpadding="2" style="width: 100%;" cellspacing="2" width="100%">
        <tr>
            <td style="vertical-align: top;">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CURRENT STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="width: 30%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-left-style: solid; border-top-style: solid;">
                                <table width="99%" cellpadding="0" cellspacing="0">
                                    <%-- <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-top-style: solid;
                                            border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total NOCs
                                                By FSSAI For This Month : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-top-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_NOCs" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total NCCs
                                                By FSSAI For This Month : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_NCCs" ToolTip="Click To Make Payment" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total Pending
                                                Applications For This Month : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Pend" ToolTip="Click To Make Clarification"
                                                Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="True"
                                                Font-Size="X-Large"></asp:LinkButton>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; border-top-style: solid; width: 75%;
                                            border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;All No Objection
                                                Certificates :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-top-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_AllNOC" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_AllNOC_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;All Non Conformance
                                                Certificates :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_AllNCC" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_AllNCC_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;All Pending
                                                Applications :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_AllPend" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_AllPend_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total NOC Applications  :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Total" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_Total_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="center" style="width: 70%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-top-style: solid;">
                                <asp:Chart ID="Chart1" Width="550px" Height="200px" runat="server">
                                    <Titles>
                                        <asp:Title Font="Tahoma, 8.25pt" Text="Current NOC Application(s) Statistics" Name="Title1">
                                        </asp:Title>
                                    </Titles>
                                    <Series>
                                        <asp:Series Name="Categories" ChartType="Column" Color="59, 89, 152" MarkerColor="94, 38, 18"
                                            MarkerStyle="Circle" ChartArea="ChartArea1" BorderWidth="3">
                                        </asp:Series>
                                    </Series>
                                    <ChartAreas>
                                        <asp:ChartArea Name="ChartArea1">
                                        </asp:ChartArea>
                                    </ChartAreas>
                                </asp:Chart>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="border-style: solid none none none; padding-left: 3px; border-width: 1px;
                                border-color: #808080; vertical-align: top;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top; margin: 0;">
                <fieldset style="margin-top: 0;" runat="server" id="Fieldset1" class="login">
                    <legend style="margin: 0; padding: 0;">Recent No Objection Certificate(s)</legend>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Records Are Available At This Time"
                        AllowPaging="True" runat="server" ID="grd_NOC" Width="100%" AutoGenerateColumns="False">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Consignment ID" DataField="CID">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Importer" DataField="IMP">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Custom House Agent" DataField="CHA">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOE" HeaderText="Bill Of Entry">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOEDT" HeaderText="BOE Date">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PRD" HeaderText="Product" />
                            <asp:TemplateField HeaderText="NOC No">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("NCNO") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                <ItemStyle HorizontalAlign="Center" Width="9%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="NCDT" HeaderText="NOC Date">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Status" runat="server" Text='<%# Bind("NCSTT") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                <ItemStyle HorizontalAlign="Center" Width="6%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma" runat="server"
                                        ID="lnk_NOC" Text="View NOC" OnClick="lnk_NOC_Click"></asp:LinkButton><br />
                                    <asp:HyperLink runat="server" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ID="lnk_Report" Target="_blank" Text="View Report" NavigateUrl='<%# Bind("REPORT") %>'></asp:HyperLink>
                                    <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_BOE" Value='<%# Bind("BOE") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEM") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%# Bind("HS") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                <ItemStyle HorizontalAlign="Center" Width="9%" VerticalAlign="Middle" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                    <div align="right" style="width: 100%;">
                        <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                            Font-Bold="True" ID="LinkButton1" Text="View All" 
                            onclick="LinkButton1_Click"></asp:LinkButton>
                    </div>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top; margin-top: 0;">
                <fieldset style="margin-top: 0;" runat="server" id="Fieldset2" class="login">
                    <legend style="margin-top: 0;">Recent Non Conformance Certificate(s)</legend>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Records Are Available At This Time"
                        AllowPaging="True" runat="server" ID="grd_NCC" Width="100%" AutoGenerateColumns="False">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Consignment ID" DataField="CID">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Importer" DataField="IMP">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Custom House Agent" DataField="CHA">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOE" HeaderText="Bill Of Entry">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOEDT" HeaderText="BOE Date">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PRD" HeaderText="Product" />
                            <asp:TemplateField HeaderText="NCC No">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("NCNO") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                <ItemStyle HorizontalAlign="Center" Width="9%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="NCDT" HeaderText="NCC Date">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Status" runat="server" Text='<%# Bind("NCSTT") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                <ItemStyle HorizontalAlign="Center" Width="6%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma" runat="server"
                                        ID="lnk_NOC" Text="View NOC" OnClick="lnk_NCC_Click"></asp:LinkButton><br />
                                    <asp:HyperLink runat="server" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ID="lnk_Report" Target="_blank" Text="View Report" NavigateUrl='<%# Bind("REPORT") %>'></asp:HyperLink>
                                    <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_BOE" Value='<%# Bind("BOE") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEM") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%# Bind("HS") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                <ItemStyle HorizontalAlign="Center" Width="9%" VerticalAlign="Middle" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                    <div align="right" style="width: 100%;">
                        <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                            Font-Bold="True" ID="lnk_ViewAllCurrent" Text="View All" 
                            onclick="lnk_ViewAllCurrent_Click"></asp:LinkButton></div>
    </table>
    </fieldset> </td> </tr> </table>
</asp:Content>

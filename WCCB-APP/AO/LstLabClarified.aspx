<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LstLabClarified.aspx.cs" Inherits="AO_LstLabClarified" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">List of NOC Application(s) Clarified By Lab</legend>
        <asp:GridView ID="gvLabClarified" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
            PagerSettings-Mode="Numeric" runat="server" EmptyDataText="No records found..."
            EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvLabClarified_RowDataBound"
            OnPageIndexChanging="gvLabClarified_PageIndexChanging" AllowSorting="True">
            <EmptyDataRowStyle HorizontalAlign="Center" />
            <Columns>
                <asp:TemplateField HeaderText="Sr No">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5">
                    <ItemTemplate>
                        <asp:Label ID="lblConsignID" runat="server" Text='<%#Bind("ConsigmentID") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Exporting Country">
                    <ItemTemplate>
                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Applied By" DataField="AppliedBy" HeaderStyle-Width="15%"
                    ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                    HeaderStyle-Font-Bold="true" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:GridView ID="gvProducts" CssClass="mGrid2" runat="server" AutoGenerateColumns="false" Width="100%">
                            <Columns>
                                <asp:BoundField HeaderText="IMPORTER" DataField="ComapnyName" ItemStyle-Width="15%" />
                                <asp:BoundField HeaderText="Inspected By" DataField="InspOfficerName" ItemStyle-Width="13%"
                                    HeaderStyle-Width="13%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    HeaderStyle-Font-Bold="true" />
                                <asp:BoundField HeaderText="Sample ID" DataField="SampleID" ItemStyle-Width="12%" />
                                <asp:BoundField HeaderText="Laboratory" DataField="LabName" ItemStyle-Width="20%" />
                                <asp:BoundField HeaderText="AO/TO Remark" DataField="RmrkByAO" ItemStyle-Width="20%" />
                                <asp:BoundField HeaderText="Lab Remark" DataField="RmrkByLab" ItemStyle-Width="20" />
                                <%-- <asp:TemplateField HeaderText="ACTION">
                                    <ItemTemplate>
                                        <asp:LinkButton Width="100px" ID="lnkView" runat="server" Text="View" Font-Size="X-Small"
                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkView_Click" /><br />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="65%" />
                    <ItemStyle HorizontalAlign="Center" Width="65%" />
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
        </asp:GridView>
    </fieldset>
</asp:Content>

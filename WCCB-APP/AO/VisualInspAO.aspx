<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="VisualInspAO.aspx.cs" Inherits="AO_VisualInspAO" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">List of Applications - For Visual Inspection & Collection
            of Samples</legend>
        <asp:ScriptManager runat="server" ID="scrmgr">
        </asp:ScriptManager>
        <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
            <ContentTemplate>
                <asp:GridView ID="GV_Sample" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                    PageSize="10" PagerSettings-Mode="Numeric" runat="server" OnRowDataBound="GV_Sample_RowDataBound"
                    OnPageIndexChanging="GV_Sample_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consignment ID">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("CIDD")%>'></asp:Label>
                                <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("CID")%>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Applicant">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblCHA" Text='<%#Bind("USR")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Inspection Date">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblHSCode" Text='<%#Bind("INSDT")%>'></asp:Label>
                                <%-- <asp:HiddenField ID="hdnHSCode" runat="server" Value='<%#Bind("HSCode")%>' />
                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("Item")%>' />--%>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Details">
                            <ItemTemplate>
                                <asp:GridView ID="GV_SampleDetails" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                    EmptyDataText="No Application(s) Found...">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sample ID" DataField="SAM" ItemStyle-Width="35%" />
                                        <asp:BoundField HeaderText="Product" DataField="PRD" ItemStyle-Width="45%" />
                                        <asp:BoundField HeaderText="Container Number" DataField="CNTR" ItemStyle-Width="20%" />
                                    </Columns>
                                </asp:GridView>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="45%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkAction" runat="server" Text="Print Sample Slips" Font-Size="X-Small"
                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkAction_Click"></asp:LinkButton>
                                <br />
                                or
                                <br />
                                <asp:LinkButton ID="lnk_UpdateVI" runat="server" Text="Update Inspection" Font-Size="X-Small"
                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_UpdateVI_Click"></asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="9%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
</asp:Content>

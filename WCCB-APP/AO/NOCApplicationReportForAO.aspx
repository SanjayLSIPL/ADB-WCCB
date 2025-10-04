<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="NOCApplicationReportForAO.aspx.cs" Inherits="AO_NOCApplicationReportForAO"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Search NOC Application(s) </legend>
        <table align="center" width="100%" cellpadding="0" cellspacing="0">
            <tr>
                <td align="center">
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="left" style="border-style: solid solid solid solid; font-weight: bold;
                                width: 25%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                Application From Date&nbsp;
                            </td>
                            <td align="left" style="border-style: solid solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:TextBox ID="txtFromDate" onkeypress="return false;" runat="server"></asp:TextBox>
                                <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                <cc1:CalendarExtender ID="cal" runat="server" PopupButtonID="img_Cal" Format="dd/MM/yyyy"
                                    TargetControlID="txtFromDate">
                                </cc1:CalendarExtender>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; font-weight: bold;
                                width: 25%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                Application To Date
                            </td>
                            <td align="left" style="border-style: solid solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:TextBox ID="txtToDate" onkeypress="return false;" runat="server"></asp:TextBox>
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" PopupButtonID="Image1"
                                    Format="dd/MM/yyyy" TargetControlID="txtToDate">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; font-weight: bold;
                                width: 25%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                NOC Issued From Date&nbsp;
                            </td>
                            <td align="left" style="border-style: none solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:TextBox ID="txtNOCIssueFromDate" onkeypress="return false;" runat="server"></asp:TextBox>
                                <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="Image2"
                                    Format="dd/MM/yyyy" TargetControlID="txtNOCIssueFromDate">
                                </cc1:CalendarExtender>
                            </td>
                            <td align="left" style="border-style: none solid solid none; font-weight: bold; width: 25%;
                                border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                NOC Issued To Date
                            </td>
                            <td align="left" style="border-style: none solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:TextBox ID="txtNOCIssueToDate" onkeypress="return false;" runat="server"></asp:TextBox>
                                <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" PopupButtonID="Image3"
                                    Format="dd/MM/yyyy" TargetControlID="txtNOCIssueToDate">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; font-weight: bold;
                                width: 25%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                Exporting Country&nbsp;
                            </td>
                            <td align="left" style="border-style: none solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:DropDownList runat="server" Width="180px" ID="ddlSourceCountry" ToolTip="Please select exporting country" />
                            </td>
                            <td align="left" style="border-style: none solid solid none; font-weight: bold; width: 25%;
                                border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                NOC Status
                            </td>
                            <td align="left" style="border-style: none solid solid none; width: 25%; border-width: 1px;
                                border-color: #CCCCCC; padding-left: 5px;">
                                <asp:RadioButtonList ID="rdoAppRej" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Selected="True" Text="Approved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Rejected" Value="1"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="4">
                                <asp:Label ID="lblErrMessage" runat="server" Font-Bold="True" Font-Names="Arial"
                                    ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="Btn_Go" runat="server" Text="SEARCH" Width="70px" CssClass="button"
                                    OnClick="Btn_Go_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Button ID="lnkReport" Visible="false" CssClass="button" Width="100" runat="server"
                        Text="Export to Excel" OnClick="lnkReport_Click1" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:GridView ID="gvApplication" CssClass="mGrid1" runat="server" EmptyDataText="No NOC Application submitted till date..."
                        AutoGenerateColumns="False" PagerStyle-HorizontalAlign="Right" OnPageIndexChanging="gvApplication_PageIndexChanging"
                        AllowPaging="true" PagerStyle-CssClass="pgr" PagerSettings-Mode="Numeric" PageSize="10"
                        OnRowDataBound="gvApplication_RowDataBound">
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
                                    <asp:Label ID="lbl_APPID" runat="server" Text='<%# Bind("AppWithDt") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnApp" runat="server" Value='<%# Bind("C_ID") %>'></asp:HiddenField>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Export Country" DataField="CNAME" ItemStyle-Width="5%" />
                            <asp:BoundField HeaderText="Applicant" DataField="CHA" ItemStyle-Width="10%">
                                <ItemStyle Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Details" ItemStyle-Width="75%">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                    <asp:GridView ID="gvProducts" runat="server" CssClass="mGrid2" AutoGenerateColumns="false"
                                        OnRowDataBound="gvProducts_RowDataBound" OnDataBound="gvProducts_DataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Importer" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImporter" runat="server" Text='<%#Bind("Importer")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Bill of Entry" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBOE" runat="server" Text='<%#Bind("BOE")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Product" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Inspection Officer" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAppoint" runat="server" Text='<%#Bind("InsOff")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sampling Details" ItemStyle-Width="35%">
                                                <ItemTemplate>
                                                    <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false"
                                                        OnRowDataBound="gvSample_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sample ID">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSamID" runat="server" Text='<%#Bind("SamID")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Laboratory">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLab" runat="server" Text='<%#Bind("Lab")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Lab Clearance">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRes" runat="server" Text='<%#Bind("Res")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Certificate Date" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCertDate" runat="server" Text='<%#Bind("NOCDate")%>'></asp:Label>
                                                </ItemTemplate>
                                                
                                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="NOC/NCC No." ItemStyle-Width="10%">
                                                
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNocNum" runat="server" Text='<%#Bind("NOCNo")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <ItemStyle Width="75%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="View Application"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:GridView ID="GridView1" Visible="true" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                        OnRowDataBound="gvApplication_RowDataBound">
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
                                    <asp:Label ID="lbl_APPID" runat="server" Text='<%# Bind("AppWithDt") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnApp" runat="server" Value='<%# Bind("C_ID") %>'></asp:HiddenField>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                             <asp:BoundField HeaderText="Export Country" DataField="CNAME" ItemStyle-Width="5%" />
                            <asp:BoundField HeaderText="Applicant" DataField="CHA" ItemStyle-Width="10%">
                                <ItemStyle Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Details" ItemStyle-Width="75%">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                    <asp:GridView ID="gvProducts" runat="server" CssClass="mGrid2" AutoGenerateColumns="false"
                                        OnRowDataBound="gvProducts_RowDataBound" OnDataBound="gvProducts_DataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Importer" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImporter" runat="server" Text='<%#Bind("Importer")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Bill of Entry" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBOE" runat="server" Text='<%#Bind("BOE")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Product" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Inspection Officer" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAppoint" runat="server" Text='<%#Bind("InsOff")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sampling Details" ItemStyle-Width="35%">
                                                <ItemTemplate>
                                                    <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false"
                                                        OnRowDataBound="gvSample_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sample ID">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSamID" runat="server" Text='<%#Bind("SamID")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Laboratory">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLab" runat="server" Text='<%#Bind("Lab")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Lab Clearance">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRes" runat="server" Text='<%#Bind("Res")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Certificate Date" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCertDate" runat="server" Text='<%#Bind("NOCDate")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="NOC/NCC No." ItemStyle-Width="10%">
                                                
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNocNum" runat="server" Text='<%#Bind("NOCNo")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <ItemStyle Width="75%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="View Application"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>

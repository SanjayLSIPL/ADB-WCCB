<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleLabReport.aspx.cs" EnableEventValidation="false" Inherits="AO_SampleLabReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Lab Performance Tracker </legend>
        <table width="100%" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="2">
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td class="bold" align="right" style="border: 1px solid #F2F2F2; height: 25px; width: 40%;
                                font-weight: bold">
                                Year&nbsp;<%--<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Please select an year for which you want to track the samples, This selection is Mandatory." />--%>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; height: 25px; border-width: 1px;
                                border-color: #F2F2F2">
                                &nbsp;
                                <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" Width="220px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" align="right" style="border-style: none solid solid solid; height: 25px;
                                width: 40%; border-width: 1px; border-color: #F2F2F2; font-weight: bold">
                                Month&nbsp;<%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Please select a month for which you want to track the samples, This selection is Mandatory." />--%>
                            </td>
                            <td colspan="1" align="left" style="border-style: none solid solid none; height: 25px;
                                border-width: 1px; border-color: #F2F2F2">
                                &nbsp;
                                <asp:DropDownList ID="ddlMonth" runat="server" Width="220px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" align="right" style="font-weight: bold; height: 25px; border-style: none solid solid solid;
                                width: 40%; border-width: 1px; border-color: #F2F2F2;">
                                Laboratory&nbsp;<%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Please select a Laboratory name for which you want to track the samples, This selection is NOT Mandatory. If you dont make a selection all the result from all the laboratories will be displayed." />--%>
                            </td>
                            <td align="left" style="border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #F2F2F2">
                                &nbsp;
                                <asp:DropDownList ID="ddlLab" runat="server" Width="220px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" align="right" style="font-weight: bold; height: 25px; border-style: none solid solid solid;
                                width: 40%; border-width: 1px; border-color: #F2F2F2;">
                                Status&nbsp;<%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Please select a sample status 'FAILED' or 'PASSED', Search result be displayed according to your selection." />--%>
                            </td>
                            <td align="left" style="border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #F2F2F2">
                                &nbsp;
                                <asp:RadioButtonList ID="rdoAppRej" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table">
                                    <asp:ListItem Selected="True" Text="Passed" Value="Pass">
                                    </asp:ListItem>
                                    <asp:ListItem Text="Failed" Value="Fail">
                                    </asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center" style="height: 25px;">
                                <asp:Button ID="BtnSearch" runat="server" Text="Search" Width="70px" ToolTip="Click to Search"
                                    CssClass="button" OnClick="BtnSearch_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Button ID="btn_Excel" Visible="false" runat="server" Width="100px" CssClass="button"
                        Text="Export to Excel" OnClick="btn_Excel_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView EmptyDataText="No Records found for your search, Refine your search and try again."
                        AllowRecordSelection="false" ID="GV_LabReport" runat="server" AllowFiltering="true"
                        AllowAddingRecords="false" AllowGrouping="true" CssClass="mGrid1" CallbackMode="false"
                        OnPageIndexChanging="gvApplication_PageIndexChanging" AllowPaging="True" PagerStyle-CssClass="pgr"
                        PagerSettings-Mode="Numeric" FolderExports="Export" AutoGenerateColumns="False"
                        GenerateRecordIds="true">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample ID">
                                <ItemTemplate>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Bind("SamID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Laboratory">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("Lab") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample Received On">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("ReceiptDate") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Products">
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("Prd") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BOE Date">
                                <ItemTemplate>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("BillDate") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Expected Time For Analysis[In Days] ">
                                <ItemTemplate>
                                    <asp:Label ID="Label6" runat="server" Text='<%# Bind("Days") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Proposed Date of Report">
                                <ItemTemplate>
                                    <asp:Label ID="Label7" runat="server" Text='<%# Bind("ResultDate") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Analysis Result">
                                <ItemTemplate>
                                    <asp:Label ID="Label8" runat="server" Text='<%# Bind("Result") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <asp:Label ID="Label9" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Lab Code No.">
                                <ItemTemplate>
                                    <asp:Label ID="Label10" runat="server" Text='<%# Bind("LabCode") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Country of Origin">
                                <ItemTemplate>
                                    <asp:Label ID="Label11" runat="server" Text='<%# Bind("Country") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Report Email Date">
                                <ItemTemplate>
                                    <asp:Label ID="Label12" runat="server" Text='<%# Bind("ResultDate1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Report Hard Copy Date">
                                <ItemTemplate>
                                    <asp:Label ID="Label13" runat="server" Text='<%# Bind("ResultDate2") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right"></PagerStyle>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="RectDiscDetails.aspx.cs" Inherits="CHA_RectDiscDetails" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConDetails" TagPrefix="CD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style>
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%">
        <tr>
            <td>
                <fieldset>
                    <legend>Consignment Details</legend>
                    <CD:ConDetails ID="conDtls" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset>
                    <legend>Rectifiable Discrepancy Details</legend>
                     <asp:GridView ID="gridDiscDtls" runat="server" CssClass="mGrid1" EmptyDataText=""
                        PageSize="10" AllowPaging="True" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsigmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Inspector" DataField="InspOfficerName">
                                <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                <ItemStyle HorizontalAlign="Center" Width="14%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="CFSLocation">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CfsLoc") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Rectifiable Discrepancy" DataField="RemDisc">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Reason">
                                <ItemTemplate>
                                <asp:Label ID="lblDiscReason" runat="server" Text='<%#Bind("DiscFxRmk") %>'></asp:Label>   
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                <ItemStyle HorizontalAlign="Center" Width="30%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Sample Collection Date" DataField="SampColDate">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td style="text-align: right; width: 50%; padding-right: 10px;">
                            <span style="color: Black;">Select Rectifiable Discrepancy Status</span>&nbsp;<font size="1"
                                color="red">*</font>
                        </td>
                        <td style="width: 50%;">
                            <asp:DropDownList ID="drpStatus" runat="server" Width="250px">
                                <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Rectified" Value="Y"></asp:ListItem>
                               <%-- <asp:ListItem Text="Not Rectified" Value="N"></asp:ListItem>--%>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="reqStatus" runat="server" ControlToValidate="drpStatus"
                                ErrorMessage="Select Rectifiable Discrepancy Status." InitialValue="0" ValidationGroup="Common"
                                Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right; width: 50%; padding-right: 10px;">
                            <span style="color: Black;">Discrepancy Rectified/Not Rectified Date</span>&nbsp;<font size="1"
                                color="red">*</font>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDate" runat="server" Width="250px"></asp:TextBox>
                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDate"
                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                            </cc1:TextBoxWatermarkExtender>
                            <asp:RequiredFieldValidator ID="reqDate" runat="server" ControlToValidate="txtDate"
                                Display="Dynamic" ErrorMessage="Enter Date" ValidationGroup="Common" Width="50%"
                                CssClass="Error"></asp:RequiredFieldValidator>
                            <cc1:CalendarExtender ID="Calendar3" Format="dd/MM/yyyy" TargetControlID="txtDate"
                                runat="server">
                            </cc1:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right; width: 50%; padding-right: 10px;">
                            <span style="color: Black;">Remark</span>&nbsp;<font size="1" color="red">*</font>
                        </td>
                        <td style="width: 50%;">
                            <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="250px"></asp:TextBox>
                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtRemark"
                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Remark">
                            </cc1:TextBoxWatermarkExtender>
                            <asp:RequiredFieldValidator ID="reqRemark" runat="server" ControlToValidate="txtRemark"
                                Display="Dynamic" ErrorMessage="Enter Remark" ValidationGroup="Common" Width="50%"
                                CssClass="Error"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: center;">
                            <asp:Button ID="btnSave" runat="server" Text="Save Details" CssClass="button" Width="150px"
                                OnClick="btnSave_Click" ValidationGroup="Common" />&nbsp;&nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="button" Width="150px"
                                OnClick="btnCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <div align="center" runat="server" id="divMsg" visible="false" style="background-color: #66FF66;
                    width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                    color: #003300; border-style: none;">
                   Rectifiable Discrepancy Update Details has been Saved Successfully
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

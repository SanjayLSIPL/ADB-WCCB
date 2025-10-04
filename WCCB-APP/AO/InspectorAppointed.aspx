<%@ Page  Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="InspectorAppointed.aspx.cs" Inherits="AO_InspectorAppointed" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) - Waiting for Sampling</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView CssClass="mGrid1" ID="GV_Payment" PageSize="10" AllowPaging="True"
                                PagerSettings-Mode="Numeric" runat="server" Width="100%" AutoGenerateColumns="false"
                                OnPageIndexChanging="GV_Payment_PageIndexChanging" OnRowDataBound="GV_Payment_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="ChkID" ToolTip='<%# Bind("ConsignmentID") %>' />
                                            <asp:HiddenField ID="hdnAppID1" runat="server" Value='<%# Bind("ConsignmentID") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Application ID" DataField="AppID" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="CHA" DataField="CHA" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                    <asp:BoundField HeaderText="Total Payment" DataField="Amount" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                    <asp:TemplateField HeaderText="Details">
                                        <ItemTemplate>
                                            <asp:GridView CssClass="mGrid2" runat="server" ID="gvSampleDetails" Width="100%"
                                                AutoGenerateColumns="false">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Item Desc [HS Code]" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderStyle-Width="25%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%" />
                                                    <asp:BoundField HeaderText="Sample" DataField="NoofSample" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                                    <%--<asp:BoundField HeaderText="Total Payment" DataField="Amount" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />--%>
                                                    <asp:BoundField HeaderText="CFS Location" DataField="CFS" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderStyle-Width="25%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%" />
                                                    <asp:BoundField HeaderText="Officer Name" DataField="INS" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderStyle-Width="15%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                                    <asp:BoundField HeaderText="Appointment Date Time" DataField="APNTDATE" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="63%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnAppID" runat="server" Value='<%# Bind("ConsignmentID") %>' />
                                            <asp:LinkButton ID="lnkProcess" runat="server" Text="View Application" OnClick="lnkAction_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px; width: 50%">
                    <legend style="margin: 0;">Inspector Officer Assignment</legend>
                    <table>
                        <tr>
                            <td align="left" height="20" style="width: 25%">
                                Inspection Officer
                            </td>
                            <td align="left" height="20" style="width: 25%">
                                <asp:DropDownList ID="drpInspOfficer" runat="server" Width="150px">
                                </asp:DropDownList>
                                <asp:Label ID="lblInsErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="20" style="width: 25%">
                                Appointment Date
                            </td>
                            <td align="left" style="width: 25%">
                                <asp:TextBox ID="txtAppDate" runat="server" MaxLength="10" Width="150px" ToolTip="Please Enter Date of Appointment"></asp:TextBox>
                                <cc1:CalendarExtender ID="Calendar1" Format="dd/MM/yyyy" TargetControlID="txtAppDate"
                                    runat="server">
                                </cc1:CalendarExtender>
                                <asp:Label ID="lblAppDateErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="20" style="width: 25%">
                                Appointment Time From
                            </td>
                            <td align="left" height="20" style="width: 25%">
                                <asp:DropDownList ID="drpHHFrom" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="drpMMfrom" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="drpAPfrom" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="20" style="width: 25%">
                                Appointment Time To
                            </td>
                            <td align="left" height="20" style="width: 25%">
                                <asp:DropDownList ID="drpHHto" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="drpMMto" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="drpAPto" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="20" style="width: 25%">
                                Remark(s)&nbsp;
                            </td>
                            <td align="left" height="20" style="width: 25%">
                                <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="200px" ToolTip="Please Enter Remarks"></asp:TextBox>
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" colspan="2">
                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" ToolTip="Click To Assign Inspector for Product(s)"
                                    OnClick="btnSubmit_Click" />
                                &nbsp;
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" ToolTip="Click To Return Home" />
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                            <td align="left" height="20" style="width: 25%">
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    <table id="tblMsg" runat="server" visible="false" width="100%">
        <%-- <tr>
            <td align="center" style="height: 25px;" class="tagheader">
                Assign / Appoint Inspection Officer
            </td>
        </tr>--%>
        <tr id="trRej" runat="server">
            <td align="center">
                <table>
                    <tr>
                        <td>
                            <span style="font-size: 11pt"><em>Inspection officer has been assigned successfully.</em></span>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" style="font-family: tahoma; font-size: smaller; font-weight: bold;
                color: #000080">
                <asp:LinkButton runat="server" ID="lnk_Home" Text="Return Home" ToolTip="Click To Return Home"
                    OnClientClick="javascript:location.href='Home_Status.aspx'"></asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>

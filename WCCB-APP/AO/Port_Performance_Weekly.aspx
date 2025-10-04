<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" EnableEventValidation="false"
    CodeFile="Port_Performance_Weekly.aspx.cs" Inherits="Admin_Port_Performance_Weekly"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="0" cellspacing="0" style="border: 1px solid #000000">
        <tr>
            <%--<td style="font-family: tahoma; font-weight: bold; text-align: center; border: 1px solid #C0C0C0; width:80%;">
                Select Port &nbsp : &nbsp
                <asp:DropDownList ID="DDL_Ports" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDL_Ports_SelectedIndexChanged">
                </asp:DropDownList>
            </td>--%>
            <td style="font-weight: bold; text-align: right; border-style: solid solid solid none;
                border-width: 1px; border-color: #C0C0C0; padding-right: 5px" colspan="2">
                &nbsp; Location :
                <asp:Label ID="lbl_Portname" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="right" colspan="2">
                <asp:Button ID="btn_Excel" Visible="false" runat="server" Width="100px" CssClass="button"
                    Text="Export to Excel" OnClick="btn_Excel_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>PORT PERFORMANCE REPORT</legend>
                    <asp:GridView runat="server" ID="GV_WKLY_Report" AutoGenerateColumns="False" Width="100%"
                        OnRowDataBound="GV_WKLY_Report_RowDataBound" CssClass="mGrid2" OnRowCreated="GV_WKLY_Report_RowCreated">
                        <Columns>
                            <asp:BoundField DataField="DT" HeaderStyle-Width="15%">
                                <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                <ItemStyle Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SC_DAYS" HeaderText="Days*" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SC_HRS" HeaderText="Hours" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <%--<asp:BoundField DataField="SC_MINS" HeaderText="Min" ItemStyle-BackColor="White"
                            ItemStyle-Font-Bold="false" />--%>
                            <asp:BoundField DataField="SCR_APPS" HeaderText="Total Applications Scrutinized"
                                ItemStyle-BackColor="White" ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="INS_DAYS" HeaderText="Days*" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="INS_HRS" HeaderText="Hours" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <%--<asp:BoundField DataField="INS_MINS" HeaderText="Min" ItemStyle-BackColor="White"
                            ItemStyle-Font-Bold="false" />--%>
                            <asp:BoundField DataField="INS_APPS" HeaderText="Total Applications Inspected" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="ANA_DAYS" HeaderText="Days*" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="ANA_HRS" HeaderText="Hours" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <%--<asp:BoundField DataField="ANA_MINS" HeaderText="Min" ItemStyle-BackColor="White"
                            ItemStyle-Font-Bold="false" />--%>
                            <asp:BoundField DataField="ANA_APPS" HeaderText="Total Applications Analyzed" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NOC_DAYS" HeaderText="Days*" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NOC_HRS" HeaderText="Hours" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <%--<asp:BoundField DataField="NOC_MINS" HeaderText="Min" ItemStyle-BackColor="White"
                            ItemStyle-Font-Bold="false" />--%>
                            <asp:BoundField DataField="NOC_APPS" HeaderText="Total NOCs Generated" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="TOT_DAYS" HeaderText="Days*" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="TOT_HRS" HeaderText="Hours" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                            <%--<asp:BoundField DataField="TOT_MINS" HeaderText="Min" ItemStyle-BackColor="White" ItemStyle-Font-Bold="false" />--%>
                            <asp:BoundField DataField="TOT_APPS" HeaderText="Total Applications" ItemStyle-BackColor="White"
                                ItemStyle-Font-Bold="false" HeaderStyle-Width="5%">
                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                <ItemStyle BackColor="White" Font-Bold="False" Height="25px" HorizontalAlign="Center" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td align="left" colspan="2">
                *Zero number of days indicates that applications were processed by the concerned
                officer on the same day.
                <br />
                **Average has been calculated against the total applications processed under one
                stage in a time frame.
            </td>
        </tr>
    </table>
</asp:Content>

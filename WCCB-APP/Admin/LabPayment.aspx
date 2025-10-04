<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LabPayment.aspx.cs" Inherits="Admin_LabPayment" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptWater" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td class="tagheader" height="25px" colspan="3">
                            Sample Detail(s) Of Laboratory Accepted for Payment
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td colspan="3">
                            <asp:GridView Width="100%" CssClass="mGrid1" PagerStyle-CssClass="pgr" runat="server"
                                ID="grd_SampleForPayments" AllowPaging="True" AutoGenerateColumns="False" PageSize="50"
                                EmptyDataText="No Application(s) are pending for payment..." Font-Bold="True"
                                Font-Names="Tahoma" Font-Size="Smaller" OnDataBound="grd_SampleForPayments_DataBound">
                                <PagerSettings FirstPageText="First" LastPageText="Last" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Application ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ConID" runat="server" Text='<%# Bind("AppID") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="NOC Application ID">
                                        <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAppID" Text='<%# Bind("ConID") %>'></asp:Label>
                                            <%--<asp:LinkButton ID="lblAppID" runat="server" Text='<%# Bind("ConID") %>' OnClick="lblAppID_click"></asp:LinkButton>--%>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sample ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_SampleID" runat="server" Text='<%# Bind("Sample") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Labcode" HeaderText="Lab Code" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="StartDate" HeaderText="Analysis Start Date" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="EndDate" HeaderText="Analysis End Date" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ResultDate" HeaderText="Date of Result" ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Result">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Result" runat="server" Text='<%# Bind("Result") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Font-Bold="True" Font-Names="Tahoma" Font-Size="Smaller" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" Visible="false">
                                        <ItemTemplate>
                                            <asp:DropDownList runat="server" ID="ddlAction" AutoPostBack="true" OnSelectedIndexChanged="ddlAction_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Value="0">-Select-</asp:ListItem>
                                                <asp:ListItem Value="1">Paid</asp:ListItem>
                                                <asp:ListItem Value="2">Clarification</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="lblErr" runat="server" Text="<BR/>Please Select" ForeColor="Red" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="100px" />
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remark(s)" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="150px" CssClass="chkItem"
                                                OnTextChanged="txtRemark_TextChanged" AutoPostBack="true" />
                                            <asp:Label ID="lblErrText" runat="server" Text="<BR/>Please Enter Reason for Clarification"
                                                ForeColor="Red" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="100px" />
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                            <asp:Label ID="lblAppErr" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="3" align="left" style="border: solid 1px grey;">
                            &nbsp;
                            <table style="width: 100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px">
                                        Amount
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                        <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFVAMT" runat="server" Display="Dynamic" ErrorMessage="&lt;br/&gt;Please Enter Amount "
                                            ValidationGroup="Submit" ControlToValidate="txtAmount"></asp:RequiredFieldValidator>
                                    </td>
                                    <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        font-weight: bold; text-align: left; padding-left: 5px">
                                        &nbsp;
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        DD/Cheque No.
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtDDNumber" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFVDDN" runat="server" Display="Dynamic" ErrorMessage="&lt;br/&gt;Please Enter DD Number "
                                            ValidationGroup="Submit" ControlToValidate="txtDDNumber"></asp:RequiredFieldValidator>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        DD/Cheque Date
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtDDDate" runat="server"></asp:TextBox>
                                        <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                        <cc1:CalendarExtender ID="cal" runat="server" Format="dd/MM/yyyy" PopupButtonID="img_Cal"
                                            TargetControlID="txtDDDate">
                                        </cc1:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="RFVDDD" runat="server" ControlToValidate="txtDDDate"
                                            Display="Dynamic" ErrorMessage="&lt;BR/&gt;Please Enter Issue Date" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Issuing Bank
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtIssueBank" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFVIB" runat="server" ControlToValidate="txtIssueBank"
                                            Display="Dynamic" ErrorMessage="&lt;BR/&gt;Please Enter Issuing Bank" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        Branch Name
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtBranch" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFVB" runat="server" ControlToValidate="txtBranch"
                                            Display="Dynamic" ErrorMessage="&lt;BR/&gt;Please Enter Branch Name" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" align="left" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        padding-left: 5px; border-width: 1px; border-color: #C0C0C0">
                                        <b>Remark(s)</b>
                                    </td>
                                    <td colspan="3" align="left" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="300px" CssClass="chkItem"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtRemarks"
                                            WatermarkText="NA">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <asp:Button ID="Btn_Proceed" runat="server" Text="Pay To Laboratory" OnClick="Btn_Proceed_Click"
                                ValidationGroup="Submit" CssClass="button" />
                            &nbsp;
                            <asp:Button ID="BtnHome" runat="server" Text="Cancel" CssClass="button" OnClick="BtnHome_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PaymentRequests.aspx.cs" Inherits="Labs_PaymentRequests" Title="List of Sample(s) Tested" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) Tested</legend>
                    <%--<asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <table width="100%" id="tbl_Main" runat="server">
                        <tr>
                            <td colspan="2">
                                <asp:GridView ID="gv_Application" Width="100%" CssClass="mGrid1" PageSize="20" PagerStyle-CssClass="pgr"
                                    runat="server" AllowPaging="true" AutoGenerateColumns="false" OnPageIndexChanging="gv_Application_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Chkbx" runat="server" ToolTip='<%#Bind("SMID1") %>' />
                                                <asp:HiddenField ID="hdnSamID" runat="server" Value='<%#Bind("SMID1") %>' />
                                                <asp:HiddenField ID="hdnConID" runat="server" Value='<%#Bind("CONID") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="CONID" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="SampleID" DataField="SMID1" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="ANSDT" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="ANEDT" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Report Date" DataField="RDCDT" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Result" DataField="TR" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr runat="server" id="row1">
                            <td style="width: 50%; font-family: Tahoma;" align="right">
                                Select Authorized Officer&nbsp;
                                <%--<asp:Image ID="img4" runat="server" alt="" ImageUrl="~/Icons/Q3.png" ToolTip="Pease Select Authorized Officers." />--%>
                            </td>
                            <td align="left">
                                &nbsp;<asp:DropDownList ID="drp_AOList" Width="200px" runat="server" Font-Names="Tahoma">
                                </asp:DropDownList>
                                &nbsp;
                                <asp:Button runat="server" ID="btn_PaymentReq" CssClass="button" OnClick="btn_PaymentReq_Click"
                                    Text="Submit Application" /><br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic"
                                    ControlToValidate="drp_AOList" InitialValue="0" CssClass="Error" ErrorMessage=" Select Authorized Officer "></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                    </table>
                    <asp:HiddenField runat="server" ID="hdnTax" />
                    <asp:HiddenField runat="server" ID="hdnfee" />
                    <table runat="server" id="tbl_Msg" visible="false" width="100%" align="center">
                        <%--<tr>
                            <td align="center">
                                <span style="font-size: 11pt"><em>Payment request sent Successfully.</em></span>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:LinkButton runat="server" ID="lnk_ReturnBack" Font-Size="X-Small" Font-Names="tahoma"
                                    ForeColor="#3B5998" Font-Bold="true" Text="Return Back" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
                            </td>
                        </tr>--%>
                        <tr>
                            <td align="center" style="width: 100%; height: 25px;">
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="width: 100%; height: 25px;">
                                <asp:LinkButton runat="server" ID="lnk_ReturnBack" Font-Size="X-Small" Font-Names="tahoma"
                                    ForeColor="#3B5998" Font-Bold="true" Text="Return Back" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                    <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

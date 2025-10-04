<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_AdminDashboard.aspx.cs" Inherits="Admin_FIPS_AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <%--<script src="../JS/FIPS_AdminCommonJS.js"></script>--%>
    <script src="../JS/GoogleJquery2.1.1.js"></script>
    <script src="../JS/ToggleActiveInactive.js"></script>
    <table class="table table-bordered table-striped">
        <tbody>
            <tr>
                <td colspan="2">
                    <div>
                        <div style="width: 100%; float: left">
                            <h4 class="text" style="font-weight: 900; padding-left: 0%">
                                <center>  Admin Dashboard </center>
                            </h4>
                        </div>                        
                        <div style="width: 40%; float: right; text-align: right">
                            <div style="float: right;">
                                <input type="checkbox" id="LegendChkInactive" disabled="disabled" class="MyToggleCheckbox cmn-toggle cmn-toggle-round">
                                <label class="MyToggleLabel" for="LegendChkInactive"></label>
                            </div>
                            <div style="float: right; font-size: 18px; font-weight: bold; margin-right: 5px;">Inactive</div>
                            <div style="float: right; margin-right: 12px;">
                                <input type="checkbox" id="LegendChkActive" disabled="disabled" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" checked="checked">
                                <label class="MyToggleLabel" for="LegendChkActive"></label>
                            </div>
                            <div style="float: right; font-size: 18px; font-weight: bold; margin-right: 5px;">Active</div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="width: 50%; text-align: center; border: 1px solid #c4c2c2;" colspan="1">
                    <div style="margin-top: -15px; height: 30px; color: white; line-height: 35px;">
                        <h3 class="GridmainHeader">RECENT PROFILING DETAILS (for last 30 days)</h3>
                    </div>
                    <div id="div1">
                        <asp:Literal ID="ltPieHead" runat="server"></asp:Literal>
                    </div>
                    <div id="DivPieChart" style="width: 100%; height: 300px; font-size: 15px;" />
                    <asp:Literal ID="ltNewJS" runat="server"></asp:Literal>
                </td>
                <td style="width: 50%; text-align: center; border: 1px solid #c4c2c2;" colspan="1">
                    <div style="margin-top: -15px; margin-bottom: 3px; height: 30px; color: white; line-height: 35px;">
                        <h3 class="GridmainHeader">HS CODE CATEGORIZATION</h3>
                    </div>
                    <asp:GridView Width="100%" ID="Grd_HSCODE" runat="server" AutoGenerateColumns="False" AllowPaging="false"
                        EmptyDataRowStyle-Font-Bold="true" EmptyDataText="HS CODE data is not available!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                        <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="2%" HeaderStyle-Width="2%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex +1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Category" DataField="Category" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField HeaderText="No. of HS Codes" DataField="HSCODE_CNT" />
                        </Columns>
                    </asp:GridView>
                    <div style="clear: both;">
                        <br />
                    </div>
                    <div style="margin-top: -15px; margin-bottom: 3px; height: 30px; color: white; line-height: 35px;">
                        <h3 class="GridmainHeader">PARAMETERS SETTING</h3>
                    </div>
                    <asp:GridView Width="100%" ID="Grd_PARAMETERS" runat="server" AutoGenerateColumns="False" AllowPaging="false"
                        EmptyDataRowStyle-Font-Bold="true" EmptyDataText="Parameters Setting is not available!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                        <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="2%" HeaderStyle-Width="2%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex +1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Consignment Type" DataField="ConsignmentType" ItemStyle-HorizontalAlign="Left" />
                            <asp:TemplateField HeaderText="HS Code">
                                <ItemTemplate>
                                    <div class="switch">
                                        <input id="ChkActiveInactiveHSCODE" disabled="disabled" checked='<%# Convert.ToBoolean(Eval("HSC").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                        <label class="MyToggleLabel" for="ChkActiveInactiveHSCODE"></label>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IE CODE">
                                <ItemTemplate>
                                    <div class="switch">
                                        <input id="ChkActiveInactiveIECODE" disabled="disabled" checked='<%# Convert.ToBoolean(Eval("IEC").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                        <label class="MyToggleLabel" for="ChkActiveInactiveIECODE"></label>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="HS Code" DataField="HSCode" />
                            <asp:BoundField HeaderText="IE CODE" DataField="IECODE" />--%>
                            <asp:TemplateField HeaderText="Manufacturer<br/>Name">
                                <ItemTemplate>
                                    <div class="switch">
                                        <input id="ChkActiveInactiveMName" disabled="disabled" checked='<%# Convert.ToBoolean(Eval("MNF").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                        <label class="MyToggleLabel" for="ChkActiveInactiveMName"></label>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="COO">
                                <ItemTemplate>
                                    <div class="switch">
                                        <input id="ChkActiveInactiveCoo" disabled="disabled" checked='<%# Convert.ToBoolean(Eval("COO").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                        <label class="MyToggleLabel" for="ChkActiveInactiveCoo"></label>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="Manufacturer<br/>Name" DataField="Manufacturer Name" HtmlEncode="false" />
                            <asp:BoundField HeaderText="CoO" DataField="COO" />--%>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td style="text-align: center; border: 1px solid #c4c2c2;" colspan="2">
                    <div style="margin-top: -15px; margin-bottom: 3px; height: 30px; color: white; line-height: 35px;">
                        <h3 class="GridmainHeader">SAMPLING LOGIC</h3>
                    </div>
                    <asp:GridView Width="100%" ID="Grd_SAMLINGLOGIC" runat="server" AutoGenerateColumns="False" AllowPaging="false"
                        EmptyDataRowStyle-Font-Bold="true" EmptyDataText="HS CODE data is not available!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                        <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="2%" HeaderStyle-Width="3%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex +1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Category" DataField="Category" ItemStyle-Width="12%" HeaderStyle-Width="12%" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField HeaderText="Phase of Sampling" DataField="SlotNo" ItemStyle-Width="12%" HeaderStyle-Width="12%" />
                            <asp:BoundField HeaderText="Frequency of Phase" DataField="SlotSize" ItemStyle-Width="12%" HeaderStyle-Width="12%" />
                            <asp:BoundField HeaderText="No. of Samples to be drawn" DataField="NoofSamples" ItemStyle-Width="12%" HeaderStyle-Width="12%" />
                            <asp:BoundField HeaderText="No. of Products from which sample has to be drawn" DataField="GroupSize" ItemStyle-Width="16%" HeaderStyle-Width="16%" />
                            <asp:BoundField HeaderText="Phase of Sampling in case of Failure" DataField="FailedSlotNo" ItemStyle-Width="16%" HeaderStyle-Width="16%" />
                            <asp:BoundField HeaderText="Phase of Sampling in case of Pass" DataField="PassedSlotNo" ItemStyle-Width="16%" HeaderStyle-Width="16%" />
                        </Columns>
                    </asp:GridView>
                    <%--<div id="DivColumnChartImporters" style="height: 400px; width: 100%;"></div>--%>
                </td>
            </tr>
            <tr>
                <td style="text-align: center; border: 1px solid #c4c2c2;" colspan="2">
                    <div style="margin-top: -15px; margin-bottom: 3px; height: 30px; color: white; line-height: 35px;">
                        <h3 class="GridmainHeader">Alerts</h3>
                    </div>
                    <asp:GridView Width="100%" ID="Grd_Alerts" runat="server" AutoGenerateColumns="False" AllowPaging="false" OnDataBound="Grd_Alerts_DataBound"
                        EmptyDataRowStyle-Font-Bold="true" EmptyDataText="Alert Details are not available!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                        <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Left" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="2%" HeaderStyle-Width="2%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex +1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Alert" DataField="Alertmsg" />
                            <asp:BoundField HeaderText="HS CODE" DataField="HSCode" />
                            <asp:BoundField HeaderText="Country" DataField="Country_Name" />
                            <asp:TemplateField HeaderText="Alert Duration">
                                <ItemTemplate>
                                    <div><%# String.Format("{0:dd/MMM/yyyy}", Eval("AlertFrom")) %> <b>-</b> <%# String.Format("{0:dd/MMM/yyyy}", Eval("AlertTo")) %></div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Active Status">
                                <ItemTemplate>
                                    <div class="switch">
                                        <input id="ChkActive" checked='<%# Convert.ToBoolean(Eval("IsActive").ToString()=="True" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                        <label class="MyToggleLabel" for="ChkActive"></label>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </tbody>
    </table>
</asp:Content>


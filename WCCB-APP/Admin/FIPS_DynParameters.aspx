<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_DynParameters.aspx.cs" Inherits="Admin_FIPS_DynParameters" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script src="../JS/FIPS_AdminCommonJS.js"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <script src="../JS/GoogleJquery2.1.1.js"></script>
    <script src="../JS/ToggleActiveInactive.js"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePnlSelect" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%" class="table table-bordered table-striped">
                <tr style="padding: 0px;">
                    <td colspan="6">
                        <div class="box-body text-center" style="height: 30px;">
                            <h4 class="text" style="font-weight: 900; width: 100%; float: left; padding-left: 0%;">Manage Parameters</h4>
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
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="1" runat="server" AssociatedUpdatePanelID="UpdatePnlSelect">
                            <ProgressTemplate>
                                <div class="divWaiting">
                                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="../Icons/Wait.gif" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center" colspan="6">
                        <asp:GridView Width="100%" ID="Grd_PARAMETERS" runat="server" AutoGenerateColumns="False" AllowPaging="false"
                            EmptyDataRowStyle-Font-Bold="true" EmptyDataText="Parameters Settings is not available!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                            <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" Width="19%" Height="19%" />
                            <RowStyle HorizontalAlign="Center" Width="19%" Height="19%" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="2%" HeaderStyle-Width="2%">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Consignment Type" DataField="ConsignmentType" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="19%" HeaderStyle-Height="19%" />
                                <asp:TemplateField HeaderText="HS Code">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkHSCODE" checked='<%# Convert.ToBoolean(Eval("HSC").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkHSCODE"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IE CODE">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkIECODE" checked='<%# Convert.ToBoolean(Eval("IEC").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkIECODE"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Manufacturer<br/>Name">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkMName" checked='<%# Convert.ToBoolean(Eval("MNF").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkMName"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CoO">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkCoO" checked='<%# Convert.ToBoolean(Eval("COO").ToString()=="1" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkCoO"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                    <ItemTemplate>
                                        <div>
                                            <asp:LinkButton ID="LinkToggleStatus" OnClientClick="return confirm('Are you sure to submit all changes?');" runat="server" data-ParamState='<%#Eval("ParamState") %>'
                                                CommandArgument='<%#Eval("ConsignmentCode") %>' data-RowState='<%#Eval("RowState") %>' Text="Submit Changes" OnClick="LinkToggleStatus_Click"></asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Grd_PARAMETERS" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

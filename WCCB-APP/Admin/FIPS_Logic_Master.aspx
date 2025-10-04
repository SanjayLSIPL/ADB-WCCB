<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_Logic_Master.aspx.cs" Inherits="Admin_FIPS_Logic_Master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script src="../JS/FIPS_AdminCommonJS.js"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <script src="../JS/ToggleActiveInactive.js"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePnlSelect" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%" class="table table-bordered table-striped">
                <tr style="padding: 0px;">
                    <td colspan="6">
                        <div class="box-body text-center" style="height: 30px;">
                            <h4 class="text" style="font-weight: 900; width: 80%; float: left; padding-left: 12%;">Manage Logic</h4>
                            <div style="float: right; margin-right: 7px; width: 12%; text-align: right;">
                                <asp:Button ID="LinkAddNewLogic" runat="server" CausesValidation="false" Text="Add New Logic" OnClick="LinkAddNewLogic_Click" CssClass="btn btn-info"></asp:Button>
                                <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblMode" runat="server" Text="Load" Visible="false"></asp:Label>
                            </div>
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
                <tr runat="server" id="tr_AddEditLogic">
                    <td colspan="6">
                        <table style="width: 100%" class="table table-bordered table-striped">
                            <tr>
                                <td class="pageHeading" colspan="6"><strong>
                                    <asp:Label ID="lblHead" runat="server" Text="Add New Logic"></asp:Label></strong></td>
                            </tr>
                            <tr>
                                <td style="width: 20%;"><b>Category</b></td>
                                <td style="width: 14%;">
                                    <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" Display="None" InitialValue="0" ValidationGroup="VG" runat="server" ControlToValidate="ddlCategory" ErrorMessage="Select Category"></asp:RequiredFieldValidator>
                                </td>
                                <td style="width: 20%;"><b>Phase of Sampling</b></td>
                                <td style="width: 14%;">
                                    <asp:Label ID="txtSlotNo" runat="server" CssClass="form-control"></asp:Label>
                                    <%--<asp:RequiredFieldValidator  ID="RequiredFieldValidator1" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtSlotNo" ErrorMessage="Enter Phase of Sampling"></asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txtSlotNo"></cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td style="width: 20%;"><b>Frequency of Phase</b><div>(0 to 20)</td></div>
                                <td style="width: 12%;">
                                    <asp:TextBox ID="txtSlotSize" runat="server" MaxLength="5" CssClass="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtSlotSize" ErrorMessage="Enter Frequency of Phase"></asp:RequiredFieldValidator>
                                    <asp:RangeValidator ID="Range1" runat="server" MinimumValue="0" MaximumValue="20" Type="Integer" ControlToValidate="txtSlotSize" ErrorMessage="Range of Frequency of Phase must be 0 to 20" ValidationGroup="VG" Display="None"></asp:RangeValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txtSlotSize"></cc1:FilteredTextBoxExtender>
                                </td>
                            </tr>
                            <tr>
                                <td><b>No. of Samples to be drawn</b>&nbsp;(1 to 20)</td>
                                <td>
                                    <asp:TextBox ID="txtNoofSamples" runat="server" MaxLength="5" CssClass="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtNoofSamples" ErrorMessage="Enter No. of Samples to be drawn"></asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txtNoofSamples"></cc1:FilteredTextBoxExtender>
                                    <asp:RangeValidator MinimumValue="1" MaximumValue="20" Type="Integer" ControlToValidate="txtNoofSamples" ErrorMessage="Range of No. of Samples to be drawn must be 1 to 20" ValidationGroup="VG" Display="None" ID="Range2" runat="server"></asp:RangeValidator>
                                </td>
                                <td><b>No. of Products from which sample has to be drawn</b>&nbsp;(1 to 100)</td>
                                <td>
                                    <asp:TextBox ID="txtGroupSize" runat="server" MaxLength="5" CssClass="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtGroupSize" ErrorMessage="Enter No. of Products from which sample has to be drawn"></asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txtGroupSize"></cc1:FilteredTextBoxExtender>
                                    <asp:RangeValidator ID="Range3" runat="server" MinimumValue="1" MaximumValue="100" Type="Integer" ControlToValidate="txtGroupSize" ErrorMessage="Range of No. of Products from which sample has to be drawn must be 1 to 100" ValidationGroup="VG" Display="None"></asp:RangeValidator>
                                    <asp:CompareValidator ControlToCompare="txtNoofSamples" Operator="GreaterThanEqual" ControlToValidate="txtGroupSize" Type="Integer" ErrorMessage="No. of Products from which sample has to be drawn should be greater than or equal to No. of Samples to be drawn" Display="None" ID="Compare1" runat="server" ValidationGroup="VG"></asp:CompareValidator>
                                </td>
                                <td><b>Phase of Sampling in case of Failure</b></td>
                                <td>
                                    <asp:DropDownList ID="ddlFailedSlotNo" runat="server" CssClass="form-control"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td><b>Phase of Sampling in case of Pass</b></td>
                                <td>
                                    <asp:DropDownList ID="ddlPassedSlotNo" runat="server" CssClass="form-control"></asp:DropDownList>
                                </td>
                                <td><b>Active Status</b></td>
                                <td>
                                    <asp:DropDownList ID="ddlStatus" CssClass="form-control" AutoPostBack="false" runat="server">
                                        <asp:ListItem Text="True" Value="True" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="6" style="text-align: center;">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" ValidationGroup="VG" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                                    &nbsp;
                                    <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn btn-success" OnClick="btnClose_Click" />
                                    <asp:ValidationSummary ID="programmaticID" DisplayMode="BulletList" EnableClientScript="true" ShowSummary="false"
                                        ShowMessageBox="true" HeaderText="Following Details Missing:" runat="server" ValidationGroup="VG" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6">
                                    <span style="float: left;"><strong>Note</strong>&nbsp;:&nbsp;</span>
                                    <span style="float: left;">When Frequency of Phase is set to '0', it emplies infinite frequency.</span>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr runat="server" id="tr_Grd_Result">
                    <td style="text-align: center" colspan="6">
                        <asp:GridView Width="100%" ID="Grd_Result" runat="server" AutoGenerateColumns="False" AllowPaging="false" PageSize="500"
                            EmptyDataRowStyle-Font-Bold="true" EmptyDataText="No Parameter(s) found!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                            <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                            <RowStyle HorizontalAlign="Left" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Category" DataField="Category" ItemStyle-Width="12%" HeaderStyle-Width="12%" />
                                <asp:BoundField HeaderText="Phase of Sampling" DataField="SlotNo" ItemStyle-Width="6%" HeaderStyle-Width="6%" />
                                <asp:BoundField HeaderText="Frequency of Phase" DataField="SlotSize" ItemStyle-Width="6%" HeaderStyle-Width="6%" />
                                <asp:BoundField HeaderText="No. of Samples to be drawn" DataField="NoofSamples" ItemStyle-Width="6%" HeaderStyle-Width="6%" />
                                <asp:BoundField HeaderText="No. of Products from which sample has to be drawn" DataField="GroupSize" ItemStyle-Width="6%" HeaderStyle-Width="6%" />
                                <asp:BoundField HeaderText="Phase of Sampling in case of Failure" DataField="FailedSlotNo" ItemStyle-Width="8%" HeaderStyle-Width="8%" />
                                <asp:BoundField HeaderText="Phase of Sampling in case of Pass" DataField="PassedSlotNo" ItemStyle-Width="8%" HeaderStyle-Width="8%" />
                                <asp:TemplateField HeaderText="Active Status" ItemStyle-Width="6%" HeaderStyle-Width="6%">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkActive" checked='<%# Convert.ToBoolean(Eval("IsActive").ToString()=="True" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkActive"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Last Update Details" ItemStyle-Width="20%" HeaderStyle-Width="20%">
                                    <ItemTemplate>
                                        <div>By : <%# Eval("UpdatedBy") %></div>
                                        <div>On : <%# String.Format("{0:dd/MMM/yyyy hh:mm tt}", Eval("UpdatedOn")) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                    <ItemTemplate>
                                        <div>
                                            <asp:LinkButton ID="LinkEditLogic" runat="server" Text="Edit" OnClick="LinkEditLogic_Click"
                                                data-CategoryID='<%#Eval("CategoryID") %>' data-SlotNo='<%#Eval("SlotNo") %>' data-SlotSize='<%#Eval("SlotSize") %>'
                                                data-NoofSamples='<%#Eval("NoofSamples") %>' data-GroupSize='<%#Eval("GroupSize") %>' data-FailedSlotNo='<%#Eval("FailedSlotNo") %>'
                                                data-PassedSlotNo='<%#Eval("PassedSlotNo") %>' data-IsActive='<%#Eval("IsActive") %>'
                                                CommandArgument='<%#Eval("ID") %>'></asp:LinkButton>
                                        </div>
                                        <%--<div>
                                            <asp:LinkButton ID="LinkToggleStatus" OnClientClick="return confirm('Are you sure to change the active status?');" runat="server" CommandArgument='<%#Eval("ID") %>' CommandName='<%#Eval("IsActive") %>'
                                                Text='<%# Eval("IsActive").ToString()=="True"?"Make Inactive":"Make Active" %>' OnClick="LinkToggleStatus_Click"></asp:LinkButton>                                
                                        </div>--%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Grd_Result" />
            <asp:AsyncPostBackTrigger ControlID="ddlCategory" />
            <asp:AsyncPostBackTrigger ControlID="btnSubmit" />
            <asp:AsyncPostBackTrigger ControlID="btnClose" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

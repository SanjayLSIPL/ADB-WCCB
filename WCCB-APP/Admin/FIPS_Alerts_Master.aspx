<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_Alerts_Master.aspx.cs" Inherits="Admin_FIPS_Alerts_Master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.11.4/themes/smoothness/jquery-ui.css" />
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.11.4/jquery-ui.min.js" type="text/javascript"></script>


    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <script src="../JS/ToggleActiveInactive.js"></script>
    <script src="../JS/FIPS_AdminCommonJS.js"></script>
    <script src="../JS/GoogleJqueryDate.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            SearchText();
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                SearchText();
            });
        });
        function SearchText() {
            $(".autosuggest").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "FIPS_Alerts_Master.aspx/GetAutoCompleteData",
                        data: "{'HSCode':'" + document.getElementById('<%= txtHSCode.ClientID %>').value + "'}",
                        dataType: "json",
                        success: function (data) {
                            // debugger;
                            response(data.d);
                        },
                        error: function (result) {
                            //alert("Error");
                        }
                    });
                }
            });
        }
    </script>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePnlSelect" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%" class="table table-bordered table-striped">
                <tr style="padding: 0px;">
                    <td colspan="6">
                        <div class="box-body text-center" style="height: 30px;">
                            <h4 class="text" style="font-weight: 900; width: 80%; float: left; padding-left: 12%;">Manage Alerts</h4>
                            <div style="float: right; margin-right: 7px; width: 12%; text-align: right;">
                                <asp:Button ID="LinkAddNewAlert" runat="server" CausesValidation="false" Text="Add New Alert" OnClick="LinkAddNewAlert_Click" CssClass="btn btn-info"></asp:Button>
                                <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblMode" runat="server" Text="Load" Visible="false"></asp:Label>
                                 <asp:Label ID="lblPresetMain" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblPresetAll" runat="server" Text="Load" Visible="false"></asp:Label>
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
                <tr>
                    <%--runat="server" id="tr_AddEditAlert"--%>
                    <td colspan="6">
                        <table style="width: 100%" class="table table-bordered table-striped">
                            <tr>
                                <td class="pageHeading" colspan="8"><strong>
                                    <asp:Label ID="lblHead" runat="server" Text="Load"></asp:Label></strong></td>
                            </tr>
                            <tr>
                                <td style="width: 15%;"><b>Alert</b></td>
                                <td style="width: 15%;">
                                    <asp:DropDownList ID="ddlAlert" runat="server" CssClass="form-control"></asp:DropDownList>
                                    <%--<asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator5" Display="None" InitialValue="0" ValidationGroup="VG" runat="server" ControlToValidate="ddlAlert" ErrorMessage="Select Alert"></asp:RequiredFieldValidator>--%>
                                </td>
                                <td style="width: 15%;"><b>HS CODE</b></td>
                                <td style="width: 15%;">
                                    <asp:TextBox ID="txtHSCode" MaxLength="8" CssClass="autosuggest form-control" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txtHSCode"></cc1:FilteredTextBoxExtender>

                                    <%--<asp:DropDownList ID="ddlHSCode" runat="server" Width="100%" CssClass="form-control"></asp:DropDownList>--%>
                                    <%--<asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator1" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtHSCode" ErrorMessage="Enter HS Code"></asp:RequiredFieldValidator>--%>
                                </td>
                                <td style="width: 10%;"><b>Country</b></td>
                                <td style="width: 20%;">
                                    <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td><b>Alert Duration From</b></td>
                                <td>
                                    <asp:TextBox ID="txtAlertFrom" ClientIDMode="Static" runat="server" MaxLength="11" CssClass="form-control GoogleJqueryDate"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator4" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtAlertFrom" ErrorMessage="Enter Alert Duration From"></asp:RequiredFieldValidator>--%>
                                </td>
                                <td><b>Alert Duration To</b></td>
                                <td>
                                    <asp:TextBox ID="txtAlertTo" ClientIDMode="Static" runat="server" MaxLength="11" CssClass="form-control GoogleJqueryDate"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator3" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtAlertTo" ErrorMessage="Enter Alert Duration To"></asp:RequiredFieldValidator>--%>
                                </td>
                                <td><b>Active Status</b></td>
                                <td>
                                    <asp:DropDownList ID="ddlStatus" CssClass="form-control" AutoPostBack="false" runat="server">
                                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="True" Value="True"></asp:ListItem>
                                        <asp:ListItem Text="False" Value="False"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6" style="text-align: center;">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                                    &nbsp;
                                    <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn btn-success" OnClick="btnClose_Click" />
                                    <asp:ValidationSummary ID="programmaticID" DisplayMode="BulletList" EnableClientScript="true" ShowSummary="false"
                                        ShowMessageBox="true" HeaderText="Following Details Missing:" runat="server" ValidationGroup="VG" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr runat="server" id="tr_Grd_Result">
                    <td style="text-align: center" colspan="6">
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
                                <asp:TemplateField HeaderText="Alert Duration" ItemStyle-Width="16%" HeaderStyle-Width="16%">
                                    <ItemTemplate>
                                        <div>From : <%# String.Format("{0:dd/MMM/yyyy}", Eval("AlertFrom")) %></div>
                                        <div>To : <%# String.Format("{0:dd/MMM/yyyy}", Eval("AlertTo")) %></div>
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
                                <asp:TemplateField HeaderText="Last Update Details" ItemStyle-Width="14%" HeaderStyle-Width="14%">
                                    <ItemTemplate>
                                        <div>By : <%# Eval("UpdatedBy") %></div>
                                        <div>On : <%# String.Format("{0:dd/MMM/yyyy}", Eval("UpdatedOn")) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                    <ItemTemplate>
                                        <div>
                                            <asp:LinkButton ID="LinkEditAlert" runat="server" CommandArgument='<%#Eval("RuleNo") %>' Text="Edit" OnClick="LinkEditAlert_Click"
                                                data-AlertType='<%# Eval("AlertType") %>' data-Country_Code='<%# Eval("Country_Code") %>'
                                                data-IsActive='<%# Eval("IsActive") %>' data-HSCode='<%# Eval("HSCode") %>'
                                                data-AlertFrom='<%# Eval("AlertFrom") %>' data-AlertTo='<%# Eval("AlertTo") %>'></asp:LinkButton>
                                        </div>
                                        <div>
                                            <asp:LinkButton ID="LinkToggleStatus" OnClientClick="return confirm('Are you sure to change the active status?');" runat="server" CommandArgument='<%#Eval("RuleNo") %>' CommandName='<%#Eval("IsActive") %>'
                                                Text='<%# Eval("IsActive").ToString()=="True"?"Make Inactive":"Make Active" %>' OnClick="LinkToggleStatus_Click"></asp:LinkButton>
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
            <asp:AsyncPostBackTrigger ControlID="Grd_Alerts" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

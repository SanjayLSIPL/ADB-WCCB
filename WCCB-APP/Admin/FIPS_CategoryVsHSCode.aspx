<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_CategoryVsHSCode.aspx.cs" Inherits="Admin_FIPS_CategoryVsHSCode" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script src="../JS/FIPS_AdminCommonJS.js"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.11.4/themes/smoothness/jquery-ui.css">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.11.4/jquery-ui.min.js"></script>
    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <script src="../JS/ToggleActiveInactive.js"></script>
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
                        url: "FIPS_CategoryVsHSCode.aspx/GetAutoCompleteData",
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
                            <h4 class="text" style="font-weight: 900; width: 100%; float: left; padding-left: 0%;">Manage Category Vs HSCode</h4>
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
                    <td class="pageHeading" colspan="6">
                        <div style="float: left;">
                            <asp:Label ID="lblHead" Font-Bold="true" runat="server" Text="HScode Details of Categories"></asp:Label>
                        </div>
                        <div style="float: right;">
                            <asp:Button ID="btnHSCODEHide" runat="server" Text="Back" CssClass="btn btn-success" OnClick="btnHSCODEHide_Click" />
                        </div>
                        <div style="margin-right: 10px; float: right;">
                            <asp:Button ID="LinkAddNewHSCode" runat="server" CausesValidation="false" Text="Add New HSCode" OnClick="LinkAddNewHSCode_Click" CssClass="btn btn-info"></asp:Button>
                            <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblMode" runat="server" Text="Load" Visible="false"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr runat="server" id="tr_Grd_HSCODEResult">
                    <td style="text-align: left" colspan="6">
                        <table style="width: 100%" class="table table-bordered table-striped">
                            <tr runat="server" id="tr_AddEditHSCode" visible="false">
                                <td colspan="6">
                                    <table style="width: 100%" class="table table-bordered table-striped">
                                        <tr>
                                            <td class="pageHeading" colspan="8"><strong>
                                                <asp:Label ID="lbladdEditHSCode" runat="server" Text="Add New HSCode"></asp:Label>
                                            </strong></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 12%;"><b>Category</b></td>
                                            <td style="width: 18%;">
                                                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator5" Display="None" InitialValue="0" ValidationGroup="VG" runat="server" ControlToValidate="ddlCategory" ErrorMessage="Select Category"></asp:RequiredFieldValidator>
                                            </td>
                                            <td style="width: 12%;"><b>HS CODE</b></td>
                                            <td style="width: 24%;">
                                                <asp:TextBox ID="txtHSCode" MaxLength="8" CssClass="autosuggest form-control" runat="server"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txtHSCode"></cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator1" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="txtHSCode" ErrorMessage="Enter HS Code"></asp:RequiredFieldValidator>
                                                <%--<asp:DropDownList ID="ddlHSCode" runat="server" Width="100%" CssClass="form-control"></asp:DropDownList>--%>
                                                <%--<asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator1" Display="None" ValidationGroup="VG" runat="server" ControlToValidate="ddlHSCode" ErrorMessage="Select HS Code" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td style="width: 15%;"><b>Active Status</b></td>
                                            <td style="width: 20%;">
                                                <asp:DropDownList ID="ddlStatus" CssClass="form-control" AutoPostBack="false" runat="server">
                                                    <asp:ListItem Text="True" Value="True" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Text="False" Value="False"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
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
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView Width="100%" ID="Grd_HSCODEResult" runat="server" AutoGenerateColumns="False" AllowPaging="false" PageSize="500"
                                        EmptyDataRowStyle-Font-Bold="true" EmptyDataText="No Parameter(s) found!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                                        <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                                        <RowStyle HorizontalAlign="Left" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex +1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Category" DataField="Category" />
                                            <asp:BoundField HeaderText="HSCode" DataField="HSCode" />
                                            <%--<asp:BoundField HeaderText="Active Status" DataField="IsActive" />--%>
                                            <asp:TemplateField HeaderText="Active Status">
                                                <ItemTemplate>
                                                    <div class="switch">
                                                        <input id="ChkActive" checked='<%# Convert.ToBoolean(Eval("IsActive").ToString()=="True" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                                        <label class="MyToggleLabel" for="ChkActive"></label>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Last Update Details">
                                                <ItemTemplate>
                                                    <div>By : <%# Eval("UpdatedBy") %></div>
                                                    <div>On : <%# String.Format("{0:dd/MMM/yyyy hh:mm tt}", Eval("UpdatedOn")) %></div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <div>
                                                        <asp:LinkButton ID="LinkEditHSCODE" runat="server" Visible="true" Text="Edit" OnClick="LinkEditHSCODE_Click" data-ID='<%#Eval("ID") %>'
                                                            data-CategoryID='<%#Eval("CategoryID") %>' data-HSCode='<%#Eval("HSCode") %>' data-IsActive='<%#Eval("IsActive") %>'></asp:LinkButton>
                                                    </div>
                                                    <div>
                                                        <asp:LinkButton ID="LinkToggleStatusHSCODE" OnClientClick="return confirm('Are you sure to change the active status?');" runat="server"
                                                            CommandArgument='<%#Eval("HSCode") %>' CommandName='<%#Eval("IsActive") %>' data-CategoryID='<%#Eval("CategoryID") %>'
                                                            Text='<%# Eval("IsActive").ToString()=="True"?"Make Inactive":"Make Active" %>' OnClick="LinkToggleStatusHSCODE_Click"></asp:LinkButton>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr runat="server" id="tr_Grd_Result">
                    <td style="text-align: center" colspan="6">
                        <asp:GridView Width="100%" ID="Grd_Result" runat="server" AutoGenerateColumns="False" AllowPaging="false" PageSize="500"
                            EmptyDataRowStyle-Font-Bold="true" EmptyDataText="No HSCode found!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                            <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                            <RowStyle HorizontalAlign="Left" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="5%" HeaderStyle-Width="5%">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Category" DataField="Category" />
                                <asp:BoundField HeaderText="No. of HS Codes" DataField="HSCODE_CNT" />
                                <%--<asp:BoundField HeaderText="Active Status" DataField="IsActive" />--%>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <div>
                                            <asp:LinkButton ID="LinkTotalHSCodes" runat="server" CommandArgument='<%#Eval("CategoryID") %>'
                                                CommandName='<%#Eval("Category") %>' Text="View All HSCode" OnClick="LinkTotalHSCodes_Click"></asp:LinkButton>
                                        </div>
                                        <%--  <div>
                                            <asp:LinkButton ID="LinkToggleStatus" OnClientClick="return confirm('Are you sure to change the active status?');" runat="server" CommandArgument='<%#Eval("CategoryID") %>' CommandName='<%#Eval("IsActive") %>'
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
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

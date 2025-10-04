<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PENDINGAPP_DASHBOARD.aspx.cs" Inherits="AO_PENDINGAPP_DASHBOARD" MasterPageFile="~/SiteInner.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
 <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.6/jquery.min.js" type="text/javascript"></script>
   <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js" type="text/javascript"></script>
   <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />
 <script language="jscript" src="../JS/Validations.js" type="text/javascript"></script>
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            $('[Id$=imgBtnClose]').click(function () {
                Showpopup();
                return false;
            });
            $('[Id$=BtnClr]').click(function () {
                $('[Id$=txtFilingDate_Frm]').val("");
                $('[Id$=txtFilingDate_To]').val("");
                $('[Id$=txtLastAction_Frm]').val("");
                $('[Id$=txtLastAction_To]').val("");

                return false;
            });
            $('[Id$=btnFilingDate]').click(function () {
                var isValid = true;

                //isValid = Page_ClientValidate('Date');

                if (($('[Id$=txtFilingDate_Frm]').val() == "" && $('[Id$=txtFilingDate_To]').val() == "") && ($('[Id$=txtLastAction_Frm]').val() == "" && $('[Id$=txtLastAction_To]').val() == "")) {
                    alert('Please enter valid date');
                    return false;
                }
                else {
                    if ($('[Id$=txtFilingDate_Frm]').val() != "" && $('[Id$=txtFilingDate_To]').val()) {
                        if ($.datepicker.parseDate('dd/mm/yy', $('[Id$=txtFilingDate_Frm]').val()) > $.datepicker.parseDate('dd/mm/yy', $('[Id$=txtFilingDate_To]').val())) {
                            alert('From Date can not be greater than TO Date.');
                            return false;
                        }
                    }
                    
                    if ($('[Id$=txtLastAction_Frm]').val() != "" && $('[Id$=txtLastAction_To]').val()) {
                        if ($.datepicker.parseDate('dd/mm/yy', $('[Id$=txtLastAction_Frm]').val()) > $.datepicker.parseDate('dd/mm/yy', $('[Id$=txtLastAction_To]').val())) {
                            alert('From Date can not be greater than TO Date.');
                            return false;
                        }
                    }
                    
                }

                return isValid;


            });
            $('[Id$=lnkPort]').click(function () {
                $body = $("body");
                $body.addClass("loading");

            });

            $("tr.AllGarden").each(function () {
                var TargetRow = $(this);
                debugger;
                if (TargetRow.children('td').length == 4) { //
                    var Rowspan = TargetRow.children('td').eq(1).attr("rowspan");
                    if (Rowspan != null) {

                        //debugger;
                        var datavalue = TargetRow.children('td').eq(1).find('span').text();
                        var TotalValue = FindTotalValue(datavalue);

                        var NewRow = "<tr style='background-color:#C0C0C0'><td colspan='3' style='text-align:right;'>Total Pending with " + datavalue + " </td> <td colspan='1' style='text-align:right;'>" + TotalValue + "</td></tr>";

                        rowindex = TargetRow.index();
                        TargetRow.parent().children('tr').eq(rowindex + parseInt(Rowspan) - 1).after(NewRow)
                    }
                    else {
                        debugger;
                        var datavalue = TargetRow.children('td').eq(1).find('span').text();
                        var TotalValue = FindTotalValue(datavalue);

                        var NewRow = "<tr style='background-color:#C0C0C0'><td colspan='3' style='text-align:right;'>Total Pending with " + datavalue + " </td> <td colspan='1' style='text-align:right;'>" + TotalValue + "</td></tr>";
                        TargetRow.after(NewRow);
                    }
                }
            });
            function FindTotalValue(datavalue) {
                var totalvalue = 0;
                $("a." + datavalue).each(function () {
                    //debugger;
                    totalvalue = parseInt(totalvalue) + parseInt($(this).text());
                });
                //debugger;
                return totalvalue;
            }
        });

        function Showpopup() {
            $find("mpe").hide();

        }
        function endProgress() {
            $body = $("body");
            $body.removeClass("loading");
        }
    </script>
    <style>
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            background: rgba( 255, 255, 255, .8 ) url('http://i.stack.imgur.com/FhHRx.gif') 50% 50% no-repeat;
        }

        /* When the body has the loading class, we turn
            the scrollbar off with overflow:hidden */
        body.loading {
            overflow: hidden;
        }

            /* Anytime the body has the loading class, our
                modal element will be visible */
            body.loading .modal {
                display: block;
            }
    </style>

    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>

    <div style="margin-left: 300pt; font-size: 12pt; font-weight: bold">Status of Pending Applications</div>
    <div style="margin-left: 25pt">
        <table cellpadding="1" cellspacing="2">
            <tr>
                <td style="vertical-align: top">
                    <fieldset runat="server" id="fld" style="height: 113px">
                        <legend>Select from Presets</legend>
                        <table>
                            <tr>
                                <td>Time since filing application (days):  
                <asp:DropDownList ID="ddlFiling" runat="server" OnSelectedIndexChanged="ddlFiling_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="-Select-" Value="0" />
                    <asp:ListItem Text="More than 1 week" Value="7"></asp:ListItem>
                    <asp:ListItem Text="More than 15 days" Value="15"></asp:ListItem>
                    <asp:ListItem Text="More than 1 month" Value="30" />
                    <asp:ListItem Text="More than 3 months" Value="90"></asp:ListItem>
                </asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td><%--<asp:RadioButton ID="rbtnLastAction" runat="server" ValidationGroup="radio"/>--%>Time since last action taken (days): 
                <asp:DropDownList ID="ddlLastAction" runat="server" OnSelectedIndexChanged="ddlLastAction_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="-Select-" Value="0" />
                    <asp:ListItem Text="More than 1 week" Value="7"></asp:ListItem>
                    <asp:ListItem Text="More than 15 days" Value="15"></asp:ListItem>
                    <asp:ListItem Text="More than 1 month" Value="30" />
                    <asp:ListItem Text="More than 3 months" Value="90"></asp:ListItem>
                </asp:DropDownList></td>
                            </tr>
                        </table>
                    </fieldset>
                </td>


                <td style="vertical-align: top">
                    <fieldset runat="server" id="Fieldset1" style="height: 113px">
                        <legend>Select from Calendar</legend>
                        <table>
                            <tr>
                                <td>Time since filing application&nbsp;&nbsp;&nbsp;&nbsp;From:
                                    <asp:TextBox runat="server" onkeypress="return false;" onkeyup="return false;" onkeydown="return false;" onpaste="return false;"
                                        Width="100px" ID="txtFilingDate_Frm"></asp:TextBox>
                                    &nbsp;&nbsp;
                              
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txtFilingDate_Frm" PopupPosition="Left">
                                </cc1:CalendarExtender>
                                </td>
                                <td>To:
                                    <asp:TextBox runat="server" Width="100px" ID="txtFilingDate_To" onkeypress="return false;" onkeyup="return false;" onkeydown="return false;" onpaste="return false;"></asp:TextBox>
                                    &nbsp;&nbsp;
                                  <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtFilingDate_To">
                                  </cc1:CalendarExtender>
                                </td>
                            </tr>
                            <tr>
                                <td>Time since last action taken&nbsp;&nbsp;&nbsp;&nbsp;From:
                                    <asp:TextBox runat="server"
                                        Width="100px" ID="txtLastAction_Frm" onkeypress="return false;" onkeyup="return false;" onkeydown="return false;" onpaste="return false;"></asp:TextBox>
                                    <cc1:CalendarExtender runat="server" ID="CalendarExtender2" Format="dd/MM/yyyy" TargetControlID="txtLastAction_Frm">
                                    </cc1:CalendarExtender>
                                </td>
                                <td>To:
                                    <asp:TextBox runat="server" ValidationGroup="Submit"
                                        Width="100px" ID="txtLastAction_To" onkeypress="return false;" onkeyup="return false;" onkeydown="return false;" onpaste="return false;"></asp:TextBox>
                                    &nbsp;&nbsp;
                                  <cc1:CalendarExtender runat="server" ID="CalendarExtender3" Format="dd/MM/yyyy" TargetControlID="txtLastAction_To">
                                  </cc1:CalendarExtender>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">



                                    <%--                                    <asp:CompareValidator ID="CompareValidator1" ValidationGroup="Date" ForeColor="Red"
        runat="server" ControlToValidate="txtFilingDate_Frm" ControlToCompare="txtFilingDate_To"
        Operator="LessThan" Type="Date" ErrorMessage="From date must be less than To date."></asp:CompareValidator>
                                     <asp:CompareValidator ID="CompareValidator2" ValidationGroup="Date" ForeColor="Red"
        runat="server" ControlToValidate="txtLastAction_Frm" ControlToCompare="txtLastAction_To"
        Operator="LessThan" Type="Date" ErrorMessage="From date must be less than To date."></asp:CompareValidator><br />--%>

                                     <br /> <br />
                                    <asp:Button ID="btnFilingDate" runat="server" OnClick="btnFilingDate_Click" Text="Search" Width="80px" />
                                    <asp:Button ID="BtnClr" runat="server" Text="Clear" Width="80px" />
                                   
                                </td>

                            </tr>
                        </table>
                    </fieldset>
                </td>


            </tr>
        </table>
    </div>

    <div style="margin-left: 25pt">
        <div style="text-align: center; width: 70%">
            <asp:Label ID="lblStatusMsg" runat="server" ForeColor="Red"></asp:Label>
        </div>
        <asp:GridView ID="GridView1" CssClass="mGrid2" runat="server" AutoGenerateColumns="False" ShowFooter="false"
            OnRowDataBound="GridView1_RowDataBound" Width="70%" CellPadding="4" EnableModelValidation="True" ForeColor="#333333" GridLines="None">
            <EditRowStyle BackColor="#2461BF" />
            <FooterStyle HorizontalAlign="Center" Font-Size="18pt" BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <%--<asp:BoundField DataField="Port_ID" HeaderText="PortID" Visible="false" />
		  <asp:BoundField DataField="Port" HeaderText="Port" />--%>
                <asp:TemplateField HeaderText="Port" ItemStyle-HorizontalAlign="left">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkPort" runat="server" Text='<%# Eval("Port") %>' OnClick="lnkPort_Click" />
                        <asp:Label ID="lblPortID" runat="server" Text='<%# Eval("Port_ID") %>' Visible="false" />
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Right" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>

                </asp:TemplateField>
                <%-- <asp:BoundField DataField="Pending_With" HeaderText="Pending With" />
		  <asp:BoundField DataField="Consignment_Status" HeaderText="Consignment Status" />--%>
                <asp:TemplateField HeaderText="FSSAI" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkFSSAI" runat="server" Text='<%# Eval("FSSAI") %>' OnClick="lnkFSSAI_Click" />
                    </ItemTemplate>

                    <ItemStyle HorizontalAlign="Center"></ItemStyle>

                </asp:TemplateField>
                <asp:TemplateField HeaderText="FBO" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkFBO" runat="server" Text='<%# Eval("FBO") %>' OnClick="lnkFBO_Click" />
                    </ItemTemplate>

                    <ItemStyle HorizontalAlign="Center"></ItemStyle>

                </asp:TemplateField>
                <asp:TemplateField HeaderText="LAB" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkLAB" runat="server" Text='<%# Eval("LAB") %>' OnClick="lnkLab_Click" />
                    </ItemTemplate>

                    <ItemStyle HorizontalAlign="Center"></ItemStyle>

                </asp:TemplateField>
                <asp:TemplateField HeaderText="Port Total" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lnkGtotal" runat="server" />
                    </ItemTemplate>

                    <ItemStyle HorizontalAlign="Center"></ItemStyle>

                </asp:TemplateField>

            </Columns>

            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#EFF3FB" />
            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />

        </asp:GridView>
    </div>
    <div style="margin-left: 25pt" id="divGV2" runat="server">
        <asp:GridView ID="GridView2" CssClass="mGrid2" runat="server" AutoGenerateColumns="False" ShowFooter="true"
                                    OnRowDataBound="GridView2_RowDataBound" OnDataBound="Grd_result_DataBound" Width="94%">
                                    <FooterStyle HorizontalAlign="Right" Font-Size="18pt" BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                    <RowStyle CssClass="AllGarden" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Port" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPort" runat="server" Text='<%# Eval("Port") %>' />
                                                <asp:Label ID="lblPortID" runat="server" Text='<%# Eval("Port_ID") %>' Visible="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pending With" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPendingWith" runat="server" Text='<%# Eval("Pending_With") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Consignment Status" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Consignment_Status") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkTotal" CssClass='<%# Eval("Pending_With") %>' runat="server" Text='<%# Eval("Total") %>' OnClick="lnkTotal_Click" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <div style="text-align: right;">
                                                    <asp:Label ID="lblSubTotal" runat="server" Font-Bold="true" />
                                                </div>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
    </div>
    <table width="100%">
        <tr>
            <td>
                <div class="modal">
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="400px" Width="850px" runat="server" Style="cursor: move; background-color: white; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 850px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" CausesValidation="false" />
                                </div>

                                <div style="text-align: center; font-size: medium; font-weight: bold;">
                                    Pending Application Status
                                </div>
                                <br />

                                <div style="text-align: center;">
                                    <asp:Label ID="LblPendingStatus" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                                
                            </asp:Panel>
                            <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl" BehaviorID="mpe"
                                PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
    </table>
    
    <div id="divPortBreakUp" runat="server" style="margin-left: 25pt">
    </div>
    <div id="div1" runat="server" style="margin-left: 25pt">
    </div>

   
</asp:Content>

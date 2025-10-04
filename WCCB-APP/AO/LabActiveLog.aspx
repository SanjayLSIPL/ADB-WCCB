<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="LabActiveLog.aspx.cs" Inherits="AO_LabActiveLog" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/themes/start/jquery-ui.css"
        rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        function ShowLabdetails() {
            $(function () {
                $('[Id$=dialog]').dialog({
                    title: "View Lab Status",
                    width: 500,
                    height: 300,
                    modal: true,
                    buttons: {
                        Close: function () {
                            debugger;
                            $(this).dialog('close');
                        }
                    }
                });
            });
        }

    </script>


    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <div style="width: 100%;">
                    <asp:Panel runat="server" ID="panel1">
                        <div style="font-weight: bold;">
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                        <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                    <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                        <div>
                            <table width="100%">
                                <%--<tr valign="top">--%>
                                <tr>
                                    <td align="left">
                                        <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                            style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                            <tr>

                                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">SELECT LAB
                                                </td>
                                                <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <asp:DropDownList ID="drpLab" runat="server" Width="170px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">STATUS
                                                </td>
                                                <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <asp:RadioButtonList ID="RdStatus" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="InActive" Value="1" Selected="True"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                    <asp:Button ID="btnSearch" runat="server" CausesValidation="false" Text="Search"
                                                        CssClass="button" Width="70px" OnClick="btnSearch_Click" />
                                                    <asp:Button ID="btnViewAll" runat="server" CausesValidation="false" Text="Show All"
                                                        CssClass="button" Width="70px" OnClick="btnViewAll_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                    <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                        ExpandedSize="120" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                        AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                        ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                        CollapsedImage="~/Images/Expndmage2.png">
                    </cc1:CollapsiblePanelExtender>
                </div>
                <%-- <asp:GridView ID="GvProdocuct" runat="server" CssClass="mGrid1"></asp:GridView>--%>

                <asp:GridView ID="GvStatusLog" runat="server" CssClass="mGrid1" AutoGenerateColumns="False" EmptyDataText="No record found!!" EnableModelValidation="True">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                <headerstyle horizontalalign="Center" width="4%" />
                                <itemstyle horizontalalign="Center" width="4%" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Lab Name">
                            <ItemTemplate>
                                <asp:HiddenField ID="hdnCFSLoc" runat="server" Value='<%#Bind("LabID") %>' />
                                <asp:Label ID="LblLabName" runat="server" Text='<%#Bind("LabName") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblActiveStatus" Text='<%#Bind("ActiveStatus")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Created On">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblCreateOn" Text='<%#Bind("CreateOn","{0:dd/MM/yyyy}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Log">
                            <ItemTemplate>
                                <asp:LinkButton Text="View log" runat="server" CssClass="button" ID="Btn_Log" OnClick="Btn_Log_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>



            </td>
        </tr>

    </table>


    <div id="dialog" style="display: none">
        <asp:Label ID="Lbl_LabName" runat="server"></asp:Label>

        <asp:GridView ID="Gv_LabDetails" runat="server" CssClass="mGrid1" AutoGenerateColumns="False" EmptyDataText="No record found !!">
            <Columns>
                <asp:TemplateField HeaderText="Sr No">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                        <headerstyle horizontalalign="Center" width="4%" />
                        <itemstyle horizontalalign="Center" width="4%" />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblActiveStatus" Text='<%#Bind("ActiveStatus")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Created On">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblCreateOn" Text='<%#Bind("CreateOn","{0:dd/MM/yyyy}")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="AssignedAppTO.aspx.cs" Inherits="AO_AssignedAppTO" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;"> Scrutiny Application(s) Assigned to TO</legend>
                  
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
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
                                   
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>

                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">Inspector Officer
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList Width="220px" runat="server" CssClass="textEntry1" ID="drp_Inspectors">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">From Date:
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="Txtfromdate" CssClass="textEntry" runat="server" Width="170px" Placeholder="dd/mm/yyyy"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="Calendar1" PopupButtonID="Txtfromdate" runat="server" TargetControlID="Txtfromdate"
                                                            Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red"
                                                            ControlToValidate="Txtfromdate" ValidationGroup="check" ErrorMessage="Date format in dd/mm/yyyy"
                                                            ValidationExpression="^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$" Font-Size="X-Small"></asp:RegularExpressionValidator>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">To Date:
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtTodate" CssClass="textEntry1" runat="server" Width="170px" Placeholder="dd/mm/yyyy"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalendarExtender1" PopupButtonID="TxtTodate" runat="server" TargetControlID="TxtTodate"
                                                            Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red"
                                                            ControlToValidate="TxtTodate" ValidationGroup="check" ErrorMessage="Date format in dd/mm/yyyy"
                                                            ValidationExpression="^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$" Font-Size="X-Small"></asp:RegularExpressionValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Status
                                                    </td>
                                                    <td colspan="3" style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">

                                                        <asp:DropDownList Width="210px" runat="server" ID="DllStatus" CssClass="textEntry" >

                                                            <asp:ListItem Text="Select Status" Value="0"></asp:ListItem>
                                                            <asp:ListItem Text="Open" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Close" Value="2"></asp:ListItem>
                                                        </asp:DropDownList>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" ValidationGroup="check" />
                                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                                            OnClick="btnViewAll_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                </table>
                            </div>
                        </asp:Panel>
                        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="160" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AllNew" Width="100%"
                        OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging"
                       >
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" 
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsignmentID") %>'></asp:Label><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Scrutinised By">
                                <ItemTemplate>
                               
                                   <asp:Label ID="lbl_ScrutinisedBy" runat="server" Text='<%# Bind("[Scrutinised By]") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                            
                            <asp:TemplateField HeaderText="Assignment Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Assigned TO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAssignedTO" runat="server" Text='<%# Bind("[Assigned TO]") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center"  />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="AO Remark">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAORemark" runat="server" Text='<%# Bind("AORemark") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                <ItemStyle HorizontalAlign="Center" Width="30%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Inspector Remark">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblINSRemark" runat="server" Text='<%# Bind("INSRemark") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                <ItemStyle HorizontalAlign="Center" Width="30%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Status") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Created On">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lblCreatedOn" runat="server" Text='<%# Bind("CreatedOn") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center"  />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                             <%--<asp:TemplateField HeaderText="Assigned TO">
                                <ItemTemplate>
                               
                                   <asp:Label ID="lbl_AssignedTO" runat="server" Text='<%# Bind("[Assigned TO]") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="Scrutiny Date">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Date")%>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                           
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                   
                   
                    


                     
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
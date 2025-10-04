<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListDescVIfx.aspx.cs" Inherits="AO_ListDescVIfx" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate < new Date().setHours(0, 0, 0, 0)) {
                alert("You can not assign Past  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date

                sender._textbox.set_Value(sender._selectedDate.format(sender._format))


            }
            var dt = new Date();
            dt.setDate(dt.getDate() + 7);

            if (sender._selectedDate > dt) {
                alert("You can not assign this  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }
        }



    </script>
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
        .QuickLinksFlyoutPopup
        {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }
        .list
        {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
        
        .ajax__calendar_container
        {
            position: absolute;
            z-index: 100003 !important;
        }
 
     .ajax__calendar_container {
            position: absolute!important;
            z-index: 100003 !important;
            background-color: white!important;
        }
   
    </style>

  
   
    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) For Which Discrepancies Were Fixed</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server"></asp:Label>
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
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                    border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtConsignmentID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtConsignmentID" WatermarkText="ICA20110600XXXXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Source Country
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Importer
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtImporter" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtImporter" WatermarkText="Company Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        Inspector Name
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtInspName" CssClass="textEntry1" runat="server" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtInspName" WatermarkText="Inspector Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" />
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
                            ExpandedSize="110" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time In This Bin."
                        AllowPaging="True" PageSize="14" runat="server" ID="GV_DescFixdetail" Width="100%"
                        AutoGenerateColumns="False" OnPageIndexChanging="GV_DescFixdetail_PageIndexChanging"
                        AllowSorting="True" OnSorting="GV_DescFixdetail_Sorting" OnDataBound="GV_DescFixdetail_DataBound">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                    <asp:HiddenField ID="hdnDiscRmkDtl" runat="server" Value='<%#Eval("RemDisc") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="ConsigmentID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsigmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                             

                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="Importer" DataField="ComapnyName" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="ComapnyName">
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:BoundField>--%>
                            <asp:BoundField HeaderText="Inspection Date" DataField="viDate" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="viDate">
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="InspOfficerName" HeaderText="Inspector Name" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="InspOfficerName">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="ConsigmentID">
                                <ItemTemplate>
                                    <asp:Label ID="lblProduct" runat="server" Text='<%# Bind("Product") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="RemDisc" HeaderText="Descrepancies Detail">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DiscFxDt" HeaderText="Descrepancies Fix Date" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="DiscFxDt">
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DiscFxRmk" HeaderText="Descrepancies Fix Remark">
                                <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                <ItemStyle HorizontalAlign="Center" Width="14%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnk_ViewApp" OnClick="lnk_ViewApp_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        CausesValidation="false"></asp:LinkButton><br />
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("ConsigmentID")%>' />
                                    <asp:HiddenField ID="hdnDiscFxDt" runat="server" Value='<%#Bind("DiscFxDt") %>' />
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ItemCode") %>' />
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
        <tr>
            <td>
                <asp:UpdatePanel ID="updtPnlModal" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="PanelModal" Height="500px" Width="750px" runat="server" Style="cursor: move;
                            background-color: #3B5998; border: solid 2px White; display: none; overflow: auto;
                            text-align: center;">
                            <div style="text-align: right; width: 750px;">
                                <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                    ImageUrl="~/Images/error.png" ToolTip="Click here to close" CausesValidation="false" />
                            </div>
                            <table align="center" width="700px" border="2px" cellpadding="0" cellspacing="0"
                                bgcolor="#3B5998">
                                <tr style="height: 25px;">
                                    <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998;
                                        color: White">
                                        &nbsp;&nbsp;&nbsp; Discrepancies Verification Appointment<br />
                                        <hr style="border-bottom: solid 2px white" />
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                            <tr>
                                                <td style="border-style: none; width: 50%; text-align: left; font-size: medium">
                                                    <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    <span style="color: White; font-weight: bold;">Inspector&nbsp;<font size="1" color="red">*</font></span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <asp:DropDownList ID="drpInspector" runat="server" Width="300px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Verification Date (DD/MM/YYYY)&nbsp;<font
                                                        size="1" color="red">*</font></span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <asp:TextBox ID="txtVerificationDt" Width="300px" runat="server"></asp:TextBox><br />
                                                    <cc1:CalendarExtender ID="calver" runat="server" TargetControlID="txtVerificationDt" Format="dd/MM/yyyy" CssClass="ajax__calendar_container" OnClientDateSelectionChanged="checkDate"></cc1:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="reqDate" runat="server" ControlToValidate="txtVerificationDt"
                                                        Display="Dynamic" ErrorMessage="Enter Verification Date" ValidationGroup="Common"
                                                        CssClass="Error">
                                                    </asp:RequiredFieldValidator>
                                                    <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                        TargetControlID="txtVerificationDt">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtVerificationDt"
                                                        ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](?:19|20)\d\d)$"
                                                        ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" CssClass="Error" ValidationGroup="Common"
                                                        Display="Dynamic">
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Verification Time&nbsp;<font size="1"
                                                        color="red">*</font></span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <%--<asp:TextBox ID="txtVerificationTime" Width="300px" runat="server"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="drpTime" runat="server" Width="300px">
                                                        <asp:ListItem Text="Select Time" Value="0" Selected="True"></asp:ListItem>
                                                        <asp:ListItem>10 AM TO 03 PM</asp:ListItem>
                                                        <asp:ListItem>11 AM TO 04 PM</asp:ListItem>
                                                        <asp:ListItem>12 PM TO 05 PM</asp:ListItem>
                                                        <asp:ListItem>01 PM TO 06 PM</asp:ListItem>
                                                        <asp:ListItem>02 PM TO 07 PM</asp:ListItem>
                                                        <%--<asp:ListItem>04 PM TO 05 PM</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="reqVerifyTime" runat="server" ControlToValidate="drpTime"
                                                        Display="Dynamic" ErrorMessage="Select Time" InitialValue="0" ValidationGroup="Common"
                                                        Width="100%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Discrepancies Details
                                                </td>
                                                <td style="width: 50%; border-style: none; text-align: left; padding-left: 23px;">
                                                    <asp:Label ID="lblDiscDtls" runat="server" ForeColor="White" align="left" Width="300px"
                                                        Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">CFS Location
                                                </td>
                                                <td style="width: 50%; border-style: none; text-align: left; padding-left: 23px;">
                                                    <asp:Label ID="lblCFSDisp" runat="server" ForeColor="White" align="left" Width="300px"
                                                        Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">AO Remark&nbsp;<font size="1" color="red">*</font></span>
                                                </td>
                                                <td style="width: 50%; border-style: none;">
                                                    <asp:TextBox ID="txtAoRemark" runat="server" TextMode="MultiLine" Width="300px"></asp:TextBox><br />
                                                    <asp:RequiredFieldValidator ID="reqAORemark" runat="server" ControlToValidate="txtAoRemark"
                                                        Display="Dynamic" ErrorMessage="Enter AO Remark" ValidationGroup="Common" Width="100%"
                                                        CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="border-style: none;">
                                                    <asp:Button ID="btnAssignInsp" runat="server" Text="Assign" Width="100px" CssClass="button"
                                                        OnClick="btnAssignInsp_Click" ValidationGroup="Common" />
                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button" Width="100px"
                                                        OnClick="btnCancel_Click" CausesValidation="false" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="border-style: none; text-align: center;">
                                                    <div align="center" runat="server" id="divDateMsg" visible="false" style="background-color: #66FF66;
                                                        width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                        color: #003300; border-style: none;">
                                                        Verification Date Required
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                            PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                            BackgroundCssClass="modalBackground" Drag="false">
                        </cc1:ModalPopupExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
</asp:Content>

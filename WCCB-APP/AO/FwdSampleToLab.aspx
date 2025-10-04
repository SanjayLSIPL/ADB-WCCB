<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FwdSampleToLab.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="AO_FwdSampleToLab"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>

    <script language="javascript" type="text/javascript">
        function ShowMyModalPopup(customerid) {
            var modal = document.getElementById("ctl00_ContentPlaceHolderMain_MPE1");
            modal.show();
        }

        function Hide() {
            var A = document.getElementById("ctl00$ContentPlaceHolderMain$MPE1");
            A.style.display = 'none';
        }

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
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
        .style1
        {
            height: 18px;
        }
    </style>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Samples To Be Forwarded To Laboratory</legend>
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
                                                        Applied By
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtAppliedBy" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtAppliedBy" WatermarkText="Company Name">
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
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Bill of Entry
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtBOE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="TxtBOE" WatermarkText="Bill of Entry">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                       
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        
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
                            ExpandedSize="120" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time In This Bin."
                        runat="server" ID="grd_ListAppsFWDLAB" Width="100%" AutoGenerateColumns="False"
                        OnPageIndexChanging="grd_ListAppsFWDLAB_PageIndexChanging" OnRowDataBound="grd_ListAppsFWDLAB_RowDataBound"
                        AllowSorting="True" OnSorting="grd_ListAppsFWDLAB_Sorting" OnDataBound="grd_ListAppsFWDLAB_DataBound">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <%--<asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>--%>
                            <%-- <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="chk_Select" ToolTip='<%#Bind("CID")%>' />
                                            <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("CID")%>' />
                                            <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                            <asp:HiddenField ID="hdnITEM" runat="server" Value='<%#Bind("ITEM")%>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="CIDD">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("CIDD") %>'></asp:Label>
                                    <%--<asp:HiddenField ID="hdnCFS" runat="server" Value='<%#Bind("CFS") %>' />--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                <ItemStyle HorizontalAlign="Center" Width="11%" />
                            </asp:TemplateField>
                            <%--  <asp:BoundField HeaderText="Samples" DataField="SAM">
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:BoundField>--%>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CHA">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Samples Details">
                                <ItemTemplate>
                                    <asp:GridView AutoGenerateColumns="false" CssClass="mGrid2" runat="server" ID="grd_SamplesDet" OnRowDataBound="grd_SamplesDet_RowDataBound">
                                        <Columns>
                                            <%--<asp:BoundField HeaderText="CFS Location" DataField="CFS" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CFS">
                                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                                            </asp:BoundField>--%>
                                            <asp:BoundField DataField="INS" HeaderText="Officer Assigned" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="INS">
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Sample ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_SampleID" Text='<%# Bind("SAM") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Product">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_Item" Text='<%# Bind("PRD") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblBOE" Text='<%# Bind("BillofEntry") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                            </asp:TemplateField>
                                                       <%--Added by mansi on 24.07.2018--%>
                                                            <asp:TemplateField HeaderText="Visual Inspection Report">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hdnDoc" runat="server" Value='<%#Bind("Doc")%>' />
                                                                    <asp:HyperLink ID="lnkDoc" runat="server" Text="View Inspection Report" Font-Size="X-Small"
                                                                        Font-Names="tahoma" ForeColor="#3B5998" Target="_blank" Font-Bold="True" ></asp:HyperLink>
                                                                </ItemTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                            </asp:TemplateField>
                                       </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnk_ViewApp" OnClick="lnk_ViewApp_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("CID")%>' />
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
    <%--<table id="Row_Process1" runat="server" width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Laboratory Selection</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Mode Of Dispatch &nbsp;<span style="color: Red">*</span>
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: top; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 40%;">
                                <asp:DropDownList runat="server" ID="drp_DispatchMode1">
                                    <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="By Hand" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="By Post" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="By Courrier" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="By FSSAI Vehicle" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Date Of Dispatch&nbsp;<span style="color: Red">*</span>
                            </td>
                            <td style="width: 30%; border-style: solid solid solid none; vertical-align: top;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" onkeypress="return false;" Width="140px" ID="txt_DispatchDT1"></asp:TextBox>&nbsp;
                                <cc1:CalendarExtender runat="server" OnClientDateSelectionChanged="checkDategreater"
                                    ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txt_DispatchDT1"
                                    PopupButtonID="Image8">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="RequiredFieldValidator1"
                                    ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Date Required &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="txt_DispatchDT1"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 15%;">
                                &nbsp; &nbsp; Remarks
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 30%;">
                                <asp:TextBox runat="server" ID="txt_Remarks1" Width="99%" CssClass="textEntry1" TextMode="MultiLine"
                                    Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks1" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV1" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success1" Font-Names="tahoma" Font-Bold="True"
                                            Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit1" ValidationGroup="gp1" Width="140px" CssClass="button"
                                    Text="FORWARD SAMPLES" OnClick="btn_Submit_Click" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btnCancel1" Width="60px" CssClass="button" Text="CANCEL"
                                    OnClick="btnCancel_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
    <asp:Panel ID="PanelModal" Height="300px" Width="800px" runat="server" Style="cursor: move;
        background-color: #3B5998; display: none; padding-left: 2px; overflow: auto;">
        <table width="100%" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
            <tr>
                <td style="width: 100%;">
                    <div style="text-align: right; width: 800px;">
                        <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                        <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                            ToolTip="Click here to close" OnClick="imgBtnClose_Click" />
                    </div>
                </td>
            </tr>
            <tr id="tr_GV_Lab" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0; color: White;">List of Consignments For Which Lab Is Assigned</legend>
                        <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Always">
                            <ContentTemplate>
                                <asp:GridView ID="GV_Lab" CssClass="mGrid1" EmptyDataText="No Lab assigned for this consignment."
                                    AllowPaging="True" PageSize="10" runat="server" Width="100%" AutoGenerateColumns="False"
                                    OnPageIndexChanging="GV_Lab_PageIndexChanging">
                                    <EmptyDataRowStyle HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Lab ID" DataField="LabID">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Lab Name" DataField="LabName">
                                            <HeaderStyle HorizontalAlign="Center" Width="52%" />
                                            <ItemStyle HorizontalAlign="Center" Width="52%" />
                                        </asp:BoundField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    <EditRowStyle HorizontalAlign="Center" />
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td>
                    <center>
                        <asp:Label ID="lblMsgLab" runat="server" ForeColor="Red"></asp:Label>
                    </center>
                </td>
            </tr>
            <tr id="tr_GV_NLab" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset4" style="padding-top: 0px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0; color: White;">List of Consignments For Which System Is Not
                            Able To Find A Suitable Lab</legend>
                        <asp:UpdatePanel runat="server" ID="UpdatePanel2" UpdateMode="Always">
                            <ContentTemplate>
                                <asp:GridView ID="GV_NLab" CssClass="mGrid1" AllowPaging="false" runat="server" Width="100%"
                                    AutoGenerateColumns="False" OnPageIndexChanging="GV_Lab_PageIndexChanging">
                                    <EmptyDataRowStyle HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMessage" runat="server" Text="Sorry !!! System is not able to assign a suitable laboratory for the product(s) in this consignment at this time."></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="81%" />
                                            <ItemStyle HorizontalAlign="Center" Width="81%" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    <EditRowStyle HorizontalAlign="Center" />
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td>
                    <center>
                        <asp:Label ID="lblMsgNLab" runat="server" ForeColor="Red"></asp:Label>
                    </center>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="PanelModal" PopupControlID="PanelModal"
        DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize" BackgroundCssClass="modalBackground"
        Drag="false">
    </cc1:ModalPopupExtender>--%>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListAssignInsp.aspx.cs" Inherits="AO_ListAssignInsp" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

   <%-- <script src="../JS/jquery-1.6.min.js" type="text/javascript"></script>--%>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>
     
    <%--<script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>

     <script type="text/javascript">
         function checkDate(sender, args) {
             if (sender._selectedDate < new Date().setHours(0, 0, 0, 0)) {
                 alert("You can not assign Past  Date!");
                 sender._selectedDate = new Date();
                 // set the date back to the current date
                 sender._textbox.set_Value(sender._selectedDate.format(sender._format))

             }
             var dt = new Date();
             dt.setDate(dt.getDate() + 7);

             if (sender._selectedDate > dt) {
                 alert("You can not assign this  Date!");
                 sender._selectedDate = new Date();
                 // set the date back to the current date
                 sender._textbox.set_Value(sender._selectedDate.format(sender._format))

             }
         }
    </script>
    <script type="text/javascript">

        function GetAlert() {
            alert('saroj');
        }

        jQuery(document).ready(function() {
            // binds form submission and fields to the validation engine
            jQuery("#aspnetForm").validationEngine();
        });

        function Velidate() {

            if (document.getElementById("ctl00_ContentMainINSIDE_txtSrchAppID").value == "" && document.getElementById("ctl00_ContentMainINSIDE_drpSrchSourceCountry").selectedIndex == "0" && document.getElementById("ctl00_ContentMainINSIDE_txtSrchFDate").value == "" && document.getElementById("ctl00_ContentMainINSIDE_txtSrchTDate").value == "") {
                alert("Please Select at least one Field.");
                return false;
            }
            else {
                return true;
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
    </style>

    <script src="../JS/languages/jquery.validationEngine-en.js" type="text/javascript"></script>

    <script src="../JS/Extension.min.js" type="text/javascript"></script>

    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of NOC Application(s) For Assignment Of Inspector</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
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
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        ConsignmentID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2012110000XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Exporting Country
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr visible="false">
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        BOE No.
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtBOES" WatermarkText="6788XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        IE CODE
                                                    </td>
                                                    <td style="font-size: small; text-align: left; border-style: none solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtIECODS" runat="server" MaxLength="10" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="txtIECODS" WatermarkText="0306001XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr visible="false">
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        BOE From Date
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBOEFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtBOEFrmDate"
                                                            PopupButtonID="txtBOEFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="txtBOEFrmDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        BOE To Date
                                                    </td>
                                                    <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBOEToDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtBOEToDate"
                                                            PopupButtonID="txtBOEToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                            runat="server" TargetControlID="txtBOEToDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Applied From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchFDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%-- <asp:Image ID="img_CalFrom" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter From Date." />--%>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtSrchFDate"
                                                            PopupButtonID="txtSrchFDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtSrchFDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Applied To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchTDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtSrchTDate"
                                                            PopupButtonID="txtSrchTDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtSrchTDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" CausesValidation="false" Text="Search"
                                                            CssClass="button" Width="70px" OnClick="btnSearch_Click" />
                                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CausesValidation="false"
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
                    <%-- <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time In This Bin."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AssignInsp" Width="100%"
                        AutoGenerateColumns="False" OnPageIndexChanging="grd_AssignInsp_PageIndexChanging"
                        AllowSorting="True" OnSorting="grd_AssignInsp_Sorting">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chk_Select" />
                                    <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("CID")%>' />
                                    <asp:HiddenField ID="hdnCFSLoc" runat="server" Value='<%#Bind("CFS") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="CIDD">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("CIDD") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Samples" DataField="SAM">
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Applied By" DataField="USR" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="USR">
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                           
                            <asp:BoundField HeaderText="CFS Location" DataField="CFS" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CFS">
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" CausesValidation="false" ForeColor="#3B5998"
                                        Font-Bold="True"></asp:LinkButton><br />
                                    <asp:LinkButton runat="server" ID="lnk_deadApp" CausesValidation="false" OnClick="lnk_deadApp_Click"
                                        Text="Mark as Inactive." Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                        Font-Bold="True" OnClientClick="return confirm('Are you sure to mark this application as dead application?');"></asp:LinkButton><br />
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("CID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                    <%--  </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" id="Row_Process">
            <td>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Inspector Assignment</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                             <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Port Name
                                &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList Width="150px" runat="server" ID="ddlPortName" AutoPostBack="true" OnSelectedIndexChanged="ddlPortName_SelectedIndexChanged">
                                </asp:DropDownList>
                                <br />
                                &nbsp; &nbsp;<asp:RequiredFieldValidator ID="RequiredFieldValidator1" InitialValue="-Select-"
                                    Display="Dynamic" ErrorMessage="Select Port" runat="server" ControlToValidate="ddlPortName"
                                    CssClass="Error">                                
                                </asp:RequiredFieldValidator>
                            </td>
                           <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;" colspan="2" >

                           </td>
                            
                            
                        </tr>
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Inspection Officer<%--<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select Inspection Officer's name from the list, This selection is mandatory." />--%>
                                &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList Width="150px" runat="server" ID="drp_Inspectors">
                                </asp:DropDownList>
                                <br />
                                &nbsp; &nbsp;<asp:RequiredFieldValidator ID="reqInspector" InitialValue="-Select-"
                                    Display="Dynamic" ErrorMessage="Select Inspector" runat="server" ControlToValidate="drp_Inspectors"
                                    CssClass="Error">                                
                                </asp:RequiredFieldValidator>
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Date &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select Inspection date from the calander, This selection is mandatory." />--%>
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 25%;">
                                &nbsp;&nbsp;
                                <asp:TextBox runat="server" CssClass="validate[disable_past_dates]" onkeypress="return false;" onpaste="return false;" onkeyup="return false;" onkeydown="return false;"
                                    Width="180px" ID="txt_AppntDT"></asp:TextBox><br />
                                &nbsp;&nbsp;
                                <asp:RequiredFieldValidator ID="reqAppntDt" CssClass="Error" ErrorMessage="Enter Appointment Date"
                                    runat="server" ControlToValidate="txt_AppntDT" Display="Dynamic">
                                </asp:RequiredFieldValidator>
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT" OnClientDateSelectionChanged="checkDate">
                                   
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Time From &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select inspection 'FROM' time, This selection is mandatory." />--%>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHFrom" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpMMfrom" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPfrom" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp; Appointment Time To &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select Inspection 'TO' time, This selection is mandatory." />--%>
                            </td>
                            <td style="width: 25%; border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #C0C0C0;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHto" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpMMto" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPto" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Remarks &nbsp;<font size="1" color="red">*</font>
                                <%--&nbsp;<font size="1" color="red">*</font>--%>
                                <%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Enter Remarks/Comments/Instruction you may want to give to Inspection Officer, This selection NOT is mandatory." />--%>
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" TextMode="MultiLine" Height="25px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RequiredFieldValidator ID="reqRemark" CssClass="Error" runat="server" ErrorMessage="Remark Required"
                                    ControlToValidate="txt_Remarks" Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit" Width="60px" CssClass="button" Text="ASSIGN"
                                    OnClick="btn_Submit_Click"  OnClientClick="return ShowSendingProgress('D');"  />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" Text="CANCEL"
                                    OnClick="btn_Cancel_Click" CausesValidation="false"  OnClientClick="return ShowSendingProgress('D');" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
              <%-- *********Added by jitendra as on 02/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
             Please wait ......... 
    </div>



    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

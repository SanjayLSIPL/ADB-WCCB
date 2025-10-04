<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ViApptStatus.aspx.cs" Inherits="AO_ViApptStatus" Title="" %>
<%@ Register Src="~/UserControl/AppntHistory.ascx" TagName="Cons" TagPrefix="CD" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>


    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>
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
    <script type="text/javascript">
        jQuery(document).ready(function() {
            // binds form submission and fields to the validation engine
            jQuery("#aspnetForm").validationEngine();
        });

        function Velidate() {
            debugger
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
       
        .ajax__calendar_container
        {
            position: absolute;
            z-index: 100003 !important;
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
          .ajax__calendar_container {
            position: absolute!important;
            z-index: 100003 !important;
            background-color: white!important;

        }
        .style1
        {
            height: 18px;
        }
       abbr
        {
            color: Red;
            cursor: pointer;
        }
       .ajax__calendar_container {
            position: absolute!important;
            z-index: 100003 !important;
            background-color: white!important;

        }
    </style>

    <script src="../JS/languages/jquery.validationEngine-en.js" type="text/javascript"></script>

    <script src="../JS/Extension.min.js" type="text/javascript"></script>

    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of New Appointment Request </legend>
                    <div style="width: 100%;">
                                <asp:Panel runat="server" ID="panel1">
                                    <div style="font-weight: bold;">
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                                    Click Here For Search Options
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
                                                                <asp:TextBox ID="txtAppliedBy" runat="server" CssClass="textEntry1"
                                                                    Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                                    runat="server" TargetControlID="txtAppliedBy" WatermarkText="Company Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                CFS Location
                                                            </td>
                                                            <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                <asp:TextBox ID="txtCFS" CssClass="textEntry1" runat="server" Font-Names="Tahoma"
                                                                    Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                                    runat="server" TargetControlID="txtCFS" WatermarkText="CFS Location">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                                border-width: 1px; border-color: #C0C0C0">
                                                                <asp:Button ID="btnSearch" CausesValidation="false" runat="server" Text="Search" CssClass="button" Width="70px"
                                                                    OnClick="btnSearch_Click" />
                                                                <asp:Button ID="btnViewAll" CausesValidation="false" runat="server" Text="Show All" CssClass="button" Width="70px"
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
                        OnRowDataBound="grd_AssignInsp_RowDataBound" AllowSorting="True" 
                        onsorting="grd_AssignInsp_Sorting">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                           <%-- <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                 <asp:CheckBox runat="server" ID="chk_Select" />
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="CID">
                                <ItemTemplate>
                                <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("CID")%>' />
                                    <asp:HiddenField ID="hdnCFSLoc" runat="server" Value='<%#Bind("CFS") %>' />
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("CIDD") %>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Samples" DataField="SAM">
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Applied By" DataField="USR" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="USR">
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
                            <asp:BoundField HeaderText="Payment Mode/Amount/Date" DataField="PMT">
                                <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                <ItemStyle HorizontalAlign="Center" Width="14%" />
                            </asp:BoundField>
                            
                             <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSNewAppnt" runat="server" Text='<%#Bind("CFS") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign ="Center" Width ="10%" />
                                <ItemStyle HorizontalAlign ="Center" Width ="10%" />
                            </asp:TemplateField>
                            
                          <%--  <asp:BoundField HeaderText="CFS Location" DataField="CFS" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="CFS">
                                <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                <ItemStyle HorizontalAlign="Center" Width="14%" />
                            </asp:BoundField>--%>
                            <%--<asp:BoundField HeaderText="Appointment Status" DataField="IsNewAppntReqstd">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>--%>
                            <asp:TemplateField HeaderText="Appointment Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppointmntSts" runat="server" Text='<%#Bind("IsNewAppntReqstd") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign ="Center" Width ="10%" />
                                <ItemStyle HorizontalAlign ="Center" Width ="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <%--  <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton><br />
                                    <asp:LinkButton runat="server" ID="lnk_deadApp" OnClick="lnk_deadApp_Click" Text="Mark as Inactive."
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        OnClientClick="return confirm('Are you sure to mark this application as dead application?');"></asp:LinkButton>--%>
                                    <asp:LinkButton runat="server" ID="lnkApprove" OnClick="lnkApprove_Click" Text="Approve Appointment Request"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        CausesValidation="false"></asp:LinkButton><br />
                                    <asp:LinkButton runat="server" ID="lnkNewAppDt" OnClick="lnkNewAppDt_Click" Text="Give New Appointment"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        CausesValidation="false"></asp:LinkButton><br />
                                    <asp:LinkButton runat="server" ID="linkViewAppntment" OnClick="linkViewAppntment_Click"
                                        CausesValidation="false" Text="View Appointment Details" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("CID")%>' />
                                    <asp:HiddenField ID="hdnAcknowledge" runat="server" Value='<%#Bind("IsAcknowledged") %>' />
                                    <asp:HiddenField ID="hdnRequest" runat="server" Value='<%#Bind("IsNewAppntReqstd") %>' />
                                    <asp:HiddenField ID="hdnNewAppDt" runat="server" Value='<%#Bind("NewAppDT") %>' />
                                    <asp:HiddenField ID="hdnAppntDt" runat="server" Value='<%#Bind("AppointMentDate") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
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
      <%--  <tr runat="server" id="Row_Process">
            <td>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Inspector Assignment</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Inspection Officer <span >
                                <abbr title="Select Inspection Officer's name from the list, This selection is mandatory.">*</abbr>
                                </span>
                              
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList runat="server" ID="drp_Inspectors">
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Date <span>
                                <abbr title="Select Inspection date from the calander, This selection is mandatory.">*</abbr>
                                </span>
                              
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 25%;">
                                &nbsp;&nbsp;
                                <asp:TextBox runat="server" CssClass="validate[disable_past_dates]" onkeypress="return false;"
                                    Width="180px" ID="txt_AppntDT"></asp:TextBox><asp:Image runat="server" ID="img_Cal"
                                        ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT"
                                    PopupButtonID="img_Cal">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Time From <span >
                                <abbr title="Select inspection 'FROM' time, This selection is mandatory.">*</abbr>
                                </span>
                               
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
                                &nbsp; &nbsp; Appointment Time To <span >
                                <abbr title="Select Inspection 'TO' time, This selection is mandatory.">*</abbr></span>
                          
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
                                &nbsp; &nbsp; Remarks <span >
                                    <abbr title="Enter Remarks/Comments/Instruction you may want to give to Inspection Officer, This selection NOT is mandatory.">
                                        *</abbr>
                                </span>
                               
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" TextMode="MultiLine" Height="25px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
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
                                    OnClick="btn_Submit_Click" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" Text="CANCEL"
                                    OnClick="btn_Cancel_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>--%>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="500px" Width="990px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                                text-align: center;" ScrollBars="Both">
                                <div style="text-align: right; width: 990px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="990px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium;
                                            font-weight: bold; background-color: #3B5998; color: White">
                                            &nbsp;&nbsp;&nbsp; Request for Appointment for Visual Inspection<hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0" class="imagetable"
                                                id="tabAppointment" runat="server">
                                                <tr>
                                                    <%--  <td colspan="4" style="border-style: solid none none none; border-width: 1px; width: 100%;
                                                        border-color: #838B8B">
                                                        <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    </td>--%>
                                                    <td style="border-style: none;">
                                                        <asp:GridView ID="gridNewAppointment" runat="server" Width="100%" CssClass="mGrid1"
                                                            AutoGenerateColumns="false" EmptyDataText="No Acknowledge Appointments found"
                                                            EmptyDataRowStyle-HorizontalAlign="Center">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Consignment ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                     <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exporting Country">
                                                                    <ItemTemplate>
                                                                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                 <asp:TemplateField HeaderText="CFS Location">
                                                                    <ItemTemplate>
                                                                      <asp:Label ID="lblCFS" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Importer" DataField="ComapnyName"  ItemStyle-Width="20%" />
                                                                <asp:TemplateField HeaderText="New Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="New Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                                                <%--<asp:BoundField HeaderText="Appointment Status" DataField="STATUS" />--%>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none;">
                                                        <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                                                            padding-left: 2px; padding-right: 2px;">
                                                            <legend style="margin: 0;"><span style="color: White;">Inspector Assignment</span>
                                                            
                                                            </legend>
                                                            <table cellpadding="0" cellspacing="0" width="100%">
                                                                <tr>
                                                                    <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px; text-align: left;">
                                                                        <span style="color: White;">Inspection Officer</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        height: 25px; width: 25%; padding-right:40px;">
                                                                        &nbsp; &nbsp;<asp:DropDownList runat="server" ID="drpInspector">
                                                                        </asp:DropDownList><br />
                                                                        <asp:RequiredFieldValidator ValidationGroup="common" InitialValue="-Select-" ID="reqInspector" runat="server" 
                                                                        ErrorMessage="Select Inspection Officer" ControlToValidate="drpInspector" CssClass="Error" Display="Dynamic">
                                                                        </asp:RequiredFieldValidator>
                                                                    </td>
                                                                    <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Date (DD/MM/YYYY)</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                                                        border-color: #C0C0C0; height: 25px; width: 25%;">
                                                                        &nbsp;&nbsp;
                                                                        <asp:TextBox runat="server" Width="180px" ID="txtReqestAppntDt" onpaste="return false;" onkeyup="return false;" onkeydown="return false;"></asp:TextBox><br />
                                                                         <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtReqestAppntDt"
                                                             Format="dd/MM/yyyy" CssClass="ajax__calendar_container" OnClientDateSelectionChanged="checkDate">
                                                        </cc1:CalendarExtender>
                                                                        <asp:RequiredFieldValidator ValidationGroup="common" ID="reqRqstAppntDt" runat="server" 
                                                                        ErrorMessage="Enter Appointment Date" ControlToValidate="txtReqestAppntDt" CssClass="Error" Display="Dynamic">
                                                                        </asp:RequiredFieldValidator>
                                                                        <asp:HiddenField ID="hdnAppointmntDt" runat="server" />
                                                                        <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                                            TargetControlID="txtReqestAppntDt">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtReqestAppntDt"
                                                                            Display="Dynamic"  ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](?:19|20)\d\d)$"
                                                                            ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" CssClass="Error" ValidationGroup="common">
                                                                        </asp:RegularExpressionValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Time From</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        height: 25px; width: 25%;">
                                                                        &nbsp;
                                                                        <asp:DropDownList Width="50px" ID="drpRqstHHFrom" runat="server">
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
                                                                        <asp:DropDownList Width="50px" ID="drpRqstMinFrom" runat="server">
                                                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstAMFrom" runat="server">
                                                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        text-align: left; height: 25px; width: 25%;">
                                                                        <span style="color: White;">Appointment Time To</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="width: 25%; border-style: none solid solid none; height: 25px; border-width: 1px;
                                                                        border-color: #C0C0C0;">
                                                                        &nbsp;
                                                                        <asp:DropDownList Width="50px" ID="drpRqstHHTo" runat="server">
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
                                                                        <asp:DropDownList Width="50px" ID="drpRqstMinTo" runat="server">
                                                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstAMTo" runat="server">
                                                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                                                        text-align: left; border-width: 1px; border-color: #C0C0C0;">
                                                                        <span style="color: White;">Remarks</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                                                        border-color: #C0C0C0;">
                                                                        <asp:TextBox runat="server" ID="txtRequestRemark" Width="99%" TextMode="MultiLine"
                                                                            Height="25px"></asp:TextBox>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" Enabled="True"
                                                                            TargetControlID="txtRequestRemark" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator ID="reqRemark" runat="server" ControlToValidate="txtRequestRemark"
                                                                            Display="Dynamic" CssClass="Error" ErrorMessage="Remark Required" ValidationGroup="common">
                                                                        </asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" style="border-style: none; border-width: 1px; border-color: #C0C0C0">
                                                                        <div align="center" style="width: 100%;">
                                                                            <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                                                                background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                                                font-weight: bold; color: #CC0066;">
                                                                                <asp:Label runat="server" ID="Label1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                        <div align="center" style="width: 100%;">
                                                                            <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #006600;
                                                                                background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                                                font-weight: bold; color: #003300;">
                                                                                <asp:Label runat="server" ID="Label2" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center" style="border-style: none; height: 25px; border-width: 1px;
                                                                        border-color: #C0C0C0">
                                                                        <asp:Button runat="server" ID="btnAssign" ValidationGroup="common" Width="100px" CssClass="button" Text="APPROVE"
                                                                            OnClick="btnAssign_Click" />
                                                                        &nbsp;&nbsp;
                                                                        <asp:Button runat="server" ID="Button2" Width="100px" CssClass="button" Text="CANCEL"
                                                                            OnClick="btn_Cancel_Click" CausesValidation="false" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divAppntMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; ">
                                                            Appointment Details updated Successfully
                                                        </div>
                                                      <%--  <div align="center" runat="server" id="divAssignMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            New Appointment Assigned Successfully
                                                        </div>
                                                        <div align="center" runat="server" id="divDtMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            New Appointment Date Required
                                                        </div>--%>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table id="tabAppointmentDetails" runat="server" visible="false" width="100%" cellpadding="0"
                                                cellspacing="0" border="0" class="imagetable">
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="gridAppointmentDtls" runat="server" Width="100%" CssClass="mGrid1"
                                                            AutoGenerateColumns="false" EmptyDataText="No Appointment Details found" EmptyDataRowStyle-HorizontalAlign="Center">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Consignment ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exporting Country">
                                                                    <ItemTemplate>
                                                                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Importer" DataField="ComapnyName" />
                                                                <asp:TemplateField HeaderText=" Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText=" Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField HeaderText="Inspector" DataField="Inspector" />
                                                                 <asp:BoundField HeaderText="Initiated By" DataField="InitiatedBy" />
                                                                <asp:BoundField HeaderText="AO Remark" DataField="AORmk" />                                                                
                                                                <asp:BoundField HeaderText="User Remark" DataField="URemak" />
                                                                <asp:BoundField HeaderText="STATUS" DataField="STT" />
                                                            </Columns>
                                                        </asp:GridView>
                                                      
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none;">
                                                        <asp:Button runat="server" ID="btnCancelDtls" Width="100px" CssClass="button" Text="CANCEL"
                                                            OnClick="btnCancelDtls_Click" />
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
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

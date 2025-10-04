<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LabTestDetails.aspx.cs" Inherits="Labs_LabTestDetails" Title="Updation of Sample Receipt Detail(s)" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />
    <script language="jscript" src="../JS/Validations.js" type="text/javascript"></script>
    <%-- <script language="jscript" src="../JS/Validations.js" type="text/javascript"></script>
    <script src="../JS/jquery-1.7.1.min.js"></script>--%>
    <style type="text/css">
        .QuickLinksFlyoutPopup {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }

        .list {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .style1 {
            height: 18px;
        }

        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <style>
        .ui-datepicker-calendar {
            display: none;
        }
    
* {
    -webkit-box-sizing: border-box;
    -moz-box-sizing: border-box;
    box-sizing: border-box;
}

    </style>
    <%--created by nandan rai date 21/10/2015--%>

    <%--end nandan rai--%>
     <script type="text/javascript">
         function SetBlurMethod() {
             $(document).ready(function () {

                 $('[id$=txtRegulationNo]').blur(function () {
                     var txt = $('[id$=txtRegulationNo]').val();
                     if (txt != "") {
                         if (txt.match(/\s/g)) {
                             alert('Space is not allowed !!');
                             $('[id$=txtRegulationNo]').val(txt.replace(/\s/g, ''));
                             return false;
                         }
                         //else if (txt.length < 12) {

                           //  alert('minimum character length should be 12.');
                           //  return false;
                         //}
                         else if (txt.length > 18) {

                             alert('maximum character length should be 18.');
                             return false;
                         }
                         else {
                             var re = /^[ A-Za-z0-9_,.&]*$/
                             if (re.test(txt)) {
                             }
                             else {

                                 alert('Please Enter Valid Regulation No.');
                                 return false;
                             }
                         }

                     }
                 });

                 var dateadd;
                 var month;
                 var Year;

                 $('[Id$=txtManufactureDate]').blur(function () {

                     var Manufdate = $('[Id$=txtManufactureDate]').val();
                     var currdate = new Date();
                     currdate = currdate.getDate() + '/' + (currdate.getMonth() + 1) + '/' + currdate.getFullYear();

                     if ($.datepicker.parseDate('dd/mm/yy', Manufdate) > $.datepicker.parseDate('dd/mm/yy', currdate)) {
                         alert('You can not select future date.');
                         $('[Id$=txtManufactureDate]').val(currdate);
                         return false;
                     }
                 });

                 //Added Nandan rai date 21/10/2015 
                 $('[Id$=btn_Submit]').click(function () {
                     debugger;
                     var month = $('[Id$=DdlMan_month]').val();
                     var manfdt = $('[Id$=txtManufactureDate]').val();

                     if (typeof month != 'undefined') {
                         if ($('[Id$=DdlMan_month]').val() != "" && $('[Id$=DdlMan_Year]').val() != "") {
                             monthdate = $('[id$=DdlMan_month]').val();
                             var currentYeardate = (new Date).getFullYear();
                             var currentMonthdate = (new Date).getMonth() + 1;
                             Yeardate = $('[Id$=DdlMan_Year]').val();
                             if (monthdate > currentMonthdate && Yeardate == currentYeardate) {
                                 alert('You can not select future month');
                                 $('[id$=DdlMan_month]').val(currentMonthdate);
                                 return false;
                             }
                         }

                         if (($('[Id$=txtBestBeforeDate]').val() != "") && ($('[Id$=DdlMan_month]').val() != "" && $('[Id$=DdlMan_Year]').val() != "")) {
                             var datemanfadd = '01' + '/' + monthdate + '/' + Yeardate;
                             var bestbdated = $('[Id$=txtBestBeforeDate]').val();
                             if ($.datepicker.parseDate('dd/mm/yy', bestbdated) < $.datepicker.parseDate('dd/mm/yy', datemanfadd)) {
                                 alert('Date of manufacturing/Packing should be less than Best before and Use by date');
                                 return false;
                             }
                         }
                     }
                     if (typeof manfdt != 'undefined') {
                         if ($('[Id$=txtBestBeforeDate]').val() != "") {
                             var bestbdate = $('[Id$=txtBestBeforeDate]').val();
                             var Manufdate = $('[Id$=txtManufactureDate]').val();
                             if ($.datepicker.parseDate('dd/mm/yy', bestbdate) < $.datepicker.parseDate('dd/mm/yy', Manufdate)) {
                                 alert('Date of manufacturing/Packing should be less than Best before and Use by date');
                                 return false;
                                 // $('[Id$=txtManufactureDate]').val('');
                             }
                         }
                     }

                     var txt = $('[id$=txtRegulationNo]').val();
                     if ($('[id$=DdlMan_month]').val() != "") {
                         if ($('[Id$=DdlMan_Year]').val() == "") {
                             alert('Please select Year');
                             $('[Id$=btn_Submit]').prop('clicked', false);
                             return false;
                         }
                     }
                     if ($('[id$=DdlMan_Year]').val() != "") {
                         if ($('[Id$=DdlMan_month]').val() == "") {
                             alert('Please select Month');
                             $('[Id$=btn_Submit]').prop('clicked', false);
                             return false;
                         }
                     }

                     if (txt != "") {
                         if (txt.match(/\s/g)) {
                             alert('Space is not allowed !!');
                             $('[id$=txtRegulationNo]').val(txt.replace(/\s/g, ''));
                             return false;
                         }
                         //else if (txt.length < 12) {
                           //  alert('minimum character length should be 12.');
                            // $('[Id$=btn_Submit]').prop('clicked', false);
                            // return false;
                         //}
                         else if (txt.length > 18) {
                             alert('maximum character length should be 18.');
                             $('[Id$=btn_Submit]').prop('clicked', false);
                             return false;
                         }
                         else {
                             var re = /^[ A-Za-z0-9_,.&]*$/
                             if (re.test(txt)) {
                             }
                             else {
                                 alert('Please Enter Valid Regulation No.');
                                 $('[Id$=btn_Submit]').prop('clicked', false);
                                 return false;
                             }
                         }
                     }
                 });

                 $('[Id$=txtMDetails]').keypress(function (event) {
                     debugger;
                     var key = event.which;
                     if (key >= 33 || key == 13 || key == 32) {
                         var maxLenth = $('[Id$=txtMDetails]').val();
                         if (maxLenth.length >= 500) {
                             $('[Id$=txtMDetails]').prop('keypress', false);
                             event.preventDefault();
                             return false;
                         }
                     }
                 });

                 $('[Id$=txtvolandweight]').keypress(function (event) {

                     return isNumber(event, this)

                 });
                 function isNumber(evt, element) {

                     var charCode = (evt.which) ? evt.which : event.keyCode

                     if (
                         //(charCode != 45 || $(element).val().indexOf('-') != -1) &&      // “-” CHECK MINUS, AND ONLY ONE.
                         (charCode != 46 || $(element).val().indexOf('.') != -1) &&      // “.” CHECK DOT, AND ONLY ONE.
                         (charCode < 48 || charCode > 57))
                         return false;

                     return true;
                 }

             });

         }

    </script>
    <asp:Label ID="lblval" runat="server" ForeColor="Red"></asp:Label>
    <asp:UpdatePanel ID="UpdtPnlAnalysis" runat="server">
        <ContentTemplate>
            <table align="center" id="tbl_Main" runat="server" width="100%" style="border: 0px solid #808080">
                <tr>
                    <td style="width: 100%;">
                        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
                        </asp:ScriptManager>
                        <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">Updation of Sample Receipt Detail(s)</legend>
                            <table width="100%" class="imagetable" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Sample ID
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label runat="server" ID="lbl_SampleID"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Mode Of Dispatch
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label runat="server" ID="lbl_ModeTransportation"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Remarks By AO/Inspection&nbsp;<span style="color: Red"></span><br />
                                        &nbsp;&nbsp;&nbsp;&nbsp;Officer
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblRemarksAO" runat="server"></asp:Label>
                                        <asp:HiddenField ID="hdnDSDate" runat="server" />
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Sample Description
                                        <%--Item Desc [HS Code]--%>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label runat="server" ID="lbl_Products"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Test(s) To Perform
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Repeater runat="server" ID="rep_TestToPerform">
                                            <ItemTemplate>
                                                <%#DataBinder.Eval(Container,"DataItem.TEST") %><br />
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Lab Code No.&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txt_LabCode" runat="server"></asp:TextBox><br />
                                        <%-- <asp:TextBox ID="txt_LabCode" runat="server" onkeyPress="return isSpacialKey(event)"></asp:TextBox><br />--%>
                                        <%-- <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="WatermarkExtender1"
                                    runat="server" TargetControlID="txt_LabCode" WatermarkText="Enter Lab Code No.">
                                </cc1:TextBoxWatermarkExtender>--%>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txt_LabCode" CssClass="Error" ErrorMessage="Lab Code Required"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Sample Condition&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="drpdwn_SampleCond" runat="server" Width="99%" AutoPostBack="True" OnSelectedIndexChanged="drpdwn_SampleCond_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Fit For Analysis" Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="NOT Fit For Analysis"></asp:ListItem>
                                        </asp:DropDownList>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="drpdwn_SampleCond" InitialValue="0"
                                            CssClass="Error" ErrorMessage=" Select sample conditions "></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        <span id="samplecon" runat="server" visible="false">&nbsp;&nbsp;&nbsp;&nbsp;Remarks on Sample Conditions</span>
                                        <span id="samplecon1" runat="server" visible="false">&nbsp;&nbsp;&nbsp;&nbsp;Remarks on Sample Conditions&nbsp;<span style="color: Red">*</span></span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtRemSC" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <%-- onkeypress="return isSomeSpacialKey(event);"--%>
                                        <%-- <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                    runat="server" TargetControlID="txtRemSC" WatermarkText="Enter Remarks on Sample Conditions">
                                </cc1:TextBoxWatermarkExtender>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Packing Conditions&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="drpdwn_PackCondition" runat="server" Width="99%">
                                            <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Satisfactory" Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Not Satisfactory"></asp:ListItem>
                                        </asp:DropDownList>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="drpdwn_PackCondition" InitialValue="0"
                                            CssClass="Error" ErrorMessage=" Select packing conditions "></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Remarks on Packing Conditions
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtRemPC" runat="server" TextMode="MultiLine" Width="99%" MaxLength="300"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <%--<cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                    runat="server" TargetControlID="txtRemPC" WatermarkText="Enter Remarks on Packing Conditions">
                                </cc1:TextBoxWatermarkExtender>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Type of Packing &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="drpdwn_TypeOfPacking" AutoPostBack="true" runat="server" Width="99%" OnSelectedIndexChanged="drpdwn_TypeOfPacking_SelectedIndexChanged">
                                        </asp:DropDownList><br />
                                        <asp:TextBox ID="txtOtherPackType" runat="server" Visible="false" Width="99%"></asp:TextBox>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="drpdwn_TypeOfPacking" InitialValue="0"
                                            CssClass="Error" ErrorMessage=" Select type of packing "></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 50%;" colspan="2">
                                        <table cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Documents attached
                                                    <br />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;with this Sample
                                                </td>
                                                <td style="width: 25%;" align="left">
                                                    <asp:GridView runat="server" ID="GV_Docs" ShowFooter="false" ShowHeader="false" AutoGenerateColumns="false"
                                                        BorderStyle="None" OnRowDataBound="GV_Docs_RowDataBound" GridLines="None" EmptyDataText="No Documents has beeen forwarded with this sample..!!!">
                                                        <EmptyDataRowStyle HorizontalAlign="Left" />
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                                                HeaderStyle-BorderStyle="None">
                                                                <ItemTemplate>
                                                                    <asp:HyperLink ID="hyp_Docs" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                        ForeColor="#3B5998" Target="_blank" Font-Bold="True" Text='<%# Bind("Doc_Name") %>'></asp:HyperLink>
                                                                    <asp:HiddenField ID="Hdn_Docs" runat="server" Value='<%# Bind("DOC_ID")%>' />
                                                                </ItemTemplate>
                                                                <ControlStyle BorderStyle="None"></ControlStyle>
                                                                <FooterStyle BorderStyle="None"></FooterStyle>
                                                                <HeaderStyle BorderStyle="None"></HeaderStyle>
                                                                <ItemStyle BorderStyle="None"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <FooterStyle BorderStyle="None" />
                                                        <HeaderStyle BorderStyle="None" />
                                                        <AlternatingRowStyle BorderStyle="None" />
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp; End Usage Remarks
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblEndUsesRmrks" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Sample Receipt Date &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txt_SamplereceiptDt" runat="server" Width="99%" onkeypress="return false;"
                                            onPaste="return false;" onkeydown="return false;"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                            runat="server" TargetControlID="txt_SamplereceiptDt" WatermarkText="Enter Sample Receipt Date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_SamplereceiptDt"
                                            PopupButtonID="img1" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="rqfvd" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txt_SamplereceiptDt" CssClass="Error" ErrorMessage=" Date Required "></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Sample Receipt Time&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="drpHHFrom" runat="server">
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
                                        <asp:DropDownList ID="drpMMfrom" runat="server">
                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="drpAPfrom" runat="server">
                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr id="ExpAnalysisDate" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Expected Analysis Start Date &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtExpAnaStrDate" runat="server" Width="99%" onkeypress="return false;"
                                            onPaste="return false" OnTextChanged="txtExpAnaStrDate_TextChanged" AutoPostBack="true" onkeydown="return false"></asp:TextBox>
                                        <asp:Label ID="lblExpStDtMsg" runat="server" Visible="false" Text="Expected Analysis Start date should be Equal or greater than Sample Receipt Date"
                                            CssClass="Error"></asp:Label>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                            runat="server" TargetControlID="txtExpAnaStrDate" WatermarkText="Enter Expected Analysis Start Date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtExpAnaStrDate"
                                            PopupButtonID="img2" Format="dd/MM/yyyy">
                                            <%--OnClientDateSelectionChanged="checkDateless"--%>
                                        </cc1:CalendarExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txtExpAnaStrDate" CssClass="Error" ErrorMessage="      Date Required "></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Expected Analysis End Date &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtExpAnaEndDate" Width="99%" onkeypress="return false;" onPaste="return false"
                                            runat="server" OnTextChanged="txtExpAnaEndDate_TextChanged" AutoPostBack="true" onkeydown="return false;"></asp:TextBox>
                                        <asp:Label ID="lblExpAnaEndMsg" runat="server" Visible="false" Text=" Expected Analysis End date should be Equal or greater than Expeted Analysis Start Date"
                                            CssClass="Error"></asp:Label>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                            runat="server" TargetControlID="txtExpAnaEndDate" WatermarkText="Enter Expected Analysis End Date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtExpAnaEndDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <%--OnClientDateSelectionChanged="checkDateless"--%>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txtExpAnaEndDate" CssClass="Error" ErrorMessage=" Date Required "></asp:RequiredFieldValidator>
                                    </td>

                                </tr>

                                <%--added by Vaseem on 4-11-2013 Start--%>

                                <%-- <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Remarks on Veg/Non-veg
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtVegNonvag" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Remarks on Ingredients
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtRemarksIngredients" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                    </td>
                                </tr>--%>
                                <%--<tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Remarks on Nutritional Information
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtNutritionalInformation" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Remarks on Food Additives
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtFoodAdditives" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                    </td>
                                </tr>--%>
                                <tr id="LabelSuff" runat="server" visible="false">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Lot/Code/Batch No.
                                    </td>
                                    <td style="width: 25%;" align="left"></td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Labelling-Details sufficient</td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="ddllabbllingsufficient1" runat="server" Width="99%">
                                            <asp:ListItem Selected="True" Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                </tr>
                                <tr id="trRefNO" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        <%-- &nbsp;&nbsp;&nbsp;&nbsp;Ref No.--%>
                                         &nbsp;&nbsp;&nbsp;&nbsp;Physical Appearance<span style="color: Red"> *</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtPhysicalApp" runat="server"></asp:TextBox><br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                            runat="server" TargetControlID="txtPhysicalApp" WatermarkText="Enter Physical Appearance">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator7" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtPhysicalApp" CssClass="Error" ErrorMessage="Enter Physical Appearance"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtRefNo" runat="server" Visible="false"></asp:TextBox><br />

                                    </td>

                                    <td align="left" style="width: 25%; font-weight: bold" runat="server" id="td_prdoc" visible="false">&nbsp;&nbsp;&nbsp;&nbsp;Certificate of Analysis
                                    </td>
                                    <td align="left" runat="server" id="td_prdocview" visible="false">
                                        <asp:HyperLink ID="lnkprddocview" runat="server" Text="View Document" Visible="true" Target="_blank"></asp:HyperLink>
                                    </td>

                                </tr>
                                <tr id="trRegNo" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Regulation Number<span style="color: Red"> *</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtRegulationNo" runat="server"></asp:TextBox><br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                            runat="server" TargetControlID="txtRegulationNo" WatermarkText="Enter Regulation Number.">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator8" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtRegulationNo" CssClass="Error" ErrorMessage="Enter Regulation Number."></asp:RequiredFieldValidator>

                                    </td>

                                    <td align="left" style="width: 25%; font-weight: bold" runat="server" id="td3" visible="true">&nbsp;&nbsp;&nbsp;&nbsp;Labeling Requirements  
                                    </td>
                                    <td align="left" runat="server" id="td4" visible="true">
                                        <asp:RadioButtonList ID="ddllabbllingsufficient" runat="server" OnSelectedIndexChanged="ddllabbllingsufficient_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="True">
                                            <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>

                                </tr>
                                <tr id="trIngrediente" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;List of Ingredient&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtRemarksIngredients" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkIngrad"
                                            runat="server" TargetControlID="txtRemarksIngredients" WatermarkText="Enter List of Ingredient">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqRemarksIngredients" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtRemarksIngredients" CssClass="Error" ErrorMessage="Enter List of Ingredient"></asp:RequiredFieldValidator>

                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Nutritional Information&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtNutritionalInformation" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkInfo"
                                            runat="server" TargetControlID="txtNutritionalInformation" WatermarkText="Enter Nutritional Information">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqNutriInfo" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtNutritionalInformation" CssClass="Error" ErrorMessage="Enter Nutritional Information"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>

                                <tr id="trFood" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Declaration Regarding Veg or&nbsp;<span style="color: Red">*</span><br />
                                        &nbsp;&nbsp;&nbsp;&nbsp;Non-veg
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtVegNonvag" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtVeg"
                                            runat="server" TargetControlID="txtVegNonvag" WatermarkText="Enter Declaration Regarding Veg or Non-veg">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqVeg" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtVegNonvag" CssClass="Error" ErrorMessage="Enter Declaration Regarding Veg or Non-veg"></asp:RequiredFieldValidator>

                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Declaration regarding food&nbsp;<span style="color: Red">*</span><br />
                                        &nbsp;&nbsp;&nbsp;&nbsp; additives
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtFoodAdditives" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"
                                            onkeypress="return isSomeSpacialKey(event);"></asp:TextBox>
                                        <br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtfood"
                                            runat="server" TargetControlID="txtFoodAdditives" WatermarkText="Enter Declaration regarding food additives">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqFood" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtFoodAdditives" CssClass="Error" ErrorMessage="Enter Declaration regarding food additives"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>

                                <tr id="trBestBefore" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Best before and Use by date&nbsp;
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtBestBeforeDate" Width="99%" onkeypress="return false;" onPaste="return false"
                                            runat="server" onkeydown="return false;"></asp:TextBox>

                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtBestBeforedate"
                                            runat="server" TargetControlID="txtBestBeforeDate" WatermarkText="Enter best before date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_bestbeforedate" runat="server" TargetControlID="txtBestBeforeDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                      <%--  <asp:RequiredFieldValidator runat="server" ID="rfqBeforeDate" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtBestBeforeDate" CssClass="Error" ErrorMessage="Enter best before date"></asp:RequiredFieldValidator>--%>

                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Lot/Code/Batch No.&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtlotbatchno" runat="server"></asp:TextBox><br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                            runat="server" TargetControlID="txtlotbatchno" WatermarkText="Enter Lot/Code/Batch No.">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqbatchNo" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtlotbatchno" CssClass="Error" ErrorMessage="Enter Lot/Code/Batch No."></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="trPacking" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Date of manufacturing/&nbsp;<br />
                                        &nbsp;&nbsp;&nbsp;&nbsp;Packing
                                        <%--<span style="color: Red">*</span>--%>
                                        <em>(if applicable</em>)</td>
                                    <td style="width: 25%;" align="left">
                                        <asp:CheckBox ID="chkdate" runat="server" AutoPostBack="true" OnCheckedChanged="chkdate_CheckedChanged"/><b> Enter Only Month And Year</b><br />
                                        <asp:TextBox ID="txtManufactureDate" Width="99%" onkeypress="return false;" onPaste="return false"
                                            runat="server" onkeydown="return false;"></asp:TextBox>
                                        <%--created by nandan rai date 20/10/2015--%>
                                        <asp:DropDownList ID="DdlMan_month" runat="server" Visible="false">
                                             <asp:ListItem Text="Month" Value=""></asp:ListItem>
                                            <asp:ListItem Value="01" Text="Jan"></asp:ListItem>
                                            <asp:ListItem Value="02" Text="Feb"></asp:ListItem>
                                            <asp:ListItem Value="03" Text="Mar"></asp:ListItem>
                                            <asp:ListItem Value="04" Text="Apr"></asp:ListItem>
                                            <asp:ListItem Value="05" Text="May"></asp:ListItem>
                                            <asp:ListItem Value="06" Text="Jun"></asp:ListItem>
                                            <asp:ListItem Value="07" Text="Jul"></asp:ListItem>
                                            <asp:ListItem Value="08" Text="Aug"></asp:ListItem>
                                            <asp:ListItem Value="09" Text="Sep"></asp:ListItem>
                                            <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                            <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                            <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="DdlMan_Year" runat="server" Visible="false">
                                        </asp:DropDownList>
                                         
                                     
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtmanufacturedate"
                                            runat="server" TargetControlID="txtManufactureDate" WatermarkText="Enter manufacturing date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_manufacturedate" runat="server" TargetControlID="txtManufactureDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <%--<asp:RequiredFieldValidator runat="server" ID="rfqManDate" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtManufactureDate" CssClass="Error" ErrorMessage="Enter manufacturing date"></asp:RequiredFieldValidator>--%>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Volume/Weight&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtvolandweight" runat="server"></asp:TextBox><br />
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                            runat="server" TargetControlID="txtvolandweight" WatermarkText="Enter Volume/Weight">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="rfqVolWt" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtvolandweight" CssClass="Error" ErrorMessage="Enter Volume/Weight"></asp:RequiredFieldValidator>
                                    </td>


                                    <%--<td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Best Before Date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtBestBeforeDate" Width="99%" onkeypress="return false;" onPaste="return false"
                                            runat="server"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtBestBeforedate"
                                            runat="server" TargetControlID="txtBestBeforeDate" WatermarkText="Enter best before date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_bestbeforedate" runat="server" TargetControlID="txtBestBeforeDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>--%>
                                </tr>

                                <tr id="trUnit" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Unit
                                       
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:DropDownList ID="ddlUnit" runat="server" Width="99%">
                                            <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Kg." Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Lt."></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">&nbsp;&nbsp;&nbsp;&nbsp;Name and Address of &nbsp;<span style="color: Red">*</span><br />
                                        &nbsp;&nbsp;&nbsp;&nbsp;Manufacturer
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtMDetails" runat="server" TextMode="MultiLine" MaxLength="300" Width="99%"></asp:TextBox><br />
                                        <i><span style="color: Red">(Maximum 500 charecters)</span></i><br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator9" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtMDetails" CssClass="Error" ErrorMessage="Enter Name and Address of Manufacturer"></asp:RequiredFieldValidator>
                                    </td>


                                    <%--<td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Best Before Date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox ID="txtBestBeforeDate" Width="99%" onkeypress="return false;" onPaste="return false"
                                            runat="server"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtBestBeforedate"
                                            runat="server" TargetControlID="txtBestBeforeDate" WatermarkText="Enter best before date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_bestbeforedate" runat="server" TargetControlID="txtBestBeforeDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>--%>
                                </tr>
                                <tr runat="server" id="fsScrRmrk">
                                    <td align="left" colspan="4">
                                        <!--For AO Remark-->

                                        <fieldset>
                                            <legend>Scrutiny Remark</legend>
                                            <asp:GridView ID="grdAORmrk" runat="server" Width="100%" AutoGenerateColumns="False"
                                                CssClass="mGrid1">
                                                <Columns>
                                                    <asp:BoundField DataField="AORemarkDate" HeaderText="Date" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="AORemark" HeaderText="Remark" ItemStyle-HorizontalAlign="Center" />
                                                </Columns>
                                            </asp:GridView>

                                        </fieldset>
                                    </td>
                                </tr>

                                <tr runat="server" id="rowError" visible="false">
                                    <td align="center" colspan="4">
                                        <asp:Label runat="server" ForeColor="Red" ID="lbl_ErrorMessage" Font-Names="tahoma"
                                            Font-Bold="True" Font-Size="Smaller"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center">
                                        <%--<asp:Button runat="server" ID="btn_Parameters" CssClass="button" Width="250px" OnClick="lnkBtnView_Click"
                                    Text="Click To View Parameters To Be Tested" />
                                &nbsp;&nbsp;--%>
                                        <asp:Button runat="server" ID="btn_Submit" CssClass="button" ValidationGroup="gp1"
                                            Text="Submit" OnClick="btn_Submit_Click" Width="80px" />
                                        &nbsp;&nbsp;<asp:Button runat="server" ID="btn_Cancel" CssClass="button" Text="Cancel"
                                            Width="80px" OnClick="btn_Cancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Submit" />
        </Triggers>
    </asp:UpdatePanel>
    <table id="tblMsg" runat="server" visible="false" width="100%">
        <tr>
            <td align="center" style="width: 100%; height: 25px;"></td>
        </tr>
        <tr>
            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 100%; height: 25px;">
                <asp:LinkButton runat="server" ID="lnk_ReturnBack" Font-Size="X-Small" Font-Names="tahoma"
                    ForeColor="#3B5998" Font-Bold="True" Text="Return Back" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td style="border-style: none;">
                <div>
                    <%--   <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>--%>
                    <asp:Panel ID="PanelModal" Height="500px" Width="900px" runat="server" Style="cursor: move; background-color: #3B5998; display: none; padding-left: 2px; overflow: auto;">
                        <div style="text-align: right; width: 850px;">
                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                ToolTip="Click here to close" />
                        </div>
                        <table width="880px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none;">&nbsp;&nbsp;&nbsp; List Of Parameters To Be Tested For This Product<hr />
                                </td>
                            </tr>
                            <tr>
                                <td style="border-style: none;">
                                    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                                        <legend runat="server" id="legend" style="margin: 0;"></legend>
                                        <asp:DataList runat="server" ID="dtlst1" Width="100%" OnItemDataBound="dtlst1_ItemDataBound">
                                            <ItemTemplate>
                                                <div style="width: 100%; background-color: #3B5998; height: 25px; vertical-align: middle;">
                                                    &nbsp;&nbsp;
                                                    <asp:Label runat="server" ID="lbl_Heading" ForeColor="WhiteSmoke" Text='<%#Bind("TestSubCategoryName") %>'
                                                        Font-Bold="True" Font-Size="Smaller" Font-Names="Tahoma"></asp:Label>
                                                    <asp:Label runat="server" ID="lbl_TestCat" Text='<%#Bind("TestSubCategoryName") %>'
                                                        Visible="false"></asp:Label>
                                                </div>
                                                <asp:GridView CssClass="mGridP" Width="99%" AutoGenerateColumns="False" PageSize="1000"
                                                    runat="server" ID="grd_TestParameters" EmptyDataText="No Chemical Test Parameter(s) Are Available For This Product Category!">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField Visible="false" HeaderText="Parameter Category">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label2" Text='<%#Bind("TestSubCategoryName") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Parameter Name">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label3" Text='<%#Bind("TestParametersName") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Standard Value">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label4" Text='<%#Bind("StandardValue") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="26%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="26%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Method">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label5" Text='<%#Bind("TestMethod") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <PagerStyle CssClass="pgr" />
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </fieldset>
                                    <fieldset runat="server" id="Fieldset11" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                                        <legend runat="server" id="legend1" style="margin: 0;"></legend>
                                        <asp:DataList runat="server" ID="dtlst11" Width="100%" OnItemDataBound="dtlst11_ItemDataBound">
                                            <ItemTemplate>
                                                <div style="width: 100%; background-color: #3B5998; height: 25px; vertical-align: middle;">
                                                    &nbsp;&nbsp;
                                                    <asp:Label runat="server" ID="lbl_Heading1" ForeColor="WhiteSmoke" Text='<%#Bind("TestSubCategoryName") %>'
                                                        Font-Bold="True" Font-Size="Smaller" Font-Names="Tahoma"></asp:Label>
                                                    <asp:Label runat="server" ID="lbl_TestCat1" Text='<%#Bind("TestSubCategoryName") %>'
                                                        Visible="false"></asp:Label>
                                                </div>
                                                <asp:GridView CssClass="mGridP" Width="99%" AutoGenerateColumns="False" PageSize="1000"
                                                    runat="server" ID="grd_TestParameters1" EmptyDataText="No Biological Test Parameter(s) Are Available For This Product Category!">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label11" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField Visible="false" HeaderText="Parameter Category">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label21" Text='<%#Bind("TestSubCategoryName") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Parameter Name">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label31" Text='<%#Bind("TestParametersName") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Standard Value">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label41" Text='<%#Bind("StandardValue") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="26%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="26%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Method">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="Label51" Text='<%#Bind("TestMethod") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <PagerStyle CssClass="pgr" />
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                        PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                        BackgroundCssClass="modalBackground" Drag="false">
                    </cc1:ModalPopupExtender>
                    <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

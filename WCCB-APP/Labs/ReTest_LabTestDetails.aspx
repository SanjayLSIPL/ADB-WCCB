<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ReTest_LabTestDetails.aspx.cs" Inherits="Labs_ReTest_LabTestDetails"
    Title="List of Sample(s) Forwarded By Authorized Officers For Re-Test" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <%-- <script src="../JS/Validations.js"></script>
    <script src="../JS/jquery-1.6.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script language="javascript" type="text/javascript" src="../JS/Validations.js"></script>--%>
      <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />
    <script language="jscript" src="../JS/Validations.js" type="text/javascript"></script>
    


    <script type="text/javascript">
        function SetBlurMethod() {
            $(document).ready(function () {

                $('[id$=txtRegulationNo]').blur(function () {
                    var txt = $('[id$=txtRegulationNo]').val();
                    //if (txt != "") {
                    //    if (txt.match(/\s/g)) {
                    //        alert('Space is not allowed !!');
                    //        $('[id$=txtRegulationNo]').val(txt.replace(/\s/g, ''));
                    //        return false;
                    //    }
                    //    //else if (txt.length < 12) {

                    //    //    alert('minimum character length should be 12.');
                    //    //    return false;
                    //    //}
                    //    else if (txt.length > 18) {

                    //        alert('maximum character length should be 18.');
                    //        return false;
                    //    }
                    //    else {
                    //        var re = /^[ A-Za-z0-9_,.&()]*$/
                    //        if (re.test(txt)) {
                    //        }
                    //        else {

                    //            alert('Please Enter Valid Regulation No.');
                    //            return false;
                    //        }
                    //    }

                    //}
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

                    //if (txt != "") {
                    //    if (txt.match(/\s/g)) {
                    //        alert('Space is not allowed !!');
                    //        $('[id$=txtRegulationNo]').val(txt.replace(/\s/g, ''));
                    //        return false;
                    //    }
                    //    //else if (txt.length < 12) {
                    //    //    alert('minimum character length should be 12.');
                    //    //    $('[Id$=btn_Submit]').prop('clicked', false);
                    //    //    return false;
                    //    //}
                    //    else if (txt.length > 18) {
                    //        alert('maximum character length should be 18.');
                    //        $('[Id$=btn_Submit]').prop('clicked', false);
                    //        return false;
                    //    }
                    //    else {
                    //        var re = /^[ A-Za-z0-9_,.&()]*$/
                    //        if (re.test(txt)) {
                    //        }
                    //        else {
                    //            alert('Please Enter Valid Regulation No.');
                    //            $('[Id$=btn_Submit]').prop('clicked', false);
                    //            return false;
                    //        }
                    //    }
                    //}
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




        <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    
* {
    -webkit-box-sizing: border-box;
    -moz-box-sizing: border-box;
    box-sizing: border-box;
}

    </style>
    <table align="center" runat="server" id="tbl_Main" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) Forwarded By Authorized Officers For Re-Test</legend>
                    <table width="100%" align="center" cellpadding="0" cellspacing="0" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Sample ID
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:Label runat="server" ID="lbl_SampleID"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Lab ID
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:Label runat="server" ID="lbl_LabID"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Mode Of Dispatch
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:Label runat="server" ID="lbl_ModeTransportation"></asp:Label>
                                <asp:HiddenField ID="hdnDSDate" runat="server" />
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Item Desc [HS Code]
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:Label runat="server" ID="lbl_Products"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Test(s) To Perform
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:Repeater runat="server" ID="rep_TestToPerform">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container,"DataItem.TEST") %><br />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Lab Code No.<font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txt_LabCode" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="txt_LabCode" CssClass="Error" ErrorMessage="Lab Code Required"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Sample Conditions <font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:DropDownList ID="drpdwn_SampleCond" runat="server" Width="140px" AutoPostBack="True" OnSelectedIndexChanged="drpdwn_SampleCond_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Fit For Analysis" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="NOT Fit For Analysis"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="drpdwn_SampleCond" CssClass="Error"
                                    InitialValue="0" ErrorMessage="Select sample condition"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                               <span id="samplecon" runat="server" visible="false">Remarks on Sample Conditions</span>
                                <span id="samplecon1" runat="server" visible="false">Remarks on Sample Conditions&nbsp;<span style="color: Red">*</span></span>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txtRemSC" runat="server" Width="241px" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Packing Conditions <font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:DropDownList ID="drpdwn_PackCondition" runat="server" Width="140px">
                                    <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Satisfactory" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Not Satisfactory"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="drpdwn_PackCondition" CssClass="Error"
                                    InitialValue="0" ErrorMessage="Select packing conditions"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Remarks on Packing Conditions &nbsp;
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txtRemPC" runat="server" TextMode="MultiLine" Width="241px" MaxLength="300"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Type of Packing <font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:DropDownList ID="drpdwn_TypeOfPacking" runat="server" Width="140px">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="drpdwn_TypeOfPacking" CssClass="Error"
                                    InitialValue="0" ErrorMessage="Select type of packing"></asp:RequiredFieldValidator>
                            </td>
                            <td colspan="2">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Sample Receipt Date <font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txt_SamplereceiptDt" runat="server" onPaste="return false"></asp:TextBox>
                                <img id="img1" runat="server" src="~/Images/cal1.jpg" alt="" />
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_SamplereceiptDt"
                                    PopupButtonID="img1" OnClientDateSelectionChanged="checkDategreater" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="rqfvd" Display="Dynamic" ValidationGroup="gp1"
                                    ControlToValidate="txt_SamplereceiptDt" CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Sample Receipt Time: <font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="width: 25%; padding-left: 5px; border-color: #838B8B; border-width: 1px;">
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
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Expected Analysis Start Date<font size="1" color="red"> *</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txtExpAnaStrDate" runat="server" onPaste="return false"></asp:TextBox>
                                <img id="img2" runat="server" src="~/Images/cal1.jpg" alt="" />
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtExpAnaStrDate"
                                    PopupButtonID="img2" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="txtExpAnaStrDate" CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold">
                                Expected Analysis End Date <font size="1" color="red">*</font>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txtExpAnaEndDate" runat="server" onPaste="return false"></asp:TextBox>
                                <img id="img3" runat="server" src="~/Images/cal1.jpg" alt="" />
                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtExpAnaEndDate"
                                    PopupButtonID="img3" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" Display="Dynamic"
                                    ValidationGroup="gp1" OnClientDateSelectionChanged="checkDateless" ControlToValidate="txtExpAnaEndDate"
                                    CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                   
                                    <tr id="LabelSuff" runat="server" visible="false">
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        Lot/Code/Batch No.
                                    </td>
                                    <td style="width: 25%;" align="left">
                                    
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        Labelling-Details sufficient</td>
                                    <td style="width: 25%;" align="left" >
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

                                      <td align="left" style="width: 25%; font-weight: bold" runat="server" id="td_prdoc" visible="false">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Certificate of Analysis
                                    </td>
                                    <td  align="left" runat="server" id="td_prdocview" visible="false">
                                     <asp:HyperLink ID="lnkprddocview" runat="server" Text="View Document" Visible="true" Target="_blank"></asp:HyperLink>
                                    </td>

                                </tr>
                                         <tr id="trRegNo" runat="server">
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Regulation Number<span style="color: Red"> *</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                     <asp:TextBox ID="txtRegulationNo" runat="server"></asp:TextBox><br />
                                         <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                            runat="server" TargetControlID="txtRegulationNo" WatermarkText="Enter Regulation Number.">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator8" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtRegulationNo" CssClass="Error" ErrorMessage="Enter Regulation Number."></asp:RequiredFieldValidator>
                                    </td>

                                      <td align="left" style="width: 25%; font-weight: bold" runat="server" id="td3" visible="true">
                                       &nbsp;&nbsp;&nbsp;&nbsp;Labeling Requirements  
                                    </td>
                                    <td  align="left" runat="server" id="td4" visible="true">
      <asp:RadioButtonList ID="ddllabbllingsufficient" runat="server" OnSelectedIndexChanged="ddllabbllingsufficient_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="True">
                                        <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                                         <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    </td>

                                </tr>
                     <tr id="trIngrediente" runat="server" >
                                    <td align="left" style="width: 25%; font-weight: bold">
                                       List of Ingredient&nbsp;<span style="color: Red">*</span>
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
                                     <td align="left" style="width: 25%; font-weight: bold">
                                        Nutritional Information&nbsp;<span style="color: Red">*</span>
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
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        Declaration Regarding Veg or&nbsp;<span style="color: Red">*</span><br /> Non-veg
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
                                     <td align="left" style="width: 25%; font-weight: bold">
                                        Declaration regarding food&nbsp;<span style="color: Red">*</span><br />additives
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
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        Best before and Use by date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                              <asp:TextBox ID="txtBestBeforeDate" Width="85%"  onPaste="return false" 
                                            runat="server"></asp:TextBox>
                                     <img id="img4" runat="server" src="~/Images/cal1.jpg" alt="" />
                                  <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtBestBeforedate"
                                            runat="server" TargetControlID="txtBestBeforeDate" WatermarkText="Enter best before date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_bestbeforedate" runat="server" TargetControlID="txtBestBeforeDate"
                                            PopupButtonID="img4" OnClientDateSelectionChanged="checkDateless" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                                 <%--<asp:RequiredFieldValidator runat="server" ID="rfqBeforeDate" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtBestBeforeDate" CssClass="Error" ErrorMessage="Enter best before date"></asp:RequiredFieldValidator>--%>
                                     
                                    </td>
                                     <td align="left" style="width: 25%; font-weight: bold">
                                         Lot/Code/Batch No.&nbsp;<span style="color: Red">*</span>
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
                                    <td align="left" style="width: 25%; font-weight: bold">
                                         Date of manufacturing/&nbsp;<br /> Packing
                                        <%--<span style="color: Red">*</span>--%>
                                       
                                         <em __designer:mapid="27d">(if applicable</em>)</td>
                                    <td style="width: 25%;" align="left">
                                        <asp:CheckBox ID="chkdate" runat="server" AutoPostBack="true" OnCheckedChanged="chkdate_CheckedChanged"/><b> Enter Only Month And Year</b><br />
                                        <asp:TextBox ID="txtManufactureDate" Width="85%" onPaste="return false" 
                                            runat="server"></asp:TextBox>
                                            <img id="img5" runat="server" src="~/Images/cal1.jpg" alt="" />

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
                                            PopupButtonID="img5" OnClientDateSelectionChanged="checkDategreater" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender><br />
                                           <%--<asp:RequiredFieldValidator runat="server" ID="rfqManDate" Display="Dynamic" ValidationGroup="gp1"
                                            ControlToValidate="txtManufactureDate" CssClass="Error" ErrorMessage="Enter manufacturing date"></asp:RequiredFieldValidator>--%>
                                    </td>
                                     <td align="left" style="width: 25%; font-weight: bold">
                                        Volume/Weight&nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                     <asp:TextBox ID="txtvolandweight" runat="server" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox><br />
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
                                        <asp:TextBox ID="txtBestBeforeDate" Width="99%" onPaste="return false"  onkeydown="return false;"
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
                                    <td align="left" style="width: 25%; font-weight: bold">
                                         Unit
                                       
                                    </td>
                                    <td style="width: 25%;" align="left">
                                      <asp:DropDownList ID="ddlUnit" runat="server" Width="99%">
                                            <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Kgs" Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Lts"></asp:ListItem>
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
                                        <asp:TextBox ID="txtBestBeforeDate" Width="99%" onPaste="return false"
                                            runat="server"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender_txtBestBeforedate"
                                            runat="server" TargetControlID="txtBestBeforeDate" WatermarkText="Enter best before date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender_bestbeforedate" runat="server" TargetControlID="txtBestBeforeDate"
                                            PopupButtonID="img3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>--%>
                                </tr>
                                <tr runat="server" id="rowError" visible="false">
                            <td align="center" colspan="4">
                                <asp:Label runat="server" ForeColor="Red" ID="lbl_ErrorMessage" Font-Names="tahoma"
                                    Font-Bold="True" Font-Size="Smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="4">
                                <asp:Button runat="server" ID="btn_Submit" ValidationGroup="gp1" Text="Submit" OnClick="btn_Submit_Click"
                                    CssClass="button" Width="80px" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Text="Cancel" OnClick="btn_Cancel_Click"
                                    CssClass="button" Width="80px" />
                                &nbsp;&nbsp;
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    <table id="tblMsg" runat="server" visible="false" width="100%">
        <tr>
            <td style="height: 25px">
            </td>
        </tr>
        <tr>
            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ERR" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                        background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr id="trbackbtn" runat="server">
            <td style="height: 10px" align="center">
                <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                    Font-Bold="True" ID="lnk_ReturnBack" Text="Return Back" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>

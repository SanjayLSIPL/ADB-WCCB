<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="NewApplication.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="Importer_NewApplication" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/CHA_IMP_Details.ascx" TagName="IMPDetails" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>


    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/themes/base/jquery-ui.css" rel="stylesheet" type="text/css" />
   <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/jquery-ui.min.js"></script>--%>

    <script language="javascript" type="text/javascript">
        window.onload = function () {
            if (document.getElementById("<%=ddlIsKacha.ClientID %>").value == "Y") {
                //alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);
                document.getElementById('astr').style.display = 'none';
                // document.getElementById('holdspan').style.display = 'block';
            }


        }
        function onlyAlphanumeric(str) {
            str.value = str.value.replace(/\s/g, "");//No Space
            str.value = str.value.replace(/[^a-zA-Z0-9 ]/g, "");
        }
        function ShowMyModalPopup() {
            var modal = document.getElementById('<%=MPE1.ClientID%>');
            modal.style.visibility = 'visible'
        }

        function Hide() {
            var A = document.getElementById('<%=MPE1.ClientID%>');
            A.style.display = 'none';
        }

        function AlertClearification(thisValue) {

            //var drp_ScrStatus= document.getElementById('ctl00_ContentMainINSIDE_grd_Scrutiny_ctl02_drp_ScrStatus');
            if (thisValue.value == "Y") {
                alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);
                document.getElementById('astr').style.display = 'none';
            }
            else {
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], true);
                document.getElementById('astr').style.display = 'block';
            }

        }

        //****************Added BY Jitendra as on 03.03.2016*********************//
        function AlertClr(thisValue) {
            if (thisValue == "Y") {
                document.getElementById('astr').style.display = 'none';
            }
            else { document.getElementById('astr').style.display = 'block'; }

        }
        //********************End************************************************//
        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        };

        function modalWindow(uri2) {

            //            if (window.showModalDialog) {
            //                window.showModalDialog(uri2, "docs","dialogWidth:600px;dialogHeight:400px");
            //            } else {
            //            window.open(uri2, 'docsd', 'height=400,width=600,toolbar=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,modal=yes');
            //                     }
            var mywin = window.open(uri2, 'docsd', 'height=400,width=600,toolbar=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,modal=yes');
        }

        function openWindow(url1) {

            myWindow = window.open(url1, 'docsd', 'width=600,height=400,left=200,top=100,status=no,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,copyhistory=false,modal=yes');
            // myWindow.document.write("<p>This is 'myWindow'</p>");
            myWindow.focus();

        }

        function GetAlert() {

            var val = confirm('Are you sure you want to detach the file');
            if (val == true) {
                return;
            }

            else {

                return false;
            }
        }
        //By vaseem for check dboe
        function CheckBOE() {
            var txtval = document.getElementById("<%=txtBOEGA.ClientID %>").value;
            $.ajax({
                type: "POST",
                url: "NewApplication.aspx/CheckBOE",
                //data: "{strBOE :'" + txtval + "'}",
                data: JSON.stringify({ strBOE: txtval }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == true) {
                        alert("Bill Of Entry NO Exist Please Try Another One.");
                        document.getElementById("<%=txtBOEGA.ClientID %>").value = "";
                        document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                    }
                }
            });
        }

        function ValidateManfDate() {

            var IGMDate = document.getElementById("<%=txtIGMDate.ClientID %>").value;
            var ManfDate = document.getElementById("<%=txtManfDate.ClientID %>").value;

            //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
            // alert(IGMDate + '/' + ManfDate);
            if (IGMDate != "" && ManfDate != "") {

                var date = IGMDate.substring(0, 2);
                var month = IGMDate.substring(3, 5);
                var year = IGMDate.substring(6, 10);


                var date1 = ManfDate.substring(0, 2);
                var month1 = ManfDate.substring(3, 5);
                var year1 = ManfDate.substring(6, 10);

                var IGMDate1 = new Date(year, month - 1, date);
                var ManfDate1 = new Date(year1, month1 - 1, date1);
                // alert(IGMDate1 + "---------" + IGMDate1);
                //Get The Currenct Date JS---var today = new Date();
                if (IGMDate1 < ManfDate1) {
                    alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                    return false;
                }
                else {
                    return true;
                }
            }

        }
    </script>
    <%--created by nandan rai date 23/11/2015--%>
    <script type="text/javascript">
        function ready() {
            $(document).ready(function () {
                $('[Id$=txtQtyGA]').blur(function () {
                    debugger;
                    if ($('[Id$=txtQtyGA]').val() == '0') {
                        alert('You can not enter zero.');
                        $('[Id$=txtQtyGA]').val('');
                        return false;
                    }
                });
                //Added by Jitendra as on 08022016*****************************//
                //$('[ID$=btnSubmitApplication]').click(function () {
                //    if (confirm('Please ensure that Selected Storage condition is correct')) {

                //    }
                //    else { return false; }
                //});
                //****************end*************************************//

                //=============  New Add date (17/02/2016)
                var CountryCode = "";
                if ($('[Id$=DDL_COPMGA]').val() != '0') {
                    CountryCode = $('[Id$=DDL_COPMGA]').val();
                }
                else {
                    CountryCode = "";
                }

                $('[Id$=DDL_COPMGA]').change(function () {
                    debugger;
                    if ($('[Id$=DDL_COPMGA]').val() != '0') {
                        CountryCode = $('[Id$=DDL_COPMGA]').val();
                    }
                    else {
                        CountryCode = "";
                    }
                });

                $('[Id$=txtManDetailsGA]').autocomplete({

                    source: function (request, response) {
                        $.ajax({
                            type: "Post",
                            contentType: "application/json; charset=utf-8",
                            url: "../CHA/NewApplication.aspx/GetAutoCompleteData",
                            data: "{'CountryCode':'" + CountryCode + "','ManufacturerName':'" + $('[Id$=txtManDetailsGA]').val() + "'}",
                            dataType: "json",
                            success: function (data) {
                                debugger;


                                response(data.d);




                            },
                            error: function (result) {
                                alert("Error");
                            }
                        });
                    }
                });
                // End Nandan Rai


                //  New Added By Nandan Rai Date (03/06/2016) for single window
                if ('<%=Session["SW"]%>' != "Y") {
                    $('[Id$=GV_Document] tr').each(function () {
                        debugger;
                        var tr = $(this).find('.Docid').text();

                        if (tr == '23') {
                            var DocName = $(this).find('.Cname').text();
                            var DocSingle = "Declaration that BoE has not been reffered on SW (Declaration is required to be incompany letterhead.)";
                            $(this).find('.Cname').text(DocSingle).after('<span style="color:red;">*</span>');
                            //Cname
                        }

                    });
                }
                // End Nandan Rai

                $('[Id$=lnkAddGA]').click(function () {
                    debugger;

                    // Added By Nandan Rai date(27/05/2016) for month and yaer from dropdown list
                    var validate = false;
                    validate = Page_ClientValidate('GA');
                    if (validate == true) {
                        // this code use before date (27/05/2016) 
                        //  var chek = $('[Id$=HdnIngredientDtls]').val();
                        //if ($('[Id$=HdnIngredientDtls]').val() == "" || $('[Id$=Hdn_SpecimenCopy]').val() == "" || $('[Id$=HdnEndDecl]').val() == "") {
                        //    $('[Id$=lblMessageGA]').text('Select mandatory file attach.');
                        //    return false;
                        //}
                        //else {
                        //    $('[Id$=lblMessageGA]').hide();
                        //}
                        //  ENd Nandan 
                        var manf = $('[id$=txtManfDate]').val();
                        if ($('[id$=CheckBox1]').is(":not(:checked)") && $('[id$=CheckBox2]').is(":not(:checked)") && manf == "dd/MM/yyyy") {
                            alert('Please enter manufacturing date.');// Any select
                            return false;
                        }
                        if ($('[id$=CheckBox3]').is(":not(:checked)") && $('[id$=CheckBox4]').is(":not(:checked)") && $('[id$=txtBBDate]').val() == "dd/MM/yyyy") {
                            alert('Please enter Best before date.'); // Any select
                            return false;
                        }
                        if ($('[id$=CheckBox1]').is(':checked')) {
                            if ($('[Id$=DdlMan_month]').val() == "" && $('[id$=DdlMan_Year]').val() == "") {
                                alert('Please select manufacturing month and year');
                                return false;
                            }
                        }
                        if ($('[id$=CheckBox3]').is(':checked')) {
                            if ($('[Id$=DdlBestMonth]').val() == "" && $('[id$=DdlBestYear]').val() == "") {
                                alert('Please select Best before month and year');
                                return false;
                            }
                        }
                        if ($('[id$=DdlMan_month]').val() != "") {
                            if ($('[Id$=DdlMan_Year]').val() == "") {
                                alert('Please select manufacturing Year');
                                return false;
                            }
                        }
                        if ($('[id$=DdlMan_Year]').val() != "") {
                            if ($('[Id$=DdlMan_month]').val() == "") {
                                alert('Please select manufacturing Month');
                                return false;
                            }
                        }
                        if ($('[id$=DdlBestMonth]').val() != "") {
                            if ($('[Id$=DdlBestYear]').val() == "") {
                                alert('Please select Best before Year');
                                return false;
                            }
                        }
                        if ($('[id$=DdlBestYear]').val() != "") {
                            if ($('[Id$=DdlBestMonth]').val() == "") {
                                alert('Please select Best before Month');
                                return false;
                            }
                        }
                        var month = $('[Id$=DdlMan_month]').val();
                        var monthBest = $('[Id$=DdlBestMonth]').val();

                        if (typeof month != 'undefined') {
                            if ($('[Id$=DdlMan_month]').val() != "" && $('[Id$=DdlMan_Year]').val() != "") {
                                monthdate = $('[id$=DdlMan_month]').val();
                                var currentYeardate = (new Date).getFullYear();
                                var currentMonthdate = (new Date).getMonth() + 1;
                                Yeardate = $('[Id$=DdlMan_Year]').val();
                                if (monthdate > currentMonthdate && Yeardate == currentYeardate) {
                                    alert('You can not select manufacturing future month');
                                    $('[id$=DdlMan_month]').val(currentMonthdate);
                                    return false;
                                }
                            }
                        }

                        if (typeof monthBest != 'undefined') {
                            if ($('[Id$=DdlBestMonth]').val() != "" && $('[Id$=DdlBestYear]').val() != "") {
                                monthdate = $('[id$=DdlBestMonth]').val();
                                var currentYeardate = (new Date).getFullYear();
                                var currentMonthdate = (new Date).getMonth() + 1;
                                Yeardate = $('[Id$=DdlBestYear]').val();
                                if (monthdate < currentMonthdate && Yeardate == currentYeardate) {
                                    alert('You can not select Best before past month');
                                    $('[id$=DdlBestMonth]').val(currentMonthdate);
                                    return false;
                                }
                            }
                        }

                        if ($('[id$=CheckBox1]').is(':checked')) {
                            var datemanfadd = '01' + '/' + $('[Id$=DdlMan_month]').val() + '/' + $('[Id$=DdlMan_Year]').val();
                            $('[id$=txtManfDate]').val($.datepicker.parseDate('dd/mm/yy', datemanfadd));

                        }
                        if ($('[id$=CheckBox3]').is(':checked')) {
                            var datemanfadd = '01' + '/' + $('[Id$=DdlBestMonth]').val() + '/' + $('[Id$=DdlBestYear]').val();
                            $('[id$=txtBBDate]').val($.datepicker.parseDate('dd/mm/yy', datemanfadd));

                        }
                    }
                    return validate;


                });
            });
        }

    </script>
    <%--end nandan rai --%>
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }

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
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" width="100%" align="center" border="0">
        <tr>
            <td align="center">
                <%--<table width="100%" align="center" border="0">
                    <tr>
                        <td style="width: 100%;">
                            <fieldset runat="server" id="Fieldset7" class="login">
                                <legend>Importer's Details</legend>
                                <uc:IMPDetails ID="IMP" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                </table>--%>
                <table border="0" cellpadding="0" cellspacing="0" width="100%" id="TB_AppType" runat="server">
                    <tr>
                        <td id="td_Radio" runat="server" align="center" style="border-style: solid solid solid solid; border-width: 1px; font-weight: bold; width: 100%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: center; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                            valign="middle">
                            <asp:Label ID="Label2" runat="server" Text="Import Type : "></asp:Label>&nbsp;
                            <asp:RadioButton ID="rbtn_Regular" Checked="true" AutoPostBack="true" GroupName="1"
                                Width="30%" Text="Regular or Containerized (FCL) Import" runat="server" OnCheckedChanged="rbtn_Regular_CheckedChanged" />
                            <asp:RadioButton ID="rbtn_Partial" AutoPostBack="true" GroupName="1" Width="20%"
                                Text="Partial Import" runat="server" OnCheckedChanged="rbtn_Partial_CheckedChanged" />
                            <asp:RadioButton ID="rbtn_ReImp" AutoPostBack="true" GroupName="1" Width="20%" Text="Re-Import"
                                runat="server" OnCheckedChanged="rbtn_ReImp_CheckedChanged" />
                        </td>
                    </tr>
                    <%--Added By Vaseem Ahamad On 13-12-2013--%>
                    <tr id="triskachabi" runat="server" visible="false">
                        <td id="td_IsKachabi" runat="server" align="left" style="border-style: solid solid solid solid; width: 100%; border-width: 1px; font-weight: bold; padding-left: 71px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: left; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                            valign="middle" class="auto-style1">
                            <asp:Label ID="Label11" runat="server" Text="Kacha BOE : "></asp:Label>&nbsp;&nbsp;&nbsp;
                      <asp:DropDownList ID="ddlIsKacha" runat="server" onchange="return AlertClearification(this);">
                          <asp:ListItem Selected="True" Text="NO" Value="N"></asp:ListItem>
                          <asp:ListItem Text="YES" Value="Y"></asp:ListItem>
                      </asp:DropDownList>
                        </td>
                    </tr>
                    <%--End--%>
                    <tr>
                        <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px; font-weight: bold; width: 100%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: center; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                            valign="middle">
                            <asp:Label ID="lblImpType" runat="server"></asp:Label><asp:HiddenField runat="server"
                                ID="Hdn_RefNo" Value="" Visible="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td colspan="4">
                                        <fieldset runat="server" id="Fieldset1" class="login">
                                            <legend>Consignment Basic Details</legend>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr id="tRReImport" runat="server">
                                                    <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Purpose of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                    </td>
                                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        width="25%">
                                                        <%--<asp:TextBox ID="txtReImport" TextMode="MultiLine" runat="server" Width="99%" MaxLength="1000"
                                                            Font-Bold="true"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="ReqPurReImport" runat="server" ControlToValidate="txtReImport"
                                                            Display="Dynamic" ErrorMessage="Enter Purpose of Re-Import" ValidationGroup="Common"
                                                            CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                        <asp:DropDownList ID="drpReImpPurpose" Width="95%" runat="server" Font-Size="Smaller"
                                                            Font-Names="tahoma" Font-Bold="True">
                                                            <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                                            <asp:ListItem Value="1" Text="Re Process/Packaging/Labelling For Re Export"></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="Re Process/Packaging/Labelling For Domestic Market"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="reqValReImport" runat="server" CssClass="Error" Display="Dynamic"
                                                            InitialValue="0" ControlToValidate="drpReImpPurpose" ValidationGroup="Common"
                                                            ErrorMessage="Select Purpose of ReImport">
                                
                                                        </asp:RequiredFieldValidator>
                                                    </td>
                                                    <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Reason of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                    </td>
                                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        width="25%">
                                                        <asp:TextBox ID="txtReImportRsn" TextMode="MultiLine" runat="server" MaxLength="1000"
                                                            Width="99%" Font-Bold="true"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="ReqRsnReImport" runat="server" ControlToValidate="txtReImportRsn"
                                                            Display="Dynamic" ErrorMessage="Enter Purpose of Re-Import" ValidationGroup="Common"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Gateway IGM Number&nbsp;<span id="astr"><font size="1" color="red">*</font></span>
                                                        <%--<br /><br /><br />
                                                        Local IGM Number --%>
                                                    </td>
                                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        width="25%">
                                                        <asp:TextBox ID="txtIGMNo" runat="server" MaxLength="7" Width="99%" Font-Bold="true"
                                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtIGMNo"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 0123456">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ID="reqField8" runat="server" ControlToValidate="txtIGMNo"
                                                            Display="Dynamic" ErrorMessage="Enter Gateway IGM Number" ValidationGroup="Common"
                                                            CssClass="Error"></asp:RequiredFieldValidator><%--<br />
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtIGMNo"
                                                            ErrorMessage="Enter Gateway IGM No with 3 to 8 numeric digits." ValidationGroup="Common"
                                                            ValidationExpression="^[0-9]{3,8}$" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                                        <%--<br />
                                                            <asp:TextBox ID="txtIGMNoLocal" runat="server" MaxLength="8" Width="99%"></asp:TextBox><br />
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtIGMNoLocal"
                                                            ErrorMessage="Enter Local IGM Number" ValidationGroup="Common" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtIGMNoLocal"
                                                            ErrorMessage="Enter Local IGM No with 3 to 8 numeric digits." ValidationGroup="Common"
                                                            ValidationExpression="^[0-9]{3,8}$" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                                    </td>
                                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Port of Entry&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;">
                                                        <asp:DropDownList ID="drpdwn_PortofEntry" Mode="ComboBox" EnableViewState="true"
                                                            Font-Bold="true" AutoPostBack="true" OnSelectedIndexChanged="Port_Change" runat="server"
                                                            Width="100%">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="reqField10" runat="server" ControlToValidate="drpdwn_PortofEntry"
                                                            ErrorMessage="Select Port of Entry." InitialValue="0" ValidationGroup="Common"
                                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Consignment Description
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        width="25%">
                                                        <asp:TextBox ID="txtConsDesc" TextMode="MultiLine" Width="98%" Font-Bold="true" runat="server"
                                                            MaxLength="200"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtConsDesc"
                                                            ErrorMessage="Consignment Description." ValidationGroup="Common" Display="Dynamic"
                                                            CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtConsDesc"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter product type for example : Fruits (in case of Apples)">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <%--                            <asp:RequiredFieldValidator ID="reqField7" runat="server" 
                                ControlToValidate="txtConsDesc" ErrorMessage="Enter Consignment Description." 
                                ValidationGroup="Common"></asp:RequiredFieldValidator>--%>
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        width="25%">Mode of Entry&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td width="25%" align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:DropDownList ID="drpdwn_ModeofEntry" EmptyText="Select mode of entry.." runat="server"
                                                            Font-Bold="true" Width="100%">
                                                            <asp:ListItem Value="0" Text="-Select-" />
                                                            <asp:ListItem Value="Air" Text="Air" />
                                                            <asp:ListItem Value="Land" Text="Land" />
                                                            <asp:ListItem Value="Sea" Text="Sea" />
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="reqField11" runat="server" ControlToValidate="drpdwn_ModeofEntry"
                                                            ErrorMessage="Select Mode of Entry." InitialValue="0" ValidationGroup="Common"
                                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Exporting Country&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;">
                                                        <asp:DropDownList runat="server" ID="ddlSourceCountry" ToolTip="Please select Exporting Country"
                                                            Font-Bold="true" Width="100%" />
                                                        <br />
                                                        <asp:RequiredFieldValidator ID="reqField9" runat="server" ControlToValidate="ddlSourceCountry"
                                                            ErrorMessage="Select Source Country." InitialValue="0" ValidationGroup="Common"
                                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                        &nbsp<asp:Label ID="lblErrImpSrcCntry" runat="server" ForeColor="Red" CssClass="Error"
                                                            Visible="false"></asp:Label></td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Transit Country&nbsp;
                                                    </td>
                                                    <td width="25%" align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:ListBox runat="server" ID="lst_TransitCountry" MultiSelectionSeparator="/" SelectionMode="Multiple"
                                                            Font-Bold="true" ToolTip="Press hold Ctrl Key to Select Multiple Country" EmptyText="Select transit country..."
                                                            Width="100%"></asp:ListBox>
                                                        <%--<asp:DropDownList runat="server" ID="lst_TransitCountry" MultiSelectionSeparator="/"
                                                            SelectionMode="Multiple" ToolTip="Press hold Ctrl Key to Select Multiple Country"
                                                            EmptyText="Select transit country..." Width="99%" />--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4">
                                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <table width="100%" cellpadding="0" cellspacing="0">
                                                                    <tr>
                                                                        <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Import Purpose(End User)&nbsp;<font size="1" color="red">*</font>
                                                                        </td>
                                                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left; width: 25%;">
                                                                            <%--<asp:DropDownList ID="drpdwn_Importpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                                        Mode="ComboBox" OnSelectedIndexChanged="drpdwn_Importpurpose_SelectedIndexChanged"
                                                                        Font-Bold="true" Width="100%" />
                                                                    <br />
                                                                    <asp:RequiredFieldValidator ID="reqField" runat="server" ControlToValidate="drpdwn_Importpurpose"
                                                                        ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                                        Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                                            <asp:DropDownList ID="drpdwn_Importpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                                                Mode="ComboBox" OnSelectedIndexChanged="drpdwn_Importpurpose_SelectedIndexChanged"
                                                                                Width="100%" Font-Bold="true" Font-Size="8pt">
                                                                                <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                                                <asp:ListItem Text="Commercial" Value="1"></asp:ListItem>
                                                                                <asp:ListItem Text="Non-Commercial" Value="2"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="reqField" runat="server" ControlToValidate="drpdwn_Importpurpose"
                                                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                                                Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                                                                            <asp:DropDownList ID="drpdwn_CImportpurpose" runat="server" EmptyText="Select an import purpose..."
                                                                                Visible="false" Mode="ComboBox" Width="100%" Font-Bold="true" Font-Size="8pt">
                                                                                <asp:ListItem Text="Retail" Value="1"></asp:ListItem>
                                                                                <asp:ListItem Text="Industrial" Value="2"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" ControlToValidate="drpdwn_CImportpurpose"
                                                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                                                Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                                                                            <asp:DropDownList ID="drpdwn_NImportpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                                                Mode="ComboBox" OnSelectedIndexChanged="drpdwn_NImportpurpose_SelectedIndexChanged"
                                                                                Width="100%" Font-Bold="true" Font-Size="8pt" Visible="false">
                                                                                <asp:ListItem Text="Diplomatic Mission (Not for sale)" Value="1"></asp:ListItem>
                                                                                <asp:ListItem Text="Exhibitor / R&D / Special Events (Not for sale)" Value="2"></asp:ListItem>
                                                                                <asp:ListItem Text="Govt of India" Value="3"></asp:ListItem>
                                                                                <asp:ListItem Text="Others (specify)" Value="4"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator24" runat="server" ControlToValidate="drpdwn_NImportpurpose"
                                                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                                                Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                                                                        </td>
                                                                        <td id="tr_ImpPurHead" runat="server" align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; text-align: left; font-weight: bold; padding-left: 5px;">
                                                                            <asp:Label ID="lblImpTypeHead" runat="server" Text="Import Purpose Details " Visible="false"></asp:Label>
                                                                            <br />
                                                                            <br />
                                                                            <asp:Label ID="lblCFS" runat="server" Text="CFSLocation"></asp:Label>&nbsp;<font
                                                                                size="1" color="red">*</font>
                                                                        </td>
                                                                        <td id="tr_ImpPurVal" runat="server" align="left" width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                                                            <asp:TextBox ID="txtImpDet" runat="server" MaxLength="50" TextMode="MultiLine" Visible="false"
                                                                                Font-Bold="true" Width="98%"></asp:TextBox>
                                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtImpDet"
                                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Import Purpose Details">
                                                                            </cc1:TextBoxWatermarkExtender>
                                                                            <br />
                                                                            <%-- <asp:RequiredFieldValidator ID="reqField0" runat="server" ControlToValidate="txtImpDet"
                                                        ErrorMessage="Enter Import Purpose." ValidationGroup="Common" Visible="false"
                                                        Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                                            <asp:DropDownList ID="drp_CFSMain" AutoPostBack="true" runat="server" Width="100%"
                                                                                Font-Bold="true" Font-Size="8pt" OnSelectedIndexChanged="drp_CFSMain_SelectedIndexChanged">
                                                                            </asp:DropDownList>
                                                                            <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label><br />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Common"
                                                                                Display="Dynamic" ControlToValidate="drp_CFSMain" ErrorMessage="Select CFS Location."
                                                                                Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                                <tr id="trBOEDetail" runat="server">
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Bill of Entry No&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;">
                                                        <asp:TextBox ID="txtBOEGA" runat="server" MaxLength="7" Width="99%" Font-Bold="true"
                                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtBOEGA"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <%--<asp:Label ID="lblErrBOEGA" runat="server" ForeColor="Red" Text="Enter Bill of Entry."
                                                Visible="false"></asp:Label>--%>
                                                        <asp:RequiredFieldValidator ID="reqField2" runat="server" ValidationGroup="Common"
                                                            Display="Dynamic" ControlToValidate="txtBOEGA" ErrorMessage="Enter Bill of Entry No."
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Common"
                                                            runat="server" ControlToValidate="txtBOEGA" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                                            Display="Dynamic" ValidationExpression="\d{7}" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                                        <asp:TextBox ID="txtBOEDateGA" runat="server" Font-Bold="true" onkeypress="return false;"
                                                            onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtBOEDateGA"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <cc1:CalendarExtender ID="Calendar3" Format="dd/MM/yyyy" TargetControlID="txtBOEDateGA"
                                                            runat="server" OnClientDateSelectionChanged="checkDategreater">
                                                        </cc1:CalendarExtender>
                                                        <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                                            Visible="false" CssClass="Error"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                                                            Display="Dynamic" CssClass="Error" ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date."></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Importer Name&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">
                                                        <asp:TextBox CssClass="textEntry1" ID="txtNameThreeGA" runat="server" Width="99%" ReadOnly="true"
                                                            MaxLength="50" Font-Bold="true" Font-Size="8pt"></asp:TextBox>

                                                    </td>
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">IECode&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">
                                                        <asp:TextBox ID="txtIECode" runat="server" MaxLength="10" Width="99%" Font-Bold="true" ReadOnly="true"
                                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Importer Address<%--&nbsp;<font size="1" color="red">*</font>--%></td>
                                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                        valign="middle">
                                                        <asp:TextBox ID="txtImporterAddress" TextMode="MultiLine" runat="server" MaxLength="1000"
                                                            Width="99%" Font-Bold="true"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender37" runat="server" TargetControlID="txtImporterAddress"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Importer address">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ControlToValidate="txtImporterAddress"
                                                            Display="Dynamic" ErrorMessage="Enter Importer Address" ValidationGroup="EXOA"
                                                            CssClass="Error"></asp:RequiredFieldValidator>

                                                    </td>
                                                    <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;"></td>
                                                    <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;"></td>
                                                </tr>
                                </tr>
                                <tr id="trBOEAttach" runat="server">
                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                        width="25%">Attach Bill of Entry&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                        <asp:FileUpload ID="inpFileBOEGA" runat="server" Width="50%" title="Select" onkeypress="return false;"
                                            onpaste="return false;" />&nbsp;
                                                        <asp:Button CssClass="button" ID="btnAttachBOEGA" OnClick="btnAttach_Click" ValidationGroup="BOEGA"
                                                            Text="Attach" runat="server" Width="90px"></asp:Button>
                                        <asp:LinkButton ID="hypDoc" runat="server" Text="View Bill of Entry" Visible="false"
                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click"></asp:LinkButton>
                                        &nbsp;&nbsp;
                                                        <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Visible="false"
                                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="BOEGA"
                                            Display="Dynamic" ControlToValidate="inpFileBOEGA" ErrorMessage="Select Bill of Entry for Upload."
                                            CssClass="Error"></asp:RequiredFieldValidator>&nbsp
                                                        <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileBOEGA"
                                                            Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                            ValidationGroup="BOEGA" CssClass="Error"></asp:RegularExpressionValidator>&nbsp
                                                        <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trEOAttach" runat="server">
                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                        width="25%">Attach Examination Order&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                        <asp:FileUpload ID="inpFileEOGA" runat="server" title="Select" Width="50%" onkeypress="return false;"
                                            onpaste="return false;" />&nbsp;
                                                        <asp:Button CssClass="button" ID="btnAttachEOGA" OnClick="btnAttachEOGA_Click" ValidationGroup="EXOA"
                                                            Text="Attach" runat="server" Width="90px"></asp:Button>
                                        <asp:LinkButton ID="hypDocEO" runat="server" Text="View Examination Order" Visible="false"
                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDocEO_Click"></asp:LinkButton>
                                        &nbsp;&nbsp;
                                                        <asp:LinkButton ID="lnk_DeleteEOFile" runat="server" Text="Remove File" Visible="false"
                                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            OnClick="lnk_DeleteEOFile_Click"></asp:LinkButton>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator104" runat="server" ValidationGroup="EXOA"
                                            Display="Dynamic" ControlToValidate="inpFileEOGA" ErrorMessage="Select Examination Order for Upload."
                                            CssClass="Error"></asp:RequiredFieldValidator>&nbsp
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator102" runat="server"
                                                            ControlToValidate="inpFileEOGA" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                            ValidationGroup="EXOA" CssClass="Error"></asp:RegularExpressionValidator>&nbsp
                                                        <asp:Label ID="lblErrEOAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trEUBAttach" runat="server" visible="false">
                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                        width="25%">End Usage Bond&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                        <asp:FileUpload ID="inpFileEUBGA" runat="server" title="Select" Width="50%" onkeypress="return false;"
                                            onpaste="return false;" />&nbsp;
                                                        <asp:Button CssClass="button" ID="btnAttachEUBGA" OnClick="btnAttachEUBGA_Click"
                                                            ValidationGroup="EUBA" Text="Attach" runat="server" Width="90px"></asp:Button>
                                        <asp:HyperLink ID="hypDocEUB" runat="server" Text="View End Usage Bond" Visible="false"
                                            Font-Size="X-Small" Target="_blank" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                        &nbsp;&nbsp;
                                                        <asp:LinkButton ID="lnk_DeleteEUBFile" runat="server" Text="Remove File" Visible="false"
                                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            OnClick="lnk_DeleteEUBFile_Click"></asp:LinkButton>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="EUBA"
                                            Display="Dynamic" ControlToValidate="inpFileEUBGA" ErrorMessage="Select End Usage Bond for Upload."
                                            CssClass="Error"></asp:RequiredFieldValidator>&nbsp
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="inpFileEUBGA"
                                                            Display="Dynamic" CssClass="Error" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                            ValidationGroup="EUBA"></asp:RegularExpressionValidator>&nbsp
                                                        <asp:Label ID="lblErrEUBAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trRejLetter" runat="server" visible="false">
                                    <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Rejection Letter From The Exporting Country &nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                        valign="middle">
                                        <asp:FileUpload ID="fileRejLetter" runat="server" Width="50%" title="File size should not Exceed than 3 MB" />&nbsp;
                                                        <asp:Button ID="btnAttachRejLtr" OnClick="btnAttachRejLtr_Click" ValidationGroup="REJLA"
                                                            Text="Attach" runat="server" CssClass="button" Width="90px" ToolTip="File size should not Exceed than 3 MB" />
                                        <asp:HyperLink ID="hypRejLetter" runat="server" Text="View Rejection Letter" Visible="false"
                                            Target="_blank" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                        &nbsp;&nbsp;
                                                        <asp:LinkButton ID="linkDelRejLtr" runat="server" Text="Remove File" Visible="false"
                                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            OnClick="linkDelRejLtr_Click" CausesValidation="false"></asp:LinkButton>
                                        <asp:RequiredFieldValidator ID="reqRejLetter" runat="server" ValidationGroup="REJLA"
                                            ControlToValidate="fileRejLetter" ErrorMessage="Select File(Rejection Letter) for Upload."
                                            CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="fileRejLetter"
                                            ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                            ValidationGroup="REJLA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:Label ID="lblRejLtrMsg" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IGM/Arrival Date&nbsp;</td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                        <asp:TextBox CssClass="textEntry1" ID="txtIGMDate" runat="server" onkeypress="return false;"
                                            onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                            Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtIGMDate"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtIGMDate"
                                            OnClientDateSelectionChanged="checkDategreater">
                                        </cc1:CalendarExtender>
                                        <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                                            Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Common"
                                                            Display="Dynamic" ControlToValidate="txtIGMDate" ErrorMessage="Enter IGM/Arrival Date."
                                                            Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                    </td>
                                    <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;"></td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;</td>
                                </tr>
                                <tr id="trFileMsg" runat="server">
                                    <td></td>
                                    <td>
                                        <span style="color: Red;">*</span> <span style="color: Gray; font-weight: bold;">Maximum
                                                            File upload size is 8 MB</span>
                                    </td>
                                </tr>
                            </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAddGAprdHead" runat="server">
                        <td colspan="4" align="left" id="trAddGAprdValue" runat="server">
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Product Detail(s)</legend>
                                <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="right" colspan="4">
                                            <asp:GridView ID="GVProductGA" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowCommand="GVProductGA_RowCommand"
                                                OnRowDataBound="GVProductGA_RowDataBound">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <RowStyle HorizontalAlign="Center" />
                                                <Columns>
                                                    <%--<asp:BoundField HeaderText="Product description As in FICS Database" DataField="Prd">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="Product description as per Packing List" DataField="ItemDesc">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Invoice No." DataField="InvoiceNo" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Invoice Date" DataField="InvoiceDate" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Desc. of animal/plant articles" DataField="DescOfAnimal" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Scientific Name" DataField="ScientificName" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Import Permit" DataField="ImportPermit" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Permit No." DataField="Permitno" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Permit Date" DataField="PermitDate" HeaderStyle-HorizontalAlign="Center" />

                                                    <%-- <asp:BoundField HeaderText="Exporter" DataField="ExpDtl" HeaderStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Manufacturer" DataField="MnfDtl">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="Net Quantity" DataField="QtyUnit">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Gross Quantity" DataField="GrossQty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>

                                                    <%--<asp:BoundField HeaderText="Quantity" DataField="Qty">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Unit" DataField="Unit">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderStyle-Width="100px" HeaderText="Invoice Value (In INR)" HeaderStyle-Wrap="true"
                                            DataField="InvoiceValue">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                                    <%-- <asp:BoundField HeaderText="Container IDs / Details" DataField="NoofContainer">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Storage Condition" DataField="SC">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <%--<asp:TemplateField HeaderText="Certificate of Analysis">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("prddocfile")%>' runat="server" />
                                                <asp:HyperLink ID="lnkPrdDocView" runat="server" Font-Size="X-Small" Font-Names="tahoma" Target="_blank" ForeColor="#3B5998" Font-Bold="True">View</asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                                    <%--Added Nandan Rai date 19/04/2015--%>
                                                    <%-- <asp:TemplateField HeaderText="Label Specimen">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnaSpecimen" runat="server" Value='<%# Eval("Specimen_label") %>' />
                                                <asp:HyperLink ID="hlnk_Specimen" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ingredient List">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnaIngredientList" runat="server" Value='<%# Eval("Ingredients_list") %>' />
                                                <asp:HyperLink ID="hlnk_IngredientList" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Usage Declaration">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnEndDeclaration" runat="server" Value='<%# Eval("EndDeclaration") %>' />
                                                <asp:HyperLink ID="hlnk_EndDeclaration" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>--%>
                                                    <%--end nandan rai --%>
                                                    <%-- <asp:BoundField HeaderText="Manf. Date" DataField="manfdate">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Best Before Date" DataField="BBDate">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Action
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnItem" Value='<%#Bind("ItemDesc")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnINVOICE_SR_NO" Value='<%#Bind("INVOICE_SR_NO")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnCtnr" Value='<%#Bind("NoofContainer")%>' runat="server" />
                                                            <%--Added By Nandan Rai date (27/05/2016) for month flag --%>
                                                            <asp:HiddenField ID="HdnManfD_Month_Flag" Value='<%#Bind("ManfDate_Month_Flag")%>' runat="server" />
                                                            <%--End Nandan Rai--%>
                                                            <asp:HiddenField ID="HiddenField2" runat="server" />
                                                            <asp:LinkButton ID="lnkPrdAdd" Visible="false" runat="server" OnClick="lnkPrdAdd_OnClick" Font-Size="X-Small"
                                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">Add More Products</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                                                                        <asp:LinkButton ID="lnkGADelete" runat="server" Visible="false" OnClick="lnkGADelete_Click" Font-Size="X-Small"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want Delete?')">Delete</asp:LinkButton><br />
                                                            <asp:LinkButton ID="lnkPrdEdit" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" OnClick="lnkPrdEdit_OnClick" Text="Edit"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAddGADetails" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset3" class="login">
                                <legend>Product Details</legend>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" RenderMode="Inline">
                                    <ContentTemplate>
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>RITC/HS Code</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                       <asp:HiddenField ID="hdnItemCodeUpdate" runat="server" />
                                                        <asp:HiddenField ID="hdnINVOICE_SR_NOUpdate" runat="server" />
  
                                                    <asp:HiddenField ID="hdnItemCodeGA" runat="server" />
                                                    <asp:TextBox CssClass="textEntry1" ID="txtHSCODEGA" runat="server" MaxLength="8"
                                                        AutoPostBack="true" OnTextChanged="txtHSCODEGA_TextChanged" Width="99%" Font-Bold="true"
                                                        Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtHSCODEGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 01234567">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtHSCODEGA" ErrorMessage="Enter HS Code."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <asp:Label runat="server" ID="txtItemDescGA" ForeColor="Black" Font-Bold="true" Font-Size="X-Small"
                                                        Font-Names="Tahoma" wrap="true" Width="100%"></asp:Label>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator8" ValidationGroup="GA"
                                                        runat="server" ControlToValidate="txtHSCODEGA" ErrorMessage="RITC/HS Code should be 8 numeric digits."
                                                        Display="Dynamic" ValidationExpression="\d{8}" Width="210px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender4" runat="server" EnableCaching="true"
                                                        CompletionInterval="10" MinimumPrefixLength="1" ServiceMethod="GetCompletionListHSCODE"
                                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                                        CompletionListCssClass="autocomplete_completionListElement" ServicePath="http://localhost:60626/FICS-WCF/AutoComplete.asmx"
                                                        BehaviorID="AutoCompleteEx4" TargetControlID="txtHSCODEGA">
                                                        <Animations>
                    <OnShow>
                        <Sequence>
                            <%-- Make the completion list transparent and then show it --%>
                            <OpacityAction Opacity="0" />
                            <HideAction Visible="true" />
                            
                            <%--Cache the original size of the completion list the first time
                                the animation is played and then set it to zero --%>
                            <ScriptAction Script="
                                // Cache the size and setup the initial size
                                var behavior = $find('AutoCompleteEx4');
                                if (!behavior._height) {
                                    var target = behavior.get_completionList();
                                    behavior._height = target.offsetHeight - 2;
                                    target.style.height = '0px';
                                }" />
                            
                            <%-- Expand from 0px to the appropriate size while fading in --%>
                            <Parallel Duration=".4">
                                <FadeIn />
                                <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx4')._height" />
                            </Parallel>
                        </Sequence>
                    </OnShow>
                    <OnHide>
                        <%-- Collapse down to 0px and fade out --%>
                        <Parallel Duration=".4">
                            <FadeOut />
                            <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx4')._height" EndValue="0" />
                        </Parallel>
                    </OnHide>
                                                        </Animations>
                                                    </cc1:AutoCompleteExtender>
                                                </td>
                                                <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <b>Product description as per Bill of Entry</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txt_ItemDBOE" ToolTip="Enter Item Description as per bill of entry"
                                                        runat="server" TextMode="MultiLine" Height="30" MaxLength="200" Width="98%" Font-Bold="true"
                                                        Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="txt_ItemDBOE"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : Apples">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:Label ID="lblErrItemDescGA" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="Req_FieldGA0" runat="server" ValidationGroup="GA"
                                                        ControlToValidate="txt_ItemDBOE" ErrorMessage="Enter Item Description as per BOE"
                                                        Display="Dynamic" Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Invoice No.&nbsp;<font size="1" color="red">*</font></b>
                                                </td>
                                                <td style="border-style: none none solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtInvoiceNo" runat="server"
                                                        Width="99%" Font-Bold="true"
                                                        Font-Size="8pt" onKeyUp="onlyAlphanumeric(this);"  MaxLength="10"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server"
                                                        TargetControlID="txtInvoiceNo"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Invoice No.">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator26" runat="server"
                                                        ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtInvoiceNo" ErrorMessage="Enter Invoice No.."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <br />
                                                    <asp:Label runat="server" ID="Label5" ForeColor="Black" Font-Bold="true" Font-Size="X-Small"
                                                        Font-Names="Tahoma" wrap="true" Width="100%"></asp:Label>

                                                </td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Invoice Date.&nbsp;<font size="1" color="red">*</font></b>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtInvoiceDate" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtInvoiceDate"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <cc1:CalendarExtender ID="CalendarExtender3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtInvoiceDate"
                                                        OnClientDateSelectionChanged="checkDategreater">
                                                    </cc1:CalendarExtender>
                                                    <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtInvoiceDate" ErrorMessage="Enter Invoice Date."
                                                        Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>


                                            <tr runat="server" id="trToHide" visible="false">
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Retail Pre-Pack Food Article &nbsp;<font size="1" color="red">*</font></b>
                                                </td>
                                                <td id="Td14" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList ID="drpRetailPrePack" Font-Bold="true" Font-Size="8pt" runat="server" AutoPostBack="true">
                                                        <asp:ListItem Selected="True" Text="NO" Value="NO"></asp:ListItem>
                                                        <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>

                                            <tr runat="server" id="trToHide1" visible="false">
                                                <td style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Storage Conditions &nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                                    <asp:DropDownList runat="server" ID="DDL_StorageConditionGA" EmptyText="Select Storage Conditions..."
                                                        Font-Bold="true" Font-Size="8pt" Width="100%">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator22" runat="server" ControlToValidate="DDL_StorageConditionGA"
                                                        ErrorMessage="Select Storage Condition." InitialValue="0" ValidationGroup="GA"
                                                        Display="Dynamic" Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <asp:Label ID="lbl_ERSCGA" runat="server" ForeColor="Red" Width="60%" Text="Select Storage Condition."
                                                        Visible="false" CssClass="Error"></asp:Label>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <b>Type of Packages</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txt_TFPkgGA" runat="server" Width="99%" onkeypress="return isCharKey(event);"
                                                        Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <%-- <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="txt_TFPkgGA"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : Bottles">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:Label ID="Label5" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator26" runat="server" ValidationGroup="GA"
                                            ControlToValidate="txt_TFPkgGA" ErrorMessage="Enter Type of Packages." Width="98%"
                                            CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" ValidationGroup="GA"
                                        runat="server" ControlToValidate="txt_TFPkgGA" ErrorMessage="Enter Type of Packages."
                                        Display="Dynamic" ValidationExpression="^(\d{0,13}\.\d{0,5}|\d{0,13})$" Width="98%"
                                        CssClass="Error"></asp:RegularExpressionValidator>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Description of animal/plant articles
                                    <font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtdescofanimal" TextMode="MultiLine" Width="98%"
                                                        Height="98%" runat="server" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="txtdescofanimal"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Description of animal/plant articles">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator33" runat="server" ValidationGroup="GA"
                                                        ControlToValidate="txtdescofanimal" ErrorMessage="Enter Description of animal/plant articles." Width="98%"
                                                        CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Scientific Name&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                                    valign="middle">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtScientificName" Width="98%"
                                                        runat="server" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender38" runat="server" TargetControlID="txtScientificName"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Scientific Name">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator34" runat="server" ValidationGroup="GA"
                                                        ControlToValidate="txtScientificName" ErrorMessage="Enter Scientific Name." Width="98%"
                                                        CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Number of Packages&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txt_NFPkgsGA" runat="server" Width="98%" MaxLength="200"
                                                        Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="txt_NFPkgsGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Number of Packages">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txt_NFPkgsGA" ErrorMessage="Enter Number of Packages."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Country of Origin/Processing/Manufacturing&nbsp;
                                                </td>
                                                <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList runat="server" ID="DDL_COPMGA" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="DDL_COPMGA_SelectedIndexChanged" ToolTip="Please select country of Origin/Processing/Manufacturing"
                                                        Font-Bold="true" Font-Size="8pt">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator29" runat="server" ControlToValidate="DDL_COPMGA"
                                            ErrorMessage="Select country of Origin/Processing/Manufacturing." InitialValue="0"
                                            ValidationGroup="GA" Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:Label ID="Label7" runat="server" Visible="false" ForeColor="Red" Width="60%"
                                            CssClass="Error"></asp:Label>--%>
                                                </td>



                                            </tr>
                                            <tr>
                                                <td style="border-style: solid solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Manufacturer Name&nbsp;
                                                </td>
                                                <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtManufacturer" runat="server" Width="98%"
                                                        MaxLength="200" Font-Bold="true" Height="30px" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="txtWaterMarkMan" runat="server" TargetControlID="txtManufacturer"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Manufacturer Name">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="GA"
                                            ControlToValidate="txtManufacturer" ErrorMessage="Enter Manufacturer." Width="98%" CssClass="Error"
                                            Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                                </td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Manufacturer Address&nbsp;                          </td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtManufacturerAddress" runat="server" Width="100%"
                                                        TextMode="MultiLine" MaxLength="500" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender42" runat="server" TargetControlID="txtManufacturerAddress"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Manufacturer Address">
                                                    </cc1:TextBoxWatermarkExtender>

                                                </td>
                                                <td id="Td1" runat="server" visible="false" style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Exporter/Shipper<font size="1" color="red">*</font>
                                                </td>
                                                <td id="Td2" runat="server" visible="false" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtExpDetails" runat="server" Width="98%"
                                                        TextMode="MultiLine" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="txtExpDetails"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Exporter Name">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RequiredFieldValidator ID="Req_FieldGA1" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtExpDetails" ErrorMessage="Enter Exporter Details."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>CFS Location</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList ID="drpCFSGA" runat="server" Width="100%" Font-Bold="true" Font-Size="7pt">
                                                    </asp:DropDownList>
                                                    <asp:Label ID="Label12" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="Req_FieldGA5" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="drpCFSGA" InitialValue="0" ErrorMessage="Select CFS Location."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Net Quantity</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtQtyGA" runat="server" MaxLength="10" Width="60%"
                                                        Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="txtQtyGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 9999">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:Label ID="Label8" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="Req_FieldGA2" runat="server" ValidationGroup="GA"
                                                        ControlToValidate="txtQtyGA" ErrorMessage="Enter Quantity." Width="98%" CssClass="Error"
                                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" ValidationGroup="GA"
                                                        runat="server" ControlToValidate="txtQtyGA" ErrorMessage="Please Enter Valid Quantity Value."
                                                        Display="Dynamic" ValidationExpression="^(\d{0,13}\.\d{0,2}|\d{0,13})$" Width="98%"
                                                        CssClass="Error"></asp:RegularExpressionValidator>
                                                     <b>Unit</b>&nbsp;<font size="1" color="red">*</font>
                                                 <asp:DropDownList ID="ddlUnitNet" Font-Bold="true" Font-Size="8pt" runat="server" Width="20%">
                                                        <asp:ListItem Selected="True" Text="Kgs" Value="Kgs"></asp:ListItem>
                                                        <asp:ListItem Text="Lts" Value="Lts"></asp:ListItem>
                                                         <asp:ListItem Text="Others" Value="Others"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                

                                            </tr>
                                            <tr runat="server" id="trToHide3" visible="false">
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>
                                                        <asp:Label ID="lblCntHeader" runat="server" Text="Flight No./Container ID"></asp:Label></b>&nbsp;<font
                                                            size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtNoofContGA" runat="server" Wrap="true"
                                                        TextMode="MultiLine" Height="30" Width="98%" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <%-- <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="txtNoofContGA"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : abcd1234567">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:Label ID="lbl_ErrorNoofContGA" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="Req_FieldGA4" runat="server" ValidationGroup="GA"
                                            Display="Dynamic" ControlToValidate="txtNoofContGA" ErrorMessage="Enter Container IDs."
                                            Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                </td>


                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <b>Unit</b>&nbsp;<font size="1" color="red">*</font>
                                                    <%--<b>Invoice Value (In INR)</b>&nbsp;<font size="1" color="red">*</font>--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList ID="drpUnitGA" runat="server" Width="100%" Font-Bold="true" Font-Size="8pt">
                                                    </asp:DropDownList>
                                                    <%-- <asp:Label ID="Label9" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="Req_FieldGA3" runat="server" ValidationGroup="GA"
                                            Display="Dynamic" ControlToValidate="drpUnitGA" InitialValue="0" ErrorMessage="Select Unit."
                                            Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                         <asp:TextBox CssClass="textEntry1" ID="txtInvoiceGA" runat="server" MaxLength="20"
                                        Font-Bold="true" Font-Size="8pt" Width="99%" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="txtInvoiceGA"
                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 999999">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="GA"
                                        Display="Dynamic" ControlToValidate="txtInvoiceGA" ErrorMessage="Enter Invoice Value."
                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator6" ValidationGroup="GA"
                                        Display="Dynamic" runat="server" ControlToValidate="txtInvoiceGA" ErrorMessage="Enter Valid Invoice Value (Numeric Only)."
                                        ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                                </td>



                                            </tr>

                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Gross Quantity</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtGross" runat="server" MaxLength="10" Width="60%"
                                                        Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender39" runat="server" TargetControlID="txtGross"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 9999">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <b>Unit</b>&nbsp;<font size="1" color="red">*</font>
                                                 <asp:DropDownList ID="ddlunitGross" Width="20%" Font-Bold="true" Font-Size="8pt" runat="server" >

                                                        <asp:ListItem Selected="True" Text="Kgs" Value="Kgs"></asp:ListItem>
                                                        <asp:ListItem Text="Lts" Value="Lts"></asp:ListItem>
                                                         <asp:ListItem Text="Others" Value="Others"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="Label9" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator35" runat="server" ValidationGroup="GA"
                                                        ControlToValidate="txtGross" ErrorMessage="Enter Gross Quantity." Width="98%" CssClass="Error"
                                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator18" ValidationGroup="GA"
                                                        runat="server" ControlToValidate="txtGross" ErrorMessage="Please Enter Valid Gross Quantity Value."
                                                        Display="Dynamic" ValidationExpression="^(\d{0,13}\.\d{0,2}|\d{0,13})$" Width="98%"
                                                        CssClass="Error"></asp:RegularExpressionValidator>
                                                    <asp:CompareValidator runat="server" ID="cmpNumbers" CssClass="Error" ControlToValidate="txtQtyGA" ControlToCompare="txtGross" Operator="LessThan" Type="Double" ErrorMessage="Net Quantity Should be Less than Gross Quantity !" />
                                                    
                                                </td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Invoice Value (In INR)</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtInvoiceGA" runat="server" MaxLength="15"
                                                        Font-Bold="true" Font-Size="8pt" Width="99%" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="txtInvoiceGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 999999">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtInvoiceGA" ErrorMessage="Enter Invoice Value."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator6" ValidationGroup="GA"
                                                        Display="Dynamic" runat="server" ControlToValidate="txtInvoiceGA" ErrorMessage="Enter Valid Invoice Value (Numeric Only)."
                                                        ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Import Permit</b><%--&nbsp;<font size="1" color="red">*</font>--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList ID="ddlPermit" Width="50%" Font-Bold="true" Font-Size="8pt" runat="server">
                                                        <asp:ListItem Selected="True" Text="None" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="CITES import permit" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="CITES Export/Re-export Permit" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="CITES Pre-Convention /Exemption Permit" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="Other Document such as NOC/LPC/Licence  issued by Chief Wildife Warden or authorized officer" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="Comparable Document" Value="5"></asp:ListItem>
                                                    </asp:DropDownList>

<%--                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator38" runat="server" ControlToValidate="ddlPermit"
                                                        ErrorMessage="Select Import Permit." InitialValue="0" ValidationGroup="GA"
                                                        Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                    <%--<asp:Label ID="Label16" runat="server" ForeColor="Red" Text="Select Import Permit."
                                                        Visible="false" CssClass="Error"></asp:Label>--%>
                                                </td>

                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Permit No.</b><%--&nbsp;<font size="1" color="red">*</font>--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtPermitNo" runat="server"
                                                        Width="99%" Font-Bold="true"
                                                        Font-Size="8pt" onKeyUp="onlyAlphanumeric(this);" MaxLength="30"></asp:TextBox><br />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender40" runat="server"
                                                        TargetControlID="txtPermitNo"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Permit No.">
                                                    </cc1:TextBoxWatermarkExtender>
                                                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator36" runat="server"
                                                        ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtPermitNo" ErrorMessage="Enter Permit No.."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                    <br />
                                                    <asp:Label runat="server" ID="Label14" ForeColor="Black" Font-Bold="true" Font-Size="X-Small"
                                                        Font-Names="Tahoma" wrap="true" Width="100%"></asp:Label>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Permit Date</b><%--&nbsp;<font size="1" color="red">*</font>--%>
                                                </td>

                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtpermitDate" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender41" runat="server" TargetControlID="txtpermitDate"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <cc1:CalendarExtender ID="CalendarExtender4" runat="server" Format="dd/MM/yyyy" TargetControlID="txtpermitDate"
                                                        OnClientDateSelectionChanged="checkDategreater">
                                                    </cc1:CalendarExtender>
                                                    <br />
                                                    <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator37" runat="server" ValidationGroup="GA"
                                                        Display="Dynamic" ControlToValidate="txtpermitDate" ErrorMessage="Enter Permit Date."
                                                        Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                </td>

                                            </tr>
                                            <tr runat="server" id="trToHide4" visible="false">
                                                <td align="left" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Manufacturing Date&nbsp;<font size="1" color="red">*</font></td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> In Month And Year</span>
                                                    <asp:CheckBox ID="CheckBox2" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox2_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> Not Available</span><br />
                                                    <%--End Nandan Rai--%>
                                                    <asp:TextBox CssClass="textEntry1" ID="txtManfDate" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="10pt"></asp:TextBox>
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:DropDownList ID="DdlMan_month" runat="server" Visible="false">
                                                        <asp:ListItem Text="Month" Value=""></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DdlMan_Year" runat="server" Visible="false">
                                                    </asp:DropDownList>
                                                    <%--End Nandan Rai--%>
                                                    <%--<cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtManfDate"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtManfDate"
                                            OnClientDateSelectionChanged="checkDategreater">
                                        </cc1:CalendarExtender>
                                        <asp:CustomValidator ID="CvTxtBox1" runat="server" ClientValidationFunction="ValidateManfDate" ErrorMessage="Enter valid date"  EnableClientScript="true" ControlToValidate="txtManfDate"></asp:CustomValidator>--%>
                                                    <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="GA"
                                    Display="Dynamic" ControlToValidate="txtManfDate" ErrorMessage="Enter Manufacturing Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>

                                            </tr>
                                            <tr runat="server" visible="false" id="trTohide5">

                                                <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Best Before Date&nbsp;<font size="1" color="red">*</font></td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:CheckBox ID="CheckBox3" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox3_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> In Month And Year</span>
                                                    <asp:CheckBox ID="CheckBox4" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox4_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> Not Available</span><br />
                                                    <%--End Nandan Rai--%>
                                                    <asp:TextBox CssClass="textEntry1" ID="txtBBDate" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="10pt"></asp:TextBox>
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:DropDownList ID="DdlBestMonth" runat="server" Visible="false">
                                                        <asp:ListItem Text="Month" Value=""></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DdlBestYear" runat="server" Visible="false">
                                                    </asp:DropDownList>
                                                    <%--End Nandan Rai--%>
                                                    <%-- <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtBBDate"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBBDate"
                                            OnClientDateSelectionChanged="checkDateless">
                                        </cc1:CalendarExtender>
                                        <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="GA"
                                    Display="Dynamic" ControlToValidate="txtBBDate" ErrorMessage="Enter Best Before Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Propreitary Food</b>
                                                </td>
                                                <td id="Td8" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:DropDownList ID="ddlproperietyp" Font-Bold="true" Font-Size="8pt" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlproperietyp_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Text="NO" Value="NO"></asp:ListItem>
                                                        <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>

                                            <tr id="tr_certificationupload" class="tr_tem" runat="server" visible="true">
                                                <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                                    <b>Permit Document</b><%--&nbsp;<font size="1" color="red">*</font>--%>
                                                </td>
                                                <td id="Td7" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:FileUpload ID="flp_certification" runat="server" Width="400px" title="File size should not Exceed than 8 MB" />

                                                    <asp:Button ID="btn_AttachCertification" ValidationGroup="GA1" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="btn_AttachCertification_Click" />
                                                    <asp:LinkButton ID="hlnk_viewcertification" runat="server" Text="View Document"
                                                        Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hlnk_viewcertification_Click"></asp:LinkButton>
                                                    &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_removecertification" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_removecertification_Click"></asp:LinkButton>
                                                    <br />
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server" ControlToValidate="flp_certification"
                                                        CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                        ValidationGroup="GA" Width="90%"></asp:RegularExpressionValidator>
                                                    <br />
                                                    <asp:Label ID="lblCertificate" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator56" runat="server" ControlToValidate="flp_certification"
                                                        CssClass="Error" Display="Dynamic" ErrorMessage="Select Permit Document for upload."
                                                        ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>

                                            <%--new upload file created by nandan rai--%>
                                            <tr id="tr1" class="tr_tem" runat="server" visible="false">
                                                <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;" class="auto-style3">
                                                    <b>Specimen Copy of Label</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td id="Td9" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">

                                                    <asp:FileUpload ID="Flp_SpecimenCopy" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />

                                                    <asp:Button ID="Btn_AttachSpcCopy" ValidationGroup="GA1" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="Btn_AttachSpcCopy_Click" />
                                                    <asp:HyperLink ID="hlnk_SpecimenCopy" Target="_blank" runat="server" Text="View Document"
                                                        Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                                    &nbsp;&nbsp;
                                                            <asp:HiddenField ID="Hdn_SpecimenCopy" runat="server" />
                                                    <asp:LinkButton ID="Lnk_RemoveSpecimenCopy" runat="server" Text="Remove File" Visible="false"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RemoveSpecimenCopy_Click"></asp:LinkButton>
                                                    <br />
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator12" runat="server" ControlToValidate="Flp_SpecimenCopy"
                                                        CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                        ValidationGroup="GA1" Width="90%"></asp:RegularExpressionValidator>
                                                    <br />
                                                    <asp:Label ID="Lbl_SpecimenCopy" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                                    <%--<asp:RequiredFieldValidator ID="Rqrdfld1" runat="server" ControlToValidate="Flp_SpecimenCopy"
                                            CssClass="Error" Display="Dynamic" ErrorMessage="Select Specimen Copy of Label for upload."
                                            ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>

                                            <tr id="tr2" class="tr_tem" runat="server" visible="false">
                                                <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;" class="auto-style3">
                                                    <b>Ingredient details</b>&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td id="Td10" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">
                                                    <%-- <asp:FileUpload ID="Flp_SpecimenCopy" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />--%>
                                                    <asp:FileUpload ID="Flp_IngredientDtls" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />

                                                    <asp:Button ID="Btn_IngredientDtls" ValidationGroup="GA1" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="Btn_IngredientDtls_Click" />
                                                    <asp:HyperLink ID="hlnk_IngredientDtls" Target="_blank" runat="server" Text="View Document"
                                                        Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                                    &nbsp;&nbsp;
                                                            <asp:HiddenField ID="HdnIngredientDtls" runat="server" />
                                                    <asp:LinkButton ID="Lnk_RemoveIngredientDtls" runat="server" Text="Remove File" Visible="false"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RemoveIngredientDtls_Click"></asp:LinkButton>
                                                    <br />
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator13" runat="server" ControlToValidate="Flp_IngredientDtls"
                                                        CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                        ValidationGroup="GA1" Width="90%"></asp:RegularExpressionValidator>
                                                    <br />
                                                    <asp:Label ID="Lbl_IngredientDtls" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                                    <%-- <asp:RequiredFieldValidator ID="Rqrdfld" runat="server" ControlToValidate="Flp_IngredientDtls"
                                            CssClass="Error" Display="Dynamic" ErrorMessage="Select Ingredient details for upload."
                                            ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>



                                            <tr id="tr8" class="tr_tem" runat="server" visible="false">
                                                <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">End Usage&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td id="Td16" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">

                                                    <asp:DropDownList ID="ddlEndUSe" runat="server" OnSelectedIndexChanged="ddlEndUSe_SelectedIndexChanged" AutoPostBack="True">
                                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                        <asp:ListItem Value="1">Food (Raw Material)</asp:ListItem>
                                                        <asp:ListItem Value="2">Food</asp:ListItem>
                                                        <asp:ListItem Value="3">Non-Food</asp:ListItem>
                                                    </asp:DropDownList>


                                                    <asp:TextBox ID="txtfinalproduct" runat="server" MaxLength="50" Visible="false"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator34" runat="server" ValidationGroup="GA"
                                            Display="Dynamic" ControlToValidate="txtfinalproduct" ErrorMessage="Enter End Usage Final Product."
                                            Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender36" runat="server" TargetControlID="txtBBDate"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator33" runat="server" ControlToValidate="ddlEndUSe"
                                            ErrorMessage="Select End Usage." InitialValue="0" ValidationGroup="GA"
                                            Display="Dynamic" Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                    <asp:Label ID="Label15" runat="server" ForeColor="Red" Width="60%" Text="Select End Usage."
                                                        Visible="false" CssClass="Error"></asp:Label>




                                                    <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator19" runat="server" ControlToValidate="Flp_EndDclrt"
                                            ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                            ValidationGroup="GA1" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:Label ID="Label15" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
 					<asp:RequiredFieldValidator ID="RequiredFieldValidator33" runat="server" ValidationGroup="GA"
                                            ControlToValidate="Flp_EndDclrt" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                            CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                         
                                                </td>
                                            </tr>




                                            <%--					    
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator18" runat="server" ControlToValidate="Flp_EndDclrt"
                                            ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                            ValidationGroup="GA1" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:Label ID="Label14" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
 					<asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ValidationGroup="GA"
                                            ControlToValidate="Flp_EndDclrt" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                            CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    </td>
                                </tr>

                                <tr id="tr7" class="tr_tem" runat="server" visible="false">
                                    <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">End Usage Declaration&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td id="Td13" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">






                                        <asp:FileUpload ID="Flp_EndDclrt" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />


                                        <asp:Button ID="btn_AttachEndDclr" ValidationGroup="GA1" OnClick="btn_AttachEndDclr_Click" Text="Attach" runat="server" CssClass="button" Width="60px" ToolTip="File size should not Exceed than 3 MB" />

                                        <asp:HyperLink ID="HylnkVw_EndDclrt" Target="_blank" runat="server" Text="View End Usage Declaration"
                                            Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                        &nbsp;&nbsp;
                                <asp:LinkButton ID="Lnk_RmvEndDclrts" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RmvEndDclrts_Click"></asp:LinkButton>
                                        <asp:HiddenField ID="HdnEndDecl" runat="server" />


                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator14" runat="server" ControlToValidate="Flp_EndDclrt"
                                            ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                            ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                            ValidationGroup="GA1" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:Label ID="LblErDcltrs" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" ValidationGroup="GA"
                                            ControlToValidate="Flp_EndDclrt" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                            CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    </td>
                                </tr>
                                            <%--End Nandan Rai--%>
                                            <tr>
                                                <td style="border-style: none solid none solid; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                                    colspan="4">
                                                    <asp:Label ID="lblMessageGA" ForeColor="Red" runat="server" Width="500px"></asp:Label><br />
                                                    <asp:Button ID="lnkAddGA" runat="server" Font-Bold="True" OnClick="lnkAddGA_Click"
                                                        Text="Add Product" CssClass="button" Width="100px" />
                                                    &nbsp;&nbsp;
                                        <asp:Button ID="lnkCancelGA" CausesValidation="false" Font-Bold="True" runat="server"
                                            OnClick="lnkCancelGA_Click" Text="Cancel" CssClass="button" Width="100px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="border-style: none solid solid solid; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                                    colspan="4">
                                                    <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                        <asp:Label ID="lblprderror" runat="server"></asp:Label>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="lnkAddGA" />
                                        <asp:PostBackTrigger ControlID="lnkCancelGA" />
                                        <asp:PostBackTrigger ControlID="btn_AttachCertification" />
                                        <%--Added By Nandan Rai date (12/04/2016)--%>
                                        <asp:PostBackTrigger ControlID="Btn_AttachSpcCopy" />
                                        <asp:PostBackTrigger ControlID="Lnk_RemoveSpecimenCopy" />
                                        <asp:PostBackTrigger ControlID="Btn_IngredientDtls" />
                                        <asp:PostBackTrigger ControlID="Lnk_RemoveIngredientDtls" />
                                        <asp:PostBackTrigger ControlID="btn_AttachEndDclr" />
                                        <asp:PostBackTrigger ControlID="Lnk_RmvEndDclrts" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login">
                                <legend>Representative for Sampling </legend>
                                <table id="Table3" runat="server" cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr>
                                        <td style="margin-left: 5px;" align="left">
                                            <%-- <asp:UpdatePanel ID="UpdatePanel6" runat="server" RenderMode="Inline">
                                                            <ContentTemplate>--%>
                                            <asp:GridView ID="GVCHARepresentative" runat="server" Width="100%" AutoGenerateColumns="False"
                                                ShowFooter="True" CssClass="mGrid1" OnRowCommand="GVCHARepresentative_RowCommand"
                                                OnRowDataBound="GVCHARepresentative_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblName" Text='<%#Eval("NM") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox ID="txtRepName" MaxLength="50" Width="150px" AutoPostBack="false" ToolTip="Please enter here the name of representative for sampling"
                                                                Font-Bold="true" runat="server"></asp:TextBox><span style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtRepName"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Name of representative">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal52" runat="server"
                                                                ControlToValidate="txtRepName" ErrorMessage="Name" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal35" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txtRepName" ErrorMessage="Name Field should only have alphabets."
                                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Designation">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRepDesignamtion" Text='<%#Eval("DE") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox ID="txtRepDesignation" Width="150px" runat="server" ToolTip="Please enter here the designation of representative"
                                                                Font-Bold="true" MaxLength="40"></asp:TextBox><span style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender141" runat="server" TargetControlID="txtRepDesignation"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                                ControlToValidate="txtRepDesignation" ErrorMessage="Designation." Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal366" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txtRepDesignation" ErrorMessage="Designation Field should only have alphabets."
                                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Address">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAddress" Text='<%#Eval("AD") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox ID="txtRepAddress" MaxLength="100" runat="server" TextMode="MultiLine"
                                                                Font-Bold="true" Width="150px" ToolTip="Please enter here the address of representative"></asp:TextBox><span
                                                                    style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender142" runat="server" TargetControlID="txtRepAddress"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Address">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                                ControlToValidate="txtRepAddress" ErrorMessage="Address." Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mobile No.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRepMobile" Text='<%#Eval("MB") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox ID="txtRepMobile" Width="150px" runat="server" MaxLength="10" onkeypress="return isNumberKey(event);"
                                                                Font-Bold="true" ToolTip="Please enter here the mobile number of representative"></asp:TextBox><span
                                                                    style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtRepMobile"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="9999999999">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal31" runat="server"
                                                                ErrorMessage="Mobile number." Display="Dynamic" ControlToValidate="txtRepMobile"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txtRepMobile" ErrorMessage="Mobile No. should be 10 numeric digits."
                                                                Display="Dynamic" ValidationExpression="\d{10}" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Photo ID Proof" ItemStyle-Width="200">
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="hypView" NavigateUrl='<%#Eval("ID")%>' runat="server" Font-Size="X-Small"
                                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">View Photo ID Proof</asp:HyperLink>
                                                            <asp:HiddenField ID="idProof" Value='<%#Eval("ID")%>' runat="server" />
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <input type="file" id="fuPhotoIDProof" runat="server" width="150px" /><span style="color: Red; font-size: x-small;">*</span><br />
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal360" runat="server"
                                                                ControlToValidate="fuPhotoIDProof" ErrorMessage="Photo ID Proof." Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="fuPhotoIDProof"
                                                                Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf, gif, png, jpg, bmp, tif and jpeg files can be uploaded."
                                                                ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF|.BMP|.bmp|.tif|.TIF)$"
                                                                ValidationGroup="RCMCBank" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                ToolTip="Click here to DELETE this authorized person" OnClientClick="return confirm('Are you sure you want Delete?')"
                                                                CommandArgument='<%#Eval("NM")%>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Button CssClass="button" ID="btnAOpersonAdd" ValidationGroup="RCMCBank" runat="server"
                                                                OnClick="btnCHARepAdd_Click" Text=" Add " />
                                                            <asp:ValidationSummary ID="ValidationSummary23" ValidationGroup="RCMCBank" runat="server"
                                                                HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False" />
                                                        </FooterTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <%-- </ContentTemplate>
                                                            <Triggers>
                                                                <asp:PostBackTrigger ControlID="ctl00$ContentPlaceHolderMain$GVCHARepresentative$ctl03$btnAOpersonAdd" />
                                                                <asp:PostBackTrigger ControlID="GVCHARepresentative" />
                                                            </Triggers>
                                                        </asp:UpdatePanel> --%>
                                            <div style="text-align: right">
                                                <asp:Label ID="lblCHARepresentative" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset5" class="login">
                                <legend>Preferred Date & Time for Sampling</legend>
                                <table id="Table2" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
                                    <tr>
                                        <td style="border: 1px solid #C0C0C0; width: 25%; margin-left: 5px; padding-left: 5px; font-weight: bold; text-align: left;"
                                            align="left">Preferred Date of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; text-align: left;"
                                            align="left">
                                            <asp:TextBox ID="txtPrefferedDate" Width="99%" onkeypress="return false;" onpaste="return false;"
                                                onkeydown="return false;" Font-Bold="true" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtPrefferedDate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtPrefferedDate">
                                            </cc1:CalendarExtender>
                                            <%--<asp:Label ID="lblErrPrefDate" runat="server" ForeColor="Red"></asp:Label>--%><br />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtPrefferedDate"
                                                            ValidationGroup="Common" runat="server" ErrorMessage="Enter Preferred Date for Sampling."
                                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; text-align: left; font-weight: bold; padding-left: 5px"
                                            align="left">Preferred Time of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; text-align: left;"
                                            align="left">
                                            <asp:DropDownList ID="drpTimegap" Font-Bold="true" Width="100%" runat="server" ToolTip="Select Preferred Time for Sampling"
                                                emptytext="Select Preffred Time...">
                                                <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="12:00 AM to 01:00 AM" Value="12:00 AM to 01:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="01:00 AM to 02:00 AM" Value="01:00 AM to 02:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="02:00 AM to 03:00 AM" Value="02:00 AM to 03:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="03:00 AM to 04:00 AM" Value="03:00 AM to 04:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="04:00 AM to 05:00 AM" Value="04:00 AM to 05:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="05:00 AM to 06:00 AM" Value="05:00 AM to 06:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="06:00 AM to 07:00 AM" Value="06:00 AM to 07:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="07:00 AM to 08:00 AM" Value="07:00 AM to 08:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="08:00 AM to 09:00 AM" Value="08:00 AM to 09:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="09:00 AM to 10:00 AM" Value="09:00 AM to 10:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="10:00 AM to 11:00 AM" Value="10:00 AM to 11:00 AM"></asp:ListItem>
                                                <asp:ListItem Text="11:00 AM to 12:00 PM" Value="11:00 AM to 12:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="12:00 PM to 01:00 PM" Value="12:00 PM to 01:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="01:00 PM to 02:00 PM" Value="01:00 PM to 02:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="02:00 PM to 03:00 PM" Value="02:00 PM to 03:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="03:00 PM to 04:00 PM" Value="03:00 PM to 04:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="04:00 PM to 05:00 PM" Value="04:00 PM to 05:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="05:00 PM to 06:00 PM" Value="05:00 PM to 06:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="06:00 PM to 07:00 PM" Value="06:00 PM to 07:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="07:00 PM to 08:00 PM" Value="07:00 PM to 08:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="08:00 PM to 09:00 PM" Value="08:00 PM to 09:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="09:00 PM to 10:00 PM" Value="09:00 PM to 10:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="10:00 PM to 11:00 PM" Value="10:00 PM to 11:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="11:00 PM to 12:00 AM" Value="11:00 PM to 12:00 AM"></asp:ListItem>
                                            </asp:DropDownList>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ControlToValidate="drpTimegap"
                                                            ValidationGroup="Common" runat="server" ErrorMessage="Select Preferred Time for Sampling."
                                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset6" class="login">
                                <legend>Documents Details</legend>
                                <%--<table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
              Documents Details</legend>--%>
                                <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
                                    <tr>
                                        <td style="margin-left: 5px;" align="left">
                                            <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                                OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                                                <Columns>
                                                    <asp:BoundField HeaderText="ID" DataField="DocID" HeaderStyle-Width="5%" ItemStyle-HorizontalAlign="Center" />
                                                    <%-- <asp:BoundField HeaderText="Documents" DataField="DocName" />--%>
                                                    <asp:TemplateField HeaderText="Documents">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDocName" runat="server" Text='<%#Bind("DocName") %>' CssClass="Cname"></asp:Label>
                                                            <asp:Label runat="server" ID="lbl_Type" Font-Bold="true" Font-Names="tahoma" Font-Size="4.5pt"></asp:Label>
                                                            <asp:Label ID="lblCompMsg" runat="server" Width="2px" Visible="false" Style="font-weight: bold; color: Red;"
                                                                Text="*"></asp:Label>
                                                            <br />
                                                            <%-- <asp:HyperLink ID="hypComDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                            Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">Select Documnet from Briefcase</asp:HyperLink>--%>
                                                            <asp:LinkButton ID="lnkComDoc" Font-Size="X-Small" Font-Names="tahoma" Visible="false"
                                                                ForeColor="#3B5998" Font-Bold="True" runat="server" OnClick="lnkComDoc_Click">Select Documnet from Briefcase</asp:LinkButton>
                                                            <asp:HyperLink ID="HypDocFormate" runat="server" Font-Size="10px" Font-Names="tahoma"
                                                                Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">(click here to download format)</asp:HyperLink>
                                                            <asp:HiddenField ID="hdnDocUrl" runat="server" Value='<%#Bind("DocPath")%>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                        <ItemStyle Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click1">View Document</asp:LinkButton>
                                                            <%--<div visible="false">--%>
                                                            <asp:LinkButton ID="lnk_removeFile" runat="server" Text="Remove File" Visible="false"
                                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                OnClick="lnk_removeFile_Click" OnClientClick="javascript:return GetAlert()"></asp:LinkButton>
                                                            <%--  <asp:HyperLink ID="hypComDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                                Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">Select Documnet from Briefcase</asp:HyperLink>--%>
                                                            <%--  </div>--%>
                                                            <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Attachment(s)">
                                                        <ItemTemplate>
                                                            <input id="inpFile" title="File size should not Exceed than 8 MB" runat="server"
                                                                type="file" size="45" onkeypress="return false;" onpaste="return false;" />&nbsp;
                                                                        <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="70px"
                                                                            OnClick="btnAttach1_Click" ToolTip=" File size should not Exceed than 8 MB" /><br />
                                                            <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                                ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                                ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                            <asp:Label ID="lblErrDocument" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                                            <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFile"
                                                                CssClass="Error" Display="Dynamic" ErrorMessage="Please select file."
                                                                ValidationGroup="gp2"></asp:RequiredFieldValidator>
                                                            <%--Added by nandan rai date (16/01/2016) for add astric--%>
                                                            <asp:Label ID="Lbl_DocIdC" runat="server" Text='<%#Bind("DocID")%>' CssClass="Docid" Style="display: none;"></asp:Label>
                                                            <%--End Nandan --%>
                                                            <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocID")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnDocName" runat="server" Value='<%#Bind("DocName")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnUpFlag" runat="server" Value='<%#Bind("UPLOADFlag")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnCommonDoc" runat="server" Value='<%#Bind("CommonDocument")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnTempDoc" runat="server" Value='<%#Bind("tempDoc")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnTotComDoc" runat="server" Value='<%#Bind("TotComDoc")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnComDocFile" runat="server" Value='<%#Bind("comDocFile")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnFileUploadDt" runat="server" Value='<%#Bind("UploadedOn") %>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <%--PREVIOUS GRIDVIEW--%>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <%--<tr id="TR_gridUpload" runat="server" visible="false">
                                    <td colspan="4" align="center">
                                        <span style="color: Red; font-size: x-small;">Please Select Name to Upload.</span>
                                    </td>
                                </tr>--%>
                    <tr>
                        <td>
                            <span style="font-weight: bold; color: red; font-size: 10pt;">** More than one document can be attached in all supporting document.</span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="font-weight: bold; color: Black; font-size: 7pt;">** (C) denotes common
                                            document, (N) denotes normal consignment specific document.&nbsp; </span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                <asp:Label ID="lblAppMsg" runat="server" Width="100%"></asp:Label>
                            </div>
                            <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="false"
                                DisplayMode="BulletList" ShowSummary="true" ValidationGroup="BA" CssClass="Error"
                                Visible="true" />
                            <asp:ValidationSummary ID="ValidationSummary3" runat="server" ShowMessageBox="false"
                                DisplayMode="BulletList" ShowSummary="true" ValidationGroup="GA" CssClass="Error"
                                Visible="true" />
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="false"
                                DisplayMode="BulletList" ShowSummary="true" ValidationGroup="Common" CssClass="Error"
                                Visible="true" />
                            <%--<asp:Label ID="lblAppMsg" runat="server" ForeColor="Red"></asp:Label>--%>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <table id="tblMsg" runat="server" visible="false" width="100%">
                                <tr id="trRej" runat="server">
                                    <td align="center">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <asp:Button CssClass="button" ID="Btn_SaveDraft" runat="server" Text="Save as Draft"
                                ValidationGroup="Common" Width="140px" OnClick="Btn_SaveDraft_Click"></asp:Button>
                            &nbsp;
                                        <asp:Button CssClass="button" ID="btnSubmitApplication" CausesValidation="false" runat="server" OnClick="btnSubmitApplication_Click"
                                            Text="Submit Application" ValidationGroup="Common" Width="140px"></asp:Button>
                            <%-- <asp:Button CssClass="button"  ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click"
                                CssClass="button" Text="Next" ValidationGroup="Common" />--%>
                                        &nbsp;
                                        <asp:Panel ID="PanelModal1" Height="230px" runat="server" Style="cursor: move; background-color: #DDDDDD; border: solid 1px Gray; color: Black; display: none; overflow: auto;">
                                            <table width="590" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <center>
                                                            <b style="color: red; font-size: small">Note</b>
                                                        </center>
                                                        &nbsp; 1. It is hereby clarified that H.S.Code is only a code given for identification
                                                        of the product/chemical<br />
                                                        &nbsp; &nbsp; &nbsp; and it is not necessary that it is approved product/chemical
                                                        as per FSS Act 2006.
                                                        <br />
                                                        &nbsp; 2. Please see the relevant provisions of FSS Act for confirming if product
                                                        is already approved or is a<br />
                                                        &nbsp; &nbsp; &nbsp; new product. In case it is a new product it will require product
                                                        approval sanction under FSS
                                                        <br />
                                                        &nbsp; &nbsp; &nbsp; Regulations.
                                                        <br />
                                                        &nbsp; 3. A separate application for new product approval <b>must</b> be duly submitted
                                                        to the Director (PA)
                                                        <br />
                                                        &nbsp; &nbsp; &nbsp;FSSAI, New Delhi.
                                                        <br />
                                                        <br />
                                                        <center>
                                                            <b>To facilitate a temporary approval of the product (Terms & Conditions Apply), Do
                                                                you wish to proceed ?</b></center>
                                                    </td>
                                                </tr>
                                                <tr style="height: 30px;">
                                                    <td align="center">
                                                        <asp:Button CssClass="button" ID="BtnGo" runat="server" Text="Yes" OnClick="BtnGo_Click"></asp:Button>
                                                        &nbsp;<asp:Button CssClass="button" ID="BtnClose" runat="server" Text="No" OnClick="BtnClose_Click"></asp:Button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                            <cc1:ModalPopupExtender ID="MP_HSCode_Confirmation" runat="server" TargetControlID="PanelModal1"
                                PopupControlID="PanelModal1" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                            <asp:Button CssClass="button" ID="btn_cncl" runat="server" Text="Cancel" OnClick="btn_cncl_Click"
                                Width="90px"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <%-- <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>--%>
                    <asp:Panel ID="PanelModal" Height="400px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 800px;">
                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                ImageUrl="~/Images/error.png" ToolTip="Click here to close" />
                        </div>
                        <table width="800px" border="1" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;Document Details
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                        <tr>
                                            <td style="border-style: solid none none none; border-width: 1px; width: 100%; border-color: #838B8B">
                                                <asp:GridView ID="gridListofDoc" runat="server" AutoGenerateColumns="false" Width="100%"
                                                    CssClass="mGrid1" OnRowDataBound="gridListofDoc_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sl.No." ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                                <asp:Label ID="lblCheck" ForeColor="Red" runat="server" Text="Attached" Visible="false"
                                                                    Style="text-decoration: blink"></asp:Label>
                                                                <asp:HiddenField ID="hdnDocNm" runat="server" Value='<%#Bind("DocName")%>' />
                                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("docFile")%>' />
                                                                <asp:HiddenField ID="hdnUploadedDoc" runat="server" Value='<%#Bind("uploadedDoc") %>' />
                                                                <asp:HiddenField ID="hdnDocId" runat="server" Value='<%#Bind("DocID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Document Name" DataField="DocName" />
                                                        <asp:BoundField HeaderText="Uploaded On" DataField="uploadOn" />
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                            <ItemTemplate>
                                                                <asp:HyperLink ID="hypView" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View" NavigateUrl='<%# Eval("documentPath")%>'></asp:HyperLink>
                                                                <%-- <asp:LinkButton ID="linkView" runat="server" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View"></asp:LinkButton>--%>
                                                                ||<asp:LinkButton ID="linkAttach" runat="server" Text="Attach" Font-Size="X-Small"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" ToolTip="Click here to attach the document"
                                                                    OnClick="linkAttach_Click"></asp:LinkButton><asp:LinkButton ID="linkRemove" runat="server"
                                                                        Text="Remove" Font-Size="X-Small" Visible="false" Font-Names="tahoma" ForeColor="#3B5998"
                                                                        OnClick="linkRemove_Click" Font-Bold="True" ToolTip="Click here to Remove the Document"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <RowStyle Wrap="true" BackColor="#F7F6F3" ForeColor="#333333" />
                                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#284775" CssClass="pgr" ForeColor="White" HorizontalAlign="Center" />
                                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                    <EditRowStyle BackColor="#999999" />
                                                    <AlternatingRowStyle BackColor="White" CssClass="alt1" ForeColor="#284775" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                        <tr>
                                            <td style="border-style: solid none none none; border-width: 1px; width: 100%; border-color: #838B8B">
                                                <asp:HiddenField ID="hdnRefNo" runat="server" />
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
                    <%--  </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

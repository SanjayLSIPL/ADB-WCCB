<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" MaintainScrollPositionOnPostback="true" CodeFile="NewApplication.aspx.cs"
    Inherits="CHA_NewApplication" EnableViewStateMac="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagName="Details" TagPrefix="CHA" Src="~/UserControl/CHA_IMP_Details.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>
    
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>

    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/themes/base/jquery-ui.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/jquery-ui.min.js"></script>

    <script language="javascript" type="text/javascript">

        window.onload = function () {

            if (document.getElementById("<%=ddlIsKacha.ClientID %>").value == "Y") {
                //alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);
                document.getElementById('astr').style.display = 'none';
                // document.getElementById('holdspan').style.display = 'block';
            }

            var chk = document.getElementById('ctl00_ContentMainINSIDE_chkblkoil');
            var trBOE = document.getElementById('ctl00_ContentMainINSIDE_trBOEDetailforBulk');
            var trBOEAttachFile = document.getElementById('ctl00_ContentMainINSIDE_trBOEAttachFile');
            var Hval = document.getElementById('ctl00_ContentMainINSIDE_hdnBOEAttach');
            if (Hval.value == 'Y') {
                trBOE.style.display = 'none';
                trBOEAttachFile.style.display = 'none';
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator9').enabled = false;
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator10').enabled = false;
                //document.getElementById('ctl00_ContentMainINSIDE_rfvinpFileBOE').enabled = false;

            }
            else {
                trBOE.style.display = '';
                trBOEAttachFile.style.display = '';
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator9').enabled = true;
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator10').enabled = true;
                //document.getElementById('ctl00_ContentMainINSIDE_rfvinpFileBOE').enabled = true;
            }


        }
        function ShowMyModalPopup(customerid) {
            var modal = document.getElementById("ctl00_ContentPlaceHolderMain_MP_HSCode_Confirmation");
            modal.show();
        }

        function Hide() {
            var A = document.getElementById("ctl00$ContentPlaceHolderMain$MP_HSCode_Confirmation");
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


        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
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
                        alert("Bill Of Entry Num. Exist Please Try Another One.");
                        document.getElementById("<%=txtBOEGA.ClientID %>").value = "";
                        document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                    }
                }
            });
        }


        function CheckBOEForBulk() {
            var txtval = document.getElementById("<%=txtBOE.ClientID %>").value;
            $.ajax({
                type: "POST",
                url: "NewApplication.aspx/CheckBOE",
                //data: "{strBOE :'" + txtval + "'}",
                data: JSON.stringify({ strBOE: txtval }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == true) {
                        alert("Bill Of Entry Num. Exist Please Try Another One.");
                        document.getElementById("<%=txtBOE.ClientID %>").value = "";
                                     document.getElementById("<%=txtBOE.ClientID %>").focus();
                                 }
                             }
                         });
                     }

                     function ValidateManfDate(source, arguments) {
                         // if (Page_ClientValidate()) {
                         var IGMDate = document.getElementById("<%=txtIGMDate.ClientID %>").value;
            var ManfDate = document.getElementById("<%=txtManfDate.ClientID %>").value;
            // var ManfDateBA = document.getElementById("<%=txtManfDateBA.ClientID %>").value;
            //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
            alert(IGMDate + '/' + ManfDate);
            if (IGMDate != "" && ManfDate != "") {

                var date = IGMDate.substring(0, 2);
                var month = IGMDate.substring(3, 5);
                var year = IGMDate.substring(6, 10);


                var date1 = ManfDate.substring(0, 2);
                var month1 = ManfDate.substring(3, 5);
                var year1 = ManfDate.substring(6, 10);

                var IGMDate1 = new Date(year, month - 1, date);
                var ManfDate1 = new Date(year1, month1 - 1, date1);
                //alert(IGMDate1 + "---------" + IGMDate1);
                //Get The Currenct Date JS---var today = new Date();
                if (IGMDate1 < ManfDate1) {
                    alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                    arguments.IsValid = false;
                    // return false;
                }
                else {

                    arguments.IsValid = true;
                    //return true;
                }
            }
            // }

        }
        function AlertWithoutBOE(thisValue) {

            var chk = document.getElementById('ctl00_ContentMainINSIDE_chkblkoil');
            var trBOE = document.getElementById('ctl00_ContentMainINSIDE_trBOEDetailforBulk');
            var trBOEAttachFile = document.getElementById('ctl00_ContentMainINSIDE_trBOEAttachFile');
            var hdnBOE = document.getElementById('ctl00_ContentMainINSIDE_hdnBOEAttach');

            if (thisValue.value == "Y" || chk.checked) {
                alert('You have to update Bill of Entry details of the consignment after scrutiny to get NOC.');
                trBOE.style.display = 'none';
                trBOEAttachFile.style.display = 'none';
                document.getElementById("<%=hdnBOEAttach.ClientID %>").value = "Y";

                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator9').enabled = false;
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator10').enabled = false;
                document.getElementById('ctl00_ContentMainINSIDE_rfvinpFileBOE').enabled = false;

            }
            else {
                trBOE.style.display = '';
                trBOEAttachFile.style.display = '';
                hdnBOE.value = 'N';

                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator9').enabled = true;
                document.getElementById('ctl00_ContentMainINSIDE_RequiredFieldValidator10').enabled = true;
                document.getElementById('ctl00_ContentMainINSIDE_rfvinpFileBOE').enabled = true;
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


                //=============  New Add date (17/02/2016)
                $('[Id$=txtManDetails]').autocomplete({

                    source: function (request, response) {
                        $.ajax({
                            type: "Post",
                            contentType: "application/json; charset=utf-8",
                            url: "NewApplication.aspx/GetAutoCompleteData",
                            data: "{'CountryCode':'" + CountryCodeBA + "','ManufacturerName':'" + $('[Id$=txtManDetails]').val() + "'}",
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


                var CountryCode = "";
                if ($('[Id$=DDL_COPMGA]').val() != '0') {
                    CountryCode = $('[Id$=DDL_COPMGA]').val();
                }
                else {
                    CountryCode = "";
                }

                if ($('[Id$=DDL_COPM]').val() != '0') {
                    CountryCodeBA = $('[Id$=DDL_COPM]').val();
                }
                else {
                    CountryCodeBA = "";
                }

                var CountryCodeBA = "";
                $('[Id$=DDL_COPMGA]').change(function () {
                    debugger;
                    if ($('[Id$=DDL_COPMGA]').val() != '0') {
                        CountryCode = $('[Id$=DDL_COPMGA]').val();
                    }
                    else {
                        CountryCode = "";
                    }
                });

                $('[Id$=DDL_COPM]').change(function () {
                    debugger;
                    if ($('[Id$=DDL_COPM]').val() != '0') {
                        CountryCodeBA = $('[Id$=DDL_COPM]').val();
                    }
                    else {
                        CountryCodeBA = "";
                    }
                });

                $('[Id$=txtManufacturer]').autocomplete({

                    source: function (request, response) {
                        $.ajax({
                            type: "Post",
                            contentType: "application/json; charset=utf-8",
                            url: "NewApplication.aspx/GetAutoCompleteData",
                            data: "{'CountryCode':'" + CountryCode + "','ManufacturerName':'" + $('[Id$=txtManufacturer]').val() + "'}",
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
                //*******************End****************************************//
                //  Added By Nandan Rai date (12/04/2016)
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
                    //   End Nandan Rai
                });
                // End Nandan Rai

                // Added By Nandan Rai date(27/05/2016) for month and yaer from dropdown list
                $('.addimp').click(function () {
                    var isvalidate = false;
                    isvalidate = Page_ClientValidate("BA");
                    if (isvalidate == true) {
                        if ($('[id$=CheckBox5]').is(":not(:checked)") && $('[id$=CheckBox6]').is(":not(:checked)") && $('[ID$=txtBBDateBA]').val() == "dd/MM/yyyy") {
                            alert('Please enter Best Before  date.');
                            return false;
                        }
                        if ($('[id$=CheckBox5]').is(':checked')) {
                            if ($('[Id$=DdlBulkBBTMotnh]').val() == "" && $('[id$=DdlBulkBBTYear]').val() == "") {
                                alert('Please select Best before month and year');
                                return false;
                            }
                        }

                        if ($('[id$=DdlBulkBBTMotnh]').val() != "") {
                            if ($('[Id$=DdlBulkBBTYear]').val() == "") {
                                alert('Please select Best before Year');
                                return false;
                            }
                        }
                        if ($('[id$=DdlBulkBBTYear]').val() != "") {
                            if ($('[Id$=DdlBulkBBTMotnh]').val() == "") {
                                alert('Please select Best before Month');
                                return false;
                            }
                        }

                        if ($('[id$=CheckBox7]').is(":not(:checked)") && $('[id$=CheckBox8]').is(":not(:checked)") && $('[ID$=txtManfDateBA]').val() == "dd/MM/yyyy") {
                            alert('Please enter manufacturing  date.');
                            return false;
                        }
                        if ($('[id$=CheckBox7]').is(':checked')) {
                            if ($('[Id$=DdlBlkMnfMonth]').val() == "" && $('[id$=DdlBlkMnfYear]').val() == "") {
                                alert('Please select manufacturing month and year');
                                return false;
                            }
                        }

                        if ($('[id$=DdlBlkMnfMonth]').val() != "") {
                            if ($('[Id$=DdlBlkMnfYear]').val() == "") {
                                alert('Please select manufacturing Year');
                                return false;
                            }
                        }
                        if ($('[id$=DdlBlkMnfYear]').val() != "") {
                            if ($('[Id$=DdlBlkMnfMonth]').val() == "") {
                                alert('Please select manufacturing Month');
                                return false;
                            }
                        }
                        var month = $('[Id$=DdlBlkMnfMonth]').val();
                        var monthBest = $('[Id$=DdlBulkBBTMotnh]').val();
                        if (typeof monthBest != 'undefined') {
                            if ($('[Id$=DdlBulkBBTMotnh]').val() != "" && $('[Id$=DdlBulkBBTYear]').val() != "") {
                                monthdate = $('[id$=DdlBulkBBTMotnh]').val();
                                var currentYeardate = (new Date).getFullYear();
                                var currentMonthdate = (new Date).getMonth() + 1;
                                Yeardate = $('[Id$=DdlBulkBBTYear]').val();
                                if (monthdate < currentMonthdate && Yeardate == currentYeardate) {
                                    alert('You can not select Best before past month');
                                    $('[id$=DdlBulkBBTMotnh]').val(currentMonthdate);
                                    return false;
                                }
                            }
                        }

                        if (typeof month != 'undefined') {
                            if ($('[Id$=DdlBlkMnfMonth]').val() != "" && $('[Id$=DdlBlkMnfYear]').val() != "") {
                                monthdate = $('[id$=DdlBlkMnfMonth]').val();
                                var currentYeardate = (new Date).getFullYear();
                                var currentMonthdate = (new Date).getMonth() + 1;
                                Yeardate = $('[Id$=DdlBlkMnfYear]').val();
                                if (monthdate > currentMonthdate && Yeardate == currentYeardate) {
                                    alert('You can not select manufacturing future month');
                                    $('[id$=DdlBlkMnfMonth]').val(currentMonthdate);
                                    return false;
                                }
                            }
                        }
                    }
                    return isvalidate;
                });
                //  End Nandan Rai
            });

        }

    </script>
    <%--end nandan rai --%>
    <style>
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <style>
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
    <table width="100%" cellpadding="0" cellspacing="0">
        <%--<tr>
            <td>
                <fieldset runat="server" id="Fieldset7" class="login">
                    <legend>Custom House Agent's Details</legend>
                    <CHA:Details ID="CHA" runat="server" />
                </fieldset>
            </td>
        </tr>--%>
        <tr>
            <td id="td_Radio" runat="server" colspan="4" align="center" style="border-style: solid solid solid solid; border-width: 1px; font-weight: bold; width: 100%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: center; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                valign="middle">
                <asp:Label ID="Label2" runat="server" Text="Import Type : "></asp:Label>&nbsp;<font
                    size="1" color="red">*</font>
                <asp:RadioButton ID="rbtn_Regular" Checked="true" AutoPostBack="true" GroupName="1"
                    Width="250px" Text="Regular or Containerized (FCL) Import" runat="server" OnCheckedChanged="rbtn_Regular_CheckedChanged"
                    EnableViewState="true" />
                <asp:RadioButton ID="rbtn_Bulk" AutoPostBack="true" GroupName="1" Width="150px" Text="Bulk Import"
                    runat="server" OnCheckedChanged="rbtn_Bulk_CheckedChanged" EnableViewState="true" />
                <asp:RadioButton ID="rbtn_Partial" AutoPostBack="true" GroupName="1" Width="180px"
                    Text="Partial or LCL Import" runat="server" OnCheckedChanged="rbtn_Partial_CheckedChanged"
                    EnableViewState="true" />
                <asp:RadioButton ID="rbtn_ReImp" AutoPostBack="true" GroupName="1" Width="180px"
                    Text="Re-Import" runat="server" OnCheckedChanged="rbtn_ReImp_CheckedChanged"
                    EnableViewState="true" />
                &nbsp;
                <br />
            </td>
        </tr>


        <%--Added By Vaseem Ahamad On 13-12-2013--%>
        <tr id="triskachabi" runat="server" visible="false">
            <td id="td_IsKachabi" runat="server" colspan="4" align="left" style="border-style: solid solid solid solid; width: 100%; border-width: 1px; font-weight: bold; padding-left: 71px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: left; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                valign="middle" class="auto-style1">
                <asp:Label ID="Label11" runat="server" Text="Kacha BOE : "></asp:Label>&nbsp;&nbsp;&nbsp;
                      <asp:DropDownList ID="ddlIsKacha" runat="server" onchange="return AlertClearification(this);">
                          <asp:ListItem Selected="True" Text="NO" Value="N"></asp:ListItem>
                          <asp:ListItem Text="YES" Value="Y"></asp:ListItem>
                      </asp:DropDownList>
            </td>
        </tr>


        <%--End--%>

        <%--Added By Bhanu to Bulkoil--%>
        <tr id="TrBulkOil" runat="server" visible="false">
            <td colspan="4" align="center" style="border-style: solid solid solid solid; width: 100%; border-width: 1px; font-weight: bold; padding-left: 71px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: left; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                valign="middle">
                <table cellpadding="2" cellspacing="5">
                    <tr>
                        <td style="font-family: tahoma; font-weight: bold;">
                            <asp:CheckBox ID="chkblkoil" runat="server" AutoPostBack="true" OnCheckedChanged="chkblkoil_CheckedChanged" onchange="return AlertWithoutBOE(this);" />
                        </td>
                        <td>Apply without Bill of Entry
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <%--End--%>
        <tr>
            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px; font-weight: bold; width: 100%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; text-align: center; background-color: #F7F7F7; color: #4A4747; font-weight: bold;"
                valign="middle">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="font-family: tahoma; font-weight: bold; text-align: center; padding-left: 5px">Selected Import Type is
                            <asp:Label ID="lblImpType" runat="server"></asp:Label><asp:HiddenField runat="server"
                                ID="Hdn_RefNo" Value="" Visible="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset runat="server" id="FD1" class="login">
                    <legend>Consignment Basic Details</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr id="tRReImport" runat="server">
                            <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                width="25%">Purpose of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                width="25%">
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
                                <%-- <asp:TextBox ID="txtReImportPurpose" TextMode="MultiLine" runat="server" Width="99%"
                                    MaxLength="1000" Font-Bold="true"></asp:TextBox>
                                     <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender32" runat="server" TargetControlID="txtReImportPurpose"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Purpose of Re-Import">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RequiredFieldValidator ID="ReqPurReImport" runat="server" ControlToValidate="txtReImportPurpose"
                                    Display="Dynamic" ErrorMessage="Enter Purpose of Re-Import" ValidationGroup="Common"
                                    CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>
                            <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;"
                                width="25%">Reason of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                width="25%">
                                <asp:TextBox ID="txtReImportRsn" TextMode="MultiLine" runat="server" MaxLength="1000"
                                    Width="99%" Font-Bold="true"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender33" runat="server" TargetControlID="txtReImportRsn"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Reason of Re-Import">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RequiredFieldValidator ID="ReqRsnReImport" runat="server" ControlToValidate="txtReImportRsn"
                                    Display="Dynamic" ErrorMessage="Enter Reason of Re-Import" ValidationGroup="Common"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-color: #C0C0C0; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-style: solid; border-width: 1px;">Gateway IGM Number&nbsp;<span id="astr"><font size="1" color="red">*</font></span>
                            </td>
                            <td align="left" style="border-width: 1px; border-style: solid solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:TextBox CssClass="textEntry" ID="txtIGMNo" runat="server" MaxLength="7" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtIGMNo"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 9999999">
                                </cc1:TextBoxWatermarkExtender>
                                <br />
                                <asp:RequiredFieldValidator ID="reqField8" runat="server" ControlToValidate="txtIGMNo"
                                    Display="Dynamic" ErrorMessage="Enter Gateway IGM No." ValidationGroup="Common"
                                    Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Port of Entry&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-width: 1px; border-style: solid solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                align="left" valign="middle">
                                <asp:DropDownList ID="drpdwn_PortofEntry" Mode="ComboBox" EnableViewState="true"
                                    AutoPostBack="true" OnSelectedIndexChanged="Port_Change" Width="100%" runat="server"
                                    Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="reqField10" runat="server" ControlToValidate="drpdwn_PortofEntry"
                                    ErrorMessage="Select Port of Entry." InitialValue="0" ValidationGroup="Common"
                                    Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Consignment Description
                            </td>
                            <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtConsDesc" TextMode="MultiLine" Width="98%"
                                    Height="98%" runat="server" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtConsDesc"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText=" Enter Product Type for example: Fruits (in case of Apples)">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Mode of Entry&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:DropDownList ID="drpdwn_ModeofEntry" EmptyText="Select mode of entry.." Width="100%"
                                    Height="100%" runat="server" Font-Bold="true" Font-Size="8pt">
                                    <asp:ListItem Value="0" Text="-Select-" />
                                    <asp:ListItem Value="Air" Text="Air" />
                                    <asp:ListItem Value="Land" Text="Land" />
                                    <asp:ListItem Value="Sea" Text="Sea" />
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="reqField11" runat="server" ControlToValidate="drpdwn_ModeofEntry"
                                    Display="Dynamic" ErrorMessage="Select Mode of Entry." InitialValue="0" ValidationGroup="Common"
                                    Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid none solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Exporting Country&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-width: 1px; border-style: none solid none none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList runat="server" ID="ddlSourceCountry" Width="100%" ToolTip="Please select exporting country"
                                    Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="reqField9" runat="server" ControlToValidate="ddlSourceCountry"
                                    ErrorMessage="Select Source Country." InitialValue="0" ValidationGroup="Common"
                                    Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:Label ID="lblErrImpSrcCntry" Visible="false" runat="server" ForeColor="Red"
                                    Width="60%" CssClass="Error"></asp:Label>
                            </td>
                            <td align="left" style="border-style: none solid none none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Transit Country
                            </td>
                            <td align="left" style="border-width: 1px; border-style: none solid none none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:ListBox runat="server" ID="lst_TransitCountry" MultiSelectionSeparator="/" SelectionMode="Multiple"
                                    ToolTip="Press hold Ctrl Key to Select Multiple Country" Width="100%" EmptyText="Select transit country..."
                                    Font-Bold="true" Font-Size="8pt"></asp:ListBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td align="left" height="20" style="border-style: solid; border-width: 1px; font-weight: bold; width: 25%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Import Purpose and Use&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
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
                                                <td id="tr_ImpPurHead" runat="server" align="left" style="border-style: solid solid solid none; border-width: 1px; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; padding-bottom: 10px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;" valign="top">
                                                    <asp:Label ID="lbl_ImpPurVal" runat="server" Text="Import Purpose" Visible="false"></asp:Label>
                                                    <br />

                                                    <asp:Label ID="lblCFS" runat="server" Text="CFSLocation"></asp:Label>&nbsp;
                                                    <asp:Label ID="lblcfsMark" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                                </td>
                                                <td id="tr_ImpPurVal" runat="server" align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; border-top-color: #C0C0C0; padding-bottom: 10px; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                                    valign="middle">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtImpDet" runat="server" MaxLength="50" TextMode="MultiLine"
                                                        Visible="false" Width="97%" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtImpDet"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Import Purpose.">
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
                                                        InitialValue="0" Display="Dynamic" ControlToValidate="drp_CFSMain" ErrorMessage="Select CFS Location."
                                                        Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" RenderMode="Inline">
                                    <ContentTemplate>
                                        <table width="100%" cellpadding="0" cellspacing="0" id="trImpDetail" runat="server">
                                            <tr>
                                                <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IE Code&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                    valign="middle">
                                                    <asp:TextBox CssClass="textEntry1" runat="server" ID="txtIECODEGA" Width="99%" AutoPostBack="true"
                                                        AutoCompleteType="None" OnTextChanged="txtIECODEGA_TextChanged" EmptyText="Select IE code"
                                                        MaxLength="10" Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);" />
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtIECODEGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 01234567">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="reqField1" runat="server" ValidationGroup="Common"
                                                        Display="Dynamic" ControlToValidate="txtIECODEGA" ErrorMessage="Enter IECODE."
                                                        Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <asp:Label ID="lblErrIECGA" runat="server" Text="Enter IECODE" Visible="false" Width="60%"
                                                        CssClass="Error"></asp:Label>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" EnableCaching="true"
                                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                                        CompletionListCssClass="autocomplete_completionListElement" CompletionInterval="10"
                                                        MinimumPrefixLength="1" ServiceMethod="GetCompletionListIECODE" ServicePath="http://localhost:60626/FICS-WCF/AutoComplete.asmx"
                                                        BehaviorID="AutoCompleteEx1" TargetControlID="txtIECODEGA">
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
                                var behavior = $find('AutoCompleteEx1');
                                if (!behavior._height) {
                                    var target = behavior.get_completionList();
                                    behavior._height = target.offsetHeight - 2;
                                    target.style.height = '0px';
                                }" />
                            
                            <%-- Expand from 0px to the appropriate size while fading in --%>
                            <Parallel Duration=".4">
                                <FadeIn />
                                <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx1')._height" />
                            </Parallel>
                        </Sequence>
                    </OnShow>
                    <OnHide>
                        <%-- Collapse down to 0px and fade out --%>
                        <Parallel Duration=".4">
                            <FadeOut />
                            <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx1')._height" EndValue="0" />
                        </Parallel>
                    </OnHide>
                                                        </Animations>
                                                    </cc1:AutoCompleteExtender>
                                                </td>
                                                <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Importer Name<%--&nbsp;<font size="1" color="red">*</font>--%></td>
                                                <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 30%"
                                                    valign="middle">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtNameThreeGA" runat="server" Width="99%"
                                                        MaxLength="50" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                    <%--   <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtNameThreeGA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Name (Min 3 letters)">
                                                    </cc1:TextBoxWatermarkExtender>--%>
                                                    <asp:Label ID="lblErrNameGA" runat="server" Width="99%" CssClass="Error" Text=""
                                                        Visible="false"></asp:Label><br />
                                                    <asp:RequiredFieldValidator ID="reqField4" runat="server" ValidationGroup="Common"
                                                        Display="Dynamic" ControlToValidate="txtNameThreeGA" ErrorMessage="Please Enter Importer Name "
                                                        Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    <asp:Label ID="lblImp" runat="server"></asp:Label>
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
                                                        Display="Dynamic" ErrorMessage="Enter Importer Address" ValidationGroup="Common"
                                                        CssClass="Error"></asp:RequiredFieldValidator>

                                                </td>
                                                <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;"></td>
                                                <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;"></td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr id="trBOEDetail" runat="server">
                            <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Bill of Entry No.&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOEGA" runat="server" MaxLength="7" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtBOEGA"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 1234567">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblErrBOEGA" runat="server" Width="60%" CssClass="Error" Text="Enter Bill of Entry."
                                    Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="reqField2" runat="server" ValidationGroup="Common"
                                    ControlToValidate="txtBOEGA" ErrorMessage="Enter Bill of Entry No." Width="60%"
                                    Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Common"
                                    runat="server" ControlToValidate="txtBOEGA" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                    Display="Dynamic" ValidationExpression="\d{7}" Width="60%" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                            <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOEDateGA" runat="server" onkeypress="return false;"
                                    onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtBOEDateGA"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBOEDateGA"
                                    OnClientDateSelectionChanged="checkDategreater">
                                </cc1:CalendarExtender>
                                <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trBOEAttach" runat="server">
                            <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Attach Bill of Entry&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:FileUpload ID="inpFileBOEGA" runat="server" Width="400px" title="File size should not Exceed than 8 MB" />&nbsp;
                                <asp:Button ID="btnAttachBOEGA" OnClick="btnAttach_Click" ValidationGroup="BOEGA"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 8 MB" />
                                &nbsp;
                                <asp:LinkButton ID="hypDoc" runat="server" Text="View Bill of Entry"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click"></asp:LinkButton>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="BOEGA"
                                    ControlToValidate="inpFileBOEGA" ErrorMessage="Select File(Bill of Entry) for Upload."
                                    Width="60%" CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileBOEGA"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trEOAttach" runat="server">
                            <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Attach Examination Order&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:FileUpload ID="inpFileEOGA" runat="server" Width="400px" title="File size should not Exceed than 8 MB" />&nbsp;
                                <asp:Button ID="btnAttachEOGA" OnClick="btnAttachEOGA_Click" ValidationGroup="EOGA"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 8 MB" />
                                <asp:LinkButton ID="hypDocEO" runat="server" Text="View Examination Order" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDocEO_Click"></asp:LinkButton>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteEOFile" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteEOFile_Click" CausesValidation="false"></asp:LinkButton>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ValidationGroup="EOGA"
                                    ControlToValidate="inpFileEOGA" ErrorMessage="Select File(Examination Order) for Upload."
                                    CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="inpFileEOGA"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="EOGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:Label ID="lblErrEOAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trEUBAttach" runat="server">
                            <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">End Usage Declaration&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:FileUpload ID="inpFileEUBGA" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                                <asp:Button ID="btnAttachEUBGA" OnClick="btnAttachEUBGA_Click" ValidationGroup="EOUGA"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" ToolTip="File size should not Exceed than 3 MB" />
                                <asp:HyperLink ID="hypDocEUB" Target="_blank" runat="server" Text="View End Usage Declaration"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteEUBFile" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteEUBFile_Click" CausesValidation="false"></asp:LinkButton>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator25" runat="server" ValidationGroup="EOUGA"
                                    ControlToValidate="inpFileEUBGA" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                    CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="inpFileEUBGA"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="EOUGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:Label ID="lblErrEUBAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trRejLetter" runat="server" visible="false">
                            <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Rejection Letter From The Exporting Country &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:FileUpload ID="fileRejLetter" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                                <asp:Button ID="btnAttachRejLtr" OnClick="btnAttachRejLtr_Click" ValidationGroup="REJLA"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" ToolTip="File size should not Exceed than 3 MB" />
                                <asp:HyperLink ID="hypRejLetter" Target="_blank" runat="server" Text="View Rejection Letter"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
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
                                <asp:Label ID="lblRejLtrMsg" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                <span style="color: Red;">*</span> <span style="color: Gray; font-weight: bold;">Maximum
                                    File upload size is 3 MB</span>
                            </td>
                        </tr>
                        <%--<tr id="trFileMsg" runat="server">
                            <td>
                            </td>
                            <td>
                                <span style="color: Red;">*</span> <span style="color: Gray; font-weight: bold;">Maximum
                                    File upload size is 3 MB</span>
                            </td>
                        </tr>--%>

                        <tr id="trSDDetails" runat="server" visible="false">
                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Storage Conditions&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                <asp:DropDownList runat="server" ID="DDL_StorageCondition" EmptyText="Select Storage Conditions..."
                                    Font-Bold="true" Font-Size="8pt" Width="100%">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" ControlToValidate="DDL_StorageCondition"
                                    ErrorMessage="Select Storage Condition." InitialValue="0" ValidationGroup="Common"
                                    Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:Label ID="lbl_ERSC" runat="server" ForeColor="Red" Width="60%" Text="Select Storage Condition."
                                    Visible="false" CssClass="Error"></asp:Label>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Country of Origin/Processing/Manufacturing&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList runat="server" ID="DDL_COPM" Width="100%" ToolTip="Please select country of Origin/Processing/Manufacturing"
                                    Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator30" runat="server" ControlToValidate="DDL_COPM"
                                    ErrorMessage="Select country of Origin/Processing/Manufacturing." InitialValue="0"
                                    ValidationGroup="Common" Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:Label ID="Label10" runat="server" Visible="false" ForeColor="Red" Width="60%"
                                    CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trPrdDetails" runat="server" visible="false">
                            <td colspan="4">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server" RenderMode="Inline">
                                    <ContentTemplate>
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">RITC/HS Code&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtHSCODE" runat="server" AutoPostBack="true"
                                                        MaxLength="8" OnTextChanged="txtHSCODE_TextChanged" Width="99%" Font-Bold="true"
                                                        Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtHSCODE"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 12345678">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <br />
                                                    <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="Common" runat="server"
                                                        ControlToValidate="txtHSCODE" ErrorMessage="RITC/HS Code should be 8 numeric digits."
                                                        Display="Dynamic" ValidationExpression="\d{8}" Width="210px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txtHSCODE"
                                                        ErrorMessage="Enter RITC/HS Code." ValidationGroup="Common" Width="60%" CssClass="Error"
                                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" BehaviorID="AutoCompleteEx3"
                                                        CompletionInterval="10" CompletionListCssClass="autocomplete_completionListElement"
                                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                                        EnableCaching="true" MinimumPrefixLength="1" ServiceMethod="GetCompletionListHSCODE"
                                                        ServicePath="http://localhost:60626/FICS-WCF/AutoComplete.asmx" TargetControlID="txtHSCODE">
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
                                var behavior = $find('AutoCompleteEx3');
                                if (!behavior._height) {
                                    var target = behavior.get_completionList();
                                    behavior._height = target.offsetHeight - 2;
                                    target.style.height = '0px';
                                }" />
                            
                            <%-- Expand from 0px to the appropriate size while fading in --%>
                            <Parallel Duration=".4">
                                <FadeIn />
                                <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx3')._height" />
                            </Parallel>
                        </Sequence>
                    </OnShow>
                    <OnHide>
                        <Parallel Duration=".4">
                            <FadeOut />
                            <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx3')._height" EndValue="0" />
                        </Parallel>
                    </OnHide>
                                                        </Animations>
                                                    </cc1:AutoCompleteExtender>
                                                </td>
                                                <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Product description as per Bill of Entry&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <asp:TextBox CssClass="textEntry1" ID="txtitmDesc" runat="server" MaxLength="200"
                                                        Width="99%" Font-Bold="true" Font-Size="8pt" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtitmDesc"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : Apples">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtitmDesc"
                                                        ErrorMessage="Enter Item Desc." ValidationGroup="Common" Width="60%" CssClass="Error"
                                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Manufacturing Date<asp:Label ID="lblBulkBOE0" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:CheckBox ID="CheckBox7" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox7_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> In Month And Year</span>
                                                    <asp:CheckBox ID="CheckBox8" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox8_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> Not Available</span><br />
                                                    <%--End Nandan Rai--%>
                                                    <asp:TextBox CssClass="textEntry1" ID="txtManfDateBA" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="10pt"></asp:TextBox>
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:DropDownList ID="DdlBlkMnfMonth" runat="server" Visible="false">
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
                                                    <asp:DropDownList ID="DdlBlkMnfYear" runat="server" Visible="false">
                                                    </asp:DropDownList>
                                                    <%--End Nandan Rai--%>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender34" runat="server" TargetControlID="txtManfDateBA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <cc1:CalendarExtender ID="CalendarExtender4" runat="server" Format="dd/MM/yyyy" TargetControlID="txtManfDateBA"
                                                        OnClientDateSelectionChanged="checkDategreater">
                                                    </cc1:CalendarExtender>
                                                    <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtManfDateBA" ErrorMessage="Enter Manufacturing Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>
                                                <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Best Before Date<asp:Label ID="lblBulkBOE1" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                                </td>
                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:CheckBox ID="CheckBox5" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox5_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;"> In Month And Year</span>
                                                    <asp:CheckBox ID="CheckBox6" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox6_CheckedChanged" /><span style="font-size: 8pt; font-weight: bold; color: blue;">  Not Available</span><br />
                                                    <%--End Nandan Rai--%>
                                                    <asp:TextBox CssClass="textEntry1" ID="txtBBDateBA" runat="server" onkeypress="return false;"
                                                        onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                        Font-Bold="true" Font-Size="10pt"></asp:TextBox>
                                                    <%--Added By Nandan Rai date(24/05/2016) month date --%>
                                                    <asp:DropDownList ID="DdlBulkBBTMotnh" runat="server" Visible="false">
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
                                                    <asp:DropDownList ID="DdlBulkBBTYear" runat="server" Visible="false">
                                                    </asp:DropDownList>
                                                    <%--End Nandan Rai--%>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender35" runat="server" TargetControlID="txtBBDateBA"
                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <cc1:CalendarExtender ID="CalendarExtender5" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBBDateBA"
                                                        OnClientDateSelectionChanged="checkDateless">
                                                    </cc1:CalendarExtender>
                                                    <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtBBDateBA" ErrorMessage="Enter Best Before Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>

                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr id="trManDetails" runat="server" visible="false">
                            <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Exporter/Shipper&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:TextBox CssClass="textEntry1" ID="txtExp" runat="server" TextMode="MultiLine"
                                    MaxLength="20" Width="98%" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtExp"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Exporter Details">
                                </cc1:TextBoxWatermarkExtender>
                                <br />
                                <asp:Label ID="lblManDetErr" runat="server" Text="Enter Exporter Details." Visible="false"
                                    Width="60%"></asp:Label>
                                <asp:RequiredFieldValidator ID="reqField3" runat="server" ValidationGroup="Common"
                                    ControlToValidate="txtExp" ErrorMessage="Enter Exporter Details." Width="60%"
                                    CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;">Manufacturer/Supplier/Producer&nbsp;<asp:Label ID="Label13" runat="server" Text="*" ForeColor="Red"></asp:Label>
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;"
                                valign="middle">
                                <asp:TextBox CssClass="textEntry1" ID="txtManDetails" runat="server"
                                    MaxLength="200" Width="98%" Font-Bold="true" Height="30px" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender32" runat="server" TargetControlID="txtManDetails"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Manufacturer Details">
                                </cc1:TextBoxWatermarkExtender>
                                <br />
                                <%--New Add lab id date (17/02/2016) for mendotry ManDetails--%>
                                <asp:Label ID="LblManDetailsBA" runat="server" Text="Enter Manufacturer Details." CssClass="Error" Visible="false"
                                    Width="60%"></asp:Label>
                                <%--End Nandan Rai--%>
                            </td>
                        </tr>
                        <tr id="trTNFP" runat="server" visible="false">
                            <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Number of Packages&nbsp;

                             <asp:Label ID="lblNumOfPackages" runat="server" Text="*" ForeColor="Red"></asp:Label>

                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txt_NFPkgs" runat="server" Width="98%" MaxLength="200"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server" TargetControlID="txt_NFPkgs"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Number of Packages">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RequiredFieldValidator ID="rfvNumberofPackages" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txt_NFPkgs" ErrorMessage="Enter Number of Packages."
                                    Width="98%" CssClass="Error" Visible="false"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>Type of Packages</b>&nbsp;<asp:Label ID="lblTypeOfPackages" runat="server" Text="*" ForeColor="Red"></asp:Label>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txt_TFPkg" runat="server" Width="99%" onkeypress="return isCharKey(event);"
                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server" TargetControlID="txt_TFPkg"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : Bottles">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="Label6" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="rfvTypeofPackages" runat="server" ValidationGroup="Common"
                                    ControlToValidate="txt_TFPkg" ErrorMessage="Enter Type of Packages." Width="98%"
                                    CssClass="Error" Display="Dynamic" Visible="false"></asp:RequiredFieldValidator>
                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator9" ValidationGroup="GA"
                                        runat="server" ControlToValidate="txt_TFPkgGA" ErrorMessage="Enter Type of Packages."
                                        Display="Dynamic" ValidationExpression="^(\d{0,13}\.\d{0,5}|\d{0,13})$" Width="98%"
                                        CssClass="Error"></asp:RegularExpressionValidator>--%>
                            </td>
                        </tr>

                        <tr id="trUnitDtls" runat="server" visible="false">
                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Total Quantity&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtTotQty" runat="server" MaxLength="10" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="txtTotQty"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="9999">
                                </cc1:TextBoxWatermarkExtender>
                                <br />
                                <asp:Label ID="lblTotQtyErr" runat="server" Width="60%" CssClass="Error" Text="Enter Total Quantity."
                                    Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="reqField6" Display="Dynamic" runat="server" ValidationGroup="Common"
                                    ControlToValidate="txtTotQty" ErrorMessage="Enter Total Quantity." Width="60%"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RequiredFieldValidatortxtTotQty" runat="server" CssClass="error" ControlToValidate="txtTotQty" Display="Dynamic" ErrorMessage="Please Enter Valid Quantity" ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" ValidationGroup="Common"></asp:RegularExpressionValidator>
                            </td>
                            <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;">Units
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;"
                                valign="middle">
                                <asp:DropDownList runat="server" ID="drpUnitAll" Width="99%" mode="ComboBox" emptytext="Select units..."
                                    Font-Bold="true" Font-Size="8pt" />
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="drpUnitAll" InitialValue="0" ErrorMessage="Select Unit."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trToHide7" runat="server" visible="false">
                            <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IGM/Arrival Date&nbsp;</td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;" colspan="3">
                                <asp:TextBox CssClass="textEntry1" ID="txtIGMDate" runat="server" onkeypress="return false;"
                                    onpaste="return false;" onkeydown="return false;" MaxLength="10"
                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtIGMDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtIGMDate"
                                    OnClientDateSelectionChanged="checkDategreater">
                                </cc1:CalendarExtender>
                                <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtIGMDate" ErrorMessage="Enter IGM/Arrival Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>

                        </tr>

                        <%--new upload file created by nandan rai--%>
                        <tr id="tr3" class="tr_tem" runat="server" visible="false">
                            <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;" class="auto-style3">
                                <b>Specimen Copy of Label</b>&nbsp;
                            </td>
                            <td id="Td11" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">
                                <%-- <asp:FileUpload ID="Flp_SpecimenCopy" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />--%>
                                <asp:FileUpload ID="Flp_SpecimenLbl" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />

                                <asp:Button ID="Btn_AttSpecimenLbl" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="Btn_AttSpecimenLbl_Click" />
                                <asp:HyperLink ID="Hyl_ViewASpecimenLbl" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                                            <asp:HiddenField ID="Hdn_SpecimenLbl" runat="server" />
                                <asp:LinkButton ID="Lnk_RmAttSpecimenLbl" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RmAttSpecimenLbl_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator15" runat="server" ControlToValidate="Flp_SpecimenLbl"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                <br />
                                <asp:Label ID="Lbl_CopyLbl" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RqFlp_SpecimenCopy" runat="server" ControlToValidate="Flp_SpecimenCopy"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select Specimen Copy of Label for upload."
                                    ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr id="tr4" class="tr_tem" runat="server" visible="false">
                            <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;" class="auto-style3">
                                <b>Ingredient details</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="Td12" runat="server" colspan="3" style="border-left: 1px solid #C0C0C0; border-right: 1px none #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; vertical-align: middle;" class="auto-style4">
                                <%-- <asp:FileUpload ID="Flp_SpecimenCopy" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />--%>
                                <asp:FileUpload ID="Flp_IngredientDtl" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />

                                <asp:Button ID="Btn_AttIngredientDtl" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="Btn_AttIngredientDtl_Click" />
                                <asp:HyperLink ID="Hpl_VwIngredientDtl" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                                            <asp:HiddenField ID="Hdn_IngredientDtl" runat="server" />
                                <asp:LinkButton ID="Lnk_RmIngredientDtl" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RmIngredientDtl_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator16" runat="server" ControlToValidate="Flp_IngredientDtl"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                <br />
                                <asp:Label ID="Lbl_IngredientDtlBA" runat="server" CssClass="Error" Visible="false"></asp:Label>

                                <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ControlToValidate="Flp_IngredientDtl"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select Ingredient details for upload."
                                    ValidationGroup="BA1" Width="90%"></asp:RequiredFieldValidator>

                            </td>
                        </tr>


                        <tr id="tr5" runat="server" visible="false">
                            <td align="left" height="20" colspan="1" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">End Usage Declaration&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px; width: 80%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                valign="middle">
                                <asp:FileUpload ID="Flp_endUsages" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                <asp:Button ID="Btn_EndAttach" OnClick="Btn_EndAttach_Click" ValidationGroup="EOGA"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" ToolTip="File size should not Exceed than 3 MB" />
                                <asp:HyperLink ID="Hlnk_EndUsages" Target="_blank" runat="server" Text="View End Usage Declaration"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                 <asp:HiddenField ID="Hdn_endUsages" runat="server" />
                                <asp:LinkButton ID="Lnk_EndRemove" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="Lnk_EndRemove_Click" CausesValidation="false"></asp:LinkButton>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" ValidationGroup="EOGA"
                                    ControlToValidate="Flp_endUsages" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                    CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator17" runat="server" ControlToValidate="Flp_endUsages"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="EOGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:Label ID="Lbl_endUsages" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RqFlp_endUsages" runat="server" ControlToValidate="Flp_endUsages"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select End Usage Declaration for upload."
                                    ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <%--End Nandan Rai--%>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" id="trAddBAPrdHead" visible="false">
            <td>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Importer Vs Bill of Entries</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" border="0" style="margin: 0px; padding: 0px;">
                        <tr>
                            <td align="right" colspan="4" style="border-width: 0px; padding: 0px 0px 0px 5px; margin: 0px; width: 100%; vertical-align: top;" valign="top">
                                <asp:LinkButton ID="lnkAddImprter" ValidationGroup="None" runat="server" OnClick="lnkAddImprter_Click"
                                    Font-Size="12px" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    Visible="false">Add Importer </asp:LinkButton>
                            </td>
                        </tr>
                        <tr id="trAddBAPrdValue" runat="server">
                            <td align="right" height="20" colspan="4">
                                <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" Width="100%"
                                    CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowCommand="gvProducts_RowCommand"
                                    OnRowDataBound="gvProducts_RowDataBound">
                                    <PagerStyle CssClass="pgr"></PagerStyle>
                                    <RowStyle HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:BoundField HeaderText="IMPORTER" DataField="Importer">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="BOE" DataField="BillofEntry">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="BOE Date" DataField="BillofEntryDate1">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="QUANTITY" DataField="Qty">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="UNIT" DataField="Unit">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="INVOICE VALUE (In INR)" DataField="InvoiceValue">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="CONTAINER IDs / Barrels / Boxes" DataField="NoofContainer">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <%--<asp:BoundField HeaderText="Storage Condition" DataField="SC">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="CFS LOCATION">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnIECODE" Value='<%#Bind("IECODE")%>' runat="server" />
                                                <asp:HiddenField ID="hdnImpName" Value='<%#Bind("ImporterName")%>' runat="server" />
                                                <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                                <asp:HiddenField ID="hdnBOEDATE" Value='<%#Bind("BillofEntryDate1")%>' runat="server" />
                                                <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />
                                                <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("DocFile")%>' runat="server" />
                                                <asp:HiddenField ID="HiddenField2" runat="server" />
                                                <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Action
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypBOE" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    Target="_blank" ForeColor="#3B5998" Font-Bold="True" Text="View Bill of Entry"></asp:HyperLink>&nbsp;&nbsp;&nbsp;
                                                <asp:LinkButton ID="lnkBADelete" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnkBADelete_Click">Delete</asp:LinkButton>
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
        <tr id="tblAddBADetails" runat="server" visible="false">
            <td>
                <fieldset runat="server" id="Fieldset5" class="login">
                    <legend>Importer Vs Bill of Entries</legend>
                    <%--<asp:UpdatePanel ID="UpdatePanel2" runat="server" RenderMode="Inline">
                        <ContentTemplate>--%>
                    <table border="0" style="border-width: 1px; border-style: solid; border-color: Gray;"
                        width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td colspan="4" align="left">
                                <table border="0" width="100%">
                                    <tr>
                                        <td height="25" align="right">
                                            <b>In case of multiple containers use comma(,) separator.</b>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td id="tdtxtBOEVal" runat="server" style="border-color: #C0C0C0; border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; padding-left: 5px;">
                                <b>IECODE</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="tdTxtBOEHead" runat="server" style="border-color: #C0C0C0; border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold;">
                                <asp:TextBox CssClass="textEntry1" ID="txtIECODE" runat="server" Width="99%" MaxLength="10"
                                    AutoPostBack="True" OnTextChanged="txtIECODE_TextChanged" Font-Bold="true" Font-Size="8pt"
                                    onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtIECODE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456789">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblIECODEErr" runat="server" Text="*" ForeColor="Red" Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtIECODE" ErrorMessage="Enter IECODE."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" EnableCaching="true"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListCssClass="autocomplete_completionListElement" CompletionInterval="10"
                                    MinimumPrefixLength="1" ServiceMethod="GetCompletionListIECODE" ServicePath="http://localhost:60626/FICS-WCF/AutoComplete.asmx"
                                    BehaviorID="AutoCompleteEx2" TargetControlID="txtIECODE">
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
                                var behavior = $find('AutoCompleteEx2');
                                if (!behavior._height) {
                                    var target = behavior.get_completionList();
                                    behavior._height = target.offsetHeight - 2;
                                    target.style.height = '0px';
                                }" />
                            
                            <%-- Expand from 0px to the appropriate size while fading in --%>
                            
                            
                            
                            <Parallel Duration=".4">
                                <FadeIn />
                                <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx2')._height" />
                            </Parallel>
                        </Sequence>
                    </OnShow>
                    <OnHide>
                        <%-- Collapse down to 0px and fade out --%>
                        
                        
                        <Parallel Duration=".4">
                            <FadeOut />
                            <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx2')._height" EndValue="0" />
                        </Parallel>
                    </OnHide>
                                    </Animations>
                                </cc1:AutoCompleteExtender>
                            </td>
                            <td id="tdtxtImpHead" runat="server" style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>Importer Name</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="tdtxtImpVal" runat="server" style="border-style: solid none solid none; padding-top: 10px; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:HiddenField ID="hdnImporter" runat="server"></asp:HiddenField>

                                <asp:TextBox CssClass="textEntry1" ID="txtNameThree" runat="server" MaxLength="100"
                                    Font-Bold="true" Font-Size="8pt" Width="99%"></asp:TextBox><br />
                                <%--<cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtNameThree"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Importer Name">
                                </cc1:TextBoxWatermarkExtender>--%>
                                <span style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none none solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">

                                    <asp:Label ID="lblNameErr" runat="server" ForeColor="Red" Text="Please Enter Importer Name" Visible="false" CssClass="Error"></asp:Label>
                                    <asp:Label ID="lblErrNameGA1" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label></span>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtNameThree" ErrorMessage="Enter Importer Name."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>

                        <tr id="trBOEDetailforBulk" runat="server">
                            <td id="tdtxtIECHead" runat="server" style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                <b>Bill of Entry No.</b> <%--&nbsp;<font size="1" color="red">*</font>--%>
                                <asp:Label ID="lblBulkBOE" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                            </td>
                            <td id="tdtxtIECVal" runat="server" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOE" runat="server" MaxLength="7" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);" AutoPostBack="True" OnTextChanged="txtBOE_TextChanged"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtBOE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblBOEErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtBOE" ErrorMessage="Enter Bill of Entry."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegExp5" ValidationGroup="BA" runat="server"
                                    ControlToValidate="txtBOE" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                    Display="Dynamic" ValidationExpression="\d{7}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                            <td style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">BOE Date<%--&nbsp;<font size="1" color="red">*</font>--%>
                                <asp:Label ID="lblBulkBoeFDate" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                            </td>
                            <td style="font-family: tahoma; text-align: left; border-style: none none solid none; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOEDate" onkeypress="return false;" onpaste="return false;"
                                    onkeydown="return false;" runat="server" MaxLength="10" Width="99%"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtBOEDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="Cal_BOED" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBOEDate"
                                    OnClientDateSelectionChanged="checkDategreater">
                                </cc1:CalendarExtender>
                                <asp:Label ID="lblBOEDateErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtBOEDate" ErrorMessage="Enter Bill of Entry Date."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>Quantity</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtQty" runat="server" MaxLength="10" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtQty"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 9999">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblQtyErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtQty" ErrorMessage="Enter Quantity." Width="98%"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat="server" ControlToValidate="txtQty" CssClass="Error" Display="Dynamic" ErrorMessage="Please Enter Valid Quantity" ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" ValidationGroup="Common"></asp:RegularExpressionValidator>
                            </td>
                            <td style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                <b>Unit</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList ID="drpUnit" runat="server" Width="100%" Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:Label ID="lblUnitErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="drpUnit" InitialValue="0" ErrorMessage="Select Unit."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; padding-left: 5px; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>CFS Location</b> &nbsp;<asp:Label ID="lblcfsmark2" runat="server" Text="*" ForeColor="Red"></asp:Label>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList ID="drpCFSLocation" runat="server" Width="100%" Font-Bold="true"
                                    Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:Label ID="lblCFSLocationErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="drpCFSLocation" InitialValue="0" ErrorMessage="Select CFS Location."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>Invoice Value (INR)&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtInvoice" runat="server" MaxLength="20"
                                    Font-Bold="true" Font-Size="8pt" Width="99%" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtInvoice"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 999999">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtInvoice" ErrorMessage="Enter Invoice Value."
                                    Width="100%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator71" ValidationGroup="BA"
                                    runat="server" ControlToValidate="txtInvoice" ErrorMessage="Enter Valid Invoice Value (Numeric Only)."
                                    Display="Dynamic" ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" Width="98%"
                                    CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Flight No./Container ID/Vessel Name<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox ID="txtNoofCont" runat="server" CssClass="textEntry1" Font-Bold="true"
                                    Font-Size="8pt" MaxLength="40" Width="99%" TextMode="MultiLine"></asp:TextBox>
                                <%--   <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtNoofCont"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : abcd1234567">
                                </cc1:TextBoxWatermarkExtender>--%>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtNoofCont"
                                    ValidationGroup="BA" Display="Dynamic" ErrorMessage="Enter Container Nos." Width="98%"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td colspan="2" style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none none solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:Label ID="lbl_error" runat="server" Visible="false" CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td id="Td1" runat="server" colspan="1" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; font-weight: bold; padding-left: 5px;">Attach Examination Order&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="Td2" runat="server" colspan="3" style="border-style: none none solid none; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:FileUpload ID="inpFileEO" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                <asp:Button ID="btnAttachImpExm" OnClick="btnAttachImpExm_Click"
                                    Text="Attach" runat="server" CssClass="button" Width="60" />
                                <asp:Label ID="lblInpFileEO" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                <asp:HyperLink ID="hyrlinkAttachImpExm" Target="_blank" runat="server" Text="View Examination Order"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkbtnAttachImpExm" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_AttachImpExm_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="inpFileEO"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvinpFileEO" runat="server" ControlToValidate="inpFileEO"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select Examination Order for upload."
                                    ValidationGroup="BA" Width="90%"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trBOEAttachFile" runat="server">
                            <td id="Td3" runat="server" colspan="1" style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; padding-left: 5px; font-weight: bold;">Attach Bill of Entry<%--&nbsp;<font size="1" color="red">*</font>--%>
                                <asp:Label ID="lblBulkBoeDOc" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:HiddenField ID="hdnBOEAttach" runat="server" />
                            </td>
                            <td id="Td4" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:FileUpload ID="inpFileBOE" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                <asp:Button ID="btnAttachBOE" OnClick="btnAttachBOE_Click" ValidationGroup="BAA"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" />
                                <asp:Label ID="lblInpFileBOE" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                <asp:HyperLink ID="hyrlinkAttachBOE" Target="_blank" runat="server" Text="View Bill Of Entry"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkbtnAttachBOE" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_lnkbtnAttachBOE_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="revd0" runat="server" ControlToValidate="inpFileBOE"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BAA" Width="90%"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFileBOE"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select Bill of Entry for upload."
                                    ValidationGroup="BAA" Width="90%"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="TrEnduse" runat="server" visible="false">
                            <td id="Td5" runat="server" colspan="1" style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; padding-left: 5px; font-weight: bold;">End Usage Declaration&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="Td6" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:FileUpload ID="inpFileEUB" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                <asp:Button ID="btnAttachEndUsageBond" OnClick="btnAttachEndUsageBond_Click"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" />
                                <asp:Label ID="lblInpFileEUB" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                <asp:HyperLink ID="hyrlinkAttachEndUsageBond" Target="_blank" runat="server" Text="View End Usage Declaration"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkbtnAttachEndUsageBond" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_lnkbtnAttachEndUsageBond_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="inpFileEUB"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvinpFileEUB" runat="server" ControlToValidate="inpFileEUB"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select End Usage Declaration for upload."
                                    ValidationGroup="BA" Width="90%"></asp:RequiredFieldValidator>
                                <span style="color: Red;">*</span> <span style="color: Gray; font-weight: bold;">Maximum
                                    File upload size is 3 MB</span>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="4">
                                <div id="Div7" runat="server" align="center" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;"
                                    visible="false">
                                    <asp:Label ID="lblMsgIECode" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                    <asp:Label ID="lblMessage" runat="server" CssClass="Error"></asp:Label>

                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none none none none; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:Button ID="lnkAdd" runat="server" CssClass="button addimp" Font-Bold="True" OnClick="lnkAdd_Click"
                                    Text="Add Importer" Width="100px" />
                                &nbsp;&nbsp;
                                <asp:Button ID="lnkCancel" runat="server" CausesValidation="false" CssClass="button"
                                    Font-Bold="True" OnClick="lnkCancel_Click" Text="Cancel" Width="100px" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <%-- </table>
    </fieldset> </td> </tr>--%>
        <%-- </ContentTemplate>
                   <Triggers>
                            <asp:PostBackTrigger ControlID="lnkAdd" />
                        </Triggers>
                    </asp:UpdatePanel>--%>
        <tr>
            <td id="trAddGAprdHead" runat="server" align="left" colspan="4">
                <fieldset runat="server" id="Fieldset2" class="login">
                    <legend>Product Details</legend>
                    <table width="100%">
                        <tr id="trAddGAprdValue" runat="server">
                            <td>
                                <asp:GridView ID="GVProductGA" runat="server" AutoGenerateColumns="False" Width="100%"
                                    OnDataBound="GVProductGA_DataBound" CssClass="mGrid1" PagerStyle-CssClass="pgr"
                                    OnRowCommand="GVProductGA_RowCommand" OnRowDataBound="GVProductGA_RowDataBound">
                                    <PagerStyle CssClass="pgr"></PagerStyle>
                                    <RowStyle HorizontalAlign="Center" />
                                    <AlternatingRowStyle />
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
                                                <asp:HiddenField ID="hdnSLNoBOE" Value='<%#Bind("SLNoBOE")%>' runat="server" />
                                                <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                <%--Added By Nandan Rai date (27/05/2016) for month flag --%>
                                                <asp:HiddenField ID="HdnManfD_Month_Flag" Value='<%#Bind("ManfDate_Month_Flag")%>' runat="server" />
                                                <%--End Nandan Rai--%>
                                                <asp:HiddenField ID="HiddenField2" runat="server" />
                                                <asp:LinkButton ID="lnkPrdAdd" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnkPrdAdd_OnClick">Add More Products</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                                                <asp:LinkButton ID="lnkGADelete" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnkGADelete_Click" OnClientClick="return confirm('Are you sure you want Delete?')">Delete</asp:LinkButton><br />
                                                <asp:LinkButton ID="lnkPrdEdit" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnkPrdEdit_OnClick" Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>Note: In order to add your product details, use 'Add More Products' link. Do not use 'Edit' option of sample product provided in draft. After adding all products, you should delete the sample row .</td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr id="trAddGADetails" runat="server">
            <td>
                <fieldset runat="server" id="Fieldset6" class="login">
                    <legend>Product Details</legend>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" RenderMode="Inline">
                        <ContentTemplate>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="border-color: #C0C0C0; border-style: solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                        <b>RITC/HS Code</b>&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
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
                                            Font-Size="8pt" onkeypress="return isNumberKey(event);" MaxLength="10"></asp:TextBox><br />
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
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtInvoiceDate"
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
                                        <asp:DropDownList ID="drpRetailPrePack" Font-Bold="true" Font-Size="8pt" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpRetailPrePack_SelectedIndexChanged">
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
                                    <td runat="server" visible="false" style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Exporter/Shipper<font size="1" color="red">*</font>
                                    </td>
                                    <td runat="server" visible="false" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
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
                                        <asp:TextBox CssClass="textEntry1" ID="txtQtyGA" runat="server" MaxLength="10" Width="99%"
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
                                        <asp:TextBox CssClass="textEntry1" ID="txtGross" runat="server" MaxLength="10" Width="99%"
                                            Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender39" runat="server" TargetControlID="txtGross"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 9999">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:Label ID="Label9" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator35" runat="server" ValidationGroup="GA"
                                            ControlToValidate="txtGross" ErrorMessage="Enter Gross Quantity." Width="98%" CssClass="Error"
                                            Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator18" ValidationGroup="GA"
                                            runat="server" ControlToValidate="txtGross" ErrorMessage="Please Enter Valid Gross Quantity Value."
                                            Display="Dynamic" ValidationExpression="^(\d{0,13}\.\d{0,2}|\d{0,13})$" Width="98%"
                                            CssClass="Error"></asp:RegularExpressionValidator><br />
                                        <asp:CompareValidator runat="server" ID="cmpNumbers" CssClass="Error" ControlToValidate="txtQtyGA" ControlToCompare="txtGross" Operator="LessThan" Type="Double" ErrorMessage="Net Quantity Should be Less than Gross Quantity !" /><br />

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
                                        <b>Import Permit</b>&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                        <asp:DropDownList ID="ddlPermit" Width="50%" Font-Bold="true" Font-Size="8pt" runat="server">
                                            <asp:ListItem Selected="True" Text="CITES import permit" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="CITES Export/Re-export Permit" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="CITES Pre-Convention /Exemption Permit" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Other Document such as NOC/LPC/Licence  issued by Chief Wildife Warden or authorized officer" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Comparable Document" Value="5"></asp:ListItem>
                                        </asp:DropDownList>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator38" runat="server" ControlToValidate="ddlPermit"
                                            ErrorMessage="Select Import Permit." InitialValue="0" ValidationGroup="GA"
                                            Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:Label ID="Label16" runat="server" ForeColor="Red" Text="Select Import Permit."
                                            Visible="false" CssClass="Error"></asp:Label>
                                    </td>

                                    <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                        <b>Permit No.</b>&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                        <asp:TextBox CssClass="textEntry1" ID="txtPermitNo" runat="server"
                                            Width="99%" Font-Bold="true"
                                            Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender40" runat="server"
                                            TargetControlID="txtPermitNo"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Permit No.">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator36" runat="server"
                                            ValidationGroup="GA"
                                            Display="Dynamic" ControlToValidate="txtPermitNo" ErrorMessage="Enter Permit No.."
                                            Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                        <br />
                                        <asp:Label runat="server" ID="Label14" ForeColor="Black" Font-Bold="true" Font-Size="X-Small"
                                            Font-Names="Tahoma" wrap="true" Width="100%"></asp:Label>

                                    </td>
                                </tr>

                                <tr>
                                    <td style="border-color: #C0C0C0; border-style: none solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                        <b>Permit Date</b>&nbsp;<font size="1" color="red">*</font>
                                    </td>

                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                        <asp:TextBox CssClass="textEntry1" ID="txtpermitDate" runat="server" onkeypress="return false;"
                                            onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                            Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender41" runat="server" TargetControlID="txtpermitDate"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtpermitDate"
                                            OnClientDateSelectionChanged="checkDategreater">
                                        </cc1:CalendarExtender>
                                        <br />
                                        <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator37" runat="server" ValidationGroup="GA"
                                            Display="Dynamic" ControlToValidate="txtpermitDate" ErrorMessage="Enter Permit Date."
                                            Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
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
                                        <b>Permit Document</b>&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td id="Td7" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                        <asp:FileUpload ID="flp_certification" runat="server" Width="400px" title="File size should not Exceed than 8 MB" />

                                        <asp:Button ID="btn_AttachCertification" ValidationGroup="GA1" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="btn_AttachCertification_Click" />
                                        <asp:LinkButton ID="hlnk_viewcertification"  runat="server" Text="View Document"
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
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator56" runat="server" ControlToValidate="flp_certification"
                                            CssClass="Error" Display="Dynamic" ErrorMessage="Select Permit Document for upload."
                                            ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>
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
            <td>
                <fieldset runat="server" id="Fieldset3" class="login" visible="false">
                    <legend>CHA�s Representative for Sampling</legend>
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server" RenderMode="Inline">
                        <ContentTemplate>
                            <asp:GridView ID="GVCHARepresentative" runat="server" Width="100%" AutoGenerateColumns="False"
                                ShowFooter="True" CssClass="mGrid1" OnRowCommand="GVCHARepresentative_RowCommand"
                                OnRowDataBound="GVCHARepresentative_RowDataBound">
                                <Columns>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Name" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblName" Text='<%#Eval("NM") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox CssClass="textEntry1" ID="txtRepName" MaxLength="50" AutoPostBack="false"
                                                Width="90%" ToolTip="Please enter here the name of CHA representative for sampling"
                                                runat="server" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <span style="color: Red;">*</span>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="txtRepName"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Name of CHA representative">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal52" runat="server"
                                                ControlToValidate="txtRepName" ErrorMessage="Enter Name" Display="Dynamic" Width="140px"
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegExpVal35" ValidationGroup="RCMCBank" runat="server"
                                                ControlToValidate="txtRepName" ErrorMessage="Name Field should only have alphabets"
                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="140px" CssClass="Error"></asp:RegularExpressionValidator>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Designation" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRepDesignamtion" Text='<%#Eval("DE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox CssClass="textEntry1" ID="txtRepDesignation" Width="90%" runat="server"
                                                ToolTip="Please enter here the designation of CHA representative" MaxLength="40"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <span style="color: Red;">*</span>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="txtRepDesignation"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                ControlToValidate="txtRepDesignation" ErrorMessage="Enter Designation" Display="Dynamic"
                                                Width="120px" CssClass="Error"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegExpVal366" ValidationGroup="RCMCBank" runat="server"
                                                ControlToValidate="txtRepDesignation" ErrorMessage="Designation Field should only have alphabets"
                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="120px" CssClass="Error"></asp:RegularExpressionValidator>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Address" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAddress" Text='<%#Eval("AD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox CssClass="textEntry1" ID="txtRepAddress" MaxLength="100" runat="server"
                                                Font-Bold="true" Font-Size="8pt" TextMode="MultiLine" Height="30" Width="90%"
                                                ToolTip="Please enter here the address of CHA representative"></asp:TextBox>
                                            <span style="color: Red;">*</span>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="txtRepAddress"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Address">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                ControlToValidate="txtRepAddress" ErrorMessage="Enter Address" Display="Dynamic"
                                                Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Mobile No." ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRepMobile" Text='<%#Eval("MB") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox CssClass="textEntry1" ID="txtRepMobile" Width="90%" runat="server" Font-Bold="true"
                                                Font-Size="8pt" MaxLength="10" ToolTip="Please enter here the mobile number of CHA representative"
                                                onkeypress="return isNumberKey(event);"></asp:TextBox>
                                            <span style="color: Red;">*</span>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="txtRepMobile"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="9999999999">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal31" runat="server"
                                                ErrorMessage="Enter mobile number" Display="Dynamic" ControlToValidate="txtRepMobile"
                                                Width="100px" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="RCMCBank" runat="server"
                                                ControlToValidate="txtRepMobile" ErrorMessage="Mobile No. should be 10 numeric digits."
                                                Display="Dynamic" ValidationExpression="\d{10}" Width="100px" CssClass="Error"></asp:RegularExpressionValidator>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Photo ID Proof" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="hypView" Target="_blank" NavigateUrl='<%#Eval("ID")%>' runat="server"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">View Photo ID Proof</asp:HyperLink>
                                            <asp:HiddenField ID="idProof" Value='<%#Eval("ID")%>' runat="server" />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <input type="file" id="fuPhotoIDProof" runat="server" />
                                            <%--<asp:FileUpload if="fuPhotoIDProof" runat="server" />--%>
                                            <span style="color: Red;">*</span><br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal360" runat="server"
                                                ControlToValidate="fuPhotoIDProof" ErrorMessage="Enter Photo ID Proof" Display="Dynamic"
                                                Width="220px" CssClass="Error"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="fuPhotoIDProof"
                                                Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,gif,png,jpg,bmp,tif and jpeg files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF|.BMP|.bmp|.tif|.TIF)$"
                                                ValidationGroup="RCMCBank" Width="220px" CssClass="Error"></asp:RegularExpressionValidator>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                ToolTip="Click here to DELETE this authorized person" OnClientClick="return confirm('Are you sure you want Delete?')"
                                                CommandArgument='<%#Eval("NM")%>'></asp:LinkButton>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" runat="server" OnClick="btnCHARepAdd_Click"
                                                Text=" Add " CssClass="button" />
                                            <asp:ValidationSummary ID="ValidationSummary23" ValidationGroup="RCMCBank" runat="server"
                                                HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False"
                                                Width="110px" CssClass="Error" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                        <Triggers>
                            <%--<asp:PostBackTrigger ControlID="ctl00$ContentPlaceHolderMain$GVCHARepresentative$ctl03$btnAOpersonAdd" />--%>
                            <asp:PostBackTrigger ControlID="GVCHARepresentative" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <div style="text-align: right">
                        <asp:Label ID="lblCHARepresentative" runat="server" CssClass="Error" Visible="false"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" visible="false">
            <td>
                <fieldset runat="server" id="Fieldset4" class="login">
                    <legend>Preferred Date & Time for Sampling</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;"
                                align="left">Preferred Date of Sampling&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; font-family: tahoma; font-weight: bold; text-align: left;"
                                align="left">
                                <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="99%" onkeypress="return false;"
                                    onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                    MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="txtPrefferedDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" TargetControlID="txtPrefferedDate">
                                </cc1:CalendarExtender>
                                <br />
                                <%--<asp:Label ID="lblErrPrefDate" runat="server" Width="110px"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtPrefferedDate"
                                    Display="Dynamic" ValidationGroup="Common" runat="server" ErrorMessage="Enter Preferred Date for Sampling"
                                    Width="110px" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;"
                                align="left">Preferred Time of Sampling&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; margin-left: 5px; font-family: tahoma; font-weight: bold; text-align: left;"
                                align="left">
                                <asp:DropDownList ID="drpTimegap" Width="100%" runat="server" ToolTip="Select Preferred Time for Sampling"
                                    emptytext="Select Preffred Time..." Font-Bold="true" Font-Size="8pt">
                                    <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="09:00 AM to 01:00 PM" Value="09:00 AM to 01:00 PM"></asp:ListItem>
                                    <asp:ListItem Text="02:00 PM to 05:00 PM" Value="02:00 PM to 05:00 PM"></asp:ListItem>
                                </asp:DropDownList>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ControlToValidate="drpTimegap"
                                    ValidationGroup="Common" runat="server" ErrorMessage="Select Preferred Time for Sampling"
                                    Display="Dynamic" Width="180px" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                    <asp:Label ID="lblAppMsg" runat="server"></asp:Label>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="false"
                    DisplayMode="BulletList" ShowSummary="true" ValidationGroup="BA" CssClass="Error"
                    Visible="false" />
                <asp:ValidationSummary ID="ValidationSummary3" runat="server" ShowMessageBox="false"
                    DisplayMode="BulletList" ShowSummary="true" ValidationGroup="GA" CssClass="Error"
                    Visible="false" />
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="false"
                    DisplayMode="BulletList" ShowSummary="true" ValidationGroup="Common" CssClass="Error"
                    Visible="false" />
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Button ID="Btn_SaveDraft" runat="server" Text="Save as Draft" ValidationGroup="Common"
                    CssClass="button" Width="100px" OnClick="Btn_SaveDraft_Click" />&nbsp
                <asp:Button ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click" CausesValidation="false"
                    Text="Next" ValidationGroup="Common" CssClass="button" Width="100px" />
                &nbsp;
                <asp:Button ID="Btn_Cncl" runat="server" Text="Cancel" CssClass="button" Width="100px" />
                <asp:Panel ID="PanelModal" Height="250px" runat="server" Style="cursor: move; background-color: #DDDDDD; border: solid 1px Gray; color: Black; display: none; overflow: auto;">
                    <table width="600" border="0" cellpadding="0" cellspacing="0">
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
                                <asp:Button ID="BtnGo" CssClass="button" runat="server" Text="Yes" OnClick="BtnGo_Click" />
                                &nbsp;<asp:Button ID="BtnClose" CssClass="button" runat="server" Text="No" OnClick="BtnClose_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="MP_HSCode_Confirmation" runat="server" TargetControlID="PanelModal"
                    PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                    BackgroundCssClass="modalBackground" Drag="false">
                </cc1:ModalPopupExtender>
            </td>
        </tr>

    </table>
</asp:Content>

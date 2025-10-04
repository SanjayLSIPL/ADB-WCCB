<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Clarification.aspx.cs" Inherits="CHA_Module_Clarification" MaintainScrollPositionOnPostback="true"
    EnableViewState="true" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="CHADetails" TagPrefix="uc" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
   

    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>
      

    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
            text-align: center;
        }

        .ajax__calendar_container {
            position: absolute;
            z-index: 100003 !important;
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

        .style1 {
            height: 18px;
        }
    </style>

    <script type="text/javascript">
        function GetAlert() {

            var val = confirm('Are you sure you want to detach the file');
            if (val == true) {
                return;
            }

            else {

                return false;
            }
        }
        //By jitendra as on 27-Feb-2014  for check dboe
        function CheckBOE(flag) {
            var txtCID = document.getElementById("<%=hdnCID.ClientID %>").value;
            if (flag == 'G') {
                var txtval = document.getElementById("<%=txtBOEGA.ClientID %>").value;
            }
            if (flag == 'B') {
                var txtval12 = document.getElementById("<%=txtBOE.ClientID %>").value;
            }

            $.ajax({
                type: "POST",
                url: "Clarification.aspx/CheckBOE",
                //data: "{strBOE :'" + txtval + "'}",
                data: JSON.stringify({ strBOE: txtval, ConsID: txtCID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == true) {
                        alert("Bill Of Entry NO Exist Please Try Another One.");
                        if (flag == 'G') {
                            document.getElementById("<%=txtBOEGA.ClientID %>").value = "";
                            document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                        }
                        if (flag == 'B') {
                            document.getElementById("<%=txtBOE.ClientID %>").value = "";
                            document.getElementById("<%=txtBOE.ClientID %>").focus();

                        }

                    }
                }
            });
        }

        window.onload = function () {
            var PresentDay = new Date();
           <%-- var dateOfBirth = (new Date(document.getElementById("<%=txtDOB.ClientID %>").value));
             var months = (PresentDay.getMonth() - dateOfBirth.getMonth() +
            (12 * (PresentDay.getFullYear() - dateOfBirth.getFullYear())));
             document.getElementById("<%=txtAge.ClientID %>").value = Math.round(months / 12);--%>


            if (document.getElementById("<%=hdnKBOE.ClientID %>").value == "Y") {
                //alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");
                <%-- ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);--%> // Commented by nandan rai date (01/02/2016)
                document.getElementById('astr').style.display = 'none';
                // document.getElementById('holdspan').style.display = 'block';
            }


        }
        function ValidateManfDate() {

            var IGMDate = document.getElementById("<%=txtIGMDate.ClientID %>").value;
            var ManfDate = document.getElementById("<%=txtManfDate.ClientID %>").value;

            //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
            //alert(IGMDate + '/' + ManfDate);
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
                    return false;
                }
                else {
                    return true;
                }
            }

        }
    </script>


    <script type="text/javascript">
        $(document).ready(function () {
            var PresentDay = new Date();
            <%--var dateOfBirth = (new Date(document.getElementById("<%=txtDOB.ClientID %>").value));
             var months = (PresentDay.getMonth() - dateOfBirth.getMonth() +
            (12 * (PresentDay.getFullYear() - dateOfBirth.getFullYear())));
             document.getElementById("<%=txtAge.ClientID %>").value = Math.round(months / 12);--%>

            $('[Id$=lnkUpdateProduct]').click(function () {

                var isValid = false;
                isValid = Page_ClientValidate('GA');

                return isValid;

            });

            $('[Id$=Btn_AttSpecimenLbl]').click(function () {
                if ($('[Id$=lbl_Success]').text() == 'Application Clarified Successfully') {
                    alert('You can not attach file because file has already saved');
                    return false;
                }

            });
            $('[Id$=Btn_AttIngredientDtl]').click(function () {
                if ($('[Id$=lbl_Success]').text() == 'Application Clarified Successfully') {
                    alert('You can not attach file because file have already saved');
                    return false;
                }

            });
            $('[Id$=Btn_EndAttach]').click(function () {
                if ($('[Id$=lbl_Success]').text() == 'Application Clarified Successfully') {
                    alert('You can not attach file because file have already saved');
                    return false;
                }

            });
            //*** Added by nandan rai date 22/01/2016 
            $('[Id$=LblErDrp]').hide();
            $('[Id$=LblErPreDate]').hide();
            $('[Id$=LblErBOE]').hide();
            $('[Id$=LblBoeErDt]').hide();
            $('[Id$=LblErIGM]').hide();
            $('[Id$=LblCFSGADRP]').hide();
            $('[Id$=LblErEndDeclrt]').hide();


            var PADR = '<%=Session["NONPADR"]%>';
            if (PADR == 'PADR') {
                debugger;
                $('[Id$=LblPADRMSG]').text('Application for PADS');
                $('[Id$=lblMessageGA1]').hide();
                if ('<%=Session["AppType"]%>' == 'B') {
                    $('[Id$=tr4]').show();
                    $('[Id$=tr5]').show();
                    $('[Id$=tr6]').show();
                    $('[Id$=RequiredFieldValidator14]').attr('ValidationGroup', 'Common');

                }
                else {
                    $('[Id$=tr4]').hide();
                    $('[Id$=tr5]').hide();
                    $('[Id$=tr6]').hide();
                }
                $('[Id$=trBOEDetail]').hide();
                $('[Id$=tr1]').hide();
                $('[Id$=Fieldset7]').hide();
                $('[Id$=Fieldset2]').hide();
                $('[Id$=TDCFSLocation]').hide();
                $('[Id$=TDCFSLocationText]').hide();


                $('[Id$=Rqrdfld]').attr('ValidationGroup', 'GA');
                $('[Id$=Rqrdfld1]').attr('ValidationGroup', 'GA');
                $('[Id$=RequiredFieldValidator18]').attr('ValidationGroup', 'Common');










            }
            else if ('<%=Session["AppType"]%>' == 'B') {
                debugger;

                if ('<%=Session["AppType"]%>' == 'B') {
                      $('[Id$=tr4]').show();
                      $('[Id$=tr5]').show();
                      $('[Id$=tr6]').show();
                      $('[Id$=RequiredFieldValidator14]').attr('ValidationGroup', 'Common');

                  }
                  else {
                      $('[Id$=tr4]').hide();
                      $('[Id$=tr5]').hide();
                      $('[Id$=tr6]').hide();
                  }

                  //$('[Id$=tr2]').hide();
                  //$('[Id$=tr3]').hide();
                  //$('[Id$=tr4]').hide();
                  //$('[Id$=tr5]').hide();
                  //$('[Id$=TrEndDeclare]').hide();

              }
              else {

                  $('[Id$=tr4]').hide();
                  $('[Id$=tr5]').hide();
                  $('[Id$=tr6]').hide();
                  $('[Id$=tr2]').show();
                  $('[Id$=tr3]').show();
                  $('[Id$=TrEndDeclare]').show();
              }
            $('[Id$=btnSubmitApplication]').click(function () {
                debugger;
                if (PADR == 'PADR') {
                    <%--modife validation group name for  ValidationGroup="Common1" PADR case date (25/01/2016)--%>
                  <%--  ValidatorEnable($("#<%=reqField8.ClientID %>")[0], false);--%>
                    if ('<%=Session["AppType"]%>' == 'B') {
                        if ($('[Id$=Flp_IngredientDtl]').val() == "") {
                            alert('Please Ingredient details file attach');
                            return false;
                        }
                        if ($('[Id$=Hdn_endUsages]').val() == "") {
                            alert('Please End Usage Declaration file attach');
                            return false;
                        }
                    }

                }
                else {
                    if ('<%=Session["AppType"]%>' == 'B') {
                        if ($('[Id$=Flp_IngredientDtl]').val() == "") {
                            alert('Please Ingredient details file attach');
                            return false;
                        }
                        if ($('[Id$=Hdn_endUsages]').val() == "") {
                            alert('Please End Usage Declaration file attach');
                            return false;
                        }
                    }
                    if ('<%=Session["AppType"]%>' != 'B') {
                        if ($('[Id$=txtBOEGA]').val() == "") {
                            $('[Id$=LblErBOE]').show();

                            return false;
                        }
                        else {
                            $('[Id$=LblErBOE]').hide();
                        }
                        if ($('[Id$=txtBOEDateGA]').val() == "") {
                            $('[Id$=LblBoeErDt]').show();
                            return false;
                        }
                        else {
                            $('[Id$=LblBoeErDt]').hide();
                        }
                        // New Add 
                        if ($('[Id$=hdnKBOE]').val() != 'Y') {
                            if ($('[Id$=txtIGMNo]').val() == "") {
                                $('[Id$=LblErIGM]').show();
                                return false;
                            } else {
                                $('[Id$=LblErIGM]').hide();
                            }
                        }
                        else {
                            $('[Id$=LblErIGM]').hide();
                        }
                    }
                    else {
                        // New Add 
                        if ($('[Id$=hdnKBOE]').val() != 'Y') {
                            if ($('[Id$=txtIGMNo]').val() == "") {
                                $('[Id$=LblErIGM]').show();
                                return false;
                            } else {
                                $('[Id$=LblErIGM]').hide();
                            }
                        }
                        else {
                            $('[Id$=LblErIGM]').hide();
                        }

                    }

                    if ($('[Id$=txtPrefferedDate]').val() == "") {
                        $('[Id$=LblErPreDate]').show();
                        $('[Id$=LblErPreDate]').text('Enter Preferred Date for Sampling');
                        return false;
                    }
                    else {
                        $('[Id$=LblErPreDate]').hide();
                    }
                    if ($('[Id$=drpTimegap]').val() == '0') {
                        $('[Id$=LblErDrp]').show();
                        $('[Id$=LblErDrp]').text('Select Preferred Time for Sampling');
                        return false;
                    }
                    else {
                        $('[Id$=LblErDrp]').hide();
                    }


                }
            });
            //lnkUpdateProduct   Flp_SpecimenCopy Flp_IngredientDtls
            $('[Id$=lnkUpdateProduct]').click(function () {
                debugger;
                if (PADR == 'PADR') {
                    if ($('[Id$=Flp_SpecimenCopy]').val() == "") {
                        $('[Id$=lblMessageGA1]').show();
                        $('[Id$=lblMessageGA1]').text('Please Label Specimen file attach');
                        //alert('Please Label Specimen file attach');
                        return false;
                    }
                    else {
                        $('[Id$=lblMessageGA1]').hide();

                    }
                    if ($('[Id$=Flp_IngredientDtls]').val() == "") {
                        $('[Id$=lblMessageGA1]').show();
                        $('[Id$=lblMessageGA1]').text('Please Ingredient details file attach');
                        //   alert('Please Label Specimen file attach');
                        return false;
                    }
                    else {
                        $('[Id$=lblMessageGA1]').hide();
                    }

                    if ($('[Id$=Flp_EndDclrt]').val() == "") {
                        $('[Id$=LblErEndDeclrt]').show();
                        $('[Id$=LblErEndDeclrt]').text('Select File(End Usage Declaration) for Upload.');
                        //   alert('Please Label Specimen file attach');
                        return false;
                    }
                    else {
                        $('[Id$=LblErEndDeclrt]').hide();
                    }


                }
                else {
                    if ($('[Id$=drpCFSGA]').val() == '0') {
                        $('[Id$=LblCFSGADRP]').show();
                        return false;
                    }
                    else {
                        $('[Id$=LblCFSGADRP]').hide();
                    }
                }
            });
        });
    </script>

    <asp:ScriptManager ID="scrpt" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" align="center" border="0" width="100%">
        <!--Created by nandan rai(02/02/2016)-->

        <tr>
            <td class="auto-style1">
                <center>
                    <br />

                    <asp:Label ID="LblPADRMSG" runat="server" Font-Bold="true" ForeColor="#ff5050"></asp:Label>
                    <br />

                </center>
            </td>
        </tr>
        <%--End nandan --%>
        <tr>
            <td align="left">
                <table align="left" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                    <tr>
                        <td style="width: 100%" colspan="4">
                            <fieldset runat="server" id="Fieldset1" class="login" style="width: 100%;">
                                <legend>Custom House Agent's Details</legend>
                                <uc:CHADetails ID="CHA" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="FD1" class="login" style="width: 100%;">
                                <legend>Consignment Basic Details</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td colspan="4" align="center" style="font-weight: bold; text-align: center; border-style: solid solid none solid; border-width: 1px; border-color: #C0C0C0">Consignment ID -
                                            <asp:Label runat="server" ID="lbl_ConID" Text="" Font-Bold="true" Font-Size="10pt"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-color: #C0C0C0; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-style: solid; border-width: 1px;">Port of Entry &nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_PortofEntry" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select Port of Entry" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:DropDownList ID="drpdwn_PortofEntry" Enabled="false" Mode="ComboBox" EnableViewState="true"
                                                AutoPostBack="true" Width="60%" runat="server" Font-Bold="true" Font-Size="8pt">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField10" runat="server" ControlToValidate="drpdwn_PortofEntry"
                                                ErrorMessage="Select Port of Entry." InitialValue="0" ValidationGroup="Common"
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"></td>
                                        <td style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            align="left" valign="middle"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Consignment Description 
                                            <%--<asp:Image runat="server" ID="Img_ConDesc" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please enter here the consignment description, What kind of food products are in the consignment e.g. Oil consignment, Pulses, Meat products etc." />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtConsDesc" TextMode="MultiLine" Width="60%"
                                                runat="server" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Mode of Entry &nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_ModeofEntry" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select Mode of Entry" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:DropDownList ID="drpdwn_ModeofEntry" EmptyText="Select mode of entry.." Width="60%"
                                                runat="server" Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Value="0" Text="-Select-" />
                                                <asp:ListItem Value="Air" Text="Air" />
                                                <asp:ListItem Value="Land" Text="Land" />
                                                <asp:ListItem Value="Sea" Text="Sea" />
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField11" runat="server" ControlToValidate="drpdwn_ModeofEntry"
                                                ErrorMessage="Select Mode of Entry." InitialValue="0" ValidationGroup="Common"
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>

                                    <tr id="trPrdDetails" runat="server">
                                        <td colspan="4">
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server" RenderMode="Inline">
                                                <ContentTemplate>
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">RITC/HS Code&nbsp;<font size="1" color="red">*</font>
                                                            </td>
                                                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                                <asp:TextBox CssClass="textEntry1" ID="txtHSCODE" runat="server" AutoPostBack="true"
                                                                    MaxLength="8" OnTextChanged="txtHSCODE_TextChanged" Width="60%" Font-Bold="true"
                                                                    Font-Size="8pt"></asp:TextBox><br />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txtHSCODE"
                                                                    ErrorMessage="Enter RITC/HS Code." ValidationGroup="Common" Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" BehaviorID="AutoCompleteEx3"
                                                                    CompletionInterval="10" CompletionListCssClass="autocomplete_completionListElement"
                                                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                                                    EnableCaching="true" MinimumPrefixLength="1" ServiceMethod="GetCompletionListHSCODE"
                                                                    ServicePath="http://localhost:53982/FICS-WCF/AutoComplete.asmx" TargetControlID="txtHSCODE">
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
                                                            <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Product description&nbsp;<font size="1" color="red">*</font>
                                                                <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                                    <asp:TextBox CssClass="textEntry1" ID="txtitmDesc" runat="server" MaxLength="200"
                                                                        Width="216px" Font-Bold="true" Font-Size="8pt" Height="16px"></asp:TextBox><br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtitmDesc"
                                                                        ErrorMessage="Enter Item Desc." ValidationGroup="Common" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                                                </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Manufacturing Date</td>
                                                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">
                                                                <asp:TextBox CssClass="textEntry1" ID="txtManfDateBA" runat="server" onkeypress="return false;"
                                                                    onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtManfDateBA"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtManfDateBA"
                                                                    OnClientDateSelectionChanged="checkDategreater">
                                                                </cc1:CalendarExtender>
                                                                <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtManfDateBA" ErrorMessage="Enter Manufacturing Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>
                                                            <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Best Before Date</td>
                                                            <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                                <asp:TextBox CssClass="textEntry1" ID="txtBBDateBA" runat="server" onkeypress="return false;"
                                                                    onpaste="return false;" onkeydown="return false;" Width="99%" MaxLength="10"
                                                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtBBDateBA"
                                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBBDateBA"
                                                                    OnClientDateSelectionChanged="checkDateless">
                                                                </cc1:CalendarExtender>
                                                                <%--<asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                    Visible="false" Width="60%" CssClass="Error"></asp:Label>--%>
                                                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ValidationGroup="Common"
                                    Display="Dynamic" ControlToValidate="txtBBDateBA" ErrorMessage="Enter Best Before Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%></td>

                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>



                                    <tr>
                                        <td align="left" style="border-style: none solid none solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Exporting Country &nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_SrcCntry" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select Import Exporting Country" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: none solid none none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:DropDownList runat="server" ID="ddlSourceCountry" Width="60%" ToolTip="Please select Exporting Country"
                                                Font-Bold="true" Font-Size="8pt">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField9" runat="server" ControlToValidate="ddlSourceCountry"
                                                ErrorMessage="Select Source Counry." InitialValue="0" ValidationGroup="Common"
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:Label ID="lblErrImpSrcCntry" runat="server" ForeColor="Red" Width="60%"></asp:Label>
                                        </td>
                                        <td align="left" style="border-style: none solid none none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Transit Country &nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_TrnstCntry" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select Transit Country" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: none solid none none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:ListBox runat="server" ID="lst_TransitCountry" MultiSelectionSeparator="/" SelectionMode="Multiple"
                                                ToolTip="Press hold Ctrl Key to Select Multiple Country" Width="60%" EmptyText="Select transit country..."
                                                Font-Bold="true" Font-Size="8pt"></asp:ListBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <asp:UpdatePanel ID="UpdatePanel5" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td align="left" height="20" style="border-style: solid; border-width: 1px; font-weight: bold; width: 25%; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Import Purpose(End User) &nbsp;<font size="1" color="red">*</font>
                                                                <%--<asp:Image runat="server" ID="Img_ImportPrps" ImageUrl="~/Icons/Q3.png"
                                                                    ToolTip="Please Select Import Purpose" />--%>
                                                            </td>
                                                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; padding-left: 5px; text-align: left; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                                <asp:DropDownList ID="drpdwn_Importpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                                    Mode="ComboBox" OnSelectedIndexChanged="drpdwn_Importpurpose_SelectedIndexChanged"
                                                                    Width="60%" Font-Bold="true" Font-Size="8pt">
                                                                </asp:DropDownList>
                                                                <br />
                                                                <asp:RequiredFieldValidator ID="reqField" runat="server" ControlToValidate="drpdwn_Importpurpose"
                                                                    ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td id="tr_ImpPurHead" runat="server" align="left" style="border-style: solid solid solid none; border-width: 1px; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                                                CFS Location<asp:Label ID="lblImpTypeHead" runat="server" Text="Import Purpose Details" Visible="false"></asp:Label>
                                                            </td>
                                                            <td id="tr_ImpPurVal" runat="server" align="left" style="border-style: solid solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; text-align: left; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                                                valign="middle">
                                                                 <asp:DropDownList ID="drp_CFSMain"  runat="server" Width="100%"
                                                        Font-Bold="true" Font-Size="8pt" >
                                                    </asp:DropDownList>
                                                                <asp:TextBox CssClass="textEntry1" ID="txtImpDet" runat="server" MaxLength="50" TextMode="MultiLine"
                                                                    Visible="false" Width="60%" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                                                <asp:RequiredFieldValidator ID="reqField0" runat="server" ControlToValidate="txtImpDet"
                                                                    ErrorMessage="Enter Import Purpose." ValidationGroup="Common" Visible="false"
                                                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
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
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr id="trImpDetail" runat="server">
                                                            <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IE Code &nbsp;<font size="1" color="red">*</font>
                                                                <%--<asp:Image runat="server" ID="Img_IEC" ImageUrl="~/Icons/Q3.png" ToolTip="Please Enter IE Code" />--%>
                                                            </td>
                                                            <td align="left" style="width: 25%; padding-left: 5px; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;"
                                                                valign="middle">
                                                                <asp:TextBox CssClass="textEntry1" runat="server" ID="txtIECODEGA" Width="60%" AutoPostBack="true"
                                                                    AutoCompleteType="None" OnTextChanged="txtIECODEGA_TextChanged" EmptyText="Select IE code"
                                                                    MaxLength="10" Font-Bold="true" Font-Size="8pt" Enabled="false" /><br />
                                                                <asp:RequiredFieldValidator ID="reqField1" runat="server" ValidationGroup="Common"
                                                                    ControlToValidate="txtIECODEGA" ErrorMessage="Enter IECODE." Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                                <asp:Label ID="lblErrIECGA" runat="server" Text="Enter IECODE" Visible="false" Width="60%"
                                                                    CssClass="Error"></asp:Label><br />
                                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" EnableCaching="true"
                                                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                                                    CompletionListCssClass="autocomplete_completionListElement" CompletionInterval="10"
                                                                    MinimumPrefixLength="1" ServiceMethod="GetCompletionListIECODE" ServicePath="http://localhost:53982/FICS-WCF/AutoComplete.asmx"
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
                                                            <td align="left" style="font-weight: bold; border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Importer Name &nbsp;<font size="1" color="red">*</font>
                                                                <%--<asp:Image runat="server" ID="Img_ImprtrName" ImageUrl="~/Icons/Q3.png"
                                                                    ToolTip="Importer Name" />--%>
                                                            </td>
                                                            <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 30%"
                                                                valign="middle">
                                                                <asp:TextBox CssClass="textEntry1" ID="txtNameThreeGA" runat="server" Width="90%"
                                                                    MaxLength="50" Enabled="false" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                                                <asp:Label ID="lblErrNameGA" runat="server" Width="60%" CssClass="Error" Text=""
                                                                    Visible="false"></asp:Label><br />
                                                                <asp:RequiredFieldValidator ID="reqField4" runat="server" ValidationGroup="Common"
                                                                    ControlToValidate="txtNameThreeGA" ErrorMessage="Enter Name (Min 3 letters)."
                                                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                                <asp:Label ID="lblImp" runat="server"></asp:Label>
                                                                <br />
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
                                            <%--<asp:Image runat="server" ID="Img_BOENo" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Enter BOE" />--%>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEGA" Enabled="false" runat="server" MaxLength="7" Width="60%"
                                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />

                                            <asp:Label ID="lblErrBOEGA" runat="server" Width="60%" CssClass="Error" Text="Enter Bill of Entry."
                                                Visible="false"></asp:Label><br />
                                            <asp:Label ID="lblBOEErrMsg" runat="server" Width="60%" CssClass="Error"
                                                Visible="false"></asp:Label><br />
                                            <%--Added BY Nandan Rai date (27/01/2016) for bill of entry are mandatory without PADR case --%>
                                            <asp:Label runat="server" ID="LblErBOE" CssClass="Error" Visible="false" Text="Enter Bill of Entry No."></asp:Label>
                                            <%-- <asp:RequiredFieldValidator ID="reqField2" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtBOEGA" ErrorMessage="Enter Bill of Entry No." Width="60%"
                                                CssClass="Error"></asp:RequiredFieldValidator>--%> <%-- commented by nandan rai date(27/01/2016)--%>
                                            <br />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Common"
                                                runat="server" ControlToValidate="txtBOEGA" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                                Display="Dynamic" ValidationExpression="\d{7}" Width="60%" CssClass="Error"></asp:RegularExpressionValidator>
                                            <br />
                                        </td>
                                        <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_BOEDate" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select BOE Date" />--%>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEDateGA" runat="server" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" Width="60%" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                            <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" PopupButtonID="img_Cal"
                                                TargetControlID="txtBOEDateGA">
                                            </cc1:CalendarExtender>
                                            <br />
                                            <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                                Visible="false" Width="60%" CssClass="Error"></asp:Label>
                                            <br />
                                            <%--Added BY Nandan Rai date (27/01/2016) for bill of entry are mandatory without PADR case --%>
                                            <asp:Label runat="server" Visible="false" ID="LblBoeErDt" CssClass="Error" Text="Enter Bill of Entry Date."></asp:Label>
                                            <%--  <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date." Width="60%"
                                                CssClass="Error"></asp:RequiredFieldValidator>--%> <%-- commented by nandan rai date(27/01/2016)--%>
                                        </td>
                                    </tr>
                                    <%-- <tr id="trBOEAttach" runat="server">
                                        <td align="left" height="20" colspan="1" style="border-style: none solid solid solid;
                                            border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;
                                            border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0;
                                            border-left-color: #C0C0C0;">
                                            Attach Bill of Entry &nbsp;<font size="1" color="red">*</font>
                                         
                                        </td>
                                        <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px;
                                            width: 80%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0;
                                            border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:FileUpload ID="inpFileBOEGA" runat="server" Width="200px" title="Select" />&nbsp;
                                            <asp:Button ID="btnAttachBOEGA" OnClick="btnAttach_Click" ValidationGroup="BOEGA"
                                                Text="Attach" runat="server" CssClass="button" />
                                            <asp:HyperLink ID="hypDoc" runat="server" Text="View Bill of Entry" Visible="false"
                                                Font-Size="X-Small" Target="_blank" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                Width="30%"></asp:HyperLink>
                                            &nbsp;&nbsp;
                                            <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Visible="false"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                            <br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="Common"
                                                ControlToValidate="inpFileBOEGA" ErrorMessage="Select File(Bill of Entry) for Upload."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileBOEGA"
                                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="BOEGA" Width="60%" CssClass="Error"></asp:RegularExpressionValidator><br />
                                            <asp:Label ID="lblErrBOEAttGA" runat="server" Width="60%"></asp:Label>
                                        </td>
                                    </tr>--%>
                                    <%--    <tr id="trEOAttach" runat="server">
                                        <td align="left" height="20" colspan="1" style="border-style: none solid solid solid;
                                            border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;
                                            border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0;
                                            border-left-color: #C0C0C0;">
                                            Attach Examination Order &nbsp;<font size="1" color="red">*</font>
                                           
                                        </td>
                                        <td align="left" colspan="3" style="border-style: none solid solid none; border-width: 1px;
                                            width: 80%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0;
                                            border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:FileUpload ID="inpFileEOGA" runat="server" title="Select" Width="200px" />&nbsp;
                                            <asp:Button ID="btnAttachEOGA" OnClick="btnAttachEOGA_Click" ValidationGroup="EOGA"
                                                Text="Attach" runat="server" CssClass="button" />
                                            <asp:HyperLink ID="hypDocEO" runat="server" Text="View Examination Order" Visible="false"
                                                Font-Size="X-Small" Target="_blank" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                Width="30%"></asp:HyperLink>
                                            &nbsp;&nbsp;
                                            <asp:LinkButton ID="lnk_DeleteEOFile" runat="server" Text="Remove File" Visible="false"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                OnClick="lnk_DeleteEOFile_Click"></asp:LinkButton>
                                            <br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ValidationGroup="Common"
                                                ControlToValidate="inpFileEOGA" ErrorMessage="Select File(Examination Order) for Upload."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="inpFileEOGA"
                                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="EOGA" Width="60%" CssClass="Error"></asp:RegularExpressionValidator><br />
                                            <asp:Label ID="lblErrEOAttGA" runat="server" Width="60%"></asp:Label>
                                        </td>
                                    </tr>--%>

                                    <tr id="trManDetails" runat="server">
                                        <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Exporter&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry1" ID="txtExporter" runat="server" TextMode="MultiLine"
                                                MaxLength="200" Width="90%" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                            <asp:Label ID="lblManDetErr" runat="server" Text="Enter Exporter." Visible="false"
                                                Width="60%"></asp:Label>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField3" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtExporter" ErrorMessage="Enter Manufacturer Details."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;">Manufacturer
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry1" ID="txtManufacturer" runat="server" TextMode="MultiLine"
                                                MaxLength="200" Width="90%" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                        </td>
                                    </tr>

                                    <tr id="trManDetails1" runat="server">
                                        <td align="left" style="border-style: none none solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; vertical-align: middle; font-weight: bold;">Total Quantity&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td align="left" colspan="3" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 75%; padding-left: 5px; vertical-align: middle;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry1" ID="txtTotQty" runat="server" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:DropDownList runat="server" ID="drpUnitAll" mode="ComboBox" emptytext="Select units..."
                                                Font-Bold="true" Font-Size="8pt" Width="120px" />
                                            <br />
                                            <asp:Label ID="Label1" runat="server" CssClass="Error" Text="Enter Total Quantity."
                                                Visible="false"></asp:Label><br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtTotQty" ErrorMessage="Enter Total Quantity." Width="60%"
                                                CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Common"
                                                Display="Dynamic" ControlToValidate="drpUnitAll" InitialValue="0" ErrorMessage="Select Unit."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                            <br />
                                        </td>

                                    </tr>
                                    <%--<tr>
                            <td align="right" colspan="4" style="width: 980px padding-left: 5px; vertical-align: middle;">
                                <asp:LinkButton ID="lnkAddImprter" ValidationGroup="None" runat="server" OnClick="lnkAddImprter_Click"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    Visible="false">Add Importer </asp:LinkButton>
                            </td>
                        </tr>--%>
                                    <tr id="tr1" runat="server">
                                        <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IGM/Arrival Date&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry1" ID="txtIGMDate" runat="server" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" Width="60%" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtIGMDate"
                                                TargetControlID="txtIGMDate" OnClientDateSelectionChanged="checkDategreater">
                                            </cc1:CalendarExtender>


                                        </td>
                                        <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;">Gateway IGM Number &nbsp;<span id="astr"><font size="1" color="red">*</font></span>
                                            <%--<asp:Image runat="server" ID="Img_GatewayN" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Enter Gateway IGM Number" />--%>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry" ID="txtIGMNo" runat="server" MaxLength="7" Width="60%"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                            <%--added by nandan rai date (21/01/2016) For PADR Mendotry Wise--%>
                                            <asp:Label runat="server" ID="LblErIGM" CssClass="Error" Visible="false" Text="Enter Gateway IGM No."></asp:Label>
                                            <%-- <asp:RequiredFieldValidator ID="reqField8" runat="server" ControlToValidate="txtIGMNo" 
                                                ErrorMessage="Enter Gateway IGM No." ValidationGroup="Common" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%><%--Commented by nandan rai date(27/01/2016)--%>
                                            <asp:HiddenField ID="hdnKBOE" runat="server" />
                                        </td>
                                    </tr>
                                    <%--Added By Nandan Rai date (25/01/2016) for file attach PADR case --%>
                                    <tr id="tr4" class="tr_tem" runat="server" visible="false">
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
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="Flp_SpecimenLbl"
                                                CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="Common" Width="90%"></asp:RegularExpressionValidator>
                                            <br />
                                            <asp:Label ID="Lbl_CopyLbl" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="Flp_SpecimenCopy"
                                                                CssClass="Error" Display="Dynamic" ErrorMessage="Select Specimen Copy of Label for upload."
                                                                ValidationGroup="GA" Width="90%"></asp:RequiredFieldValidator>--%>
                                        </td>
                                    </tr>

                                    <tr id="tr5" class="tr_tem" runat="server" visible="false">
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
                                                            <asp:HiddenField ID="Hdn_IngredientDtl1" runat="server" />
                                            <asp:LinkButton ID="Lnk_RmIngredientDtl" runat="server" Text="Remove File" Visible="false"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="Lnk_RmIngredientDtl_Click"></asp:LinkButton>
                                            <br />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="Flp_IngredientDtl"
                                                CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="Common" Width="90%"></asp:RegularExpressionValidator>
                                            <br />
                                            <asp:Label ID="Lbl_IngredientDtlBA" runat="server" CssClass="Error" Visible="false"></asp:Label>

                                           <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="Flp_IngredientDtl"
                                                CssClass="Error" Display="Dynamic" ErrorMessage="Select Ingredient details for upload."
                                                Width="90%" ValidationGroup="Common1"></asp:RequiredFieldValidator>--%>

                                        </td>
                                    </tr>
                                    <tr id="tr6" runat="server" visible="false">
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
                                           <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" ValidationGroup="EOGA"
                                                ControlToValidate="Flp_endUsages" ErrorMessage="Select File(End Usage Declaration) for Upload."
                                                CssClass="Error" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator17" runat="server" ControlToValidate="Flp_endUsages"
                                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="EOGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                            <asp:Label ID="Lbl_endUsages" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                    <%--End Nandan Rai--%>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" id="trAddBAPrdHead" visible="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset8" class="login" style="width: 100%">
                                <legend>Importer Vs Bill of Entries</legend>
                                <table width="100%">
                                    <tr id="trAddBAPrdValue" runat="server">
                                        <td align="right" height="20" colspan="4">
                                            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="gvProducts_RowDataBound">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <RowStyle HorizontalAlign="Center" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="IMPORTER" DataField="Importer">
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="BOE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBoE" runat="server" Text='<%#Bind("BillofEntry")%>'></asp:Label><br />
                                                            <asp:HyperLink ID="hypBOE" Target="_blank" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" Text="View Bill of Entry"></asp:HyperLink>&nbsp;&nbsp;&nbsp;  
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:TemplateField>

                                                    <%-- <asp:BoundField HeaderText="BOE" DataField="BillofEntry">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="BOE Date" DataField="BillofEntryDate1">
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="QUANTITY" DataField="Qty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="UNIT" DataField="Unit">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="INVOICE VALUE (In INR)" DataField="InvoiceValue">
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="CONTAINER IDs / Barrels / Boxes" DataField="NoofContainer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="CFS LOCATION">
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnIECODE" Value='<%#Bind("IECODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnImpName" Value='<%#Bind("ImporterName")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnBOEDATE" Value='<%#Bind("BillofEntryDate1")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("DocFile")%>' runat="server" />
                                                            <asp:HiddenField ID="HiddenField2" runat="server" />
                                                            <asp:HiddenField ID="hdnBItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnSr_Num" Value='<%#Bind("Sr_Num")%>' runat="server" />
                                                            <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEditImporterBulk" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" OnClick="lnkEditImporterBulk_Click" Text="EDIT"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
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
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset51" class="login" style="width: 100%;">
                                <legend>Edit Importer Vs Bill of Entries</legend>
                                <%--<asp:UpdatePanel ID="UpdatePanel2" runat="server" RenderMode="Inline">
                        <ContentTemplate>--%>
                                <table border="0" style="border-width: 1px; border-color: Gray; width: 100%"
                                    cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td colspan="4" align="left">
                                            <table border="0" width="100%">
                                                <tr>
                                                    <td height="25" align="left">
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
                                                Enabled="false" AutoPostBack="True" OnTextChanged="txtIECODE_TextChanged" Font-Bold="true" Font-Size="8pt"
                                                onkeypress="return isNumberKey(event);"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtIECODE"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456789">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:Label ID="lblIECODEErr" runat="server" Text="*" ForeColor="Red" Visible="false"></asp:Label><br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="BA"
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
                                        <td id="tdtxtImpVal" runat="server" style="border-style: solid none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:HiddenField ID="hdnImporter" runat="server"></asp:HiddenField>
                                            <%--<asp:TextBox CssClass="textEntry1" ID="txtNameThree" runat="server" MaxLength="50"
                                    Font-Bold="true" Font-Size="8pt" Width="99%" ReadOnly="True"> </asp:TextBox>--%>
                                            <asp:TextBox CssClass="textEntry1" ID="txtNameThree" runat="server" MaxLength="100"
                                                Font-Bold="true" Enabled="false" Font-Size="8pt" Width="99%"></asp:TextBox>
                                            <%--<cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtNameThree"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Importer Name">
                                </cc1:TextBoxWatermarkExtender>--%>
                                            <asp:Label ID="lblNameErr" runat="server" ForeColor="Red" Text="Please Enter Importer Name" Visible="false"></asp:Label><br />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtNameThree" ErrorMessage="Enter Importer Name."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td id="tdtxtIECHead" runat="server" style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                            <b>Bill of Entry No.</b> &nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td id="tdtxtIECVal" runat="server" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOE" Enabled="false" runat="server" MaxLength="7" Width="99%"
                                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtBOE"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:Label ID="lblBOEErr" runat="server" ForeColor="Red" Visible="false"></asp:Label><br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="BA"
                                                Display="Dynamic" ControlToValidate="txtBOE" ErrorMessage="Enter Bill of Entry."
                                                Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegExp5" ValidationGroup="BA" runat="server"
                                                ControlToValidate="txtBOE" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                                Display="Dynamic" ValidationExpression="\d{7}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                        </td>
                                        <td style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none none solid none; border-width: 1px; border-color: #C0C0C0;">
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
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="BA"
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
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="BA"
                                                Display="Dynamic" ControlToValidate="drpUnit" InitialValue="0" ErrorMessage="Select Unit."
                                                Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; padding-left: 5px; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <b>CFS Location</b> &nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:DropDownList ID="drpCFSLocation" runat="server" Width="100%" Font-Bold="true"
                                                Font-Size="8pt">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblCFSLocationErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label><br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="BA"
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
                                        <td style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">Flight No./Container ID&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:TextBox ID="txtNoofCont" runat="server" CssClass="textEntry1" Font-Bold="true"
                                                Font-Size="8pt" MaxLength="40" Width="99%" TextMode="MultiLine"></asp:TextBox>
                                            <%--   <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtNoofCont"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : abcd1234567">
                                </cc1:TextBoxWatermarkExtender>--%>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtNoofCont"
                                                ValidationGroup="BA" Display="Dynamic" ErrorMessage="Enter Container Nos." Width="98%"
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td colspan="2" style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none none solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                            <asp:Label ID="lbl_error" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="TR_ExaminationOrder" runat="server" visible="false">
                                        <td id="Td1" runat="server" colspan="1" style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; font-weight: bold; padding-left: 5px;">Attach Examination Order&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td id="Td2" runat="server" colspan="3" style="border-style: none none solid none; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:FileUpload ID="inpFileEO" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                            <asp:Button ID="btnAttachImpExm" OnClick="btnAttachImpExm_Click" ValidationGroup="ImpDetails"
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
                                    <tr id="TR_BOEAttch" runat="server" visible="false">
                                        <td id="Td3" runat="server" colspan="1" style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; padding-left: 5px; font-weight: bold;">Attach Bill of Entry&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td id="Td4" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:FileUpload ID="inpFileBOE" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                            <asp:Button ID="btnAttachBOE" OnClick="btnAttachBOE_Click" ValidationGroup="ImpDetails"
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
                                                ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                            <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFileBOE"
                                                CssClass="Error" Display="Dynamic" ErrorMessage="Select Bill of Entry for upload."
                                                ValidationGroup="BA" Width="90%"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="TR_EndUsageBond" runat="server" visible="false" style="display: none;">
                                        <td id="Td5" runat="server" colspan="1" style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0; padding-left: 5px; font-weight: bold;">End Usage Declaration&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td id="Td6" runat="server" colspan="3" style="border-style: none none solid solid; border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:FileUpload ID="inpFileEUB" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                            <asp:Button ID="btnAttachEndUsageBond" OnClick="btnAttachEndUsageBond_Click" ValidationGroup="ImpDetails"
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
                                                <asp:Label ID="lblMessage" runat="server" Width="500px"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" style="border-style: none none none none; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:Button ID="lnkAdd" runat="server" CssClass="button" Font-Bold="True" OnClick="lnkAdd_Click"
                                                Text="Update Importer" ValidationGroup="BA" Width="100px" />
                                            &nbsp;&nbsp;
                                <asp:Button ID="lnkCancel" runat="server" CausesValidation="false" CssClass="button"
                                    Font-Bold="True" OnClick="lnkCancel_Click" Text="Cancel" Width="100px" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAddedBillValueGA" runat="server">
                        <td align="left" colspan="4" height="20"></td>
                    </tr>
                    <tr>
                        <td id="trAddGAprdHead" runat="server" align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset3" class="login" style="width: 100%;">
                                <legend>Product(s) Details</legend>
                                <table style="width: 100%;">
                                    <tr id="trAddGAprdValue" runat="server">
                                        <td>
                                            <asp:GridView ID="GVProductGA" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GVProductGA_RowDataBound">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <RowStyle HorizontalAlign="Center" />
                                                <AlternatingRowStyle />
                                                <Columns>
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

                                       
                                        <asp:BoundField HeaderText="Gross Quantity" DataField="GrossQty">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                                     <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                                    <%--end nandan rai --%>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Action
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <%--<asp:HiddenField ID="HiddenAppID" Value='<%#Bind("HSCODE")%>' runat="server" />--%>
                                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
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
                    <tr id="trAddGADetails" runat="server" visible="false">
                        <td colspan="4" width="100%">
                            <fieldset runat="server" id="Fieldset61" class="login" style="width: 100%;">
                                <legend>Edit Product Details </legend>
                                <%--<asp:UpdatePanel ID="UpdatePanel3" runat="server" RenderMode="Inline">
                        <ContentTemplate>--%>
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
                                        <cc1:CalendarExtender ID="CalendarExtender4" runat="server" Format="dd/MM/yyyy" TargetControlID="txtInvoiceDate"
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
                                        <asp:TextBox CssClass="txtManufactureName" ID="txtManufactureName" runat="server" Width="98%"
                                            MaxLength="200" Font-Bold="true" Height="30px" Font-Size="8pt"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="txtWaterMarkMan" runat="server" TargetControlID="txtManufactureName"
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
                                        <cc1:CalendarExtender ID="CalendarExtender5" runat="server" Format="dd/MM/yyyy" TargetControlID="txtpermitDate"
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
                                        <asp:FileUpload ID="flp_certification" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />

                                        <asp:Button ID="btn_AttachCertification" ValidationGroup="GA1" Text="Attach" runat="server" CssClass="button" Width="60px" OnClick="btn_AttachCertification_Click" />
                                        <asp:HyperLink ID="hlnk_viewcertification" Target="_blank" runat="server" Text="View Document"
                                            Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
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
                                <tr id="tr2" class="tr_tem" runat="server" visible="false">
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

                                <tr id="tr3" class="tr_tem" runat="server" visible="false">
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
                                            <%--Added BY nandan rai date (22/01/2016) for PADR case wish attchment --%>
                                            <asp:Label ID="lblMessageGA1" ForeColor="Red" runat="server" Width="500px"></asp:Label><br />
                                            <%--End Nandan Rai--%>
                                            <asp:Label ID="lblMessageGA" ForeColor="Red" runat="server" Width="500px"></asp:Label><br />
                                            <asp:Button ID="lnkUpdateProduct" ValidationGroup="GA" runat="server" Font-Bold="True" OnClick="lnkUpdateProduct_Click"
                                                Text="Update Product" CssClass="button" Width="100px" OnClientClick="return ValidateManfDate()" />
                                            &nbsp;&nbsp;
                                        <asp:Button ID="lnkEditCancel" CausesValidation="false" Font-Bold="True" runat="server"
                                            OnClick="lnkEditCancel_Click" Text="Cancel" CssClass="button" Width="100px" />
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
                                <%-- </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lnkEditProduct" />
                           <%-- <asp:PostBackTrigger ControlID="lnkEditCancel" />
                        </Triggers>
                    </asp:UpdatePanel>--%>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <%-- <asp:Button ID="Btn_SaveDraft" runat="server" Text="Save as Draft" ValidationGroup="Common"
                    CssClass="button" Width="100px" OnClick="Btn_SaveDraft_Click" />&nbsp
                <asp:Button ID="Button1" runat="server" OnClick="btnSubmitApplication_Click"
                    Text="Next" ValidationGroup="Common" CssClass="button" Width="100px" />
                &nbsp;
               <asp:Button ID="Btn_Cncl" runat="server" Text="Cancel" CssClass="button" Width="100px" />--%>
                            <asp:Panel ID="Panel1" Height="250px" runat="server" Style="cursor: move; background-color: #DDDDDD; border: solid 1px Gray; color: Black; display: none; overflow: auto;">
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
                            <cc1:ModalPopupExtender ID="MP_HSCode_Confirmation" runat="server" TargetControlID="Panel1"
                                PopupControlID="Panel1" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td colspan="4" style="margin: 0px; padding: 0px;">
                            <fieldset runat="server" id="Fieldset2" class="login" style="width: 100%;">
                                <legend>CHA’s Representative for Sampling</legend>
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
                                                            Width="150px" Height="20px" ToolTip="Please enter here the name of CHA representative for sampling"
                                                            runat="server" Font-Bold="true"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtRepName"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Name of CHA’s Representative">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal52" runat="server"
                                                            ControlToValidate="txtRepName" ErrorMessage="Name" Display="Dynamic" Width="140px"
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
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepDesignation" Width="150px" Height="20px"
                                                            runat="server" ToolTip="Please enter here the designation of CHA representative"
                                                            MaxLength="40" Font-Bold="true"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtRepDesignation"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                            ControlToValidate="txtRepDesignation" ErrorMessage="Designation" Display="Dynamic"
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
                                                            Font-Bold="true" TextMode="MultiLine" Height="30" Width="200" ToolTip="Please enter here the address of CHA representative"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtRepAddress"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Address of CHA's Representative">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                            ControlToValidate="txtRepAddress" ErrorMessage="Address" Display="Dynamic" Width="98%"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Mobile No." ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRepMobile" Text='<%#Eval("MB") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepMobile" runat="server" Width="150px"
                                                            Height="20px" Font-Bold="true" MaxLength="10" ToolTip="Please enter here the mobile number of CHA representative"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtRepMobile"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex.9999999999">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal31" runat="server"
                                                            ErrorMessage="Enter your mobile number" Display="Dynamic" ControlToValidate="txtRepMobile"
                                                            InitialValue="0" Width="100px" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                        <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtRepMobile" ErrorMessage="Mobile No. should be 10 numeric digits."
                                                            Display="Dynamic" ValidationExpression="\d{10}" Width="100px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Photo ID Proof" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hypView" NavigateUrl='<%#Eval("ID")%>' runat="server" Font-Size="X-Small"
                                                            Font-Names="tahoma" Target="_blank" ForeColor="#3B5998" Font-Bold="True">View Photo ID Proof</asp:HyperLink>
                                                        <asp:HiddenField ID="idProof" Value='<%#Eval("ID")%>' runat="server" />
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <input type="file" id="fuPhotoIDProof" runat="server" style="width: 200px;" /><br />
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal360" runat="server"
                                                            ControlToValidate="fuPhotoIDProof" ErrorMessage="Photo ID Proof" Display="Dynamic"
                                                            Width="100px" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                        <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="fuPhotoIDProof"
                                                            Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,gif,png,jpg,bmp,tif and jpeg files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF|.BMP|.bmp|.tif|.TIF)$"
                                                            ValidationGroup="RCMCBank" Width="170px" CssClass="Error"></asp:RegularExpressionValidator>
                                                        <asp:ValidationSummary ID="ValidationSummary23" ValidationGroup="RCMCBank" runat="server"
                                                            HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False"
                                                            Width="110px" CssClass="Error" />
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

                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <%--      <asp:PostBackTrigger ControlID="ctl00$ContentPlaceHolderMain$GVCHARepresentative$ctl03$btnAOpersonAdd" />--%>
                                        <asp:PostBackTrigger ControlID="GVCHARepresentative" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <div style="text-align: right">
                                    <asp:Label ID="lblCHARepresentative" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                </div>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
            <td colspan="4">
                            <fieldset runat="server" id="Fieldset9" class="login">
                                <legend>Document List</legend>
                    <CDocs:ConsignmentDocs runat="server" ID="Cdocs" />
                </fieldset>
            </td>
        </tr> 
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login" style="width: 100%;" visible="false">
                                <legend>Document List</legend>
                                <table id="TabClarifyBulkMsg" runat="server" visible="false">
                                    <tr>
                                        <td>
                                            <span style="color: Teal; font-size: x-small; font-weight: bold;">Note:In Case of Bulk Import for Common Document Attach Document from Briefcase. If there
                is no Document Present in the Briefcase then Upload it first MyProfile-->Document Briefcase
                
             
                                            </span>
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                    OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="DocID" ItemStyle-Width="5%" HeaderStyle-Width="5%"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Documents">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocName" runat="server" Text='<%#Bind("DocName") %>'></asp:Label>
                                                <asp:Label runat="server" ID="lbl_Type" Font-Bold="true" Font-Names="tahoma" Font-Size="4.5pt"></asp:Label>
                                                <asp:Label ID="lblCompMsg" runat="server" Width="2px" Visible="false" Style="font-weight: bold; color: Red;"
                                                    Text="*"></asp:Label>
                                                <br />
                                                <asp:LinkButton ID="lnkComDoc" Font-Size="X-Small" Font-Names="tahoma" Visible="false"
                                                    ForeColor="#3B5998" Font-Bold="True" runat="server" OnClick="lnkComDoc_Click">Select Documnet from Briefcase</asp:LinkButton>
                                                <asp:HyperLink ID="HypDocFormate" runat="server" Font-Size="10px" Font-Names="tahoma"
                                                    Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">(click here to download format)</asp:HyperLink>
                                                <asp:HiddenField ID="hdnDocUrl" runat="server" Value='<%#Bind("DocPath")%>'></asp:HiddenField>
                                            </ItemTemplate>
                                            <ItemStyle Width="27%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="View">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" Target="_blank">View Document</asp:HyperLink>
                                                <asp:LinkButton ID="lnk_removeFile" runat="server" Text="Remove File" Visible="false"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                    OnClick="lnk_removeFile_Click" OnClientClick="javascript:return GetAlert()"></asp:LinkButton>
                                                <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>
                                                <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocID")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnDocName" runat="server" Value='<%#Bind("DocName")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnUpFlag" runat="server" Value='<%#Bind("UPLOADFlag")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnCommonDoc" runat="server" Value='<%#Bind("CommonDocument")%>'></asp:HiddenField>
                                                <%-- <asp:HiddenField ID="hdnTempDoc" runat="server" Value='<%#Bind("tempDoc")%>'></asp:HiddenField>--%>
                                                <asp:HiddenField ID="hdnTotComDoc" runat="server" Value='<%#Bind("TotComDoc")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnComDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnFileUploadDt" runat="server" Value='<%#Bind("UploadedDt") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnClrUpload" runat="server" Value='<%#Bind("ClrUploaded") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment(s)">
                                            <ItemTemplate>
                                                <input id="inpFile" runat="server" type="file" size="43" onkeypress="return false;"
                                                    onpaste="return false;" title="File size should not Exceed than 3 MB" />&nbsp;
                                                <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="65px"
                                                    OnClick="btnAttach1_Click" ToolTip="File size should not Exceed than 3 MB" /><br />
                                                <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                    ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                    ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                <asp:Label ID="lblErrBOEAttGA" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="53%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">&nbsp;
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset7" class="login" style="width: 100%;">
                                <legend>Preferred Date & Time for Sampling</legend>
                                <table width="100%">
                                    <tr>
                                        <td style="margin-left: 5px; font-weight: bold;" align="left">Preferred Date of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="margin-left: 5px;" align="left">
                                            <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="100" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />

                                            <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="IMG_PerfDate"
                                                TargetControlID="txtPrefferedDate">
                                            </cc1:CalendarExtender>

                                            <%--                                                     <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="100
                                                         "
                                                onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                            
                                            <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtPrefferedDate"
                                                TargetControlID="txtPrefferedDate">
                                            </cc1:CalendarExtender>--%>
                                            <br />
                                            <asp:Label ID="lblErrPrefDate" runat="server" ForeColor="Red" Visible="false" Width="110px"></asp:Label>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtPrefferedDate"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Enter Preferred Date for Sampling"
                                                Width="110px" CssClass="Error"></asp:RequiredFieldValidator>--%> <%--commented by nandan rai date (27/01/2016)--%>
                                            <%--Added By Nandan Rai date (27/01/2016) for check mendatory PADR case --%>
                                            <br />
                                            <asp:Label runat="server" ID="LblErPreDate" CssClass="Error"></asp:Label>
                                        </td>
                                        <td style="width: 25%; margin-left: 5px; font-weight: bold;" align="left">Preferred Time of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="width: 25%; margin-left: 5px;" align="left">
                                            <asp:DropDownList ID="drpTimegap" Width="180" runat="server" ToolTip="Select Preferred Time for Sampling"
                                                emptytext="Select Preffred Time..." Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="09:00 AM to 01:00 PM" Value="09:00 AM to 01:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="02:00 PM to 05:00 PM" Value="02:00 PM to 05:00 PM"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ControlToValidate="drpTimegap"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Select Preferred Time for Sampling"
                                                Width="180px" CssClass="Error"></asp:RequiredFieldValidator>--%> <%--commented by nandan rai date (27/01/2016)--%>
                                            <%--Added By Nandan Rai date (27/01/2016) for check mendatory PADR case --%>
                                            <asp:Label runat="server" ID="LblErDrp" CssClass="Error"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset5" class="login" style="width: 100%;">
                                <legend>Application Approval Status</legend>
                                <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="HSCODE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHS" runat="server" Text='<%#Bind("HSCODE")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HSCODE")%>' />
                                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ITEM")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnPrd" runat="server" Value='<%#Bind("HSCODE")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%#Bind("Rem")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset6" class="login" style="width: 100%;">
                                <legend>Clarification History</legend>
                                <asp:GridView ID="gvNotings" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Date of Clarification">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy" runat="server" Text='<%#Bind("Date")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Clarification By AO/TO/CHA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy0" runat="server" Text='<%#Bind("RemBy")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%--  <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Clarification / Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem0" runat="server" Text='<%#Bind("Clarification")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="tdRemarks" runat="server">
                        <td align="center" style="width: 25%">Remarks&nbsp;<font size="3" color="red">*</font>
                        </td>
                        <td align="left" colspan="3">
                            <asp:TextBox ID="txtRemark" MaxLength="500" Height="50px" Width="500px" TextMode="MultiLine"
                                runat="server"></asp:TextBox>
                            <br />
                            <div align="left" style="width: 980px">
                                <div align="center" runat="server" id="Div_remark" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 500px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lblRemErr" runat="server" Text=" Enter Remark " Visible="false"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <br />
                            
                            <asp:Button ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click"
                                Text="Submit Application" CssClass="button" Width="120px" ValidationGroup="Common" />
                            &nbsp;<asp:Button runat="server" ID="Btn_GoBack" Text=" Go Back " class="button"
                                Visible="false" OnClick="Btn_GoBack_Click" Width="70px" />
                            &nbsp;<input onclick="javascript: location.href = '../CHA/ClarificationAppList.aspx'"
                                type="button" value="Cancel" class="button" style="width: 70px" />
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
                                            <td style="border-style: solid none none none; border-width: 1px; width: 980px border-color: #838B8B">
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
                                                        <asp:BoundField HeaderText="Importer" DataField="IMPORTER" />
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
                                            <td style="border-style: solid none none none; border-width: 1px; width: 980px border-color: #838B8B">
                                                <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                <asp:HiddenField ID="hdnCID" runat="server" />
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
                </div>
            </td>
        </tr>
    </table>
    <%-- *********Added by jitendra as on 02/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; font-size: medium; font-weight: 500;">
        <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br />
        <br />
        Please wait...
    </div>
</asp:Content>

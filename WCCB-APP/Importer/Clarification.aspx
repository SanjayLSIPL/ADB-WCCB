<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="Clarification.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="Importer_Clarification" %>

<%@ Register Src="~/UserControl/ConsignmentDocsClarification.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ImporterDet.ascx" TagName="IMPDetails" TagPrefix="uc" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>
    <script src="../JS/jquery-1.6.min.js" type="text/javascript"></script>

    <style type="text/css">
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

        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
            text-align: center;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function GetAlert() {

            var val = confirm('Are you sure you want to detach the file');
            if (val == true) {
                return;
            }

            else {

                return false;
            }
        }
        //By vaseem for jitendra as on 27_Feb-2014 dboe
        function CheckBOE() {
            var txtCID = document.getElementById("<%=hdnCID.ClientID %>").value;
            var txtval = document.getElementById("<%=txtBOEGA.ClientID %>").value;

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
                        document.getElementById("<%=txtBOEGA.ClientID %>").value = "";
                        document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                    }
                }
            });
        }

        window.onload = function () {
            if (document.getElementById("<%=hdnKBOE.ClientID %>").value == "Y") {
                //alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");

                document.getElementById('astr').style.display = 'none';
                // document.getElementById('holdspan').style.display = 'block';
            }
        }
        function ValidateManfDate() {

            var IGMDate = document.getElementById("<%=txtIGMDate.ClientID %>").value;
            var ManfDate = document.getElementById("<%=txtManfDate.ClientID %>").value;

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
                alert(IGMDate1 + "---------" + IGMDate1);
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
            $('[Id$=lnkUpdateProduct]').click(function () {

                var isValid = false;
                isValid = Page_ClientValidate('GA');

                return isValid;

            });

            //*** Added by nandan rai date 22/01/2016 
            $('[Id$=LblErDrp]').hide();
            $('[Id$=LblErPreDate]').hide();
            $('[Id$=LblErBOE]').hide();
            $('[Id$=LblBoeErDt]').hide();
            $('[Id$=LblErIGM]').hide();
            $('[Id$=LblCFSGADRP]').hide();
            $('[Id$=LblErEndDeclrt]').hide();


            var PADR = '<%=Session["IMPPADR"]%>';
            if (PADR == 'PADR') {
                debugger;

                $('[Id$=lblMessageGA1]').hide();

                $('[Id$=trBOEDetail]').hide();
                $('[Id$=tr1]').hide();
                $('[Id$=Fieldset7]').hide();
                $('[Id$=Fieldset2]').hide();
                $('[Id$=TDCFSLocation]').hide();
                $('[Id$=TDCFSLocationText]').hide();



                $('[Id$=Rqrdfld]').attr('ValidationGroup', 'GA');
                $('[Id$=Rqrdfld1]').attr('ValidationGroup', 'GA');











            }
            else {
                //$('[Id$=tr2]').hide();
                //$('[Id$=tr3]').hide();
                //$('[Id$=TrEndDeclare]').hide();   
                $('[Id$=tr2]').show();
                $('[Id$=tr3]').show();
                $('[Id$=TrEndDeclare]').show();
            }
            $('[Id$=btnSubmitApplication]').click(function () {
                debugger;
                if (PADR == 'PADR') {
                    <%--modife validation group name for  ValidationGroup="Common1" PADR case date (25/01/2016)--%>
                  <%--  ValidatorEnable($("#<%=reqField8.ClientID %>")[0], false);--%>


                }
                else {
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
                        // new add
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
                        // new add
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
                    $('[Id$=LblPADRMSG]').text('Application for PADS');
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
                <table align="left" border="0" cellpadding="5" cellspacing="0" style="border: 1px solid #a1d1ea;"
                    width="100%">
                    <tr>
                        <td style="width: 100%;" colspan="4">
                            <fieldset runat="server" id="Fieldset1" class="login">
                                <legend>Importer Details</legend>
                                <uc:IMPDetails ID="IMP" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4" style="width: 25%">
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Consignment Details</legend>
                                <uc1:ConsignmentDetails ID="Cons" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" height="20" style="width: 25%">&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td align="left" style="width: 25%">&nbsp;
                        </td>
                        <td align="right">&nbsp;
                        </td>
                    </tr>
                    <tr id="trAddedBillHeadGA" runat="server">
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset3" class="login">
                                <legend>Product(s) Details</legend>
                                <asp:GridView ID="gvProductsGA" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%" OnRowDataBound="gvProductsGA_RowDataBound">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:BoundField DataField="HS" HeaderText="HSCODE" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Prd" HeaderText="Product" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ManDet" HeaderText=" Manufacturer/Additional Details"
                                            HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="QTY" HeaderText="Quantity" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PkgsNmbr" HeaderText="Number of Packages" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ScientificName" HeaderText="Scientific Name" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CFSLocation" HeaderText="CFS Location" HeaderStyle-Width="10%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HS")%>' runat="server" />
                                                <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />

                                                <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                                <asp:LinkButton ID="lnkPrdEdit" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnkPrdEdit_OnClick" Text="EDIT"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cerificate of Analysis" Visible="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("prddocfile")%>' runat="server" />
                                                <asp:HyperLink ID="lnkPrdDocView" runat="server" Font-Size="X-Small" Font-Names="tahoma" Target="_blank" ForeColor="#3B5998" Font-Bold="True">View</asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--Added Nandan Rai date 30/01/2016--%>
                                        <asp:TemplateField HeaderText="Label Specimen" Visible="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnaSpecimen" runat="server" Value='<%# Eval("Specimen_label") %>' />
                                                <asp:HyperLink ID="hlnk_Specimen" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ingredient List" Visible="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnaIngredientList" runat="server" Value='<%# Eval("Ingredients_list") %>' />
                                                <asp:HyperLink ID="hlnk_IngredientList" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="End Usage Declaration" Visible="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnEndDeclaration" runat="server" Value='<%# Eval("EndDeclaration") %>' />
                                                <asp:HyperLink ID="hlnk_EndDeclaration" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <%--end nandan rai --%>
                                    </Columns>
                                    <AlternatingRowStyle />
                                </asp:GridView>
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
                                            <div align="center" runat="server" id="Div3" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblprderror" runat="server"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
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
                            <cc1:ModalPopupExtender ID="MP_HSCode_Confirmation" runat="server" TargetControlID="PanelModal"
                                PopupControlID="Panel1" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </td>
                    </tr>
                    <tr id="trAddedBillValueGA" runat="server">
                        <td align="left" colspan="4" height="20"></td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="FD1" class="login">
                                <legend>Consignment Basic Details to be Edit</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: solid solid solid solid;">Port of Entry&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: solid solid solid none;">
                                            <asp:DropDownList ID="drpdwn_PortofEntry" Enabled="false" Mode="ComboBox" EnableViewState="true"
                                                Width="250" runat="server" Font-Bold="true" Font-Size="8pt">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField10" runat="server" ControlToValidate="drpdwn_PortofEntry"
                                                ErrorMessage="Select Port of Entry." InitialValue="0" ValidationGroup="Common"
                                                Width="250" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: solid solid solid none;">CFS Location &nbsp;<span style="color: Red; font-size: x-small;">*</span></td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: solid solid solid none;">
                                            <asp:DropDownList ID="drp_CFSMain" AutoPostBack="true" runat="server" Width="100%"
                                                Font-Bold="true" Font-Size="8pt">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="drp_CFSMain"
                                                ErrorMessage="Select CFS Location." InitialValue="0" ValidationGroup="Common"
                                                Width="250" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid;">Consignment Description
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtConsDesc" TextMode="MultiLine" Width="250"
                                                runat="server" MaxLength="200" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">Mode of Entry&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:DropDownList ID="drpdwn_ModeofEntry" EmptyText="Select mode of entry.." Width="250"
                                                runat="server" Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Value="0" Text="-Select-" />
                                                <asp:ListItem Value="Air" Text="Air" />
                                                <asp:ListItem Value="Land" Text="Land" />
                                                <asp:ListItem Value="Sea" Text="Sea" />
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField11" runat="server" ControlToValidate="drpdwn_ModeofEntry"
                                                ErrorMessage="Select Mode of Entry." InitialValue="0" ValidationGroup="Common"
                                                Width="250" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid;">Exporting Country&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:DropDownList runat="server" ID="ddlSourceCountry" Width="250" ToolTip="Please select Exporting Country"
                                                Font-Bold="true" Font-Size="8pt">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField9" runat="server" ControlToValidate="ddlSourceCountry"
                                                ErrorMessage="Select Source Counry." InitialValue="0" ValidationGroup="Common"
                                                Width="250" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:Label ID="lblErrImpSrcCntry" runat="server" ForeColor="Red" Width="60%"></asp:Label>
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">Transit Country
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:ListBox runat="server" ID="lst_TransitCountry" MultiSelectionSeparator="/" SelectionMode="Multiple"
                                                ToolTip="Press hold Ctrl Key to Select Multiple Country" Width="250" EmptyText="Select transit country..."
                                                Font-Bold="true" Font-Size="8pt"></asp:ListBox>
                                        </td>
                                    </tr>
                                    <%--Added By Nandan Rai date (30/01/2016) for add id in tr --%>
                                    <tr id="trBOEDetail" runat="server">
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid;">Bill of Entry No.&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEGA" Enabled="false" runat="server" MaxLength="7" Width="250"
                                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                            <asp:Label ID="lblErrBOEGA" runat="server" Width="250" CssClass="Error" Text="Enter Bill of Entry."
                                                Visible="false"></asp:Label><br />
                                            <asp:Label ID="lblBOEErrMsg" runat="server" Width="250" CssClass="Error"
                                                Visible="false"></asp:Label>

                                            <%--Added BY Nandan Rai date (27/01/2016) for bill of entry are mandatory without PADR case --%>
                                            <asp:Label runat="server" ID="LblErBOE" CssClass="Error" Text="Enter Bill of Entry No."></asp:Label>
                                            <%--  <asp:RequiredFieldValidator ID="reqField2" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtBOEGA" ErrorMessage="Enter Bill of Entry No." Width="250"
                                                CssClass="Error"></asp:RequiredFieldValidator>--%>   <%-- commented by nandan rai date(27/01/2016)--%>
                                            <br />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Common"
                                                runat="server" ControlToValidate="txtBOEGA" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                                Display="Dynamic" ValidationExpression="\d{7}" Width="60%" CssClass="Error"></asp:RegularExpressionValidator>
                                            <br />
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">Bill of Entry Date&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEDateGA" runat="server" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" Width="250" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                            <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" PopupButtonID="img_Cal"
                                                TargetControlID="txtBOEDateGA" OnClientDateSelectionChanged="checkDategreater">
                                            </cc1:CalendarExtender>
                                            <br />
                                            <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                                Visible="false" Width="60%" CssClass="Error"></asp:Label>
                                            <br />
                                            <%--Added BY Nandan Rai date (27/01/2016) for bill of entry are mandatory without PADR case --%>
                                            <asp:Label runat="server" ID="LblBoeErDt" CssClass="Error" Text="Enter Bill of Entry Date."></asp:Label>
                                            <%--<asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date." Width="250"
                                                CssClass="Error"></asp:RequiredFieldValidator>--%>  <%-- commented by nandan rai date(27/01/2016)--%>
                                        </td>
                                    </tr>
                                    <%--<tr id="TR_ExpManDtls" runat="server" visible="false">
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0;
                                            padding-left: 5px; border-style: none solid solid solid;">
                                            Exporter
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px;
                                            border-style: none solid solid none;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtExporter" runat="server" TextMode="MultiLine"
                                                MaxLength="200" Width="300" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                            <asp:Label ID="lblManDetErr" runat="server" Text="Enter Exporter." Visible="false"
                                                Width="250"></asp:Label>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField3" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtExporter" ErrorMessage="Enter Manufacturer Details." Width="250"
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0;
                                            padding-left: 5px; border-style: none solid solid none;">
                                            Manufacturer
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px;
                                            border-style: none solid solid none;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtManufacturer" runat="server" TextMode="MultiLine"
                                                MaxLength="200" Width="300" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid;">Import Purpose(End User)&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:DropDownList ID="drpdwn_Importpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                Mode="ComboBox" OnSelectedIndexChanged="drpdwn_Importpurpose_SelectedIndexChanged"
                                                Width="250" Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Commercial" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Non-Commercial" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="reqField" runat="server" ControlToValidate="drpdwn_Importpurpose"
                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                Display="Dynamic" Width="250" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <%--<td style="text-align: left; font-weight: bold;
                                            border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            Sub Import Type
                                        </td>--%>
                                        <td colspan="2" style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:DropDownList ID="drpdwn_CImportpurpose" runat="server" EmptyText="Select an import purpose..."
                                                Visible="false" Mode="ComboBox" Width="250" Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Text="Retail" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Industrial" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" ControlToValidate="drpdwn_CImportpurpose"
                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                            <asp:DropDownList ID="drpdwn_NImportpurpose" runat="server" AutoPostBack="true" EmptyText="Select an import purpose..."
                                                Mode="ComboBox" OnSelectedIndexChanged="drpdwn_NImportpurpose_SelectedIndexChanged"
                                                Width="250" Font-Bold="true" Font-Size="8pt" Visible="false">
                                                <asp:ListItem Text="Diplomatic Mission (Not for sale)" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Exhibitor / R&D / Special Events (Not for sale)" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Govt of India" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Others (specify)" Value="4"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator24" runat="server" ControlToValidate="drpdwn_NImportpurpose"
                                                ErrorMessage="Select Import Purpose." InitialValue="0" ValidationGroup="Common"
                                                Display="Dynamic" Width="250" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="TR_OtherPurpose" runat="server" visible="false">
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid; width: 25;">Import Purpose&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td colspan="3" style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none; width: 75;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtImportprpseother" runat="server" TextMode="MultiLine"
                                                MaxLength="200" Width="250" Font-Bold="true" Font-Size="8pt"></asp:TextBox><br />
                                            <asp:Label ID="Label1" runat="server" Text="Enter Exporter." Visible="false"></asp:Label>
                                            <br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtImportprpseother" ErrorMessage="Enter Other Import Purpose."
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="TR_ReImport" runat="server">
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid solid; width: 25;">Purpose of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:DropDownList ID="drpReImpPurpose" Width="250" runat="server" Font-Size="Smaller"
                                                Font-Names="tahoma" Font-Bold="True">
                                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Re Process/Packaging/Labelling For Re Export"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Re Process/Packaging/Labelling For Domestic Market"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="reqValReImport" runat="server" CssClass="Error" Display="Dynamic"
                                                InitialValue="0" ControlToValidate="drpReImpPurpose" ValidationGroup="Common"
                                                ErrorMessage="Select Purpose of ReImport"></asp:RequiredFieldValidator>
                                        </td>
                                        <td style="text-align: left; font-weight: bold; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">Reason of Re-Import&nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                        </td>
                                        <td style="text-align: left; border: 1px solid #C0C0C0; border-color: #C0C0C0; padding-left: 5px; border-style: none solid solid none;">
                                            <asp:TextBox ID="txtReImportRsn" TextMode="MultiLine" runat="server" MaxLength="1000"
                                                Width="250" Font-Bold="true"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqRsnReImport" runat="server" ControlToValidate="txtReImportRsn"
                                                Display="Dynamic" ErrorMessage="Enter Purpose of Re-Import" ValidationGroup="Common"
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="tr1" runat="server">
                                        <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IGM/Arrival Date&nbsp;<font size="1" color="red"></font>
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

                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry" ID="txtIGMNo" runat="server" MaxLength="7" Font-Bold="true"
                                                Font-Size="8pt" Width="250" onkeypress="return isNumberKey(event);"></asp:TextBox><br />

                                            <%--added by nandan rai date (21/01/2016)--%>
                                            <asp:Label runat="server" ID="LblErIGM" CssClass="Error" Text="Enter Gateway IGM No."></asp:Label>
                                            <%--  <asp:RequiredFieldValidator ID="reqField8" runat="server" ControlToValidate="txtIGMNo"
                                                ErrorMessage="Enter Gateway IGM No." ValidationGroup="Common" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%> <%--Commented by nandan rai date(27/01/2016)--%>
                                            <asp:HiddenField ID="hdnKBOE" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td align="left" colspan="4" style="width: 100%">
                            <fieldset runat="server" id="Fieldset7" style="width: 940px;">
                                <legend>Preferred Date & Time for Sampling</legend>
                                <table width="940px">
                                    <tr>
                                        <td style="margin-left: 5px; font-weight: bold;" align="left">Preferred Date of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="margin-left: 5px;" align="left">
                                            <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="200" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                            <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="IMG_PerfDate"
                                                TargetControlID="txtPrefferedDate" OnClientDateSelectionChanged="checkDateless">
                                            </cc1:CalendarExtender>
                                            <br />
                                            <%--<asp:Label ID="lblErrPrefDate" runat="server" Width="110px"></asp:Label>--%>
                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtPrefferedDate"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Enter Preferred Date for Sampling"
                                                Width="110px" CssClass="Error"></asp:RequiredFieldValidator>--%> <%--commented by nandan rai date (27/01/2016)--%>
                                            <%--Added By Nandan Rai date (30/01/2016) for check mendatory PADR case --%>

                                            <asp:Label runat="server" ID="LblErPreDate" CssClass="Error"></asp:Label>
                                        </td>
                                        <td style="width: 25%; margin-left: 5px; font-weight: bold;" align="left">Preferred Time of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td style="width: 25%; margin-left: 5px;" align="left">
                                            <asp:DropDownList ID="drpTimegap" Width="250" runat="server" ToolTip="Select Preferred Time for Sampling"
                                                emptytext="Select Preffred Time..." Font-Bold="true" Font-Size="8pt">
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
                                            <br />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ControlToValidate="drpTimegap"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Select Preferred Time for Sampling"
                                                Width="250" CssClass="Error"></asp:RequiredFieldValidator>--%>  <%--commented by nandan rai date (27/01/2016)--%>
                                            <%--Added By Nandan Rai date (27/01/2016) for check mendatory PADR case --%>
                                            <asp:Label runat="server" ID="LblErDrp" CssClass="Error"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4" style="width: 100%">
                            <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                <asp:Label ID="lblAppMsg" runat="server"></asp:Label>
                            </div>
                            <div align="center" style="width: 100%;">
                                <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                    <asp:Label runat="server" ID="Label2" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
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
                    <tr runat="server" visible="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login">
                                <legend>Document(s) List</legend>
                                <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                    OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="DocID" ItemStyle-Width="5%" HeaderStyle-Width="5%"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Documents" ItemStyle-Width="20%" HeaderStyle-Width="20%">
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
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="View" ItemStyle-Width="20%" HeaderStyle-Width="20%">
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
                                                <%--<asp:HiddenField ID="hdnFileUploadDt" runat="server" Value='<%#Bind("UploadedOn") %>'>
                                                </asp:HiddenField>--%>
                                                <asp:HiddenField ID="hdnClrUpload" runat="server" Value='<%#Bind("ClrUploaded") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment(s)" ItemStyle-Width="55%" HeaderStyle-Width="55%">
                                            <ItemTemplate>
                                                <input id="inpFile" runat="server" type="file" size="50" onkeypress="return false;"
                                                    onpaste="return false;" title="File size should not Exceed than 3 MB" />&nbsp;
                                                <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="68px"
                                                    OnClick="btnAttach_Click" ToolTip="File size should not Exceed than 3 MB" /><br />
                                                <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                    ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                    ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                <asp:Label ID="lblErrBOEAttGA" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td colspan="4">
                            <span style="font-weight: bold; color: Black; font-size: 7pt;">** (C) denotes common
                                document, (N) denotes normal consignment specific document&nbsp; </span>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset5" class="login">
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
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnPrd" runat="server" Value='<%#Bind("HSCODE")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%#Bind("Rem")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset6" class="login">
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
                                        <%--    <asp:TemplateField HeaderText="Product" Visible="false">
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
                        <td align="center" style="width: 25%">Remarks&nbsp;<font size="2" color="red">*</font>
                        </td>
                        <td align="left" colspan="3">
                            <asp:TextBox ID="txtRemark" MaxLength="500" Height="50px" Width="500px" TextMode="MultiLine"
                                runat="server"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtRemark"
                                ValidationGroup="Common" runat="server" ErrorMessage="Please enter remark." Width="250"
                                CssClass="Error"></asp:RequiredFieldValidator>
                            <div align="left" style="width: 100%;">
                                <div align="center" runat="server" id="Div_remark" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 500px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lblRemErr" runat="server" Text=" Enter Remark " Visible="false"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <div align="center" style="width: 100%;">
                                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <div align="center" style="width: 100%;">
                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <asp:Button ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click"
                                Text="Submit Application" ValidationGroup="Common" Width="120px" CssClass="button" />
                            &nbsp;<asp:Button runat="server" ID="Btn_GoBack" Text=" Go Back " class="button"
                                Width="70px" Visible="false" OnClick="Btn_GoBack_Click" />
                            &nbsp;<input onclick="javascript: location.href = '../Importer/ClarificationAppList.aspx'"
                                type="button" value="Cancel" class="button" width="70px" />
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
</asp:Content>

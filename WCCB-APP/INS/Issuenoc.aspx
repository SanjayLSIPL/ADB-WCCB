<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Issuenoc.aspx.cs" Inherits="AO_Issuenoc" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <script src="../JS/DemoScript.js"></script>
    <link href="../Styles/jquery-ui-1.8.17.custom.css" rel="stylesheet" />
    <script src="../JS/Validations.js" type="text/javascript"></script>
   <script type="text/javascript" language="javascript">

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
        .ButtonStyle {
            border: thin solid #C6C3DE;
            background-color: #ECEBFA;
            margin-left: 5px;
            width: auto;
            height: 25px;
            padding-left: 5px;
            padding-right: 5px;
            font-size: 13px;
            font-weight: bold;
            padding-top: 3px;
            padding-bottom: 3px;
            text-align: center;
            color: #636363;
            border-radius: 5px;
            -webkit-border-radius: 5px;
            -moz-border-radius: 5px;
        }

            .ButtonStyle:hover {
                border-color: #726E96;
                color: #636363;
                cursor: pointer;
            }

        .DynamicDialogStyle {
            background-color: #F7FAFE;
            font-size: small;
        }

        label {
            width: 100px;
        }

        .switch-wrapper {
            display: inline-block;
            position: relative;
            top: 3px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Div2").dialog('destroy');
            $("#Div1").hide();
            $("#Div2").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: false,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 600,
                height: 200,
                title: "Assign TO"
            });


            $('#<%=BtnSave.ClientID%>').click(function () {

                var Inspetor = $("#<%=drp_Inspectors.ClientID%>").val();
                var Remark = $("#<%=txtRemark.ClientID%>").val();
                if (Inspetor == '0') {

                    $("#msg").text('Please Select Inspector');
                    return false;

                }
                else if (Remark == "") {
                    $("#msg").text('Please Enter Remark');
                    return false;
                }


                else {
                    $("#dialog").dialog('close')
                    ; return true;
                }



            });
        });




        function showDetail(value) {

            debugger;
            $("#<%=txtRemark.ClientID%>").val("");
            $("#<%=drp_Inspectors.ClientID%>").val("0");
            $("#msg").text('');
            $("#Div2").dialog("open");
            var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
            var SampleID = $(value).attr("title")
            $("#<%=hdnSample.ClientID%>").val(SampleID);
            $("#tblmain").show();
           
        }


        function showDetailLog(value) {

            $("#Div1").dialog('destroy');
            $("#Div1").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: false,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 800,
                height: 200,
                title: "Sample Details"
            });
            $("#Div1").dialog("open");
            $("#Div1").show();
            var SampleID = $(value).attr("title")

            $.ajax({
                type: "POST",
                url: "Issuenoc.aspx/ShowLogDtails",
                data: JSON.stringify({ SampleId: SampleID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $("#tbDetails").empty();
                    $("#tbDetails").append("<tr><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;border-left:1px solid white;'>" + "Sample ID" + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'To Name' + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'Assign Date' + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'TO Rejection Date' + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'TO Remarks' + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'AO Recall Date' + "</td><td style='border-top: 1px solid white;font-weight:bold; border-right: 1px solid white;border-bottom:1px solid white;'>" + 'AO Remarks' + "</td></tr>");
                    for (var i = 0; i < data.d.length; i++) {
                        $("#tbDetails").append("<tr><td style='border-right: 1px solid white;border-bottom:1px solid white;border-left:1px solid white;'>" + data.d[i].sampleid + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].Name + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].AssgnDt + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].RejDt + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].RejRMK + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].RecallDt + "</td><td style='border-right: 1px solid white;border-bottom:1px solid white;'>" + data.d[i].RecallRMK + "</td></tr>");
                    }
                },
                error: function (result) {
                    alert("Error");
                }
            });

        }


    </script>
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <table align="center" width="100%" style="border: 0px solid #808080">
    <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Application(s) for Issue of NOC</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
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
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2012110000XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">
                                                    Sample ID
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                      <asp:TextBox ID="txtSampleID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                            runat="server" TargetControlID="txtSampleID" WatermarkText="Sample ID">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none solid none solid; border-width: 1px; border-color: #C0C0C0; color: #000000; text-align: left; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Applicant name
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid none none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                                                        <asp:TextBox ID="txtApplicantName" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtApplicantName" WatermarkText="Company Name of Applicant">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Inspected By
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid none none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtInspectedBy" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="txtInspectedBy" WatermarkText="Inspection Officer Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <%-- <tr>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        BOE No.
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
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
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                            runat="server" TargetControlID="txtIECODS" WatermarkText="0306001XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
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
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender8"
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
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender9"
                                                            runat="server" TargetControlID="txtBOEToDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>--%>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid; border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma; font-size: small;">Applied From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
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
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small;">Applied To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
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
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Bill of Entry
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtBOE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="TxtBOE" WatermarkText="Bill of Entry">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Exporting Country
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                             <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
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
                            ExpandedSize="150" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="gvApplication" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PagerSettings-Mode="Numeric" runat="server" EmptyDataText="No records found..."
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvApplication_RowDataBound"
                        OnPageIndexChanging="gvApplication_PageIndexChanging" AllowSorting="True" OnSorting="gvApplication_Sorting">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="AppWithDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("AppWithDt")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' /><br />
                                    <asp:HiddenField ID="hdnRowNo" runat="server" Value='<%#Container.DataItemIndex+1 %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" HeaderStyle-Width="8%" ItemStyle-Width="8%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CHA" />
                       <%--     <asp:BoundField HeaderText="Inspected By" DataField="IOM" ItemStyle-Width="10%" HeaderStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="IOM" />--%>
                            <asp:TemplateField HeaderText="Details">
                                <ItemTemplate>
                                   <asp:GridView ID="gvProducts" CssClass="mGrid2" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvProducts_RowDataBound">
                                        <Columns>
                                                                               <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="AppWithDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSampleID" Text='<%#Bind("SampleID")%>'></asp:Label>

                                   <asp:HyperLink ID="HyTO" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;"  ForeColor="Red"  title='<%# Eval("SampleID") %>'  Font-Bold="True" OnClick="showDetailLog(this);"></asp:HyperLink>
                                   <asp:HyperLink ID="HyAO" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;"  ForeColor="Red"  title='<%# Eval("SampleID") %>'  Font-Bold="True" OnClick="showDetailLog(this);">[Recalled by AO]</asp:HyperLink>
                                    <asp:HiddenField ID="hdnRejFlag" runat="server"  Value='<%#Bind("REJFLAG")%>' />
                                    <asp:HiddenField ID="hdnRecallFlag" runat="server"  Value='<%#Bind("RECALLFLAG")%>' />
                                     <asp:HiddenField ID="hdnNoSample" runat="server" Value='<%#Bind("NoofSample")%>' />
                                     <asp:HiddenField ID="hdnTestRSLT" runat="server" Value='<%#Bind("TestResult")%>' />
                                    </ItemTemplate>
                                    </asp:TemplateField>
                                             <asp:BoundField HeaderText="Inspected By" DataField="INSPNAME" ItemStyle-Width="10%" HeaderStyle-Width="10%"/>
                                            <asp:BoundField HeaderText="IMPORTER" DataField="IMP" ItemStyle-Width="17%" />
                                            <asp:BoundField HeaderText="BOE" DataField="BOE" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="HS CODE" DataField="HS" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Product(s) as per Packing List" DataField="ITMDES" ItemStyle-Width="40%" />
                                            <asp:BoundField HeaderText="LABORATORY" DataField="LabName" ItemStyle-Width="10%" Visible="false"/>
                                            <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkNOC" runat="server" Text="Process" Font-Size="X-Small"
                                                        Font-Names="tahoma" Font-Underline="true" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkNOC_Click" />||
                                                    <asp:HyperLink ID="Hy" Visible="false" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;" title='<%# Eval("SampleID") %>' ForeColor="#3B5998" Font-Bold="True" OnClick="showDetail(this);"><u>Assign TO</u></asp:HyperLink>
                                                    <asp:Label id="lblbrk" runat="server" BorderStyle="None">||</asp:Label><br />
                                                    <asp:LinkButton runat="server" ID="lnk_deadApp" OnClick="lnk_deadApp_Click" Text="Mark as Inactive."
                                                        OnClientClick="return confirm('Are you sure to mark this application as dead application?');"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Font-Underline="true"></asp:LinkButton>
                                                    <asp:HiddenField ID="hdnAppID" runat="server" Visible="false" Value='<%#Bind("App_ID")%>' />
                                                    <asp:HiddenField ID="hdnBOE" runat="server" Visible="false" Value='<%#Bind("BOE")%>' />
                                                    <asp:HiddenField ID="hdnItem" runat="server" Visible="false" Value='<%#Bind("Item")%>' />
                                                    <asp:HiddenField ID="hdnSr_Num" runat="server" Visible="false" Value='<%#Bind("Sr_Num")%>' />
                                                    <%--<asp:HiddenField ID="hdnSam" runat="server" Visible="false" Value='<%#Bind("Sampling")%>' />--%>
                                                    <asp:HiddenField ID="hdnHS" runat="server" Visible="false" Value='<%#Bind("HS")%>' />
                                                    <asp:HiddenField ID="hdnCFS" runat="server" Visible="false" Value='<%#Bind("CFS")%>' />
                                                    <asp:HiddenField ID="hdnINVOICE_SR_NO" runat="server" Value='<%#Bind("INVOICE_SR_NO")%>' />
                                                    
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"/>
                                                <ItemStyle Width="35%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="60%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
     <div id="Div2" style="background-color: #3B5998; color: white; width: 500px; height: 150px; visibility:hidden;">




        <table cellpadding="3" cellspacing="3" width="100%" id="tblmain">
            <tr>
                <td><b>Inspection Officer</b>

                </td>
                <td>
                    <asp:DropDownList Width="220px" runat="server" ID="drp_Inspectors">
                    </asp:DropDownList>

                </td>

            </tr>

            <tr>


                <td><b>Remark </b>

                </td>
                <td>

                    <asp:TextBox ID="txtRemark" runat="server" Height="65px" Width="215px" TextMode="MultiLine"></asp:TextBox>

                </td>
            </tr>

            <tr>

                <td align="center" colspan="2">


                    <asp:Button ID="BtnSave" runat="server" class="button" Text="Save" OnClick="btn_Save_Click" />

                    <asp:HiddenField ID="hdnSample" runat="server" />
                    <span id="msg" style="color: red;"></span>

                </td>

            </tr>
        </table>



    </div>
    <div id="Div1" style="background-color: #3B5998; color: white; width: 500px; height: 150px; visibility:hidden;">
        <table id="tbDetails" cellpadding="0" cellspacing="0" width="100%" >

      </table>
            </div>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

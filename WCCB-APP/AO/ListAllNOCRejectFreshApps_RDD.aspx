<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListAllNOCRejectFreshApps_RDD.aspx.cs" Inherits="ListAllNOCRejectFreshApps_RDD" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
   <%-- <script src="../JS/jquery-1.7.1.min.js"></script>--%>
    <script src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <script src="../JS/DemoScript.js"></script>
    <link href="../Styles/jquery-ui-1.8.17.custom.css" rel="stylesheet" />
    <script src="../JS/Validations.js" type="text/javascript"></script>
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
    <script language="javascript" type="text/javascript">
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

    
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Div2").dialog('destroy');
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

            $("#Div3").dialog('destroy');
            $("#Div3").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: false,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 800,
                height: 238,
                title: "Consignment Details"
            });


            $('#<%=BtnSave.ClientID%>').click(function ()
            {
              
                var Inspetor = $("#<%=drp_Inspectors.ClientID%>").val();
                var Remark = $("#<%=txtRemark.ClientID%>").val();
                if (Inspetor == '0') {

                    $("#msg").text('Please Select Inspector');
                    return false;

                }
                else if (Remark == "")
                {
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

            
            $("#<%=txtRemark.ClientID%>").val("");
            $("#<%=drp_Inspectors.ClientID%>").val("0");
            $("#msg").text('');
            $("#Div2").dialog("open");
            var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
            var consignmentID = $(value).attr("title")
            $("#<%=hdnConsignmentId.ClientID%>").val(consignmentID);


        }

        function LogDetails(value) {

            debugger;
            $("#Div3").dialog("open");
            var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
            var consignmentID = $(value).attr("title")

            $.ajax({
                type: "POST",
                url: "FreshApps.aspx/GetDetails",
                data: JSON.stringify({ consignmentID: consignmentID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {

                    $("#tbl").empty();

                    if (r.d.length > 1) {

                        $("#tbl").append("<tr><td style='border-right: 1px solid white;border-bottom: 1px solid white' > <b>ConsignmentID </b></td> <td style='border-right: 1px solid white;border-bottom: 1px solid white'><b>Assigned TO</b></td> <td style='border-right: 1px solid white;border-bottom: 1px solid white'> <b>AO Remark</b>‎</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'><b>INS Remark‎</b></td><td style='border-right: 1px solid white;border-bottom: 1px solid white'><b>Status</b>‎</td> <td style='border-right: 1px solid white;border-bottom: 1px solid white'><b>CreatedOn</b>‎</td></tr>");

                        for (var i = 1; i < r.d.length; i++) {

                            $("#tbl").append("<tr><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][0] + "</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][1] + "</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][2] + "</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][3] + "</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][4] + "</td><td style='border-right: 1px solid white;border-bottom: 1px solid white'>" + r.d[i][5] + "</td></tr>");
                        }
                    }

                    else { $("#tbl").append("<tr><td><span style='color:white'>No Details Available</span>‎</td></tr>"); };


                },
                failure: function (r) {
                    alert(r.d);
                },
                error: function (r) {
                    alert(r.d);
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
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of All Application(s) Submitted for NOC</legend>
                    <%-- <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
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
                                                        Consignment ID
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
                                                <tr>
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
                                                            PopupButtonID="txtBOEFrmDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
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
                                                            PopupButtonID="txtBOEToDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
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
                                                            PopupButtonID="txtSrchFDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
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
                                                            PopupButtonID="txtSrchTDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtSrchTDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                   
                                                <tr>
                                                     <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                         Application Type
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px" colspan="3">
                                                        <asp:DropDownList ID="Ddl_PADR" runat="server" Width="170px">
                                                            <asp:ListItem Value="0" Text="All"></asp:ListItem>
                                                             <asp:ListItem Value="1" Text="NON-PADS"></asp:ListItem>
                                                             <asp:ListItem Value="2" Text="PADS"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                               
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" />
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
                            ExpandedSize="171" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <div>
                        <table align="center">
                          <tr>
<td><asp:Label ID="lblMsg"  runat="server" Text="" ForeColor="red"></asp:Label></td>
                                    </tr>
                            </table>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No New NOC Application(s) Are Available At This Time."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AllNew" Width="100%"
                        OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging"
                        OnSorting="grd_AllNew_Sorting" AllowSorting="True">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%-- <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="chk_Select" />
                                
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lbl_CID"  Text='<%# Bind("AppWithDate") %>'
                                                    ToolTip="Cleck to view the Aplication Details"
                                                    OnClick="lnk_ViewApps_Click" ForeColor="#3B5998"
                                                    Font-Size="X-Small" Font-Bold="true" Font-Underline="false" 
                                                    OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnToAssigned" runat="server" Value='<%#Bind("AssignedFlag")%>' />
                                   <%-- <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label>--%><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' /><br />
                                    <asp:Label ID="lblDeniedbyTO" runat="server" Text='' ForeColor="Red" OnClick="LogDetails(this);" Font-Size="10px" title='<%# Eval("App_ID") %>'  style="cursor:pointer;"></asp:Label>

                                    

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" SortExpression="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <%--<asp:Label runat="server" ID="lblsr" Text='<%#Bind("CNT" %>'></asp:Label>--%>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                              <%--Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR--%>
                             <asp:TemplateField HeaderText="Type">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display:none;"/>
                                    <asp:Label runat="server" ID="Labl_PADS" Text='<%#Bind("PADS") %>'/>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="Application Type" Visible="false">
                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblApp_Type" Text='<%#Bind("App_Type") %>'/>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <%--End Nandan Rai --%>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("Status") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="59%" />
                                <ItemStyle HorizontalAlign="Center" Width="59%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status" Visible="false">
                                <ItemTemplate>

                                     <asp:Label ID="lbl3" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                  <%--  <asp:LinkButton runat="server" ID="LinkButton1" OnClick="lnk_Process_Click" Text="View" OnClientClick="aspnetForm.target ='_self';"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                    <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Process" OnClientClick="aspnetForm.target ='_self';"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>||
                                    <%--<asp:HyperLink ID="Hy" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;" title='<%# Eval("App_ID") %>' ForeColor="#3B5998" Font-Bold="True" OnClick="showDetail(this);">Assign TO</asp:HyperLink>
                                    
                                    <br />
                                    <asp:LinkButton runat="server" ID="lnk_deadApp" OnClick="lnk_deadApp_Click" Text="Mark as Inactive."
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        OnClientClick="return confirm('Are you sure to mark this application as dead application?');"></asp:LinkButton>--%>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("App_ID")%>' />
                                     
                                      <asp:HiddenField ID="Hdncutomeflag" runat="server" Value='<%#Bind("CustomFlag")%>' />
                                     <asp:HiddenField ID="HdnPortID" runat="server" Value='<%#Bind("PortID")%>' />
                                     <asp:HiddenField ID="HdnCFSLocation" runat="server" Value='<%#Bind("CFSLocation")%>' />
                                     
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                            height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_Div1"></asp:Label>
                        </div>
                    </div>
                    <%--  </ContentTemplate>
                    </asp:UpdatePanel>--%>
                    <%-- <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0;">Scrutinization Options</legend>
                        <table width="100%" cellpadding="0" cellspacing="0">
                            <tr>
                                <td align="center" style="border: 1px solid #CCCCCC; width: 15%; font-weight: bold;
                                    color: #575757;">
                                    STATUS
                                </td>
                                <td align="center" style="border-style: solid solid solid none; border-width: 1px;
                                    border-color: #CCCCCC; width: 40%; font-weight: bold; color: #575757;">
                                    REMARKS
                                </td>
                                <td align="center" style="border-style: solid solid solid none; border-width: 1px;
                                    font-weight: bold; color: #575757; border-color: #CCCCCC; width: 20%;">
                                    SAMPLING REQUIRED ?
                                </td>
                                <td align="center" style="border-style: solid solid solid none; border-width: 1px;
                                    font-weight: bold; color: #575757; border-color: #CCCCCC; width: 25%;">
                                    NUMBER OF SAMPLES [RANGE]
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="border-style: none solid solid solid; border-width: 1px;
                                    border-color: #CCCCCC; width: 15%;">
                                    <asp:DropDownList runat="server" ID="drp_Status">
                                        <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td align="center" style="border-style: none solid solid none; border-width: 1px;
                                    border-color: #CCCCCC; width: 40%;">
                                    <asp:TextBox runat="server" Width="390px" TextMode="MultiLine" CssClass="textEntry1"
                                        ID="txt_Remarks"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                        TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                    </cc1:TextBoxWatermarkExtender>
                                </td>
                                <td align="center" style="border-style: none solid solid none; border-width: 1px;
                                    border-color: #CCCCCC; width: 20%;">
                                    <asp:RadioButtonList runat="server" ID="rbtn_SMPLREQ" AutoPostBack="true" RepeatDirection="Horizontal">
                                        <asp:ListItem Selected="True" Text="NO" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="YES" Value="1"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td align="center" style="border-style: none solid solid none; border-width: 1px;
                                    border-color: #CCCCCC; width: 25%;">
                                    MINIMUM
                                    <asp:TextBox runat="server" ID="txt_MinSMPL" Width="40px" CssClass="textEntry1"></asp:TextBox>
                                    MAXIMUM
                                    <asp:TextBox runat="server" ID="txt_MaxSMPL" Width="40px" CssClass="textEntry1"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="4" style="border-style: none solid solid solid; border-width: 1px;
                                    border-color: #CCCCCC">
                                    <br />
                                    <div align="center" style="width: 100%;">
                                        <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                            height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                            font-weight: bold; color: #CC0066;">
                                            <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                                        </div>
                                    </div>
                                    <asp:Button CssClass="button" Width="100px" runat="server" ID="btn_Submit" Text="SUBMIT"
                                        OnClick="btn_Submit_Click" />&nbsp;
                                    <asp:Button CssClass="button" Width="80px" runat="server" ID="btn_Cancel" Text="CANCEL" />
                                </td>
                            </tr>
                        </table>
                    </fieldset>--%>


                     <div id="Div2" style=" display:none; background-color: #3B5998; color: white; width: 500px; height: 150px;">


                 

                        <table cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td> <b>Inspection Officer</b>
                                
                                </td>
                                <td><asp:DropDownList Width="220px" runat="server" ID="drp_Inspectors">
                                </asp:DropDownList>

                                </td>
                              
                            </tr>
							<tr><td colspan="2">&nbsp;</td></tr>

                            <tr>


                                  <td><b>Remark </b>

                                </td>
                                <td>
                               
                                    <asp:TextBox ID="txtRemark" runat="server" Height="65px" Width="215px" TextMode="MultiLine"></asp:TextBox>
                                  
                                </td>
                            </tr>
                             
                            <tr>

                                <td align="center" colspan="2">
                                   
                                     
                                    <asp:Button ID="BtnSave" runat="server"  class="button" Text="Save" OnClick="btn_Save_Click"  />

                                    <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                    <span id="msg" style="color: red;"></span>
                                </td>

                            </tr>
                        </table>


                </div>

                      <div id="Div3" style=" display:none; background-color: #3B5998; color: white;  width: 800px; height: 200px;">


                 <table align="right" id="tbl" width="100%"  cellpadding ="1"cellspacing="1"  style="text-align:center; border:1px solid white" >
                        

                    </table>

                </div>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

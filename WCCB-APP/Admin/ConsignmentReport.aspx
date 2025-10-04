<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ConsignmentReport.aspx.cs" Inherits="Admin_ConsignmentReport" MaintainScrollPositionOnPostback="true"
    Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="JavaScript" type="text/javascript">

        function SearchValidate() {

            var txtSearch = document.getElementById('ctl00_ContentMainINSIDE_txt_Search');
            var drpSearch = document.getElementById('ctl00_ContentMainINSIDE_drp_Search');

            if (drpSearch.value != "0") {
                if (txtSearch.value == "") {

                    alert("Please enter relevant field for the search by.");
                    txtSearch.focus();
                    return false;
                }

                else {
                    return true;
                }

            }

        }


        function GetDetails() {

            var radiolist = document.getElementsByName("<%=radAppSubmit.ClientID%>");
            var tabDate = document.getElementById("<%=tabDate.ClientID %>");
            var radio = ctl00_ContentMainINSIDE_radAppSubmit.getElementsByTagName("input");
            var txtfromDt = document.getElementById("<%=txtAppfileFromDate.ClientID %>");
            var txtToDt = document.getElementById("<%=txtAppfileToDate.ClientID %>");
            for (var x = 0; x < radio.length; x++) {
                if (radio[x].type == "radio" && radio[x].checked) {
                    if (x == 4) {
                        tabDate.style.display = "block";
                    }
                    else {

                        tabDate.style.display = "none";
                        txtfromDt.value = "";
                        txtToDt.value = "";
                    }

                }

            }

        }
    </script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table id="tblmain" runat="server" width="100%" align="center">
        <tr>
            <td align="center" width="100%" colspan="2" style="color: #E5E5E5; background-color: #3B5998;
                font-weight: bold; font-size: large;">
                Query/Track Consignment Details
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" align="center">
                    <tr>
                        <td width="20%" style="text-align: left; border-style: solid solid solid solid; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            &nbsp;&nbsp;Search By
                        </td>
                        <td width="40%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px;">
                            <asp:DropDownList BackColor="#EBEBEB" Width="150px" runat="server" ID="drp_Search"
                                Font-Bold="True" Font-Names="Trebuchet MS" Font-Size="Smaller">
                                <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Consignment ID" Value="CID"></asp:ListItem>
                                <asp:ListItem Text="Importer IE Code / Name" Value="IEC"></asp:ListItem>
                                <%--<asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>--%>
                                <%-- <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>--%>
                                <%--<asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>--%>
                                <asp:ListItem Text="Product HS Code (Description as per BOE)" Value="HSC"></asp:ListItem>
                                <asp:ListItem Text="Bill Of Entry No." Value="BOE"></asp:ListItem>
				<asp:ListItem Text="Sample ID" Value="SAM"></asp:ListItem>
                                <%--<asp:ListItem Text="Custom House Agent" Value="CHA"></asp:ListItem>--%>
                                <%--<asp:ListItem Text="NOC Number" Value="NOC"></asp:ListItem>--%>
                            </asp:DropDownList>
                            <asp:TextBox runat="server" Width="130px" ID="txt_Search" CssClass="textEntry1"></asp:TextBox>
                        </td>
                        <td width="18%" align="left" style="text-align: left; border-style: solid solid solid solid;
                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            &nbsp;&nbsp;&nbsp;Port
                        </td>
                        <td width="82%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            &nbsp;<asp:DropDownList ID="drp_Port" BackColor="#EBEBEB" Width="150px" runat="server"
                                Font-Bold="True" Font-Names="Trebuchet MS" Font-Size="Smaller">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%" style="text-align: left; border-style: solid solid solid solid; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            Application Submitted in
                        </td>
                        <td class="tdLeft" colspan="3">
                            <asp:RadioButtonList ID="radAppSubmit" runat="server" RepeatDirection="Horizontal" Width="80%"
                                onclick="GetDetails()">
                                <asp:ListItem Text="Last fortnight" Value="1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Last One Month" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Last Three Months" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Last Six Months" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Any Other" Value="5"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                </table>
                <table id="tabDate" style="display: none" runat="server" width="100%" align="center">
                    <tr>
                        <td width="35%" style="text-align: left; border-style: solid solid solid solid; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            From Date &nbsp;
                        </td>
                        <td width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px;">
                            <asp:TextBox ID="txtAppfileFromDate" runat="server" Font-Names="Tahoma" Width="170px"
                                onkeypress="return false;" onPaste="return false"></asp:TextBox>
                            <cc1:CalendarExtender ID="Calendarextender2" runat="server" TargetControlID="txtAppfileFromDate"
                                PopupButtonID="txtAppfileFromDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                            </cc1:CalendarExtender>
                            &nbsp;
                        </td>
                        <td width="15%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; font-weight: bold;">
                            To Date&nbsp;
                        </td>
                        <td width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px;">
                            <asp:TextBox ID="txtAppfileToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                onkeypress="return false;" onPaste="return false"></asp:TextBox>
                            <cc1:CalendarExtender ID="Calendarextender3" runat="server" TargetControlID="txtAppfileToDate"
                                PopupButtonID="txtAppfileToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                            </cc1:CalendarExtender>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" align="center" style="border-style: solid solid solid solid; border-width: 1px;
                border-color: #C0C0C0; padding-left: 5px;">
                <asp:Button runat="server" ID="btn_Search" Width="100px" Text="Search" CssClass="button"
                    OnClick="btn_Search_Click" OnClientClick="return SearchValidate();" />
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td align="left" style="width: 80%;">
                            <%-- <asp:CheckBox ID="chk_ConsBDtls" runat="server" />--%>
                            <asp:CheckBoxList ID="chklist" RepeatDirection="Horizontal" runat="server" OnSelectedIndexChanged="chklist_SelectedIndexChanged"
                                AutoPostBack="true" Width="100%">
                                <asp:ListItem Value="0" Text="Consignment Details" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Payment Details" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Visual Inspection Details" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="3" Text="Laboratory Details" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="4" Text="NOC Details" Selected="True"></asp:ListItem>
                            </asp:CheckBoxList>
                        </td>
                        <td align="right" style="width: 20%;">
                            <asp:LinkButton ID="lnkbtn_ExportExl" runat="server" Text="Export to Excel" Font-Size="X-Small"
                                Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="true" Font-Bold="true"
                                OnClick="lnkbtn_ExportExl_Click"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" height="10px">
<b><asp:Label id="lblCnt" runat="server"></asp:Label></b>
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 100%;">
                <asp:DataList runat="server" ID="dtl_ConsignmntDetails" OnItemDataBound="dtl_Consignment_DataBound"
                    Width="100%">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table width="100%" cellpadding="0" cellspacing="0" style="border-style: solid; border-width: 1px;
                            margin: 0; background-color: #939FB0; color: Black;">
                            <tr>
                                <td colspan="6">
                                    <table width="100%" cellpadding="0" cellspacing="0" style="border-style: solid; border-width: 1px;
                                        margin: 0;">
                                        <tr style="margin: 0; padding: 0;">
                                            <td style="border-style: solid; margin: 0; width: 100%; height: 10px; border-width: 1px;
                                                background-color: Green;">
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" colspan="6" style="border-style: solid solid solid solid; width: 100%;
                                    font-family: Tahoma; font-size: smaller; background-color: #cccccc; border-width: 1px;
                                    border-color: #000000; font-weight: bold;">
                                    Consignment Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 3%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    Consignmet ID
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 3%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold">
                                    Application Submitted On
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                    font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                    font-weight: bold">
                                    Application Status
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                    font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                    font-weight: bold">
                                    IGM No.
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                    font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                    font-weight: bold">
                                    Country Of Origin
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                    font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                    font-weight: bold">
                                    Applied By
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; width: 3%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="lblAppNo" Text='<%#Bind("ApplicationID")%>' runat="server"></asp:Label>
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 3%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="lblAppDate" Text='<%#Bind("ApplicationReceivedOn")%>' runat="server"></asp:Label>
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="lblAppSts" Text='<%#Bind("ApplicationStatus")%>' runat="server"></asp:Label>
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="Label1" Text='<%#Bind("IGMNo")%>' runat="server"></asp:Label>
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="lblOCountry" Text='<%#Bind("CountryOfOrigin")%>' runat="server"></asp:Label>
                                </td>
                                <td align="center" style="border-style: solid solid solid none; width: 5%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:Label ID="lblAppliedby" Text='<%#Bind("CHA")%>' runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" id="TB_CnmntDtls" runat="server" cellpadding="0" cellspacing="0"
                            style="border-style: solid; border-width: 1px; margin: 0;">
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 100%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    Consignment Products Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; width: 100%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:GridView ID="gv_ConsDetails" runat="server" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
					     <asp:TemplateField HeaderText="Sl.No." ItemStyle-BorderWidth="1px">
                            			<ItemTemplate>
                                		<asp:Label ID="lblS_no" Font-Bold="true" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            			</ItemTemplate>
                        			</asp:TemplateField>
                                            <asp:BoundField HeaderText="Importer [IECODE]" DataField="IMPORTER" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Bill OF Entry" DataField="BOE" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Bill OF Entry Date" DataField="BOEDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Product Description" DataField="ConsignmentDescription"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Total Quantity" DataField="TotalQty" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Invoice Values (INR)" DataField="InvoiceValue" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" id="TB_Payment" runat="server" cellpadding="0" cellspacing="0"
                            style="border-style: solid; border-width: 1px; margin: 0;">
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 100%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    Consignment Payment Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; border-width: 1px; border-color: #000000"
                                    width="100%">
                                    <asp:GridView ID="GV_Payment" runat="server" AutoGenerateColumns="false" Width="100%">
                                        <Columns>
                                            <asp:BoundField HeaderText="Amount(INR)" DataField="NetAmount" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Bank Name(Branch Name)" DataField="DDIssueBankBrnch"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%"
                                                HeaderStyle-Width="25%" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="DD/Transaction Number" DataField="PGNumber" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="DD/Transaction Date" DataField="DDIssueDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:GridView ID="GV_PaymentM" runat="server" Visible="false" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField HeaderText="Amount (INR)" DataField="MNetAmount" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Bank Name(Branch Name)" DataField="MDDIssueBankBrnch"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%"
                                                HeaderStyle-Width="25%" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="DD/Transaction Number " DataField="MPGNumber" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="DD/Transaction Date" DataField="MDDIssueDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" id="TB_VID" runat="server" cellpadding="0" cellspacing="0" style="border-style: solid;
                            border-width: 1px; margin: 0;">
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 100%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    Visual Inspection Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; width: 100%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:GridView ID="GV_VIDetails" runat="server" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField HeaderText="Inspection Officer Name" DataField="InspOfficerName"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%"
                                                HeaderStyle-Width="25%" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Sample ID" DataField="SampleID" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Product Description" DataField="ConsignmentDescription"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="27%" HeaderStyle-Width="17%"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
					    <asp:BoundField HeaderText="Sample Drawn On" DataField="sampledrownOn" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <%--<asp:BoundField HeaderText="Inspection Date" DataField="InspectionDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />--%>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" id="TB_LabD" runat="server" cellpadding="0" cellspacing="0" style="border-style: solid;
                            border-width: 1px; margin: 0;">
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 100%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    Laboratory Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; width: 100%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:GridView ID="GV_LabDetails" Width="100%" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField HeaderText="Sample ID" DataField="SampleID" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Product Description" DataField="ConsignmentDescription"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="17%" HeaderStyle-Width="17%"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
					    <asp:BoundField HeaderText="Lab Name" DataField="LabName" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Sample Received On" DataField="LabSubmissionDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Lab Report Date" DataField="LabReportDate" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
 						<asp:TemplateField HeaderText="Lab Analysis Reports" ItemStyle-BorderWidth="1px">
                                			<ItemTemplate>
 							<asp:HiddenField ID="hdnSID" runat="server" Value='<%# Bind("SampleID") %>' />                                    
                                    		<asp:LinkButton ID="ReportHTMT" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                       		 ForeColor="#3B5998" Font-Underline="true" Font-Bold="true" Text="View Report"
                                        		OnClick="ReportHTMT_Click" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
							</ItemTemplate>
                                  		</asp:TemplateField>
                               	
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        </table>
                        <table width="100%" id="TB_NOCD" runat="server" cellpadding="0" cellspacing="0" style="border-style: solid;
                            border-width: 1px; margin: 0;">
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid solid solid solid; width: 100%; font-family: Tahoma;
                                    font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                    font-weight: bold;">
                                    NOC/NCC Details
                                </td>
                            </tr>
                            <tr style="margin: 0; padding: 0;">
                                <td align="center" style="border-style: solid; margin: 0; width: 100%; border-width: 1px;
                                    border-color: #000000">
                                    <asp:GridView ID="GV_NocDetails" Width="100%" runat="server" AutoGenerateColumns="false">
                                        <Columns>
					    <asp:BoundField HeaderText="NOC/NCC No." DataField="NOCNo" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Issued On" DataField="NOCIssuedOn" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Product Description" DataField="ConsignmentDescription" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Status" DataField="NOCStatus" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                            <asp:BoundField HeaderText="Remarks" DataField="NOCRemarks" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                    <FooterTemplate>
                    </FooterTemplate>
                </asp:DataList>
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 100%">
                <table width="100%">
                    <tr>
                        <td width="50%" align="left">
                            <asp:LinkButton ID="lnkPrevious" runat="server" Font-Bold="True" NavigateUrl="~/Default.aspx"
                                OnClick="lnkPrevious_Click" Text="<< Previous Page"></asp:LinkButton>
                        </td>
                        <td width="50%" align="right">
                            <asp:LinkButton ID="lnkNext" runat="server" Font-Bold="True" NavigateUrl="~/Default.aspx"
                                OnClick="lnkNext_Click" Text="Next Page >>"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

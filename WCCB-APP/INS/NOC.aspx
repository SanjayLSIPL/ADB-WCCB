<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="NOC.aspx.cs" Inherits="AO_NOC" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <%--<script src="../JS/jquery-1.6.min.js" type="text/javascript"></script>
    <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>
    <script type="text/javascript" language="javascript">
        var timer;
        function blinklink() {
            if (!document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color) {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "red";
            }
            if (document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color == "red") {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "black";
            }
            else {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "red";
            }
            timer = setTimeout("blinklink()", 100);
        }

        function stoptimer() {
            clearTimeout(timer);
        }

        function GetAlert() {
            var txtRemark = document.getElementById('<%=txtAORmk.ClientID %>');
           if (txtRemark.value == '') {
                alert('Please specify reason/remarks for clarification');
                txtRemark.focus();
                
                return false;
            }
            var val = confirm('Are you sure to send the sample to Lab for clarification');
            if (val == true) {
                return;

            }

            else {

                return false;

            }


        }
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

        function ShowAlert() {
            var NOC = $('#<%=Rdlist.ClientID %> input[type=radio]:checked').val();
            if (NOC == 'NOC') {
                var val = confirm('Do you want to issue NOC?');
                if (val == true) {
                    return;
                }
                else { return false; }
            }
            if (NOC == 'Withhold') {
                var val = confirm('Do you want to Withhold NOC?');
                if (val == true) {
                    return;
                }
                else { return false; }
            }

            if (NOC == 'Reject') {
                var val = confirm('Do you want to Reject NOC?');
                if (val == true) {
                    return;
                }
                else { return false; }
            }

            if (NOC == 'OutofScope') {
                var val = confirm('Do you want to mark this application as "Out of Scope"?');
                if (val == true) {
                    return;
                }
                else { return false; }
            }
            if (NOC == 'Testing Result Awaited') {
                var val = confirm('Do you want to mark this application as "Testing Result Awaited"?');
                if (val == true) {
                    return;
                }
                else { return false; }
            }
        }
    </script>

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
    </style>
    <asp:ScriptManager ID="scriptNoc" runat="server">
    </asp:ScriptManager>
    <table width="100%" align="center" cellpadding="3" cellspacing="3">
        <tr>
            <td align="center">
                <asp:Label ID="lblIsKacha" runat="server" Text="" ForeColor="Red" Font-Size="Large"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <fieldset runat="server" id="Fieldset2" class="login" align="center">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%;" class="bold">Container Nos
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_VesselName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">Custom House Agent Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ChaName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">IE Code
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_IECode" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Importer Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppNo" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Applied On Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppDT" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">Bill Of Entry No
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Bill Of Entry Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOEDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Import Type
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%;"><asp:HiddenField runat="server" ID="hdnCustom" /></td>
                            <td align="left" style="width: 25%;">
                                <asp:HiddenField id="hdnAppID" runat="server"/>
                                <asp:HiddenField id="hdnBOE" runat="server"/>
                                <asp:HiddenField id="hdnHSCODE" runat="server"/>
                                <asp:HiddenField id="hdnItem" runat="server"/>
                                <asp:HiddenField id="hdnItemSrNo" runat="server"/>
                                <asp:HiddenField id="hdnINVOICE_SR_NO" runat="server"/>
                            </td>
                            
                        </tr>
                       
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Inspector Assigned Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Inspection Officer
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">Inspection Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Inspection Time From
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Inspection Time To
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                               
                            </td>
                            <td align="left" style="width: 25%; display:none;">
                                <asp:Label ID="lblNOCStatus" runat="server"></asp:Label>
                               
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset3" class="login">
                    <legend>Visual Inspection Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr visible="false" align="left">
                            <td align="left" style="width: 25%; font-weight: bold;">Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Reason For Sample Not Forward Laboratary
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_Reason"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Special Conditions
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblSpecialCondition" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Remarks About Special Conditions
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblSpecialConditionRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Damages
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblDamages" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Remarks About Damages
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblDamagesRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Labeling
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblLabeling" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Remarks About Labeling
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblLabelingRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Physical Item(s) Found
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblPhysical" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Remarks About Physical Items
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblPhysicalRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset4" class="login" visible="false">
                    <legend id="legResult" runat="server">Laboratory Result Detail(s)</legend>
                    <table width="100%" id="tabResult" runat="server">
                        <tr>
                            <td align="center" style="width: 100%; height: 25px;">
                                <asp:GridView Width="100%" ID="gvDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                    EmptyDataText="No Application(s) Found...">
                                    <Columns>
                                        <asp:BoundField HeaderText="Product" DataField="Prd" />
                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-Width="10%"
                                            ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Consignment Description" DataField="ConsDesc" HeaderStyle-Width="14%"
                                            ItemStyle-Width="17%" />
                                        <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-Width="14%"
                                            ItemStyle-Width="14%" />
                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-Width="14%"
                                            ItemStyle-Width="14%" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <span class="login" id="rptsent" runat="server"><strong>Report Sent For Clarification</strong></span>
                                <asp:GridView Width="100%" ID="gridlabClarify" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                    EmptyDataText="No Application(s) Found..." OnRowDataBound="gridlabClarify_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sample ID" DataField="SampleID" ItemStyle-HorizontalAlign="Center"
                                            HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Lab Name" DataField="LabName" ItemStyle-HorizontalAlign="Center"
                                            HeaderStyle-Width="30%" ItemStyle-Width="30%" />
                                        <asp:BoundField HeaderText="Test Result" ItemStyle-HorizontalAlign="Center" DataField="TestResult"
                                            HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:TemplateField HeaderText="Test Report">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypViewRpt" runat="server" Text='<%#Bind("ViewText") %>' Font-Bold="true"
                                                    Font-Names="tahoma" Font-Size="X-Small" NavigateUrl='<%#Bind("RptId") %>' Target="_blank"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle Width="15%" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%--<asp:BoundField HeaderText="Test Report" ItemStyle-HorizontalAlign="Center" DataField="ReportID" HeaderStyle-Width="15%" ItemStyle-Width="15%" />--%>
                                        <asp:BoundField HeaderText="LAB Remark" ItemStyle-HorizontalAlign="Center" DataField="RmrkByLab"
                                            HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                            <asp:BoundField HeaderText="AO/TO Remark" ItemStyle-HorizontalAlign="Center" DataField="RmrkByAO"
                                            HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%; height: 50px; ">
                                 <span  class="login" id="rptFinal" runat="server"><strong>Final Report Uploaded By Lab</strong></span>
                                <asp:GridView Width="100%" ID="GV_Result" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                    EmptyDataText="No Application(s) Found..." OnRowDataBound="GV_Result_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Width="13%" ItemStyle-Width="13%" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSampId" runat="server" Text='<%#Bind("Sample") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Laboratory" HeaderStyle-Width="12%" ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabNm" runat="server" Text='<%#Bind("lab") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField HeaderText="Sample ID" DataField="Sample" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <%-- <asp:BoundField HeaderText="Laboratory" DataField="lab" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Sample Receipt Date" DataField="Date" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%" ItemStyle-HorizontalAlign="Center">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Lab Code" HeaderStyle-Width="13%" ItemStyle-Width="13%" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabCode" runat="server" Text='<%#Bind("LabCode") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnLabId" runat="server" Value='<%#Bind("LabID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="Lab Code" DataField="LabCode" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="StartDate" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="EndDate" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%" ItemStyle-HorizontalAlign="Center" >
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Test Result" HeaderStyle-Width="12%" ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTestResult" runat="server" Text='<%#Bind("Result") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="Test Result" DataField="Result" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Test Report" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>||
                                                <br />
                                                <asp:LinkButton ID="LinkViewParam" runat="server" Text="View Parameters" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" OnClick="LinkViewParam_Click" OnClientClick="aspnetForm.target ='_blank'" ForeColor="#3B5998">
                                                </asp:LinkButton><asp:Label ID="lblBrk" runat="server">||</asp:Label><br />
                                                   <asp:LinkButton ID="lnkViewPNOC" runat="server" Text="View PNOC" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small"   ForeColor="#3B5998" OnClick="lnkViewPNOC_Click">
                                                </asp:LinkButton>
                                                <%-- <asp:HyperLink runat="server" ID="lnk_Parameters" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Parameters" Target="_blank" NavigateUrl='<%# Bind("Para") %>'></asp:HyperLink>--%>
                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%# Bind("Report") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                            <ItemStyle Width="12%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkProcess" Font-Names="tahoma" Font-Bold="true" Font-Size="X-Small"
                                                    runat="server" Text="Seek Clarification" OnClick="LinkProcess_Click" OnClientClick="aspnetForm.target ='_self'"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr id="trKBE" runat="server" visible="false">
            <td>
                <fieldset runat="server" id="fldKachaBOE" class="login" visible="true">
                    <legend id="lgndKBOE" runat="server">IGM Detail(s), Alongwith Clarification(if any)</legend>
                    <div id="dvkboegrd" runat="server">
                        <table width="100%" runat="server" id="tbKboe">
                            <tr>
                                <td colspan="5">
                                    <asp:GridView CssClass="mGrid1" ID="grdKBOEDetails" PageSize="10" AllowPaging="True"
                                PagerSettings-Mode="Numeric" runat="server" Width="100%" AutoGenerateColumns="false" OnRowDataBound="grdKBOEDetails_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Application ID" DataField="ConsignmentId" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                           <%--         <asp:BoundField HeaderText="Bill Of Entry No" DataField="BillOfEntryNo" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                    <asp:BoundField HeaderText="Bill Of Entry Date" DataField="BillOfEntryDate" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />--%>
                                    <%-- <asp:TemplateField HeaderText="Bill Of Entry Document">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnDoc" runat="server" Value='<%# Bind("BOEDocFile") %>' />
                                            <asp:HyperLink ID="lnkview" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>--%>
                                    <asp:BoundField HeaderText="IGM No." DataField="IGMNo" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                     <asp:BoundField HeaderText="IGM DATE" DataField="IGMDATE" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                     <asp:TemplateField HeaderText="Supporting Document(s)">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnDoc" runat="server" Value='<%# Bind("IGMDOC1") %>' />
                                            <asp:HiddenField ID="hdnDoc1" runat="server" Value='<%# Bind("IGMDOC2") %>' />
                                            <asp:HyperLink ID="lnkview" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                            <asp:HyperLink ID="lnkView1" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                            <asp:Image ID="img" runat="server" ImageUrl="../Images/new.gif" Visible="false" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:BoundField HeaderText="Created On" DataField="CreatedOn" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                    <asp:BoundField HeaderText="Created By" DataField="CreatedBy" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                    <asp:BoundField HeaderText="Remarks" DataField="Remarks" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                                                        <%--<asp:BoundField HeaderText="UniId" DataField="UniId" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />--%>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" runat="server" id="KBOECls">
                            <tr>
                                <td style="width: 25px;">
                                    <b>Remarks</b>&nbsp;</td>
                                <td style="width: 40%; text-align: left;">
                                    <asp:TextBox ID="txtremarks" Width="95%" Height="40px" runat="server"></asp:TextBox>
                                </td>

                                <td>
                                    <asp:Button ID="btnsendForClarification" runat="server" CssClass="button" Text="Send For Clarification" OnClick="btnsendForClarification_Click" />
                                </td>
                            </tr>

                        </table>
                    </div>
                    <div id="dvlabl" runat="server" align="center" visible="false">
                        <asp:Label ID="lblboenotupdat" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>
        <tr id="trWBOE" runat="server" visible="false">
            <td>
                <fieldset runat="server" id="WBO" class="login" visible="true">
                    <legend id="Legend1" runat="server">BOE Detail(s), Alongwith Clarification(if any)</legend>
                    <div id="Div1" runat="server">
                        <table width="100%" runat="server" id="Table1">
                            <tr>
                                <td colspan="5">
                                    <asp:GridView CssClass="mGrid1" ID="grdWBOEDetails"
                                        PagerSettings-Mode="Numeric" runat="server" Width="100%" EmptyDataText="No Records(s) Are Available ." AutoGenerateColumns="false" OnRowDataBound="grdWBOEDetails_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Application ID" DataField="ConsignmentId" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                            <asp:BoundField HeaderText="Bill Of Entry No" DataField="BillOfEntryNo" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Bill Of Entry Date" DataField="BillOfEntryDate" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:TemplateField HeaderText="Bill Of Entry Document">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnDoc" runat="server" Value='<%# Bind("BOEDocFile") %>' />
                                                    <asp:HyperLink ID="lnkview" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma">

                                                        <asp:Image ID="img" runat="server" ImageUrl="../Images/new.gif" Visible="false" />
                                                    </asp:HyperLink>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Created On" DataField="CreatedOn" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Created By" DataField="CreatedBy" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />
                                            <asp:BoundField HeaderText="Remarks" DataField="Remarks" HeaderStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />

                                            <%--<asp:BoundField HeaderText="UniId" DataField="UniId" HeaderStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="8%" />--%>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" runat="server" id="trBoeCls">
                            <tr>
                                <td style="width: 25px;">
                                    <b>Remarks</b>&nbsp;</td>
                                <td style="width: 40%; text-align: left;">
                                    <asp:TextBox ID="txtRemarkWBOE" Width="95%" Height="40px" runat="server"></asp:TextBox>
                                </td>

                                <td>
                                    <asp:Button ID="btnsendForClarificationWBE" runat="server" CssClass="button" Text="Send For Clarification" OnClick="btnsendForClarification_Click" />
                                </td>
                            </tr>

                        </table>
                    </div>
                    <div id="dvlabl1" runat="server" align="center" visible="false">
<%-- Added by vishwa 10102014--%>
                        <asp:Label ID="lblboenotupdat1" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" visible="false">
            <td style="width: 100%">
                <fieldset id="fieldNOC" runat="server">
                    <legend>No Objection Confirmation</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr align="left">
                            <td>
                                <p>
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    The above mentioned food consignment was sampled under sample no(s): <strong>
                                        <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> by Authorised
                                    Officer of FSSAI. The Sample (s) was/were analysed by&nbsp; <strong>FSSAI Notified Laboratory</strong>&nbsp;,
                                    and the report(s) was/were received by this organization on: <strong>
                                        <asp:Label ID="lblDate" runat="server"></asp:Label>
                                        
                                    </strong>
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    This office has No Objection if this consignment is released from this port as the
                                    result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                    under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                </p>
                                <br />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <%--   <fieldset id="fieldRejection" runat="server">
                    <legend>Rejection</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr align="left" >
                            <td>
                                The above mentioned food consignment imported by
                                <asp:Label ID="lblImoportedBy" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                                was inspected on
                                <asp:Label ID="lblInspectedOn" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                                by the Authorised Officials of FSSAI.<br />
                                <br />
                                &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;This office requests you to reject
                                the clearance of import of this consignment and not to release it from this port
                                as the result(s) of the inspection/analysis shows that the imported consignment
                                does not confirm to the specifications prescribed under the FSS Act, rules and regulations
                            </td>
                        </tr>
                    </table>
                </fieldset>--%>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" id="tabSampDtl" runat="server" visible="false">
                    <tr>
                        <td>
                            <fieldset>
                                <legend>Rejection Recommendation Details</legend>
                                <asp:GridView Width="100%" ID="gridSampDtls" runat="server" CssClass="mGrid1" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" />
                                        <asp:BoundField HeaderText="Inspection Date" DataField="InspDt" />
                                        <asp:BoundField HeaderText="Inspector Name" DataField="InspOfficerName" />
                                        <asp:BoundField HeaderText="Discrepancy" DataField="RsnSmplNotCollcted" />
                                        <asp:BoundField HeaderText="Inspector Remarks" DataField="DefectDetails" />
                                        <asp:BoundField HeaderText="Recommendation" DataField="Rejection" />
                                        <asp:BoundField HeaderText="Remark on Recommendation" DataField="RmrkForRecommendation" />
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
         <tr>
            <td style="width: 100%">
                <fieldset>
                    <legend>Generate NOC</legend>
                    <asp:RadioButtonList id="Rdlist" runat="server" RepeatDirection="Horizontal" Width="900px">
                    <asp:ListItem Value="NOC" Text="NOC" Selected="True"></asp:ListItem>
                    <asp:ListItem Value="Withhold" Text="Withhold"></asp:ListItem>
                    <asp:ListItem Value="Reject" Text="Reject"></asp:ListItem>
                    <asp:ListItem Value="OutofScope" Text="Out of Scope"></asp:ListItem>
                    <asp:ListItem Value="Testing Result Awaited" Text="Testing Result Awaited"></asp:ListItem>
                    </asp:RadioButtonList>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <fieldset>
                    <legend>Remarks</legend>
                   
                    <asp:TextBox CssClass="textEntry" runat="server" ID="txt_Remarks" Width="100%" Height="30px"
                        TextMode="MultiLine"></asp:TextBox>
                    <%-- </td>
                        </tr>
                    </table>--%>
                </fieldset>
            </td>
        </tr>

 
        <tr>
            <td>
                <table width="100%" id="tabWarning" runat="server" visible="false">
                    <tr>
                        <td align="center">
                            <asp:HyperLink runat="server" ID="hyp_Warning" Font-Bold="true" Font-Size="Small"
                                Font-Names="tahoma" CssClass="blinkytext" Text="WARNING : FOLLOWING DISCREPANCIES DURING VISUAL INSPECTION WERE REPORTED BY INSPECTING OFFICER "></asp:HyperLink>
                            <br />
                            <asp:Label ID="lblInspName" ForeColor="Black" Font-Bold="true" Font-Names="tahoma"
                                Font-Size="Small" runat="server"></asp:Label>
                            ::
                            <asp:Label ID="lblDiscList" ForeColor="Black" Font-Bold="true" Font-Names="tahoma"
                                Font-Size="Small" runat="server"></asp:Label></span>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" id="tabInspectionDtl" runat="server" visible="false">
                    <tr>
                        <td>
                            <fieldset>
                                <legend>Discrepancy Verification Details</legend>
                                <asp:GridView Width="100%" ID="gridDiscDtls" runat="server" CssClass="mGrid1" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" />
                                        <asp:BoundField HeaderText="Comments By AO" DataField="AOComments" />
                                        <asp:BoundField HeaderText="Discrepancy" DataField="Discprepancy" />
                                        <asp:BoundField HeaderText="Inspector" DataField="InspOfficerName" />
                                        <asp:BoundField HeaderText="Verification Date" DataField="VerificationDate" />
                                        <asp:BoundField HeaderText="Remark Verification" DataField="RemarkVerifiedYN" />
                                        <asp:BoundField HeaderText="Remark Rectification" DataField="RemarkRectification" />
                                        <asp:BoundField HeaderText="Status" DataField="discStatus" />
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="TR_Attach" runat="server" visible="false">
            <td>
                <table align="center" width="100%">
                    <tr>
                        <td align="left" height="20" style="width: 30%">Attach Copy Of FSSAI's Approval For This Change<span style="color: Red;">*</span>
                        </td>
                        <td align="left" style="width: 70%">
                            <asp:FileUpload ID="inpFileApproval" runat="server" Width="300px" title="Select" />&nbsp;
                            <asp:Button ID="btnAttachApproval" OnClick="btnAttachApproval_Click" ValidationGroup="Attach"
                                Text="Attach" runat="server" CssClass="button" OnClientClick="aspnetForm.target ='_self'" />
                            <asp:HyperLink ID="hypDocApproval" runat="server" Text="View Attached" Visible="false"
                                Target="_blank" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="true"
                                Font-Bold="true"></asp:HyperLink>
                            &nbsp;&nbsp;
                            <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Visible="false"
                                OnClick="lnk_DeleteFile_Click" Width="150px" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Font-Underline="true" Font-Bold="true"></asp:LinkButton>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="Attach"
                                ControlToValidate="inpFileApproval" ErrorMessage="Select file for upload"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileApproval"
                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX)$"
                                ValidationGroup="Attach"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <asp:Label ID="lblErrlblMessage" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr runat="server" visible="false">
            <td align="center">
                <asp:Button runat="server" CssClass="button" Width="150px" ID="btn_Approve" Text="Submit"
                    OnClick="btn_Approve_Click" OnClientClick="return ShowSendingProgress('A');" />
                &nbsp; &nbsp;
                <asp:Button ID="btnVerifyNoc" runat="server" Width="320px" Text="Assign Inspector To Verify Discrepancy Rectification"
                    CssClass="button" OnClick="btnVerifyNoc_Click"  />
                &nbsp; &nbsp;
                <asp:Button ID="btn_Reject" CssClass="button" Width="80px" runat="server" Text="Reject"
                    OnClientClick="return ShowSendingProgress('R');" OnClick="btn_Reject_Click" />
                &nbsp; &nbsp;
                <asp:Button ID="btn_Cancel" CssClass="button" Width="80px" runat="server" OnClick="btn_Cancel_Click"
                    Text="Cancel"  />
            </td>
        </tr>
        <tr>
            <td>
         <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                </td>
            </tr>
           <tr>
            <td align="center">
                <asp:Button runat="server" CssClass="button" Width="150px" ID="btn_Submit" Text="Submit" OnClientClick="return ShowAlert();"
                  OnClick="btn_Submit_Click"  />
                &nbsp; &nbsp;
                <asp:Button ID="btnCancel1" CssClass="button" Width="80px" runat="server" OnClick="btnCancel_Click1"
                    Text="Cancel"  />
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel ID="updtPnlModal" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="PanelModal" Height="400px" Width="700px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 2px White; display: none; overflow: auto; text-align: center;">
                            <div style="text-align: right; width: 700px;">
                                <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                    ImageUrl="~/Images/error.png" ToolTip="Click here to close" />
                            </div>
                            <table width="700px" border="2px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                <tr style="height: 25px;">
                                    <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Discrepancies Verification Appointment<br />
                                        <hr style="border-bottom: solid 2px white" />
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                            <tr>
                                                <td style="border-style: none; width: 50%; text-align: left; font-size: medium">
                                                    <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    <span style="color: White; font-weight: bold;">Inspector</span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <asp:DropDownList ID="drpInspector" runat="server" Width="300px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <%-- <tr>
                                                <td style="width: 50%; text-align:left; border-style: none;font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Inspection Date</span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <asp:TextBox ID="txtInspDt" runat="server" Width="300px"></asp:TextBox>
                                                   
                                                </td>
                                            </tr>--%>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Verification Date</span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <asp:TextBox ID="txtVerificationDt" Width="300px" runat="server"></asp:TextBox>
                                                     <cc1:CalendarExtender ID="calver" runat="server" TargetControlID="txtVerificationDt" Format="dd/MM/yyyy" CssClass="ajax__calendar_container" OnClientDateSelectionChanged="checkDate"></cc1:CalendarExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                        TargetControlID="txtVerificationDt">
                                                    </cc1:TextBoxWatermarkExtender>
                                                    <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtVerificationDt"
                                                        ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[- /.](0[1-9]|1[012])[- /.](?:19|20)\d\d)$"
                                                        ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" Display="Dynamic">
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Verification Time</span>
                                                </td>
                                                <td style="width: 50%; border-style: none">
                                                    <%--<asp:TextBox ID="txtVerificationTime" Width="300px" runat="server"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="drpTime" runat="server" Width="300px">
                                                        <asp:ListItem>10 AM TO 03 PM</asp:ListItem>
                                                        <asp:ListItem>11 AM TO 04 PM</asp:ListItem>
                                                        <asp:ListItem>12 PM TO 05 PM</asp:ListItem>
                                                        <asp:ListItem>01 PM TO 06 PM</asp:ListItem>
                                                        <asp:ListItem>02 PM TO 07 PM</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">Discrepancies Details</span>
                                                </td>
                                                <td style="width: 50%; border-style: none; text-align: left; padding-left: 23px;">
                                                    <asp:Label ID="lblDiscDtls" runat="server" ForeColor="White" align="left" Width="300px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; text-align: left; border-style: none; font-size: medium">
                                                    <span style="color: White; font-weight: bold;">AO Remark</span>
                                                </td>
                                                <td style="width: 50%; border-style: none;">
                                                    <asp:TextBox ID="txtAoRemark" runat="server" TextMode="MultiLine" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="border-style: none;">
                                                    <asp:Button ID="btnAssignInsp" runat="server" Text="Assign" Width="100px" CssClass="button"
                                                        OnClick="btnAssignInsp_Click" OnClientClick="aspnetForm.target ='_self'" />
                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button" Width="100px"
                                                        OnClick="btnCancel_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="border-style: none; text-align: center;">
                                                    <div align="center" runat="server" id="divDateMsg" visible="false" style="background-color: #66FF66; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300; border-style: none;">
                                                        Verification Date Required
                                                    </div>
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
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="panelClarification" Height="400px" Width="700px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 700px;">
                                    <asp:Button ID="hdnClarifyTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClarification" Width="20px" Height="20px" runat="server"
                                        ImageUrl="~/Images/error.png" ToolTip="Click here to close" OnClick="imgBtnClarification_Click"
                                        CausesValidation="false" />
                                </div>
                                <table width="700px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White;">&nbsp;&nbsp;&nbsp; Sample for Lab clarification <hr style="border-bottom: solid 1px white" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0px" class="imagetable">
                                                <tr>
                                                    <td style="width: 50%; text-align: right; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none; padding-right: 30px;">Sample ID
                                                    </td>
                                                    <td style="border-style: none; width: 50%; text-align: left;">
                                                        <asp:Label ID="lblSampId" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: right; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none; padding-right: 30px;">Lab Code
                                                    </td>
                                                    <td style="border-style: none; width: 50%; text-align: left;">
                                                        <asp:Label ID="lblLabCode" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: right; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none; padding-right: 30px;">Name of Lab
                                                    </td>
                                                    <td style="border-style: none; width: 50%; text-align: left;">
                                                        <asp:Label ID="lblLabNm" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: right; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none; padding-right: 30px;">Analysis Result
                                                    </td>
                                                    <td style="border-style: none; width: 50%; text-align: left;">
                                                        <asp:Label ID="lblAnalysisResult" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: right; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none; padding-right: 30px;">Remarks by Authorised Officer&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%; text-align: left;">
                                                        <asp:TextBox ID="txtAORmk" runat="server" TextMode="MultiLine" Width="250px"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="reqClarifyRmrk" runat="server" ValidationGroup="BA"
                                                            Display="Dynamic" ControlToValidate="txtAORmk" ErrorMessage="Enter Remark"
                                                            Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                        <asp:Button ID="btnSubmitClarify" runat="server" Text="Submit" Width="100px" OnClick="btnSubmitClarify_Click"
                                                            CssClass="button" OnClientClick="javascript:return GetAlert();aspnetForm.target ='_self'" />
                                                        <asp:Button ID="btnCancelClarify" runat="server" Text="Cancel" Width="100px" OnClick="btnCancelClarify_Click"
                                                            CssClass="button" OnClientClick="aspnetForm.target ='_self'" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divSampMsg" visible="false" style="background-color: #66FF66; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300; border-style: none;">
                                                            Sample Sent for Clarification Successfully
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <cc1:ModalPopupExtender ID="MPEClarification" runat="server" TargetControlID="hdnClarifyTargetControl"
                                PopupControlID="panelClarification" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
    </table>
    <%-- *********Added by jitendra as on 29/04/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
             Please wait ... 
    </div>


</asp:Content>

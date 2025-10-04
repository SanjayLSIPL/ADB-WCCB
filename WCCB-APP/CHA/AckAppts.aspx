<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AckAppts.aspx.cs" Inherits="CHA_AckAppts" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript">
        function GetAlert() {

            var val = confirm('By acknowledging you are confirming that you/your representative will be present at the  location on the appointment date time. Proceed ?');
            if (val == true) {
                return;

            }

            else {

                return false;

            }


        }

        function DateTimeAlert() {

            var val = confirm('As you are Acknowledging after 11 AM, Your Appointment Date and Time will be Re-assigned by AO ?');
            if (val == true) {
                return;

            }

            else {

                return false;

            }


        }
        function PassedDateTimeAlert() {

            var val = confirm('You can not acknowledge this appointment because appointment date has been passed. Please send a new request for appointment.');
            if (val == true) {
                return false;

            }

            else {

                return false;

            }


        }


        //        function GetMessage() {

        //            var txtDate = document.getElementById('<%=txtAppntmntDt.ClientID %>');
        //            var lblMsg = document.getElementById('<%=lblMessage.ClientID %>');
        //            if (txtDate.value == 'DD/MM/YYYY') {
        //                lblMsg.style.display = 'inherit';
        //                return false;


        //            }



        //        }


    </script>

    <style type="text/css">
        .QuickLinksFlyoutPopup
        {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }
        .list
        {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
        .style1
        {
            height: 18px;
        }
    </style>
    <fieldset>
        <legend>Acknowledge Appointments</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td style="margin-left: 5px;" align="left">
                    <asp:ScriptManager ID="scriptMngr1" runat="server">
                    </asp:ScriptManager>
                    <asp:GridView ID="gridAcknowledgeAppointmnt" runat="server" Width="100%" CssClass="mGrid1"
                        AutoGenerateColumns="false" EmptyDataText="No Acknowledge Appointments found"
                        PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" EmptyDataRowStyle-HorizontalAlign="Center"
                        OnRowDataBound="gridAcknowledgeAppointmnt_RowDataBound" OnPageIndexChanging="gridAcknowledgeAppointmnt_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" />--%>
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                    <asp:HiddenField ID="hdnAppointDt" runat="server" Value='<%#Bind("AppointmentDtCheck") %>' />
                                    <asp:HiddenField ID="hdnCfsLoc" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer">
                                <ItemTemplate>
                                    <asp:GridView ID="gridImp" runat="server" AutoGenerateColumns="false" Width="100%"  EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Company Name" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("ComapnyName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="IECODE" DataField="IECODE" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small" />
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                   <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                            </asp:TemplateField>
                          <%--  <asp:BoundField HeaderText="Importer" DataField="ComapnyName" />--%>
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <%-- <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-Width="15%" />--%>
                            <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                   <%--OnClientClick="javascript:return GetAlert()"--%>
                                    <asp:LinkButton ID="linkAcknowledge" runat="server" OnClick="linkAcknowledge_Click"
                                        Text="Acknowledge" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false"  ></asp:LinkButton>||<br />
                                    <asp:LinkButton ID="linkNewAppntmnt" runat="server" OnClick="linkNewAppntmnt_Click"
                                        Text="Request New Appointment" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false"></asp:LinkButton>||<br />
                                    <asp:LinkButton ID="linkAppntHistory" runat="server" OnClick="linkAppntHistory_Click"
                                        Text="View History" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false">
                                    </asp:LinkButton>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Left" Width="17%" />
                                <ItemStyle HorizontalAlign="Left" Width="17%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                                text-align: center;">
                                <div style="text-align: right; width: 800px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998;
                                            color: White">
                                            &nbsp;&nbsp;&nbsp; Request for Appointment for Visual Inspection<hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0px" class="imagetable">
                                                <tr>
                                                    <%--  <td colspan="4" style="border-style: solid none none none; border-width: 1px; width: 100%;
                                                        border-color: #838B8B">
                                                        <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    </td>--%>
                                                    <td colspan="2" style="border-style: none;">
                                                        <asp:GridView ID="gridAppointment" runat="server" Width="100%" CssClass="mGrid1"
                                                            AutoGenerateColumns="false" EmptyDataText="No Acknowledge Appointments found"
                                                            EmptyDataRowStyle-HorizontalAlign="Center">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Consignment ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exporting Country">
                                                                    <ItemTemplate>
                                                                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="CFS Location">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblCfsLocationNwAppnt" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Importer" DataField="ComapnyName" ItemStyle-Width="20%" />
                                                                <asp:TemplateField HeaderText="Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <%--  <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center" />--%>
                                                                <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center"
                                                                    ItemStyle-Width="10%" />
                                                                <asp:BoundField HeaderText="Appointment Status" DataField="STATUS" ItemStyle-Width="10%" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                               <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Enter New Appointment Date (DD/MM/YYYY)&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:TextBox ID="txtAppntmntDt" runat="server" Width="300px"></asp:TextBox>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="reqApptDt" ControlToValidate="txtAppntmntDt"
                                                            Display="Dynamic" ErrorMessage="Enter Appointment Date" ValidationGroup="GP1"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                        <%-- <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />--%>
                                                        <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy"  
                                                            TargetControlID="txtAppntmntDt" PopupPosition ="BottomLeft" CssClass="ajax__calendar_container">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                            TargetControlID="txtAppntmntDt">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtAppntmntDt"
                                                            ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](?:19|20)\d\d)$"
                                                            ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" Display="Dynamic" CssClass="Error"
                                                            ValidationGroup="GP1">
                                                        </asp:RegularExpressionValidator>
                                                        <%-- <asp:RequiredFieldValidator ID="reqAppntDt" Display="Dynamic" runat="server" ErrorMessage="Date Required" ControlToValidate="txtAppntmntDt">                                                        
                                                        </asp:RequiredFieldValidator>--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Select New Appointment Time&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:DropDownList ID="drpAppointTime" runat="server" Width="300px">
                                                            <asp:ListItem>9 AM To 1 PM</asp:ListItem>
                                                            <asp:ListItem>2 PM To 5 PM</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Reason(s) for New Appointment Request&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" MaxLength="1000"
                                                            Width="300px"></asp:TextBox><br />
                                                        <asp:RequiredFieldValidator runat="server" ID="reqRemark" ControlToValidate="txtReason"
                                                            Display="Dynamic" ErrorMessage="Enter Reason for New Appointment Request" ValidationGroup="GP1"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                        <%-- <asp:RequiredFieldValidator ID="reqValReason" runat="server" ControlToValidate="txtReason"
                                                            ErrorMessage="Please enter reason">
                                                        </asp:RequiredFieldValidator>--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="100px" OnClick="btnSubmit_Click"
                                                            CssClass="button" ValidationGroup="GP1" />
                                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" Width="100px" OnClick="btnCancel_Click"
                                                            CssClass="button" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            New Request Sent To AO
                                                        </div>
                                                        <asp:Label ID="lblMessage" runat="server" Text="Date Required" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divDateMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            Appointment Date Required
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divVal" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            Appointment Date Cannot be before than Todays date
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
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

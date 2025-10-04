<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Process_AckAppnts_Reject.aspx.cs" Inherits="CHA_Process_AckAppnts_Reject" %>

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

    </script>

      <script type="text/javascript">
              function SelectheaderItemCheckboxes(headerchk) {
             
              var GridVwHeaderChckbox = document.getElementById("<%=gvPrd.ClientID %>");
            if (headerchk.checked) {
               
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        var inputs = GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT");
                        inputs[0].checked = true;
                   
                    }
                }
                else {
               
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        var inputs = GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT");
                        inputs[0].checked = false;
                       

                    }
                }
              }
    
    </script>
    <script type="text/javascript">
        function UncheckParent(obj) {
            var GridVwHeaderChckbox = document.getElementById("<%=gvPrd.ClientID %>").header;
            CheckBox ChkBoxHeader = (CheckBox)GridVwHeaderChckbox.HeaderRow.FindControl("chkBxHeader");
            var isUnchecked = obj.checked;
            if (isUnchecked == false) {
            
            }
            else { alert("it is checked"); }
        }
     </script>
 

  <fieldset>
        <legend>Acknowledge Appointments for samples Rejected by TO/Lab</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td style="margin-left: 5px;" align="left">
                    <asp:ScriptManager ID="scriptMngr1" runat="server">
                    </asp:ScriptManager>
                  
                    <table width="100%" cellpadding="0" cellspacing="0" id="tblAppid" runat="server">
                        <tr>
                            <td height="20" align="right" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 20%; font-weight: bold; text-align: left; padding-left: 5px;">Application No :
                            </td>
                            <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px solid #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; padding-left: 5px;">
                                <asp:Label ID="lblApplication" runat="server"
                                    Width="87%" Font-Bold="False"></asp:Label>

                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="margin-left: 5px;" align="left">


                    <asp:GridView ID="gvPrd" runat="server"
                        Width="100%" CssClass="mGrid1"
                        AutoGenerateColumns="False" EmptyDataText="No Acknowledge Appointments found" AllowPaging="True" PagerStyle-CssClass="pgr" EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvPrd_RowDataBound" EnableModelValidation="True">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Select" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkBxSelect" onclick="javascript:UncheckParent(this);" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkBxHeader" onclick="javascript:SelectheaderItemCheckboxes(this)" runat="server" />
                                    <%-- Select All--%>
                                </HeaderTemplate>
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="50%" HeaderStyle-Width="50%" ItemStyle-HorizontalAlign="Left" >
<HeaderStyle Width="50%" HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>

<ItemStyle HorizontalAlign="Left" Width="50%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-Width="10%" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" >
<HeaderStyle Width="10%" HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>

<ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-Width="10%" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" >
<HeaderStyle Width="10%" HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>

<ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Appointment Date" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small" ItemStyle-Width="30%" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnCFS" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ItemCode") %>' />
                                    <asp:HiddenField ID="hdnAppointDt" runat="server" Value='<%#Bind("AppointmentDtCheck") %>' />
                                   <asp:HiddenField ID="hdnApptType" runat="server" Value='<%#Bind("AppointmentType") %>' />
                                </ItemTemplate>

<HeaderStyle Width="30%" HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>

<ItemStyle HorizontalAlign="Center" Font-Bold="True" Font-Size="X-Small" Width="30%"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>

<EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>

<PagerStyle CssClass="pgr"></PagerStyle>
                    </asp:GridView>
                    <asp:HiddenField ID="hdnChkSelectAll" runat="server" Value="0" />
                </td>
            </tr>
            <tr>
                <td>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>

                </td>
            </tr>

            <tr style="height: 50px" id="trSubmit" runat="server">
                <td align="center" colspan="2">
                    <asp:Button ID="btnAcknowledge" CssClass="button" Width="100px" runat="server" Text="Acknowledge"
                        OnClick="btnAcknowledge_Click"  />
                    &nbsp;&nbsp;<asp:Button Width="180px" CssClass="button" ID="btnNewAppntmnt" runat="server"
                        Text="Request New Appointment"
                        ToolTip="Click Here To Reject Custom House Agent(CHA) Registration" OnClick="btnNewAppntmnt_Click" />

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
                            <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 800px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Request for Appointment for Visual Inspection<hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="margin-left: 10px; padding-left: 9px; padding-right: 9px; padding-top: 10px;" align="left">

                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td height="20" align="right" style="border-style: solid; color: white; border-width: 1px; border-color: #C0C0C0; width: 20%; font-weight: bold; text-align: left; padding-left: 10px; background-color: #3B5998">Application No :
                                                    </td>
                                                    <td align="left" style="border-left: 1px none #C0C0C0; color: white; border-right: 1px solid #C0C0C0; border-top: 1px solid #C0C0C0; border-bottom: 1px solid #C0C0C0; text-align: left; padding-left: 10px; background-color: #3B5998;">
                                                        <asp:Label ID="lblApptid" runat="server"
                                                            Width="87%" Font-Bold="False"></asp:Label>

                                                    </td>
                                                </tr>
                                            </table>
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
                                                                <asp:TemplateField HeaderText="Product">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="50%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="50%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="HS Code">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblHS" runat="server" Text='<%#Bind("HS") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="CFS Location">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblCfsLocationNwAppnt" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>

                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none;">Enter New Appointment Date (DD/MM/YYYY)&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:TextBox ID="txtAppntmntDt" runat="server" Width="300px"></asp:TextBox>
                                                        <br />
                                                        <asp:RequiredFieldValidator runat="server" ID="reqApptDt" ControlToValidate="txtAppntmntDt"
                                                            Display="Dynamic" ErrorMessage="Enter Appointment Date" ValidationGroup="GP1"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                        <%-- <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />--%>
                                                        <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy"  
                                                            TargetControlID="txtAppntmntDt" CssClass="ajax__calendar_container" PopupPosition ="BottomLeft">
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
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none;">Select New Appointment Time&nbsp;<font size="1" color="red">*</font>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:DropDownList ID="drpAppointTime" runat="server" Width="300px">
                                                            <asp:ListItem>9 AM To 1 PM</asp:ListItem>
                                                            <asp:ListItem>2 PM To 5 PM</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998; color: White; border-style: none;">Reason(s) for New Appointment Request&nbsp;<font size="1" color="red">*</font>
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
                                                        <div align="center" runat="server" id="divMsg" visible="false" style="background-color: #66FF66; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300; border-style: none;">
                                                            New Request Sent To AO
                                                        </div>
                                                        <asp:Label ID="lblMessage" runat="server" Text="Date Required" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divDateMsg" visible="false" style="background-color: #66FF66; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300; border-style: none;">
                                                            Appointment Date Required
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divVal" visible="false" style="background-color: #66FF66; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300; border-style: none;">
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


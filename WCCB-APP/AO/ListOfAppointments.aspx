<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ListOfAppointments.aspx.cs" Inherits="AO_ListOfAppointments" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Appointment(s) for Visual Inspection</legend>
                   
                    <asp:GridView ID="grd_ListOfAppoitments" runat="server" AutoGenerateColumns="false"
                         EmptyDataText="No application(s) Available at this time..!"
                        CssClass="mGrid1" Width="100%" 
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="grd_ListOfAppoitments_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ConsignmentID">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignID" runat="server" Text='<%#Bind("C_ID") %>'></asp:Label>
                                    
                                   
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Inspector">
                                <ItemTemplate>
                                    <asp:Label ID="lblInspector" runat="server" Text='<%#Bind("InspOfficerName") %>'></asp:Label>
                                    
                                   
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                              
                            <asp:BoundField HeaderText="Appointment Date" DataField="appntDt" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:BoundField HeaderText="Appointment Time" DataField="appntTime" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:TemplateField HeaderText="CFS Location">
                            <ItemTemplate>
                            <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>

                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                             <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample ID">
                            <ItemTemplate>
                            <asp:Label ID="lblSampleID" runat="server" Text='<%#Bind("Sampleid") %>'></asp:Label>
                                <asp:HiddenField ID="date" runat="server"  Value='<%#Bind("AppntDate") %>'/>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                             <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                           <%-- <asp:TemplateField HeaderText="Product and Sample Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridSampDtls" Width="100%" runat="server" AutoGenerateColumns="false"
                                        EmptyDataRowStyle-HorizontalAlign="Center" CssClass="mGrid1">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsrNo" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                             <asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Product" DataField="Description" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Rad. Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                DataField="NoofRadSamples" ItemStyle-Width="12%" />
                                            <asp:BoundField HeaderText="Normal Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                DataField="NoofSample" ItemStyle-Width="12%" />
                                            <asp:TemplateField HeaderText="Container ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblContId" runat="server" Text='<%#Bind("ContainerTobeGrounded") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="49%" />
                             <ItemStyle HorizontalAlign="Center" Width="49%" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    
                                   <asp:LinkButton runat="server" ID="lnkProcess" OnClick="lnkProcess_Click" Text="Edit/Update Appointment"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        CausesValidation="false"></asp:LinkButton><br />
                                    
                                     
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                <ItemStyle HorizontalAlign="Center" Width="6%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
      <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="400px" Width="990px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray;  overflow: auto;
                                text-align: center;">
                                <div style="text-align: right; width: 990px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="990px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium;
                                            font-weight: bold; background-color: #3B5998; color: White">
                                            &nbsp;&nbsp;&nbsp; Update Inspector for Visual Inspection<hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0" class="imagetable"
                                                id="tabAppointment" runat="server">
                                              <%--  <tr>
                                                   
                                                    <td style="border-style: none;">
                                                        <asp:GridView ID="gridNewAppointment" runat="server" Width="100%" CssClass="mGrid1"
                                                            AutoGenerateColumns="false" EmptyDataText="No Acknowledge Appointments found"
                                                            EmptyDataRowStyle-HorizontalAlign="Center">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Consignment ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                     <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exporting Country">
                                                                    <ItemTemplate>
                                                                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                 <asp:TemplateField HeaderText="CFS Location">
                                                                    <ItemTemplate>
                                                                      <asp:Label ID="lblCFS" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Importer" DataField="ComapnyName"  ItemStyle-Width="20%" />
                                                                <asp:TemplateField HeaderText="New Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Time from " DataField="TimeFrom" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                                                <asp:BoundField HeaderText="TimeTo" DataField="TimeTo" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>--%>
                                                <tr>
                                                    <td style="border-style: none;">
                                                        <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                                                            padding-left: 2px; padding-right: 2px;">
                                                            <legend style="margin: 0;"><span style="color: White;">Inspector Assignment</span>
                                                            
                                                            </legend>
                                                            <table cellpadding="0" cellspacing="0" width="100%">
                                                                <tr>
                                                                    <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px; text-align: left;">
                                                                        <span style="color: White;">Inspection Officer</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        height: 25px; width: 25%; padding-right:40px;">
                                                                        &nbsp; &nbsp;<asp:DropDownList runat="server" ID="drpInspector">
                                                                        </asp:DropDownList><br />
                                                                        <asp:RequiredFieldValidator ValidationGroup="common" InitialValue="-Select-" ID="reqInspector" runat="server" 
                                                                        ErrorMessage="Select Inspection Officer" ControlToValidate="drpInspector" CssClass="Error" Display="Dynamic">
                                                                        </asp:RequiredFieldValidator>
                                                                    </td>
                                                                    <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Date (DD/MM/YYYY)</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                                                        border-color: #C0C0C0; height: 25px; width: 25%;">
                                                                        &nbsp;&nbsp;
                                                                        <asp:TextBox runat="server" Width="180px" ID="txtReqestAppntDt"></asp:TextBox><br />
                                                                        <asp:RequiredFieldValidator ValidationGroup="common" ID="reqRqstAppntDt" runat="server" 
                                                                        ErrorMessage="Enter Appointment Date" ControlToValidate="txtReqestAppntDt" CssClass="Error" Display="Dynamic">
                                                                        </asp:RequiredFieldValidator>
                                                                        <asp:HiddenField ID="hdnAppointmntDt" runat="server" />
                                                                        <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                                            TargetControlID="txtReqestAppntDt">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtReqestAppntDt"
                                                                            Display="Dynamic"  ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](?:19|20)\d\d)$"
                                                                            ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" CssClass="Error" ValidationGroup="common">
                                                                        </asp:RegularExpressionValidator>
                                                                       
                                                                        
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Time From</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        height: 25px; width: 25%;">
                                                                        &nbsp;
                                                                        <asp:DropDownList Width="50px" ID="drpRqstHHFrom" runat="server">
                                                                            <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                                                            <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                                                            <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                                                            <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                                                            <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                                                            <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                                                            <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                                                            <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                                                            <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                                                            <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                                                            <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                                                            <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstMinFrom" runat="server">
                                                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstAMFrom" runat="server">
                                                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        text-align: left; height: 25px; width: 25%;">
                                                                        <span style="color: White;">Appointment Time To</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="width: 25%; border-style: none solid solid none; height: 25px; border-width: 1px;
                                                                        border-color: #C0C0C0;">
                                                                        &nbsp;
                                                                        <asp:DropDownList Width="50px" ID="drpRqstHHTo" runat="server">
                                                                            <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                                                            <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                                                            <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                                                            <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                                                            <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                                                            <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                                                            <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                                                            <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                                                            <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                                                            <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                                                            <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                                                            <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstMinTo" runat="server">
                                                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:DropDownList Width="50px" ID="drpRqstAMTo" runat="server">
                                                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                                                        text-align: left; border-width: 1px; border-color: #C0C0C0;">
                                                                        <span style="color: White;">Remarks</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                                                        border-color: #C0C0C0;">
                                                                        <asp:TextBox runat="server" ID="txtRequestRemark" Width="99%" TextMode="MultiLine"
                                                                            Height="25px"></asp:TextBox>
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" Enabled="True"
                                                                            TargetControlID="txtRequestRemark" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator ID="reqRemark" runat="server" ControlToValidate="txtRequestRemark"
                                                                            Display="Dynamic" CssClass="Error" ErrorMessage="Remark Required" ValidationGroup="common">
                                                                        </asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" style="border-style: none; border-width: 1px; border-color: #C0C0C0">
                                                                        <div align="center" style="width: 100%;">
                                                                            <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                                                                background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                                                font-weight: bold; color: #CC0066;">
                                                                                <asp:Label runat="server" ID="Label1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                        <div align="center" style="width: 100%;">
                                                                            <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #006600;
                                                                                background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                                                font-weight: bold; color: #003300;">
                                                                                <asp:Label runat="server" ID="Label2" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center" style="border-style: none; height: 25px; border-width: 1px;
                                                                        border-color: #C0C0C0">
                                                                        <asp:Button runat="server" ID="btnAssign" ValidationGroup="common" Width="100px" CssClass="button" Text="Assign"
                                                                            OnClick="btnAssign_Click" />
                                                                        &nbsp;&nbsp;
                                                                       
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divAppntMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; ">
                                                            
                                                        </div>
                                                      
                                                    </td>
                                                </tr>
                                            </table>
                                           <%-- <table id="tabAppointmentDetails" runat="server" visible="false" width="100%" cellpadding="0"
                                                cellspacing="0" border="0" class="imagetable">
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="gridAppointmentDtls" runat="server" Width="100%" CssClass="mGrid1"
                                                            AutoGenerateColumns="false" EmptyDataText="No Appointment Details found" EmptyDataRowStyle-HorizontalAlign="Center">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Consignment ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exporting Country">
                                                                    <ItemTemplate>
                                                                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Importer" DataField="ComapnyName" />
                                                                <asp:TemplateField HeaderText=" Appointment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText=" Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField HeaderText="Inspector" DataField="Inspector" />
                                                                 <asp:BoundField HeaderText="Initiated By" DataField="InitiatedBy" />
                                                                <asp:BoundField HeaderText="AO Remark" DataField="AORmk" />                                                                
                                                                <asp:BoundField HeaderText="User Remark" DataField="URemak" />
                                                                <asp:BoundField HeaderText="STATUS" DataField="STT" />
                                                            </Columns>
                                                        </asp:GridView>
                                                      
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none;">
                                                        <asp:Button runat="server" ID="btnCancelDtls" Width="100px" CssClass="button" Text="CANCEL"
                                                            OnClick="btnCancelDtls_Click" />
                                                    </td>
                                                </tr>
                                            </table>--%>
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


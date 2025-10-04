<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ListRejSamAppReq.aspx.cs" Inherits="AO_ListRejSamAppReq" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
       .ajax__calendar_container {
            position: absolute!important;
            z-index: 100003 !important;
            background-color: white!important;

        }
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

     <script type="text/javascript">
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
    </script>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Rejected Sample Appointment Not visited by Inspector </legend>
                   
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No New Appointment Request(s) Are Available At This Time In This Bin."
                        PageSize="10" AllowPaging="True" runat="server" ID="gridNotVisitedAppnt" Width="100%"
                        AutoGenerateColumns="False" OnRowDataBound="gridNotVisitedAppnt_RowDataBound"
                        OnPageIndexChanging="gridNotVisitedAppnt_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                       <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                    <asp:HiddenField ID="hdnCFSLoc" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                     <asp:HiddenField ID="hdnAppDate" runat="server" Value='<%#Bind("AppointmentDateTime") %>' />
                                     <asp:HiddenField ID="hdnAppointmentType" runat="server" Value='<%#Bind("AppointmentType") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                    <asp:HiddenField ID="lblInspector" runat="server" Value='<%#Bind("InspectionOfficer") %>'></asp:HiddenField>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                                   <asp:TemplateField HeaderText="Product">
                                <ItemTemplate>
                                    <asp:GridView ID="gridProduct" runat="server" Width="100%"  AutoGenerateColumns="False"
                                       >
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Product") %>'></asp:Label>
                                                    <asp:HiddenField ID="hdnItemcode" runat="server" Value='<%#Bind("Itemcode") %>' />
                                                    
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                            
                                           
                                            
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridAppntDetails" runat="server" Width="100%" AutoGenerateColumns="False"
                                        OnRowDataBound="gridAppntDetails_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Appointment Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAppntDate" runat="server" Text='<%#Bind("AppointMentDate") %>'></asp:Label>
                                                    <asp:HiddenField ID="hdnVIRmk" runat="server" Value='<%#Bind("Remark") %>' />
                                                    <asp:HiddenField ID="hdnCfsFlag" runat="server" Value='<%#Bind("CfsFlag") %>' />
                                                    <asp:HiddenField ID="hdnInRmk" runat="server" Value='<%#Bind("ReasonforNotVisit") %>' />
                                                    <asp:HiddenField ID="hdnInRmkText" runat="server" Value='<%#Bind("ViRemak") %>' />
                                                    <asp:HiddenField ID="hdnInspFlag" runat="server" Value='<%#Bind("InspFlag") %>' />
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                            
                                            <asp:BoundField HeaderText="Inspector" DataField="InspOfficerName" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="25%" ItemStyle-Font-Size="X-Small" />
                                            <asp:TemplateField HeaderText="Inspector Remark">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRmk" runat="server" Text='<%#Bind("Remark") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="45%" Font-Size="X-Small" />
                                                <ItemStyle HorizontalAlign="Center" Width="45%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="55%" />
                                <ItemStyle HorizontalAlign="Center" Width="55%" />
                            </asp:TemplateField>

                      
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkNewAppDt" OnClick="lnkNewAppDt_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        CausesValidation="false" OnClientClick="aspnetForm.target ='_self';"></asp:LinkButton><br />
                                    
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                <ItemStyle HorizontalAlign="Center" Width="14%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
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
                            <asp:Panel ID="PanelModal" Height="500px" Width="900px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                                text-align: center;">
                                <div style="text-align: right; width: 900px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="900px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium;
                                            font-weight: bold; background-color: #3B5998; color: White">
                                            &nbsp;&nbsp;&nbsp; Assign New Appointment for Visual Inspection for Consignment
                                            <asp:Label ID="lblConsingforAssign" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0" class="imagetable"
                                                id="tabAppointment" runat="server">
                                                <tr>
                                                   
                                                    <td style="border-style: none;">
                                                        &nbsp;
                                                    </td>
                                                </tr>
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
                                                                        height: 25px; width: 25%; text-align: left;">
                                                                        &nbsp; &nbsp;<asp:DropDownList runat="server" ID="drpInspector">
                                                                        </asp:DropDownList>
                                                                        <br />
                                                                        &nbsp;&nbsp;<asp:RequiredFieldValidator ID="reqInsp" runat="server" ControlToValidate="drpInspector"
                                                                            Display="Dynamic" ErrorMessage="Select Inspector" ValidationGroup="PopVal" CssClass="Error" InitialValue="-Select-">
                                                                        </asp:RequiredFieldValidator></td>
                                                                    <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Date (DD/MM/YYYY)</span> <span style="color: Red;">
                                                                            *</span>
                                                                    </td>
                                                                    <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                                                        border-color: #C0C0C0; height: 25px; width: 25%; text-align: left;">
                                                                        &nbsp;&nbsp;
                                                                        <asp:TextBox runat="server" Width="180px" ID="txtReqestAppntDt"  onpaste="return false;" onkeyup="return false;" onkeydown="return false;"></asp:TextBox>

                                                                        <cc1:CalendarExtender
                                                runat="server"  ID="CalendarExtender1"
                                                Format="dd/MM/yyyy" TargetControlID="txtReqestAppntDt" CssClass="ajax__calendar_container" OnClientDateSelectionChanged="checkDate">
                                            </cc1:CalendarExtender>
                                                                        <asp:HiddenField ID="hdnAppointmntDt" runat="server" />
                                                                        <cc1:TextBoxWatermarkExtender ID="watermarkDate" runat="server" WatermarkText="DD/MM/YYYY"
                                                                            TargetControlID="txtReqestAppntDt" >
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RegularExpressionValidator ID="regDate" runat="server" ControlToValidate="txtReqestAppntDt"
                                                                            Display="Dynamic" ValidationExpression="^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](?:19|20)\d\d)$"
                                                                            ErrorMessage="Invalid Date Format: (DD/MM/YYYY)" CssClass="Error" ValidationGroup="PopVal">
                                                                        </asp:RegularExpressionValidator>
                                                                        &nbsp;&nbsp;
                                                                        <asp:RequiredFieldValidator ID="reqDate" runat="server" ControlToValidate="txtReqestAppntDt"
                                                                            Display="Dynamic" ErrorMessage="Enter Appointment Date" CssClass="Error" ValidationGroup="PopVal">
                                                                        </asp:RequiredFieldValidator >
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                                        text-align: left; height: 25px; border-color: #C0C0C0; width: 25%;">
                                                                        <span style="color: White;">Appointment Time From</span> <span style="color: Red;">*</span>
                                                                    </td>
                                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                        height: 25px; width: 25%; text-align: left;">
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
                                                                        border-color: #C0C0C0; text-align: left;">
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
                                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4"  runat="server" Enabled="True"
                                                                            TargetControlID="txtRequestRemark" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                                                        </cc1:TextBoxWatermarkExtender>
                                                                        <asp:RequiredFieldValidator ID="reqRemark" runat="server" ControlToValidate="txtRequestRemark"
                                                                            Display="Dynamic" ErrorMessage="Enter Remark" CssClass="Error">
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
                                                                        <asp:Button runat="server" ID="btnAssign" Width="60px" CssClass="button" Text="ASSIGN"
                                                                            OnClick="btnAssign_Click" ValidationGroup="PopVal" />
                                                                        &nbsp;&nbsp;
                                                                        <asp:Button runat="server" CausesValidation="false" ID="btnCancel" Width="60px" CssClass="button"
                                                                            Text="CANCEL" OnClick="btnCancel_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                        <asp:HiddenField ID="hdnCFSLoc" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divAppntMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: small; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            Appointment Details updated Successfully
                                                        </div>
                                                        
                                                    </td>
                                                </tr>
                                            </table>
                                            <table id="tabAppointmentDetails" runat="server" visible="false" width="100%" cellpadding="0"
                                                cellspacing="0" border="0" class="imagetable">
                                                <tr>
                                                    <td>
                                                        &nbsp;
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
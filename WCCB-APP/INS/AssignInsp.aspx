<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AssignInsp.aspx.cs" Inherits="AO_AssignInsp" MaintainScrollPositionOnPostback="true"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ImporterDet.ascx" TagName="IMPORTER" TagPrefix="IMP" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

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
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr runat="server" id="row_cha">
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset class="login" runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset class="login" runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Importer's Details</legend>
                    <IMP:IMPORTER runat="server" ID="IMPORTER" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset class="login" runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Details</legend>
                    <CD:ConsignmentDetails runat="server" ID="consignment" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset class="login" runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Documents With This Consignment</legend>
                    <CDocs:ConsignmentDocs runat="server" ID="docs" />
                </fieldset>
            </td>
        </tr>
      <%--  <tr runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset class="login" runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA/Importer's Representative For Sampling</legend>
                    <REP:CHAREP runat="server" ID="rep" />
                </fieldset>
            </td>
        </tr>
        <tr  runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset class="login" runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CFS Location and No. of Sample(s)</legend>
                    <asp:GridView ID="grdCFSSample" runat="server" CssClass="mGrid1" Width="100%" EmptyDataText="No Record Founds."
                        EmptyDataRowStyle-HorizontalAlign="Center" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField HeaderText="Product(s)" DataField="PRD" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="20%" HeaderStyle-Width="20%" />
                            <asp:BoundField HeaderText="CFS Location" DataField="CFS" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="20%" HeaderStyle-Width="20%" />
                            <asp:BoundField HeaderText="Total Sample(s)" DataField="SAM" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                            <asp:BoundField HeaderText="No. of Normal Sample(s)" DataField="NRSAM" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                            <asp:BoundField HeaderText="No. of Radiation Sample(s)" DataField="RDSAM" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>--%>
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset6" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Inspector Assignment</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td colspan="2" class="bold" style="text-align: left; border: 1px solid #C0C0C0;
                                padding-left: 16px;">
                                Preferred Sampling Date and Time Selected By Applicant for Inspection
                            </td>
                            <td colspan="2" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 16px;">
                                <asp:Label ID="lblPrfSampDt" runat="server" Font-Bold="true"></asp:Label>
                            </td>
                        </tr>
                          <tr>
                             <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Port Name
                                &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList Width="150px" runat="server" ID="ddlPortName" AutoPostBack="true" OnSelectedIndexChanged="ddlPortName_SelectedIndexChanged">
                                </asp:DropDownList>
                                <br />
                                &nbsp; &nbsp;<asp:RequiredFieldValidator ID="RequiredFieldValidator1" InitialValue="-Select-"
                                    Display="Dynamic" ErrorMessage="Select Port" runat="server" ControlToValidate="ddlPortName"
                                    CssClass="Error">                                
                                </asp:RequiredFieldValidator>
                            </td>
                           <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;" colspan="2" >

                           </td>
                            
                            
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Inspection Officer &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select Inspector name to whom you want to assign this consignment's inspection. This selection is mandatory" />--%>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList runat="server" ID="drp_Inspectors" Width="150px">
                                </asp:DropDownList><br />
                                 &nbsp; &nbsp;<asp:RequiredFieldValidator ID="reqInspector" InitialValue="-Select-"
                                    Display="Dynamic" ErrorMessage="Select Inspector" runat="server" ControlToValidate="drp_Inspectors"
                                    CssClass="Error">                                
                                </asp:RequiredFieldValidator>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 25px;
                                border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Date &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Select inspection date from the calander, This selection is mandatory" />--%>
                            </td>
                            <td style="border-style: none solid solid none; vertical-align: middle; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 25%;">
                                &nbsp;&nbsp;
                                <asp:TextBox runat="server"  Width="180px" ID="txt_AppntDT" onkeypress="return false;" onpaste="return false;" onkeyup="return false;" onkeydown="return false;"
></asp:TextBox>
                               
                                   &nbsp;&nbsp;
                                <asp:RequiredFieldValidator ID="reqAppntDt" CssClass="Error" ErrorMessage="Enter Appointment Date"
                                    runat="server" ControlToValidate="txt_AppntDT" Display="Dynamic">
                                </asp:RequiredFieldValidator>
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT"
                                    OnClientDateSelectionChanged="checkDate">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Time From &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Select inspection 'FROM' time, This selection is mandatory." />--%>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHFrom" runat="server">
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
                                <asp:DropDownList Width="50px" ID="drpMMfrom" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPfrom" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp; Appointment Time To &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Select inspection 'TO' time, This selection is mandatory." />--%>
                            </td>
                            <td style="width: 25%; border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #C0C0C0;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHto" runat="server">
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
                                <asp:DropDownList Width="50px" ID="drpMMto" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPto" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Remarks &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Enter Remarks/Comments/Instruction you may want to give to inspection officer, This entry is NOT mandatory." />--%>
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" TextMode="MultiLine" Height="25px" ></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RequiredFieldValidator CssClass="Error" ID="reqRemark" runat="server" ErrorMessage="Remark Required"
                                    ControlToValidate="txt_Remarks" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 40px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit" Width="60px" CssClass="button" Text="ASSIGN"
                                    OnClick="btn_Submit_Click" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" Text="CANCEL"
                                    CausesValidation="false" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

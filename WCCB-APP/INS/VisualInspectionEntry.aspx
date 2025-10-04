<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="VisualInspectionEntry.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="InspectionOfficer_VisualInspectionEntry" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Src="~/UserControl/ConsignmentDocLab.ascx" TagPrefix="CC10" TagName="DocControl" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagPrefix="cc9" TagName="ConsDocs" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagPrefix="cc2" TagName="CHAControl" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="cc3" TagName="CHAConsignmentControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/VisualInspectionHistory.ascx" TagName="VIH" TagPrefix="HISTORY" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%--<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlContent">
        <ProgressTemplate>
            <div id="IMGDIV" align="center" valign="middle" runat="server" style="opacity: 80;
                filter: alpha(opacity=90); position: fixed; left: 0%; top: 0%; visibility: visible;
                vertical-align: middle; border-style: inset; border-color: black; background-color: #c8d1d4;
                height: 100%; width: 100%;">
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <table align="center" valign="middle" border="0">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image1" runat="server" BorderStyle="None" ImageUrl="~/Images/LOAD.gif" /><br />
                        </td>
                    </tr>
                </table>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <cc1:AlwaysVisibleControlExtender ID="awl" runat="server" TargetControlID="Image1">
    </cc1:AlwaysVisibleControlExtender>--%>
    <link href="../Css/styleNew.css" rel="stylesheet" type="text/css" />
    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
        <ContentTemplate>
            <table width="100%" border="0" cellpadding="0" cellspacing="0" id="tbmain" runat="server">
                <tr runat="server" id="r1" visible="false">
                    <td>
                        <asp:ScriptManager runat="server" ID="scrpt">
                        </asp:ScriptManager>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table runat="server" id="Tbl_cha" width="100%" border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td align="left">
                                    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
                                        padding-left: 2px; padding-right: 2px;">
                                        <legend style="margin: 0;">Custom House Agent Details</legend>
                                        <cc2:CHAControl ID="CHABasic" runat="server" />
                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 2px;
                                        padding-left: 2px; padding-right: 2px;">
                                        <legend style="margin: 0;">Consignment Basic Details</legend>
                                        <cc3:CHAConsignmentControl ID="CHAConsignment" runat="server" />
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table border="0" runat="server" id="Tbl_ConD" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="width: 100%;">
                                    <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                                        padding-left: 2px; padding-right: 2px;">
                                        <legend style="margin: 0;">Consignment Product(s) Details </legend>
                                        <PRD:ConsignmentPRD runat="server" ID="prd" />
                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <fieldset runat="server" id="Fieldset12" style="padding-top: 0px; padding-bottom: 2px;
                                        padding-left: 2px; padding-right: 2px;">
                                        <legend style="margin: 0;">Sampling Details</legend>
                                        <table border="0" runat="server" id="Table1" cellpadding="0" cellspacing="0" width="100%">
                                            <tr id="trAddedBillHead" runat="server">
                                                <td align="left">
                                                </td>
                                            </tr>
                                            <tr id="trAddedBillValue" runat="server">
                                                <td align="right" height="20">
                                                    <asp:GridView ID="gvSampleDetails" runat="server" Width="100%" AllowPaging="false"
                                                        PageSize="200" ShowFooter="false" AutoGenerateColumns="false" CssClass="mGrid1">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr No">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="SamID" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-HorizontalAlign="center"
                                                                HeaderStyle-HorizontalAlign="center" HeaderText="Sample ID" />
                                                            <asp:BoundField DataField="DESC" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-Wrap="true"
                                                                ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="Description" />
                                                            <asp:BoundField DataField="HS" ItemStyle-Width="23%" HeaderStyle-Width="23%" ItemStyle-Wrap="true"
                                                                ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="HS Code" />
                                                            <%--<asp:BoundField DataField="NoofSample" ItemStyle-Width="19%" HeaderStyle-Width="19%" Visible ="false"
                                                                HeaderStyle-HorizontalAlign="center" HeaderText="No. of Sample" ItemStyle-HorizontalAlign="Center" />--%>
                                                            <asp:BoundField DataField="Container" ItemStyle-HorizontalAlign="center" ItemStyle-Width="24%"
                                                                HeaderStyle-Width="24%" HeaderStyle-HorizontalAlign="center" HeaderText="Container Number(s)" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <table border="0" runat="server" id="Table3" cellpadding="0" cellspacing="0" width="100%">
                                        <tr id="tr2" runat="server">
                                            <td align="left" height="20">
                                                <fieldset runat="server" id="Fieldset5" style="padding-top: 0px; padding-bottom: 2px;
                                                    padding-left: 2px; padding-right: 2px;">
                                                    <legend style="margin: 0;">Consignment Documents Details</legend>
                                                    <cc9:ConsDocs ID="CHAConsignmentControl1" runat="server" />
                                                </fieldset>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%;">
                        <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                            <REP:CHAREP runat="server" ID="CHAREP" />
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%;">
                        <fieldset runat="server" id="Fieldset10" style="padding-top: 2px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">Clarification History</legend>
                            <CLAR:Clarification runat="server" ID="ghg" />
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset runat="server" id="Fieldset8" style="padding-top: 0px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">Visual Inspection History</legend>
                            <table width="100%">
                                <tr id="tr_HSND" runat="server">
                                    <td align="left">
                                    </td>
                                </tr>
                                <tr id="tr_VSND" runat="server">
                                    <td>
                                        <HISTORY:VIH runat="server" ID="history" />
                                        <%--<asp:GridView ID="grdSamplingNotDone" Width="100%" AutoGenerateColumns="false" CssClass="mGrid1"
                                            runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Date1" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="center"
                                                    HeaderStyle-HorizontalAlign="center" HeaderText="Date" />
                                                <asp:BoundField DataField="Remark" ItemStyle-Width="90%" ItemStyle-Wrap="true" ItemStyle-HorizontalAlign="center"
                                                    HeaderStyle-HorizontalAlign="center" HeaderText="Remarks" />
                                            </Columns>
                                        </asp:GridView>--%>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">Visual Inspection Update Options</legend>
                            <asp:UpdatePanel runat="server" ID="pnlup" UpdateMode="Always">
                                <ContentTemplate>
                                    <table width="100%" cellpadding="0" cellspacing="0">
                                        <tr visible="false" align="left" id="tr1" runat="server">
                                            <td style="width: 25%" class="labelDisplay">
                                                Consignment ID
                                            </td>
                                            <td style="width: 25%">
                                                <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                                            </td>
                                            <td style="width: 25%">
                                            </td>
                                            <td>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #C0C0C0; width: 25%;" class="bold">
                                                &nbsp;&nbsp;Samples Collected&nbsp;<asp:Image runat="server" ID="Image41" ImageUrl="~/Icons/Q3.png"
                                                    AlternateText="image" ToolTip="Select YES if the samples were collected or give reasons remarks for not collecting samples" />
                                            </td>
                                            <td align="left" style="border-style: solid solid solid none; vertical-align: middle;
                                                border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                                &nbsp;
                                                <asp:RadioButtonList AutoPostBack="true" Width="150px" Font-Bold="true" RepeatDirection="Horizontal"
                                                    runat="server" ID="rblDecision" BorderColor="#CCCCCC" BorderStyle="Solid" BorderWidth="1px"
                                                    OnSelectedIndexChanged="rblDecision_SelectedIndexChanged">
                                                    <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                                    <asp:ListItem Selected="True" Text="YES" Value="1"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%;" class="bold">
                                                &nbsp;&nbsp;Remarks&nbsp;<asp:Image runat="server" ID="Image11" ImageUrl="~/Icons/Q3.png"
                                                    AlternateText="image" ToolTip="Enter reasons/remarks if the samples were not collected." />
                                            </td>
                                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                width: 25%;">
                                                <asp:TextBox CssClass="textEntry" Width="80%" Enabled="false" runat="server" ID="txt_Remarks"
                                                    TextMode="MultiLine"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="txt" runat="server" WatermarkCssClass="watermarked"
                                                    WatermarkText="Please Enter Remarks..." TargetControlID="txt_Remarks">
                                                </cc1:TextBoxWatermarkExtender>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="row">
                                            <td colspan="4">
                                                <table width="100%" cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Special Conditions&nbsp;<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please select special considitions from the drop down, If Any. This selection is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_SpclConditions">
                                                                <asp:ListItem Selected="True" Text="None" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Frozen" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Specific Temprature" Value="1"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Remarks For Special Consitions&nbsp;<asp:Image runat="server" ID="Image4"
                                                                ImageUrl="~/Icons/Q3.png" AlternateText="image" ToolTip="Please enter remarks about the special conditions of the consignment/samples.This field is NOT mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:TextBox CssClass="textEntry" runat="server" ID="txt_RemarksSpclCond" Width="80%"
                                                                TextMode="MultiLine"></asp:TextBox>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" WatermarkCssClass="watermarked"
                                                                WatermarkText="Please Enter Remarks..." TargetControlID="txt_RemarksSpclCond">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Damages&nbsp;<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please select yes or no from the drop down, According to your visual inspection findings, This selection is mandatory" />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Damages">
                                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Remarks For Damages&nbsp;<asp:Image runat="server" ID="Image6" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please enter remarks about the damages of the container or the items inside the container.This field is NOT mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:TextBox CssClass="textEntry" runat="server" ID="txt_RemarksDamages" Width="80%"
                                                                TextMode="MultiLine"></asp:TextBox>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" WatermarkText="Please Enter Remarks..."
                                                                WatermarkCssClass="watermarked" TargetControlID="txt_RemarksDamages">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Labelling&nbsp;<asp:Image runat="server" ID="Image7" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please select appropriate value from the drop down for labelling, This selection is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Labeling">
                                                                <asp:ListItem Value="1">Not Applicable</asp:ListItem>
                                                                <asp:ListItem Value="2">Not Complied</asp:ListItem>
                                                                <asp:ListItem Value="3" Selected="True">Complied</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Remarks For Labelling&nbsp;<asp:Image runat="server" ID="Image8" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please enter remarks about the labelling.This field is NOT mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:TextBox runat="server" ID="txt_RemarksLabeling" Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" WatermarkText="Please Enter Remarks..."
                                                                WatermarkCssClass="watermarked" TargetControlID="txt_RemarksLabeling">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Physical Conditions&nbsp;<asp:Image runat="server" ID="Image9" ImageUrl="~/Icons/Q3.png"
                                                                AlternateText="image" ToolTip="Please select a status for the physical conditions of the Consignment/Container. This selection is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_PhysicalItems">
                                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                                <asp:ListItem Selected="True" Value="1">Satisfactory</asp:ListItem>
                                                                <asp:ListItem Value="2">Not Satisfactory</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Remarks For Physical Conditions&nbsp;<asp:Image runat="server" ID="Image10"
                                                                ImageUrl="~/Icons/Q3.png" AlternateText="image" ToolTip="Please enter remarks about the Physical conditions.This field is NOT mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:TextBox runat="server" ID="txt_RemarksPhy" Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" WatermarkText="Please Enter Remarks..."
                                                                WatermarkCssClass="watermarked" TargetControlID="txt_RemarksPhy">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Packing Type
                                                            <asp:Image runat="server" ID="Image112" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                ToolTip="Please select packing type from the list, This selection is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Packaging">
                                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                                <asp:ListItem Selected="True" Value="1">Loose</asp:ListItem>
                                                                <asp:ListItem Value="2">Bulk Pack</asp:ListItem>
                                                                <asp:ListItem Value="2">Retail Pack</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Packing Conditions
                                                            <asp:Image runat="server" ID="Image12" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                ToolTip="Please select packing conditions from the list, This selection is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                                Font-Size="X-Small" ForeColor="Black" ID="drpdwn_PackagingConditions">
                                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                                <asp:ListItem Value="1">Damaged</asp:ListItem>
                                                                <asp:ListItem Selected="True" Value="2">Not Damaged</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                            border-color: #C0C0C0; width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Sample Collection Date
                                                            <asp:Image runat="server" ID="Image13" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                ToolTip="Please select the date on which samples were collected.This date can be today or before today but can't be a future date, This field is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:TextBox Width="100px" onkeypress="return false;" ID="txtDate" runat="server"></asp:TextBox>
                                                            <asp:Image runat="server" ID="Image31" ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                                            <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtDate"
                                                                PopupButtonID="Image31">
                                                            </cc1:CalendarExtender>
                                                            <br />
                                                            <%--<asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="rqd_Date" ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Date Required &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                                                CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="txtDate"></asp:RequiredFieldValidator>--%>
                                                        </td>
                                                        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            &nbsp;&nbsp;Sample Collection Time
                                                            <asp:Image runat="server" ID="Image14" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                ToolTip="Please select the time at which samples were collected.This time can be today or before today but can't be a future time, This field is mandatory." />
                                                        </td>
                                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                            width: 25%; height: 20px;">
                                                            <asp:DropDownList ID="drpHHFrom" runat="server">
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
                                                            <asp:DropDownList ID="drpMMfrom" runat="server">
                                                                <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                                <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                                <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                                <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:DropDownList ID="drpAPfrom" runat="server">
                                                                <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                                <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="tblNotDone">
                                            <td style="width: 99%" colspan="4">
                                                <table width="100%" border="0" align="left" cellpadding="5" cellspacing="0" style="border: 1px solid #a1d1ea;">
                                                    <tr align="left">
                                                        <td style="width: 25%; border-style: solid; border-width: 1px; font-weight: bold;"
                                                            class="labelDisplay">
                                                            &nbsp;Date
                                                            <asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                ToolTip="Please enter amples collected date, This field is mandatory in case sample not collected." />
                                                        </td>
                                                        <td style="width: 25%; border-style: solid; border-width: 1px;">
                                                            <asp:TextBox Width="100px" ID="txtDateNotDone" runat="server"></asp:TextBox>
                                                            <asp:Image ID="img_Cal1" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                                            <cc1:CalendarExtender ID="Calendar1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtDateNotDone"
                                                                PopupButtonID="img_Cal1">
                                                            </cc1:CalendarExtender>
                                                            <br />
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDateNotDone"
                                                                ErrorMessage="Enter Sample Collection Date" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                        </td>
                                                        <td colspan="2" style="width: 50%; border-style: solid; border-width: 1px;" class="labelDisplay">
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </fieldset>
                        <%--<fieldset runat="server" id="Fieldset7" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Visual Inspection Update Options</legend>
                                <table runat="server" id="tblhead" width="100%" border="0" cellpadding="0" cellspacing="0"
                                    style="border: 1px solid #a1d1ea;">
                                    <tr>
                                        <td style="width: 16%">
                                            Samples Collected
                                        </td>
                                        <td>
                                            <asp:RadioButtonList ID="rblDecision" runat="server" RepeatDirection="Horizontal"
                                                AutoPostBack="true" OnSelectedIndexChanged="rblDecision_SelectedIndexChanged">
                                                <asp:ListItem Text="Yes" Selected="True" Value="D"></asp:ListItem>
                                                <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <table runat="server" id="tblEntry" width="100%" border="0" align="left" cellpadding="5"
                                                cellspacing="0" style="border: 1px solid #a1d1ea;">
                                                <tr visible="false" align="left">
                                                    <td style="width: 25%" class="labelDisplay">
                                                        Consignment ID
                                                    </td>
                                                    <td style="width: 25%">
                                                        <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                                                    </td>
                                                    <td style="width: 25%">
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="border-style: solid; border-width: 1px; width: 25%" 
                                                        class="labelDisplay">
                                                        Special Conditions
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList ID="drpdwn_SpclConditions" runat="server" Width="120px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Remarks About Special Conditions(If Any)
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:TextBox runat="server" Height="30px" ID="txt_RemarksSpclCond" TextMode="MultiLine"
                                                            Width="180px" MaxLength="300"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="txt" runat="server" WatermarkCssClass="WaterMark"
                                                            WatermarkText="NA" TargetControlID="txt_RemarksSpclCond">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Damages
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList runat="server" ID="drpdwn_Damages" Width="120px">
                                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Remarks About Damages(If Any)
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:TextBox runat="server" Height="30px" Width="180px" ID="txt_RemarksDamages" TextMode="MultiLine"
                                                            MaxLength="300"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" WatermarkCssClass="WaterMark"
                                                            WatermarkText="NA" TargetControlID="txt_RemarksDamages">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Labeling
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList runat="server" ID="drpdwn_Labeling" Width="120px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Remarks About Labeling(If Any)
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:TextBox runat="server" Height="30px" ID="txt_RemarksLabeling" Width="180px"
                                                            TextMode="MultiLine" MaxLength="300"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" WatermarkCssClass="WaterMark"
                                                            WatermarkText="NA" TargetControlID="txt_RemarksLabeling">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Physical Conditions
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList runat="server" ID="drpdwn_PhysicalItems" Width="120px">
                                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                            <asp:ListItem Selected="True" Value="1">Satisfactory</asp:ListItem>
                                                            <asp:ListItem Value="2">Not Satisfactory</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Remarks About Physical Conditions(If Any)
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:TextBox runat="server" Height="30px" ID="txt_RemarksPhy" Width="180px" TextMode="MultiLine"
                                                            MaxLength="300"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" WatermarkCssClass="WaterMark"
                                                            WatermarkText="NA" TargetControlID="txt_RemarksPhy">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Packaging Type
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList runat="server" ID="drpdwn_Packaging" Width="120px">
                                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                            <asp:ListItem Selected="True" Value="1">Loose</asp:ListItem>
                                                            <asp:ListItem Value="2">Bulk Pack</asp:ListItem>
                                                            <asp:ListItem Value="3">Retail Pack</asp:ListItem>
                                                            <asp:ListItem Value="4">Whole Sale Pack</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Packaging Conditions
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList runat="server" ID="drpdwn_PackagingConditions" Width="120px">
                                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                            <asp:ListItem Value="1">Damaged</asp:ListItem>
                                                            <asp:ListItem Selected="True" Value="2">Not Damaged</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr align="left">
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Sample Collection Date
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:TextBox Width="100px" ID="txtDate" runat="server"></asp:TextBox>
                                                        <asp:Image ID="img_Cal2" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtDate"
                                                            PopupButtonID="img_Cal2">
                                                        </cc1:CalendarExtender>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtDate"
                                                            ErrorMessage="*Enter Sample Collection Date"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; " class="labelDisplay">
                                                        Sample Collection Time
                                                    </td>
                                                    <td style="width: 25%;border-style: solid; border-width: 1px; ">
                                                        <asp:DropDownList ID="drpHHFrom" runat="server">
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
                                                        <asp:DropDownList ID="drpMMfrom" runat="server">
                                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="drpAPfrom" runat="server">
                                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                            <br />
                                        </td>
                                    </tr>
                                    
                                    <tr>
                                        <td align="left" style="width: 99%" colspan="2">
                                            <table runat="server" id="tbl_header" width="250px" border="0" cellpadding="0" cellspacing="0"
                                                style="border: 1px solid #a1d1ea;">
                                                <tr>
                                                    <td height="25" class="tagheader">
                                                        Remarks
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 99%;" colspan="2">
                                            <table runat="server" id="tbl_Remarks" align="center" width="100%" border="0" style="height: 100px;
                                                border: 1px solid #a1d1ea;" cellpadding="5" cellspacing="0">
                                                <tr>
                                                    <td valign="top">
                                                        <asp:TextBox runat="server" MaxLength="1000" Height="80px" Width="95%" ID="txt_Remarks"
                                                            TextMode="MultiLine"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" WatermarkCssClass="WaterMark"
                                                            WatermarkText="NA" TargetControlID="txt_Remarks">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr id="tr_Dis" runat="server">
                                                    <td align="left">
                                                        I have Inspected and Collected the Samples.
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>--%>
                    </td>
                </tr>
                <tr id="Tr_Sample" runat="server">
                    <td>
                        <asp:UpdatePanel ID="UpdateSample" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table align="center" width="100%" border="0" cellpadding="5" cellspacing="0">
                                    <tr>
                                        <td align="left">
                                            <asp:CheckBox ID="chkInspection" runat="server" Text="Forward Sample(s) to Laboratory"
                                                AutoPostBack="true" OnCheckedChanged="chkInspection_CheckedChanged"></asp:CheckBox>
                                            <%--<asp:CheckBox ID="chkInspection" runat="server" Text="Forward Sample(s) to Laboratory"
                                        AutoPostBack="true" OnCheckedChanged="chkInspection_CheckedChanged" />--%>
                                        </td>
                                    </tr>
                                    <tr id="Tr_Forward" runat="server" visible="false">
                                        <td align="center">
                                            <table width="100%">
                                                <tr>
                                                    <td align="left">
                                                        <table border="0" width="100%" style="border: 1px solid #a1d1ea;">
                                                            <tr>
                                                                <td>
                                                                    <fieldset runat="server" id="Fieldset9" style="padding-top: 0px; padding-bottom: 2px;
                                                                        padding-left: 2px; padding-right: 2px;">
                                                                        <legend style="margin: 0;">Consignment Document Details</legend>
                                                                        <CC10:DocControl runat="server" ID="Docs"></CC10:DocControl>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        <fieldset runat="server" id="Fieldset6" style="padding-top: 0px; padding-bottom: 2px;
                                                            padding-left: 2px; padding-right: 2px;">
                                                            <legend style="margin: 0;">Laboratory Detail(s)</legend>
                                                            <table border="0" width="100%" style="border: 1px solid #a1d1ea;">
                                                                <tr>
                                                                    <td align="left" height="20" class="labelDisplay" style="width: 25%">
                                                                        Laboratory &nbsp;<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png"
                                                                            AlternateText="image" ToolTip="Please select the Laboratory. This is mandatory field. " />
                                                                    </td>
                                                                    <td align="left">
                                                                        <asp:DropDownList ID="drpLabs" runat="server" Width="450px">
                                                                        </asp:DropDownList>
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="0"
                                                                            ControlToValidate="drpLabs" CssClass="Error" ErrorMessage="Select Laboratory"></asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="left" height="20" class="labelDisplay" style="width: 25%">
                                                                        Mode of Dispatch&nbsp;<asp:Image runat="server" ID="Image15" ImageUrl="~/Icons/Q3.png"
                                                                            AlternateText="image" ToolTip="Please select Mode of Dispatch. This is mandatory field. " />
                                                                    </td>
                                                                    <td align="left">
                                                                        <asp:DropDownList ID="drpTranportMode" runat="server" Width="150px">
                                                                            <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                                            <asp:ListItem Text="Post" Value="1"></asp:ListItem>
                                                                            <asp:ListItem Text="Courier" Value="2"></asp:ListItem>
                                                                            <asp:ListItem Text="FSSAI Representative" Value="3"></asp:ListItem>
                                                                            <%-- <asp:ListItem Text="By Hand" Value="4"></asp:ListItem>--%>
                                                                            <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" InitialValue="0"
                                                                            ControlToValidate="drpTranportMode" CssClass="Error" ErrorMessage="Select Mode of Dispatch"></asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="left" height="20" class="labelDisplay" style="width: 25%">
                                                                        Date of Dispatch&nbsp;<asp:Image runat="server" ID="Image16" ImageUrl="~/Icons/Q3.png"
                                                                            AlternateText="image" ToolTip="Please Enter Date of Dispatch. This is mandatory field. " />
                                                                    </td>
                                                                    <td align="left">
                                                                        <asp:TextBox ID="Txt_DateDispatch" runat="server" onkeypress="return false;" onPaste="return false"
                                                                            Width="100px"></asp:TextBox>
                                                                        <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                                                        <cc1:CalendarExtender ID="cal" runat="server" Format="dd/MM/yyyy" TargetControlID="Txt_DateDispatch"
                                                                            PopupButtonID="img_Cal">
                                                                        </cc1:CalendarExtender>
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="Txt_DateDispatch"
                                                                            CssClass="Error" ErrorMessage="Enter Date of Dispatch"></asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="left" height="20" class="labelDisplay" style="width: 25%">
                                                                        Test to Perform&nbsp;<asp:Image runat="server" ID="Image17" ImageUrl="~/Icons/Q3.png"
                                                                            AlternateText="image" ToolTip="Please select Test to be Perform for this product. This is mandatory field. " />
                                                                    </td>
                                                                    <td align="left">
                                                                        <asp:ListBox ID="lstTesttoPerform" runat="server" SelectionMode="Multiple" Width="200px">
                                                                        </asp:ListBox>
                                                                        <asp:Label ID="lblErrTesttoPerform" runat="server" ForeColor="Red"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="left" height="20" class="labelDisplay" style="width: 25%">
                                                                        Remark(s)&nbsp;<asp:Image runat="server" ID="Image18" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                                            ToolTip="Please Enter Remarks if required. This is not mandatory field. " />
                                                                    </td>
                                                                    <td align="left">
                                                                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" class="labelDisplay">
                                                        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label runat="server" ID="lbl_Confirm1" Visible="false" Font-Names="tahoma" Font-Size="Smaller"
                                                Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <%-- <tr>
                    <td align="center" style="width: 100%">
                        <asp:Button runat="server" ID="btn_Submit" Width="70px" CssClass="button" Text="Submit"
                            OnClick="btn_Submit_Click"></asp:Button>&nbsp;
                        <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="button" Width="70px"
                            Font-Bold="True" OnClick="lnk_ReturnBack_Click" />
                    </td>
                </tr>--%>
            </table>
            <table runat="server" id="tblConfirm" visible="false" align="center" width="100%"
                border="0" style="height: 10px;">
                <%--<tr>
                    <td align="center" style="height: 25px;" class="tagheader">
                        NOC Application
                    </td>
                </tr>--%>
                <%--<tr id="trRej" runat="server">
                    <td align="center">
                        <table>
                            <tr>
                                <td>
                                    <span style="font-size: 11pt"><em>
                                        <asp:Label ID="lbl_Confirm" runat="server" Text="Visual Inspection has been updated successfully."></asp:Label></em></span>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>--%>
                <tr>
                    <%--<tr id="trRej" runat="server">--%>
                    <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                                background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                font-weight: bold; color: #CC0066;">
                                <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                            </div>
                        </div>
                        <div align="center" style="width: 100%; margin-top: 20px;">
                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                font-weight: bold; color: #006400;">
                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr id="trbtnback" runat="server">
                    <td style="height: 5px" align="center">
                        <asp:LinkButton runat="server" ID="lnk_ReturnBack" Text="Return Back" Font-Size="X-Small"
                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
                    </td>
                </tr>
            </table>
            <table align="center" id="tblbtnSub" runat="server" width="100%">
                <tr>
                    <td align="center" style="width: 100%">
                        <asp:Button runat="server" ID="btn_Submit" Width="70px" CssClass="button" Text="Submit"
                            OnClick="btn_Submit_Click"></asp:Button>&nbsp;
                        <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="button" Width="70px"
                            Font-Bold="True" OnClick="lnk_ReturnBack_Click" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

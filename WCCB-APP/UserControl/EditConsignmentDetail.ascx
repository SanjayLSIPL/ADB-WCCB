<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EditConsignmentDetail.ascx.cs" Inherits="UserControl_EditConsignmentDetail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />

<table id="tblMain" runat="server" width="100%" align="center" border="0">
    <tr>
        <td style="width: 100%;">

            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid solid solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;IGM Number&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;
                       <asp:TextBox runat="server" ID="txtIGM" Height="16px" Width="165px"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="rfqIGM" runat="server" ControlToValidate="txtIGM" ErrorMessage="Please enter IGM No." ValidationGroup="CD" CssClass="Error"></asp:RequiredFieldValidator>
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;">&nbsp;Consignment Description&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;
                       <asp:TextBox runat="server" ID="txtConDes" Height="27px" Width="148px"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="rfqCD" runat="server" ControlToValidate="txtConDes" ErrorMessage="Please enter Consignment Description." ValidationGroup="CD" CssClass="Error"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: none none solid solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;Exporting Country&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="border-style: solid solid solid solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;
                               <asp:DropDownList runat="server" ID="ddlSourceCountry" Width="79%" ToolTip="Please select exporting country"
                                   Font-Bold="true" Font-Size="8pt" Height="25px">
                               </asp:DropDownList>
                        <br />
                        <asp:RequiredFieldValidator ID="reqField9" runat="server" ControlToValidate="ddlSourceCountry"
                            ErrorMessage="Select Source Country." InitialValue="0" ValidationGroup="Common"
                            Display="Dynamic" Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                        <asp:Label ID="lblErrImpSrcCntry" Visible="false" runat="server" ForeColor="Red"
                            Width="60%" CssClass="Error"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;">&nbsp;
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid solid none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;</td>
                </tr>
                <tr id="trBOEHide" runat="server">
                    <td align="left" class="bold" style="border-style: none solid solid solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;Bill Of Entry Number&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="border-style: none solid solid none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                          <asp:TextBox runat="server" ID="txtBOENo"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="rfqBOENO" runat="server" ControlToValidate="txtBOENo" ErrorMessage="Please enter Bill of Entry No." ValidationGroup="CD" CssClass="Error"></asp:RequiredFieldValidator>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid none solid none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;Bill Of Entry Date&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="width: 25%; border-style: none solid solid solid; border-width: 1px; height: 25px; border-color: #C0C0C0; vertical-align: top">&nbsp;
                                                        <asp:TextBox ID="txtBOEDateGA" runat="server" Font-Bold="true" onkeypress="return false;"
                                                            onpaste="return false;" onkeydown="return false;" Width="80%" MaxLength="10" Height="16px"></asp:TextBox>
                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtBOEDateGA"
                            WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                        </cc1:TextBoxWatermarkExtender>
                        <cc1:CalendarExtender ID="Calendar3" Format="dd/MM/yyyy" TargetControlID="txtBOEDateGA"
                            runat="server">
                        </cc1:CalendarExtender>
                        <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                            Visible="false" CssClass="Error"></asp:Label>
                        <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                            Display="Dynamic" CssClass="Error" ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: none solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">
                        <asp:HiddenField ID="hdnPortID" runat="server" />
                    </td>
                    <td align="left" style="border-style: none solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                      
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: none solid none none; border-width: 1px; border-color: #C0C0C0;">
                        <asp:Button CssClass="button" runat="server" ID="btnUpdate" Text="Update" ValidationGroup="CD" OnClick="btnUpdate_Click" Width="80px"></asp:Button>
                    </td>
                    <td align="left" style="width: 25%; border-style: none solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; text-align: center">
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-size: smaller; color: #006400;">
                                <asp:Label runat="server" ID="lbl_Success" Font-Bold="True" Font-Size="9pt"></asp:Label>
                            </div>
                        </div>
                        <div align="center" runat="server" id="DIV_ER" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-size: smaller; color: #CC0066;">
                            <asp:Label ID="lbl_Error" runat="server" Width="500px"></asp:Label>
                        </div>

                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>

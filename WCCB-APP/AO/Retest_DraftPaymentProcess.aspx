<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Retest_DraftPaymentProcess.aspx.cs" Inherits="AO_Retest_DraftPaymentProcess"
    Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Re Test Demand Draft Detail(s) </legend>
        <table width="100%" class="imagetable">
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Application ID
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblApp" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;No. of Sample
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblSample" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Total Amount (INR)
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblGross" runat="server"></asp:Label><asp:Label ID="lblService"
                        runat="server" Visible="false"></asp:Label><asp:Label ID="lblNetAmount" runat="server"
                            Visible="false"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Demand Draft in Favour of
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblFavour" runat="server" Text="Senior Account Officer, FSSAI" Font-Bold="true"
                        Font-Size="10pt"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Demand Draft Number
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblDDNo" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Issue Date
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblIssueDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Issuing Bank
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblBank" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Branch Name
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblBranch" runat="server"></asp:Label>
                </td>
            </tr>
            <tr style="display:none">
                 <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;DD Scan Copy
                </td>
                <td style="width: 75%;" colspan ="3">
                   <asp:HyperLink ID="hylDDScanCopy" Target="_blank" runat ="server" Text ="View Draft" 
                      Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                </td>
            
            </tr>
            <tr>
                <td class="bold">
                    &nbsp; &nbsp; &nbsp; Remarks
                </td>
                <td colspan="3">
                    <asp:TextBox ID="txtRemark" runat="server" CssClass="textEntry1" TextMode="MultiLine"
                        Width="537px" Height="30px" ToolTip="Please Enter Remarks"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                            background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                            background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #003300;">
                            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="BtnApprove" runat="server" Text="Approve" ValidationGroup="Submit"
                        CssClass="button" OnClick="BtnApprove_Click" Width="80px" ToolTip="Click To Approve Demand Draft Payment." />
                    &nbsp;<asp:Button ID="Btn_Clairify" runat="server" Text="Clarification" ValidationGroup="Submit"
                        CssClass="button" Width="80px" OnClick="Btn_Clairify_Click" ToolTip="Click Clarification To Clarify Demand Draft Payment Details." Visible="false" />
                    &nbsp;<asp:Button ID="BtnReject" runat="server" Text="Reject" ValidationGroup="Submit"
                        CssClass="button" OnClick="BtnReject_Click" Width="80px" ToolTip="Click Reject To Reject Demand Draft Payment" />
                    &nbsp;<asp:Button ID="BtnCancel" runat="server" Text="Back" OnClick="BtnCancel_Click"
                        CssClass="button" Width="80px" ToolTip="Click Cancel To Return Home" />
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>

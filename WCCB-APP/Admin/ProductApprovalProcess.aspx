<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ProductApprovalProcess.aspx.cs" Inherits="Admin_ProductApprovalProcess"
    Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="javascript" type="text/javascript">
 function ValidateApp()
 {
   var txtSearch = document.getElementById('ctl00_ContentMainINSIDE_txtRemark');
            if (txtSearch.value == "")
                {
 
                   alert("Please Enter The Remark.");
                    return false;
                }
            else{
                    return true;
                }
 }
 
    </script>

    <asp:HiddenField ID="hdnRequester" runat="server" />
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Product(s) Details - For Approval</legend>
                    <table width="100%" style="margin-top: 20px" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                &nbsp;HS Code
                            </td>
                            <td align="left" style="border-style: solid solid none none; height: 25px; border-width: 1px;
                                border-color: #C0C0C0; width: 25%;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblHSCode"></asp:Label>
                            </td>
                            <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Product Description
                            </td>
                            <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;
                                <asp:Label runat="server" ID="lbldesc"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                &nbsp;Requested By
                            </td>
                            <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                                border-color: #C0C0C0; width: 25%;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblRequestedBy"></asp:Label>
                            </td>
                            <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; Requested Date
                            </td>
                            <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblRequestedDate"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                &nbsp;Email Address
                            </td>
                            <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                                border-color: #C0C0C0; width: 25%;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblEmail"></asp:Label>
                            </td>
                            <td align="left" class="bold" style="width: 25%; border-style: solid solid none none;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Mobile No.
                            </td>
                            <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblMobile"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                &nbsp;Landline Number
                            </td>
                            <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                                border-color: #C0C0C0; width: 25%;">
                                &nbsp;
                                <asp:Label runat="server" ID="lbllndlineNo"></asp:Label>
                            </td>
                            <td align="left" class="bold" style="width: 25%; border-style: solid solid none none;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Remarks/Justification By Requester
                            </td>
                            <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0;">
                                &nbsp;
                                <asp:Label runat="server" ID="lblRmrks"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp;Supporting Documents
                            </td>
                            <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                                border-color: #C0C0C0; width: 75%;" colspan="3">
                                &nbsp;&nbsp;<asp:HyperLink ID="hylnkDoc1" runat="server" Text="View Document1" Font-Underline="true"
                                    Target="_blank" Font-Size="X-Small" Font-Names="tahoma" Font-Bold="true" ForeColor="#3B5998"></asp:HyperLink><br />
                                &nbsp;&nbsp;<asp:HyperLink ID="hylnkDoc2" runat="server" Text="View Document2" Font-Underline="true"
                                    Target="_blank" Font-Size="X-Small" Font-Names="tahoma" Font-Bold="true" ForeColor="#3B5998"></asp:HyperLink><br />
                                &nbsp;&nbsp;<asp:HyperLink ID="hylnkDoc3" runat="server" Text="View Document3" Font-Underline="true"
                                    Target="_blank" Font-Size="X-Small" Font-Names="tahoma" Font-Bold="true" ForeColor="#3B5998"></asp:HyperLink><br />
                                &nbsp;&nbsp;<asp:HyperLink ID="hylnkDoc4" runat="server" Text="View Document4" Font-Underline="true"
                                    Target="_blank" Font-Size="X-Small" Font-Names="tahoma" Font-Bold="true" ForeColor="#3B5998"></asp:HyperLink><br />
                                &nbsp;&nbsp;<asp:HyperLink ID="hylnkDoc5" runat="server" Text="View Document5" Font-Underline="true"
                                    Target="_blank" Font-Size="X-Small" Font-Names="tahoma" Font-Bold="true" ForeColor="#3B5998"></asp:HyperLink><br />
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="bold" style="width: 25%; border-style: solid solid solid none;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Remark
                            </td>
                            <td colspan="3" align="left" style="width: 25%; border-style: solid solid solid none;
                                border-width: 1px; height: 75px; border-color: #C0C0C0;">
                                &nbsp;
                                <asp:TextBox ID="txtRemark" runat="server" Width="500px" TextMode="MultiLine" MaxLength="100"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <table id="TB_Msg" runat="server" visible="false" width="100%">
                                    <tr>
                                        <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                                                    background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                                </div>
                                            </div>
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                    background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #006400;">
                                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label><br />
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="btnAprov" runat="server" CssClass="button" Text="Approv" OnClick="btnAprov_Click"
                                    Width="70px" OnClientClick="return ValidateApp();" />
                                <asp:Button ID="btnRejeted" runat="server" CssClass="button" Text="Reject" OnClick="btnRejeted_Click"
                                    Width="70px" OnClientClick="return ValidateApp();" />
                                <asp:Button ID="btnCancel" runat="server" CssClass="button" Text="Cancel" OnClick="btnCancel_Click"
                                    Width="70px" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

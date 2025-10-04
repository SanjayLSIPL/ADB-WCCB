<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Update_KachaBOE.aspx.cs" MaintainScrollPositionOnPostback="true" MasterPageFile="~/SiteInner.master" Inherits="CHA_Update_KachaBOE" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD" TagPrefix="PRD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>
   <%-- <script type="text/javascript" language="javascript">
        function CheckBOE() {
            var txtval = document.getElementById("<%=txtBOEGA.ClientID %>").value;
            $.ajax({
                type: "POST",
                url: "Update_KachaBOE.aspx/CheckBOE",
                //data: "{strBOE :'" + txtval + "'}",
                data: JSON.stringify({ strBOE: txtval }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == true) {
                        alert("Bill Of Entry Number already Exist Please Try Another One.");
                        document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                    }
                   
                }
            });
        }
    </script>--%>
    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Basic Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                    <asp:HiddenField ID="hdnConsignID" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Product(s) Details </legend>
                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset runat="server" id="fldKachaBOE" class="login" >
                     <legend id="lgndKBOE" runat="server">IGM Detail(s), Alongwith Clarification(if any) </legend>
                    <div id="dvkboegrd" runat="server" visible="false">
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
                        </div>
                    <div id="dvlabl" runat="server" align="center" visible="false">
                        <asp:Label ID="lblboenotupdat" runat="server" ForeColor="Red" Font-Size="Large"></asp:Label>
                    </div>
                </fieldset>
            </td>
        </tr>
        <tr id="trIGMDtls" runat="server">
            <td>
                <table>
                    <tr>
                        <td style="width: 20%;">
                            <b>IGM No</b>&nbsp;</td>
                        <td style="width: 15%;">
                            <asp:TextBox CssClass="textEntry1" ID="txtIGM" runat="server" MaxLength="7"
                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>

                        </td>

                        <td><b>IGM Date</b>&nbsp;</td>
                        <td><asp:TextBox CssClass="textEntry1" ID="txtIGMDATE" runat="server" onkeypress="return false;"
                                    onpaste="return false;" onkeydown="return false;"  MaxLength="10"
                                    Font-Bold="true" Font-Size="8pt"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                        <asp:RequiredFieldValidator ID="reqField2" runat="server"
                            ControlToValidate="txtIGM"
                            CssClass="Error" Display="Dynamic"
                            ErrorMessage="Enter IGM No."
                            Format="" ValidationGroup="BOEGA"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="BOEGA"
                                runat="server" ControlToValidate="txtIGM" ErrorMessage="IGM No. should be 7 numeric digits."
                                Display="Dynamic" ValidationExpression="\d{7}" CssClass="Error"></asp:RegularExpressionValidator>
                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtIGM"
                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 1234567">
                            </cc1:TextBoxWatermarkExtender>
                            </td>
                        <td></td>
                        <td><cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtIGMDATE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtIGMDATE"
                                    >
                                </cc1:CalendarExtender>
                                <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="BOEGA"
                                    Display="Dynamic" ControlToValidate="txtIGMDATE" ErrorMessage="Enter Bill of Entry Date."
                                    Width="60%" CssClass="Error"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            <b>Attach Out Check/Delivery Order/ Detention Memo</b>&nbsp;</td>
                        <td colspan="4">
                            <asp:FileUpload ID="inpFileIGM1" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                
                                <asp:Button ID="btnAttachIGM1" OnClick="btnAttachIGM1_Click" ValidationGroup="BOEGA1"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 3 MB" />
                            &nbsp;
                                <asp:HyperLink ID="hypDoc" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkAddDoc" runat="server" Text="Add More Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_AddMore_Click"
                                    ></asp:LinkButton>
                        </td>
                        
                    </tr>
                   
                    <tr>
                        <td></td>
                        <td colspan="3">
                            
                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileIGM1"
                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                        </td>
                    </tr>
                     <tr id="trDoc2" runat="server">
                          <td></td>
                         <td colspan="4"><table><tr> <td>
                            <b>&nbsp;</td>
                        <td colspan="4">
                            <asp:FileUpload ID="inpFileIGM2" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />&nbsp;
                
                                <asp:Button ID="btnAttachIGM2" OnClick="btnAttachIGM2_Click" ValidationGroup="BOEGA1"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 3 MB" />
                            &nbsp;
                                <asp:HyperLink ID="hypDoc1" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile1" runat="server" Text="Remove Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile1_Click"></asp:LinkButton></td>
                        </tr>
                             <tr>
                        <td></td>
                        <td colspan="4">
                            
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="inpFileIGM1"
                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:Label ID="lblErrBOEAttGA1" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                        </td>
                    </tr>

                                         </table></td>
                       
                    </tr>
                    
                    <tr>
<td style="width:25px;">
                              <b>Remarks</b>&nbsp;</td>
                            <td style="width:40%; text-align:left;">
                                  <asp:TextBox ID="txtremarks" Width="95%" Height="40px" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqFieldRemarks" runat="server" ValidationGroup="BOEGA"
                                ControlToValidate="txtremarks" ErrorMessage="Please Enter Remark."
                                Width="40%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>

            <td>
                <div id="dverro" runat="server" style="width: 100%; text-align: center;" visible="false">
                    <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                </div>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                <center>
                    <asp:Button runat="server" ValidationGroup="BOEGA" ID="btn_Update" Text="Update" Width="90px" CssClass="button" OnClick="btn_Update_Click" />
                    &nbsp; &nbsp;
                    <asp:Button runat="server" ID="btn_Cancel" Text="GO BACK" Width="60px" CssClass="button" CausesValidation="false" OnClick="btn_Cancel_Click" />
                </center>
            </td>
        </tr>
    </table>
</asp:Content>

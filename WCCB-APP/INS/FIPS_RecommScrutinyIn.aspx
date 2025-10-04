<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FIPS_RecommScrutinyIn.aspx.cs" Inherits="INS_FIPS_RecommScrutinyIn" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/Scrutiny.ascx" TagName="SCRPRD" TagPrefix="SCR" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    
    <style type="text/css">
        .blinkytext {
            font-family: Arial, Helvetica, sans-serif;
            font-size: 1.2em;
            color: red;
            font-style: normal;
            font-weight: bold;
        }

        .QuickLinksFlyoutPopup {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }

        .list {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .style1 {
            height: 18px;
        }
    </style>




    <script type="text/javascript" language="javascript">

        $(function () {
            blinkeffect('#ctl00_ContentMainINSIDE_warning');
        })
        function blinkeffect(selector) {
            $(selector).fadeOut('fast', function () {
                $(this).fadeIn('fast', function () {
                    blinkeffect(this);
                });
            });
        }

        function checkSample(txtbox) {
            if (txtbox.value == "0") {
                alert('Number of Samples Can not be 0');
                txtbox.value = "1";
            }
        }

        var timer;
        function blinklink() {

            if (!document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color) {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "red";
            }
            if (document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color == "red") {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "black";
            }
            else {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "red";
            }
            timer = setTimeout("blinklink()", 100);
        }

        function stoptimer() {
            clearTimeout(timer);
        }


        function AlertClearification(thisValue) {

            //var drp_ScrStatus= document.getElementById('ctl00_ContentMainINSIDE_grd_Scrutiny_ctl02_drp_ScrStatus');
            if (thisValue.value == "3") {
                if (confirm('If one product send to clarification, Whole application will send for clarification automatically.Do you want to process?') == true) {
                    setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
                }
                else {

                    thisValue.value = "0";
                    return false;
                }
            }
            else {
                setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
            }
        }

        var TotalChkBx;
        var Counter;
    </script>
    <script type="text/javascript">
        $(function () {
            debugger;
           
            $('[Id$=btn_Cancel]').click(function () {
                $(location).attr('href', 'TO_Scrutiny.aspx');
                return false;
            });
        });

    </script>
    <%-- <asp:ScriptManager ID="scrtmgt" runat="server"></asp:ScriptManager>--%>
    <%-- <asp:UpdatePanel ID="updmain" runat="server">
        <ContentTemplate>--%>

    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <!--Created by nandan rai(17/07/2015)-->
       <%-- <tr>
            <td class="auto-style1">
                <center>
                    <br />
                    <asp:Label ID="lblcustomflag" runat="server" Font-Bold="true" ForeColor="#ff5050"></asp:Label>
                </center>
            </td>
        </tr>--%>
        <!--end Created by nandan rai-->
   <%--     <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="fldset_CHADetails" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>--%>
        <tr>
            <td>

            </td>
        </tr>
                <tr>
            <td>
                      <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Basic Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                    <asp:HiddenField ID="hdnConsignID" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutiny Status</legend>
                    <%--<asp:UpdatePanel runat="server" ID="uppnl" UpdateMode="Always">
                        <ContentTemplate>--%>

                    <asp:GridView runat="server" ID="grd_Scrutiny" OnRowDataBound="grd_Scrutiny_RowDataBound"
                        Width="100%" CssClass="mGrid1" AutoGenerateColumns="False" EnableModelValidation="True">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%#Bind("HS")%>' />
                                    <asp:HiddenField runat="server" ID="hdn_ITEM" Value='<%#Bind("ITEM")%>' />

                                    <asp:HiddenField runat="server" ID="hdn_Prd1" Value='<%#Bind("PRD1")%>' />
                                    <asp:HiddenField runat="server" ID="Hdn_Iecode" Value='<%#Bind("IECODE")%>' />

                                    <%--**************Added By Jitendra as on 25.02.2016****************--%>
                                    <asp:HiddenField runat="server" ID="hdnManf" Value='<%#Bind("Manf")%>' />
                                    <asp:HiddenField runat="server" ID="hdnCoO" Value='<%#Bind("CoO")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="HS Code" DataField="HS">
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Product" DataField="PRD1">
                                <HeaderStyle Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Scrutiny Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ScrStatus" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Physical Examination Required ?">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_SamReq" runat="server" Text='<%# Bind("IsPhysicalExaminationRequired") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample Required ?">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_SamReq" runat="server" Text='<%# Bind("SAMREQ") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Sample Type">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_SamType" runat="server" Text='<%# Bind("RSAMREQ") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Number Of Samples">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Samples" runat="server" Text='<%# Bind("NoofSample") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Remarks" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="16%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Containers To Be Grounded">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ContainersGrd" runat="server" Text='<%# Bind("ContainersGrd") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="10%" ItemStyle-Width="10%" HeaderText="FIPS Recommendation / Alert"
                                Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="Lnkscorecard" runat="server"
                                        ToolTip="Click to see details" OnClick="Lnkscorecard_Click" Font-Bold="True"
                                        Font-Names="TAHOMA" Font-Size="7pt" ForeColor="#36648B" Font-Underline="false"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnFIPS_Reco" runat="server" />
                                    <asp:HiddenField ID="hdnSlotNo" runat="server" />
                                    <asp:HiddenField ID="hdnRepetitionNo" runat="server" />
                                    <asp:HiddenField ID="hdnSeqNo" runat="server" />
                                    <asp:HiddenField ID="hdnType" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                    <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </fieldset>
            </td>
        </tr>


    </table>
    <table width="100%">
        <tr>
            <td>
                <div align="center">
                    <%-- <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>--%>
                    <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 800px;">
                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                        </div>
                        <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblPrrecord" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSImp" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSPrd" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSCoO" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                               <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSManf" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView runat="server" ID="GVtestresult" CssClass="mGrid1" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ConsignmentID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblconid" Text='<%#Bind("ConsignmentID")%>' Width="200px"
                                                        MaxLength="2"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="FIPS Recommendation *">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblRiskid" Text='<%#Bind("FR")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="105px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Test Result">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTestresult" Text='<%#Bind("TestResult")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="105px" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>

                        </table>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                        PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                        BackgroundCssClass="modalBackground" Drag="false">
                    </cc1:ModalPopupExtender>
                    <%--  </ContentTemplate>
                    </asp:UpdatePanel>--%>
                    <asp:Button ID="btn_Cancel" runat="server" CssClass="button" Text="Back" Width="60px" />
                </div>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <%-- <asp:UpdatePanel ID="UpdtPnlClarify" runat="server">
                        <ContentTemplate>--%>
                    <asp:Panel ID="PanelClarify" Height="350px" Width="500px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 500px;">
                            <asp:Button ID="hdTargetControlClarify" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClarify" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                ToolTip="Click here to close" OnClick="imgBtnClarify_Click" CausesValidation="false" />
                        </div>
                        <table width="500px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Scrutiny Clarification Request Details<hr />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                    <br />
                                    <br />
                                    <table width="100%" cellpadding="0" cellspacing="0" border="0px" style="font-family: 'Trebuchet MS'; color: #FFFFFF; font-weight: bold;">
                                        <tr>
                                            <td align="left" style="width: 50%; padding-left: 50px;">Scrutiny Status
                                            </td>
                                            <td align="left" style="width: 50%;">Sent For Clarification
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" style="width: 50%; padding-left: 50px;">
                                                <br />
                                                Remark(s)&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td align="left" style="width: 50%;">
                                                <br />
                                                <asp:TextBox runat="server" ID="txt_SCRRemarks" TextMode="MultiLine" MaxLength="500"
                                                    Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <br />
                                                <br />
                                                <asp:Label runat="server" ID="lbl_ClarMessage" Font-Names="tahoma" Font-Size="9pt"
                                                    Font-Bold="True"></asp:Label><br />
                                                <br />
                                                <asp:Button runat="server" ID="btn_PopClarification" OnClick="btn_PopClarification_Click"
                                                    Text="SUBMIT" Width="70px" CssClass="button" />
                                                &nbsp; &nbsp;<asp:Button runat="server" OnClick="btn_ClarCancel_Click" ID="btn_ClarCancel"
                                                    Text="CANCEL" Width="70px" CssClass="button" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPECLR" runat="server" TargetControlID="hdTargetControlClarify"
                        PopupControlID="PanelClarify" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                        BackgroundCssClass="modalBackground" Drag="false">
                    </cc1:ModalPopupExtender>
                    <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </div>
            </td>
        </tr>
    </table>
    <%--   </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

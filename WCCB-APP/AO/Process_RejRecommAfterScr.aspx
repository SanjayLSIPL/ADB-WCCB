<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Process_RejRecommAfterScr.aspx.cs" Inherits="AO_Process_RejRecommAfterScr" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
   <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

<%--     <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>  
    <script type="text/javascript" language="javascript">
        var timer;
        function blinklink() {
            if (!document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color) {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "red";
            }
            if (document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color == "red") {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "black";
            }
            else {
                document.getElementById('ctl00_ContentMainINSIDE_hyp_Warning').style.color = "red";
            }
            timer = setTimeout("blinklink()", 100);
        }

        function stoptimer() {
            clearTimeout(timer);
        }

        function GetAlert() {
            var txtRemark = document.getElementById('<%=txt_Remarks.ClientID %>');
            if (txtRemark.value == '') {
                alert('Please specify reason/remarks for clarification');
                txtRemark.focus();

                return false;
            }
       }
    </script>

    <style type="text/css">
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
    </style>
    <asp:ScriptManager ID="scriptNoc" runat="server">
    </asp:ScriptManager>
    <table width="100%" align="center" cellpadding="3" cellspacing="3">
        <tr>
            <td align="center">
                <asp:Label ID="lblIsKacha" runat="server" Text="" ForeColor="Red" Font-Size="Large"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <fieldset runat="server" id="Fieldset2" class="login" align="center">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%;" class="bold">Container Nos
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_VesselName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">Custom House Agent Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ChaName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">IE Code
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_IECode" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Importer Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppNo" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Applied On Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppDT" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">Bill Of Entry No
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">Bill Of Entry Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOEDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Import Type
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">HSCode
                                <asp:HiddenField id="hdnCustom" runat="server"/>
                            </td>
                            <td align="left" style="width: 25%;">
                                  <asp:Label ID="lblHSCode" runat="server"></asp:Label>
                            </td>
                        </tr>
                          <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">Description
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblDesc" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                               
                            </td>
                            <td align="left" style="width: 25%;">
                               <asp:HiddenField id="hdnAppID" runat="server"/>
                                <asp:HiddenField id="hdnBOE" runat="server"/>
                                <asp:HiddenField id="hdnHSCODE" runat="server"/>
                                <asp:HiddenField id="hdnItem" runat="server"/>
                                <asp:HiddenField id="hdnItemSrNo" runat="server"/>   
                                <asp:HiddenField id="hdnStatus" runat="server"/>   <%--Added by mansi on 20.07.2018--%>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                
                
                
            </td>
        </tr>
             <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset6" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Clarification History</legend>
                    <clar:clarification runat="server" ID="ghg" />
                </fieldset>
            </td>
        </tr>
             <tr>
        <td><fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">AO/TO Scrutiny Remark</legend>
            <asp:GridView Width="100%" EmptyDataText="No Clarification History Found For This Consignment...!!!" runat="server" ID="grd_Clarification" AutoGenerateColumns="False"
                CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                         <asp:BoundField HeaderText="Remarks" DataField="Remark">
                        <HeaderStyle HorizontalAlign="Center" Width="30%" />
                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Remark Date" DataField="RmkDate">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
             </Columns>
            </asp:GridView>
            </fieldset>
        </td>
    </tr>
        <tr>
            <td style="width: 100%">
                <fieldset>
                    <legend>Remarks</legend>
                    <%--<table width="100%">
                        <tr>
                            <td>--%>
                    <asp:TextBox CssClass="textEntry" runat="server" ID="txt_Remarks" Width="100%" Height="30px"
                        TextMode="MultiLine"></asp:TextBox>
                    <%-- </td>
                        </tr>
                    </table>--%>
                </fieldset>
            </td>
        </tr>

 
       <tr>
                        <td align="center" colspan="2">
                            <asp:Label ID="lblErrlblMessage" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="btnAccept" CssClass="button" Width="196px" runat="server" Text="Item(s) in FSSAI Scope "
                    OnClientClick="return ShowSendingProgress('AC');" OnClick="btnAccept_Click" Visible="false"/>
                 &nbsp; &nbsp;
                <asp:Button ID="btn_Reject" CssClass="button" Width="96px" runat="server" Text="Generate NCC"
                    OnClientClick="return ShowSendingProgress('R');" OnClick="btn_Reject_Click" />
                 &nbsp; &nbsp;
                <asp:Button ID="btn_Cancel" CssClass="button" Width="80px" runat="server" OnClick="btn_Cancel_Click"
                    Text="Cancel"  />
            </td>
        </tr>
        
    </table>
    
    <%-- *********Added by jitendra as on 29/04/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
             Please wait ... 
    </div>


</asp:Content>


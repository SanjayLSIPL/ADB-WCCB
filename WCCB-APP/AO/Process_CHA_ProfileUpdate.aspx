<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Process_CHA_ProfileUpdate.aspx.cs" Inherits="AO_Process_CHA_ProfileUpdate" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%-- <asp:UpdatePanel ID="Upnl" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                        <ContentTemplate>--%>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Validations.js"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <%--<script src="../JS/jquery-1.6.min.js"></script>--%>
     <script src="../JS/encmd5.js" type="text/javascript"></script>
     <script src="../JS/JScript.js" type="text/javascript"></script>
    <script type="text/javascript">
        //var defaultText = "Enter your text here";
        function WaterMark(txt, evt, Content) {
            if (txt.value.length == 0 && evt.type == "blur") {
                txt.style.color = "gray";
                txt.value = Content;
            }
            if (txt.value == Content && evt.type == "focus") {
                txt.style.color = "black";
                txt.value = "";
            }
        }
    </script>

    
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>

    <input id="fssai" runat="server" type="hidden" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <input id="txtPass" type="hidden" name="TxtPass" runat="server" />
    <cc1:ToolkitScriptManager ID="scriptmgt" runat="server"></cc1:ToolkitScriptManager>
    <div id="dvmain" runat="server">
 <%--       <asp:UpdatePanel ID="UPNL" runat="server">
            <ContentTemplate>--%>
   
              <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <table align="left" cellpadding="5" cellspacing="5" width="100%">
                                <tr>
                                    <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99%;">
                                        <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold"> Custom House Agent Profile Update Approval Page</asp:Label>
                                    </td>
                                </tr>

                                <tr>
                                    <td>

                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                      </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding-top:30px;">

                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td height="20" align="right" style="border-style: solid; border-width: 1px; border-color: #C0C0C0; width: 20%; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent License No.
                                                </td>
                                                <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 15%; text-align: left;padding-left: 5px;">
                                                    <asp:Label ID="lblChaLicense"  runat="server"
                                                        Width="87%"  Font-Bold="False"></asp:Label>

                                                </td>
                                                <td align="right" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent (CHA)/Company Name
                                                </td>
                                                <td align="left" width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;padding-left: 5px;">
                                                    <asp:Label runat="server"  ID="lblCompyName"
                                                        Width="97%"></asp:Label>


                                                </td>
                                            </tr>



                                        </table>
                                    </td>
                                </tr>

                                

                                <tr id="trRegDetails" runat="server">
                                    <td>
                                        <fieldset runat="server" id="fldRegDetails" class="login">
                                            <legend>Customs Registration Detail(s)</legend>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                       
                                                <tr  id="trCHAliceValidty" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; width:27%; border-width: 1px; border-color: #C0C0C0;  font-weight: bold; text-align: left; padding-left: 5px;">Date Of Issue&nbsp;
                                                    </td>
                                                    <td align="left"  style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;padding-left: 5px">
                                                        <asp:Label runat="server"   ID="lblIssueDate"
                                                            Width="97%"></asp:Label>
                                                    </td>
                                                    <td height="20" align="right" style="border-style: solid solid solid solid;width:25%;  border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Valid Upto&nbsp;
                                                    </td>
                                                    <td align="left" style="border-width: 1px; border-color: #C0C0C0; border-style: solid solid solid none;  text-align: left;padding-left: 5px">
                                                        <asp:Label runat="server"   ID="lblValidDate"
                                                            MaxLength="10" onkeypress="return false;" onkeyup="return false;" Width="97%"></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr id="trCHALicense" runat="server">
                                                    <td height="20" align="right"  style="border-style: none solid solid solid; width:27%;  border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; width:400px;">Scanned Copy of CHA License&nbsp;
                                                    </td>
                                                    <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none;   border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                
                                                        <asp:HyperLink ID="HypView" runat="server" Target="_blank" Text="View CHA License"
                                                            Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            Font-Underline="false"></asp:HyperLink>
                                                 <asp:Label ID="lblNotAvailable" runat="server" Text="-N/A-" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trCHAPhoto" runat="server">
                                                    <td align="right" style="border-style: none solid solid solid; width:27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">&nbsp;</td>
                                                    <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        &nbsp;

                                                     
                                                    </td>
                                                </tr>

                                              <asp:HiddenField id="hdnIssuedLocation" runat="server"/>
                                               <asp:HiddenField id="hdnportId" runat="server"/>
                                                <asp:HiddenField id="hdnLicenseCopy" runat="server"/>
                                                 <asp:HiddenField id="hdnSuppDOC1" runat="server"/>
                                                 <asp:HiddenField id="hdnSuppDOC2" runat="server"/>
                                            </table>
                                        </fieldset>
                                    
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr >
                        <td>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr id="trBDetails" runat="server">
                                    <td>
                                        <fieldset runat="server" id="Fieldset1" class="login">
                                            <legend>Business Detail(s)</legend>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr id="trChaName" runat="server">
                                                    <td align="right" style="border: 1px solid #C0C0C0; width:35%; height: 20px; font-weight: bold; text-align: left; padding-left: 5px;">Custom House Agent (CHA)/Company Name&nbsp;
                                                    </td>
                                                    <td colspan="4"  align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px solid #C0C0C0; border-bottom: 1px solid #C0C0C0; height: 20px; text-align: left; padding-left: 5px">
                                                        <asp:Label ID="lblCompyName1"   runat="server"
                                                            Width="97%" MaxLength="200"></asp:Label>
                                                      
                                                    
                                                        &nbsp;
                                                                                                          
                                                    
                                                    </td>
                                                </tr>
                                                <tr id="trChaRegAdd" runat="server">
                                                    <td height="20" align="right" style="border-style: solid solid solid solid; width:27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Registered Address&nbsp;
                                                    </td>
                                                    <td align="left" colspan="2" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;padding-left: 5px">
                                                        <asp:Label ID="lblChaAdd1" Width="97%" 
                                                            runat="server" MaxLength="180"></asp:Label>
                                                    
                                                       
                                                    </td>
                                                    <td align="right" style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">City&nbsp;
                                                    </td>
                                                    <td align="left" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;padding-left: 5px">
                                                        <asp:Label ID="lblCityName"   onkeypress="return isCharKey(event);"
                                                            runat="server" MaxLength="50" Width="97%"></asp:Label>
                                                      </td>
                                                </tr>
                                                <tr id="trChaRegState" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; border-width: 1px; width:27%; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">State&nbsp;
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;padding-left: 5px"
                                                        align="left">
                                                        <asp:Label ID="lblState" runat="server"></asp:Label>
                                                      </td>
                                                    <td align="right" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%">Pin&nbsp;
                                                    </td>
                                                    <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; height: 20px; text-align: left;padding-left: 5px">
                                                        <asp:Label ID="lblPinCode"   runat="server"
                                                            Width="97%"></asp:Label>
                                                       
                                                 
                                                    </td>
                                                </tr>
                                                <tr id="trChaEmail" runat="server">
                                                    <td height="20" align="right" style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">E Mail&nbsp;
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;padding-left: 5px"
                                                        align="left">
                                                        <asp:Label ID="lblEmail" runat="server"  
                                                            MaxLength="50" Width="97%"></asp:Label>
                                                      
                                                    </td>
                                                    <td align="right" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%">
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;">
                                     
                                                    </td>
                                                </tr>
                                              
                                                <tr id="trChaMobile" runat="server">
                                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">Mobile No&nbsp;
                                                    </td>
                                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;padding-left: 5px"
                                                        align="left">
                                                         <asp:Label ID="lblMobile" runat="server"  
                                                              Width="97%"></asp:Label>
                                                     
                                                    </td>
                                                    <td align="right" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                                        colspan="2" width="25%">
                                                    </td>
                                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; text-align: left;">
                                                       
                                                    </td>
                                                </tr>
                                                  <tr id="trCHAAdd1" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; width:27%;  border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">&nbsp;Supporting Document 1&nbsp;
                                                    </td>
                                                    <td align="left" colspan="4" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:HyperLink ID="HypViewAdd1" Target="_blank" runat="server" Text="View ID Proof"
                                                            Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            Font-Underline="false"></asp:HyperLink>
                                                   <asp:Label ID="lblDOC1" runat="server" Text="-N/A-" Visible="false"></asp:Label>
                                                        </td>
                                                </tr>

                                                <tr id="trCHAAdd2" runat="server">
                                                    <td align="right" style="border-style: solid solid solid solid; width:27%;  border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px; height: 20px;">Supporting Document 2&nbsp;
                                                    </td>
                                                    <td align="left" colspan="4" style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:HyperLink ID="HypViewAdd2" Target="_blank" runat="server" Text="View ID Proof"
                                                            Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            Font-Underline="false"></asp:HyperLink>
                                                        <asp:Label ID="lblDOC2" runat="server" Text="-N/A-" Visible="false"></asp:Label>
                                <br />
                                                    </td>
                                                </tr>
                                                
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr id="trAlreadyAddedAuth" runat="server">
                                    <td colspan="2">
                                          &nbsp;</td>
                                </tr>
                                <tr runat="server" id="TR_PORT">
            <td colspan="4" >
                <fieldset style="margin: 0;" runat="server" id="Fieldset5">
                    <legend>PORTS ASSOCIATED To CUSTOM HOUSE AGENT'S ACCOUNT</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                         <tr>
                         <td style="border-style: Solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"
                                align="right" id="Td1" runat="server" width="25%" class="bold">
                             Active Ports
                            </td>
                            <td colspan="3" id="Td2"  align="left"  runat="server" style=" 
                                text-align: left; border-style: Solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:CheckBoxList ID="chkPort" runat="server" RepeatColumns="4"  
                                     
                                    RepeatDirection="Horizontal"  AutoPostBack="false"
                                    CellPadding="3" CellSpacing="3" Width="100%" Enabled="False" >
                                </asp:CheckBoxList>
                                <br />
                                <asp:Label ID="lblMsg" runat="server" Text="* Master Port Can not be changed."  Visible="false"  ForeColor="red" Font-Size="Smaller"></asp:Label> 
                            </td>
                        </tr>           
                                
                    </table>
                </fieldset>
            </td>
        </tr>
                                <tr id="trAuthPerDetails" runat="server">
                                    <td colspan="2">
                                        <asp:Panel runat="server" ID="pnl">
                                            <fieldset runat="server" id="Fieldset2" class="login">
                                                <legend>Authorized Person's Detail(s)</legend>
                                                <asp:UpdatePanel ID="gvauth" runat="server" UpdateMode="Always">
                                                    <ContentTemplate>
                                                        <asp:GridView ID="GVAuthorizedPersons" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                            EmptyDataText="No Authorized person added by CHA.." EmptyDataRowStyle-HorizontalAlign="Center">
                                            <Columns>
                                                <asp:BoundField HeaderText="Name" DataField="CHA_AuthPerson" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Designation" DataField="Designation" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Email" DataField="Email" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Mobile" DataField="Mobile" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="City" DataField="City" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Port" DataField="Port" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                            </Columns>
                                        </asp:GridView>


                                                        
                                                    </ContentTemplate>

                                                </asp:UpdatePanel>
                                                <%--  <table width="100%">
                            <tr>
                                <td style="width: 100%;">--%>
                                                <%-- </td>
                            </tr>
                        </table>--%>
                                            </fieldset>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr id="trRemarks" runat="server">
                                    <td style="padding: 5px;">
                                        <table width="100%" cellpadding="0" cellspacing="0">

                                            <tr>

                                                <td height="20" align="right" style="border-style: solid solid solid solid; width:27%; border-width: 1px; border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"> CHA Remarks
                                                </td>
                                                <td colspan="3" align="left" style="border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <asp:Label ID="lblRemarks" Width="99%"  
                                                         runat="server"></asp:Label>


                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="trSubmit" runat="server">
                                    <td style="padding: 5px;">
                              <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Process Options </legend>
                    <table width="100%" border="1px">
                        <tr style="height: 30px">
                            <td align="left" style="width: 25%; font-family: Tahoma" class="bold">
                                &nbsp;&nbsp;&nbsp;Remarks&nbsp;
                            </td>
                            <td align="left" style="width: 70%">
                                <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" MaxLength="500" Width="500"
                                    Height="30px" ToolTip="Please Enter Remark(s)"></asp:TextBox>
                                <asp:HiddenField ID="P1" runat="server" Visible="false" />
                                <asp:HiddenField ID="J1" runat="server" Visible="false" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table width="100%" border="0" cellspacing="0" cellpadding="2" align="center">
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblErrMsg" Visible="false" runat="server" ForeColor="Red"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                           <%--     <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>--%>
                            </td>
                        </tr>
                        <tr style="height: 50px">
                            <td align="center" colspan="2">
                                <asp:Button ID="btnApprove" CssClass="button" Width="80px" runat="server" Text="Approve"
                                    OnClick="btnApprove_Click" OnClientClick="return convertTomd5_processcha();" />
                                &nbsp;&nbsp;<asp:Button Width="80px" CssClass="button" ID="BtReject" runat="server"
                                    Text="Reject" OnClientClick="return confirm('Are you sure you want to Reject Application?')"
                                    OnClick="BtReject_Click" ToolTip="Click Here To Reject Custom House Agent(CHA) Registration" />
                                &nbsp;&nbsp;<asp:Button Width="80px" CssClass="button" ID="btnBack" runat="server"
                                    Text="Back" OnClick="btnBack_Click" ToolTip="Click Here To Return Back" />
                            </td>
                        </tr>
                    </table>
                              </fieldset>
                               </td>
                                </tr>

                            </table>
                        </td>
                    </tr>
                </table>
     <%--       </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:PostBackTrigger ControlID="BtnAttached" />
                <asp:PostBackTrigger ControlID="BtnAttachedID" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </div>

</asp:Content>




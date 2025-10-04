<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PaymentRefund.aspx.cs" Inherits="AO_PaymentRefund" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }

        .ajax__calendar_container {
            position: absolute;
            z-index: 100003 !important;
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
           z-index: 10000;
           position:absolute
        }

        .style1 {
            height: 18px;
        }
    </style>
    <%--<script src="../JS/jquery-1.6.min.js" type="text/javascript"></script>--%>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
   <%-- <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>
    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_divexport");
            var WindowObject = window.open('', "PrintWindow", "width=600,height=200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
        function calendarShown(sender, args) {
            sender._popupBehavior._element.style.zIndex = 100005;
        }
        //$('#lnk_Home').click(function () {
        //    location.reload();
        //});
    </script>
    <asp:ScriptManager runat="server" ID="scrmng">
    </asp:ScriptManager>
    <%--<fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">--%>
        <%--        <asp:Panel ID="pnlPerson" runat="server">--%>
        <%--<legend style="margin: 0;"><b>Payments Made By Custom House Agents/Importers</b> </legend>--%>
        <table width="980px" style="padding-top: 10px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
            <%--<tr><td align="center" colspan="2" style="color:blue; font-size:13pt"><b>Payments Made By Custom House Agents/Importers</b></td></tr>--%>
            <tr><td align="center" colspan="2">&nbsp;&nbsp;&nbsp;&nbsp;</td></tr>

            <tr>
                <td class="bold" style="width: 40%;" align="right">From Date &nbsp;<%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a transaction 'FROM' date for which you want to generate the report, This selection is Mandatory If you want to generate a report for specific period of time." />--%></td>
                <td style="width: 60%;" align="left">&nbsp;
                    <asp:TextBox ID="txtFromDate" onkeypress="return false;" runat="server"></asp:TextBox>
                    <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_From" runat="server" PopupButtonID="Image2" Format="dd/MM/yyyy"
                        TargetControlID="txtFromDate">
                    </cc1:CalendarExtender>

                    <span id="spnfrmdt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label ID="lblfrmdt" runat="server"></asp:Label></span>

                    <%--   <asp:RequiredFieldValidator ID="rfqfrmdt" runat="server" ControlToValidate="txtFromDate" ValidationGroup="S" ErrorMessage="Please Select From date.">

                    </asp:RequiredFieldValidator>--%>
                </td>
            </tr>
             <tr>
                <td class="bold" style="width: 40%;" align="right">To Date &nbsp;<%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a transaction 'TO' date for which you want to generate the report, This selection is Mandatory If you want to generate a report for specific period of time." />--%></td>
                <td style="width: 60%;" align="left">&nbsp;
                    <asp:TextBox ID="txtToDate" onkeypress="return false;" runat="server"></asp:TextBox>
                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_To" runat="server" PopupButtonID="Image1" Format="dd/MM/yyyy"
                        TargetControlID="txtToDate">
                    </cc1:CalendarExtender>
                    <span id="spnTodt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label ID="lblTodt" runat="server"></asp:Label></span>
                    <%--<asp:RequiredFieldValidator ID="rfqTodt" runat="server" ControlToValidate="txtToDate" ValidationGroup="S" ErrorMessage="Please Select To date.">
                 </asp:RequiredFieldValidator>--%>
                </td>
            </tr>
            <tr><td class="bold" style="width: 40%;" align="right">Consignment ID</td><td  style="width: 60%;" align="left">&nbsp;&nbsp;<asp:TextBox ID="txtConsId" runat="server"></asp:TextBox></td></tr>
            <tr><td class="bold" style="width: 40%;" align="right">Transaction Ref. No.</td><td  style="width: 60%;" align="left">&nbsp;&nbsp;<asp:TextBox ID="txtTxnRef" runat="server"></asp:TextBox></td></tr>
            <tr id="trPayType" runat="server" visible="false">
                <td class="bold" style="width: 40%;" align="right">Payment Gateway</td>
                <td style="width: 60%;" align="left">
                    <asp:RadioButtonList ID="rdlstPayType" runat="server" RepeatDirection="Horizontal" CellSpacing="5">
                        <asp:ListItem Text=" Bank of Baroda" Value="1"></asp:ListItem>
                        <asp:ListItem Text=" State Bank of India" Value="2"></asp:ListItem>
                        
                    </asp:RadioButtonList>
                </td>
            </tr>
              <tr id="trPort" runat="server">
                <td class="bold" style="width: 40%;" align="right">Port</td>
                <td style="width: 60%;" align="left">
                    <asp:DropDownList ID="ddlPort" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="bold" style="width: 40%;" align="right">Report for: </td>
                <td style="width: 60%;" align="left">
                    <asp:RadioButtonList ID="rdlistTRXN" runat="server" RepeatDirection="Horizontal" CellSpacing="5">
                        <asp:ListItem Text=" All Payments" Value="1" Selected="True"></asp:ListItem>
                        <asp:ListItem Text=" Payments for Refund " Value="2"></asp:ListItem>
                        <asp:ListItem Text=" Refunded Payments " Value="3"></asp:ListItem>
                        

                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btn_Search" Text="Generate Report" Width="100px" ValidationGroup="S" CssClass="button"
                        runat="server"
                        OnClick="btn_Search_Click" OnClientClick="return ShowSendingProgress('D');"></asp:Button>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Button ID="bthClrSearch" Text="Clear Search" Width="100px" ValidationGroup="S" CssClass="button"
                        runat="server"
                        OnClick="btn_ClearSearch_Click" ></asp:Button>
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 40%; font-weight: bold;"></td>
                <td align="right" style="width: 60%;" id="tdbutton" runat="server" visible="false">
                    <asp:Button runat="server" ID="lnk_Export" Text="Export To Excel" ToolTip="Click to export the report to an PDF file."
                        Visible="false" CssClass="button" Width="100px"></asp:Button>&nbsp;&nbsp;
                     <input type="button" class="button" value="Print" title="Click to Print." onclick="printPageContent(ctl00_ContentMainINSIDE_divexport)" />&nbsp;&nbsp;
                   
                </td>
            </tr>

            <tr>

                <td colspan="2" align="left" style="width: 40%; font-size: 100; font-weight: bold;">
                    <div runat="server" id="msgCol" visible="false">
                        Search Criteria : From date
                        <asp:Label runat="server" ID="lbl_FRMDT" Font-Bold="True"></asp:Label>
                        To date
                        <asp:Label Font-Bold="True" runat="server" ID="lbl_TODT"></asp:Label>
                        <%-- and Lab name
                        <asp:Label runat="server" Font-Bold="True" ID="lbl_LabName"></asp:Label>
                        and Payment Type
                         <asp:Label runat="server" Font-Bold="True" ID="lblPtype"></asp:Label>--%>
                        and Payment Gateway
                        <asp:Label runat="server" Font-Bold="True" ID="lblPGateway"></asp:Label>
                    </div>
                </td>

            </tr>
            <%-- <tr>
                <td colspan="2" align="left" style="width: 40%; font-size:100; font-weight: bold;">
                         <div runat="server" id="Div1" visible="false">
                        <p style="color:red; font-size:100; margin:0 0 0 0">Note : 1- Report generated based on payment submission in FICS.</p>
                       </div>
                </td>
          
            </tr>

             <tr>
                <td colspan="2" align="left" style="width: 40%; font-size:100; font-weight: bold;">
                         <div runat="server" id="Div2" visible="false">
                        <p style="color:red; font-size:100; margin:0 0 0 0"> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2- Transaction amount included 1.8% transaction charges in case of SBI.</p>
                       </div>
                </td>
          
            </tr>--%>
        </table>
        <%--divexport--%>
        <div id="divexport" runat="server">
            <div id="dvHeader" visible="false" runat="server" width="980px" style="text-align: center; font-weight: bold; font-size: medium;">
                <u>Payments Made By Custom House Agents/Importers</u>
            </div>
             <table width="980px" class="imagetable1">
                 <tr><td>

                       <asp:GridView runat="server" CssClass="mGrid1" EnableViewState="true" AllowPaging="true" PageSize="50" AutoGenerateColumns="False"
                ID="grd_Payment" OnPageIndexChanging="grd_Payment_PageIndexChanging" EmptyDataText="No Result(s) Found...!!!"
                OnRowDataBound="grd_Payment_RowDataBound" OnDataBound="grd_Payment_DataBound" ShowFooter="false">
                <EmptyDataRowStyle ForeColor="Red" Width="100%" />
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Consignment ID">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lbl_APPID" Text='<%#bind("CONSIGNMENTID")%>'></asp:Label>
                            <asp:HiddenField ID="hdnPGNo" runat="server" Value='<%#bind("TXN_REFNO")%>' />
                            <asp:HiddenField ID="hdnPGNAME" runat="server" Value='<%#bind("PGNAME")%>' />
                        </ItemTemplate>
                        <HeaderStyle Width="120px"></HeaderStyle>
                    </asp:TemplateField>

                     <asp:BoundField DataField="port_name" HeaderText="PORT">
                         <HeaderStyle Width="120px"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center" Width="120px" />
                    </asp:BoundField>

                    <asp:BoundField  DataField="CHA"
                        HeaderText="Applicant">
                        <HeaderStyle Width="150px"></HeaderStyle>
                        <ItemStyle Width="150px" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField HeaderStyle-Width="150px" ItemStyle-Width="150px" DataField="Importer"
                        HeaderText="Importer">
                        <HeaderStyle Width="150px"></HeaderStyle>
                        <ItemStyle Width="150px" HorizontalAlign="Center" ></ItemStyle>
                    </asp:BoundField>
                    <%--<asp:BoundField DataField="SMPL" HeaderText="No. of Samples">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>--%>
                    <%-- <asp:BoundField DataField="BNK" HeaderText="Payment Type" />--%>
                    <asp:BoundField DataField="PGNAME" HeaderText="Payment Gateway" HeaderStyle-Width="75px" ItemStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="TXN_REFNO" HeaderText="Transaction No.">
                        <HeaderStyle Width="120px"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center" Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TXN_AMNT" HeaderText="Transaction Amount">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="TRAN_DATE" HeaderText="Transaction Date">
                        <HeaderStyle Width="80px"></HeaderStyle>
                        <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="REFUNDDATE" HeaderText="Refunded On">
                        <HeaderStyle Width="80px"></HeaderStyle>
                        <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="REMARK" HeaderText="Refund Detail" >
                        <HeaderStyle Width="80px"></HeaderStyle>
                        <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <%--             <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="SamDate" HeaderText="Sample Dispatch Date">
                    <HeaderStyle Width="80px"></HeaderStyle>
                          <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                      </asp:BoundField>
                <asp:BoundField DataField="LBN" HeaderText="Laboratory" Visible="false" />--%>
                    <%-- <asp:BoundField DataField="AMT" HeaderText="Amount(INR) Incl. of Service Tax">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>--%>
                     <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                           
                            <asp:Label runat="server" ID="lblStatus" Text='<%#bind("TxnStatusinFICS")%>'></asp:Label>

                        </ItemTemplate>
                        <HeaderStyle Width="80px" HorizontalAlign="Center"></HeaderStyle>
                          <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnStatus" runat="server" Value='<%#bind("TxnStatusinFICS")%>'  />
                            <asp:LinkButton runat="server" ID="lnkAction" OnClick="lnkAction_Click" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Font-Underline="false"></asp:LinkButton>

                        </ItemTemplate>
                       <%--<HeaderStyle HorizontalAlign="Center" />
                       <ItemStyle HorizontalAlign="Center" />--%>
                    </asp:TemplateField>

                </Columns>
                <PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>
                <%--<FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#C0C0C0" />--%>
            </asp:GridView>

                     </td></tr></table>

          




        </div>
        <%--  </asp:Panel>--%>
<%--    </fieldset>--%>
    <%-- *********Added by jitendra as on 09/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; font-size: medium; font-weight: 500;">
        <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br />
        <br />
        Please wait...
    </div>
    <table width="980px">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="400px" Width="700px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 700px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="700px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Update Refund Status
                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="90%" cellpadding="0" cellspacing="0" border="0" class="imagetable"
                                                id="tabAppointment" runat="server">
                                                <tr>
                                                    <%--  <td colspan="4" style="border-style: solid none none none; border-width: 1px; width: 100%;
                                                        border-color: #838B8B">
                                                        <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    </td>--%>
                                                    <td style="border-style: none;">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-style: none;">
                                                        <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                                                            <%--                                                            <legend style="margin: 0;"><span style="color: White;">Update Refund Status</span>
                                                            </legend>--%>
                                                            <table cellpadding="0" cellspacing="0" width="100%">
                                                                <tr>
                                                                    <td style="color: white; font-weight:bold" align="right">Application ID: </td>
                                                                    <td align="left">
                                                                        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblConsing" runat="server" ForeColor="White"></asp:Label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="color: white;font-weight:bold" align="right">Transaction Ref. No.: </td>
                                                                    <td align="left">
                                                                        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblTxnRefNo" runat="server" ForeColor="White"></asp:Label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="color: white;font-weight:bold" align="right">Refund Date<%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a transaction 'TO' date for which you want to generate the report, This selection is Mandatory If you want to generate a report for specific period of time." />--%></td>
                                                                    <td align="left">
                    &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtRefundDate" onkeypress="return false;" runat="server"></asp:TextBox>
                                                                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                                                        <cc1:CalendarExtender ID="cldRefdate" runat="server" PopupButtonID="Image3" Format="dd/MM/yyyy"
                                                                            TargetControlID="txtRefundDate" OnClientShown="calendarShown">
                                                                        </cc1:CalendarExtender>
                                                                     <%--   <span id="Span1" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                                            <asp:Label ID="Label1" runat="server"></asp:Label></span>--%>
                                                                        <%--<asp:RequiredFieldValidator ID="rfqTodt" runat="server" ControlToValidate="txtToDate" ValidationGroup="S" ErrorMessage="Please Select To date.">
                 </asp:RequiredFieldValidator>--%>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="color: white; font-weight:bold" align="right">Refund Details:</td>
                                                                    <td align="left">

                                                                        &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtRefundRemark" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="2">
                                                                        <asp:Button ID="btnUpdate" Text="Update" runat="server" OnClick="btnUpdate_Click" /></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="2">
                                                                        <asp:Label ID="lblMsg" runat="server" ForeColor="Red" /></td>
                                                                </tr>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                        <asp:HiddenField ID="hdnPG" runat="server" />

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

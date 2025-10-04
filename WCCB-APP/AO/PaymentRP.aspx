<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PaymentRP.aspx.cs" Inherits="AO_PaymentRP" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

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
                  //$('#lnk_Home').click(function () {
                  //    location.reload();
                  //});
    </script>
    <asp:ScriptManager runat="server" ID="scrmng">
    </asp:ScriptManager>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
<%--        <asp:Panel ID="pnlPerson" runat="server">--%>
        <legend style="margin: 0;">Payments Made By Custom House Agents/Importers </legend>
        <table width="100%" class="imagetable1">
            <tr>
                <td class="bold" style="width: 40%;" align="right">
                   From Date &nbsp;<%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a transaction 'FROM' date for which you want to generate the report, This selection is Mandatory If you want to generate a report for specific period of time." />--%></td>
                <td style="width: 60%;" align="left">
                    &nbsp;
                    <asp:TextBox ID="txtFromDate" onkeypress="return false;" onPaste="return false;" onkeydown="return false;" runat="server"></asp:TextBox>
                    <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_From" runat="server" PopupButtonID="Image2" Format="dd/MM/yyyy"
                        TargetControlID="txtFromDate">
                    </cc1:CalendarExtender>
                      
                     <span id="spnfrmdt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;"> <asp:Label ID="lblfrmdt" runat="server"></asp:Label></span>
                             
                 <%--   <asp:RequiredFieldValidator ID="rfqfrmdt" runat="server" ControlToValidate="txtFromDate" ValidationGroup="S" ErrorMessage="Please Select From date.">

                    </asp:RequiredFieldValidator>--%>
                </td>
            </tr>
            <tr>
                <td class="bold" style="width: 40%;" align="right">
                    To Date &nbsp;<%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a transaction 'TO' date for which you want to generate the report, This selection is Mandatory If you want to generate a report for specific period of time." />--%></td>
                <td style="width: 60%;" align="left">
                    &nbsp;
                    <asp:TextBox ID="txtToDate" onkeypress="return false;" onPaste="return false;" onkeydown="return false;" runat="server"></asp:TextBox>
                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_To" runat="server" PopupButtonID="Image1" Format="dd/MM/yyyy"
                        TargetControlID="txtToDate">
                    </cc1:CalendarExtender>
                    <span id="spnTodt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;"> <asp:Label ID="lblTodt" runat="server" ></asp:Label></span>
                     <%--<asp:RequiredFieldValidator ID="rfqTodt" runat="server" ControlToValidate="txtToDate" ValidationGroup="S" ErrorMessage="Please Select To date.">
                 </asp:RequiredFieldValidator>--%>
                </td>
            </tr>
                <tr>
                <td class="bold" style="width: 40%;" align="right">
                    Payment Type&nbsp;<%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a laboratory name for which you want to generate the report, This selection is mandatory if you want to generate the report for a specific laboratory." />--%></td>
                <td style="width: 60%;" align="left">
                    &nbsp;
                    <asp:DropDownList ID="ddlrptType" Width="290px" runat="server">
                        <asp:ListItem Text="-All-" Value="1"></asp:ListItem>
                         <asp:ListItem Text="Sample Payment Details" Value="2"></asp:ListItem>
                         <asp:ListItem Text="Re-Test Payment  Details" Value="3"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="bold" style="width: 40%;" align="right">
                    Laboratory Name&nbsp;<%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a laboratory name for which you want to generate the report, This selection is mandatory if you want to generate the report for a specific laboratory." />--%></td>
                <td style="width: 60%;" align="left">
                    &nbsp;
                    <asp:DropDownList ID="drpdwn_LabNames" Width="290px" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
                  <tr>
                <td class="bold" style="width: 40%;" align="right">
                   
                    Payment Mode</td>
                <td style="width: 60%;" align="left">
                 <asp:RadioButtonList ID="rdlstPayCategory" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rdlstPayCategory_SelectedIndexChanged" AutoPostBack="True" CellPadding="5" CellSpacing="4">
                     <asp:ListItem Text=" Online" Value="1"></asp:ListItem>
                      <asp:ListItem Text=" Demand Draft" Value="2"></asp:ListItem>
                      <asp:ListItem Text=" Both" Value="3" Selected="True"></asp:ListItem>
                 </asp:RadioButtonList>   
                </td>
            </tr>
                          <tr id="trPayType" runat="server" visible="false">
                <td class="bold" style="width: 40%;" align="right">
                   
                    Payment Gateway</td>
                <td style="width: 60%;" align="left">
                 <asp:RadioButtonList ID="rdlstPayType" runat="server" RepeatDirection="Horizontal" CellSpacing="5">
                     <asp:ListItem Text=" Bank of Baroda" Value="1"></asp:ListItem>
                      <asp:ListItem Text=" State Bank of India" Value="2"></asp:ListItem>
                      <asp:ListItem Text=" All" Value="3" Selected="True"></asp:ListItem>
                 </asp:RadioButtonList>   
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btn_Search" Text="Generate Report" Width="100px" ValidationGroup="S" CssClass="button"
                        runat="server" ToolTip="TO GENERATE A REPORT PLEASE SELECT A PERIOD BY SELECTING FROM DATE AND TO DATE AND LAB NAME FOR WHICH YOU WANT TO GENERATE THE REPORT OR LEAVE THE LAB SELECTION AS ALL IF YOU WANT TO GENERATE REPORT FOR ALL THE LABS, AND CLICK ON GENERATE REPORT."
                        OnClick="btn_Search_Click"  OnClientClick="return ShowSendingProgress('D');"></asp:Button>
                </td>
            </tr>
                <tr>
                <td align="left" style="width: 40%; font-weight: bold;">
         
                </td>
                <td align="right" style="width: 60%;" id="tdbutton" runat="server" visible="false">
                    <asp:Button runat="server" ID="lnk_Export" Text="Export To Excel" ToolTip="Click to export the report to an PDF file."
                        Visible="false" CssClass="button" Width="100px" OnClick="lnk_PDF_Click"></asp:Button>&nbsp;&nbsp;
                     <input  type="button" class="button" value="Print" title="Click to Print." onclick="printPageContent(ctl00_ContentMainINSIDE_divexport)" />&nbsp;&nbsp;
                   
                </td>
            </tr>
           
                <tr>
                     
                <td colspan="2" align="left" style="width: 40%; font-size:100; font-weight: bold;">
                         <div runat="server" id="msgCol" visible="false">
                        Search Criteria : From date
                        <asp:Label runat="server" ID="lbl_FRMDT" Font-Bold="True"></asp:Label>
                        To date
                        <asp:Label Font-Bold="True" runat="server" ID="lbl_TODT"></asp:Label>
                        and Lab name
                        <asp:Label runat="server" Font-Bold="True" ID="lbl_LabName"></asp:Label>
                        and Payment Type
                         <asp:Label runat="server" Font-Bold="True" ID="lblPtype"></asp:Label>
                        and Payment Gateway
                        <asp:Label runat="server" Font-Bold="True" ID="lblPGateway"></asp:Label>
                    </div>
                </td>
          
            </tr>
 <tr>
                <td colspan="2" align="left" style="width: 40%; font-size:100; font-weight: bold;">
                         <div runat="server" id="Div1" visible="false">
                        <p style="color:red; font-size:100; margin:0 0 0 0">Note : 1- Report generated based on Date of Dispatch.</p>
                       </div>
                </td>
          
            </tr>

             <tr>
                <td colspan="2" align="left" style="width: 40%; font-size:100; font-weight: bold;">
                         <div runat="server" id="Div2" visible="false">
                        <p style="color:red; font-size:100; margin:0 0 0 0"> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2- Transaction amount included 1.8% transaction charges in case of SBI.</p>
                       </div>
                </td>
          
            </tr>
        
        </table>
<%--divexport--%>
        <div id="divexport" runat="server">
            <div id="dvHeader"  visible="false" runat="server" width="100%" style="text-align:center; font-weight:bold; font-size:medium;">
               <u> Payments Made By Custom House Agents/Importers</u>
            </div>
            <div id="dvSummary" visible="false" runat="server" width="100%" style="font-weight:bold;">
                 Search Criteria : From date
                        <asp:Label runat="server" ID="lbl_FRMDT1" Font-Bold="True"></asp:Label>
                        To date
                        <asp:Label Font-Bold="True" runat="server" ID="lbl_TODT1"></asp:Label>
                        and Lab name
                        <asp:Label runat="server" Font-Bold="True" ID="lbl_LabName1"></asp:Label>
                        and Payment Type
                         <asp:Label runat="server" Font-Bold="True" ID="lblPtype1"></asp:Label>
                        and Payment Gateway
                        <asp:Label runat="server" Font-Bold="True" ID="lblPGateway1"></asp:Label>
            </div>
                <div runat="server" id="dvSummary1" visible="false" style="font-weight:bold;">
                        <p style="color:red; margin:0 0 0 0">Note : 1- Report generated based on Date of Dispatch.</p>
               </div>
                 <div runat="server" id="dvSummary2" visible="false" style="font-weight:bold;">
                        <p style="color:red; margin:0 0 0 0"> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 2- Transaction amount included 1.8% transaction charges in case of SBI.</p>
                       </div>
                <asp:DataList ID="dtlstLab" runat="server" Width="100%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal" OnItemDataBound="dtlstLab_ItemDataBound">
            <AlternatingItemStyle BackColor="#F7F7F7" />
            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
            <ItemStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" Font-Bold="True" />
            <ItemTemplate>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="left" style="font-size:medium">
                             <asp:Label runat="server" ID="lblLab" Text='<%# Eval("LabName") %>'></asp:Label>
                          <asp:HiddenField id="hdnlabId" runat="server" value='<%# Eval("LabID") %>'/>
                        </td>
                    </tr>
                    <tr>
                        <td>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView runat="server" CssClass="mGrid1" AllowPaging="false" PageSize="10" AutoGenerateColumns="False"
            ID="grd_Payment" OnPageIndexChanging="grd_Payment_PageIndexChanging" EmptyDataText="No Result(s) Found...!!!"
            OnRowDataBound="grd_Payment_RowDataBound" OnDataBound="grd_Payment_DataBound" ShowFooter="true">
            <EmptyDataRowStyle Font-Bold="True" />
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
                        <asp:Label runat="server" ID="lbl_APPID" Text='<%#Bind("APPID")%>'></asp:Label>
                        <asp:HiddenField id="hdnPGFlag" runat="server"  Value='<%#Bind("Flag")%>'/>
                         <asp:HiddenField id="hdnPGNo" runat="server"  Value='<%#Bind("DDN")%>'/>
                         <asp:HiddenField id="hdnAnalysisEnddt" runat="server"  Value='<%#Bind("AnalysisEndDate")%>'/>
                     </ItemTemplate>
                    <HeaderStyle Width="120px"></HeaderStyle>
                </asp:TemplateField>
          
                <asp:BoundField HeaderStyle-Width="200px" ItemStyle-Width="200px" DataField="CHA"
                    HeaderText="Applicant">
                    <HeaderStyle Width="200px"></HeaderStyle>
                    <ItemStyle Width="200px"></ItemStyle>
                </asp:BoundField>
                   <asp:BoundField DataField="SMPL" HeaderText="No. of Samples">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="BNK" HeaderText="Payment Type" />
                <asp:BoundField DataField="BRNCH" HeaderText="Bank Name / Payment Gateway" HeaderStyle-Width="75px" ItemStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                      <asp:BoundField DataField="DDN" HeaderText="DD No. / Transaction No.">
                           <HeaderStyle Width="120px"></HeaderStyle>
                     <ItemStyle HorizontalAlign="Center" Width="120px"/>
                    </asp:BoundField>
                   <asp:BoundField DataField="AMT1" HeaderText="DD Amount / Transaction Amount">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                      <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="DDT" HeaderText="DD Date / Transaction Date">
                    <HeaderStyle Width="80px"></HeaderStyle>
                          <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                      </asp:BoundField>
                       <asp:BoundField HeaderStyle-Width="80px" ItemStyle-Width="80px" DataField="SamDate" HeaderText="Sample Dispatch Date">
                    <HeaderStyle Width="80px"></HeaderStyle>
                          <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                      </asp:BoundField>
                <asp:BoundField DataField="LBN" HeaderText="Laboratory" Visible="false" />
                <asp:BoundField DataField="AMT" HeaderText="Amount(INR) Incl. of Service Tax">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
            </Columns>
                                <PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>
                                <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#C0C0C0" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>

            </ItemTemplate>
  <%--          <FooterTemplate>
               <asp:Label ID="lblEmpty" Text="No Record Found...!!!" runat="server" Visible='<%#bool.Parse((dtlstLab.Items.Count==0).ToString())%>'>
                </asp:Label>
               
           </FooterTemplate>--%>

            <SelectedItemStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
            <FooterStyle  Font-Bold="True" ForeColor="red" />
        </asp:DataList>
           
        
            <table id="tblgrandtotal" runat="server" cellpadding="0" cellspacing="0" border="1" width="100%" style="background-color: #C0C0C0; border-color: blue">
                <tr>
                    <td style="height: 17px">
                   
                </td>
                  <td style="height: 17px;" align="center">
                   <b>No. of Samples</b>
                </td>
                 <td style="height: 17px" align="center">
                     <b>Amount</b>  
                </td>
            </tr>
             <tr>
                <td>
                    <b>Grand Total:</b>  
                </td>
                  <td align="center">
                    <asp:Label ID="lblNoofSample" runat="server"></asp:Label>
                </td>
                 <td align="center">
                    <asp:Label ID="lblGrandAmt"  runat="server"></asp:Label>
                </td>
            </tr>
        </table>
</div>
      <%--  </asp:Panel>--%>
    </fieldset>
           <%-- *********Added by jitendra as on 09/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; font-size:medium;font-weight:500;">
           <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
        Please wait...
    </div>
</asp:Content>

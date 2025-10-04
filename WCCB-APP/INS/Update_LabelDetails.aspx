<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Update_LabelDetails.aspx.cs" MaintainScrollPositionOnPostback="true" MasterPageFile="~/SiteInner.master" Inherits="CHA_Update_Date" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD" TagPrefix="PRD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    
    <script src="../JS/Validations.js" type="text/javascript"></script>
     <script type="text/javascript" language="javascript">
         <%--  function CheckBOE() {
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
        }--%>
         function ValidateManfDate() {

             var IGMDate = document.getElementById("<%=hdnIGMDate.ClientID %>").value;
              var ManfDate = document.getElementById("<%=txtManfDate.ClientID %>").value;

              //var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
             // alert(IGMDate + '///' + ManfDate);
              if (IGMDate != "" && ManfDate != "") {

                  var date = IGMDate.substring(0, 2);
                  var month = IGMDate.substring(3, 5);
                  var year = IGMDate.substring(6, 10);


                  var date1 = ManfDate.substring(0, 2);
                  var month1 = ManfDate.substring(3, 5);
                  var year1 = ManfDate.substring(6, 10);

                  var IGMDate1 = new Date(year, month - 1, date);
                  var ManfDate1 = new Date(year1, month1 - 1, date1);
                 // alert(IGMDate1 + "---------" + ManfDate1);
                  //Get The Currenct Date JS---var today = new Date();
                  if (IGMDate1 < ManfDate1) {
                      alert("Manufacturing Date can not be greater than IGM/Arrival Date.");
                      return false;
                  }
                  else {
                      return true;
                  }
              }

          }
    </script>
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }

        .ajax__calendar_container {
            position: absolute;
            z-index: 100003 !important;
            background-color: white;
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
            position: absolute;
        }

        .style1 {
            height: 18px;
        }
    </style>
    <asp:ScriptManager runat="server" ID="scr">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">

        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Product(s) Details </legend>
                    <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="false" AllowPaging="false"
                        EmptyDataText="No application for update visual inspection at this time..." CssClass="mGrid1"
                        Width="100%" PageSize="12" PagerSettings-Mode="Numeric" OnRowDataBound="gvSampleUpdate_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblID" Text='<%#Bind("C_ID") %>'></asp:Label>
                                    <%-- <asp:HiddenField runat="server" ID="hdnHS" Value='<%#Bind("HSCode") %>' />
                                            <asp:HiddenField runat="server" ID="hdnItem" Value='<%#Bind("ItemCode") %>' />--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Port Name" DataField="Portname" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                <ItemStyle HorizontalAlign="Center" Width="11%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Applicant">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblName" Text='<%#Bind("CHACOMP") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Inspection Date">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblINS" Text='<%#Bind("INSDATE") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gvSampleUpdateDetails" runat="server" AutoGenerateColumns="false"
                                        AllowPaging="false" EmptyDataText="No Application(s) Found..." CssClass="mGrid2"
                                        Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sample ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblSmpId" Text='<%#Bind("SAMID") %>'></asp:Label>
                                                    <asp:HiddenField runat="server" ID="hdnAppID" Value='<%#Bind("C_ID") %>' />
                                                  <%-- <asp:HiddenField runat="server" ID="hdnItem" Value='<%#Bind("ItemCode") %>' />--%>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDesc" Text='<%#Bind("DESC") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                <ItemStyle HorizontalAlign="Center" Width="30%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblHSCode" Text='<%#Bind("HS") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="CONTAINER NOs.">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCntr" Text='<%#Bind("Cntnr") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="17%" />
                                                <ItemStyle HorizontalAlign="Center" Width="17%" />
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblBOE" Text='<%#Bind("BillofEntry") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Manf./Packing Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMfDate" Text='<%#Bind("manfdate") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Expiry Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblExpDate" Text='<%#Bind("bbdate") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="IGM/Arrival Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblArrivalDate" Text='<%#Bind("IGMDate") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="lnk_Update" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                        Font-Bold="true" ForeColor="#3B5998" Text="Update Manf./Expiry Date" OnClick="lnk_Update_Click"></asp:LinkButton><br />

                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="45%" />
                                <ItemStyle HorizontalAlign="Center" Width="45%" />
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Center" />
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr><td align="center"><asp:Button runat="server" ID="btnBack" Text="Back" Width="60px" CssClass="button" CausesValidation="false" OnClick="btnBack_Click"/></td></tr>
    </table>
    <table width="700%">
        <tr>
            <td>

                <%--<asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>--%>
                <asp:Panel ID="PanelModal" Height="400px" Width="790px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: block; overflow: auto; text-align: center;">
                    <div style="text-align: right; width: 790px;">
                        <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                        <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                            ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                    </div>
                    <table width="790px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                        <tr style="height: 25px;">
                            <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Update Manfacturing/Expiry Date<hr />
                            </td>
                        </tr>
                        <tr id="trIGMDtls" runat="server">
                            <td>
                                <table border="0" cellpadding="1" cellspacing="1">
                                    <tr>
                                        <td colspan="4">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="width: 166px; height: 25px; text-align: left; color: White;">&nbsp;Consignment Id</td>
                                        <td align="left" style="text-align: left; color: White;">&nbsp;<asp:Label ID="lblConsId" runat="server"></asp:Label></td>

                                        <td class="bold" style="width: 10%; height: 25px; text-align: left; color: White;">&nbsp;Sample Id</td>
                                        <td align="left" style="text-align: left; color: White;">&nbsp;<asp:Label ID="lblSampleId" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="width: 166px; height: 25px; text-align: left; color: White;">IGM/Arrival Date</td>
                                        <td align="left" style="text-align: left; color: White;">&nbsp;<asp:Label ID="lblIGMDate" runat="server"></asp:Label><asp:HiddenField ID="hdnIGMDate" runat="server" /></td>
                                        <td class="bold" style="width: 10%; height: 25px; text-align: left; color: White;">&nbsp;</td>
                                        <td align="left" style="text-align: left; color: White;">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="width: 166px; height: 25px; text-align: left; color: White;">&nbsp;Manufacturing Date</td>
                                        <td align="left">
                                            <asp:TextBox ID="txtManfDate" runat="server" CssClass="textEntry1" Font-Bold="true" Font-Size="8pt" MaxLength="10" onkeydown="return false;" onkeypress="return false;" onpaste="return false;"></asp:TextBox>
                                        </td>
                                        <td class="bold" style="width: 10%; height: 25px; text-align: left; color: White;">Expiry Date&nbsp;</td>
                                        <td align="left">
                                            <asp:TextBox ID="txtExpDate" runat="server" CssClass="textEntry1" Font-Bold="true" Font-Size="8pt" MaxLength="10" onkeydown="return false;" onkeypress="return false;" onpaste="return false;" OnClientDateSelectionChanged="checkDateless"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 166px"></td>
                                        <td>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtManfDate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtManfDate" CssClass="ajax__calendar_container"  OnClientDateSelectionChanged="checkDategreater"  >
                                            </cc1:CalendarExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="BOEGA"
                                                Display="Dynamic" ControlToValidate="txtManfDate" ErrorMessage="Enter Manf. Date."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td style="width: 10%"></td>
                                        <td>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtExpDate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtExpDate" CssClass="ajax__calendar_container"  OnClientDateSelectionChanged="checkDateless">
                                            </cc1:CalendarExtender>
                                            <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="BOEGA"
                                                Display="Dynamic" ControlToValidate="txtExpDate" ErrorMessage="Enter Bill of Entry Date."
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="width: 10%; height: 25px; text-align: left; color: White;">&nbsp;Upload Sample's Photo&nbsp;</td>
                                        <td colspan="3" align="left" style="color: White;">
                                            <asp:FileUpload ID="inpFileIGM1" runat="server" Width="400px" title="File size should not Exceed than 3 MB" ForeColor="White" />&nbsp;
                
                                <asp:Button ID="btnAttachIGM1" OnClick="btnAttachIGM1_Click" ValidationGroup="BOEGA1"
                                    Width="60px" Text="Attach" runat="server" CssClass="button" ToolTip="File size should not Exceed than 3 MB" />
                                            &nbsp;
                                <asp:HyperLink ID="hypDoc" Target="_blank" runat="server" Text="View Document"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="White" Font-Bold="True"></asp:HyperLink>
                                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="White" Font-Bold="True"
                                    OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                            &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkAddDoc" runat="server" Text="Add More Document" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="White" Font-Bold="True" OnClick="lnk_AddMore_Click"></asp:LinkButton>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td style="width: 166px"></td>
                                        <td colspan="3">

                                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileIGM1"
                                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="BOEGA" CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                            <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" Visible="false" CssClass="Error"></asp:Label>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td class="bold" style="width: 10%; height: 25px; text-align: left; color: White;">&nbsp;Remarks&nbsp;</td>
                                        <td style="width: 40%; text-align: left;" colspan="3">
                                            <asp:TextBox ID="txtremarks" Width="45%" Height="40px" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="reqFieldRemarks" runat="server" ValidationGroup="BOEGA"
                                                ControlToValidate="txtremarks" ErrorMessage="Please Enter Remark."
                                                Width="40%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr><td colspan="4">&nbsp;</td></tr>

                                    <tr>
                                        <td colspan="4">
                                            <center>
                                                <asp:Button runat="server" ValidationGroup="BOEGA" ID="btn_Update" Text="Update" Width="90px" CssClass="button" OnClick="btn_Update_Click" />
                                                &nbsp; &nbsp;
                                                <asp:Button runat="server" ID="btn_Cancel" Text="Cancel" Width="60px" CssClass="button" CausesValidation="false" OnClick="btn_Cancel_Click" />
                                            </center>
                                        </td>
                                    </tr>

                                    <tr>

                                        <td colspan="4">
                                            <div id="dverro" runat="server" style="width: 100%; text-align: center;" visible="false">
                                                <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>
                                            </div><br/>
                                            <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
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
    <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
                </div>
                </td>
        </tr>
    </table>
</asp:Content>

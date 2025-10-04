<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="UpdateBOE_PADR.aspx.cs" Inherits="CHA_Module_Clarification" MaintainScrollPositionOnPostback="true" EnableViewState="true" %>

<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="CHADetails" TagPrefix="uc" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

    <%-- <script src="../JS/Validations.js" type="text/javascript"></script>--%>


    <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>


    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
            text-align: center;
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
        }

        .style1 {
            height: 18px;
        }

        .auto-style2 {
            height: 38px;
        }
    </style>

    <script type="text/javascript">
        function GetAlert() {

            var val = confirm('Are you sure you want to detach the file');
            if (val == true) {
                return;
            }

            else {

                return false;
            }
        }
        //By jitendra as on 27-Feb-2014  for check dboe
        function CheckBOE(flag) {
            var txtCID = document.getElementById("<%=hdnCID.ClientID %>").value;
            if (flag == 'G') {
                var txtval = document.getElementById("<%=txtBOEGA.ClientID %>").value;
            }


            $.ajax({
                type: "POST",
                url: "Clarification.aspx/CheckBOE",
                //data: "{strBOE :'" + txtval + "'}",
                data: JSON.stringify({ strBOE: txtval, ConsID: txtCID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == true) {
                        alert("Bill Of Entry NO Exist Please Try Another One.");
                        if (flag == 'G') {
                            document.getElementById("<%=txtBOEGA.ClientID %>").value = "";
                            document.getElementById("<%=txtBOEGA.ClientID %>").focus();
                        }
                    }
                }
            });
        }

        window.onload = function () {
            if (document.getElementById("<%=hdnKBOE.ClientID %>").value == "Y") {
                //alert('You have to update IGM details of the consignment after scrutiny to get NOC.');
                //alert("enter function chkValidators");
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);
                document.getElementById('astr').style.display = 'none';
            
                // document.getElementById('holdspan').style.display = 'block';
            }


        }

    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var name = '<%=Session["AppType"]%>'
            var KBoE = $('[Id$=hdnIsKachaBoE]').val();
            if (name == "B") {
                $('[Id$=trBOEDetail]').hide();
                var groupName = $('[Id$=txtBOEGA]').val();
                $('[Id$=reqField2]').attr('ControlToValidate', 'txtGA1');
                $('[Id$=reqField5]').attr('ControlToValidate', 'txtGA1');
            } 
            if (KBoE == "Y")
            {
                $('[Id$=astr]').hide();
                $('[Id$=reqField8]').attr('ControlToValidate', 'txtGA1');
                $('[Id$=reqField8]').attr('ValidationGroup', 'txtGA1');
                ValidatorEnable($("#<%=reqField8.ClientID%>")[0], false);
                $('[Id$=lblKacha]').html("Kacha BoE Application");
                $('[Id$=lblKacha]').css("font-weight", "Bold");
                $('[Id$=lblKacha]').css("color", "red");
            }

            //$('[Id$=lnkUpdateProduct]').click(function () {

            //    var isValid = false;
            //    isValid = Page_ClientValidate('GA');

            //    return isValid;

            //});
        });
    </script>
    <asp:ScriptManager ID="scrpt" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" align="center" border="0" width="940px">
        <tr>
            <td align="left">
                <table align="left" border="0" cellpadding="0" cellspacing="0" style="width: 940px">
                    <tr>
                        <td style="width: 940px" colspan="4">
                            <fieldset runat="server" id="Fieldset1" class="login" style="width: 940px;">
                                <legend>Custom House Agent's Details</legend>
                                <uc:CHADetails ID="CHA" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Label ID="lblKacha" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="FD1" class="login" style="width: 940px;">
                                <legend>Update BOE Detail for PADS Application</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td colspan="4" align="center" style="font-weight: bold; text-align: center; border-style: solid solid none solid; border-width: 1px; border-color: #C0C0C0">Consignment ID -
                                            <asp:Label runat="server" ID="lbl_ConID" Text="" Font-Bold="true" Font-Size="10pt"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trBOEDetail" runat="server">
                                        <td align="left" height="20" style="border-style: solid solid none solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Bill of Entry No.&nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_BOENo" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Enter BOE" />--%>
                                        </td>
                                        <td align="left" style="border-style: solid solid none none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEGA" runat="server" MaxLength="7" Width="60%"
                                                Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox><br />
                                            <asp:RequiredFieldValidator ID="reqField2" runat="server"  ValidationGroup="Common"
                                                ControlToValidate="txtBOEGA" ErrorMessage="Enter Bill of Entry No." Width="60%"
                                                CssClass="Error" EnableClientScript="true"></asp:RequiredFieldValidator><br />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Common"
                                                runat="server" ControlToValidate="txtBOEGA" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                                Display="Dynamic" ValidationExpression="\d{7}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                                            
                                            <asp:Label ID="lblErrBOEGA" runat="server" CssClass="Error" Text="Enter Bill of Entry." Visible="False" Width="98%"></asp:Label>
                                           
                                            <asp:Label ID="lblBOEErrMsg" runat="server" CssClass="Error" Visible="False" Width="98%"></asp:Label>
                                        </td>
                                        <td align="left" style="font-weight: bold; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                                            <%--<asp:Image runat="server" ID="Img_BOEDate" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select BOE Date" />--%>
                                        </td>
                                        <td align="left" style="border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle;">
                                            <asp:TextBox CssClass="textEntry1" ID="txtBOEDateGA" runat="server" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" Width="60%" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            
                                            <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtBOEDateGA"
                                                TargetControlID="txtBOEDateGA">
                                            </cc1:CalendarExtender>
                                              <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtBOEDateGA"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                            </cc1:TextBoxWatermarkExtender>
                                           
                                            <asp:Label ID="lblBOEDtGAErr" runat="server" ForeColor="Red" Text="Enter Bill of Entry Date."
                                                Visible="False" Width="95%" CssClass="Error"></asp:Label>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                                                ControlToValidate="txtBOEDateGA" ErrorMessage="Enter Bill of Entry Date." Width="93%"
                                                CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="trIGMDetail" runat="server">
                                        <td align="left" style="border-color: #C0C0C0; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-style: solid solid none solid; border-width: 1px;">Gateway IGM Number &nbsp;<span id="astr" runat="server"><font size="1" color="red">*</font></span>
                                            <%--<asp:Image runat="server" ID="Img_GatewayN" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Enter Gateway IGM Number" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: solid solid none none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox CssClass="textEntry" ID="txtIGMNo" runat="server" MaxLength="7" Width="60%"
                                                Font-Bold="true" Font-Size="8pt" Height="20px" ></asp:TextBox><br />
                                            <asp:RequiredFieldValidator ID="reqField8" runat="server" ControlToValidate="txtIGMNo"
                                                ErrorMessage="Enter Gateway IGM No." ValidationGroup="Common" Width="99%" CssClass="Error">

                                            </asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" style="border-style: solid solid none none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">IGM/Arrival Date&nbsp;</td>
                                        <td style="border-width: 1px; border-style: solid solid none none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            align="left" valign="middle">
                                        
                                                <asp:TextBox CssClass="textEntry1" ID="txtIGMDate" runat="server" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" Width="60%" MaxLength="10"
                                                Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtIGMDate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtIGMDate"
                                                OnClientDateSelectionChanged="checkDategreater">
                                            </cc1:CalendarExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-color: #C0C0C0; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-style: solid; border-width: 1px;">BL/AWB No. &nbsp;<span id="Span1"><font size="1" color="red">*</font></span>

                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px;padding-bottom:5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                            <asp:TextBox ID="txtAWB" runat="server" CssClass="textEntry" Width="60%"></asp:TextBox><br />
                                            
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Common"
                                                Display="Dynamic" ControlToValidate="txtAWB" ErrorMessage="Select BL/AWB No."
                                                Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"></td>
                                        <td style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            align="left" valign="middle"></td>
                                    </tr>

                                    <tr id="tr1" runat="server">
                                        <td align="left" height="20" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <asp:HiddenField ID="hdnKBOE" runat="server" />
                                            <asp:HiddenField ID="hdnPADRClrReq" runat="server" />
                                             <asp:HiddenField ID="hdnIsKachaBoE" runat="server" />
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle"></td>
                                        <td align="left" height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold;"></td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle"></td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login" style="width: 940px;">
                                <legend>Document List</legend>
                                <table id="TabClarifyBulkMsg" runat="server" visible="false">
                                    <tr>
                                        <td>
                                            <span style="color: Teal; font-size: x-small; font-weight: bold;">
               
                
             
                                            </span>
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                    OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="DocID" ItemStyle-Width="5%" HeaderStyle-Width="5%"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Documents">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocName" runat="server" Text='<%#Bind("DocName") %>'></asp:Label>
                                                <asp:Label runat="server" ID="lbl_Type" Font-Bold="true" Font-Names="tahoma" Font-Size="4.5pt" Visible="false"></asp:Label>
                                                <asp:Label ID="lblCompMsg" runat="server" Width="2px" Visible="false" Style="font-weight: bold; color: Red;"
                                                    Text="*"></asp:Label>
                                                <br />
                                                <asp:LinkButton ID="lnkComDoc" Font-Size="X-Small" Font-Names="tahoma" Visible="false"
                                                    ForeColor="#3B5998" Font-Bold="True" runat="server" OnClick="lnkComDoc_Click">Select Documnet from Briefcase</asp:LinkButton>
                                                <asp:HyperLink ID="HypDocFormate" runat="server" Font-Size="10px" Font-Names="tahoma"
                                                    Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">(click here to download format)</asp:HyperLink>
                                                <asp:HiddenField ID="hdnDocUrl" runat="server" Value='<%#Bind("DocPath")%>'></asp:HiddenField>
                                            </ItemTemplate>
                                            <ItemStyle Width="27%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="View">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Font-Bold="True" Target="_blank">View Document</asp:HyperLink>
                                                <asp:LinkButton ID="lnk_removeFile" runat="server" Text="Remove File" Visible="false"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                    OnClick="lnk_removeFile_Click" OnClientClick="javascript:return GetAlert()"></asp:LinkButton>
                                                <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>
                                                <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocID")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnDocName" runat="server" Value='<%#Bind("DocName")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnUpFlag" runat="server" Value='<%#Bind("UPLOADFlag")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnCommonDoc" runat="server" Value='<%#Bind("CommonDocument")%>'></asp:HiddenField>
                                                <%-- <asp:HiddenField ID="hdnTempDoc" runat="server" Value='<%#Bind("tempDoc")%>'></asp:HiddenField>--%>
                                                <asp:HiddenField ID="hdnTotComDoc" runat="server" Value='<%#Bind("TotComDoc")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnComDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnFileUploadDt" runat="server" Value='<%#Bind("UploadedDt") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnClrUpload" runat="server" Value='<%#Bind("ClrUploaded") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment(s)">
                                            <ItemTemplate>
                                                <input id="inpFile" runat="server" type="file" size="43" onkeypress="return false;"
                                                    onpaste="return false;" title="File size should not Exceed than 3 MB" />&nbsp;
                                                <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="65px"
                                                    OnClick="btnAttach1_Click" ToolTip="File size should not Exceed than 3 MB" /><br />
                                                <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                    ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                    ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                <asp:Label ID="lblErrBOEAttGA" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="53%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr runat="server" id="trAddBAPrdHead">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset8" class="login" style="width: 940px">
                                <legend>Importer Vs Bill of Entries</legend>
                                <table width="940px">
                                    <tr id="trAddBAPrdValue" runat="server">
                                        <td align="right" height="20" colspan="4">
                                            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" Width="100%" 
                                                CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="gvProducts_RowDataBound">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <RowStyle HorizontalAlign="Center" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%"  />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Importer" DataField="Importer">
                                                        <HeaderStyle HorizontalAlign="Center" Width ="15%" />
                                                        <ItemStyle  HorizontalAlign="Center" Width ="15%" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText ="BOE">
                                                    <ItemTemplate>
                                                     <asp:Label ID="lblBoE" runat="server" Text='<%#Bind("BillofEntry")%>'></asp:Label><br />
                                                     <asp:HyperLink ID="hypBOE" Target="_blank" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" Text="View Bill of Entry"></asp:HyperLink>&nbsp;&nbsp;&nbsp;  

                                                     </ItemTemplate>
                                                     <HeaderStyle HorizontalAlign="Center" Width ="15%" />
                                                      <ItemStyle  HorizontalAlign="Center" Width ="15%" />
                                                    </asp:TemplateField>
                                                    
                                                   <%-- <asp:BoundField HeaderText="BOE" DataField="BillofEntry">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="BOE Date" DataField="BillofEntryDate1">
                                                        <HeaderStyle HorizontalAlign="Center" Width ="10%"/>
                                                        <ItemStyle HorizontalAlign="Center"  Width ="10%"/>
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Quantity" DataField="Qty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                         <HeaderStyle HorizontalAlign="Center" Width ="5%"/>
                                                        <ItemStyle HorizontalAlign="Center"  Width ="5%"/>
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Unit" DataField="Unit">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                         <HeaderStyle HorizontalAlign="Center" Width ="5%"/>
                                                        <ItemStyle HorizontalAlign="Center"  Width ="5%"/>
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Invoice Value(In INR)" DataField="InvoiceValue">
                                                        <HeaderStyle HorizontalAlign="Center" Width ="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width ="10%"/>
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Container IDs / Barrels / Boxes" DataField="NoofContainer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="CFS Location">
                                                        <HeaderStyle HorizontalAlign="Center" Width ="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width ="10%" />
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnIECODE" Value='<%#Bind("IECODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnImpName" Value='<%#Bind("ImporterName")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnBOEDATE" Value='<%#Bind("BillofEntryDate1")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("DocFile")%>' runat="server" />
                                                            <asp:HiddenField ID="HiddenField2" runat="server" />
                                                             <asp:HiddenField ID="hdnBItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnSr_Num" Value='<%#Bind("Sr_Num")%>' runat="server" />
                                                            <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                   
                                                    <asp:TemplateField HeaderText ="Action">                                                       
                                                        <ItemTemplate>                                                       
                                                        <asp:LinkButton ID="lnkEditImporterBulk" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                           ForeColor="#3B5998"  Font-Bold="True" OnClick="lnkEditImporterBulk_Click" Text ="Update BoE"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center"  Width ="10%" />
                                                        <ItemStyle HorizontalAlign ="Center" Width ="10%"/>
                                                    </asp:TemplateField>
                                                    
                                                    
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="tblAddBADetails" runat="server" visible ="false">
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset51" class="login" style="width:940px;">
                    <legend>Edit Importer Vs Bill of Entries</legend>
                    <%--<asp:UpdatePanel ID="UpdatePanel2" runat="server" RenderMode="Inline">
                        <ContentTemplate>--%>
                    <table border="0" style="border-width: 1px; border-color: Gray;width: 940px"
                        cellpadding="0" cellspacing="0">
                        <tr>
                            <td colspan="4" align="left">
                                <table border="0" width="100%">
                                    <tr>
                                        <td height="25" align="left">
                                            <b>In case of multiple containers use comma(,) separator.</b>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td id="tdtxtBOEVal" runat="server" style="border-color: #C0C0C0; border-style: solid solid solid none;
                                border-width: 1px; width: 25%; text-align: left; vertical-align: middle; padding-left: 5px;">
                                <b>IECODE</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="tdTxtBOEHead" runat="server" style="border-color: #C0C0C0; border-style: solid solid solid none;
                                border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold;">
                                <asp:TextBox CssClass="textEntry1" ID="txtIECODE" runat="server" Width="99%" MaxLength="10"
                                    Enabled ="false" AutoPostBack="True" OnTextChanged="txtIECODE_TextChanged" Font-Bold="true" Font-Size="8pt"
                                    onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtIECODE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456789">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblIECODEErr" runat="server" Text="*" ForeColor="Red" Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtIECODE" ErrorMessage="Enter IECODE."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" EnableCaching="true"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListCssClass="autocomplete_completionListElement" CompletionInterval="10"
                                    MinimumPrefixLength="1" ServiceMethod="GetCompletionListIECODE" ServicePath="http://localhost:60626/FICS-WCF/AutoComplete.asmx"
                                    BehaviorID="AutoCompleteEx2" TargetControlID="txtIECODE">
                                    <Animations>
                    <OnShow>
                        <Sequence>
                            <%-- Make the completion list transparent and then show it --%>
                            <OpacityAction Opacity="0" />
                            <HideAction Visible="true" />
                            
                            <%--Cache the original size of the completion list the first time
                                the animation is played and then set it to zero --%>
                            
                            
                            
                            <ScriptAction Script="
                                // Cache the size and setup the initial size
                                var behavior = $find('AutoCompleteEx2');
                                if (!behavior._height) {
                                    var target = behavior.get_completionList();
                                    behavior._height = target.offsetHeight - 2;
                                    target.style.height = '0px';
                                }" />
                            
                            <%-- Expand from 0px to the appropriate size while fading in --%>
                            
                            
                            
                            <Parallel Duration=".4">
                                <FadeIn />
                                <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx2')._height" />
                            </Parallel>
                        </Sequence>
                    </OnShow>
                    <OnHide>
                        <%-- Collapse down to 0px and fade out --%>
                        
                        
                        <Parallel Duration=".4">
                            <FadeOut />
                            <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx2')._height" EndValue="0" />
                        </Parallel>
                    </OnHide>
                                    </Animations>
                                </cc1:AutoCompleteExtender>
                            </td>
                            <td id="tdtxtImpHead" runat="server" style="border-style: solid solid solid none;
                                border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold;
                                padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0;
                                border-left-color: #C0C0C0;">
                                <b>Importer Name</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="tdtxtImpVal" runat="server" style="border-style: solid none solid none; border-width: 1px;
                                width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:HiddenField ID="hdnImporter" runat="server"></asp:HiddenField>
                                <%--<asp:TextBox CssClass="textEntry1" ID="txtNameThree" runat="server" MaxLength="50"
                                    Font-Bold="true" Font-Size="8pt" Width="99%" ReadOnly="True"> </asp:TextBox>--%>
                                <asp:TextBox CssClass="textEntry1" ID="txtNameThree" runat="server" MaxLength="100"
                                    Font-Bold="true" Enabled ="false" Font-Size="8pt" Width="99%"></asp:TextBox>
                                <%--<cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtNameThree"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Importer Name">
                                </cc1:TextBoxWatermarkExtender>--%>
                                <asp:Label ID="lblNameErr" runat="server" ForeColor="Red" Text="Please Enter Importer Name" Visible="false"></asp:Label><br />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtNameThree" ErrorMessage="Enter Importer Name."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td id="tdtxtIECHead" runat="server" style="border-color: #C0C0C0; border-style: none solid solid none;
                                border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold;
                                padding-left: 5px;">
                                <b>Bill of Entry No.</b> &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="tdtxtIECVal" runat="server" style="border-style: none solid solid none; border-width: 1px;
                                width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOE"  runat="server" MaxLength="7" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtBOE"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 0123456">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblBOEErr" runat="server" ForeColor="Red"  Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtBOE" ErrorMessage="Enter Bill of Entry."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegExp5" ValidationGroup="BA" runat="server"
                                    ControlToValidate="txtBOE" ErrorMessage="Bill of Entry should be 7 numeric digits."
                                    Display="Dynamic" ValidationExpression="\d{7}" Width="98%" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                            <td style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                Bill of Entry Date&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="font-family: tahoma; font-weight: bold; text-align: left; border-style: none none solid none;
                                border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtBOEDate" onkeypress="return false;" onpaste="return false;"
                                    onkeydown="return false;" runat="server" MaxLength="10" Width="99%"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtBOEDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="Cal_BOED" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBOEDate"
                                    OnClientDateSelectionChanged="checkDategreater">
                                </cc1:CalendarExtender>
                                <asp:Label ID="lblBOEDateErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtBOEDate" ErrorMessage="Enter Bill of Entry Date."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trQty" runat="server">
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>Quantity</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtQty" runat="server" MaxLength="10" Width="99%"
                                    Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtQty"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 9999">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="lblQtyErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtQty" ErrorMessage="Enter Quantity." Width="98%"
                                    CssClass="Error"></asp:RequiredFieldValidator>                                    
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat ="server" ControlToValidate ="txtQty" CssClass ="Error" Display="Dynamic" ErrorMessage="Please Enter Valid Quantity" ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" ValidationGroup ="Common"></asp:RegularExpressionValidator>
                            </td>
                            <td style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px;
                                width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                                <b>Unit</b>&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList ID="drpUnit" runat="server" Width="100%" Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:Label ID="lblUnitErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="drpUnit" InitialValue="0" ErrorMessage="Select Unit."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; padding-left: 5px;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <b>CFS Location</b> &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:DropDownList ID="drpCFSLocation" runat="server" Width="100%" Font-Bold="true"
                                    Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:Label ID="lblCFSLocationErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="drpCFSLocation" InitialValue="0" ErrorMessage="Select CFS Location."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                
                            </td >
                            <td id="tdInvoice" runat="server" style="border-style: none none solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry1" ID="txtInvoice" runat="server" MaxLength="20"
                                    Font-Bold="true" Font-Size="8pt" Width="99%" onkeypress="return isNumberDecimalKey(event);"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtInvoice"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : 999999">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" ValidationGroup="BA"
                                    Display="Dynamic" ControlToValidate="txtInvoice" ErrorMessage="Enter Invoice Value."
                                    Width="100%" CssClass="Error"></asp:RequiredFieldValidator><br />
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator71" ValidationGroup="BA"
                                            runat="server" ControlToValidate="txtInvoice" ErrorMessage="Enter Valid Invoice Value (Numeric Only)."
                                            Display="Dynamic" ValidationExpression="^(\d{0,20}\.\d{0,5}|\d{0,20})$" Width="98%"
                                            CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr id="trFltNo" runat="server">
                            <td style="border-color: #C0C0C0; border-style: none solid solid none; border-width: 1px;
                                width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                               Flight No./Container ID&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left;
                                vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:TextBox ID="txtNoofCont" runat="server" CssClass="textEntry1" Font-Bold="true"
                                    Font-Size="8pt" MaxLength="40" Width="99%" TextMode="MultiLine"></asp:TextBox>
                             <%--   <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtNoofCont"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example : abcd1234567">
                                </cc1:TextBoxWatermarkExtender>--%>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtNoofCont"
                                    ValidationGroup="BA" Display="Dynamic" ErrorMessage="Enter Container Nos." Width="98%"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td colspan="2" style="font-family: tahoma; font-weight: bold; text-align: left;
                                border-style: none none solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label ID="lbl_error" runat="server" Visible="false" CssClass="Error"></asp:Label>
                            </td>
                        </tr>
                        
                        <tr id ="TR_BOEAttch" runat ="server" >
                            <td id="Td3" runat="server" colspan="1" style="border-style: none none solid none;
                                border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;
                                padding-left: 5px; font-weight: bold;">
                                Attach Bill of Entry&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td id="Td4" runat="server" colspan="3" style="border-style: none none solid solid;
                                border-width: 1px; width: 80%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0;
                                border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:FileUpload ID="inpFileBOE" runat="server" Width="400px" title="File size should not Exceed than 3 MB" />
                                <asp:Button ID="btnAttachBOE" OnClick="btnAttachBOE_Click" ValidationGroup="ImpDetails"
                                    Text="Attach" runat="server" CssClass="button" Width="60px" />
                                <asp:Label ID="lblInpFileBOE" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                <asp:HyperLink ID="hyrlinkAttachBOE" Target="_blank" runat="server" Text="View Bill Of Entry"
                                    Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkbtnAttachBOE" runat="server" Text="Remove File" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_lnkbtnAttachBOE_Click"></asp:LinkButton>
                                <br />
                                <asp:RegularExpressionValidator ID="revd0" runat="server" ControlToValidate="inpFileBOE"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="BA" Width="90%"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFileBOE"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Select Bill of Entry for upload."
                                    ValidationGroup="BA" Width="90%"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        
                        <tr>
                            <td align="center" colspan="4">
                                <div id="Div7" runat="server" align="center" style="border: 1px solid #FF3399; height: 15px;
                                    background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                    font-weight: bold; color: #CC0066;" visible="false">
                                    <asp:Label ID="lblMessage" runat="server" Width="500px"></asp:Label>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none none none none; border-width: 1px; width: 100%;
                                text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0;
                                border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                <asp:Button ID="lnkAdd" runat="server" CssClass="button" Font-Bold="True" OnClick="lnkAdd_Click"
                                    Text="Update BoE" ValidationGroup="BA" Width="100px" />
                                &nbsp;&nbsp;
                                <asp:Button ID="lnkCancel" runat="server" CausesValidation="false" CssClass="button"
                                    Font-Bold="True" OnClick="lnkCancel_Click" Text="Cancel" Width="100px" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                        </td>
                    </tr>
                    <tr id="trAddedBillValueGA" runat="server">
                        <td align="left" colspan="4" height="20"></td>
                    </tr>
                    <tr>
                        <td id="trAddGAprdHead" runat="server" align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset3" class="login" style="width: 940px;">
                                <legend>Product Details</legend>
                                <table style="width: 940px;">
                                    <tr id="trAddGAprdValue" runat="server">
                                        <td>
                                            <asp:GridView ID="GVProductGA" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GVProductGA_RowDataBound">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <RowStyle HorizontalAlign="Center" />
                                                <AlternatingRowStyle />
                                                <Columns>
                                                    <asp:BoundField HeaderText="Product description As in FICS Database" DataField="Prd">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Product description As On Packing List" DataField="ItemDesc">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Exporter" DataField="ExpDtl" HeaderStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Manufacturer" DataField="MnfDtl">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Quantity" DataField="Qty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Unit" DataField="Unit">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderStyle-Width="100px" HeaderText="Invoice Value (In INR)" HeaderStyle-Wrap="true"
                                                        DataField="InvoiceValue">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Container IDs / Details" DataField="NoofContainer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="CFS Location">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="drpCFSGA" runat="server" Width="100px"></asp:DropDownList>
                                                            <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                                            <asp:HiddenField ID="hdnCFS" Value='<%#Bind("CFSLocation")%>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cerificate of Analysis" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnDocFile" Value='<%#Bind("prddocfile")%>' runat="server" />
                                                            <asp:HyperLink ID="lnkPrdDocView" runat="server" Font-Size="X-Small" Font-Names="tahoma" Target="_blank" ForeColor="#3B5998" Font-Bold="True">View</asp:HyperLink>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderTemplate>
                                                            Action
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <%--<asp:HiddenField ID="HiddenAppID" Value='<%#Bind("HSCODE")%>' runat="server" />--%>
                                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCODE")%>' runat="server" />

                                                            <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                                            <asp:LinkButton ID="lnkPrdEdit" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" Text="EDIT"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>

                    <tr>
                        <td align="center" colspan="4">
                            <%-- <asp:Button ID="Btn_SaveDraft" runat="server" Text="Save as Draft" ValidationGroup="Common"
                    CssClass="button" Width="100px" OnClick="Btn_SaveDraft_Click" />&nbsp
                <asp:Button ID="Button1" runat="server" OnClick="btnSubmitApplication_Click"
                    Text="Next" ValidationGroup="Common" CssClass="button" Width="100px" />
                &nbsp;
               <asp:Button ID="Btn_Cncl" runat="server" Text="Cancel" CssClass="button" Width="100px" />--%>
                            <asp:Panel ID="Panel1" Height="250px" runat="server" Style="cursor: move; background-color: #DDDDDD; border: solid 1px Gray; color: Black; display: none; overflow: auto;">
                                <table width="600" border="0" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td>
                                            <center>
                                                <b style="color: red; font-size: small">Note</b>
                                            </center>
                                            &nbsp; 1. It is hereby clarified that H.S.Code is only a code given for identification
                                            of the product/chemical<br />
                                            &nbsp; &nbsp; &nbsp; and it is not necessary that it is approved product/chemical
                                            as per FSS Act 2006.
                                            <br />
                                            &nbsp; 2. Please see the relevant provisions of FSS Act for confirming if product
                                            is already approved or is a<br />
                                            &nbsp; &nbsp; &nbsp; new product. In case it is a new product it will require product
                                            approval sanction under FSS
                                            <br />
                                            &nbsp; &nbsp; &nbsp; Regulations.
                                            <br />
                                            &nbsp; 3. A separate application for new product approval <b>must</b> be duly submitted
                                            to the Director (PA)
                                            <br />
                                            &nbsp; &nbsp; &nbsp;FSSAI, New Delhi.
                                            <br />
                                            <br />
                                            <center>
                                                <b>To facilitate a temporary approval of the product (Terms & Conditions Apply), Do
                                                    you wish to proceed ?</b></center>
                                        </td>
                                    </tr>
                                    <tr style="height: 30px;">
                                        <td align="center">
                                            <asp:Button ID="BtnGo" CssClass="button" runat="server" Text="Yes" OnClick="BtnGo_Click" />
                                            &nbsp;<asp:Button ID="BtnClose" CssClass="button" runat="server" Text="No" OnClick="BtnClose_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <cc1:ModalPopupExtender ID="MP_HSCode_Confirmation" runat="server" TargetControlID="Panel1"
                                PopupControlID="Panel1" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="margin: 0px; padding: 0px;">
                            <fieldset runat="server" id="Fieldset2" class="login" style="width: 940px;">
                                <legend>CHA/Importer Representative for Sampling</legend>
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server" RenderMode="Inline">
                                    <ContentTemplate>
                                        <asp:GridView ID="GVCHARepresentative" runat="server" Width="100%" AutoGenerateColumns="False"
                                            ShowFooter="True" CssClass="mGrid1" OnRowCommand="GVCHARepresentative_RowCommand"
                                            OnRowDataBound="GVCHARepresentative_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Name" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" Text='<%#Eval("NM") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepName" MaxLength="50" AutoPostBack="false"
                                                            Width="150px" Height="20px" ToolTip="Please enter here the name of CHA representative for sampling"
                                                            runat="server" Font-Bold="true"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtRepName"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Name of CHA’s Representative">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal52" runat="server"
                                                            ControlToValidate="txtRepName" ErrorMessage="Name" Display="Dynamic" Width="140px"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal35" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtRepName" ErrorMessage="Name Field should only have alphabets"
                                                            Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="140px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Designation" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRepDesignamtion" Text='<%#Eval("DE") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepDesignation" Width="150px" Height="20px"
                                                            runat="server" ToolTip="Please enter here the designation of CHA representative"
                                                            MaxLength="40" Font-Bold="true"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtRepDesignation"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal353" runat="server"
                                                            ControlToValidate="txtRepDesignation" ErrorMessage="Designation" Display="Dynamic"
                                                            Width="120px" CssClass="Error"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegExpVal366" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtRepDesignation" ErrorMessage="Designation Field should only have alphabets"
                                                            Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" Width="120px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Address" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAddress" Text='<%#Eval("AD") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepAddress" MaxLength="100" runat="server"
                                                            Font-Bold="true" TextMode="MultiLine" Height="30" Width="200" ToolTip="Please enter here the address of CHA representative"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtRepAddress"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Address of CHA's Representative">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal72" runat="server"
                                                            ControlToValidate="txtRepAddress" ErrorMessage="Address" Display="Dynamic" Width="98%"
                                                            CssClass="Error"></asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Mobile No." ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRepMobile" Text='<%#Eval("MB") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox CssClass="textEntry1" ID="txtRepMobile" runat="server" Width="150px"
                                                            Height="20px" Font-Bold="true" MaxLength="10" ToolTip="Please enter here the mobile number of CHA representative"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtRepMobile"
                                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex.9999999999">
                                                        </cc1:TextBoxWatermarkExtender>
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal31" runat="server"
                                                            ErrorMessage="Enter your mobile number" Display="Dynamic" ControlToValidate="txtRepMobile"
                                                            InitialValue="0" Width="100px" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                        <asp:RegularExpressionValidator ID="RegExpVal151" ValidationGroup="RCMCBank" runat="server"
                                                            ControlToValidate="txtRepMobile" ErrorMessage="Mobile No. should be 10 numeric digits."
                                                            Display="Dynamic" ValidationExpression="\d{10}" Width="100px" CssClass="Error"></asp:RegularExpressionValidator>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Photo ID Proof" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hypView" NavigateUrl='<%#Eval("ID")%>' runat="server" Font-Size="X-Small"
                                                            Font-Names="tahoma" Target="_blank" ForeColor="#3B5998" Font-Bold="True">View Photo ID Proof</asp:HyperLink>
                                                        <asp:HiddenField ID="idProof" Value='<%#Eval("ID")%>' runat="server" />
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <input type="file" id="fuPhotoIDProof" runat="server" style="width: 200px;" /><br />
                                                        <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal360" runat="server"
                                                            ControlToValidate="fuPhotoIDProof" ErrorMessage="Photo ID Proof" Display="Dynamic"
                                                            Width="100px" CssClass="Error"></asp:RequiredFieldValidator><br />
                                                        <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="fuPhotoIDProof"
                                                            Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,gif,png,jpg,bmp,tif and jpeg files can be uploaded."
                                                            ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF|.BMP|.bmp|.tif|.TIF)$"
                                                            ValidationGroup="RCMCBank" Width="170px" CssClass="Error"></asp:RegularExpressionValidator>
                                                        <asp:ValidationSummary ID="ValidationSummary23" ValidationGroup="RCMCBank" runat="server"
                                                            HeaderText="The Following Field(s) are required :-" ShowMessageBox="True" ShowSummary="False"
                                                            Width="110px" CssClass="Error" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                            ToolTip="Click here to DELETE this authorized person" OnClientClick="return confirm('Are you sure you want Delete?')"
                                                            CommandArgument='<%#Eval("NM")%>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" runat="server" OnClick="btnCHARepAdd_Click"
                                                            Text=" Add " CssClass="button" />

                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <%--      <asp:PostBackTrigger ControlID="ctl00$ContentPlaceHolderMain$GVCHARepresentative$ctl03$btnAOpersonAdd" />--%>
                                        <asp:PostBackTrigger ControlID="GVCHARepresentative" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <div style="text-align: right">
                                    <asp:Label ID="lblCHARepresentative" runat="server" CssClass="Error" Visible="false"></asp:Label>
                                </div>
                            </fieldset>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="4">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset7" class="login" style="width: 940px;">
                                <legend>Preferred Date & Time for Sampling</legend>
                                <table width="940px">
                                    <tr>
                                        <td style="margin-left: 5px; font-weight: bold;" align="left" valign="top">Preferred Date of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td valign="top" style="margin-left: 5px;" align="left">
                                            <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="100" onkeypress="return false;"
                                                onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />

                                            <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="IMG_PerfDate"
                                                TargetControlID="txtPrefferedDate">
                                            </cc1:CalendarExtender>

                                            <%--                                                     <asp:TextBox CssClass="textEntry1" ID="txtPrefferedDate" Width="100
                                                         "
                                                onpaste="return false;" onkeydown="return false;" runat="server" ToolTip="Enter Preferred Date for Sampling"
                                                MaxLength="10" Font-Bold="true" Font-Size="8pt"></asp:TextBox>
                                            <asp:Image ID="IMG_PerfDate" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                                            
                                            <cc1:CalendarExtender ID="CalendarPrefDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtPrefferedDate"
                                                TargetControlID="txtPrefferedDate">
                                            </cc1:CalendarExtender>--%>
                                            <br />
                                            <asp:Label ID="lblErrPrefDate" runat="server" ForeColor="Red" Visible="false" Width="110px"></asp:Label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtPrefferedDate"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Enter Preferred Date for Sampling"
                                                Width="110px" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                        <td valign="top" style="width: 25%; margin-left: 5px; font-weight: bold;" align="left">Preferred Time of Sampling&nbsp;<font size="1" color="red">*</font>
                                        </td>
                                        <td valign="top" style="width: 25%; margin-left: 5px;" align="left">
                                            <asp:DropDownList ID="drpTimegap" Width="180" runat="server" ToolTip="Select Preferred Time for Sampling"
                                                emptytext="Select Preffred Time..." Font-Bold="true" Font-Size="8pt">
                                                <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="09:00 AM to 01:00 PM" Value="09:00 AM to 01:00 PM"></asp:ListItem>
                                                <asp:ListItem Text="02:00 PM to 05:00 PM" Value="02:00 PM to 05:00 PM"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ControlToValidate="drpTimegap"
                                                ValidationGroup="Common" runat="server" ErrorMessage="Select Preferred Time for Sampling"
                                                Width="180px" CssClass="Error"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAppApproved" runat="server">
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset5" class="login" style="width: 940px;">
                                <legend>Application Approval Status</legend>
                                <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="HSCODE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHS" runat="server" Text='<%#Bind("HSCODE")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HSCODE")%>' />
                                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ITEM")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnPrd" runat="server" Value='<%#Bind("HSCODE")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%#Bind("Rem")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trHistory" runat="server">
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset6" class="login" style="width: 940px;">
                                <legend>Clarification History</legend>
                                <asp:GridView ID="gvNotings" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Date of Clarification">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy" runat="server" Text='<%#Bind("Date")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Clarification By AO/TO/CHA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy0" runat="server" Text='<%#Bind("RemBy")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%--  <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Clarification / Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem0" runat="server" Text='<%#Bind("Clarification")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAormks" runat="server">
                        <td align="left">AO Remarks&nbsp;
                        </td>
                        <td align="left" colspan="3" class="auto-style2">
                            <asp:Label ID="lblAOrmks" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="tdRemarks" runat="server">
                        <td align="left" style="width: 25%">Remarks&nbsp;<font size="3" color="red">*</font>
                        </td>
                        <td align="left" colspan="3">
                            <asp:TextBox ID="txtRemark" MaxLength="500" Height="50px" Width="500px" TextMode="MultiLine"
                                runat="server"></asp:TextBox>
                            <br />
                            <div align="left" style="width: 780px">
                                <div align="center" runat="server" id="Div_remark" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 500px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lblRemErr" runat="server" Text=" Enter Remark " Visible="false"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <br />
                            <asp:Button ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click"
                                Text="Submit Application" CssClass="button" Width="120px" ValidationGroup="Common" />
                            &nbsp;<asp:Button runat="server" ID="Btn_GoBack" Text=" Go Back " class="button"
                                Visible="false" OnClick="Btn_GoBack_Click" Width="70px" />
                          <%--  &nbsp;<input onclick="javascript: location.href = '../CHA/UpdateBOE_PADR.aspx'"
                                type="button" value="Cancel" class="button" style="width: 70px" />--%>
                             &nbsp;<asp:Button runat="server" ID="btncan" Text="Cancel" class="button"
                                 Width="70px" OnClick="btncan_Click" />
                            
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>

                    <asp:Panel ID="PanelModal" Height="400px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 800px;">
                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                ImageUrl="~/Images/error.png" ToolTip="Click here to close" />
                        </div>
                        <table width="800px" border="1" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;Document Details
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                        <tr>
                                            <td style="border-style: solid none none none; border-width: 1px; width: 980px border-color: #838B8B">
                                                <asp:GridView ID="gridListofDoc" runat="server" AutoGenerateColumns="false" Width="100%"
                                                    CssClass="mGrid1" OnRowDataBound="gridListofDoc_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sl.No." ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                                <asp:Label ID="lblCheck" ForeColor="Red" runat="server" Text="Attached" Visible="false"
                                                                    Style="text-decoration: blink"></asp:Label>
                                                                <asp:HiddenField ID="hdnDocNm" runat="server" Value='<%#Bind("DocName")%>' />
                                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("docFile")%>' />
                                                                <asp:HiddenField ID="hdnUploadedDoc" runat="server" Value='<%#Bind("uploadedDoc") %>' />
                                                                <asp:HiddenField ID="hdnDocId" runat="server" Value='<%#Bind("DocID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Document Name" DataField="DocName" />
                                                        <asp:BoundField HeaderText="Importer" DataField="IMPORTER" />
                                                        <asp:BoundField HeaderText="Uploaded On" DataField="uploadOn" />
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                            <ItemTemplate>
                                                                <asp:HyperLink ID="hypView" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View" NavigateUrl='<%# Eval("documentPath")%>'></asp:HyperLink>
                                                                <%-- <asp:LinkButton ID="linkView" runat="server" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View"></asp:LinkButton>--%>
                                                                ||<asp:LinkButton ID="linkAttach" runat="server" Text="Attach" Font-Size="X-Small"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" ToolTip="Click here to attach the document"
                                                                    OnClick="linkAttach_Click"></asp:LinkButton><asp:LinkButton ID="linkRemove" runat="server"
                                                                        Text="Remove" Font-Size="X-Small" Visible="false" Font-Names="tahoma" ForeColor="#3B5998"
                                                                        OnClick="linkRemove_Click" Font-Bold="True" ToolTip="Click here to Remove the Document"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <RowStyle Wrap="true" BackColor="#F7F6F3" ForeColor="#333333" />
                                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#284775" CssClass="pgr" ForeColor="White" HorizontalAlign="Center" />
                                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                    <EditRowStyle BackColor="#999999" />
                                                    <AlternatingRowStyle BackColor="White" CssClass="alt1" ForeColor="#284775" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                        <tr>
                                            <td style="border-style: solid none none none; border-width: 1px; width: 980px border-color: #838B8B">
                                                <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                <asp:HiddenField ID="hdnCID" runat="server" />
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
                </div>
            </td>
        </tr>
    </table>
    <%-- *********Added by jitendra as on 02/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; font-size: medium; font-weight: 500;">
        <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br />
        <br />
        Please wait...
    </div>
</asp:Content>

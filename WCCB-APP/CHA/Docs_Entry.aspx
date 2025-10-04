<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Docs_Entry.aspx.cs" Inherits="CHA_Module_Docs_Entry" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

       <%--Added By nandan Rai date (16/01/2016) PADR case is mandetory--%>
      <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var PADR = '<%=Session["PADR"]%>';

            if (PADR == 'Y') {
                $('[Id$=GV_Document] tr').each(function () {
                    debugger;
                    var tr = $(this).find('.Docid').text();
                    if (tr == '7') {
                        var DocName = $(this).find('.Cname').text();
                        $(this).find('.Cname').text(DocName).after('<span style="color:red;">*</span>');
                        //Cname
                    }
                    if (tr == '9') {
                        var DocName = $(this).find('.Cname').text();
                        $(this).find('.Cname').text(DocName).after('<span style="color:red;">*</span>');
                        //Cname
                    }
                    if ('<%=Session["SW"]%>' != "Y") {
                        if (tr == '23') {
                            var DocName = $(this).find('.Cname').text();
                            var DocSingle = "Declaration that BoE has not been reffered on SW (Declaration is required to be incompany letterhead.)";
                            $(this).find('.Cname').text(DocSingle).after('<span style="color:red;">*</span>');

                        }
                    }
                });
            }
            else {
                if ('<%=Session["SW"]%>' != "Y") {
                    $('[Id$=GV_Document] tr').each(function () {
                        debugger;
                        var tr = $(this).find('.Docid').text();

                        if (tr == '23') {
                            var DocName = $(this).find('.Cname').text();
                            var DocSingle = "Declaration that BoE has not been reffered on SW (Declaration is required to be incompany letterhead.)";
                            $(this).find('.Cname').text(DocSingle).after('<span style="color:red;">*</span>');
                            //Cname
                        }

                    });
                }
            }


        });
    </script>
    <%--End Nandan Rai--%>
    <script type="text/javascript">
        /*
        function modalWindow(uri2) {
        var mywin = window.open(uri2, 'docsd', 'height=400,width=600,toolbar=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,modal=yes');
        }*/
        function GetAlert() {

            var val = confirm('Are you sure you want to detach the file');
            if (val == true) {
                return;

            }

            else {

                return false;

            }


        }

        function ShowMyModalPopup() {
            var modal = document.getElementById('<%=MPE1.ClientID%>');
            modal.style.visibility = 'visible'

        }

        function Hide() {
            var A = document.getElementById('<%=MPE1.ClientID%>');
            A.style.display = 'none';
        }

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }

        function Show() {

            var b = document.getElementById('<%=MPE1.ClientID%>');
            b.style.visibility = 'visible'

        }

    </script>

    <style type="text/css">
        .QuickLinksFlyoutPopup
        {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }
        .list
        {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
        .style1
        {
            height: 18px;
        }
    </style>
    <table width="100%">
        <tr>
            <td>
                <asp:ScriptManager ID="scriptMngr1" runat="server">
                </asp:ScriptManager>
                <asp:HiddenField ID="hdn_DocCount" runat="server" Visible="false" />
                <asp:HiddenField ID="hdn_RefNo" runat="server" Value="" />
                <asp:HiddenField ID="hdnIECODE" runat="server"></asp:HiddenField>
                <table width="100%" runat="server" id="TabBulkDocMsg" visible="false">
                    <tr>
                        <td>
                            <span style="color: Teal; font-size:12px; font-weight: bold;"><span style=" color:red;">Note:</span>In Case of Bulk
                                Import Common Document will be Attach from Briefcase. If there is no Document Present
                                in the Briefcase, Upload these first MyProfile-->Document Briefcase </span>
                        </td>
                    </tr>
                </table>
              <%--  <fieldset>
                    <legend>Mandatory Document</legend>
                    <table width="100%">
                        <tr>
                            <td>
                            </td>
                        </tr>
                    </table>
                </fieldset>--%>
               <%-- <fieldset>
                    <legend>Mandatory Document As Required </legend>--%>
                    <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="false"
                        OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                        <RowStyle />
                        <Columns>
                            <asp:BoundField HeaderText="ID" DataField="DocID" HeaderStyle-Width="5%" ItemStyle-HorizontalAlign="Center" />
                            <%-- <asp:BoundField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%" DataField="ROW" />--%>
                            <%-- <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                            <%-- <asp:BoundField HeaderText="Documents" DataField="DocName" />--%>
                            <asp:TemplateField HeaderText="Documents">
                                <ItemTemplate>
                                    <asp:Label ID="lblDocName" runat="server" Text='<%#Bind("DocName") %>' CssClass="Cname"></asp:Label>  <%-- // Add Class by nandan rai date 19/01/2016 for find docname in jQuery code--%>                                    
                                    <asp:Label runat="server" ID="lbl_Type" Font-Bold="true" Font-Names="tahoma" Font-Size="4.5pt"></asp:Label>
                                    <asp:Label ID="lblCompMsg" runat="server" Width="2px" Visible="false" Style="font-weight: bold; color:Red;" Text="*" ></asp:Label>
                                    <br />
                                    <asp:HyperLink ID="hypComDoc" runat="server" Font-Size="12px" Font-Names="tahoma"
                                        Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">Select Documnet from Briefcase</asp:HyperLink>
                                    <asp:LinkButton ID="lnkComDoc" Font-Size="12px" Font-Names="tahoma" Visible="false"
                                        ForeColor="#3B5998" Font-Bold="True" runat="server" OnClick="lnkComDoc_Click">Select Documnet from Briefcase</asp:LinkButton>
                                       <span style="text-align:right;"><asp:HyperLink ID="HypDocFormate" runat="server" Font-Size="10px" Font-Names="tahoma"
                                        Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">(click here to download format)</asp:HyperLink></span>
                                     <asp:HiddenField ID="hdnDocUrl" runat="server" Value='<%#Bind("DocPath")%>'></asp:HiddenField>
                                </ItemTemplate>
                                <ItemStyle Width="27%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="View" ItemStyle-Width="17%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click">View Document</asp:LinkButton>
                                    <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="Remove File" Font-Size="X-Small"
                                        Visible="false" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="javascript:return GetAlert()"
                                        OnClick="lnk_DeleteFile_Click"></asp:LinkButton>
                                    <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Attachment(s)">
                                <ItemTemplate>
                                    <input id="inpFile" runat="server" type="file" size="47" title="File size should not Exceed than 8 MB" />&nbsp;
                                    <asp:Button ID="btnAttach" runat="server" CssClass="button" Text="Attach" OnClick="btnAttach_Click"
                                        Width="70px" ToolTip="File size should not Exceed than 8 MB" /><br />
                                    <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                        ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                        ValidationGroup="gp2"></asp:RegularExpressionValidator>
                                    <asp:Label id="lblErrBOEAttGA" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                    <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFile"
                                    CssClass="Error" Display="Dynamic" ErrorMessage="Please select file."
                                    ValidationGroup="gp2"></asp:RequiredFieldValidator>
                                     <%--Added by nandan rai date (16/01/2016) for add astric--%>
                                      <asp:Label ID="Lbl_DocIdC" runat="server" Text='<%#Bind("DocID")%>' CssClass="Docid" Style="display:none;"></asp:Label>
                                    <%--End Nandan --%>
                                    <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocID")%>'></asp:HiddenField>
                                    <asp:HiddenField ID="hdnDocName" runat="server" Value='<%#Bind("DocName")%>'></asp:HiddenField>
                                    <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                    <asp:HiddenField ID="hdnUpFlag" runat="server" Value='<%#Bind("UPLOADFlag")%>'></asp:HiddenField>
                                    <asp:HiddenField ID="hdnCommonDoc" runat="server" Value='<%#Bind("CommonDocument")%>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hdnTempDoc" runat="server" Value='<%#Bind("tempDoc")%>'></asp:HiddenField>
                                    <asp:HiddenField ID="hdnTotComDoc" runat="server" Value='<%#Bind("TotComDoc")%>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hdnComDocFile" runat="server" Value='<%#Bind("comDocFile")%>'>
                                        
                                    </asp:HiddenField>
                                    
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                <%--</fieldset>--%>
            </td>
        </tr>
         <tr>
            <td>
                <span style="font-weight: bold; color: red; font-size: 10pt;">** More than one document can be attached in all supporting document.</span>
            </td>
        </tr>
        <tr>
            <td>
                <span style="font-weight: bold; color: Black; font-size: 7pt;">** (C) denotes common
                    document, (N) denotes normal consignment specific document.</span>
            </td>
        </tr>
        <%-- <fieldset runat="server" id="Fieldset3" class="login">
                    <legend>Documents Details</legend>
                    <asp:HiddenField ID="hdn_RefNo" runat="server" Value="" Visible="false" />
                    <asp:HiddenField ID="hdn_DocCount" runat="server" Visible="false" />
                    <asp:DataList ID="DL_DocMain" runat="server" OnItemDataBound="DL_DocMain_ItemDataBound"
                        Width="100%">
                        <HeaderTemplate>
                            <table width="100%">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    Importer :
                                    <asp:Label ID="lblImporter" runat="server" Text='<%#Bind("Importer")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnIECODE" runat="server" Value='<%#Bind("IECODE")%>'></asp:HiddenField>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Gridview 
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:DataList>
                </fieldset>
            </td>
        </tr>--%>
        <tr>
            <td align="center">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                        background-color: #C1FFC1; width: 95%; height: 44px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #006600;
                        background-color: #C1FFC1; width: 95%; height: 44px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lblMsg" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="btnSubmitApplication" runat="server" OnClick="btnSubmitApplication_Click"
                    CssClass="button" Text="Submit Application" ValidationGroup="Common" Width="180px" />
                &nbsp;
                <asp:Button runat="server" ID="btnCancel" OnClick="btnCancel_Click" Text="Cancel"
                    CssClass="button" Width="120px" />
                &nbsp;
                <asp:Button runat="server" ID="btn_Cont" Text="Continue to Home Page" CssClass="button"
                    Visible="false" OnClick="btn_Cont_Click" />
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="400px" Width="800px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                                text-align: center;">
                                <div style="text-align: right; width: 800px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                        ImageUrl="~/Images/error.png" ToolTip="Click here to close" />
                                </div>
                                <table width="800px" border="1" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998;
                                            color: White">
                                            &nbsp;&nbsp;&nbsp;Document Details
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                                <tr>
                                                    <td style="border-style: solid none none none; border-width: 1px; width: 100%; border-color: #838B8B">
                                                        <asp:HiddenField ID="hdnRefNo" runat="server" />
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
                                                                        <asp:HiddenField ID="hdnDocIECode" runat="server" Value='<%#Bind("IECODE") %>' />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Document Name" DataField="DocName" ItemStyle-Width="30%" />
                                                                <asp:BoundField HeaderText="Uploaded On" DataField="uploadOn" ItemStyle-Width="15%" />
                                                                <asp:BoundField HeaderText="Importer" DataField="IMPORTER" ItemStyle-Width="30%" />
                                                                <asp:TemplateField HeaderText="Action">
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                    <ItemTemplate>
                                                                        <asp:HyperLink ID="hypView" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View" NavigateUrl='<%# Eval("documentPath")%>'></asp:HyperLink>
                                                                        <%--<asp:LinkButton ID="linkView" runat="server" Font-Size="X-Small" ToolTip="Click here to view the document"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View"></asp:LinkButton>--%>
                                                                        ||<asp:LinkButton ID="linkAttach" runat="server" Text="Attach" Font-Size="X-Small"
                                                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" ToolTip="Click here to attach the document"
                                                                            OnClick="linkAttach_Click"></asp:LinkButton><asp:LinkButton ID="linkRemove" runat="server"
                                                                                Text="Remove" Font-Size="X-Small" Visible="false" Font-Names="tahoma" ForeColor="#3B5998"
                                                                                OnClick="linkRemove_Click" Font-Bold="True" ToolTip="Click here to Remove the Document"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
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

<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="HSCode_Approval.aspx.cs" Inherits="CHA_HSCode_Approval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset3" class="login">
                    <legend>HSCODE Temporary Approval</legend>
                    <table cellpadding="0" cellspacing="0" width="100%" style="border: 1px solid #838B8B">
                        <tr>
                            <td colspan="4" align="center" style="border-width: 1px; border-color: #838B8B; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                Please Provide the following details of your product and proof that your product
                                is currently being imported for past five years or is currently being manufactured
                                in India with a valid license .
                                <br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 27%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                &nbsp; List out the reasons why should your
                                <br />
                                &nbsp; product be approved by WCCB: <span style="color: Red;">*</span>
                            </td>
                            <td valign="bottom" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 73%; border-left-style: none; border-bottom-style: solid;">
                                <asp:TextBox TextMode="MultiLine" ID="Txt_Remarks" runat="server" Width="99%"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RequiredFieldValidator2" runat="server"
                                    ControlToValidate="Txt_Remarks" ErrorMessage="Please enter the Reasons for temorary approval. "
                                    Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-left: 1px none #838B8B; border-right: 1px solid #838B8B;
                                border-bottom: 1px solid #838B8B; width: 25%; height: 49px; border-top-color: #838B8B;
                                border-top-width: 1px; font-weight: bold;">
                                &nbsp; HS Code (If applicable or closest
                                <br />
                                &nbsp; category) :
                            </td>
                            <td align="left" style="border-left: 1px none #838B8B; border-right: 1px solid #838B8B;
                                border-bottom: 1px solid #838B8B; width: 25%; height: 49px; border-top-color: #838B8B;
                                border-top-width: 1px; padding-left: 5px;">
                                <asp:TextBox runat="server" ID="Txt_HSCode" MaxLength="8" Width="98%"></asp:TextBox>
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RequiredFieldValidator3" runat="server"
                                    ControlToValidate="Txt_HSCode" ErrorMessage="HS Code Required Field" Display="Dynamic"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                                <%--<asp:Label ID="Label1" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>--%>
                                <br />
                            </td>
                            <td align="left" style="border-left: 1px none #838B8B; border-right: 1px solid #838B8B;
                                border-bottom: 1px solid #838B8B; width: 25%; height: 49px; border-top-color: #838B8B;
                                border-top-width: 1px; font-weight: bold;">
                                &nbsp; Product Description : <span style="color: Red;">*</span>
                            </td>
                            <td align="left" style="border-left: 1px none #838B8B; border-bottom: 1px solid #838B8B;
                                width: 25%; height: 49px; border-right-color: #838B8B; border-right-width: 1px;
                                border-top-color: #838B8B; border-top-width: 1px;">
                                <asp:TextBox TextMode="MultiLine" Width="250px" runat="server" ID="Txt_Prtct_Desc"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RequiredFieldValidator1" runat="server"
                                    ControlToValidate="Txt_Prtct_Desc" ErrorMessage="Product Description is Required"
                                    Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                &nbsp; Your Name : <span style="color: Red;">*</span>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:TextBox runat="server" ID="txt_Name" Width="98%" onkeypress="return isCharKey(event);"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RFName" runat="server" ControlToValidate="txt_Name"
                                    ErrorMessage="Name is Required" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                &nbsp;Your E-Mail ID : <span style="color: Red;">*</span>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-left-style: none;
                                border-bottom-style: solid; padding-left: 5px;">
                                <asp:TextBox runat="server" ID="Txt_Email" Width="98%"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RFCHA13" runat="server" ControlToValidate="Txt_Email"
                                    ErrorMessage="Email is Required" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator><br />
                                <asp:RegularExpressionValidator ID="RexpC3" ValidationGroup="GA" runat="server" ControlToValidate="Txt_Email"
                                    ErrorMessage="Email ID not in correct format" Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                    CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                &nbsp; Your Mobile No : <span style="color: Red;">*</span>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:TextBox runat="server" ID="Txt_Mobile" onkeypress="return isNumKey(event);"
                                    MaxLength="10" Width="98%"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RFCHA14" runat="server" ControlToValidate="Txt_Mobile"
                                    ErrorMessage="Mobile No. is Required" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>
                                <br />
                                <asp:RegularExpressionValidator ID="RexpC4" ValidationGroup="GA" runat="server" ControlToValidate="Txt_Mobile"
                                    ErrorMessage="Mobile No. should be 10 numeric digits" Display="Dynamic" ValidationExpression="\d{10}"
                                    CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-right-style: solid;
                                border-left-style: none; border-bottom-style: solid; font-weight: bold;">
                                &nbsp;Your TelePhone No : <span style="color: Red;">*</span>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #838B8B; width: 25%; border-left-style: none;
                                border-bottom-style: solid; padding-left: 5px;">
                                <asp:TextBox runat="server" ID="Txt_TelePhone" onkeypress="return isNumKey(event);"
                                    MaxLength="20" Width="98%"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ValidationGroup="GA" ID="RFCHASTD" runat="server" ControlToValidate="Txt_TelePhone"
                                    ErrorMessage="STD Code is Required " Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator><br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ValidationGroup="GA"
                                    runat="server" ControlToValidate="Txt_TelePhone" ErrorMessage="&nbsp&nbsp&nbsp STD Code should only contain numeric value &nbsp&nbsp"
                                    Display="Dynamic" ValidationExpression="[0-9]*" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                Please attach all supporting documents, Your request will be considered ONLY if
                                you provide supporting documents.
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1" align="left" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                &nbsp; License (In case of Domestic
                                <br />
                                &nbsp; Product) :
                            </td>
                            <td valign="bottom" align="left" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 75%; border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:FileUpload CssClass="" runat="server" ID="FUPLD_Doc1" Width="30%" Height="20px" />
                                <asp:Button CssClass="button" runat="server" ID="btn_Upload1" Text="Attach" OnClick="btn_Upload1_Click">
                                </asp:Button>
                                <asp:HyperLink runat="server" Target="_blank" Text="View" ID="hypDoc1" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>&nbsp;&nbsp;
                                <asp:LinkButton runat="server" ID="lnk_DeleteFile1" Visible="false" Text="Remove File"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile1_Click"></asp:LinkButton><br />
                                <asp:RegularExpressionValidator runat="server" ID="revd1" ControlToValidate="FUPLD_Doc1"
                                    ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    Width="500px" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1" align="left" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                &nbsp; Proof of Import for 5 Years (In case of
                                <br />
                                &nbsp; imports):
                            </td>
                            <td valign="bottom" align="left" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 75%; border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:FileUpload CssClass="" runat="server" ID="FUPLD_Doc2" Width="30%" />
                                <asp:Button CssClass="button" runat="server" ID="btn_Upload2" Text="Attach" OnClick="btn_Upload2_Click">
                                </asp:Button>
                                <asp:HyperLink runat="server" Target="_blank" Text="View" ID="hypDoc2" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>&nbsp;&nbsp;
                                <asp:LinkButton runat="server" ID="lnk_DeleteFile2" Visible="false" Text="Remove File"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile2_Click"></asp:LinkButton><br />
                                <asp:RegularExpressionValidator runat="server" ID="revd2" ControlToValidate="FUPLD_Doc2"
                                    ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    Width="500px" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1" align="left" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                &nbsp; Other documents establishing
                                <br />
                                &nbsp; product availability in Indian market :
                            </td>
                            <td valign="bottom" align="left" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 75%; border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:FileUpload CssClass="" runat="server" ID="FUPLD_Doc3" Width="30%" />
                                <asp:Button CssClass="button" runat="server" ID="btn_Upload3" Text="Attach" OnClick="btn_Upload3_Click">
                                </asp:Button>
                                <asp:HyperLink runat="server" Target="_blank" Text="View" ID="hypDoc3" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>&nbsp;&nbsp;
                                <asp:LinkButton runat="server" ID="lnk_DeleteFile3" Visible="false" Text="Remove File"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile3_Click"></asp:LinkButton><br />
                                <asp:RegularExpressionValidator runat="server" ID="revd3" ControlToValidate="FUPLD_Doc3"
                                    ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    Width="500px" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1" align="left" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                &nbsp; Any Other Supporting Document
                                <br />
                                &nbsp; regarding safety of food product :
                            </td>
                            <td valign="bottom" align="left" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 75%; border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:FileUpload CssClass="" runat="server" ID="FUPLD_Doc4" Width="30%" />
                                <asp:Button CssClass="button" runat="server" ID="btn_Upload4" Text="Attach" OnClick="btn_Upload4_Click">
                                </asp:Button>
                                <asp:HyperLink runat="server" Target="_blank" Text="View" ID="hypDoc4" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>&nbsp;&nbsp;
                                <asp:LinkButton runat="server" ID="lnk_DeleteFile4" Visible="false" Text="Remove File"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile4_Click"></asp:LinkButton><br />
                                <asp:RegularExpressionValidator runat="server" ID="revd4" ControlToValidate="FUPLD_Doc4"
                                    ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    Width="500px" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1" align="left" style="border-width: 1px; border-color: #838B8B; width: 25%;
                                border-right-style: solid; border-left-style: none; border-bottom-style: solid;
                                font-weight: bold;">
                                &nbsp; Any Other Supporting Document :
                            </td>
                            <td valign="bottom" align="left" colspan="3" style="border-width: 1px; border-color: #838B8B;
                                width: 75%; border-left-style: none; border-bottom-style: solid; padding-left: 5px;">
                                <asp:FileUpload CssClass="" runat="server" ID="FUPLD_Doc5" Width="30%" />
                                <asp:Button CssClass="button" runat="server" ID="btn_Upload5" Text="Attach" OnClick="btn_Upload5_Click">
                                </asp:Button>
                                <asp:HyperLink runat="server" Text="View" Target="_blank" ID="hypDoc5" Visible="false"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:HyperLink>&nbsp;&nbsp;
                                <asp:LinkButton runat="server" ID="lnk_DeleteFile5" Visible="false" Text="Remove File"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    OnClick="lnk_DeleteFile5_Click"></asp:LinkButton><br />
                                <asp:RegularExpressionValidator runat="server" ID="revd5" ControlToValidate="FUPLD_Doc5"
                                    ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    Width="500px" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <span style="color: Red;">*</span> <span style="color: Gray; font-weight: bold;">Maximum
                                    File upload size is 3 MB</span>
                            </td>
                        </tr>
                        <tr id="TR_Error" runat="server" visible="false">
                            <td colspan="4" align="center">
                                <asp:Label ID="lblErrMessage" runat="server" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-left: 1px none #838B8B; border-right: 1px solid #838B8B;
                                border-bottom: 1px solid #838B8B; border-top-color: #838B8B; border-top-width: 1px;">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <asp:Button CssClass="button" runat="server" ID="Btn_Submit" Text=" Submit " OnClick="Btn_Submit_Click"
                                    ValidationGroup="GA" />
                                &nbsp
                                <asp:Button CssClass="button" runat="server" ID="Btn_Cancel" Text=" Cancel " OnClick="Btn_Cancel_Click" />
                                &nbsp
                                <asp:Button CssClass="button" runat="server" ID="Btn_Cont" Text=" Continue to Fill NOC Application "
                                    Visible="false" OnClick="Btn_Cont_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

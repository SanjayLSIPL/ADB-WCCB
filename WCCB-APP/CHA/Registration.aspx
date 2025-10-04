<%@ Page Language="C#" MasterPageFile="~/SiteNoLogin.master" AutoEventWireup="true"
    CodeFile="Registration.aspx.cs" Inherits="CHA_Registration" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <%--New Validations down--%>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
     <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.2/rollups/aes.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.9/sha256.js"></script>

   <script type="text/javascript">  
  
        function SubmitsEncry() {
            debugger; 
            var txtPancard = document.getElementById("<%=txtPanNo.ClientID %>").value.trim();  
            //alert(txtPancard);
           
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');  
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');  
  
                var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtPancard), key,
                {  
                    keySize: 128 / 8,  
                    iv: iv,  
                    mode: CryptoJS.mode.CBC,  
                    padding: CryptoJS.pad.Pkcs7  
                });
                document.getElementById("<%=hdnPanNo.ClientID %>").value = encryptedpassword;
                document.getElementById("<%=txtPanNo.ClientID %>").value = "";
            }  
          
    </script>
    <script type="text/javascript">
           function ValidateCheckBox() {
            var btn = document.getElementById("<%=btnSubmit.ClientID %>");
            var chk = document.getElementById("<%=chk_TC.ClientID %>");
            if (chk.checked == true) {
                return true;// Added by jitendra as on 07-03-2014
            } else {
                // Added by jitendra as on 07-03-2014
                alert('Please accept the Term and Condition !!');
                return false;
                //
            }
        }
      
    </script>
    <script type = "text/javascript">
        //var defaultText = "Enter your text here";
        function WaterMark(txt, evt,Content) {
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
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>

   
   <cc1:ToolkitScriptManager ID="scriptmgt" runat="server"></cc1:ToolkitScriptManager>
     <div id="dvmain" runat="server">
    <asp:UpdatePanel ID="UPNL" runat="server">
        <ContentTemplate>
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td>
<table align="left" cellpadding="5" cellspacing="5" width="100%">
        <tr>
            <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99%;">
                <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS';
                    font-size: small; font-weight: bold"> Custom House Agent Registration Page</asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset runat="server" id="fld" class="login">
                    <legend>Customs Registration Detail(s)</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td height="20" align="right" style="border-style: solid; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">
                                Custom House Agent License No&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; text-align: left;">
                                <asp:TextBox ID="txtChaLicense" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                    Width="97%" MaxLength="15"></asp:TextBox>
                                <br />
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtChaLicense"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABCDE2345FGH001">
                                </cc1:TextBoxWatermarkExtender>
                                <asp:RegularExpressionValidator CssClass="Error" ID="RegularExpressionValidator1"
                                    ValidationGroup="GP1" runat="server" ControlToValidate="txtChaLicense" ErrorMessage="License no. Sformat should be like ABCDE2345FGH001."
                                    Display="Dynamic" ValidationExpression="^[A-Za-z]{5}[0-9]{4}[A-Za-z]{3}[0-9]{3}$"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator runat="server" ID="req" ControlToValidate="txtChaLicense"
                                    Display="Dynamic" ErrorMessage="CHA License Required." ValidationGroup="GP1"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; font-weight: bold; text-align: left; padding-left: 5px;">
                                Date Of Issue&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" width="25%" style="text-align: left; border-style: solid solid solid none;
                                border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ValidationGroup="GP1" CssClass="textEntry1" ID="txtIssueDate"
                                    MaxLength="10" onkeypress="return isBackDel(event);" onkeyup="return false;"
                                    Width="97%"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtIssueDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender ID="CE_txtIssueDate" TargetControlID="txtIssueDate" Format="dd/MM/yyyy"
                                    runat="server">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="txtIssueDate"
                                    Display="Dynamic" ErrorMessage="License issue date Required." ValidationGroup="GP1"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                Valid Upto&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #C0C0C0; border-style: none solid solid none;
                                width: 25%; text-align: left;">
                                <asp:TextBox runat="server" CssClass="textEntry1" ValidationGroup="GP1" ID="txtValidDate"
                                    MaxLength="10" onkeypress="return false;" onkeyup="return false;" Width="97%"
                                    ></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtValidDate"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtValidDate">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="txtValidDate"
                                    Display="Dynamic" ErrorMessage="License Valid upto date Required." ValidationGroup="GP1"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 13%; font-weight: bold; text-align: left; padding-left: 5px;">
                                Issued Location&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" width="25%" style="text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox ID="txtIssuedLocation" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                    MaxLength="50" Width="97%"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtIssuedLocation"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                </cc1:TextBoxWatermarkExtender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" ControlToValidate="txtIssuedLocation"
                                    Display="Dynamic" ErrorMessage="Issued Location Required." ValidationGroup="GP1"
                                    CssClass="Error"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                Scanned Copy of CHA License&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                 <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                <asp:FileUpload ID="FlpChaLicences" CssClass="textEntry1" onkeypress="return false"
                                    Width="300px" runat="server" />
                                <asp:Button ID="BtnAttached" CssClass="button" OnClick="BtnAttached_Click" runat="server"
                                    ValidationGroup="CHA2" Text="Attach">
                                    
                                    <%--OnClientClick="javascript:FileLengthSize()"--%>
                                </asp:Button>
                                        </ContentTemplate>
                                     </asp:UpdatePanel>
                                <asp:HyperLink ID="HypView" runat="server" Target="_blank" Text="View CHA License"
                                    Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    Font-Underline="false"></asp:HyperLink>
                                &nbsp;
                                <asp:LinkButton ID="HypDelete" runat="server" OnClick="HypDelete_Click" Visible="False"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">Delete CHA License</asp:LinkButton>
                                &nbsp; &nbsp;
                                <asp:Label ID="lblChaLicenseMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                <br />
                                <%--<asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FlpChaLicences"
                                    ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                    ValidationGroup="CHA2" CssClass="Error"></asp:RegularExpressionValidator>--%>
                                <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FlpChaLicences"
                                    Display="Dynamic" ErrorMessage="PDF file can only uploaded with maximum limit of 3MB."
                                    ValidationExpression="[a-zA-Z\\].*(.pdf|.PDF)$" ValidationGroup="CHA2" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="right" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;
                                height: 20px;">
                                Scanned Copy of Photo ID Proof&nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td align="left" colspan="3" style="text-align: left; border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:FileUpload ID="FlpIDProof" onkeypress="return false" Width="300px" CssClass="textEntry1"
                                    runat="server" />
                                <asp:Button ID="BtnAttachedID" runat="server" CssClass="button" OnClick="BtnAttachedID_Click"
                                    Text="Attach" ValidationGroup="CHA1"></asp:Button>
                                <asp:HyperLink ID="hypViewID" Target="_blank" runat="server" Text="View ID Proof"
                                    Visible="False" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                    Font-Underline="false"></asp:HyperLink>
                                &nbsp;
                                <asp:LinkButton ID="lnkDeleteID" runat="server" OnClick="lnkDeleteID_Click" Visible="False"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">Delete ID Proof</asp:LinkButton>
                                <asp:Label ID="lblErrAttachedID" runat="server" Visible="false" ForeColor="Red"></asp:Label><br />
                                <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="FlpIDProof"
                                    Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,gif,png,jpg and jpeg files can be uploaded."
                                    ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG |.jpeg|.JPEG|.pdf|.PDF)$"
                                    ValidationGroup="CHA1" CssClass="Error"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                        height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
                    </td>
                </tr>
                <tr>
                    <td>
<table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td>
                        <fieldset runat="server" id="Fieldset1" class="login">
                            <legend>Business Detail(s)</legend>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="right" style="border: 1px solid #C0C0C0; width: 25%; height: 20px; font-weight: bold;
                                        text-align: left; padding-left: 5px;">
                                        Custom House Agent (CHA)/Company Name&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; width: 25%; height: 20px; text-align: left;">
                                        <asp:TextBox ID="txtCompyName" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                            Width="97%" MaxLength="200"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtCompyName"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABC Shipping">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="txtCompyName"
                                            Display="Dynamic" ErrorMessage="Custom House Agent (CHA)/Company Name Required."
                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="right" colspan="2" style="border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; height: 20px; font-weight: bold; text-align: left; padding-left: 5px;">
                                    </td>
                                    <td align="left" width="25%" style="border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; height: 20px; text-align: left; padding-left: 5px;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Registered Address&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" colspan="2" style="text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0;">
                                        <asp:TextBox ID="txtChaAdd1" Width="97%" CssClass="textEntry1" ValidationGroup="GP1"
                                            TextMode="MultiLine" runat="server" MaxLength="180"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtChaAdd1"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="Registered address which you provided in the license">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="txtChaAdd1"
                                            Display="Dynamic" ErrorMessage="Registered Address Required." ValidationGroup="GP1"
                                            CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="right" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        City&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        <asp:TextBox ID="txtCityName" ValidationGroup="GP1" CssClass="textEntry1" onkeypress="return isCharKey(event);"
                                            runat="server" MaxLength="50" Width="97%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtCityName"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: Delhi">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator7" ControlToValidate="txtCityName"
                                            Display="Dynamic" ErrorMessage="City Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        State&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:DropDownList runat="server" ValidationGroup="GP1" ID="ddlState" CssClass="textEntry1"
                                            Font-Names="tahoma" Width="99%" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B">
                                        </asp:DropDownList>
                                        <br />
                                        <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="GP1" ID="RFCHA10" runat="server"
                                            ErrorMessage="Select State" Display="Dynamic" ControlToValidate="ddlState" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                        colspan="2" width="25%">
                                        Pin&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; height: 20px; text-align: left;">
                                        <asp:TextBox ID="txtPinCode" ValidationGroup="GP1" CssClass="textEntry1" runat="server"
                                            Width="97%" onkeypress="return isNumberKey(event);" MaxLength="6" ToolTip="Please enter here the pin number of your area"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtPinCode"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 123456">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator8" ControlToValidate="txtPinCode"
                                            Display="Dynamic" ErrorMessage="Pincode Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Invalid Pin Code."
                                                     ValidationExpression="^([0-9]{6})$" ControlToValidate="txtPinCode" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        E Mail&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="textEntry1" ValidationGroup="GP1"
                                            MaxLength="50" Width="97%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtEmail"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: abc@xyz.com">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator9" ControlToValidate="txtEmail"
                                            Display="Dynamic" ErrorMessage="Email Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator CssClass="Error" ID="RexpC3" ValidationGroup="CHA"
                                            runat="server" ControlToValidate="txtEmail" ErrorMessage="Email-ID not in correct format."
                                            Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    </td>
                                    <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                        colspan="2" width="25%">
                                        Mobile No&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;">
                                        <asp:TextBox ID="txtMobile" runat="server" CssClass="textEntry1" ValidationGroup="GP1"
                                            onkeypress="return isNumberKey(event);" MaxLength="10" Width="97%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtMobile"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 9999999999">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator10" ControlToValidate="txtMobile"
                                            Display="Dynamic" ErrorMessage="Mobile No. Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>

                                         <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Invalid Mobile No."
                                                     ValidationExpression="^([0-9]{10})$" ControlToValidate="txtMobile" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Phone with STD Code&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtStdCodeOff" ValidationGroup="GP1" CssClass="textEntry1" onkeypress="return isNumberKey(event);"
                                            runat="server" MaxLength="3" Width="20%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="txtStdCodeOff"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="e.g: 011">
                                        </cc1:TextBoxWatermarkExtender>
                                        -
                                        <asp:TextBox ID="txtTelephone" onkeypress="return isNumberKey(event);" runat="server"
                                            CssClass="textEntry1" MaxLength="7" Width="70%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtTelephone"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 99999999">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator11" ControlToValidate="txtStdCodeOff"
                                            Display="Dynamic" ErrorMessage="STD Code Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator20" ControlToValidate="txtTelephone"
                                            Display="Dynamic" ErrorMessage="Phone No. Required." ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ErrorMessage="Invalid STD Code."
                                                     ValidationExpression="^([0-9]{3})$" ControlToValidate="txtStdCodeOff" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>

                                         <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Invalid Telephone No."
                                                     ValidationExpression="^([0-9]{7})$" ControlToValidate="txtTelephone" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>

                                    </td>
                                    <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                        colspan="2" width="25%">
                                        Fax with STD Code
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtSTdFax" ValidationGroup="GP1" onkeypress="return isNumberKey(event);"
                                            runat="server" CssClass="textEntry1" MaxLength="3" Width="20%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtSTdFax"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="e.g: 011">
                                        </cc1:TextBoxWatermarkExtender>
                                        -
                                        <asp:TextBox ID="txtFax" ValidationGroup="GP1" onkeypress="return isNumberKey(event);"
                                            CssClass="textEntry1" runat="server" MaxLength="7" Width="70%"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtFax"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 99999999">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ErrorMessage="Invalid STD Code."
                                                     ValidationExpression="^([0-9]{3})$" ControlToValidate="txtSTdFax" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>

                                         <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ErrorMessage="Invalid Fax No."
                                                     ValidationExpression="^([0-9]{7})$" ControlToValidate="txtFax" ValidationGroup="GP1"
                                                     CssClass="Error" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        VAT No&nbsp;
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtVatNo" ValidationGroup="GP1" runat="server" MaxLength="11" CssClass="textEntry1"
                                            Width="97%" Rows="11"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtVatNo"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: 12345678900">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RegularExpressionValidator ID="RexpC6" runat="server" ControlToValidate="txtVatNo"
                                            Display="Dynamic" ErrorMessage="VAT No. should be 11 digit number" ValidationExpression="\d{11}"
                                            ValidationGroup="CHA" CssClass="Error"></asp:RegularExpressionValidator>
                                    </td>
                                    <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                        colspan="2" width="25%">
                                        CST No&nbsp;
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtCstNo" ValidationGroup="GP1" runat="server" MaxLength="50" Width="97%"
                                            CssClass="textEntry1"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtCstNo"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="CST number">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20" align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        PAN No&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;" align="left">
                                        <asp:TextBox ID="txtPanNo" ValidationGroup="GP1" CssClass="textEntry1" runat="server"
                                            Width="97%" MaxLength="10"></asp:TextBox>
                                        <input id="hdnPanNo" runat="server" type="hidden"/>
                                       
                                        <asp:RequiredFieldValidator ID="reqPanNo" CssClass="Error" runat="server" ErrorMessage="Enter PAN No."
                                            ControlToValidate="txtPanNo" Display="Dynamic" ValidationGroup="GP1">
                                        </asp:RequiredFieldValidator>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtPanNo"
                                            WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: ABCDE1234F">
                                        </cc1:TextBoxWatermarkExtender>
                                        <br />
                                        <asp:RegularExpressionValidator ID="RexpC5" ValidationGroup="GP1" runat="server"
                                            ControlToValidate="txtPanNo" ErrorMessage="Pan number should be in ABCDE1234F format"
                                            Display="Dynamic" ValidationExpression="[A-Za-z]{5}\d{4}[A-Za-z]{1}" CssClass="Error"></asp:RegularExpressionValidator>
                                    </td>
                                    <td align="right" style="border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;"
                                        colspan="2" width="25%">
                                        Primary Port Location&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;">
                                        <asp:DropDownList ID="ddlPPortLocation" ValidationGroup="GP1" runat="server" Font-Names="tahoma"
                                            Width="99%" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlPPortLocation_SelectedIndexChanged1">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblPortMessage" runat="server" Visible="false" ForeColor="#FF3300"
                                            CssClass="Error"></asp:Label>
                                        <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="GP1" ID="RequiredFieldValidator13"
                                            runat="server" ErrorMessage="Select Primary Port Location" Display="Dynamic"
                                            ControlToValidate="ddlPPortLocation" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Alternate Port Location&nbsp;
                                    </td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left;">
                                        <asp:UpdatePanel ID="updatepanel" runat ="server">
                                            <ContentTemplate>

                                           <asp:ListBox ID="ddlPort" runat="server" CssClass="textEntry1" SelectionMode="Multiple"
                                            Height="80" Font-Names="tahoma" Width="100%" Font-Size="X-Small" Font-Bold="true"
                                            ForeColor="#3B3B3B" AutoPostBack="true" OnSelectedIndexChanged="ddlPort_SelectedIndexChanged1">
                                        </asp:ListBox>

                                            </ContentTemplate>
                                           
                                        </asp:UpdatePanel>
                                        
                                        <br />
                                        <font size="0.5" color="#2E2E2E">(Press and hold Ctrl Key to Select Multiple Port)</font>
                                    </td>
                                    <td height="20" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        font-weight: bold; text-align: left; padding-left: 5px;" align="right" colspan="2"
                                        width="25%">
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        text-align: left; padding-left: 5px;" align="left">
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="ER2" visible="false" style="border: 1px solid #FF3399;
                                height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                                font-weight: bold; color: #CC0066;">
                                <asp:Label runat="server" ID="lbl_ER2"></asp:Label>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Panel runat="server" ID="pnl">
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Authorized Person's Detail(s)</legend>
                                <asp:UpdatePanel ID="gvauth" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                <asp:GridView ID="GVAuthorizedPersons" runat="server" CssClass="mGrid1" Width="100%"
                                    AutoGenerateColumns="False" ShowFooter="True" OnRowEditing="GVAuthorizedPersons_RowEditing"
                                    OnRowCancelingEdit="GVAuthorizedPersons_RowCancelingEdit" OnRowUpdating="GVAuthorizedPersons_RowUpdating"
                                    OnRowCommand="GVAuthorizedPersons_RowCommand" OnRowDataBound="GVAuthorizedPersons_RowDataBound">
                                    <Columns>
                                        <%--  <asp:TemplateField HeaderText="Sr No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>                                        
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    <FooterStyle HorizontalAlign="Center" Width="4%" />
                                </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
						<asp:HiddenField ID="hdn_Srno" runat="server" Value='<%#Container.DataItemIndex+1 %>' />
                                                <asp:Label ID="lblName" Text='<%#Eval("CHA_AuthPerson") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtName1" ValidationGroup="GP2" MaxLength="100" onkeypress="return isCharKey(event);"
                                                    CssClass="textEntry1" ToolTip="Please enter here the name of your authorized person"
                                                    runat="server"></asp:TextBox>
                                                <font size="1" color="red">*</font>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtName1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator15" ControlToValidate="txtName1"
                                                    Display="Dynamic" ErrorMessage="Name Required." ValidationGroup="RCMCBank" CssClass="Error"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <FooterStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesignamtion" Text='<%#Eval("Designation") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAoDesignation1" ValidationGroup="GP2" onkeypress="return isCharKey(event);"
                                                    CssClass="textEntry1" runat="server" ToolTip="Please enter here the designation of your authorized person"
                                                    MaxLength="50"></asp:TextBox><font size="1" color="red">*</font>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="txtAoDesignation1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Designation">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator16" ControlToValidate="txtAoDesignation1"
                                                    Display="Dynamic" ErrorMessage="Designation Required." ValidationGroup="RCMCBank"
                                                    CssClass="Error"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <FooterStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                                <asp:Label ID="lblEmail" Text='<%#Eval("Email") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtEmail1" ValidationGroup="GP2" MaxLength="100" CssClass="textEntry1"
                                                    runat="server" ToolTip="Please enter here the email address of your authorized person"></asp:TextBox>
                                                <font size="1" color="red">*</font>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtEmail1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="abc@xyz.com">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator17" ControlToValidate="txtEmail1"
                                                    Display="Dynamic" ErrorMessage="Email ID Required." ValidationGroup="RCMCBank"
                                                    CssClass="Error"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegExpVal73" ValidationGroup="RCMCBank" runat="server"
                                                    CssClass="Error" ControlToValidate="txtEmail1" ErrorMessage="Email-ID not in correct format."
                                                    Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                            </FooterTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <FooterStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                                <asp:Label ID="lblPhone" Text='<%#Eval("Mobile") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtMobile1" ValidationGroup="GP2" onkeypress="return isNumberKey(event);"
                                                    Width="90%" CssClass="textEntry1" runat="server" MaxLength="10" ToolTip="Please enter here the mobile number of your authorized person"></asp:TextBox>
                                                <font size="1" color="red">*</font>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="txtMobile1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="9999999999">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator18" ControlToValidate="txtMobile1"
                                                    Display="Dynamic" ErrorMessage="Mobile No. Required." ValidationGroup="RCMCBank"
                                                    CssClass="Error"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <FooterStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                                <asp:Label ID="lblCity" Text='<%#Eval("City") %>' Width="60px" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtCity1" ValidationGroup="GP2" onkeypress="return isCharKey(event);"
                                                    Width="90%" CssClass="textEntry1" MaxLength="50" runat="server" ToolTip="Please enter here the city of your authorized person"></asp:TextBox>
                                                <font size="1" color="red">*</font>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="txtCity1"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Delhi">
                                                </cc1:TextBoxWatermarkExtender>
                                                <br />
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator19" ControlToValidate="txtCity1"
                                                    Display="Dynamic" ErrorMessage="City Required." ValidationGroup="RCMCBank" CssClass="Error"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <FooterStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Port Location">
                                            <ItemTemplate>
                                                <asp:Label ID="label6" runat="server" Visible="false">0</asp:Label>
                                                <asp:Label ID="lblPort" Text='<%#Eval("Port") %>' Width="100%" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:ListBox ID="LstPort1" CssClass="textEntry1" ValidationGroup="GP2" Font-Names="tahoma"
                                                    Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B" Width="100%" runat="server"
                                                    SelectionMode="Multiple" ToolTip="Select the port location for your authorized person, Press and hold CTRL key for multiple selection">
                                                </asp:ListBox>
                                                <font size="1" color="red">*</font>
                                                <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldValList" runat="server"
                                                    ControlToValidate="LstPort1" CssClass="Error" ErrorMessage="Port Location" Display="Dynamic"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                            <ItemStyle Width="20%" HorizontalAlign="Left" />
                                            <FooterStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                    OnClick="lnkDelete_Click" ToolTip="Click here to DELETE this authorized person"
                                                    OnClientClick="return confirm('Are you sure you want Delete?')" CommandArgument='<%#Eval("CHA_AuthPerson")%>'>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                &nbsp;&nbsp;
                                                <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" OnClick="btnAOpersonAdd_Click"
                                                    CssClass="button" Width="60px" runat="server" Text=" Add " />
                                                <%--   <asp:ValidationSummary ID="ValidationSummary2" ValidationGroup="RCMCBank" runat="server"
                                            HeaderText="The Following Field(s) are required :-" ShowMessageBox="false" ShowSummary="False"
                                            CssClass="Error" />--%>
                                            </FooterTemplate>
                                            <HeaderStyle Width="7%" HorizontalAlign="Center" />
                                            <ItemStyle Width="7%" HorizontalAlign="Center" />
                                            <FooterStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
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
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="ER3" visible="false" style="border: 1px solid #FF3399;
                                height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                                font-weight: bold; color: #CC0066;">
                                <asp:Label runat="server" ID="lbl_ER3"></asp:Label>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset runat="server" id="Fieldset3" class="login">
                            <legend>Account Recovery Detail(s)</legend>
                            <%-- <asp:UpdatePanel ID="Upnl" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                        <ContentTemplate>--%>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="left" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                                        text-align: left; padding-left: 5px;">
                                        Security Question&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:DropDownList ID="drpQuestion" ValidationGroup="GP1" runat="server" Width="350"
                                            Font-Names="tahoma" Font-Size="X-Small" Font-Bold="true" ForeColor="#3B3B3B">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator CssClass="Error" ValidationGroup="GP1" ID="reqQuestion"
                                            runat="server" ErrorMessage="Select Security Question" Display="Dynamic" ControlToValidate="drpQuestion"
                                            InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Answer&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtAnswer" ValidationGroup="GP1" CssClass="textEntry1" MaxLength="50"
                                            runat="server"> </asp:TextBox>
                                        <asp:RequiredFieldValidator ValidationGroup="GP1" ID="RequiredFieldValidator2" runat="server"
                                            ControlToValidate="txtAnswer" ErrorMessage="Security Answer is Required" Display="Dynamic"
                                            CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold; text-align: left; padding-left: 5px;">
                                        Please enter the character visible
                                        <br />
                                        in the box below&nbsp;<font size="1" color="red">*</font>
                                    </td>
                                    <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txt_Captcha" CssClass="textEntry1" ValidationGroup="GP1" runat="server"
                                            ToolTip="Please enter here the numbers visible in the image below"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RFV_Captcha" runat="server" ControlToValidate="txt_Captcha"
                                            ErrorMessage="Please Enter the charcters visible in the box below" Display="Dynamic"
                                            ValidationGroup="GP1" CssClass="Error"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        &nbsp;
                                    </td>
                                    <td align="left" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <img id="chapthca" runat="server" alt="Captcha" src="~/AO/JpegImage.aspx" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" class="bold" colspan="2" style="border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0; color: Black; padding-left: 5px">
                                        <asp:CheckBox runat="server" ID="chk_TC" ToolTip="Check if you agree to FSSAI's terms & conditions to use this account."
                                            AutoPostBack="false" OnCheckedChanged="chk_TC_CheckedChanged" />&nbsp;I AGREE
                                        TO WCCB's
                                        <asp:HyperLink runat="server" ID="lnk_TC" NavigateUrl="~/Terms.aspx" Target="_blank"
                                            ToolTip="Click to see FSSAI's terms and conditions" Text="TERMS & CONDITIONS"></asp:HyperLink>
                                        &nbsp;TO USE THIS ACCOUNT.
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                              
                                        <asp:Button ID="Btn_login" ValidationGroup="GP1" runat="server" Text="Go To The Login Page"
                                            CssClass="button" Visible="false" OnClick="Btn_login_Click" CausesValidation="false" />
                                        <asp:Button ID="btnSubmit" ValidationGroup="GP1" runat="server" Text="Submit" CssClass="button"
                                            OnClick="btnSubmit_Click1" OnClientClick="return SubmitsEncry();"/>
                                        <asp:Button Text="Cancel" runat="server" ID="btnCancel" CssClass="button" OnClick="btnCancel_Click1"/>
                                    </td>
                                </tr>
                            </table>
                            <%--   </ContentTemplate>
                    </asp:UpdatePanel>--%>
                            <div align="center" style="width: 100%;">
                                <div align="center" runat="server" id="ER4" visible="false" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; font-family: Tahoma; width: 95%; font-size: smaller;
                                    font-weight: bold; color: #CC0066;">
                                    <asp:Label runat="server" ID="lbl_ER4"></asp:Label>
                                </div>
                            </div>
                        </fieldset>
                     <%--   <hr />--%>
                    </td>
                </tr>
            </table>
                    </td>
                </tr>
            </table>
     </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
              <asp:PostBackTrigger ControlID="BtnAttached" />
              <asp:PostBackTrigger ControlID="BtnAttachedID" />
        </Triggers>
    </asp:UpdatePanel>
     </div>
   <div id="SC_DIV" visible="false" runat="server" align="center" style="width: 100%; padding-top: 100px; padding-bottom: 100px;">
        <div align="center"   style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 35px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label><br />
            <br />
            <asp:Button ID="Button1" ValidationGroup="GP1" runat="server" Text="Go To The Login Page"
                CssClass="button" Visible="true" OnClick="Btn_login_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>

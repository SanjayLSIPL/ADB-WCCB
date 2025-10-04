<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocumentList.aspx.cs" Inherits="CHA_DocumentList"
    Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Document List</title>
    <link href="../CSS/Site.css" rel="Stylesheet" />

    <script type="text/javascript">

        /*
        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;

            if (IsChecked) {

                spanChk.parentElement.parentElement.style.backgroundColor = '#228b22';

                spanChk.parentElement.parentElement.style.color = '#FFFFFF';

            }
        else {


                spanChk.parentElement.parentElement.style.backgroundColor = '';

            }

            var CurrentRdbID = spanChk.id;

            var Chk = spanChk;

            Parent = document.getElementById("<%=gridListofDoc.ClientID%>");

            var items = Parent.getElementsByTagName('input');

            for (i = 0; i < items.length; i++) {

                if (items[i].id != CurrentRdbID && items[i].type == "checkbox") {

                    if (items[i].checked) {

                        items[i].checked = false;

                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
        }

                }

            }

        }*/

        function GetAlert() {

            var val = confirm('Are you sure you want to delete');
            if (val == true) {
                return;

            }

            else {

                return false;

            }


        }
    
    </script>

</head>
<body onunload="window.opener.location.reload(true);">
    <form id="form1" runat="server">
    <div>
        <asp:Image ID="imgHeader" runat="server" Width="605px" ImageUrl="~/Images/fssai_header.gif" />
    </div>
    <div>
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
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Document Name" DataField="DocName" />
                <asp:BoundField HeaderText="Uploaded On" DataField="uploadOn" />
                <asp:TemplateField HeaderText="Action">
                    <ItemStyle HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:HyperLink ID="hypView" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view the document"
                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View" NavigateUrl='<%# Eval("documentPath")%>'></asp:HyperLink>
                        ||<asp:LinkButton ID="linkAttach" runat="server" Text="Attach" Font-Size="X-Small"
                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" ToolTip="Click here to attach the document"
                            OnClick="linkAttach_Click"></asp:LinkButton><asp:LinkButton ID="linkRemove" runat="server"
                                Text="Remove" Font-Size="X-Small" Visible="false" Font-Names="tahoma" ForeColor="#3B5998"
                                OnClick="linkRemove_Click" Font-Bold="True" OnClientClick="javascript:return GetAlert()"
                                ToolTip="Click here to Remove the Document"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    </form>
</body>
</html>

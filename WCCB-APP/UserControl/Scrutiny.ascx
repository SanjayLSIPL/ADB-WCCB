<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Scrutiny.ascx.cs" Inherits="UserControl_Scrutiny" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />

<script type='text/javascript'>
    function isNumberKey(evt) {
        var charCode = (evt.which) ? evt.which : event.keyCode
        if (charCode > 31 && (charCode < 48 || charCode > 57))
            return false;
        return true;
    }  
</script>

<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:Panel runat="server" ID="pnl">
                <asp:GridView Width="100%" AutoGenerateColumns="False" CssClass="mGrid1" runat="server"
                    ID="grd_Scrutiny" OnRowDataBound="grd_Scrutiny_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Sr" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product(s)">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Products" Text='<%#Bind("PRD")%>' runat="server"></asp:Label>
                                <asp:HiddenField runat="server" ID="hdn_CID" Value='<%#Bind("CNTRIDS")%>' />
                                <asp:HiddenField runat="server" ID="hdn_ITM" Value='<%#Bind("ITM")%>' />
                                 <asp:HiddenField runat="server" ID="hdn_HS" Value='<%#Bind("HS")%>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="25%" />
                            <ItemStyle HorizontalAlign="Left" Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Scrutiny Status">
                            <ItemTemplate>
                                <asp:DropDownList Width="100%" AutoPostBack="true" Font-Bold="true" Font-Names="tahoma" Font-Size="X-Small"
                                    runat="server" ID="drp_Scrutiny" OnSelectedIndexChanged="drp_Scrutiny_IndexChanged">
                                    <asp:ListItem Selected="True" Value="0" Text="-Select-"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Accept"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Resubmit"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Reject"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:Label ID="lblStatusErrErr" runat="server" ForeColor="Red" Text="Select Status"
                                    Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Is Sampling Required">
                            <ItemTemplate>
                                <asp:RadioButtonList Width="100%" Font-Bold="true" Enabled="false" Font-Names="tahoma"
                                    Font-Size="Small" runat="server" ID="rbtn_ScrutinyReq" RepeatDirection="Horizontal">
                                    <asp:ListItem Selected="True" Value="0" Text=" No"></asp:ListItem>
                                    <asp:ListItem Value="1" Text=" Yes"></asp:ListItem>
                                </asp:RadioButtonList>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Number Of Samples">
                            <ItemTemplate>
                                <asp:TextBox runat="server" Width="50px" onkeypress="return isNumberKey(event)" Height="35px" ID="txt_NumSample"></asp:TextBox>
                                <br />
                                <asp:Label ID="lblSamErr" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remarks">
                            <ItemTemplate>
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="98%" Height="35px" TextMode="MultiLine"></asp:TextBox><br />
                                <asp:Label ID="lblRemarkErr" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="25%" />
                            <ItemStyle HorizontalAlign="Center" Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Containers To Be Grounded">
                            <ItemTemplate>
                                <asp:HiddenField ID="lbl_Containers" Value='<%#Bind("CNTRIDS")%>' runat="server">
                                </asp:HiddenField>
                                <asp:ListBox runat="server" Widt="98%" ID="lst_CNTRG"></asp:ListBox>
                                <asp:Label ID="lblContErr" runat="server" ForeColor="Red" Text="Select Containers"
                                    Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="16%" />
                            <ItemStyle HorizontalAlign="Center" Width="16%" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </td>
    </tr>
    <tr>
        <td align="center">
            <div align="center" style="width: 100%;">
                <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                    font-weight: bold; color: #CC0066;">
                    <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                </div>
            </div>
            <asp:Button runat="server" ID="btn_Submit" Width="140px" CssClass="button" Text="Submit Application"
                OnClick="btn_Submit_Click" />&nbsp;&nbsp;
            <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" 
                Text="Cancel" onclick="btn_Cancel_Click" />
        </td>
    </tr>
</table>

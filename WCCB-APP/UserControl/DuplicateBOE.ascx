<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DuplicateBOE.ascx.cs" Inherits="UserControl_DuplicateBOE" %>

<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
 <script type="text/javascript" src="../JS/jquery-1.6.min.js"></script>
<script type="text/javascript">
    function BindControlEvents() {
        $('[Id$=LnlDblctBoe]').click(function () {
            debugger;
            var checkvalue;
            var counterval = '';
            if ($('[Id$=CkbFlag]').is(':checked')) {
                checkvalue = '1';
            }
            else {
                checkvalue = '0';
            }
            var CID = $('.CID').text();//$('[Id$=lbl_CID]').text();
            var IGM = $('.IGM').text();
            var PortE = $('.PortE').text();
            var Boe = $('.Boe').text();
            var BoeD = $('.BoeD').text();
            var request = $.ajax({
                url: "../Handler/Handler.ashx",
                type: "Post",
                data: { CONS: CID, BOENO: Boe, BOEDATE: BoeD, IGMNO: IGM, PORTID: PortE, DuplicateBOE: checkvalue },
                datatype: "json",
                success: function (data) {
                    counterval = data;
                },
                error: function () {
                    alert("Error loading data! Please try again.");
                }

            });
            request.done(function (msg) {
                debugger;
                if (msg.length > 0) {
                    var NotInsert = msg;
                    if (NotInsert == '2')
                    {
                        alert('Bill of entry is already allowed.')
                        $('[Id$=LnlDblctBoe]').prop('clicked', false);
                    }
                    else
                    {
                        alert('Save successfully');
                    }
                }
                else {
                    alert('Duplicate BOE is not save Please try again.');
                }
            });

        });
    }
        
    $(document).ready(function () {
        BindControlEvents();
    });
    var prm = Sys.WebForms.PageRequestManager.getInstance();

    prm.add_endRequest(function () {
        BindControlEvents();
    });
</script>

<table id="tblMain" runat="server" width="100%" align="center" border="0">
    <%--<tr>
        <td align="left">
            <center>
                <legend>Custom House Agent (CHA) Detail(s)</legend>
            </center>
        </td>
    </tr>--%>
     <script type="text/javascript">
         Sys.Application.add_load(BindEvents);
     </script>
   
    <tr>
        <td style="width: 100%;">
            <%-- <asp:Panel runat="server" ID="pnl">
                <fieldset runat="server" id="Fieldset2" class="login">
                    <legend>Consignment Details</legend>--%>
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;Consignment ID
                    </td>
                    <td align="left" style="border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;
                        <asp:Label runat="server" ID="lbl_CID" CssClass="CID"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;IGM Number
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                        <asp:Label runat="server" ID="lbl_IGM" CssClass="IGM" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;Port Of Entry
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                        <asp:Label runat="server" ID="lbl_PortE" CssClass="PortE"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;Is Dead
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0;">&nbsp;
                        <asp:Label runat="server" ID="lbl_IsDead" CssClass="IsDead"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;Bill Of Entry Number
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                        <asp:Label runat="server" ID="lbl_Boe" CssClass="Boe"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;Bill Of Entry Date
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0;">&nbsp;
                        <asp:Label runat="server" ID="lbl_BoeD" CssClass="BoeD"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;" colspan="4">
                        Make as In-Active <asp:CheckBox ID="CkbFlag" runat="server" />
                    </td>
                </tr>
                </table>
            <%-- </fieldset>
            </asp:Panel>--%>
        </td>
    </tr>
     <tr>
        <td colspan="3" class="bold" style="width: 25%; border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;" align="center">
           <asp:LinkButton ID="LnlDblctBoe" runat="server" Text="Allow Duplicate BOE" ToolTip="Allow Duplicate BOE" Width="150px" Font-Bold="True"></asp:LinkButton>

        </td>
    </tr>
    
</table>
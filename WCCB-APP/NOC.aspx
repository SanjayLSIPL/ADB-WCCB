<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="NOC.aspx.cs" Inherits="HQ_NOC" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("tbl_1");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }        
    </script>

    <script src="../JS/JScript.js" type="text/javascript"></script>
    
   <style type="text/css" media="print">
    * { display: none; }
   </style>

    <style type="text/css">
        .mGrid2
        {
            width: 100%;
            background-color: #fff;
            margin: 2px 0 5px 0;
            border: solid 1px #525252;
            border-collapse: collapse;
        }
        .mGrid2 td
        {
            padding: 0px;
            border: solid 1px #c1c1c1;
            color: #404040;
            font-family: Tahoma;
            font-weight: bold;
            font-size: x-small;
        }
        .mGrid2 th
        {
            padding: 1px 0px;
            color: #fff;
            background: #3B5998 url(../Imagess/grd_head.png) repeat-x top;
            border-left: solid 1px #525252;
            font-size: 0.9em;
        }
        .mGrid2 .alt
        {
            background: #3B5998 url(../Imagess/grd_alt.png) repeat-x top;
        }
        .mGrid2 .pgr
        {
            background: #3B5998 url(../Imagess/grd_pgr.png) repeat-x top;
        }
        .mGrid2 .pgr table
        {
            margin: 2px 0;
        }
        .mGrid2 .pgr td
        {
            border-width: 0;
            padding: 0 2px;
            border-left: solid 1px #666;
            font-weight: bold;
            color: #fff;
            line-height: 5px;
        }
        .mGrid2 .pgr a
        {
            color: #fff;
            text-decoration: none;
        }
        .mGrid2 .pgr a:hover
        {
            color: #C1CDCD;
            text-decoration: none;
        }
        table.imagetable
        {
            color: #333333;
            border-width: 1px;
            border-color: #999999;
            border-collapse: collapse;
        }
        table.imagetable th
        {
            border-width: 1px;
            padding: 8px;
            border-style: solid;
            border-color: #999999;
        }
        table.imagetable td
        {
            border-width: 1px;
            padding: 8px;
            border-style: solid;
            border-color: #999999;
        }

       

    </style>
    <div style="background-image:url('../images/watermarkupd.png');background-repeat:no-repeat;background-position:center;" >
        


   
    <table width="100%" >
        <tr>
            <td>
                <div id="printarea">
                    <table width="100%" align="center">
                        <tr>
                            <td align="center" style="width: 100%">
                                <asp:Image runat="server" ID="img_head" ImageUrl="~/Images/NOCH.jpg" /><br />
                                <br />
                                <hr />
                            </td>
                        </tr>
                    </table>
                    <table style="margin-top: 20px" width="100%" align="center">
                        <tr>
                            <td align="center" style="width: 100%; background-color: #3B5998; color: #E5E5E5;">
                                NO OBJECTION CERTIFICATE
                            </td>
                        </tr>
                    </table>
                    <table width="100%" align="center">
                        <tr>
                            <td>
                                <fieldset>
                                    <legend>Commodity Importer Detail(s)</legend>
                                    <table class="imagetable" width="100%">
                                        <tr>
                                            <td style="width: 25%; font-weight: bold">
                                                Vessel Name
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_VesselName"></asp:Label>
                                            </td>
                                            <td style="width: 25%; font-weight: bold">
                                                CHA Name
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_ChaName"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 25%; font-weight: bold">
                                                Importer IE Code
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_IECode"></asp:Label>
                                            </td>
                                            <td style="width: 25%; font-weight: bold">
                                                Importer Name
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_ImporterName"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 25%; font-weight: bold">
                                                Consignment Number
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_AppNo"></asp:Label>
                                            </td>
                                            <td style="width: 25%; font-weight: bold">
                                                Application Date
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_AppDT"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 25%; font-weight: bold">
                                                Bill of Entry
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_BOE"></asp:Label>
                                            </td>
                                            <td style="width: 25%; font-weight: bold">
                                                Bill of Entry Date
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label runat="server" ID="lbl_BOEDate"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 25%; font-weight: bold">
                                                Import Type
                                            </td>
                                            <td style="width: 25%;">
                                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                                            </td>
                                            <td colspan="2" style="width: 50%; font-weight: bold">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4" >
                                                <div  Style="z-index:0000; ">
                                                <asp:GridView ID="gvDetails" Width="100%"  runat="server" AutoGenerateColumns="false" Style="z-index: 1; ">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Product(s)" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%"
                                                            ItemStyle-Width="10%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="Description" DataField="ConsDesc" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Font-Size="Small" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%"
                                                            ItemStyle-Width="15%" HeaderStyle-Height="10px" />
                                                    </Columns>
                                                </asp:GridView>
                                                    </div>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                    <table width="100%" align="center" >
                        <tr>
                            <td>
                                <fieldset >
                                    <legend>No Objection Confirmation</legend>
                                    <table >
                                        <tr align="left" id="WithSample" runat="server">
                                            <td style="padding-left: 5px;">
                                                <p>
                                                    The above mentioned food consignment was sampled under sample no(s) : <strong>
                                                        <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> &nbsp;by Authorised
                                                    Officer of FSSAI.</p>
                                                <p>
                                                    The Sample (s) was/were analysed by&nbsp; <strong>
                                                        <%--<asp:Label runat="server" ID="lbl_LabName"></asp:Label>--%>NABL Accredited Laboratory</strong>&nbsp;,
                                                    and the report(s) was/were received by this organization on : <strong>
                                                        <asp:Label runat="server" ID="lbl_ReportDate"></asp:Label></strong></p>
                                                <p>
                                                    This office has No Objection if this consignment is released from this port as the
                                                    result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                                    under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                                </p>
                                                <p>
                                                    This is for your information and necessary action please.</p>
                                                <p>
                                                    &nbsp;</p>
                                                <p align="left" style="padding-right: 15px;">
                                                </p>
                                                <p align="right" style="padding-right: 15px;">
                                                </p>
                                            </td>
                                        </tr>
                                        <tr id="WithOutSample" runat="server">
                                            <td>
                                                <table width="100%" cellpadding="5px" cellspacing="0">
                                                    <tr align="left">
                                                        <td style="padding-left: 5px;">
                                                            <p>
                                                                This office has No Objection if this consignment is released from this port to the
                                                                specifications prescribed under the Food Safety and Standards Act,2006 and Regulations
                                                                made thereunder.
                                                            </p>
                                                            <br />
                                                            <p>
                                                                This is for your information and necessary action please.</p>
                                                            <br />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                    <table width="100%" align="center" id="TB_Remarks" visible="false">
                        <tr>
                            <td align="left">
                                <fieldset>
                                    <legend>Remarks</legend>
                                    <table width="100%" cellpadding="5px" cellspacing="0">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbl_Remark" runat="server"></asp:Label>
                                                <br />
                                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%"  style="display:none;">
                                    <tr>
                                        <td style="width: 30%" valign="bottom">
                                        </td>
                                        <td style="width: 40%" rowspan="2" valign="bottom" align="center">
                                            Stamp of Organisation
                                        </td>
                                        <td style="width: 30%" align="right">
                                            <%--   Name of authorised officer--%>
                                            <strong>
                                                <asp:Label runat="server" ID="lbl_AOName" style="display:none;"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr >
                                        <td valign="bottom">
                                            Date : <strong>
                                                <asp:Label runat="server" ID="lbl_CurrentDT"></asp:Label></strong><br />
                                            <br />
                                            Place of Issue :- <strong>
                                                <asp:Label runat="server" ID="lblPort"></asp:Label></strong>
                                        </td>
                                        <td align="right" style="display:none;">
                                           
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
                <table width="100%">
                    <tr>
                        <td style="width: 100%;" align="right">
                            <center>
                                <asp:LinkButton runat="server" ID="LinkButton1" Text="Print" Font-Size="10pt" Font-Names="tahoma"
                                    ForeColor="#3B5998" Font-Bold="True"  OnClientClick="javascript:displayHTML(printarea.innerHTML);"></asp:LinkButton>
<%--                                <asp:LinkButton runat="server" ID="lnk_print" Text="Print" OnClientClick="javascript:displayHTML(printarea.innerHTML);"
                                    Font-Size="10pt" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"; ></asp:LinkButton>--%>
                               <%-- <asp:LinkButton runat="server" ID="lnk_back" Text="Back" Font-Size="10pt" Font-Names="tahoma"
                                    ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_back_Click"></asp:LinkButton>--%>
                                <%--<a href="javascript:void(0);" onclick="javascript:displayHTML(printarea.innerHTML)">
                                    <img src="../Images/print1.jpg" width="90px" height="35px" style="border: 0" alt="Big Boat" /></a>--%>
                                <%--<asp:ImageButton runat="server" ToolTip="Click to go back" ID="btn_back" Width="90px"
                                    Height="35px" ImageUrl="~/Images/back.jpg" OnClick="btn_back_Click" />--%>
                                  
</center>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
        </div>
</asp:Content>

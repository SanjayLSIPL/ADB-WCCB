<%@ Page Title="" Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true" CodeFile="Result_scoreCard.aspx.cs" Inherits="AO_Result_scoreCard" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

 <table  width="100%">
<tr >
                <td bgcolor="#cccccc" align="center" valign="middle"  class="dtbl" style="width: 100%;color:white;font-weight:bold">
                   <asp:Label ID="lblScore"  runat="server" 
                       >FOOD PRIORITIZATION SCORE CARD</asp:Label>
                    </td>
                    </tr>
                    <tr><td>
                    <table width="100%">
                    <tr><td align="left">&nbsp;&nbsp;Consignment Id</td>
                    <td align="left">
                        <asp:Label ID="lblConsId" runat="server" Text="Label"></asp:Label></td><td align="left">Importer Name</td>
                        <td align="left">
                            <asp:Label ID="lblImporter" runat="server" Text="Label"></asp:Label></td></tr>
                    <tr><td align="left">&nbsp;&nbsp;Sourced From</td><td align="left">
                        <asp:Label ID="lblSrcCntry" runat="server" Text="Label"></asp:Label></td><td align="left">IE Code</td><td align="left"><asp:Label ID="lblIecode" runat="server"></asp:Label></td></tr>
                    <tr><td align="left">&nbsp;&nbsp;Date of Application</td><td align="left">
                        <asp:Label ID="lblAppliedOn" runat="server"></asp:Label></td><td></td><td align="left">&nbsp;</td></tr>
                    </table></td></tr>

       <tr >
                <td  style="border-color: #CCCCCC; width: 100%; border-width: 1px; vertical-align: top; border-right-style: solid;
                    border-bottom-style: solid; border-left-style: solid;">
                    <%--  <asp:Panel Style="overflow: auto; margin-top: 0;" Width="100%" Height="800px" ScrollBars="Vertical"
                        runat="server" ID="pnl">--%>
                    <asp:GridView Width="100%" CssClass="mGrid1 tbg" PagerStyle-CssClass="pgr" 
                         ForeColor="Black"
                        Font-Bold="false" AllowPaging="True" PageSize="5" EmptyDataText="No Data..."
                        AutoGenerateColumns="False" runat="server" ID="grd_NewCon" 
                        onrowdatabound="grd_NewCon_RowDataBound" 
                        onprerender="grd_NewCon_PreRender"  >
                        <PagerSettings FirstPageText="First" LastPageText="Last" Position="Bottom" />
                        <Columns>
                            <asp:TemplateField HeaderText="SR NO"  HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                              <asp:BoundField DataField="HScode"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    HeaderText="HSCode">
                                    <headerstyle horizontalalign="Center" />
                                    <itemstyle horizontalalign="Center" />
                                    </asp:BoundField>
                                    
                                    <asp:BoundField DataField="Description"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    HeaderText="Description">
                                    <headerstyle horizontalalign="Center" />
                                    <itemstyle horizontalalign="Left" />
                                    </asp:BoundField>
                          
                         <%--   <asp:BoundField DataField="RiskFoodItem" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Risk Food Item">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>--%>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Risk Food Item"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblriskfood" runat="server" Text='<%#Eval("RiskFoodItem")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                           <%-- <asp:BoundField DataField="TemperatureControled" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                                HeaderText="Temperature Controled">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>--%>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Temperature Controled"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbltempcontrol" runat="server" Text='<%#Eval("TemperatureControled")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%--<asp:BoundField DataField="BiologicalHazard" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Biologocal Hazard ">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>--%>
                             <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Biologocal Hazard"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblbiologicalhzrd" runat="server" Text='<%#Eval("BiologicalHazard")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        <%--    <asp:BoundField DataField="ComsumptionFrequency" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                                HeaderText="Comsumption Frequency">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>--%>

                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Comsumption Frequency"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblconsumptionfrequnc" runat="server" Text='<%#Eval("ComsumptionFrequency")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food/Importer/Port(India)"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPortIndia" runat="server" Text='<%#Eval("SamePort_InIndia")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food item (Other Imprter)"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblSameOtherimporter" runat="server" Text='<%#Eval("CurrentFoodItemsame/OtherImporter")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Importer for current food(Test Result)"   HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Currentimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Other importer for current food(source Country)"   HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Otherimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>  


                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Prohibited Alert"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProhibited" runat="server" Text='<%#Eval("PhohibitedAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Inspection Alert"  HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblInspection" runat="server" Text='<%#Eval("InspectionAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField> 
                            </Columns>                          
                       
                    </asp:GridView>
                    <%--</asp:Panel>--%>
                    <asp:Panel ID="PanelModal" runat="server" Style="cursor: move; background-color: #DDDDDD;
                        border: solid 1px Gray; color: Black; display: none; overflow: auto;">
                        <table class="label" style="padding: 5px;">
                            <tr>
                                <td>
                                    <center>
                                        <b style="font-size: small">
                                            <asp:Label ID="lbldescription" runat="server"></asp:Label></b>
                                    </center>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <center>
                                        <asp:Label ID="lblmessage" runat="server" Text=""></asp:Label>
                                    </center>
                                </td>
                            </tr>
                            

                        </table>
                    </asp:Panel>
                    <%--   <cc2:ModalPopupExtender ID="MP_Detail" runat="server" TargetControlID="PanelModal"
                        PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                        BackgroundCssClass="modalBackground" Drag="false">
                    </cc2:ModalPopupExtender>--%>
                </td>
            </tr>
            <tr style="border-right-style: solid;
                    border-bottom-style: solid; border-left-style: solid;">
            <td >
            <table cellspacing="0" cellpadding="0" border="1" style="border-color:Black;"  width="100%"><tr>
            <td width="300"></td> <td width="300" align="left"><b>Description</b><td width="300" align="left"><b>Possible Values</b></td>
            </tr>
            <tr><td width="300"><B>IRM</B></td><td colspan="2">
            <table cellspacing="5" cellpadding="5" width="100%" border="1"><tr>
                <td align="left" width="50%">Indicate whether the food 
                item lies under the food category or not.</td>
                <td align="left">R- RISK FOOD ITEM<br />
                        N- NORMAL FOOD ITEM</td></tr><tr><td align="left">Indicate whether the food 
                    item lies under the the temperature cotroled category or not.</td><td align="left">Z- TEMPERATURE CONTROLED FOOD ITEM<br />
                            N- NOT TEMPERATURE CONTROLED FOOD ITEM</td></tr><tr>
                    <td align="left">
                    Indicate food item falls under the biological hazards or not(Possibility of food 
                    item failling a Biological Test)</td>
                    <td align="left">
                            Y- YES<br />
                            N- NO</td></tr><tr><td align="left">Indicate the cumsuption 
                    frequency of the food item.</td><td align="left">H- HIGH<br />
                            M- MEDIUM<br />
                            L- LOW</td></tr></table></td>
                   
                    </tr>

                      <tr><td width="300" style="height: 144px"><B>FREQUENCY</B></td><td  colspan="2"><table cellspacing="5" cellpadding="5" border="1"><tr>
                <td align="left" width="50%">Indicate Nth consignment imported by current 
                    importer for current food item at current port location (Indicate Nth 
                    consignment imported by current importer for current food item in India) <b>in last 
                    6 month</b></td>
                <td style="height: 13px" align="left">1(1) Indicates this is the first consigment of the 
                        importer importing the food item in current location and also first cosignment 
                        being imported into&nbsp; India&nbsp; for the first time.</td></tr><tr><td align="left">
                              Indicate Nth consignment imported by current importer for current food item from 
                              current export country in India (Indicate Nth consignment including other 
                              importers for current food item from current export country in India) <b>in last 
                    6 month.</b></td><td align="left">
                            1(1) Indicates this is the first consigment of the importer importing the food 
                            item from the export country and is the first consignment being imported from 
                            the exported country for the first time.</td></tr></table></td>
                   
                    </tr>

                     <tr><td width="300"><B>CRM</B></td><td colspan="2"><table cellspacing="5" cellpadding="5" border="1"><tr>
                <td width="50%" align="left">Indicate no. of consignment fails for current 
                    importer for current food item across INDIA from current export country <b>in last 
                    6 month</b>.</td>
                <td style="height: 13px" align="left">0- No Failures for last six months.</td></tr><tr>
                         <td align="left" style="width: 400px">
                              Indicate no. of consignment fails for other importers for current food item 
                              across INDIA from current export country <b>in last 6 month</b>.</td><td align="left">
                            0- No Failures for last six months.</td></tr></table></td>
                    
                    </tr>

                    <tr><td width="300"><B>ALERT</B></td><td colspan="2">
                    <table width="100%" cellspacing="10" cellpadding="5" border="1"><tr>
                    <td align="left" width="50%" style="height: 125px">PROHIBITED</td>
                        <td align="left" width="50%" style="height: 125px">
                            0- NOT PROHIBITED<br />
                            1- PROHIBITED PRODUCT<br />
                            2- PROHIBITED COUNTRY<br />
                            3- PRODUCT PROHIBITED FOR CURRENT COUNTRY<BR />
                            4- PROHIBITED PRODUCT AND PROHIBITED COUNTRY</td>
                        </tr><tr><td align="left">
                              INSPECTION MANADATORY</td>
                            <td align="left">
                                0- NO INSPECTION REQUIRED<br />
                                1- INSPECTION REQUIRED FOR CURRENT FOOD ITEM<br />
                                2- INSPECTION REQUIRED FOR CURRENT COUNTRY<br />
                                3- INSPECTION REQUIRED FOR CURRENT FOOD ITEM FROM CURRENT COUNTRY.</td>
                        </tr></table></td>
                   
                    </tr>
            
            
            </table>
           <%-- <a href="javascript:history.go(-1);" >back</a>--%>
            </td>
            </tr>
            

</table>
</asp:Content>


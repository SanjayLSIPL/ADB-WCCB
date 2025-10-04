/* Javascript Functions used for Update_VI.aspx page---Altaf Khan Dated: 27.12.2012 */


function HideAll() {
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    //var row_SamplingD1 = document.getElementById("row_SamplingD1");
    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    var Tr1 = document.getElementById("Tr1");
    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");
    var productCheckList = document.getElementById("TrProductDtls");
    //var tbl_New = document.getElementById("ctl00_ContentMainINSIDE_tbl_New");
    //var Maunual_Div = document.getElementById("ctl00_ContentMainINSIDE_Maunual_Div");

    var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
    var trListDtl = document.getElementById("trListDisc");
    //    tbl_New.style.display = 'none';
    //    Maunual_Div.style.display = 'none';

    row_SamplingD.style.display = 'none';
    //row_SamplingD1.style.display = 'none';
    row_CFSNOTVisted.style.display = 'none';
    row_SMPLNOT_Col.style.display = 'none';
    Tr1.style.display = 'none';
    //TextRect.style.display = 'none';
    TextAll.style.display = 'none';
    productCheckList.style.display = 'none';
    trListDtl.style.display = 'none';
    tr_SubmitVI.style.display = 'none';//
   


    //-------Temp Task----Start   
    //var Labradio_On = document.getElementById("ctl00_ContentMainINSIDE_Labradio_On");
    //Labradio_On.style.display = 'none';
    // Temp Task End
}


function HidePanel() {
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    //var row_SamplingD1 = document.getElementById("row_SamplingD1");
    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    var Tr1 = document.getElementById("Tr1");
    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");
    var productCheckList = document.getElementById("TrProductDtls");
    //var tbl_New = document.getElementById("ctl00_ContentMainINSIDE_tbl_New");
    //var Maunual_Div = document.getElementById("ctl00_ContentMainINSIDE_Maunual_Div");

    var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
    var trListDtl = document.getElementById("trListDisc");
    //    tbl_New.style.display = 'none';
    //    Maunual_Div.style.display = 'none';

    row_SamplingD.style.display = 'none';
    //row_SamplingD1.style.display = 'none';
    row_CFSNOTVisted.style.display = 'none';
    row_SMPLNOT_Col.style.display = 'none';
    Tr1.style.display = 'none';
    //TextRect.style.display = 'none';
    //TextAll.style.display = 'none';
    //productCheckList.style.display = 'none';
    trListDtl.style.display = 'none';
    //tr_SubmitVI.style.display = 'none';
    document.getElementById("ctl00_ContentMainINSIDE_row_CFSVisitedYN").style.display = 'none';


    //-------Temp Task----Start   
    //var Labradio_On = document.getElementById("ctl00_ContentMainINSIDE_Labradio_On");
    //Labradio_On.style.display = 'none';
    // Temp Task End
}


function check1Y() {
    var CFSVisitedY = document.getElementById("CFSVisitedY");
    var CFSVisitedN = document.getElementById("CFSVisitedN");
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var SamplingY = document.getElementById("SamplingY");
    var SamplingN = document.getElementById("SamplingN");

    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    var Tr1 = document.getElementById("Tr1");

    var CFSNVY = document.getElementById("ctl00_ContentMainINSIDE_CFSNVY");
    CFSNVY.value = CFSVisitedY.value;

    if (CFSVisitedY.checked == true && CFSVisitedY.value == 'Y') {
        row_SamplingD.style.display = 'block';
        row_CFSNOTVisted.style.display = 'none';
        row_SMPLNOT_Col.style.display = 'none';
        Tr1.style.display = 'none';
        SamplingY.checked = false;
        SamplingN.checked = false;
    }
}

function check1N() {
    var CFSVisitedY = document.getElementById("CFSVisitedY");
    var CFSVisitedN = document.getElementById("CFSVisitedN");
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    //var row_SamplingD1 = document.getElementById("row_SamplingD1");
    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    var Tr1 = document.getElementById("Tr1");

    var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");


    var SamplingY = document.getElementById("SamplingY");
    var SamplingN = document.getElementById("SamplingN");

    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");
    var productCheckList = document.getElementById("TrProductDtls");
    var CFSNVN = document.getElementById("ctl00_ContentMainINSIDE_CFSNVN");
    CFSNVN.value = CFSVisitedN.value;
    var trDiscList = document.getElementById("trListDisc");
    if (CFSVisitedN.checked == true && CFSVisitedN.value == 'N') {
        row_SamplingD.style.display = 'none';
        //row_SamplingD1.style.display = 'none';
        row_SMPLNOT_Col.style.display = 'none';
        Tr1.style.display = 'none';
        row_CFSNOTVisted.style.display = 'block';

        //TextRect.style.display = 'none';
        TextAll.style.display = 'none';
        productCheckList.style.display = 'none';
        trDiscList.style.display = 'none';
        SamplingY.checked = false;
        SamplingN.checked = false;

        //-------Temp Task----Start
        var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
        tr_SubmitVI.style.display = 'none';
        // Temp Task End
    }
}



function check2Y() {
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    var SamplingY = document.getElementById("SamplingY");
    //var SampleCollectedY = document.getElementById("SampleCollectedY");
    //var SampleCollectedN = document.getElementById("SampleCollectedN");
    //var row_SamplingD1 = document.getElementById("row_SamplingD1");

    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    var Tr1 = document.getElementById("Tr1");

    if (SamplingY.checked == true && SamplingY.value == 'Y') {
        //row_SamplingD1.style.display = 'block';
        row_CFSNOTVisted.style.display = 'none';
        row_SMPLNOT_Col.style.display = 'none';
        Tr1.style.display = 'none';
        //SampleCollectedY.checked = false;
        // SampleCollectedN.checked = false;
    }
}

function check2N() {
    var row_SamplingD = document.getElementById("ctl00_ContentMainINSIDE_row_SamplingD");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");    
    //var SampleCollectedY = document.getElementById("SampleCollectedY");
    //var SampleCollectedN = document.getElementById("SampleCollectedN");
    var SamplingN = document.getElementById("SamplingN");
    var Tr1 = document.getElementById("Tr1");

    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");
    var productCheckList = document.getElementById("TrProductDtls");
    var trDiscList = document.getElementById("trListDisc");
    if (SamplingN.checked == true && SamplingN.value == 'N') {
        //row_SamplingD1.style.display = 'none';
        Tr1.style.display = 'none';
        row_SMPLNOT_Col.style.display = 'block';

        //TextRect.style.display = 'none';
        TextAll.style.display = 'none';
        productCheckList.style.display = 'none';
        trDiscList.style.display = 'none';
        //SampleCollectedY.checked = false;
        //SampleCollectedN.checked = false;

        //-------Temp Task----Start
        var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
        tr_SubmitVI.style.display = 'none';
        // Temp Task End
    }
}


function check3Y() {

    //var row_SamplingD1 = document.getElementById("row_SamplingD1");
    //var SampleCollectedY = document.getElementById("SampleCollectedY");
    //var SampleCollectedN = document.getElementById("SampleCollectedN");
    var Tr1 = document.getElementById("Tr1");

    //var tr1_Rej = document.getElementById("tr1_Rej");

    var tr1_NonRect = document.getElementById("tr1_NonRect");
    var tr1_Other = document.getElementById("tr1_Other");

    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");

    //var drp_RectDiscObserved = document.getElementById("ctl00_ContentMainINSIDE_drp_RectDiscObserved");
    //var txt_Disc = document.getElementById("ctl00_ContentMainINSIDE_txt_Disc");
    var trDiscList = document.getElementById("trListDisc");
    //var listDisc1 = document.getElementById("ctl00_ContentMainINSIDE_listDiscrepancy");
    var productCheckList = document.getElementById("TrProductDtls");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");
    row_SMPLNOT_Col.style.display = 'none';
    Tr1.style.display = 'none';
    tr1_NonRect.style.display = 'none';
    tr1_Other.style.display = 'none';

    //TextRect.style.display = 'block';
    //TextAll.style.display = 'block';
    //productCheckList.style.display = 'block';
    $("#TrProductDtls").show();

    $("#TextAll").show();
    //drp_RectDiscObserved.selectedIndex = '0';
    //txt_Disc.style.display = 'none'
    trDiscList.style.display = 'none';
    //listDisc1.style.display = 'none'
    //-------Temp Task----Start

    //var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
    //tr_SubmitVI.style.display = 'block';
    $("#ctl00_ContentMainINSIDE_tr_SubmitVI").show()
    //if (SampleCollectedY.checked == true && SampleCollectedY.value == 'Y') {

    // Temp Task End

    //}
}

function check3N() {
    var SampleCollectedN = document.getElementById("SampleCollectedN");
    var Tr1 = document.getElementById("Tr1");
    var row_CFSNOTVisted = document.getElementById("row_CFSNOTVisted");
    var row_SMPLNOT_Col = document.getElementById("row_SMPLNOT_Col");

    //var TextRect = document.getElementById("TextRect");
    var TextAll = document.getElementById("TextAll");
    var productCheckList = document.getElementById("TrProductDtls");
    var tr1_NonRect = document.getElementById("tr1_NonRect");
    var tr1_Other = document.getElementById("tr1_Other");
    var tr_Rectfiable = document.getElementById("tr_Rectfiable");
    var trDiscList = document.getElementById("trListDisc");
    //var tr1_Rej = document.getElementById("tr1_Rej");
    // var tr1_RejRec = document.getElementById("tr1_RejRec");
    //var drp_RejRecomm = document.getElementById("ctl00_ContentMainINSIDE_drp_RejRecomm");
    var drp_SampleNotCollected = document.getElementById("ctl00_ContentMainINSIDE_drp_SampleNotCollected");

    if (SampleCollectedN.checked == true && SampleCollectedN.value == 'N') {
        row_CFSNOTVisted.style.display = 'none';
        row_SMPLNOT_Col.style.display = 'none';
        Tr1.style.display = 'block';
        //tr1_RejRec.style.display = 'block';
        trDiscList.style.display = 'none';
        //TextRect.style.display = 'none';
        TextAll.style.display = 'none';
        productCheckList.style.display = 'none';
        tr1_NonRect.style.display = 'none';
        tr1_Other.style.display = 'none';
        tr_Rectfiable.style.display = 'none';
        //tr1_Rej.style.display = 'none';

        // drp_RejRecomm.selectedIndex = '0';
        drp_SampleNotCollected.selectedIndex = '0';


        //-------Temp Task----Start
        var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI");
        tr_SubmitVI.style.display = 'none';
        // Temp Task End
    }
}

function displayHideText1(ddl, txtbx) {
    var ddlValue = document.forms[0].elements[ddl];
    var divtext = document.getElementById("ctl00_ContentMainINSIDE_divtext1")
    for (var i = 0; i < ddlValue.length; i++) {
        if (ddlValue[i].selected && ddlValue[i].value == "6") {
            divtext.style.display = 'block';
            document.getElementById(ddl).style.display = 'block';
        }
        else {
            divtext.style.display = 'none';
            document.getElementById(ddl).style.display = 'block';
        }
    }
}

function displayHideText2(ddl1, txtbx1) {
    //var row_SamplingD1 = document.getElementById("row_SamplingD1");
    var Tr1 = document.getElementById("Tr1");
    //var tr1_Rej = document.getElementById("tr1_Rej");

    var tr1_NonRect = document.getElementById("tr1_NonRect");
    var tr1_Other = document.getElementById("tr1_Other");
    var tr_Rectfiable = document.getElementById("tr_Rectfiable");
    //var tr1_RejRec = document.getElementById("tr1_RejRec");

    var ddlValue1 = document.forms[0].elements[ddl1];
    //var divtext2 = document.getElementById("ctl00_ContentMainINSIDE_divtext2")
    for (var i = 0; i < ddlValue1.length; i++) {
        if (ddlValue1[i].selected && ddlValue1[i].value == "4") {
            //tr1_Rej.style.display = 'none';
            tr1_Other.style.display = 'block';
            tr_Rectfiable.style.display = 'none';
            tr1_NonRect.style.display = 'none';
            //tr1_RejRec.style.display = 'block';
            document.getElementById(ddl1).style.display = 'block';
        }
        else if (ddlValue1[i].selected && ddlValue1[i].value == "3") {
            document.getElementById(ddl1).style.display = 'block';
            tr1_NonRect.style.display = 'block';
            tr1_Other.style.display = 'none';
            tr_Rectfiable.style.display = 'none';
            //tr1_Rej.style.display = 'none';
            // tr1_RejRec.style.display = 'block';

        }
        else if (ddlValue1[i].selected && ddlValue1[i].value == "5") {
            document.getElementById(ddl1).style.display = 'block';
            tr1_NonRect.style.display = 'none';
            tr_Rectfiable.style.display = 'block';
            tr1_Other.style.display = 'block';
            //tr1_Rej.style.display = 'none';
            // tr1_RejRec.style.display = 'block';

        }
        else if (ddlValue1[i].selected && ddlValue1[i].value == "1" || ddlValue1[i].value == "2") {
            tr1_Other.style.display = 'none';
            tr1_NonRect.style.display = 'none';
            tr_Rectfiable.style.display = 'none';
            //tr1_Rej.style.display = 'none';
            // divtext2.style.display = 'none';
            //tr1_RejRec.style.display = 'block';
            document.getElementById(ddl1).style.display = 'block';
        }
    }
}


function displayHideText3(ddl2, txtbx2) {
    var ddlValue2 = document.forms[0].elements[ddl2];
    //var divtext3 = document.getElementById("ctl00_ContentMainINSIDE_divtext2")
    // var tr1_Rej = document.getElementById("tr1_Rej");
    for (var i = 0; i < ddlValue2.length; i++) {
        if (ddlValue2[i].selected && ddlValue2[i].value == "2") {
            //tr1_Rej.style.display = 'block';
            //divtext3.style.display = 'block';
            document.getElementById(ddl2).style.display = 'block';
        }
        else {
            //divtext3.style.display = 'none';
            document.getElementById(ddl2).style.display = 'block';
            //tr1_Rej.style.display = 'none';
        }
    }
}

//need to work
function displayHideText4() {
    //var drp_RectDiscObserved = document.getElementById("ctl00_ContentMainINSIDE_drp_RectDiscObserved")
    //var txt_Disc = document.getElementById("ctl00_ContentMainINSIDE_txt_Disc")
    var listDisc = document.getElementById("trListDisc");
    var productCheckList = document.getElementById("TrProductDtls");
    //var listDisc = document.getElementById("ctl00_ContentMainINSIDE_listDiscrepancy");
    // for document checklist
    var TargetBaseControl = document.getElementById('ctl00_ContentMainINSIDE_GrdPrdChecklist');
    //this.GrdPrdChecklist.ClientID ctl00_ContentMainINSIDE_GrdPrdChecklist

    var TargetChildControl = "chkBxSelect";
    //Get all the control of the type INPUT in the base control.
    var Inputs = TargetBaseControl.getElementsByTagName("input");
    var CheckHeader = document.getElementById('ctl00_ContentMainINSIDE_GrdPrdChecklist_ctl01_chkBxHeader');
    var textArea = TargetBaseControl.getElementsByTagName("textarea");
    //Checked/Unchecked all the checkBoxes in side the GridView.
    //    if (drp_RectDiscObserved.value == "2") {
    //        drp_RectDiscObserved.style.display = 'block';       
    //        listDisc.style.display = 'block';
    //        productCheckList.style.display = 'none';
    //        CheckHeader.checked = false;      
    //        for (var n = 0; n < Inputs.length; ++n) {
    //            if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
    //                Inputs[n].checked = false;
    //            }
    //        }
    //        for (var t = 0; t < textArea.length; ++t) {
    //            if (textArea[t].type == 'textarea') {
    //                textArea[t].disabled = false;
    //            }


    //        }
    //    }
    //    else if (drp_RectDiscObserved.value == "1" || drp_RectDiscObserved.value == "3") {
    //        drp_RectDiscObserved.style.display = 'block';       
    //        listDisc.style.display = 'none';
    //        productCheckList.style.display = 'block';       
    //    }
}

function displayHideTextLabY() {
    var FwdLabY = document.getElementById("FwdLabY")
    //var tbl_New = document.getElementById("ctl00_ContentMainINSIDE_tbl_New")
    // var Maunual_Div = document.getElementById("ctl00_ContentMainINSIDE_Maunual_Div")
    var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI")

    if (FwdLabY.checked == true && FwdLabY.value == "Y") {
        tr_SubmitVI.style.display = 'none';
        // tbl_New.style.display = 'block';
        //Maunual_Div.style.display = 'none';
    }
}


function displayHideTextLabN() {
    var FwdLabN = document.getElementById("FwdLabN")
    //var tbl_New = document.getElementById("ctl00_ContentMainINSIDE_tbl_New")
    //var Maunual_Div = document.getElementById("ctl00_ContentMainINSIDE_Maunual_Div")
    var tr_SubmitVI = document.getElementById("ctl00_ContentMainINSIDE_tr_SubmitVI")

    if (FwdLabN.checked == true && FwdLabN.value == "N") {
        tr_SubmitVI.style.display = 'block';
        // tbl_New.style.display = 'none';
        //Maunual_Div.style.display = 'none';
    }
}

 
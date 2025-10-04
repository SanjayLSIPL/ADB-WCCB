
// JScript File
//-- Block right click

document.oncontextmenu = function(){return false}
document.ondragstart = function(){return false}
document.onselectstart = function(){return true}

function $(id) {
    return document.getElementById(id);
}

// Postback
function __doPostBack(eventTarget, eventArgument) {
    if (!theForm.onsubmit || (theForm.onsubmit() != false)) {
        theForm.__EVENTTARGET.value = eventTarget;
        theForm.__EVENTARGUMENT.value = eventArgument;
        theForm.submit();
    }
}

// Validation
function InitValidators() {
    var Page_ValidationActive = false;
    if (typeof (ValidatorOnLoad) == "function") {
        ValidatorOnLoad();
    }
}

function ValidatorOnSubmit() {
    if (Page_ValidationActive) {
        return ValidatorCommonOnSubmit();
    }
    else {
        return true;
    }
}

// Form submit
function CleanForm_OnSubmit() {
    if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) return false;
    return true;
}

function displayHTML(printContent) {
    var inf = printContent;
    //    win = window.open("", 'popup', 'toolbar=no,menubar=yes,location=no,status=yes,scrollbars=yes,resizable=yes,width=300,height=300');
    win = WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
    win.document.write('<link href="../css/style.css" rel="stylesheet" type="text/css" />');
    win.document.write('</head><body onLoad="self.print()"><center>');
    win.document.write(inf);
    win.document.write('</center></body></html>');
    win.document.close();
}

function convertTomd5Forgot() {
 var passw = /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9])(?!.*\s).{8,}$/;
    if (document.forms[0].ctl00$MainContent$txtNewPass.value.match(passw)) {
    if (document.forms[0].ctl00$MainContent$txtNewPass.value != "" && document.forms[0].ctl00$MainContent$txtConPass.value != "") {


        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }

        var passstring = hex_hmac_md5(document.forms[0].ctl00$MainContent$txtNewPass.value, document.forms[0].challenge.value);

        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=randomstring+passstring+randomstring1;
        document.forms[0].ctl00$MainContent$fssai.value = randomstring + passstring + randomstring1;
		document.forms[0].ctl00$MainContent$txtNewPass.value = randomstring;
		document.forms[0].ctl00$MainContent$txtConPass.value = randomstring1;
        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value = randomstring;


        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=hex_hmac_md5(document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value,document.forms[0].challenge.value);   
        return true;
    }
    else {
        //alert("Please Enter New Password and Confirm Password")

        return false;
    }
 }
    else {
        alert('password not in required format...!')
        return false;
    }
}

function convertTomd5Change() {
    if (document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtOldPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtNewPwd.value != "" && document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtConPwd.value != "") {
        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtOldPwd.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$fssai1.value = randomstring + passstring + randomstring1;

        randomstring = '';
        randomstring1 = '';
        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$txtNewPwd.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$ContentMainINSIDE$UCChangepass$fssai2.value = randomstring + passstring + randomstring1;

        return true;
    }
    else {
        alert("Please enter Old Password, New Password and Confirm Password")

        return false;
    }
}

function convertTomdPass5() {
    if (document.forms[0].ctl00$ContentPlaceHolderMain$txtInp.value != "") {
        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentPlaceHolderMain$txtInp.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$ContentPlaceHolderMain$lbl.value = passstring;
        return false;
    }
    else {
        alert("Please Enter Input Value")

        return false;
    }
}


function ImpRegconvertTomd5() {
debugger
    var passstring = hex_hmac_md5(document.forms[0].ctl00$MainContent$txtPass.value, document.forms[0].challenge.value);
    document.forms[0].ctl00$MainContent$fssai.value = passstring;
    return true;
}


function CHARegconvertTomd5(PassVal) {

    var passstring = hex_hmac_md5(PassVal, '$$CHALLENGE');
    document.forms[0].ctl00$ContentPlaceHolderMain$fssai.value = passstring;
    return true;
}

function convertTomd5() {
    if (document.forms[0].ctl00$MainContent$txtpwd.value != "" && document.forms[0].ctl00$MainContent$txtUserid.value != "") {


        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';
        var randomstringNew = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum2 = Math.floor(Math.random() * chars.length);
            randomstringNew += chars.substring(rnum2, rnum2 + 1);
        }
        var randomstringNew = document.forms[0].ctl00$MainContent$hdnChallengeval.value;
        var passstring = hex_hmac_md5(document.forms[0].ctl00$MainContent$txtpwd.value, document.forms[0].challenge.value);
        document.forms[0].ctl00$MainContent$fssai.value = randomstringNew + passstring + randomstring1;
        
        document.forms[0].ctl00$MainContent$txtpwd.value = randomstringNew;
      





        return true;
    }
    else {
//        alert("Please enter Userid and Password")

        return false;
    }
}

// Print in New Window

function SelectedValue(HiddenField, FORWARDTO) {
    document.getElementById('ctl00_ContentPlaceHolderMain_' + HiddenField).value = document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO).value
    // alert(document.getElementById('ctl00_ContentPlaceHolderMain_' + HiddenField).value)
}

function displayInnerHTML(printContent) {
    var inf = printContent;
    win = window.open("", 'popup', 'toolbar=no,menubar=yes,location=no,status=no,scrollbars=no,resizable=no,address=no,width=610px,height=200px');
    win.document.write(inf);
}

function displayInnerHTMLTEXT(printContent) {
    var inf = printContent;
    win = window.open("", 'popup', 'toolbar=no,menubar=yes,location=no,status=no,scrollbars=no,resizable=no,address=no,width=600px,height=200px');
    win.document.write(inf);
}


function Dept_Filter(Dept_Name, FORWARDTO) {
    var Elmt_Name, Split_Str, Parse_Array_Out, size

    try {

        if (document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value.length == 0) {

            document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value = "0";
        }


        Split_Str = document.getElementById('ctl00_ContentPlaceHolderMain_' + document.getElementById('ctl00_ContentPlaceHolderMain_' + Dept_Name).value).value

        Parse_Array_Out = Split_Str.split("$")

        size = Parse_Array_Out.length

        document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO).length = 0;

        var UserSkipped = 'False';

        document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO)[0] = new Option("Select", "0");



        for (i = 1; i < size; i++) {
            var Parse_Array_In

            Parse_Array_In = Parse_Array_Out[i].split("@")

            var optn = document.createElement("OPTION");
            optn.text = Parse_Array_In[1];
            optn.value = Parse_Array_In[0];

            document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO).options.add(optn);
            if (document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value != "0") {

                if (document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value.toUpperCase() == Parse_Array_In[0].toUpperCase()) {

                    document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO).selectedIndex = true;
                }
            }


        }


        ///--- Bind Default Value

        if (document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value != "0") {

            var cbo = document.getElementById('ctl00_ContentPlaceHolderMain_' + FORWARDTO);

            for (i = 0; i < cbo.length; i++) {

                if (document.getElementById('ctl00_ContentPlaceHolderMain_HiddenField1').value.toUpperCase() == cbo.options[i].value.toUpperCase()) {
                    //alert(i.toString());

                    //cbo.selectedindex = i;
                    cbo.options[i].selected = true;
                    return;
                }
            }

        }







    }
    catch (Error) {

    }


}



function BindControlValueTAS(ControlName, ActionControlID) {
    //alert(document.getElementById(ActionControlID).value);
    if (document.getElementById(ActionControlID).value == "Accept") {
        document.getElementById(ControlName).options[0].selected = true;
    }
    else {
        document.getElementById(ControlName).options[18].selected = true;
    }
}


function displayHTML(printContent) {
    var inf = printContent;
    win = window.open("", 'popup', 'toolbar=no,menubar=yes,location=no,status=yes,scrollbars=yes,resizable=yes');
    win.document.write('<html><head><title>Certificate</title>');
    win.document.write('<link href="../css/style.css" rel="stylesheet" type="text/css" />');
    win.document.write('</head><body onLoad="self.print()"><center>');
    win.document.write(inf);
    win.document.write('</center></body></html>');
    win.document.close();
}
//

//	function CalcQtyShipped(NetWt, SortshipmentQty, QtyActual) 
//	{
//	    alert("Hello");
//	    var Elnetwt = document.getElementById('' + NetWt + '').value;
//	    var ElSortShipQty = document.getElementById('' + SortshipmentQty + '').value;
//	    var ElQtyActual = document.getElementById('' + QtyActual + '');
//	    alert("hello"); 
//	    ElQtyActual.value = parseFloat(Elnetwt) - parseFloat(ElSortShipQty)        
//	}


function AcceptDigitsWithDot(objtextbox)//objtextbox is the control name
{
    var exp = /[^\d.]/g;
    objtextbox.value = objtextbox.value.replace(exp, '');
    var s = objtextbox.value;
    var i = s.indexOf(".");
    if (i < 0 || s.substr(i + 1).length < 3) return;
    // alert("Only 6 digits to the right of the decimal are allowed!");
    objtextbox.value = s.substring(0, i + 3);
}


function OpenWindowEdit(URL) {
    var NewWin = window.open(URL, "EditUserDetails", "height=560,width=750,top=200,left=100,resizable=no,scrollbars=1");
}

function OpenWindowShipmentEdit(URL) {
    var NewWin = window.open(URL, "EditUserDetails", "height=360,width=750,top=200,left=100,resizable=no,scrollbars=1");
}

function OpenViewHistory(URL) {
    var NewWin = window.open(URL, "EditUserDetails", "height=300,width=950,top=200,left=100,resizable=no,scrollbars=1");
}

function confirmDeleteApplication() {
    if (confirm("Are you sure to delete complete application?"))
        return true;
    else
        return false;
}
function confirmDelete() {
    if (confirm("Are you sure to delete shipment and its product details?"))
        return true;
    else
        return false;
}

function OpenWindowDelete(URL) {
    if (confirm("Are you sure to Delete !"))
        var NwWin = window.open(URL, "DeleteConfirmation", "height=175,width=350,top=200,left=100,resizable=no,scrollbars=no");
}

function OpenWindowSmall(URL, title) {
    var newWin = window.open(URL, title, "menubar=no,toolbar=no,scrollbars=1,resizable=no,height=150,width=430,top=250,left=300");
    newWin.focus()
}
function OpenWindowBig(URL, title) {
    var newWin = window.open(URL, title, "location=no,status=yes,menubar=no,toolbar=no, scrollbars=1,resizable=yes,height=" + (screen.height - 10) + ",width=" + (screen.width - 10) + ",top=0,left=0");
    newWin.focus();

}

function OpenWindowWithMenu(URL, title) {
    var newWin = window.open(URL, title, "location=no,status=yes,menubar=yes,toolbar=no, scrollbars=1,resizable=yes,height=" + (screen.height - 10) + ",width=" + (screen.width - 10) + ",top=0,left=0");
    newWin.focus();

}

function Product_type(controlid) {
    clearremitems = false
    for (idmy = 0; idmy < document.getElementById(controlid).length; idmy++) {

        if (document.getElementById(controlid).options[0].selected) {
            clearremitems = true
        }
        if ((clearremitems) && (idmy > 0)) {
            document.getElementById(controlid).options[idmy].selected = false
        }
    }
}
function randomString() {
    var chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXTZabcdefghiklmnopqrstuvwxyz";
    var string_length = 8;
    var randomstring = '';
    for (var i = 0; i < string_length; i++) {
        var rnum = Math.floor(Math.random() * chars.length);
        randomstring += chars.substring(rnum, rnum + 1);
    }
    //alert(randomstring);
}
function ResetPwdTomd5() {
    //alert('');
    var strNewPass = document.getElementById("txtPwd").value;
    var strCPass = document.getElementById("txtCpwd").value;
    // alert(strNewPass.length);
    if (document.forms[0].txtPwd.value !== "" && document.forms[0].txtCpwd.value != "") {

        if (strNewPass.length > 20 || strNewPass.length < 6) {
            alert("Password Length should be 6 to 20 character !");
            return false;
        }
        else {
            if (document.forms[0].txtPwd.value.match(/[!,@,#,$,%,^,*,?,_,~,-]/g)) {
                document.forms[0].txtPwd.value = hex_hmac_md5(document.forms[0].txtPwd.value, document.forms[0].challenge.value);
                document.forms[0].txtCpwd.value = hex_hmac_md5(document.forms[0].txtCpwd.value, document.forms[0].challenge.value);

                if (document.forms[0].txtPwd.value == document.forms[0].txtCpwd.value) {
                    return true;
                }
                else {
                    alert("New Password and Conform Password should be same")
                    document.forms[0].txtPwd.value = "";
                    document.forms[0].txtCpwd.value = "";
                    document.forms[0].txtPwd.focus();
                    return false;
                }

            }
            else {
                alert("Please enter at least one special character like (!,@,#,$,%,^,*,?,_,~,-) ");
                return false;
            }
        }
    }
    else {
        alert("All Password entries are mandatory")

        return false;
    }
}


//====== testing Function End Here

function daysLeft(SubmissionDate, LastDate, Noofdays) {
    var date1 = new Date(document.getElementById(SubmissionDate)) // document.form1.date_of_submission.value)
    var date2 = new Date(document.getElementById(LastDate)) // document.form1.last_date.value)
    one_day = 1000 * 60 * 60 * 24
    no_of_days = Math.ceil((date1.getTime() - date2.getTime()) / one_day)
    //'document.form1.no_days.value=no_of_days

    if (no_of_days < 0) {
        //document.form1.no_days.value=0 
        document.getElementById(Noofdays).value = 0;
    }
    else {
        //document.form1.no_days.value=no_of_days
        document.getElementById(Noofdays).value = no_of_days;
    }
}

function sll(id) {
    var frm = document.forms[0];
    for (i = 0; i < frm.elements.length; i++) {
        if (frm.elements[i].type == "checkbox") {
            frm.elements[i].checked = document.getElementById(id).checked;
        }
    }
}



function increaseFontSize() {
    var p = document.getElementsByTagName('td');
    var max = 15;
    for (i = 0; i < p.length; i++) {
        if (p[i].style.fontSize) {
            var s = parseInt(p[i].style.fontSize.replace("px", ""));
        }
        else {
            var s = 12;
        }
        if (s != max) {
            s += 1;
        }
        p[i].style.fontSize = s + "px";
        var f = p[i].getElementsByTagName("font");
        for (j = 0; j < f.length; j++) {
            if (f[j].style.fontSize) {
                var s1 = parseInt(f[j].style.fontSize.replace("pt", ""));
            }
            else {
                var s1 = 12;
            }
            if (s1 != max) {
                s1 += 1;
            }
            f[j].style.fontSize = s1 + "pt"
        }
    }
}
function decreaseFontSize() {
    var p = document.getElementsByTagName('td');
    var min = 10;
    for (i = 0; i < p.length; i++) {
        if (p[i].style.fontSize) {
            var s = parseInt(p[i].style.fontSize.replace("px", ""));
        }
        else {
            var s = 12;
        }
        if (s != min) {
            s -= 1;
        }
        p[i].style.fontSize = s + "px";

        var f = p[i].getElementsByTagName("font");
        for (j = 0; j < f.length; j++) {
            if (f[j].style.fontSize) {
                var s1 = parseInt(f[j].style.fontSize.replace("pt", ""));
            }
            else {
                var s1 = 12;
            }
            if (s1 != min) {
                s1 -= 1;
            }
            f[j].style.fontSize = s1 + "pt"
        }
    }
}

function convertTomd5AdminAO() {

    if (document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value != "") {

        document.forms[0].ctl00$ContentMainINSIDE$hdn_pwd.value = document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value;

        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value, document.forms[0].challenge.value);

        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=randomstring+passstring+randomstring1;
        document.forms[0].ctl00$ContentMainINSIDE$fssai.value = randomstring + passstring + randomstring1;
        document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value = randomstring + passstring + randomstring1;


        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=hex_hmac_md5(document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value,document.forms[0].challenge.value);   
        return true;
    }
    else {
        //        alert("Please enter Userid and Password")

        return false;
    }
}

//chang epass support
function convertTomd5_support() {

    if (document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value != "") {

        var dsdsds = document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value;

        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }

        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value, document.forms[0].challenge.value);

        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=randomstring+passstring+randomstring1;
        document.forms[0].ctl00$ContentMainINSIDE$fssai.value = randomstring + passstring + randomstring1;
        document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value = randomstring + passstring + randomstring1;


        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=hex_hmac_md5(document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value,document.forms[0].challenge.value);   
        return true;
    }
    else {
        //        alert("Please enter Userid and Password")

        return false;
    }
}


//password  ao/process_charegapp
function convertTomd5_processcha() {


    if (document.forms[0].ctl00$ContentMainINSIDE$txtPass.value != "") {

        //document.forms[0].ctl00$ContentMainINSIDE$hdn_pwd.value = document.forms[0].ctl00$ContentMainINSIDE$txtpwd.value;

        var chars = "0123456789abcdefghiklmnopqrstuvwxyz";
        var string_length = 8;
        var randomstring = '';
        var randomstring1 = '';

        for (var i = 0; i < string_length; i++) {
            var rnum = Math.floor(Math.random() * chars.length);
            randomstring += chars.substring(rnum, rnum + 1);
        }
        for (var j = 0; j < string_length; j++) {
            var rnum1 = Math.floor(Math.random() * chars.length);
            randomstring1 += chars.substring(rnum1, rnum1 + 1);
        }
        var dsd = document.forms[0].challenge.value;
        var passstring = hex_hmac_md5(document.forms[0].ctl00$ContentMainINSIDE$txtPass.value, document.forms[0].challenge.value);

        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=randomstring+passstring+randomstring1;
        document.forms[0].ctl00$ContentMainINSIDE$fssai.value = randomstring + passstring + randomstring1;
        //  document.forms[0].ctl00$ContentMainINSIDE$txtPass.value = randomstring + passstring + randomstring1;
        // document.forms[0].ctl00$ContentMainINSIDE$txtcnfpwd.value = randomstring + passstring + randomstring1;
        //document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value=hex_hmac_md5(document.forms[0].ctl00$ContentPlaceHolderMain$txtpwd.value,document.forms[0].challenge.value);   
        return true;
    }
    else {
        //        alert("Please enter Userid and Password")

        return false;
    }
}

// block special characters from typing
function check(e) {
    var keynum
    var keychar
    var numcheck
    // For Internet Explorer
    if (window.event) {
        keynum = e.keyCode;
    }
    // For Netscape/Firefox/Opera
    else if (e.which) {
        keynum = e.which;
    }
    keychar = String.fromCharCode(keynum);
    //List of special characters you want to restrict
    /*if (keychar == "'" || keychar == "`" || keychar == "!" || keychar == "@" || keychar == "#" || keychar == "$" || keychar == "%" || keychar == "^" || keychar == "&" || keychar == "*" || keychar == "(" || keychar == ")" || keychar == "-" || keychar == "_" || keychar == "+" || keychar == "=" || keychar == "/" || keychar == "~" || keychar == "<" || keychar == ">" || keychar == "," || keychar == ";" || keychar == ":" || keychar == "|" || keychar == "?" || keychar == "{" || keychar == "}" || keychar == "[" || keychar == "]" || keychar == "¬" || keychar == "£" || keychar == '"' || keychar == "\\") {*/
    if (keychar == "<" || keychar == ">" || keychar == "¬" || keychar == "^" || keychar == "~" || keychar == "|" || keychar == "'" || keychar == "\"" || keychar == ";" || keychar == "=" || keychar == "(" || keychar == ")"
    ) {
        return false;
    } else {
        return true;
    }
}

function endecrypt_Cs( Bool,  Password) {

    /*var diff = 81; var Char = 0;*/
    var diff = 29; var Char = 0;
    var code = ""; var temp = ""; var text = "";

    temp = "";
    text = Password;
    var Val = 1;
    for (var i = 0; i < Password.length; i++) {

       // Char = String.charCodeAt(Password.Substring(i, 1).ToString());
        Char = Password.charCodeAt(Password.substring(i, i+1));

        if (Bool) {
            code = (Char + diff);
        }
        else {
            code = (Char - diff);
        }

        temp = temp + String.fromCharCode(parseInt(code));

        // Val = Val + 1;
    }

    //Response.Write(temp);
    // omyu.Value = temp;
    return temp;

}
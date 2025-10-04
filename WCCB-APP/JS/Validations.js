//onkeypress = "return isNumberKey(event)"
//#Function to validate numbers entry only
function isNumberKey(evt) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}


function isNumberDecimalKey(evt) {

var charCode = (evt.which) ? evt.which : event.keyCode
if ((charCode > 47 && charCode <= 57) || charCode==46){
            return true;
        }
        else {
            return false;
        }
}


function isNumKey(evt) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode == 45 || charCode == 46 || charCode == 48 || charCode == 49 || charCode == 50 || charCode == 51 || charCode == 52 || charCode == 53 || charCode == 54 || charCode == 55 || charCode == 56 || charCode == 57)
        return true;

    return false;
}
//#Function to validate characters entry only
function isCharKey(evt) {

    var keyEntry = (evt.which) ? evt.which : event.keyCode
    if (((keyEntry >= 65) && (keyEntry <= 90)) || ((keyEntry >= 97) && (keyEntry <= 122)) || (keyEntry == 32))
        return true;
    else
        return false;
}

function isRequered() {

    var txt = document.getElementById('<%=NumericOnly.ClientID%>').value;
    if (txt == "") {
        alert("Required Field");
        return false;
    }


}

//function NonZero(ID)
// { 
//   var txt = document.getElementById('<%=ID%>').value;
//   if(txt. != "")
//    { 
//      if(/^\d+$/.test(qty.value))
//      {
//       var value = parseint(qty.value, 10);
//       sizeID = document.getElementById("size" + colID + prodID).value;window.location = "/_nCartAddToBasket.asp?ProductID=" + prodID + "&ProductColourID=" + colID + "&ProductSizeID=" + sizeID + "&Qty=" + qty + "&fgID=" + fgID;
//      }
//      else
//      {
//       alert("You must enter a numeric value in the quantity field.");
//       
//      }
//      else
//      {
//        alert("You must enter a quantity before adding to your basket.");
//        
//      }
//   }
//}
function checkDategreater(sender, args)
    {
    if (sender._selectedDate > new Date().setHours(0, 0, 0, 0))
            {
             alert("You cannot select a day greater than today!");
             sender._selectedDate = new Date(); 
                // set the date back to the current date
              sender._textbox.set_Value(sender._selectedDate.format(sender._format))
            }
}
//shweta fssai: 01-Jul-2016
function checkDateTodayOrgreater(sender, args) {
    if (sender._selectedDate >= new Date().setHours(0, 0, 0, 0)) {
        alert("Pls check within 24 hrs for BoE to reflect in AO's bin");
            //set the date empty
            sender._textbox.set_Value(" ")
    }
}

    function checkDateless(sender, args) {
        if (sender._selectedDate < new Date().setHours(0, 0, 0, 0)) {
            alert("You cannot select a day less than today!");
            sender._selectedDate = new Date();
            // set the date back to the current date
            sender._textbox.set_Value(sender._selectedDate.format(sender._format))
        }
    }
    
    

//    function CheckDateGreaterThenToday(DatePrm)
//        {
//            var SmplclDate =document .getElementById ("ctl00_ContentMainINSIDE_txt_SampleColDt").value;
//            var hdnAppSFileDate =document .getElementById ("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
//           if(SmplclDate=="")
//           {
//             alert ("Please enter Sample Collection Date And Time.");
//             return false;
//           }
//           else
//           {
//            var date  = SmplclDate.substring(0,2);
//            var month = SmplclDate.substring(3,5);
//            var year  = SmplclDate.substring(6,10);


//            var date1  = hdnAppSFileDate.substring(0,2);
//            var month1 = hdnAppSFileDate.substring(3,5);
//            var year1  = hdnAppSFileDate.substring(6,10);

//            var myDate= new Date(year,month-1,date);
//            var AppFileDate= new Date(year1,month1-1,date1);

//            //Get The Currenct Date JS---var today = new Date();
//            if (myDate < AppFileDate)
//            {
//                alert("Date Can't Less Then Application Creation Date.");
//                return false;
//            }
//            else
//            {
//                return true;
//            }
//        }
//    }


function isSpacialKey(evt) {

    var keyEntry = (evt.which) ? evt.which : event.keyCode
    //if (((keyEntry >= 65) && (keyEntry <= 90)) || ((keyEntry >= 97) && (keyEntry <= 122)) || (keyEntry == 32))
    if ((keyEntry == 33) || (keyEntry == 34) || (keyEntry == 35) || (keyEntry == 36) || (keyEntry == 37) ||(keyEntry == 38)||(keyEntry == 39) ||(keyEntry == 40) ||(keyEntry == 41)||(keyEntry == 42)||(keyEntry == 43)||(keyEntry == 44) || (keyEntry == 45)||(keyEntry == 46)||(keyEntry == 47)||(keyEntry == 58) ||(keyEntry == 59)||(keyEntry == 60)||(keyEntry == 61)||(keyEntry == 62) ||(keyEntry == 63)||(keyEntry == 64)||(keyEntry == 91)||(keyEntry == 92) ||(keyEntry == 93)||(keyEntry == 94)||(keyEntry == 95)||(keyEntry == 96) ||(keyEntry == 123)||(keyEntry == 124)||(keyEntry == 125)||(keyEntry == 126))
    {
        alert("Special Charecter are not Allowed.") 
        return false;
        }
    else
    {
        return true;
        }
}


function isSomeSpacialKey(evt) {

    var keyEntry = (evt.which) ? evt.which : event.keyCode
    
    if ((keyEntry == 33) || (keyEntry == 34) || (keyEntry == 35) || (keyEntry == 36) || (keyEntry == 37) ||(keyEntry == 38)||(keyEntry == 39) ||(keyEntry == 40) ||(keyEntry == 41)||(keyEntry == 42)||(keyEntry == 43)||(keyEntry == 45) ||(keyEntry == 47)||(keyEntry == 58) ||(keyEntry == 59)||(keyEntry == 60)||(keyEntry == 61)||(keyEntry == 62) ||(keyEntry == 63)||(keyEntry == 64)||(keyEntry == 91)||(keyEntry == 92) ||(keyEntry == 93)||(keyEntry == 94)||(keyEntry == 95)||(keyEntry == 96) ||(keyEntry == 123)||(keyEntry == 124)||(keyEntry == 125)||(keyEntry == 126))
    {
     alert("This Special Charecter are not Allowed.") 
        return false;
        }
    else
    {
   
        return true;
        }
}



/// <reference path="Loader.js" />
function Start_Loader() {

    $('.loader').show();
   
}

function End_Loader() {

    $('.loader').hide();
    
}

function disableScroll() {
  if (window.addEventListener) // older FF
      window.addEventListener('DOMMouseScroll', preventDefault, false);
  window.onwheel = preventDefault; // modern standard
  window.onmousewheel = document.onmousewheel = preventDefault; // older browsers, IE
  window.ontouchmove  = preventDefault; // mobile
  document.onkeydown  = preventDefaultForScrollKeys;
}
function enableScroll() {
    if (window.removeEventListener)
        window.removeEventListener('DOMMouseScroll', preventDefault, false);
    window.onmousewheel = document.onmousewheel = null;
    window.onwheel = null;
    window.ontouchmove = null;
    document.onkeydown = null;
}
function OnSuccess(FN) {
    document.getElementById(FN).reset();
    not7();

}
function ShowHide(DH, DS) {

    $("#" + DH).hide("slow");
    $("#" + DS).show("slow");
}
// GreenNest site behaviour: theme toggle, toasts, confirm dialogs.
(function(){
  var saved=localStorage.getItem("gn-theme");
  if(saved)document.documentElement.setAttribute("data-theme",saved);
  document.addEventListener("DOMContentLoaded",function(){
    document.querySelectorAll("[data-theme-toggle]").forEach(function(btn){
      btn.addEventListener("click",function(){
        var next=document.documentElement.getAttribute("data-theme")==="dark"?"light":"dark";
        document.documentElement.setAttribute("data-theme",next);
        localStorage.setItem("gn-theme",next);
      });
    });
    document.querySelectorAll(".toast").forEach(function(el){
      if(window.bootstrap)new bootstrap.Toast(el,{delay:4200}).show();
    });
    document.querySelectorAll("form[data-confirm]").forEach(function(f){
      f.addEventListener("submit",function(e){if(!confirm(f.getAttribute("data-confirm")))e.preventDefault();});
    });
    document.querySelectorAll("[data-qty-step]").forEach(function(btn){
      btn.addEventListener("click",function(){
        var input=document.querySelector(btn.getAttribute("data-qty-step"));
        if(!input)return;
        var v=parseInt(input.value||"1",10)+parseInt(btn.getAttribute("data-delta"),10);
        input.value=Math.max(1,v);
      });
    });
  });
})();

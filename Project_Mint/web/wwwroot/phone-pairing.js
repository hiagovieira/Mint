'use strict';
window.mintPhone=(()=>{
  let linked=false;
  const mobile=()=>/Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent)||/Macintosh/i.test(navigator.userAgent)&&navigator.maxTouchPoints>1;
  function device(){let id=localStorage.getItem('sli-tracking-device');if(!/^[\da-f]{8}(-[\da-f]{4}){3}-[\da-f]{12}$/i.test(id||'')){id=crypto.randomUUID();localStorage.setItem('sli-tracking-device',id);}return id;}
  function accept(binding){if(binding?.deviceId)localStorage.setItem('sli-tracking-device',binding.deviceId);}
  function configure(session){linked=Boolean(session.phoneLinked);accept(session.phoneBinding);const field=document.getElementById('phone-link-field'),input=document.getElementById('phone-link-code'),status=document.getElementById('phone-link-status');field.hidden=!mobile()||linked;input.required=mobile()&&!linked;if(linked)input.value='';status.textContent=mobile()&&linked?'Telefone vinculado. Não é necessário informar o número novamente.':'';}
  function loginFields(){if(!mobile())return {};return {phone:true,deviceId:device(),deviceName:localStorage.getItem('sli-tracking-device-name')||'Telefone de campo',...(!linked?{pairingCode:document.getElementById('phone-link-code').value.trim()}:{})};}
  return {mobile,configure,loginFields,accept};
})();

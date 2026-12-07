'use strict';
window.vijaIdentity=(()=>{
 let mode='login',approvalToken='',approvalBusy=false;
 const isApproval=()=>location.hash.startsWith('#approval=');
 function renderAccess(){
  if(state.session.bootstrapOnly)mode='setup';else if(mode==='setup')mode='login';
  const setup=mode==='setup',register=mode==='register',extra=setup||register;
  $('name-label').hidden=$('repeat-label').hidden=!extra;$('access-name').required=$('access-repeat').required=extra;
  $('access-password').minLength=extra?12:1;$('access-password').autocomplete=extra?'new-password':'current-password';
  $('access-email').type=extra?'email':'text';$('access-email').closest('label').firstChild.textContent=extra?'E-mail':'Login / e-mail';
  $('access-title').textContent=setup?'Conclua o acesso inicial.':register?'Solicitar acesso VIJA':'Bem-vindo de volta.';
  $('access-help').textContent=setup?'Substitua o login inicial por seu e-mail e uma senha exclusiva. Depois, configure a conta de envio para as aprovações.':register?'O acesso ficará bloqueado até uma decisão enviada pelo e-mail aprovador cadastrado.':state.session.setupRequired?'Primeiro acesso: login admin. A senha temporária é mostrada no terminal do iniciador local.':'Entre com um usuário aprovado pela VIJA.';
  if(setup&&(!$('access-email').value||$('access-email').value==='admin'))$('access-email').value=state.session.defaultApprover;
  $('access-submit').textContent=setup?'Salvar administrador responsável':register?'Solicitar acesso e enviar aprovação':'Entrar na central';
  let options=$('access-options');if(!options){options=document.createElement('div');options.id='access-options';$('access-form').append(options);}
  options.replaceChildren();if(!setup){const toggle=document.createElement('button');toggle.type='button';toggle.className='text-button';toggle.textContent=register?'Já tenho acesso aprovado':state.session.registrationAvailable?'Solicitar novo usuário':'Cadastro de usuários aguardando configuração';toggle.disabled=!register&&!state.session.registrationAvailable;toggle.addEventListener('click',()=>{mode=register?'login':'register';$('access-error').textContent='';$('access-password').value=$('access-repeat').value='';renderAccess();});options.append(toggle);}
 }
 async function submitAccess(event){
  event.preventDefault();if(state.busy)return;const password=$('access-password').value;
  if(mode!=='login'&&password!==$('access-repeat').value){$('access-error').textContent='As senhas não conferem.';return;}
  state.busy=true;$('access-submit').disabled=true;$('access-error').textContent='';
  try{
   if(mode==='register'){
    const result=await api('/register','POST',{name:$('access-name').value,email:$('access-email').value,password});$('access-password').value=$('access-repeat').value='';mode='login';renderAccess();$('access-error').textContent=result.message;return;
   }
   if(mode==='setup')await api('/setup','POST',{name:$('access-name').value,email:$('access-email').value,password});
   await api('/login','POST',{email:$('access-email').value,password});$('access-password').value=$('access-repeat').value='';await session();
   if(state.session.owner&&state.session.registrationAvailable===false){location.hash='#users';}
  }catch(e){$('access-error').textContent=e.message;}finally{state.busy=false;$('access-submit').disabled=false;}
 }
 async function renderApproval(){
  if(!isApproval())return false;approvalToken=location.hash.slice('#approval='.length);$('access').hidden=$('shell').hidden=true;$('approval-screen').hidden=false;
  $('approval-screen').innerHTML='<article class="approval-card"><p class="eyebrow">VIJA · APROVAÇÃO DE ACESSO</p><h1>Revise a solicitação.</h1><p id="approval-feedback" class="muted" role="status">Verificando o link…</p><div id="approval-details"></div></article>';
  try{
   const request=await api('/approval/review','POST',{token:approvalToken});if(!isApproval())return true;
   $('approval-feedback').textContent='Esta solicitação foi enviada ao e-mail aprovador '+request.approverEmail+'. Abrir este link não libera o acesso.';
   $('approval-details').innerHTML='<dl class="approval-facts"><dt>Nome</dt><dd>'+esc(request.name)+'</dd><dt>E-mail do solicitante</dt><dd>'+esc(request.email)+'</dd><dt>Solicitação</dt><dd>'+date(request.requestedAt)+'</dd><dt>Link válido até</dt><dd>'+date(request.expiresAt)+'</dd></dl><p class="danger-note">A aprovação concede acesso administrativo ao Painel VIJA, incluindo clientes, módulos e emissão de licenças. Só aprove pessoas autorizadas pela VIJA.</p><label class="confirmation"><input id="approval-confirm" type="checkbox"><span>Revisei a identidade e confirmo minha decisão.</span></label><div class="modal-actions"><button id="approval-reject" class="secondary">Rejeitar usuário</button><button id="approval-accept" class="primary">Aprovar usuário</button></div>';
   $('approval-reject').addEventListener('click',()=>decide('reject'));$('approval-accept').addEventListener('click',()=>decide('approve'));
  }catch(e){$('approval-feedback').textContent=e.message;$('approval-details').innerHTML='<a class="text-button" href="#dashboard">Voltar ao painel</a>';}
  return true;
 }
 async function decide(decision){
  if(approvalBusy)return;if(!$('approval-confirm').checked){$('approval-feedback').textContent='Marque a confirmação antes de escolher Aprovar ou Rejeitar.';return;}
  approvalBusy=true;$('approval-accept').disabled=$('approval-reject').disabled=true;
  try{const result=await api('/approval/decide','POST',{token:approvalToken,decision,confirmed:true});approvalToken='';history.replaceState(null,'','#approval-complete');$('approval-feedback').textContent=result.message;$('approval-details').innerHTML='<a class="text-button" href="#dashboard">Voltar ao painel</a>';}
  catch(e){$('approval-feedback').textContent=e.message;$('approval-accept').disabled=$('approval-reject').disabled=false;}finally{approvalBusy=false;}
 }
 async function usersView(){
  if(!state.session.owner){$('content').innerHTML='<div class="card empty"><h2>Acesso restrito</h2><p>Somente o administrador responsável gerencia usuários e o e-mail aprovador.</p></div>';return;}
  $('content').innerHTML='<p class="muted">Carregando usuários e configuração de envio…</p>';const request=state.request;
  try{
   const [list,mail]=await Promise.all([api('/users'),api('/email-settings')]);if(state.view!=='users'||state.request!==request)return;
   const userStatus={pending:'Pendente de aprovação',approved:'Aprovado',rejected:'Rejeitado'},delivery={queued:'Aguardando envio',sent:'E-mail enviado',failed:'Falha no envio'};
   $('content').innerHTML='<article class="card"><div class="card-heading"><h2>Aprovação e envio de e-mail</h2><span class="pill '+(mail.configured?'':'soon')+'">'+(mail.configured?'Configurado':'Configuração pendente')+'</span></div><form id="email-settings-form" class="card-body"><div class="field-grid">'+field('approverEmail','E-mail responsável pelas aprovações','email',true,mail.approverEmail,254)+field('senderEmail','Conta Gmail / Google Workspace de envio','email',true,mail.senderEmail,254)+'</div>'+field('appPassword','Senha de app do Google','password',false,'',256)+'<p class="form-note">Gmail: smtp.gmail.com · porta 587 · STARTTLS obrigatório. Ative a verificação em duas etapas e use uma senha de app se a política da sua conta permitir. Não use a senha comum do Google. A senha de app fica protegida no servidor e não é exibida.</p><p class="form-note">Nesta versão local, o link recebido deve ser aberto no computador onde o painel está rodando. O botão de teste envia um e-mail real ao aprovador cadastrado.</p><div class="modal-actions"><button type="button" id="email-test" class="secondary">Enviar e-mail de teste</button><button id="email-save" class="primary">Salvar configuração</button></div><p id="email-feedback" role="status" class="form-note"></p></form></article><article class="card users-card"><div class="card-heading"><h2>Solicitações e usuários</h2><span class="subtle">'+list.users.length+' registro(s)</span></div>'+(list.users.length?'<div class="table-wrap"><table><thead><tr><th>Usuário</th><th>Situação</th><th>Entrega</th><th>Solicitação</th><th>Ações</th></tr></thead><tbody>'+list.users.map(u=>'<tr><td><strong>'+esc(u.name)+'</strong><small>'+esc(u.email)+'</small></td><td><span class="pill '+(u.status==='approved'?'':u.status==='rejected'?'revoked':'soon')+'">'+userStatus[u.status]+'</span></td><td>'+delivery[u.delivery]+'</td><td>'+date(u.requestedAt)+'</td><td>'+ (u.status==='pending'?'<div class="row-actions">'+action('resend-user','Reenviar e-mail',u.id)+'</div>':'<span class="subtle">Decisão registrada</span>')+'</td></tr>').join('')+'</tbody></table></div>':empty('Nenhum usuário solicitado','Depois de configurar o envio, o botão Solicitar novo usuário estará disponível na tela de acesso.'))+'</article>';
   $('email-settings-form').elements.appPassword.autocomplete='new-password';$('email-settings-form').elements.appPassword.placeholder=mail.hasPassword?'Em branco mantém a senha da mesma conta':'';
   $('email-settings-form').addEventListener('submit',saveEmail);$('email-test').addEventListener('click',testEmail);
  }catch(e){if(state.view==='users')$('content').innerHTML='<p class="error">'+esc(e.message)+'</p>';}
 }
 async function saveEmail(event){event.preventDefault();if(state.busy)return;state.busy=true;$('email-save').disabled=$('email-test').disabled=true;const form=event.target;
  try{const result=await api('/email-settings','POST',Object.fromEntries(new FormData(form)));form.elements.appPassword.value='';if($('email-feedback'))$('email-feedback').textContent=result.message;state.session.registrationAvailable=true;}
  catch(e){if($('email-feedback'))$('email-feedback').textContent=e.message;}finally{state.busy=false;if($('email-save'))$('email-save').disabled=$('email-test').disabled=false;}
 }
 async function testEmail(){if(state.busy)return;state.busy=true;$('email-save').disabled=$('email-test').disabled=true;$('email-feedback').textContent='Enviando e-mail de teste ao aprovador cadastrado…';try{const result=await api('/email-settings/test','POST',{});if($('email-feedback'))$('email-feedback').textContent=result.message;}catch(e){if($('email-feedback'))$('email-feedback').textContent=e.message;}finally{state.busy=false;if($('email-save'))$('email-save').disabled=$('email-test').disabled=false;}}
 async function resend(id){if(!state.session.owner||state.busy)return;state.busy=true;notify('Reenviando e-mail de aprovação…');try{const result=await api('/users/'+id+'/resend','POST',{});notify(result.message);if(state.view==='users')await usersView();}catch(e){notify(e.message,true);if(state.view==='users')await usersView();}finally{state.busy=false;}}
 return {renderAccess,submitAccess,renderApproval,isApproval,usersView,resend};
})();

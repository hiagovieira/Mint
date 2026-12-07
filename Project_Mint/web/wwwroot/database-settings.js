'use strict';
(() => {
  const make=(...args)=>node(...args);
  const message=text=>{const p=make('p',text,'config-message');p.setAttribute('role','status');return p;};
  const button=(text,click)=>{const b=make('button',text,'quiet');b.type='button';b.addEventListener('click',click);return b;};
  let generation=0;
  const allowed=()=>['ConfigSite','AdminPassword'].every(r=>state.session?.permissions?.includes(r));
  async function databaseEditor(page,current){
    const data=await api('/database/connection');if(!current())return;
    page.replaceChildren();page.append(make('p','CONFIGURAÇÃO DO SISTEMA','eyebrow'),make('h2','Conexão com o banco de dados'),message('Defina o servidor SQL Server usado pelo SLI.')); 
    const licenses=make('a','Licenças dos módulos VIJA','quiet');licenses.href='#license-settings';page.append(licenses);
    const form=make('form',undefined,'config-editor'),fields={};
    for(const [name,label,type,value]of [['server','Servidor / instância','text',data.server],['database','Nome do banco de dados','text',data.database],['user','Usuário SQL Server','text',data.user],['password','Senha SQL Server','password','']]){
      const wrap=make('label',label,'config-field'),input=make('input');input.type=type;input.name=name;input.value=value||'';input.autocomplete=type==='password'?'new-password':'off';input.required=['server','database'].includes(name);input.maxLength=name==='password'?512:name==='server'?255:128;if(name==='server')input.placeholder='Ex.: SERVIDOR\\SQLEXPRESS ou 192.168.1.10,1433';if(name==='password')input.placeholder=data.hasPassword?'Deixe em branco para manter a senha do mesmo destino':'';wrap.append(input);form.append(wrap);fields[name]=input;
    }
    const auth=make('label',undefined,'config-confirm'),integrated=make('input');integrated.type='checkbox';integrated.checked=data.integratedSecurity;auth.append(integrated,make('span','Usar autenticação Windows (conta do servidor web)'));form.append(auth);
    const sync=()=>{fields.user.disabled=fields.password.disabled=integrated.checked;fields.user.required=!integrated.checked;};integrated.addEventListener('change',sync);sync();
    const feedback=message(''),actions=make('div',undefined,'config-actions');let busy=false;
    const test=button('Testar conexão',()=>execute(false)),save=make('button','Salvar conexão');save.type='submit';save.disabled=data.environmentOverride;actions.append(test,save);form.append(message('Informe o endereço do SQL Server e o banco existente, não um arquivo .mdf. Salvar testa a conexão, sem alterar dados. A aplicação da nova conexão exige reiniciar o servidor web.'),message(data.environmentOverride?'Conexão fixada por MINT_SQL_CONNECTION_STRING. Remova essa variável no servidor para salvar por esta tela.':data.restartRequired?'Há uma conexão salva aguardando reinicialização.':'As credenciais ficam protegidas no servidor e a senha não é exibida.'),feedback,actions);page.append(form);
    async function execute(persist){
      if(busy||!current()||!form.reportValidity())return;busy=true;test.disabled=save.disabled=true;feedback.textContent='Testando conexão…';
      const body={server:fields.server.value,database:fields.database.value,user:fields.user.value,password:fields.password.value,integratedSecurity:integrated.checked};
      try{const result=await api('/database/connection'+(persist?'':'/test'),'POST',body);if(current()){feedback.textContent=result.message;if(persist)fields.password.value='';}}
      catch(e){if(current())feedback.textContent=e.message;}
      finally{busy=false;if(current()){test.disabled=false;save.disabled=data.environmentOverride;}}
    }
    form.addEventListener('submit',e=>{e.preventDefault();execute(true);});
  }
  window.mintDatabaseSettings={allowed,clear(){generation++;$('database-settings-page')?.replaceChildren();},async open(token=state.request){const gen=++generation,page=$('database-settings-page'),current=()=>gen===generation&&token===state.request;page.replaceChildren(message('Carregando conexão...'));$('page-title').textContent='Banco de dados';document.title='SLI | Banco de dados';if(!allowed()){page.replaceChildren(message('Seu perfil não permite configurar a conexão do banco.'));return;}try{await databaseEditor(page,current);}catch(e){if(current())page.replaceChildren(message(e.message),button('Tentar novamente',()=>window.mintDatabaseSettings.open(token)));}}};
})();

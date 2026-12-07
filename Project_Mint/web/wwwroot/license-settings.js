'use strict';
(() => {
  let generation=0;
  const make=(...v)=>node(...v);
  const allowed=()=>window.mintDatabaseSettings.allowed();
  const message=text=>{const p=make('p',text,'config-message');p.setAttribute('role','status');return p;};
  async function open(token=state.request){
    const gen=++generation,page=$('license-settings-page'),current=()=>gen===generation&&token===state.request;
    page.replaceChildren();$('page-title').textContent='Licenças VIJA';document.title='SLI | Licenças VIJA';
    if(!allowed()){page.append(message('Somente o administrador pode gerenciar licenças.'));return;}
    page.append(message('Carregando licenças...'));
    try{
      const data=await api('/licensing');if(!current())return;
      page.replaceChildren(make('p','CONFIGURAÇÃO DO SISTEMA','eyebrow'),make('h2','Licenças dos módulos VIJA'));
      const back=make('a','Banco de dados','quiet');back.href='#database-settings';page.append(back);
      const label=make('label','Identificador desta instalação','config-field'),id=make('input');id.value=data.installationId;id.readOnly=true;label.append(id);page.append(label,message('Copie este identificador para emitir a licença no Painel VIJA. Cada módulo é autorizado pelo seu número de série.'));
      if(data.issuerFingerprint)page.append(message('Emissor confiável · SHA-256: '+data.issuerFingerprint));
      if(data.error)page.append(message(data.error));
      const form=make('form',undefined,'config-editor'),field=make('label','Importar licença assinada (.json)','config-field'),input=make('input');input.type='file';input.accept='.json,application/json';input.required=true;field.append(input);
      const feedback=message(''),submit=make('button','Importar licença');submit.type='submit';form.append(field,submit,feedback);page.append(form);
      form.addEventListener('submit',async e=>{e.preventDefault();if(submit.disabled||!input.files?.[0])return;submit.disabled=true;try{const file=input.files[0];if(file.size>300000)throw Error('Arquivo muito grande.');const license=JSON.parse(await file.text());if(!current())return;await api('/licensing/import','POST',{license});if(current())await open(token);}catch(error){if(current())feedback.textContent=error.message;}finally{submit.disabled=false;}});
      page.append(message('A janela offline começa na emissão ou revalidação VIJA. Ao vencê-la, importe um arquivo revalidado. O sistema abre normalmente. O cadastro de módulos exige licença válida para a série informada; consultas e histórico permanecem disponíveis.'));
      if(!data.licenses.length)page.append(message('Nenhuma licença disponível.'));
      for(const l of data.licenses){const card=make('section',undefined,'config-editor');card.append(make('h3',l.active?'Licença vigente':'Revalidação necessária'),message('Séries: '+l.serials.join(', ')),message('Revisão '+l.revision+' · cliente '+l.customerId),message('Validade comercial: '+new Date(l.expiresAt).toLocaleString('pt-BR')),message('Operação offline até: '+new Date(l.offlineUntil).toLocaleString('pt-BR')));page.append(card);}
    }catch(error){if(current())page.replaceChildren(message(error.message));}
  }
  window.mintLicenseSettings={allowed,open,clear(){generation++;$('license-settings-page')?.replaceChildren();}};
})();

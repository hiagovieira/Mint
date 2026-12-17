from pathlib import Path
import html, json, re
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Table, TableStyle, Image, KeepTogether
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_LEFT
from reportlab.lib.pagesizes import A4
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus.tableofcontents import TableOfContents

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'output/manual'; OUT.mkdir(parents=True,exist_ok=True)
chapters=[]
def chapter(title,access,purpose,steps,fields='',notes='',result=''):
    chapters.append(dict(title=title,access=access,purpose=purpose,steps=steps.split('|'),fields=fields,notes=notes,result=result))

chapter('Acesso ao SLI','Tela inicial do endereço fornecido pelo administrador',
'Identificar o operador e aplicar as permissões do seu perfil. Na operação com SQL Server, o acesso usa os usuários já cadastrados no banco do cliente.',
'Abra o endereço do SLI no navegador.|Preencha Usuário e Senha. No celular ainda não vinculado, informe também o Número vinculador gerado pelo computador.|Clique em Entrar no SLI.|Confira o nome do usuário, o perfil e a indicação de conexão no rodapé antes de iniciar.',
'Usuário: login do banco SLI. Senha: credencial desse usuário. Número vinculador: solicitado no primeiro acesso do celular e independente da senha.',
'Se aparecer somente Senha de acesso local, a tela está no modo local isolado ou não reconheceu o modo do servidor. Não crie outro usuário por esse motivo. Atualize com Ctrl + F5 e solicite ao administrador a conferência da versão do servidor e da conexão SQL. Não existe senha padrão descrita neste manual.',
'A área de trabalho é aberta com os acessos permitidos. Uma conta sem permissão não recebe liberação pela ausência de licença.')

chapter('Área de trabalho e navegação','Após entrar no SLI',
'Localizar as funções e distinguir o sistema conectado ao SQL do armazenamento local isolado.',
'Use Visão geral ou a marca SLI para retornar ao painel da planta.|Use o menu superior e os atalhos laterais para abrir Configurações, Cadastros, Banco, Relatórios, Planejamento, Agenda e Módulo.|Use Recolher explorador ou Expandir explorador para ganhar espaço.|Confira SQL Server conectado e o nome do banco no rodapé. Confira também o horário da última atualização.',
'Explorador industrial: árvore da planta. Área central: tela selecionada. Engrenagem: conexão do banco e acesso às licenças para o administrador.',
'Os rótulos F1 a F10 identificam menus; este manual não presume que todas as teclas de função sejam atalhos ativos no navegador. O link avulso Sair foi retirado conforme a configuração solicitada. Não feche o servidor para encerrar apenas uma consulta. Permissões, disponibilidade de gravação e licença são verificações diferentes.',
'A função selecionada aparece na área central. Uma opção oculta ou desabilitada pode ser restrita ao perfil, não um defeito do cadastro.')

chapter('Visão geral da planta','Visão geral',
'Consultar equipamentos, pontos, atividades pendentes e atrasadas, além da comparação entre atividades programadas e executadas.',
'Selecione o Período. Quando usar um intervalo personalizado, informe De e Até.|Selecione a Área / linha e, se necessário, o Equipamento.|Consulte os indicadores e o gráfico de atividades.|Clique em uma atividade da lista de prioridades para consultar os detalhes.|Use Atualizar para recarregar os dados.',
'Período: dia, semana, mês ou intervalo disponível. Planta: contexto da instalação. Área / linha e Equipamento: restringem a consulta. Intervalos personalizados devem respeitar o limite de até 366 dias.',
'O painel usa os agendamentos persistidos e a data de execução informada nesses registros. Ele não é prova de quantidade injetada pelo módulo. Um traço ou Indisponível não equivale a zero. A ausência de permissão ou de dados pode impedir o cálculo.',
'Os números correspondem ao recorte selecionado. Para medições de campo e consumo, consulte Relatórios operacionais ou Descargas detalhadas.')

chapter('Explorador industrial e detalhes','Visão geral > Estrutura industrial',
'Navegar pela hierarquia Planta > Linha / seção > Máquina / equipamento > Componente / ponto, incluindo blocos e grupos.',
'Clique nas setas para expandir os níveis ou use Expandir tudo.|Digite parte do nome ou identificação em Pesquisar na planta.|Clique no item desejado para abrir seus dados na área central.|Use os botões de ação do detalhe ou o menu de contexto do item, quando disponível.|Use Atualizar após alterações ou para buscar dados recentes.',
'Linha / seção: agrupamento industrial. Máquina / equipamento: pertence a uma linha. Ponto: pertence ao equipamento. Bloco: conjunto de pontos vinculado dentro do mesmo equipamento. Grupos de pontos: organização de rotas, diferente de perfis de usuários.',
'Um item exibido em um grupo não é necessariamente uma duplicata do cadastro. Conferir sempre o identificador e o caminho da hierarquia. A edição exige permissões dos níveis envolvidos e gravação habilitada no servidor.',
'O detalhe mostra identificação, situação e referências do item selecionado. Selecionar ou expandir não altera o banco.')

chapter('Linhas e equipamentos','Explorador > selecione Planta ou Linha / seção > ação de adicionar ou editar',
'Criar e manter a estrutura principal antes de cadastrar os pontos de lubrificação.',
'Selecione a planta e escolha Adicionar linha/seção.|Informe número, nome e descrição apresentados no formulário e confira a situação.|Selecione a linha criada e escolha Adicionar Máquina/Equipamento.|Preencha o nome do equipamento, a descrição e os demais campos disponíveis.|Revise o vínculo com a linha, confirme a alteração quando solicitado e salve.|Reabra os detalhes na árvore para conferir o resultado.',
'Número: identificação da linha. Nome e descrição: identificação operacional. Nível de perigo: classificação cadastrada para as mensagens de segurança. Máquina / equipamento: deve estar vinculada à linha correta.',
'A ação Remover ou Desativar pode afetar itens relacionados e exige confirmação. Leia o impacto apresentado na tela antes de confirmar. Não trate a remoção de uma linha como simples ocultação visual. Este manual não executou nenhuma dessas ações.',
'A estrutura fica disponível para vinculação dos pontos. Em conflito de atualização, recarregue e confira novamente, em vez de repetir uma gravação antiga.')

chapter('Pontos e blocos de lubrificação','Explorador > Máquina / equipamento > Adicionar componente/lubrificador ou detalhe do ponto',
'Cadastrar a identificação do ponto e seus parâmetros de lubrificação. Um bloco agrupa pontos vinculados ao mesmo equipamento.',
'Selecione o equipamento correto na árvore.|Abra a ação de adicionar ponto ou a edição de um ponto existente.|Informe nome, RFID e lubrificante; confira equipamento e situação.|Preencha quantidade, unidade, intervalo e pressão de referência conforme a ficha técnica aprovada para esse ponto.|Revise tolerâncias, estado do equipamento e grupo / rota.|Confirme e salve. Para um bloco, use a ação de adicionar ponto ao bloco e confira os vínculos apresentados.',
'Campos disponíveis incluem Quantidade de graxa, Unidade, Intervalo, Unidade do intervalo, Pressão de referência, Tipo individual ou bloco, Tolerância do intervalo, Enchimento inicial, Tolerância de quantidade, Tolerância de pressão, Estado do equipamento, Última lubrificação e Comentário.',
'Não invente valores de pressão, quantidade ou tolerância para concluir o cadastro. Eles dependem do equipamento. O RFID identifica o ponto e deve ser conferido. Cadastrar um ponto no sistema não significa gravar sua tag física nem enviar a rota ao módulo.',
'O ponto aparece no equipamento e pode compor grupos compatíveis para o planejamento.')

chapter('Grupos de pontos e rotas','Cadastros > Grupos de pontos ou árvore na visão de grupos',
'Reunir pontos e linhas para planejamento, respeitando o lubrificante e o estado de operação do equipamento.',
'Abra Grupos de pontos ou selecione Grupos na estrutura.|Escolha adicionar grupo e informe o Nome.|Selecione o Lubrificante e o Estado do equipamento: Parado ou Em operação.|Associe as linhas / seções e os pontos pelas ações disponibilizadas.|Para um grupo existente, use Adicionar máquina no grupo ou Remover máquina no grupo conforme a necessidade.|Salve e confira a composição antes de gerar o planejamento.',
'Nome: identifica o grupo. Linhas / seções: vínculos da estrutura. Lubrificante e Estado do equipamento: condições que devem ser compatíveis entre grupos de uma rota.',
'Grupo de pontos não é grupo de usuários. Remover uma máquina de um grupo altera o vínculo, não deve ser confundido com remover o equipamento da planta. Confira o texto da ação e o impacto antes da confirmação.',
'O grupo pode ser selecionado no Planejamento. Se não houver grupos válidos, a geração da rota ficará indisponível.')

chapter('Listas de cadastros e pesquisa','Cadastros > selecione a lista desejada ou F9 Pesquisa',
'Consultar registros em listas, localizar identificações e abrir os formulários permitidos.',
'Abra a lista de linhas, equipamentos, pontos, lubrificantes, lubrificadores, módulos, grupos ou agendamentos.|Digite nome, código ou identificação no campo Pesquisar.|Use Novo cadastro quando permitido; preencha os campos obrigatórios e clique em Salvar cadastro.|Na pesquisa global, digite o termo para procurar entre os oito cadastros disponíveis.|Para a lista SQL de módulos, lubrificantes e lubrificadores, os atalhos podem abrir diretamente a aba de Configurações correspondente.',
'Novo cadastro: inclusão. Pesquisar: filtro. Exportar CSV: arquivo da entidade. Importar CSV: abre o fluxo de importação, quando suportado pela fonte selecionada.',
'A pesquisa respeita a fonte dos dados e as permissões. Dados locais isolados não são uma cópia automaticamente sincronizada do SQL. Não importe ou recadastre informações no modo local supondo que serão enviadas ao banco do cliente.',
'A lista exibe apenas o que está disponível ao perfil. Nenhum cadastro encontrado pode indicar filtro sem resultado ou fonte diferente.')

chapter('Configurações gerais','F2 Config. > Geral',
'Definir identificação da planta, idioma, sessão, log, unidade padrão e mensagens de segurança.',
'Abra Geral e revise o Nome da planta e o Idioma.|Defina o Tempo de inatividade até aparecer o aviso, entre 0 e 7200 segundos.|Se necessário, ajuste a contagem regressiva após o aviso entre 5 e 300 segundos e use Salvar tempo do aviso.|Confira o tempo limite do módulo, o registro de log e a pasta de log no servidor.|Revise a Unidade padrão e as mensagens de segurança.|Marque Revisei os dados e confirmo esta alteração e clique em Salvar alterações.',
'Inatividade: 600 corresponde a 10 minutos; 0 desativa o aviso e o encerramento por inatividade. Log: salvo no servidor web, não necessariamente no computador do operador. Unidade padrão: gr ou cm³. Nível das mensagens: linha, equipamento ou nenhum nível.',
'Salvar a unidade padrão não converte quantidades de pontos já cadastrados. Use Converter quantidades para isso. Transferir todos os dados aparece controlado pela aplicação e não deve ser interpretado como opção livre de carga parcial. Use Recarregar / cancelar para descartar a edição não salva.',
'As preferências são aplicadas após a gravação. A configuração do aviso possui seu próprio botão de salvar.')

chapter('Padrões de planejamento','F2 Config. > Planejado',
'Definir os dias usados pelo planejamento quando a opção Usar os padrões do F2 estiver selecionada.',
'Selecione os dias em Diariamente.|Escolha o dia em Semanalmente.|Defina dois dias em Duas vezes por semana.|Escolha o Dia mensal / anual e a Semana mensal / anual: primeira, segunda, terceira, quarta ou última.|Marque a confirmação e clique em Salvar alterações.|Ao gerar uma rota, selecione explicitamente o uso dos padrões do F2 para utilizá-los.',
'Diariamente: vários dias. Semanalmente: um dia. Duas vezes por semana: dois dias. Mensal / anual: combinação de dia da semana e posição no mês.',
'Esta tela define padrões; ela não gera ocorrências e não envia nada ao módulo. Um planejamento criado por passos de calendário pode produzir datas diferentes de uma regra por primeira ou última semana do mês.',
'Os padrões ficam disponíveis na tela Planejamento para novas séries. Confira sempre a pré-visualização das datas antes de gravar.')

chapter('Usuários do SLI','F2 Config. > Usuários ou Cadastros > Usuários',
'Criar, editar e desativar usuários do banco SLI. Estas contas não são as contas comerciais do Painel VIJA.',
'Selecione um usuário ou escolha o comando de novo registro disponível na aba.|Informe Login, Nome completo, Perfil e Situação.|Para cadastrar ou trocar senha, preencha Nova senha e Repita a nova senha.|Para manter a senha existente em uma edição, deixe os campos de nova senha em branco.|Marque a confirmação e salve.|Para retirar acesso sem apagar histórico, use a desativação permitida e confirme o impacto.',
'Perfil: grupo de permissões. Situação: Ativo ou Desativado. A senha atual nunca é exibida. A administração exige permissões de configuração e de senhas conforme o perfil.',
'A conta ADMIN é protegida na interface. O sistema exige preservar ao menos um administrador ativo válido. A senha do usuário SQL Server da tela de conexão é diferente da senha de acesso do operador SLI. Não compartilhe credenciais entre operadores.',
'Um usuário ativo pode acessar as funções autorizadas por seu perfil. Mudanças de senha, situação ou direitos podem exigir nova autenticação.')

chapter('Perfis e permissões','F2 Config. > Grupos de usuários ou Cadastros > Perfis de acesso',
'Editar os direitos dos perfis existentes. Os submenus de informação do grupo e de direitos abrem a configuração do mesmo perfil.',
'Selecione o perfil existente e confira seu Nome.|Em Configuração da planta, marque consultar, adicionar, editar e remover para linhas, equipamentos, grupos e pontos.|Em Administração, revise configurar sistema, importar, exportar, backup, restaurar e administrar senhas.|Revise Planejamento, Relatórios e Módulo.|Use Permitir todos ou Negar todos somente quando essa alteração integral da seção for desejada.|Marque a confirmação e salve. Teste o acesso com o usuário do perfil, sem alterar equipamentos.',
'As seis áreas de navegação são Informação de grupo, Direitos árvore, Direitos administração, Direitos planejamento, Direitos relatório de dados e Direitos módulo. A interface atual não oferece criação de novos perfis nessa aba.',
'Uma permissão marcada não implementa uma função ainda indisponível e não substitui licença de módulo. A carga para o equipamento usa o direito de transferência; a descarga usa o direito de carregamento de dados. Evite retirar os direitos do último administrador válido.',
'As permissões passam a limitar menus e APIs. Um botão indisponível pode também depender de conexão salva ou gravação habilitada no servidor.')

chapter('Lubrificadores','F2 Config. > Lubrificadores',
'Manter o cadastro das pessoas identificadas como responsáveis pelas operações de lubrificação.',
'Selecione um registro existente ou adicione um novo.|Informe o Nome e a Situação.|Confira o RFID apresentado, gerado automaticamente pelo sistema.|Marque a confirmação e salve.|Na carga do módulo, selecione o Lubrificador responsável correspondente à operação.',
'Nome: identificação do responsável. RFID: campo somente leitura no formulário. Situação: Ativo ou Desativado.',
'Lubrificador não é necessariamente usuário de acesso ao SLI. Desativar o cadastro não deve ser confundido com apagar usuários fisicamente do módulo. Para isso há uma operação específica de manutenção com confirmação.',
'O responsável ativo pode ser usado nas opções da carga e na identificação dos registros descarregados.')

chapter('Lubrificantes e conversão de unidades','F2 Config. > Lubrificantes e Geral > Converter quantidades',
'Manter produtos e densidades, substituir um produto e converter quantidades da planta quando autorizado.',
'Cadastre o Nome do lubrificante, a Densidade em g/cm³ e a Situação.|Revise e salve com a confirmação marcada.|Para trocar o produto mantendo os vínculos pelo fluxo previsto, abra Substituir lubrificante, preencha o novo produto e revise a operação em todos os registros afetados.|Para mudar quantidades existentes entre gr e cm³, abra Converter quantidades em Geral e escolha a unidade de destino.|Marque a confirmação da operação global e confirme somente após conferir densidades e escopo.',
'Densidade: de 0,01 a 9999, com até duas casas decimais. Conversão para gr: quantidade em cm³ multiplicada pela densidade. Conversão para cm³: quantidade em gr dividida pela densidade. Arredondamento a duas casas.',
'Substituir cria um novo produto, atualiza pontos e módulos vinculados e desativa o anterior. Converter quantidades altera os pontos afetados; não é apenas uma troca de rótulo. Estas ações devem ser planejadas pelo responsável técnico e pelo administrador.',
'Os cadastros e quantidades ficam consistentes com a unidade escolhida. Confira uma amostra de pontos após qualquer conversão.')

chapter('Tipos de ponto e anomalias','F2 Config. > Tipo de componente/ponto de lub. e Lista das anomalias Relatório',
'Manter imagens de tipos de ponto e as descrições de anomalias disponíveis para classificação de registros.',
'Na aba de tipos, selecione um tipo existente para consultar a imagem.|Para adicionar um tipo, escolha uma imagem PNG, JPEG, GIF ou BMP de até 1 MB.|Marque a confirmação e salve. O caminho da imagem é controlado pelo sistema.|Na aba de anomalias, adicione ou selecione uma descrição.|Revise a Descrição da anomalia, confirme e salve.|Na conferência da descarga, selecione a anomalia adequada aos registros com desvio.',
'Tipos: identificação numérica e imagem. Anomalias: identificação e descrição. No novo tipo, o envio da imagem é obrigatório.',
'Uma descrição cadastrada não representa uma medição automática adicional do equipamento. Excluir uma referência pode ser recusado se houver vínculos. Não reutilize uma descrição histórica com um significado diferente sem avaliar o efeito nos relatórios.',
'As referências ficam disponíveis nos cadastros e na validação dos registros, conforme seus vínculos.')

chapter('Cadastro de módulos','F2 Config. > Módulo ou F8 Módulo > Cadastro de módulos',
'Autorizar o equipamento correto por número de série e associá-lo a um lubrificante. Somente uma série coberta por licença válida pode ser cadastrada.',
'Antes de incluir, confira se a licença da instalação contém a série desejada.|Abra novo registro e informe Nome, Lubrificante, Número de série e Situação.|Se usar identificação pela conexão, configure o transporte e leia a série quando o firmware permitir.|Revise os parâmetros técnicos apresentados, marque a confirmação e clique em Adicionar ou Salvar alterações.|Se aparecer Esse módulo não tem licença válida, confira a série e solicite a licença ou revalidação; não substitua a série por outra autorizada.',
'Parâmetros técnicos: Incremento de volume em valor bruto, ADC de pressão zero, ADC de pressão de referência e Pressão de referência em valor bruto. Esses campos são parâmetros de calibração, não valores para ajuste por tentativa.',
'Para excluir definitivamente, a tela exige primeiro desativar e salvar o módulo, além das confirmações específicas. Uma associação USB escolhida manualmente não comprova a identidade física; sem série reportada pelo firmware, operações licenciadas podem ser recusadas.',
'O módulo aparece nas seleções da operação e do acompanhamento. Cadastro não envia carga nem modifica firmware.')

chapter('Conexão com banco local ou servidor','Engrenagem > Banco de dados',
'Definir o SQL Server existente usado pelo SLI. O banco pode estar na mesma máquina ou em outro servidor acessível.',
'Com perfil administrativo, abra Banco de dados.|Informe Servidor / instância e Nome do banco de dados.|Para autenticação SQL, informe Usuário SQL Server e Senha. Para autenticação Windows, marque a opção correspondente.|Clique em Testar conexão e confira a mensagem.|Clique em Salvar conexão para testar e persistir a configuração protegida.|Solicite a reinicialização do servidor web para aplicar a conexão salva e faça novo login.',
'Servidor local: por exemplo SERVIDOR\\SQLEXPRESS. Remoto: nome ou IP e porta configurada pelo administrador. Banco: nome lógico existente, não caminho de arquivo .mdf. Windows: usa a conta que executa o servidor web.',
'Esta tela não instala SQL Server e não cria automaticamente um banco de novo cliente. Banco local significa SQL Server na máquina do cliente, não o modo de dados locais isolados. Salvar não migra dados. Com conexão fixada por variável de ambiente, o salvamento pela tela fica bloqueado. Senha em branco só mantém o segredo conforme as regras do mesmo destino.',
'A mensagem confirma o teste ou indica o erro. Uma conexão salva pode permanecer aguardando reinicialização.')

chapter('Licenças dos módulos VIJA','Engrenagem > Banco de dados > Licenças dos módulos VIJA',
'Importar a autorização assinada para esta instalação e para as séries de módulos indicadas.',
'Copie o Identificador desta instalação.|Envie o identificador e as séries reais ao responsável pelo Painel VIJA.|Receba o arquivo de licença assinado em formato JSON.|Confira o Emissor confiável apresentado. Se faltar chave pública, solicite sua configuração ao administrador do servidor.|Escolha o arquivo e clique em Importar licença.|Confira séries, cliente, revisão, Validade comercial e Operação offline até.',
'Identificador da instalação: deve coincidir com o da emissão. Série: autorização individual por módulo. Validade comercial e limite offline: a operação depende do prazo que terminar primeiro. O arquivo importado deve ter até 300000 bytes.',
'O sistema abre normalmente sem licença; consultas e histórico permanecem disponíveis. Cadastrar módulo e determinadas operações físicas exigem série licenciada. Reimportar o mesmo arquivo não reinicia a janela offline. Para erro de assinatura ou outra instalação, solicite arquivo correto e conferência do emissor; não edite o JSON assinado.',
'A licença aparece como vigente ou com necessidade de revalidação. Renovação e revalidação são emitidas no Painel VIJA e exigem nova importação no cliente.')

chapter('Planejamento de rotas','F6 Planejamento',
'Gerar ocorrências persistidas para grupos compatíveis. O planejamento não envia dados ao equipamento.',
'Informe Nome do planejamento, Data inicial e Periodicidade.|Defina Repetir a cada N unidades, Máximo de ocorrências e, opcionalmente, a data final inclusive.|Selecione os Grupos da rota, com mesmo lubrificante e estado.|Escolha os dias ou Usar os padrões do F2; revise a frequência semanal aplicável.|Escreva o Comentário, se necessário, e clique em Pré-visualizar.|Confira todas as datas. Clique em Gerar planejamento e confirme a gravação.|Use Abrir agenda para conferir; use Nova série para preparar outro conjunto.',
'Periodicidades disponíveis: diária, semanal, mensal por passo calendário, anual e a cada N dias. Máximo: 366 ocorrências. Intervalo N: de 1 a 365 conforme o controle. A data final pode reduzir o total.',
'Nos passos mensais de calendário, uma data como 31/01 pode avançar para 28/02 e depois 28/03. Isso difere da regra de primeira ou última semana do F2. O botão fica marcado como Planejamento gerado após a gravação; não gere outra série apenas por demora de atualização.',
'As ocorrências aparecem na Agenda. Se o servidor não permitir escrita SQL, a tela informa o bloqueio sem efetuar a gravação.')

chapter('Agenda e relatório da rota planejada','F7 Agenda e F4 Relatórios > Relatório de rota',
'Consultar os planejamentos por mês e imprimir a lista de referências de uma rota, sem confundi-la com execução real.',
'Na Agenda, escolha o Mês e clique em Consultar.|Selecione o planejamento no calendário ou na lista.|No relatório da rota, selecione o Planejamento e clique em Abrir relatório.|Confira linha, equipamento, ponto, RFID, lubrificante, quantidade de referência, unidade e pressão de referência.|Revise os totais planejados por lubrificante e unidade.|Use Imprimir relatório e escolha a impressora ou Salvar como PDF no navegador.',
'Agenda: datas persistidas. Relatório: referências dos pontos ativos associados aos grupos da rota. Novo planejamento: atalho para criar uma série.',
'Itens desativados continuam visíveis na Agenda. A quantidade planejada não é quantidade medida nem confirma que um ponto foi executado. Para evidência de campo, use os relatórios das descargas validadas.',
'A impressão identifica o que deveria ser realizado. Uma rota sem pontos ativos exige revisão dos grupos e vínculos.')

chapter('Estatísticas e relatórios operacionais','F5 Estatísticas e F4 Relatórios',
'Consultar indicadores cadastrais e analisar o histórico real de descargas validadas no SQL Server.',
'Em Estatísticas, consulte totais, ativos, pontos sem grupo e ocorrências por mês.|Em Relatórios, informe Data da descarga início e Fim.|Clique em Atualizar painel para consultar o período.|Use Área / linha, Equipamento, Módulo e Lubrificante para restringir o recorte.|Consulte execução registrada, anomalias, não realizados e consumo por unidade.|Use PDF / imprimir ou Exportar Excel; para uma descarga específica, abra Descargas detalhadas.',
'Relatório mensal, Relatório de consumos e Relatório de anomalias abrem o painel operacional compartilhado nesta versão. Os filtros de data consideram a descarga. A exportação inclui os dados e o recorte apresentados.',
'Estatísticas cadastrais não incluem toda a análise histórica. Consumos com unidades diferentes não são somados entre si. A unidade usada no painel pode refletir o cadastro atual, não necessariamente a unidade histórica. Sem descargas validadas no período, não haverá medições para os gráficos. Calibrações e Análise dos KPI não possuem fluxo específico completo identificado no código atual.',
'Os indicadores e arquivos correspondem aos filtros. Após alterar datas, atualize o painel antes de imprimir ou exportar.')

chapter('Conexão com o módulo','F8 Módulo > Conexão com o módulo',
'Configurar a comunicação usada pelas operações. Testar conexão não equivale a carregar uma rota.',
'Selecione Transporte Wi-Fi ou USB.|Em Wi-Fi, informe o IP do módulo acessível a partir do servidor SLI.|Em USB, conecte o equipamento ao servidor, clique em Atualizar portas USB e selecione a porta e a velocidade corretas.|Clique em Salvar conexão quando houver alteração.|Use Testar conexão e, quando disponível, Ler número de série.|Confira o estado apresentado antes de abrir a operação desejada.',
'Porta USB do servidor: a porta pertence à máquina que executa o SLI, não ao computador remoto do navegador. Velocidade USB: use a especificação do equipamento. IP do módulo: endereço da rede apropriada.',
'A confirmação de Wi-Fi resulta do último teste manual, não de monitoramento contínuo. A presença USB pode ser monitorada automaticamente, mas presença não prova prontidão do protocolo. Alterar conexão invalida prévias anteriores. OTA e reinício são restritos a Wi-Fi. Identificação física depende da resposta do firmware.',
'A conexão salva fica disponível para consulta, carga, descarga e manutenção, respeitando direitos e licenças.')

chapter('Carregar dados e rotas no módulo','F8 Módulo > Carregar dados e rotas > Abrir carregamento',
'Transferir os pontos do planejamento para o equipamento. A carga substitui rotas atuais do módulo e preserva os registros de execução segundo o fluxo implementado.',
'Confirme a conexão salva e a série licenciada do equipamento.|Abra o carregamento e selecione Data do planejamento, Planejamento e Lubrificador responsável.|Atualize as opções da carga se houver cadastros novos.|Clique em Consultar pontos e selecione os pontos desejados.|Use a pesquisa ou Selecionar resultados da pesquisa; respeite o limite de 256 pontos por carga.|Clique em Conferir prévia da carga e revise destino, seleção e informações retornadas.|Clique em Enviar carga ao módulo e confirme a substituição das rotas.|Aguarde a resposta final e confira o resultado antes de desconectar.',
'Selecionar todos do planejamento: só aceita o limite de 256. Desmarcar todos: limpa a seleção. Prévia: obrigatória antes do envio e vinculada à versão dos dados e à conexão.',
'A carga altera o equipamento. Mudança de seleção, cadastro ou conexão exige nova conferência. Sem comprovação da série física e licença válida, a operação pode ser recusada, inclusive na USB. Planejar no SLI ou atribuir uma rota ao acompanhamento não substitui esta transferência.',
'A tela apresenta o resultado do envio. Uma mensagem de falha exige diagnóstico; não presuma que uma resposta parcial autoriza repetir sem conferir o destino.')

chapter('Descarregar e validar registros','F8 Módulo > Descarregar e validar registros',
'Ler o que foi registrado em campo, revisar correspondências e gravar no SQL somente os dados validados.',
'Confira a conexão salva. Na USB, selecione a associação do módulo exigida pela tela.|Informe Comentário da descarga, se necessário.|Clique em Ler e conferir registros.|Revise ponto, tag, lubrificador, quantidade, pressão, duração e observação.|Resolva registros sem correspondência nos cadastros. Para registros com desvio, selecione a anomalia e complete ação e comentário quando aplicável.|Clique em Gravar registros validados e digite exatamente a confirmação solicitada.|Aguarde o resultado e consulte o relatório salvo.',
'Ler e conferir: leitura e prévia. Gravar registros validados: persistência no SQL após confirmação. Registros sem correspondência: bloqueiam a gravação até correção.',
'A leitura não apaga os dados do equipamento. A limpeza física é outra operação, não automática. Se não houver registros, a tela mostra Nenhum registro no módulo. Não altere identificadores apenas para forçar correspondência. Descarregar com sucesso e gravar no SQL são etapas distintas.',
'Os registros validados ficam disponíveis no histórico de execução. Sem confirmação de gravação concluída, a leitura não deve ser considerada incorporada ao banco.')

chapter('Consulta e manutenção do módulo','F8 Módulo > Consultar módulo e Tags e limpeza',
'Consultar rotas e tags e executar limpezas específicas quando realmente necessárias.',
'Para verificar conteúdo, use Consultar rotas do módulo.|Para uma tag, use Ler tag e confira a identificação retornada.|Se houver necessidade de apagar a tag lida, use Apagar tag e digite a confirmação específica.|Para limpar rotas, planta ou usuários, selecione somente a ação necessária.|Leia o destino e o escopo, confirme a frase solicitada e aguarde a resposta.',
'Apagar tag: exige leitura prévia. Limpar rotas, Limpar planta e Limpar usuários: ações independentes e restritas a direitos de manutenção e configuração. A série e a licença são verificadas antes de alterações físicas.',
'Estas ações apagam informações do equipamento. Não são necessárias para simplesmente visualizar relatórios. A descarga não faz limpeza automática. Não use Limpar usuários para apenas desativar um operador no banco SLI. Os subitens antigos de sincronização e limpeza podem permanecer no menu sem abrir uma operação dedicada; use apenas os cartões efetivamente implementados em F8.',
'A resposta informa o resultado da ação selecionada. Preserve as evidências da descarga antes de qualquer limpeza de manutenção.')

chapter('Firmware e reinício do módulo','F8 Módulo > Firmware e reinício ou manutenção na configuração de módulos',
'Executar atualização OTA e reinício usando uma conexão Wi-Fi salva e permissões apropriadas.',
'Confira o IP, a série do módulo e a conexão Wi-Fi salva.|Receba do responsável técnico o arquivo de firmware compatível com o equipamento.|Selecione o arquivo de até 16 MB.|Digite exatamente a frase mostrada, no formato ENVIAR FIRMWARE PARA seguido do IP.|Clique em Enviar firmware OTA, revise a confirmação final e aguarde a resposta.|Para reinício separado, use Reiniciar módulo e digite a frase REINICIAR MODULO seguida do IP solicitado.',
'Firmware OTA: arquivo binário fornecido para o equipamento correto. Confirmação digitada: deve coincidir com o destino salvo. Perfil: precisa permitir manutenção correspondente.',
'Atualizar firmware altera o equipamento; não é procedimento de rotina para corrigir licença ou cadastro. OTA e reinício não estão disponíveis pela USB nessa interface. Conexão alterada e não salva mantém os controles bloqueados. Mantenha alimentação e comunicação adequadas durante a manutenção.',
'A tela informa a resposta da operação. Após a manutenção, teste novamente a conexão e confira a identificação antes de retomar a operação.')

chapter('Relatórios detalhados de execução','F4 Relatórios > Descargas detalhadas ou acesso aos relatórios de execução',
'Abrir as descargas já gravadas e conferir as medições por ponto.',
'Clique em Consultar relatórios.|Selecione um Relatório salvo. Use Página anterior ou Próxima página quando necessário.|Clique em Abrir relatório.|Confira identificação, data, comentário e totais de registros normais, anomalias e não realizados.|Revise linha, equipamento, ponto, lubrificador, quantidade, pressão, duração, anomalia / ação e comentário.|Clique em Imprimir relatório para gerar papel ou PDF pelo navegador.',
'A lista é paginada em grupos de 50. A consulta usa registros já validados no SQL e não precisa reler o equipamento.',
'Este é o histórico de execução, diferente do relatório da rota planejada. Se uma descarga recém-lida não aparecer, confirme se a etapa Gravar registros validados foi concluída. A ausência de licença não elimina o histórico e não bloqueia esta consulta.',
'A impressão apresenta os dados da descarga selecionada. Verifique o número e a data do relatório antes de arquivar.')

chapter('Vinculação de área módulo e telefone','F2 Config. > Vinculação',
'Associar um planejamento ao acompanhamento e preparar o telefone que coletará os dados da rota.',
'Em Área, módulo e rota, selecione Área, Módulo cadastrado e Planejamento.|Clique em Atribuir planejamento à rota ou selecione uma rota existente e use Carregar vínculo.|Informe o IP Wi-Fi do módulo e a Origem da coleta no computador; salve a conexão.|Use Testar conexão neste dispositivo para conferir a rede do dispositivo atual.|Clique em Gerar vínculo e copie o Número vinculador.|No primeiro login do celular, use o mesmo endereço HTTPS do SLI, usuário, senha e o número gerado.|Confira a indicação de Telefone vinculado e use Abrir Rota em campo.',
'Número vinculador: uso único e validade de 10 minutos. Origem: navegador deste dispositivo por Wi-Fi ou servidor local de teste com conexão do F8. A edição do vínculo é reservada ao operador que atribuiu a rota.',
'Atribuir planejamento não envia carga nem modifica a placa. O celular precisa alcançar o servidor SLI e o módulo pela rede adequada; 127.0.0.1 no celular aponta para o próprio aparelho. O teste do computador não prova conectividade do telefone. Desvincular telefone exige confirmação e preserva registros.',
'O vínculo permanece no navegador do telefone e pode ser usado em novas rotas do mesmo módulo e área. Permissão de localização é uma autorização separada.')

chapter('Rota em campo e coleta','Rota em campo ou Configurações > Vinculação > Abrir Rota em campo',
'Acompanhar a execução por áreas e pontos usando registros válidos do módulo e a vinculação configurada.',
'Selecione uma rota e clique em Abrir acompanhamento.|Confira módulo, área, planejamento e telefone vinculados.|No dispositivo coletor, confira o IP e teste a conexão quando o botão estiver disponível.|Use Conectar e iniciar coleta ou Retomar coleta.|Acompanhe áreas, pontos concluídos, pendentes, tempos e mensagens da Fila local.|Use Pausar coleta quando precisar interromper. Para continuar, retome na mesma rota e confira o estado.',
'Resumo: status da rota, áreas, pontos e módulo. Lista de áreas: expande os equipamentos e pontos. Fila local: indica os eventos aguardando processamento. Cartões de módulos e telefones: permitem acompanhar outras rotas autorizadas no computador.',
'Mantenha a tela aberta: o navegador pode suspender a coleta com a tela bloqueada. A primeira leitura estabelece uma referência; registros antigos não concluem automaticamente checkpoints. Um ponto não deve ser tratado como concluído apenas porque o telefone está próximo. Durante falta de rede, acompanhe a fila e confirme a sincronização após o retorno.',
'As conclusões e tempos exibidos dependem dos registros aceitos. A rota em acompanhamento não substitui a conferência e gravação da descarga no SQL.')

chapter('Mapa e cadastro de PME','Rota em campo > recursos de mapa e Cadastrar PME quando disponíveis',
'Salvar a referência geográfica de um ponto já cadastrado e relacionar equipamentos à sequência visual da rota. PME significa Ponto Mapa Equipamento.',
'No dispositivo autorizado, habilite a localização solicitada pelo navegador.|Abra Cadastrar PME.|Selecione a Área, o Equipamento e o Ponto existentes na planta.|Clique em Capturar localização e confira a referência apresentada.|Clique em Confirmar PME.|No computador, consulte PMEs cadastrados; use a pesquisa e Atualizar cadastros.|Em Vincular PMEs à rota, escolha a referência de cada equipamento, marque a confirmação e salve.',
'PME: referência geográfica cadastrada. Ligação PME: linha azul tracejada. Percurso GPS: linha verde. Ver ligação PME: ajusta a visualização das referências.',
'Capturar PME não inicia coleta nem conclui pontos. A ligação em linha reta é referência visual, não caminho transitável nem navegação segura dentro da planta. Mudanças de cor dependem de registros válidos do módulo. A captura pode depender de HTTPS, permissão de localização e precisão disponível no dispositivo.',
'As referências podem ser visualizadas no acompanhamento. Se a posição estiver incorreta, não confirme a captura; revise a autorização e a localização antes de salvar.')

chapter('Importação exportação e backup','Banco > Importação de dados ou Exportação de dados e listas > Exportar CSV',
'Transferir arquivos no formato suportado e distinguir um snapshot web de um backup real do SQL Server.',
'Para exportar, escolha a entidade e Baixar dados CSV ou Exportar CSV.|Para preparar importação suportada, use Baixar modelo CSV e mantenha o cabeçalho técnico.|Preencha o arquivo em UTF-8, separado por ponto e vírgula, com referências existentes.|Na tela de importação habilitada, selecione o CSV de até 1 MB e clique em Importar arquivo.|Confira a quantidade criada e ignorada ou a mensagem de erro.|Para backup SQL do cliente, solicite a rotina administrativa própria do SQL Server.',
'CSV de importação: não sobrescreve registros existentes; duplica apenas conforme as regras do sistema e ignora duplicatas idênticas. Qualquer erro cancela o lote inteiro. IDs de exportação só são aceitos nas condições verificadas pelo importador.',
'A importação CSV e o backup JSON web não estão integrados como gravação / backup do SQL nessa interface atual. Planilhas Excel e Importação árvore Excel não são importadas diretamente. Exportar árvore e Restaurar base de dados não possuem fluxo completo identificado. O JSON web não contém o banco SQL, senhas, cookies ou chaves e não serve para restaurar toda a instalação.',
'Use o arquivo baixado apenas para a finalidade informada pela tela. Para novo cliente, instalação do SQL, criação do banco e migração devem ser feitas pelo procedimento técnico do instalador, não por esta importação.')

chapter('Painel VIJA clientes e módulos','Aplicação administrativa separada Painel VIJA',
'Gerenciar os clientes e as séries usadas na emissão de licenças. Este painel não usa as contas do banco SLI do cliente.',
'Abra o endereço do Painel VIJA fornecido ao responsável e entre com a conta aprovada.|Na Visão geral, confira clientes, módulos, licenças vigentes, vencimentos e atividades.|Em Clientes, cadastre ou edite nome / razão social, documento, contato, e-mail e observações.|Em Módulos, cadastre a série única, o cliente, a unidade / planta, o modelo e as observações.|Para transferir um módulo de cliente, utilize a ação específica, revise o vínculo anterior e confirme.',
'A série é única globalmente no painel. A edição de metadados não troca a série nem o cliente. A transferência fica registrada e pode ser bloqueada enquanto houver licença vigente.',
'A instalação local de referência usa a porta 5081; o SLI usa a porta 5080. Endereços locais não são públicos. Em instalação com administrador existente, use sua conta normal. O acesso temporário de uma instalação nova aparece apenas no terminal local e serve à configuração inicial, não a um acesso paralelo.',
'Cliente e módulo ficam disponíveis para emissão. Cadastrar uma série no painel ainda não instala a licença no SLI do cliente.')

chapter('Painel VIJA licenças e histórico','Painel VIJA > Licenças e Histórico',
'Emitir, revalidar, renovar ou revogar arquivos assinados e registrar as operações comerciais.',
'Em Licenças, selecione o Cliente.|Cole exatamente o Identificador da instalação copiado do SLI.|Selecione as séries autorizadas e informe validade e prazo offline.|Emita a licença e baixe o JSON assinado.|Entregue o arquivo ao administrador do cliente para importação no SLI.|Para estender apenas a janela offline, use Revalidar. Para ampliar a validade comercial, use Renovar e entregue o novo arquivo.|Consulte Histórico para conferir responsável, ação, referência e data.',
'Baixar chave pública: distribui somente a chave pública do emissor para configuração do cliente. Revogar: registra a revogação e bloqueia novos downloads conforme as regras do painel. Renovar e revalidar geram nova revisão assinada.',
'A integração atual é por arquivo, sem bloqueio remoto imediato. Revogar no painel não retira instantaneamente um arquivo já importado pelo cliente; ele continua sujeito à própria validade e janela offline. Não entregue a chave privada ao cliente. Importar uma licença de outra instalação será recusado.',
'O arquivo novo deve ser importado no SLI para produzir efeito no cliente. O histórico permanece disponível para auditoria.')

chapter('Painel VIJA usuários e aprovações','Painel VIJA > Usuários e aprovações ou acesso > Solicitar novo usuário',
'Controlar quem acessa a central de licenças, com aprovação e configuração do envio de solicitações.',
'O responsável configura a caixa aprovadora e a conta de envio na tela administrativa.|Se usar Enviar e-mail de teste, confirme que haverá envio real ao endereço salvo.|O interessado preenche Solicitar novo usuário na tela de acesso.|O aprovador abre o link recebido, revisa a solicitação e escolhe Aprovar ou Rejeitar com confirmação.|Em falha de envio, o responsável consulta a situação e usa reenviar quando necessário.|Após aprovação, o usuário entra no Painel VIJA com sua própria credencial.',
'Solicitação: conta pendente sem acesso antes da decisão. Link: uso único e validade de 24 horas. Responsável: único autorizado a alterar a configuração sensível de envio e administrar a lista de aprovações.',
'Na implantação local, o link deve ser aberto no computador que executa o painel. Não publique o endereço de loopback como acesso remoto. Configurar ou salvar a conta de envio não significa que o teste foi enviado. Nunca registre senha de e-mail no manual ou compartilhe pelo chat.',
'Somente a conta aprovada recebe acesso comercial. A aprovação no Painel VIJA não cria usuários no banco SLI dos clientes.')

chapter('Mensagens e solução de problemas','Qualquer tela do SLI',
'Interpretar bloqueios sem perder dados ou repetir alterações desnecessárias.',
'Esse módulo não tem licença válida: confira a série, o identificador da instalação e os dois prazos da licença; solicite emissão ou revalidação e importe o JSON correto.|Licença inválida, assinatura não confiável ou outra instalação: confira emissor e destino com o administrador. Não edite o arquivo.|Chave pública não configurada: o administrador precisa instalar a chave pública do emissor confiável no servidor.|Seu perfil não tem permissão: solicite revisão dos direitos; licença não concede permissão de usuário.|Janela desatualizada ou conflito de versão: feche a edição, recarregue e confira os valores atuais antes de salvar.|SQL Server indisponível: confira o serviço, a rede e a configuração do banco com o administrador.|Sem registros ou nenhum cadastro encontrado: confira filtros, datas, fonte e se a descarga foi realmente gravada.',
'Para suporte, registre tela, horário, ação realizada e texto completo do erro. Informe série e identificação da instalação somente ao responsável autorizado. Não envie senhas nem chaves privadas.',
'Não apague App_Data, a identidade da instalação ou arquivos de licenciamento para tentar resolver bloqueios. Não altere o relógio do computador para estender licença. Não limpe o módulo como primeira tentativa de resolver uma falha de consulta.',
'Corrija a causa indicada e repita somente a etapa necessária. Se o resultado de uma gravação for incerto, confira os dados existentes antes de reenviar.')

chapter('Rotina recomendada e encerramento','Sequência operacional diária',
'Organizar a operação sem confundir cadastro, planejamento, carga, execução e histórico.',
'No início, entre com seu usuário, confira o banco conectado e revise a licença da série que será usada.|Confira planta, pontos, lubrificantes, grupos e lubrificador responsável.|Gere ou consulte o planejamento e confira a rota impressa.|Configure a conexão, leia a identificação e confira a prévia antes de enviar a carga.|Se houver acompanhamento, atribua a rota, vincule o telefone e teste a coleta.|Após o campo, leia os registros, resolva pendências e grave a descarga validada.|Consulte o relatório salvo e confira o histórico antes de qualquer manutenção de limpeza.|Feche as edições pendentes e encerre o acesso conforme o procedimento do cliente. Não desligue o servidor compartilhado para apenas sair de uma estação.',
'Responsável técnico: parâmetros de lubrificação e manutenção. Administrador SLI: usuários, banco e importação da licença. Responsável VIJA: emissão e revalidação. Operador: execução e conferência dentro do perfil.',
'Os procedimentos deste manual foram documentados por leitura da implementação. A produção do manual não fez gravações no banco do cliente, emissão de licença, envio de e-mail nem comunicação com módulos físicos. Os exemplos são orientativos; a operação real depende do ambiente instalado.',
'A sequência termina com a descarga confirmada no banco e o relatório conferido, não apenas com o envio da rota ao equipamento.')

# Documento único em HTML editável e PDF para impressão.
fontdir=Path('C:/Windows/Fonts')
for n,f in [('Manual','arial.ttf'),('ManualBold','arialbd.ttf')]:
    pdfmetrics.registerFont(TTFont(n,str(fontdir/f)))
styles=getSampleStyleSheet()
styles.add(ParagraphStyle(name='BodyManual',fontName='Manual',fontSize=10.6,leading=15,spaceAfter=8,textColor=colors.HexColor('#25384A')))
styles.add(ParagraphStyle(name='TitleManual',fontName='ManualBold',fontSize=30,leading=36,textColor=colors.HexColor('#102F48'),spaceAfter=15))
styles.add(ParagraphStyle(name='ChapterManual',fontName='ManualBold',fontSize=19,leading=24,textColor=colors.HexColor('#102F48'),spaceAfter=12,keepWithNext=True))
styles.add(ParagraphStyle(name='SubManual',fontName='ManualBold',fontSize=11.5,leading=16,textColor=colors.HexColor('#087BB5'),spaceBefore=9,spaceAfter=6,keepWithNext=True))
styles.add(ParagraphStyle(name='SmallManual',fontName='Manual',fontSize=8.6,leading=12,textColor=colors.HexColor('#536779'),spaceAfter=6))
styles.add(ParagraphStyle(name='StepManual',parent=styles['BodyManual'],leftIndent=18,firstLineIndent=-18,spaceAfter=7))
styles.add(ParagraphStyle(name='TOCManual',fontName='Manual',fontSize=10,leading=14,leftIndent=0,firstLineIndent=0,spaceBefore=3))
styles.add(ParagraphStyle(name='TableManual',fontName='Manual',fontSize=8.3,leading=11,textColor=colors.HexColor('#35495A')))
styles.add(ParagraphStyle(name='BrandManual',fontName='ManualBold',fontSize=56,leading=65,textColor=colors.HexColor('#087BB5'),spaceAfter=2))

class ManualDoc(SimpleDocTemplate):
    def afterFlowable(self,f):
        if isinstance(f,Paragraph) and f.style.name=='ChapterManual' and (re.match(r'^\d{2}\s',f.getPlainText()) or f.getPlainText() in ['Índice completo de menus','Escopo e controle da edição']):
            title=f.getPlainText();key='cap-'+str(self.seq.nextf('chapter'))
            self.canv.bookmarkPage(key);self.canv.addOutlineEntry(title,key,0)
            self.notify('TOCEntry',(0,title,self.page,key))

def esc(s):return html.escape(s)
def p(s,style='BodyManual'):return Paragraph(esc(s),styles[style])
def footer(c,d):
    c.saveState();w,h=A4
    if d.page>1:
        c.setFillColor(colors.HexColor('#102F48'));c.setFont('ManualBold',8);c.drawString(43,h-31,'SLI  |  MANUAL DE OPERAÇÃO')
        c.setStrokeColor(colors.HexColor('#D7E2EA'));c.line(43,h-40,w-43,h-40)
    c.setFont('Manual',8);c.setFillColor(colors.HexColor('#536779'));c.drawString(43,27,'Edição 1.0  •  07 dezembro 2026');c.drawRightString(w-43,27,str(d.page));c.restoreState()

story=[]
logo=ROOT/'web/wwwroot/assets/sli-logo.png'
from PIL import Image as PILImage
im=PILImage.open(logo);lw=240;lh=lw*im.height/im.width
story += [Spacer(1,50),p('SLI','BrandManual'),p('SISTEMA DE LUBRIFICAÇÃO INTELIGENTE','SmallManual'),Spacer(1,48),p('Manual de operação','TitleManual'),p('Procedimentos de cada tela','ChapterManual'),Spacer(1,16),p('Operação do SLI Web e orientação administrativa do Painel VIJA.'),p('Acesso • Planta • Cadastros • Planejamento • Módulos • Relatórios • Licenças'),Spacer(1,22),p('Edição 1.0  |  07 de dezembro de 2026','SubManual'),p('Base documental: implementação disponível no projeto nesta data. Os menus e botões visíveis dependem do perfil, do ambiente e da versão que estiver em execução.'),p('Manual de uso e consulta. Não substitui a ficha técnica dos equipamentos nem o procedimento técnico de instalação.'),PageBreak()]
story+=[p('Como usar este manual','ChapterManual'),p('Consulte o capítulo da tela desejada e siga a sequência indicada. Cada capítulo informa o acesso, a finalidade, os passos, os campos e os pontos de atenção. As instruções descrevem funções identificadas na implementação; uma opção de menu preservada sem operação dedicada é indicada como limite, não como função pronta.'),p('Diferenças importantes','SubManual')]
for s in [
    'SLI Web é a aplicação operacional do cliente. Painel VIJA é a central separada de emissão de licenças.',
    'SQL Server local significa banco SQL na máquina do cliente. Dados locais isolados são outro armazenamento e não sincronizam automaticamente com o SQL.',
    'Licença válida autoriza séries. Perfil de acesso autoriza pessoas. A disponibilidade de escrita é uma terceira condição, controlada no servidor.',
    'Cadastro não é carga. Planejamento não é execução. Prévia de descarga não é gravação. Relatório planejado não comprova medição.',
    'As telas podem ter nomes abreviados. O índice de menus no final relaciona cada entrada de navegação à seção do manual ou à limitação atual.'
]:story.append(p('• '+s))
story += [p('Sequência principal','SubManual'),p('Entrar / conferir cadastros / planejar / conferir prévia e carregar módulo / executar em campo / ler e validar descarga / gravar no SQL / consultar relatório.'),p('Preservação de dados','SubManual'),p('Remoções, substituições, conversões, carga de rotas, limpezas e firmware devem ser revisados antes da confirmação. A ausência de licença não elimina consultas ou histórico. O manual não contém senhas, chaves privadas ou dados reais de clientes.'),PageBreak(),p('Sumário','ChapterManual')]
toc=TableOfContents();toc.levelStyles=[styles['TOCManual']];toc.dotsMinLevel=0;story += [toc,PageBreak()]
for i,c in enumerate(chapters,1):
    story += [p(f'{i:02d}  {c["title"]}','ChapterManual'),p('Acesso: '+c['access'],'SmallManual'),p(c['purpose']),p('Como operar','SubManual')]
    for n,s in enumerate(c['steps'],1):story.append(p(f'{n}.  {s}','StepManual'))
    for heading,key in [('Campos e controles','fields'),('Atenção e limites','notes'),('Resultado esperado','result')]:
        if c[key]:story += [p(heading,'SubManual'),p(c[key])]
    story.append(PageBreak())

# Todas as entradas navegáveis, inclusive as que não possuem operação dedicada.
nav=json.loads((ROOT/'web/wwwroot/navigation.json').read_text(encoding='utf-8-sig'))
rows=[]
def walk(items,parent=''):
    for x in items:
        if x.get('separator') or not x.get('route'):continue
        path=(parent+' > ' if parent else '')+x.get('label','')
        id=x.get('id',''); status=''
        if id=='testToolStripMenuItem1':status='Encerramento conforme versão e apresentação do menu; cap. 2 e 35.'
        elif id.startswith('rights-') or id=='config-Groupes':status='Perfis e permissões; cap. 12.'
        elif id.startswith('config-') or id=='configToolStripMenuItem':
            names={'config-tabPage1':'9','config-tabPage2':'10','config-tabPage3':'11','config-tabGreaseUser':'13','config-tabPage4':'14','config-tabPage5':'15','config-tabPage6':'16','config-tabPage7':'15'}
            status='Configurações; cap. '+names.get(id,'9 a 16')+'.'
        elif id in ['rapportToolStripMenuItem','ReportIndex-LRapportMens','ReportIndex-LRapportCons','ReportIndex-LRapportAnom']:status='Painel operacional compartilhado; cap. 21.'
        elif id=='ReportIndex-LRapportData':status='Relatório planejado; cap. 20.'
        elif id in ['ReportIndex-LRapportCalib','ReportIndex-LAnalyse']:status='Sem fluxo específico completo identificado; não presumir operação disponível.'
        elif id=='moduleToolStripMenuItem':status='Tela de operações implementada; cap. 22 a 27.'
        elif id.startswith('ChoixActionModule-') or id=='module-clean':status='Entrada sem abertura dedicada nesta navegação; usar cartões da tela F8, cap. 22 a 27.'
        elif id=='planificationToolStripMenuItem1':status='Planejamento; cap. 19.'
        elif id=='calendarToolStripMenuItem':status='Agenda; cap. 20.'
        elif id=='statistiqueToolStripMenuItem':status='Indicadores cadastrais; cap. 21.'
        elif id=='searchToolStripMenuItem':status='Pesquisa global; cap. 8.'
        elif id=='helpToolStripMenuItem':status='Ajuda informativa; princípios no cap. 2.'
        elif id=='restaurationBaseDeDonnéesToolStripMenuItem':status='Restauração não disponível pelo fluxo web atual; cap. 31.'
        elif id in ['ExportArborescenceToolStripMenuItem','importationArborescenceToolStripMenuItem','créationFichierTypeToolStripMenuItem']:status='Árvore Excel ou arquivo de árvore sem fluxo completo atual; cap. 31.'
        elif id=='backupBaseDeDonnéesToolStripMenuItem':status='Snapshot web isolado; não é backup SQL; cap. 31.'
        elif any(k in id for k in ['importation','créationFichierType','exportation','machinesToolStripMenuItem3','composantsToolStripMenuItem4','nipplesToolStripMenuItem','lubrifiantsToolStripMenuItem3']):status='Arquivos e modelos quando suportados; limites SQL no cap. 31.'
        elif parent.startswith(('Banco','Importação')) or id=='databaseToolStripMenuItem':status='Agrupador do menu Banco; cap. 31. A conexão fica na engrenagem, cap. 17.'
        elif x.get('children'):status='Agrupador; selecione uma ação implementada.'
        else:status='Ações contextuais da planta; cap. 4 a 7. Usar botões do item selecionado.'
        rows.append((path,status));walk(x.get('children',[]),path)
walk(nav['menus']);walk(nav['contexts'])

# Referências numéricas determinadas pelas posições reais, não por suposição.
# Os capítulos de encerramento são 36; cap. de arquivos é 31 na composição acima?
titles={c['title']:i for i,c in enumerate(chapters,1)}
# Atualiza referências de índice a partir de destinos sem depender de edição manual.
replacements={
 'cap. 2 e 35.':f"cap. 2 e {titles['Rotina recomendada e encerramento']}.",
 'cap. 31.':f"cap. {titles['Importação exportação e backup']}.",
 'cap. 22 a 27.':f"cap. {titles['Conexão com o módulo']} a {titles['Relatórios detalhados de execução']}.",
}
rows=[(a,next((b.replace(k,v) for k,v in replacements.items() if k in b),b)) for a,b in rows]
story += [p('Índice completo de menus','ChapterManual'),p('Relação das entradas com rota no arquivo de navegação. Agrupadores não são telas adicionais. Uma entrada preservada no menu não garante a existência de operação própria. Os cartões implementados e as permissões da instalação prevalecem.')]
data=[[p('Menu ou contexto','TableManual'),p('Operação ou referência','TableManual')]]
for a,b in rows:data.append([p(a,'TableManual'),p(b,'TableManual')])
tab=Table(data,colWidths=[255,254],repeatRows=1,hAlign='LEFT')
tab.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#E6F0F5')),('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.white,colors.HexColor('#F6F8FA')]),('GRID',(0,0),(-1,-1),.4,colors.HexColor('#D9E1E7')),('VALIGN',(0,0),(-1,-1),'TOP'),('LEFTPADDING',(0,0),(-1,-1),8),('RIGHTPADDING',(0,0),(-1,-1),8),('TOPPADDING',(0,0),(-1,-1),6),('BOTTOMPADDING',(0,0),(-1,-1),6)]));story += [tab,PageBreak()]
story += [p('Escopo e controle da edição','ChapterManual'),p('Esta edição descreve a implementação disponível em 07 de dezembro de 2026. O servidor em execução pode exigir reinicialização para carregar alterações de backend. Arquivos antigos de documentação não prevalecem sobre o comportamento atual do código.'),p('Fontes internas verificadas','SubManual')]
for s in ['web/wwwroot/index.html e navigation.json: estrutura de telas e menus.','web/wwwroot/app.js, shell-ui.js, plant-tree.js e dashboard.js: acesso, navegação, árvore e indicadores.','web/ConfigurationSchema.cs e wwwroot/configuration.js: campos, abas e confirmações.','web/wwwroot/workflows.js e reports.js: planejamento, agenda, arquivos e relatórios.','web/wwwroot/module.js e hardware.js: conexão, carga, descarga e manutenção.','web/wwwroot/linking.js, phone-pairing.js, tracking.js, pme.js e pme-navigation.js: vínculo, acompanhamento e mapa.','web/wwwroot/database-settings.js, license-settings.js e web/Documentation/LICENCAS_VIJA.md: banco e licenciamento.','vija-admin/README.md: operação da central administrativa e limites da implantação local.']:
    story.append(p('• '+s,'SmallManual'))
story += [p('O que não foi realizado','SubManual'),p('A elaboração não testou procedimentos físicos em módulos, não alterou o banco SQL operacional, não emitiu licenças e não enviou e-mails. O documento não certifica o instalador em uma máquina nova nem uma implantação remota HTTPS. Ações indisponíveis são explicitamente indicadas.'),p('Arquivos entregues','SubManual'),p('PDF para leitura e impressão e HTML para consulta, busca no navegador e atualização editorial. Ambos derivam da mesma base de capítulos.')]

pdf=OUT/'Manual_de_Operacao_SLI.pdf'
doc=ManualDoc(str(pdf),pagesize=A4,rightMargin=43,leftMargin=43,topMargin=57,bottomMargin=49,title='Manual de operação do SLI',author='SLI',pageCompression=1)
doc.multiBuild(story,onFirstPage=footer,onLaterPages=footer)

parts=['<!doctype html><html lang="pt-BR"><meta charset="utf-8"><title>Manual de operação do SLI</title><style>body{font-family:Arial,sans-serif;color:#25384a;max-width:920px;margin:48px auto;line-height:1.6;padding:0 24px}h1,h2{color:#102f48}h3{color:#087bb5}section{page-break-before:always;margin-top:48px}li{margin-bottom:10px}table{border-collapse:collapse;font-size:13px}td,th{border:1px solid #d9e1e7;padding:10px;text-align:left}th{background:#e6f0f5}nav a{display:block}small{color:#536779}@media print{body{margin:0;max-width:none;font-size:11pt}nav{page-break-after:always}a{color:inherit;text-decoration:none}}</style><h1>Manual de operação do SLI</h1><p>Sistema de Lubrificação Inteligente • Edição 1.0 • 07 dezembro 2026</p><p>Procedimentos das telas implementadas e limites da versão. Banco SQL local não é o mesmo que armazenamento local isolado. Licença, perfil e disponibilidade de escrita são condições distintas.</p><nav><h2>Sumário</h2>']
for i,c in enumerate(chapters,1):parts.append(f'<a href="#cap{i}">{i:02d} {esc(c["title"])}</a>')
parts.append('</nav>')
for i,c in enumerate(chapters,1):
    parts.append(f'<section id="cap{i}"><h2>{i:02d} {esc(c["title"])}</h2><small>Acesso: {esc(c["access"])}</small><p>{esc(c["purpose"])}</p><h3>Como operar</h3><ol>')
    parts.extend('<li>'+esc(s)+'</li>' for s in c['steps']);parts.append('</ol>')
    for heading,key in [('Campos e controles','fields'),('Atenção e limites','notes'),('Resultado esperado','result')]:parts.append(f'<h3>{heading}</h3><p>{esc(c[key])}</p>')
    parts.append('</section>')
parts.append('<section><h2>Índice completo de menus</h2><table><tr><th>Menu ou contexto</th><th>Operação ou referência</th></tr>')
for a,b in rows:parts.append(f'<tr><td>{esc(a)}</td><td>{esc(b)}</td></tr>')
parts.append('</table></section><p>Documentado por leitura da implementação. Não foram executados comandos em equipamentos nem gravações no banco operacional para produzir este manual.</p></html>')
(OUT/'Manual_de_Operacao_SLI.html').write_text('\n'.join(parts),encoding='utf-8')
(OUT/'conteudo_manual.json').write_text(json.dumps(chapters,ensure_ascii=False,indent=2),encoding='utf-8')
print(f'PDF: {pdf}\nCapítulos: {len(chapters)}\nEntradas navegáveis documentadas: {len(rows)}')
for title,n in titles.items():print(f'{n:02d} {title}')

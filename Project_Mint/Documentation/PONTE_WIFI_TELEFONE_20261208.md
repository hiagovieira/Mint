# Telefone → SLI → módulo Wi-Fi

## Diagnóstico e correção

O telefone estava vinculado ao cadastro 2606282, configurado para 192.168.25.71. A API desse IP informou 2606284 em consultas independentes. O usuário confirmou manter 2606284. O telefone também registrou `Load failed` no acesso HTTP direto; essa mensagem, isoladamente, não distingue rede, CORS e bloqueio do navegador.

Foi implementado um caminho de leitura pelo servidor para rotas explicitamente configuradas com `mode=server`. No celular, a configuração salva passa a ser respeitada, em vez de forçar sempre `browser`.

- `POST /tracking/run/{id}/module-read`: autenticação, direitos, vínculo com o dispositivo e módulo/área, GPS atual quando exigido.
- IP e série são obtidos do cadastro da rota, nunca do corpo enviado pelo navegador.
- O servidor consulta a série por Wi-Fi antes dos registros; divergência gera 412 e impede atribuição de dados.
- A série é conferida novamente após a leitura.
- Não muda a configuração global do F8, não usa USB como fallback e não permite comandos de escrita.
- `probe=true` faz somente identificação.
- O modo direto pelo navegador continua disponível quando explicitamente configurado.

## Alteração autorizada

Encerrado o vínculo do telefone com 2606282 e gerado novo código de inscrição para o cadastro 2606284/área PLTCM/ENTRADA. A entrada do usuário com o novo código é necessária para gravar o cookie correto no celular. Históricos não foram removidos nem migrados entre módulos.

Backup anterior: `output/hardware-backups/phone-rebind-20261208-200256Z/`. O backup contém dados internos de vínculo; não deve ser publicado.

## Validação

- 226 testes simulados de módulo aprovados.
- 148 testes HTTP isolados de acompanhamento aprovados.
- Teste DOM do celular confirmou leitura e teste pela ponte, sem iframe HTTP direto.
- Testes de GPS, execução, duração e coletor direto aprovados.
- Leitura física somente leitura: `output/communication-validation/wifi-bridge-20261208-200136Z/`: série 2606284, zero registros, sem ModuleStatus.
- Nenhuma limpeza, carga ou instalação de firmware nesta alteração.

Pendente: confirmar a sessão e a primeira leitura real do telefone após a nova inscrição. O firmware original continua sem feedback do usuário atual; a ponte não inventa nome ou estado de lubrificação.

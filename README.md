@@ -6,93 +6,116 @@
# Questionário

1. Cite 6 fatores do Twelve-Factor App e explique cada um deles.

**Resposta:**
Base de Código versionada em sistemas de controle de versão Git, Azure.
Dependências: dependências são bibliotecas dependentes.
Configurações: configurações no ambiente.
Serviços de Apoio: São serviços acessados por uma URL. Os serviçoes tem necessidade de conversar com recursos externos durante o ciclo de vida de sua execução.
Build, release, run: Build: Converter o repositório de código em um pacote executável.
Release: Aplicar o pacote executável em um ambiente pronto para executar, neste caso, com todas as configurações necessárias aplicadas.
Run: Iniciar a aplicação no ambiente.
Logs: os logs são escritos em um arquivo de texto. Isso pode resultar em problemas, como por exemplo quando o aplicativo — pois o mesmo está cheio de logs.

2. Quais são as principais camadas no desenvolvimento de um software?

**Resposta:**
 Interface, Negócio, Acesso a Dados


3. Diferencie Arquitetura SOA X Arquitetura microserviços.

**Resposta:**
microsserviços é sistema é dividido em componentes menores e independentes chamados microsserviços.
SOA é uma abordagem mais ampla que se concentra em criar sistemas através da composição de serviços reutilizáveis


4. Qual é o objetivo de um API Management na arquitetura de serviços distribuídos? Cite vantagens e desvantagens.

**Resposta:**
API management é o processo de projetar, publicar, documentar e analisar APIs em um ambiente seguro. Por meio de uma solução de API management,
uma organização pode garantir que as APIs públicas e internas criadas por ela sejam consumíveis e seguras.
Economizar tempo e recursos em desenvolvimento
Promover uma cultura orientada por dados
Otimizar a governança de dados
Eliminar tarefas repetitivas
Complexidade da implementação
Para algumas equipes de desenvolvimento, a necessidade de passar por um processo centralizado para fazer alterações pode ser um obstáculo à agilidade e à velocidade. 


5. Qual a diferença entre uma Struct e uma Class?

**Resposta:**
Struct: guarda valores diretamente na memória
Uma classe tem responsabilidades. Essas responsabilidades podem ser bem simples, como recuperar dados que a própria classe pode conter.


6. Explique a grande diferença entre .NET e .NET CORE.

**Resposta:**
.NET Framework é exclusivo para o Windows
.NET Core Multiplataforma: Permite o desenvolvimento e execução de aplicações em Windows, Linux e macOS. 


7. Quais as principais diferenças entre REST e GRPC?

**Resposta:**
REST é o estilo de arquitetura mais popular para a construção de APIs
gRPC é uma arquitetura RPC de código aberto projetada pelo Google


8. Explique como funciona um gerenciamento de rotas de uma SPA.

**Resposta:**
SPA monitoriza mudanças na URL carrega o conteúdo correspondente à nova rota e atualiza a visualização do utilizador, criando a ilusão de que se está a navegar entre diferentes páginas. 


9. Falando sobre DevOps, comente o que conhece sobre.

**Resposta:**
DevOps é um processo de desenvolvimento de software focado em acelerar a entrega de um software de melhor qualidade.


10. Explique sobre um método agile.

**Resposta:**
Ágil é uma abordagem que divide o trabalho em fases, enfatizando a entrega e a melhoria . A metodologia Ágil beneficia as equipes ao permitir planejamento adaptativo, execução rápida e avaliação contínua, levando a resultados mais responsivos e bem-sucedidos.


11. Comente sobre CI e CD e algumas ferramentas do dia a dia.

**Resposta:**

é uma prática de desenvolvimento de software que automatiza as etapas de integração de código,
testes e entrega em produção, acelerando a entrega de novas funcionalidades e correções de bugs.

12. Qual a diferença entre Docker e Containers.

**Resposta:**

O Docker oferece a capacidade de empacotar e executar um aplicativo em um ambiente isolado denominado container. 

13. Qual a diferença entre Kubernetes e Openshift?

**Resposta:**

Kubernetes é um projeto de código aberto que fornece o motor para orquestração de contêineres,
OpenShift  adicionando ferramentas integradas, recursos de segurança aprimorados

14. Quais as vantagens e desvantagens sobre API e quais preocupações devemos ter quando escolhemos essa abordagem?

**Resposta:**
vantagens das APIs incluem flexibilidade, escalabilidade, facilidade de manutenção e rapidez na implementação.


15. Como conseguimos garantir um nível de segurança satisfatório no uso de APIS?

**Resposta:**
Usar o Tokenm, Identity Criptografia de dados, proteção contra ataques,
Garantia de identidade do usuário e Controle de dados no back-end.


16. Para que serve uma arquitetura de mensagerias?

**Resposta:**
mensagens é uma forma de comunicação assíncrona entre serviços usada em arquiteturas sem servidor e de microsserviços.


17. Explique a estratégia SAGA em arquitetura de microservice.

**Resposta:**
 gerenciar transações distribuídas entre múltiplos microsserviços


18. Descreva o seu entendimento sobre GitOps utilizando Kubernetes.

**Resposta:**
O GitOps é um conjunto de princípios para operar e gerenciar um sistema de software

19. Descreva detalhadamente algum case de sucesso em que você atuou diretamente no desenvolvimento para solução de algum problema, cite tecnologias e os desafios enfrentados.

20. Descreva detalhadamente algum case de sucesso em que você atuou diretamente no desenvolvimento para solução de algum problema, cite tecnologias e os desafios enfrentados.
**Resposta:**
Durante minha atuação no Banco ABC Brasil, tive a oportunidade de participar do desenvolvimento de soluções financeiras para o setor de investimentos, contribuindo diretamente para a criação de sistemas robustos.
Gostei muito de trabalhar nesse projeto, pois me desafiou tecnicamente e me permitiu aplicar práticas modernas de desenvolvimento em um ambiente de alta criticidade, gerando impacto real nos negócios do cliente.

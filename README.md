# Ninja

Projeto educacional de plataforma em **2D**, desenvolvido durante meu aprendizado com Unity e C#, acompanhando o curso [Aprenda Unity](https://aprendaunity.com.br/), assim como o Mega Runner. O projeto reúne exercícios de movimentação, exploração de cenários e interação com objetos.

## O jogo

O jogador controla um ninja que salta entre plataformas, coleta moedas e atravessa ambientes com espinhos, lava e armadilhas de flechas e pedras. O projeto também inclui baús interativos, portas, NPCs, plataformas móveis e transições entre duas cenas de partida.

As cenas e os scripts preservam o trabalho realizado durante o curso, incluindo experimentos e funcionalidades incompletas. Os trechos de lançamento de projéteis pelo jogador estão comentados no controlador atual.

| Ação | Controle no código |
| --- | --- |
| Mover lateralmente | Eixo `Horizontal` do Input Manager |
| Saltar | Botão `Jump`, quando o personagem está no chão |
| Interagir com um objeto próximo | Botão personalizado `Interacao` |
| Atravessar uma porta compatível | Seta para cima |
| Iniciar a partida | Botão da tela inicial |

As teclas associadas aos eixos e botões devem ser conferidas em **Edit > Project Settings > Input**. A ação `Interacao` precisa estar configurada com esse nome.

## Aprendizado e implementação

- Movimento com `Rigidbody2D`, detecção de chão e animações com `Animator`.
- Coleta de moedas e exibição de informações com Unity UI (uGUI).
- Dano ao personagem com intervalo entre acertos.
- Interação com baús e portas por componentes e mensagens.
- Plataformas móveis e vínculo temporário do personagem à plataforma.
- Armadilhas que instanciam flechas e pedras, além de obstáculos e lava.
- Movimento de NPCs, acompanhamento de câmera e efeito de parallax.
- Reprodução de efeitos sonoros e carregamento de cenas.

Os scripts chamados `checkpoint` e `checkpoint2` alternam entre as cenas de partida; não implementam um sistema de salvamento de progresso.

## Como abrir

O arquivo `ProjectSettings/ProjectVersion.txt` registra a **Unity 5.6.7f1**.

1. Adicione a pasta do projeto no Unity Hub e selecione um Editor compatível.
2. Abra `Assets/Scenes/tela_inicial.unity` e entre no modo Play.
3. Para explorar os cenários diretamente, abra `ninjaGame.unity` ou `ninjaGame2.unity`.

O projeto utiliza APIs antigas, como `Application.LoadLevel` e `Rigidbody2D.velocity`. A compatibilidade com versões atuais da Unity e o fluxo completo de execução não foram validados nesta preparação do repositório.

## Estrutura do projeto

- `Assets/Scripts/`: personagem, câmera, interações, plataformas, NPCs e armadilhas.
- `Assets/Scenes/`: tela inicial e duas cenas de partida.
- `Assets/Animation/` e `Assets/Prefab/`: animações e objetos reutilizáveis.
- `Assets/Sprites/`, `Assets/Texture/` e `Assets/Materials/`: recursos visuais.
- `Assets/Audio/` e `Assets/Fonts/`: áudios e fonte.
- `ProjectSettings/`: configurações da Unity.

Caches, builds e arquivos gerados de IDE são excluídos pelo `.gitignore`. Os arquivos `.meta` dos recursos devem ser mantidos para preservar as referências da Unity.

## Autoria, recursos e licença

Este repositório documenta meu aprendizado durante o curso Aprenda Unity. O código mantém as decisões e limitações daquele período.

A licença [MIT](LICENSE) se aplica **somente ao código C# original de minha autoria em `Assets/Scripts/`**. Ela não concede direitos sobre materiais de terceiros.

A fonte `HAHAHAHA!!.ttf` contém um aviso de copyright de **MatNowRock77 (2016)**. Os áudios, sprites e texturas não possuem documentos de licença acompanhando os arquivos examinados; sua procedência e permissões de reutilização não foram verificadas. Esses recursos estão fora do escopo da MIT, conforme detalhado no `LICENSE`.

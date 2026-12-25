# Montar uma cena jogável

A `SampleScene` traz só a câmera e uma luz. O repositório tem os scripts, mas ainda não tem prefabs nem uma cena pronta, então apertar Play nela não mostra jogo nenhum. Este guia diz o que criar no editor para cada um dos dois modos.

Os nomes de menus e campos foram conferidos nos scripts. A montagem ainda não foi refeita no editor a partir deste texto.

- [Antes de começar](#antes-de-começar)
- [Defesa de torres (NeonDefense)](#defesa-de-torres-neondefense)
- [Pachinko (BallXPitt)](#pachinko-ballxpitt)
- [Se algo não funcionar](#se-algo-não-funcionar)
- [Gerar builds pelo GitHub](#gerar-builds-pelo-github)

## Antes de começar

1. Abra o projeto com o Unity `6000.3.6f1`, a versão fixada em `ProjectSettings/ProjectVersion.txt`.
2. Use uma cena para cada modo. Os dois têm uma classe `GameManager`, em namespaces diferentes, e regras próprias.
3. Confira se a câmera tem a tag `MainCamera`. Os cliques dependem dela.

A defesa usa física 3D (`Collider`) e o pachinko usa física 2D (`Collider2D`). Um não enxerga o outro.

## Defesa de torres (NeonDefense)

### 1. Prefabs

| Prefab | Componentes | Atenção |
|---|---|---|
| Inimigo | `Enemy` e um `Collider` 3D no mesmo objeto | Coloque em uma camada própria, por exemplo `Enemy` |
| Torre | `Tower` | Em **Enemy Layer**, escolha a camada dos inimigos. **Fire Point** é opcional |
| Projétil | `Projectile` | Só é usado por torres do tipo `Missile` |

### 2. Dados

Crie cada arquivo pelo menu **Create > NeonDefense**, com o botão direito na janela Project.

| Menu | Campos | Valores para começar |
|---|---|---|
| **Enemy Config** | Prefab, Health, Speed, Bit Drop, Damage To Player | 100, 3.5, 15, 1 |
| **Tower Config** | Prefab, Projectile Prefab, Attack Strategy Type, Range, Fire Rate, Damage, Cost | `Laser`, 10, 1, 50, 100 |
| **Wave Config** | Enemy Groups (Enemy Config, Count, Spawn Rate) e Time Between Groups | 10, 0.5, 2 |

**Fire Rate** é a quantidade de tiros por segundo. **Spawn Rate** é o contrário: a espera, em segundos, entre um inimigo e o próximo. O tipo `Slow` aparece na lista, mas ainda se comporta como `Laser`.

### 3. Cena

1. Um chão com `Collider` 3D, deitado no plano XZ e na altura `y = 0`, onde as torres são criadas. A câmera deve olhar para ele de cima ou em ângulo; a da `SampleScene` olha de frente, para jogos 2D.
2. Objetos vazios marcando o caminho, na ordem. O inimigo nasce no primeiro e tira vida do jogador ao chegar no último.
3. Um objeto vazio para cada componente abaixo:

| Componente | O que preencher |
|---|---|
| `WaveManager` | **Waves**, **Waypoints**, **Spawn Point** e, para as ondas começarem sozinhas, **Auto Start** |
| `EnemyPool` e `ProjectilePool` | Nada |
| `EconomyManager` | **Starting Bits** (começa em 100) |
| `PlayerHealthManager` | **Starting Health** (começa em 20) |
| `GridManager` | **Cell Size** (começa em 2) |
| `TowerFactory` | Nada |
| `TowerPlacementManager` | **Default Tower Config**. **Placement Layer** pode ficar só com a camada do chão. As outras referências são achadas sozinhas |
| `GameManager` (de `NeonDefense.Managers`) | Nada. Ele recarrega a cena depois de uma derrota |

Para o reinício funcionar, a cena precisa estar na lista de cenas do build.

**Auto Start** vem desligado, e hoje não há outro jeito de iniciar uma onda. Sem marcar, nenhum inimigo aparece.

### 4. Testar

Aperte Play. Os inimigos devem seguir o caminho, e um clique no chão deve gastar 100 bits e criar uma torre.

## Pachinko (BallXPitt)

### 1. Prefabs

| Prefab | Componentes |
|---|---|
| Bola | `Ball`, `Rigidbody2D` dinâmico e `CircleCollider2D` |
| Obstáculo | Um `Collider2D` e, se quiser, um dos efeitos: `BumperBounceEffect` (empurra), `DestroyBallEffect` (remove a bola) ou `ScoreMultiplierEffect` (multiplica os pontos) |

Para a bola quicar, crie um material em **Create > 2D > Physics Material 2D**, com **Friction** `0` e **Bounciness** `0.8`, e coloque-o no `CircleCollider2D` do prefab. O `BallConfig` não tem campo para esse material.

### 2. Dados

Crie pelo menu **Create > BallXPitt**.

| Menu | Campos | Valores para começar |
|---|---|---|
| **BallConfig** | Mass, Prefab, Collision VFX Prefab (opcional), Base Score | 1, 100 pontos |
| **LevelConfig** | Max Balls, Score To Win, Level Index, Layout Prefab (opcional), Min X, Max X, Spawn Height | 10, 1000, 1, -5, 5, 10 |

Os pontos do **Base Score** valem a cada batida da bola.

### 3. Cena

| Componente | O que preencher |
|---|---|
| `GameManager` (de `BallXPitt.Managers`) | **Initial Level Config**. Sem ele, o nível não começa |
| `LevelManager` | **Default Ball Config** |
| `ScoreManager` | **Max Multiplier** (começa em 10) |
| `BallPool` | Nada |

Coloque paredes e obstáculos com `Collider2D`, e deixe o fundo aberto: a bola volta para o pool quando passa de `y = -15`. A câmera deve ser ortográfica, como a da `SampleScene`. Com uma câmera em perspectiva, a bola cai sempre no mesmo lugar.

### 4. Testar

Aperte Play e clique na tela. A bola cai na posição horizontal do clique, na altura de **Spawn Height**. Quando as bolas acabam, o Console mostra `Level Won!` ou `Game Over!`, conforme os pontos.

## Se algo não funcionar

| O que acontece | Onde olhar |
|---|---|
| Nenhum inimigo aparece | **Auto Start** desmarcado, ou uma mensagem do `WaveManager` no Console dizendo qual campo falta |
| O clique não cria torre | O chão sem `Collider` 3D, bits insuficientes, ou `GridManager`, `EconomyManager` ou `TowerFactory` fora da cena |
| A torre não atira | **Enemy Layer** vazia, ou o `Collider` do inimigo em um objeto filho |
| A torre `Missile` não atira | **Projectile Prefab** vazio no Tower Config |
| O clique não solta bola | **Initial Level Config** ou **Default Ball Config** vazios, ou `BallPool` fora da cena |

## Gerar builds pelo GitHub

O workflow `deploy.yml` roda quando uma tag `v*` é enviada. Ele gera Windows (64 bits) e WebGL com o GameCI e cria uma release com os dois arquivos zip. Para isso, cadastre três secrets em **Settings > Secrets and variables > Actions**:

| Secret | Conteúdo |
|---|---|
| `UNITY_LICENSE` | O texto do arquivo de licença `.ulf`. O [guia do GameCI](https://game.ci/docs/github/activation) explica como gerar |
| `UNITY_EMAIL` | O e-mail da conta Unity |
| `UNITY_PASSWORD` | A senha da conta Unity |

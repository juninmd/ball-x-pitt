<div align="center">

# 🎮 Ball-X-Pitt

**Um jogo de defesa frenético construído em Unity.**<br/>
Proteja seu núcleo contra ondas de inimigos neon em um ambiente cibernético.

[![Unity Version](https://img.shields.io/badge/Unity-6000.3.6f1-black?style=for-the-badge&logo=unity)](https://unity.com/)
[![Build](https://img.shields.io/github/actions/workflow/status/juninmd/ball-x-pitt/validate.yml?branch=master&style=for-the-badge&label=build)](https://github.com/juninmd/ball-x-pitt/actions/workflows/validate.yml)
[![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)](LICENSE)

</div>

## 📝 Descrição

**Ball-X-Pitt** (também conhecido como Neon Defense) é um jogo de ação e defesa onde você deve proteger seu núcleo contra ondas de inimigos neon em um ambiente cibernético. O jogo utiliza o Universal Render Pipeline (URP) da Unity.

> **Estado atual:** o repositório tem os scripts dos dois modos (defesa de torres e pachinko) e testes, mas ainda não tem prefabs nem uma cena jogável. A `SampleScene` traz só a câmera e uma luz. O passo a passo para montar uma está em [docs/setup.md](docs/setup.md).

## ✨ Funcionalidades

- **Ondas de inimigos** configuráveis por `WaveConfig` (grupos, quantidade e intervalo de spawn).
- **Torres** com estratégia de ataque Laser ou Missile, configuradas por `TowerConfig`.
- **Economia em bits** (`EconomyManager`): ganha bits ao derrubar inimigos.
- **Vida do núcleo** (`PlayerHealthManager`): o jogo termina quando ela chega a zero.
- **Pools** de inimigos e projéteis (`EnemyPool`, `ProjectilePool`).
- **Módulo BallXPitt**: bolas com efeitos (bumper, destruição, multiplicador de pontuação) e `ScoreManager`.

## 🛠️ Tech Stack

- **Engine**: [Unity 6000.3.6f1](https://unity.com/) (Unity 6)
- **Render Pipeline**: URP (Universal Render Pipeline) 17.3.0
- **Linguagem**: C#
- **Input System**: New Unity Input System 1.18.0 (`activeInputHandler: 1`, somente Input System)

## 🧱 Estrutura do Projeto

- `Assets/Scripts/NeonDefense/`: jogo de defesa (Core, Enemies, Managers, ScriptableObjects, Strategies, Towers).
- `Assets/Scripts/BallXPitt/`: módulo pachinko (Core, Factories, Managers, ScriptableObjects, Strategies).
- `Assets/Tests/EditMode/`: testes EditMode (NUnit) no assembly `NeonDefense.Tests.EditMode`.
- `Assets/Scenes/SampleScene.unity`: cena inicial, só com câmera e luz; `Assets/Settings/`: URP e assets de render.
- `Packages/` e `ProjectSettings/`: manifesto de pacotes e configurações Unity.
- `.github/workflows/`: `validate.yml` (PR/master), `security.yml`, `sast.yml`, `comments-scan.yml` (guardrails via `juninmd/base-actions@main`), `deploy.yml` (tags `v*`), `release-drafter.yml`.

## 🚀 Como Abrir o Projeto

1. Certifique-se de ter o **Unity Hub** instalado.
2. Clone o repositório:
   ```bash
   git clone https://github.com/juninmd/ball-x-pitt.git
   ```
3. No Unity Hub, clique em **Add** e selecione a pasta do projeto.
4. Selecione a versão do Unity indicada em `ProjectSettings/ProjectVersion.txt` (6000.3.6f1).
5. Monte a cena seguindo [docs/setup.md](docs/setup.md).

## 🧭 Como Funciona

Fluxo principal dos scripts de `Assets/Scripts/NeonDefense`: ondas geram inimigos, torres disparam, e os eventos estáticos de `GameEvents` acoplam economia e vida do jogador.

```mermaid
flowchart LR
  WM[WaveManager.cs] -->|Get| EP[EnemyPool.cs]
  EP --> E[Enemy.cs]
  E -->|OnEnemyKilled / OnEnemyReachedGoal| EV[GameEvents.cs]
  EV --> EM[EconomyManager.cs]
  EV --> PH[PlayerHealthManager.cs]
  EV --> WM
  TPM[TowerPlacementManager.cs] --> TF[TowerFactory.cs]
  TF --> T[Tower.cs]
  T -->|Attack| AS[IAttackStrategy]
  AS -->|Laser: TakeDamage| E
  AS -->|Missile| PP[ProjectilePool.cs] --> P[Projectile.cs]
  P -->|TakeDamage| E
  PH -->|vida zero| EV
```

- Os inimigos saem de um pool, evitando `Instantiate` a cada spawn.
- Estratégias de ataque ficam em classes separadas (`LaserAttackStrategy`, `MissileAttackStrategy`) atrás da interface `IAttackStrategy`.
- Economia e vida não se referenciam diretamente: reagem a eventos em `GameEvents`.

### 🎱 Módulo BallXPitt (pachinko)

`LevelManager` inicia o nível com um `LevelConfig` (layout, `maxBalls`, `scoreToWin`, limites de spawn), escuta `GameEvents` e, no clique do mouse via Input System, chama `BallFactory.CreateBall`. Cada bola vem do `BallPool` e só consome uma tentativa quando o spawn retorna uma instância válida.

```mermaid
flowchart LR
  LM[LevelManager.cs] -->|clique / Mouse.current| BF[BallFactory.cs]
  BF -->|Get / ReturnToPool| BP[BallPool.cs]
  BP --> B[Ball.cs]
  B -->|colisão| ST[IEffectStrategy]
  ST --> BBE[BumperBounceEffect]
  ST --> DBE[DestroyBallEffect]
  ST --> SME[ScoreMultiplierEffect]
  B -->|OnScoreGained| SM[ScoreManager.cs]
  BP -->|OnBallSpawned / OnBallDestroyed| LM
```

- `Ball.OnCollisionEnter2D` aplica o `IEffectStrategy` do objeto atingido e publica `OnScoreGained`; bolas abaixo de `y = -15` são devolvidas ao pool.
- `BallPool` reutiliza bolas por `BallConfig` e também faz pool de VFX de colisão (`collisionVFXPrefab`).
- `ScoreManager` aplica o multiplicador acumulado (limitado por `maxMultiplier`) e satura `TotalScore` em `int.MaxValue`.
- Efeitos disponíveis: `BumperBounceEffect` (impulso na normal do contato), `DestroyBallEffect` (despawn imediato) e `ScoreMultiplierEffect` (multiplicador de pontuação).

## 🔐 CI e Guardrails

Os workflows em `.github/workflows/` usam os reusable workflows do `juninmd/base-actions@main` para validação de PR, varredura de segredos no histórico, SAST e varredura de segredos em issues/PRs/comentários. Ações de terceiros ficam fixadas por commit SHA completo, todos os workflows declaram `permissions` no topo, jobs com runner têm `timeout-minutes` e fluxos de PR usam `concurrency`.

- `validate.yml`: PR Validation em `pull_request` e push em `main`/`master`.
- `security.yml`: Security Scan em push em `main`/`master`.
- `sast.yml`: SAST em push em `main`/`master` e `workflow_dispatch`.
- `comments-scan.yml`: Comments Scan em issues, PRs, reviews e agenda semanal.

![Guardrails base-actions](docs/evidence/base-actions-guardrails.png)

## ⚙️ Configuração

Cena, Managers, pools e ScriptableObjects (`EnemyConfig`, `TowerConfig`, `WaveConfig`, `BallConfig`, `LevelConfig`) são montados no Editor. O passo a passo dos dois módulos, os valores para começar e os problemas comuns estão em [docs/setup.md](docs/setup.md).

## 🧪 Desenvolvimento

Comandos de linha de comando:

```bash
git clone https://github.com/juninmd/ball-x-pitt.git   # baixa o código-fonte
```

Pelo Unity Editor (versão 6000.3.6f1):

- **Abrir o projeto**: Unity Hub → Add → pasta do repositório.
- **Rodar o jogo**: monte a cena com [docs/setup.md](docs/setup.md) e aperte Play.
- **Testes EditMode**: Window → General → Test Runner → EditMode. Os testes atuais cobrem `EconomyManagerTests`, `PlayerHealthManagerTests` e `LevelConfigTests` (em `Assets/Tests/EditMode`).
- **Compilação/CI**: o repositório não expõe script CLI de build ou teste; a validação de compilação e os testes rodam no Unity Editor e no workflow `.github/workflows/validate.yml`.
- **Input**: os scripts usam o New Input System (`Mouse.current` em `LevelManager` e `TowerPlacementManager`); o projeto está configurado com `activeInputHandler: 1` (Input System apenas).

### Builds e release

- O workflow `.github/workflows/deploy.yml` roda ao criar tag `v*`: gera builds de `StandaloneWindows64` e `WebGL` com `game-ci/unity-builder` e cria a release com os dois zips.
- Secrets exigidos no GitHub: `UNITY_LICENSE`, `UNITY_EMAIL` e `UNITY_PASSWORD` (detalhes em [docs/setup.md](docs/setup.md#gerar-builds-pelo-github)).

## 🤝 Contribuição

Veja [CONTRIBUTING.md](CONTRIBUTING.md) para o estilo de código C# e o fluxo de Pull Requests.

## ⚠️ Limitações conhecidas

- Não há cena jogável nem prefabs no repositório: eles são montados no editor.
- As ondas só começam com **Auto Start** marcado no `WaveManager`.
- Não há build publicado ainda: as releases atuais estão em rascunho (Draft).
- Os testes automatizados cobrem apenas `EconomyManager`, `PlayerHealthManager` e `LevelConfig`.
- Física e pooling precisam de smoke test manual no Unity; o motivo está em [LIMITATIONS.md](LIMITATIONS.md).
- Port mobile, níveis extras e outras fases são planejamento, não código: veja [ROADMAP.md](ROADMAP.md).

## 📄 Licença

MIT © 2026 juninmd. Veja [LICENSE](LICENSE).

# 动物园怪谈 · VR Zoo Tales

[![Unity](https://img.shields.io/badge/Unity-2020.3.19f1c2-222222?logo=unity)](https://unity.com/)
[![MRTK](https://img.shields.io/badge/XR-MRTK%202.x%20%7C%20OpenXR%20%7C%20WMR-0078D4)](#技术栈--tech-stack)
[![Fungus](https://img.shields.io/badge/Narrative-Fungus-6C5CE7)](#园区与剧情分支--zones--narrative-branches)
[![Course](https://img.shields.io/badge/SJTU-CS085%20(2021%20Fall)-A61C3C)](#团队分工--team-credits)

> **上海交通大学《VR/AR 设计与开发实践》（CS085，2021 Fall）课程大作业**  
> 一款基于「规则类怪谈」设定的微恐怖 VR 剧情探索游戏。
>
> *An undergraduate VR rules-horror narrative game built with Unity, MRTK 2.x, and Fungus at Shanghai Jiao Tong University (CS085, Fall 2021).*

<p align="center">
  <img src="docs/demo/preview.webp" alt="VR Zoo Tales in-game walkthrough preview" width="840" />
</p>

<p align="center">
  <a href="https://github.com/zedong-peng/vr-zoo-tales/releases/tag/v2.1"><strong>下载完整 720p 实机演示视频（含游戏原声）& Windows 可执行包 · Releases v2.1</strong></a><br/>
  <sub>Download Full 720p Walkthrough Video (with in-game BGM &amp; SFX) &amp; Windows Build on <a href="https://github.com/zedong-peng/vr-zoo-tales/releases/tag/v2.1">GitHub Releases</a></sub>
</p>

---

## 游戏简介 · Overview

你扮演一名普通市民，买票走进新开业的动物园。入口处发来的《游客守则》乍看只是常规提醒，细读却处处透着诡异——**兔子不会笑、饮料店不卖「兔子血」、大象不是白色的、本园没有海洋馆、狮子园只有四头白狮子……**

在浓雾笼罩的园区里，你需要随时查阅右下角的**游客守则**与**园区地图**，在各个展区触发互动剧情并做出抉择：

- **理智值（SAN）机制**：初始 SAN 值为 100%，违反守则或直面异常会扣除 SAN 值；SAN 归零将陷入疯狂并结束游戏。
- **隐藏污染判定**：即便强行提前结束游览，若已受到「它」的污染，离开园区反而会将污染源带入外界，触发坏结局；唯有遵守守则、保持清醒并安全离园才能真正幸存。

*You step into a newly opened fog-shrouded zoo armed only with a hand-drawn map and a 15-item Visitor Rules booklet that grows more unsettling with every line. Explore each enclosure, manage your sanity (SAN), obey the rules when anomalies appear, and escape uncontaminated—or unwittingly carry "It" back into the outside world.*

---

## 实机画面 · In-Game Screenshots

以下画面全部直接截取自本项目的 2021 年课程提交 Windows 构建（`动物园怪谈1.0.exe` / Unity 2020.3.19f1c2）：

<table>
  <tr>
    <td width="50%">
      <img src="docs/demo/01-entrance.png" alt="雾中大门与导游开场对话" />
      <p align="center"><strong>园区大门 · Entrance</strong><br/><sub>浓雾笼罩的动物园入口与导游开场提示</sub></p>
    </td>
    <td width="50%">
      <img src="docs/demo/02-rules-hud.png" alt="游戏内游客守则界面" />
      <p align="center"><strong>游客守则 HUD · Visitor Rules Overlay</strong><br/><sub>随时通过右下角按钮翻阅守则（上/下）与地图</sub></p>
    </td>
  </tr>
  <tr>
    <td>
      <img src="docs/demo/03-escaped-rabbit.png" alt="逃跑的兔子分支选项" />
      <p align="center"><strong>逃跑的兔子 · Escaped Rabbit</strong><br/><sub>规则第 1 条考验：报告工作人员，还是伸手去摸？</sub></p>
    </td>
    <td>
      <img src="docs/demo/05-souvenir-shop.png" alt="纪念品商店与兔子血抉择" />
      <p align="center"><strong>纪念品商店 · Souvenir Shop</strong><br/><sub>蓝衣售货员与货架上不该存在的「兔子血」</sub></p>
    </td>
  </tr>
  <tr>
    <td>
      <img src="docs/demo/04-ape-zone.png" alt="猿猴园异常" />
      <p align="center"><strong>猿猴园 · Ape Pavilion</strong><br/><sub>「这猿猴区里面怎么还有兔子混在里面？」</sub></p>
    </td>
    <td>
      <img src="docs/demo/06-elephant-zone.png" alt="大象园中的白色大象" />
      <p align="center"><strong>大象园 · Elephant Enclosure</strong><br/><sub>浓雾中现身的异常大象（规则第 3 条：大象不是白色的）</sub></p>
    </td>
  </tr>
  <tr>
    <td>
      <img src="docs/demo/07-rabbit-zone.png" alt="兔子园限时倒计时" />
      <p align="center"><strong>兔子园 · Rabbit Enclosure (Timed Choice)</strong><br/><sub>听见诡异笑声后的限时抉择：撕下地图虚线握紧离开</sub></p>
    </td>
    <td>
      <img src="docs/demo/08-white-lions.png" alt="狮子园的四头白狮子" />
      <p align="center"><strong>狮子园 · White Lion Enclosure</strong><br/><sub>规则第 11 条：「本园只有四头白狮子。」</sub></p>
    </td>
  </tr>
</table>

<p align="center">
  <img src="docs/demo/09-hidden-aquarium.png" alt="地图上不存在的海洋馆" width="680" /><br/>
  <strong>隐藏区域 · 海洋馆（Hidden Aquarium）</strong><br/>
  <sub>地图上并未标注的神秘建筑——立刻离开并拨打紧急电话，还是推门进入下一章？</sub>
</p>

<details>
<summary><strong>展开查看游戏内原图：手绘园区地图 & 完整 15 条《动物园园区游客守则》</strong></summary>
<br/>
<table>
  <tr>
    <td width="34%"><img src="docs/demo/map.jpeg" alt="游戏内手绘园区地图" /></td>
    <td width="33%"><img src="docs/demo/visitor-rules-1.png" alt="动物园园区游客守则（上）" /></td>
    <td width="33%"><img src="docs/demo/visitor-rules-2.png" alt="动物园园区游客守则（下）" /></td>
  </tr>
</table>
</details>

---

## 园区与剧情分支 · Zones & Narrative Branches

主场景 `Assets/Scenes/SampleScene.unity` 通过 Fungus Flowchart 与空间触发器（`触发块`）串联了园区内的主要事件与多结局分支：

| 区域 / 事件 | 对应规则要点 | 关键交互与分支 |
|---|---|---|
| **园区大门（进园）** | 领取手册与地图 | 导游开场对话，开启右下角「游客守则（上/下）」「地图」HUD 及环境诡异 BGM |
| **逃跑的兔子** | 规则 1：远离并报告，切勿靠近触摸 | 选择「告诉工作人员」或「rua 一下可爱的兔子」（影响 SAN / 污染状态） |
| **猿猴园** | 规则 2：仅一条街道且只展示猿类 | 发现异常兔子与岔路口，选择「走左边」或「走右边」 |
| **纪念品商店** | 规则 4：饮料店不提供「兔子血」 | 面对蓝衣售货员与货架上的「兔子血」，选择「装作没看到」或「检查 / 购买」 |
| **大象园** | 规则 3：大象不是白色的 | 观察大象异变，及时挪开视线或继续凝视导致 SAN 下降 |
| **兔子园 & 树荫** | 规则 5 / 9：勿留树荫、闻笑声撕地图虚线 | 触发诡异笑声与限时进度条抉择；独留树荫会头晕掉 SAN |
| **狮子园** | 规则 11 / 14：仅四头白狮子，白狮子驱逐「它」 | 触发白狮子吼叫与污染终局判定 |
| **海洋馆（隐藏）** | 规则 6 / 7：本园没有海洋馆 | 离开并拨打地图紧急电话前往狮子区，或进入触发下一章《海洋馆》预告 |

---

## 运行与打开方式 · Getting Started

### 1. 直接体验（Windows 可执行版）

前往本仓库 **[Releases (`v2.1`)](https://github.com/zedong-peng/vr-zoo-tales/releases/tag/v2.1)** 下载 `vr-zoo-tales-v2.1-windows.zip`，解压后运行 `动物园怪谈1.0.exe`。

- 项目面向 **Windows Mixed Reality (WMR) / OpenXR** 头显构建，完整自由漫游与空间交互需连接兼容 VR 头显。
- 亦可在无头显的 Windows PC 上直接启动查看场景、对话、守则与地图界面。

### 2. 在 Unity 编辑器中打开源码

- **推荐引擎版本**：Unity `2020.3.19f1c2`（中国版修订号带 `c2`；同系列 `2020.3 LTS` 亦可尝试）。
- 使用 Unity Hub 添加本仓库根目录，等待依赖包导入完成后打开主场景：
  ```
  Assets/Scenes/SampleScene.unity
  ```
- 进入 **Play Mode** 后，在无 VR 头显的情况下可直接通过 **MRTK Input Simulation**（`WASD` 移动 + 鼠标右键旋转视角 + `Space`/`Shift` 模拟手部射线）在编辑器内完整漫游整个动物园并触发全部剧情。

---

## 技术栈 · Tech Stack

- **游戏引擎**：Unity `2020.3.19f1c2`（Built-in Render Pipeline + Exponential Squared Fog + `AllSkyFree` 阴云天空盒）
- **VR / XR 框架**：`com.unity.xr.openxr` (`1.3.1`)、`com.unity.xr.windowsmr` (`4.5.0`)、**MRTK 2.x**（`Assets/MRTK/`）
- **剧情与存档系统**：**Fungus**（可视化 Flowchart 剧情分支、打字机对话、限时选择 `MenuTimer`、音效控制与 `SaveMenu`）
- **自研脚本**：
  - `Assets/脚本/`：`NewBehaviourScript.cs` / `Message.cs`（守则与地图 UI 显隐切换）
  - `Assets/MRTK/Models/`：`randomwalk.cs` / `GenerateNPC.cs`（游客、蓝衣/黑衣员工与动物的随机漫步与动画控制）

### 仓库结构与整理说明

```text
vr-zoo-tales/
├── Assets/
│   ├── Scenes/SampleScene.unity      # 游戏主场景
│   ├── 脚本/                          # UI 交互脚本
│   ├── 园区模型/  动物模型/  人物模型/   # 园区建筑、动物与 NPC 模型
│   ├── 图片/  声音/  保存系统/         # 游客守则、地图、诡异 BGM 与动物音效
│   ├── MRTK/  Fungus/  XR/  ...       # XR 与叙事插件依赖
├── Packages/  ProjectSettings/        # Unity 包清单与项目配置
└── docs/
    ├── demo/                          # 实机截图、动图预览、游戏内地图与游客守则
    ├── design/README.md               # 外部参考素材剔除说明
    └── presentation-动物园怪谈.pptx     # 2021 年课程答辩 PPT 原件
```

本仓库为课程原版项目的归档整理版本，**未修改原始玩法与游戏逻辑**，仅做工程清理：
- 排除可自动再生成的 `Library/`、`Temp/`、`Logs/`、`UserSettings/` 及本地 IDE 文件；
- 排除体积约 464 MB 且主场景未引用的官方 `Assets/Samples`（Terrain Tools 示例包）；
- 将 111 MB Windows exe 构建包与完整 720p 演示视频放至 [GitHub Releases](https://github.com/zedong-peng/vr-zoo-tales/releases/tag/v2.1)，保持 Git 历史轻洁；
- 课件原件中的「实机演示」页当年为现场演示、未嵌入录像。本页展示的所有实机截图与演示视频均在归档整理时直接运行原始 Windows 构建（`动物园怪谈1.0.exe`）录制，无头显环境下以第一人称视角巡游各展区并触发原版对话与音效，绝非第三方无关素材。

---

## 团队分工 · Team Credits

课程：**上海交通大学 · 《VR/AR 设计与开发实践》（CS085）· 2021–2022 学年第一学期**  
（以下分工整理自[课程答辩 PPT](docs/presentation-动物园怪谈.pptx)）

| 成员 | 角色与分工 |
|---|---|
| **任羽** | 策划：玩法剧情设计与报告撰写 |
| **彭则栋**（[zedong-peng](https://github.com/zedong-peng)） | 策划 / 程序 / 美工：场景建模与游戏逻辑实现 |
| **彭湛轩** | 程序 / 美工：人物与动物运动控制 |
| **向彦** | 美工：贴图制作 |

---

## 第三方资源与说明 · Third-Party Assets & Notice

- 本项目包含课程开发时使用的第三方 Unity 资源包：**Microsoft Mixed Reality Toolkit (MRTK)**、**Fungus**、**unity-chan!**、**AllSkyFree** 等，请遵守各资源包自带的原始许可协议。
- 剧情体裁灵感来源于互联网流传的规则类怪谈《××市动物园规则》（详见[答辩 PPT](docs/presentation-动物园怪谈.pptx)）。
- 本仓库保留课程原件状态，**未额外添加**项目级开源 License 文件。

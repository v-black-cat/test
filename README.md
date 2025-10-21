# Unity フラッシュスタイルゲーム

フラッシュゲームのようなシンプルなクリックゲームのUnityプロジェクトです。

## 概要

このプロジェクトは、以下の機能を持つフラッシュスタイルのゲームです：

- **スタート画面（TitleScene）**: ゲーム開始ボタンと設定画面へのボタン
- **設定画面（SettingsScene）**: ゲーム設定を行う画面（タイトルへ戻るボタン）
- **ゲーム画面（GameScene1, 2, 3）**: 3つのゲームシーン
  - 特定の個所をクリックするとパラメータバーが上昇
  - パラメータバーがMAXになるとステージクリアボタンが表示
  - ステージクリアボタンをクリックするとイラストが変化
  - イラスト変化後、10秒後に次のシーンへ自動遷移

## プロジェクト構造

```
Assets/
├── Scenes/          # ゲームシーン
│   ├── TitleScene.unity
│   ├── SettingsScene.unity
│   ├── GameScene1.unity
│   ├── GameScene2.unity
│   └── GameScene3.unity
├── Scripts/         # C# スクリプト
│   ├── SceneTransition.cs    # シーン遷移管理
│   ├── TitleManager.cs       # タイトル画面管理
│   ├── SettingsManager.cs    # 設定画面管理
│   ├── GameManager.cs        # ゲーム画面管理
│   ├── ClickableArea.cs      # クリック可能エリア
│   └── ProgressBar.cs        # プログレスバー管理
├── Prefabs/         # プレハブ（再利用可能なゲームオブジェクト）
└── Materials/       # マテリアル
```

## Unityエディタでの設定方法

### 1. タイトル画面（TitleScene）の設定

1. `TitleScene.unity`を開く
2. Canvasを作成し、以下のUIを追加：
   - 「ゲーム開始」ボタン（Start Button）
   - 「設定」ボタン（Settings Button）
3. 空のGameObjectを作成し、`TitleManager`スクリプトをアタッチ
4. `TitleManager`の各ボタンをInspectorで設定

### 2. 設定画面（SettingsScene）の設定

1. `SettingsScene.unity`を開く
2. Canvasを作成し、「戻る」ボタンを追加
3. 空のGameObjectを作成し、`SettingsManager`スクリプトをアタッチ
4. `SettingsManager`のボタンをInspectorで設定

### 3. ゲーム画面（GameScene1, 2, 3）の設定

各ゲームシーンで以下を設定：

1. シーンを開く
2. Canvasを作成し、以下のUIを追加：
   - **Progress Bar**: UI > Slider または Image（Fill Type: Filled）
   - **Clickable Area**: UI > Image または Button（クリック可能な領域）
   - **Stage Clear Button**: UI > Button（初期状態は非表示）
   - **Main Illustration**: UI > Image（通常イラストとクリア後イラストを設定）

3. 空のGameObjectを作成し、`GameManager`スクリプトをアタッチ
4. `GameManager`のInspectorで設定：
   - Progress Bar: ProgressBarコンポーネントを持つオブジェクト
   - Stage Clear Button: ステージクリアボタン
   - Main Illustration: メインのイラスト画像
   - Normal Illustration: 通常のスプライト
   - Cleared Illustration: クリア後のスプライト
   - Next Scene Name: 次のシーン名（例: "GameScene2"）
   - Delay Before Next Scene: 10（秒）

5. Clickable Areaに`ClickableArea`スクリプトをアタッチ
   - Progress Increment: クリックごとに増加する値（例: 10）

6. Progress BarのImageに`ProgressBar`スクリプトをアタッチ
   - Fill Image: Fill表示するImageコンポーネント
   - Max Value: 最大値（例: 100）

## シーン構成の流れ

```
TitleScene → GameScene1 → GameScene2 → GameScene3
     ↓
SettingsScene
     ↓
TitleScene（戻る）
```

## スクリプトの説明

### SceneTransition.cs
シーン間の遷移を管理するシングルトンクラス。
- `LoadScene(sceneName)`: 指定したシーンに即座に遷移
- `LoadSceneWithDelay(sceneName, delay)`: 遅延後にシーンを遷移

### TitleManager.cs
タイトル画面の管理。
- ゲーム開始ボタン押下時に`GameScene1`へ遷移
- 設定ボタン押下時に`SettingsScene`へ遷移

### SettingsManager.cs
設定画面の管理。
- 戻るボタン押下時に`TitleScene`へ遷移

### GameManager.cs
ゲーム画面の管理。
- クリック可能エリアのクリックを検出
- プログレスバーの更新
- ステージクリア処理
- イラストの切り替え
- 次のシーンへの自動遷移

### ClickableArea.cs
クリック可能エリアの処理。
- クリックイベントを検出し、`GameManager`に通知

### ProgressBar.cs
プログレスバーの管理。
- 進捗値の追加、リセット
- Fill Imageの更新

## ビルド設定

1. File > Build Settings を開く
2. 以下のシーンを順番に追加：
   - TitleScene
   - SettingsScene
   - GameScene1
   - GameScene2
   - GameScene3
3. プラットフォームを選択（Windows, Mac, Linux, WebGL等）
4. Build を実行

## カスタマイズ方法

### クリックごとの増加量を変更
`ClickableArea`コンポーネントの`Progress Increment`を変更

### 次のシーンへの遷移時間を変更
`GameManager`コンポーネントの`Delay Before Next Scene`を変更

### プログレスバーの最大値を変更
`ProgressBar`コンポーネントの`Max Value`を変更

## 必要な環境

- Unity 2022.3.10f1 以上推奨
- Unity UI (uGUI) パッケージ

## ライセンス

個人確認用プロジェクト

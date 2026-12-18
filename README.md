# CoreKitLibrary

Unity開発で汎用的に使える機能を、必要なものだけ追加できるモジュール形式で提供するライブラリです。

- **CoreKit.Base**: 共通機能の基本パッケージ
- **CoreKit.UI** など: 必要に応じて追加するオプションモジュール

## 対応環境

- Unity 6000.3 以降

## インストール

Unity Package Manager の **Add package from git URL...** を選び、次のURLを入力します。

```text
https://github.com/TomokiSatokawa/CoreKitLibrary.git?path=/Packages/com.t0m0.corekit.base
```

CoreKit.Base が使用する Input System と UniTask は、Unity Package Manager が依存関係として追加します。

## オプションモジュールの追加

CoreKit.Base をインストールすると、Unity のメニューに **CoreKit > Module Manager** が表示されます。Windowからモジュールの追加・更新・削除ができます。更新は登録されたGitブランチの最新版を取得し、削除はプロジェクトの直接依存からモジュールを外します。

現在追加できるモジュール:

| モジュール | 内容 | ドキュメント |
| --- | --- | --- |
| CoreKit.UI | パネル制御、ホバー判定、選択コントローラーなど | [UIの使い方](Documentation/UI/UI.md) |

モジュールの追加や登録方法は[Module Managerのドキュメント](Documentation/ModuleManager.md)を参照してください。

## CoreKit.Base の機能

### InputService

Input SystemをInputManagerのように扱いやすくする機能です。

- [使い方](Documentation/Input/InputService.md)

### FloatRange

float型の範囲値を扱う構造体です。範囲判定、値の制限、範囲内のランダム値取得に対応しています。

- [使い方](Documentation/Common/FloatRange.md)

### FlagRegistry

複数の要求元からのフラグ登録を管理します。トークンで登録元ごとの状態を管理し、1つ以上の登録があればフラグを `true` にします。

- [使い方](Documentation/Flag/FlagRegister.md)

### ObjectPool

Prefab単位でオブジェクトを再利用するプールです。事前生成、自動返却、Editorでの状態確認に対応しています。

- [使い方](Documentation/ObjectPool/ObjectPool.md)

### DynamicEnum

コードを書き換えずに、アセット上で選択肢を追加・編集できます。値はGUIDで識別され、項目名を変えても参照が維持されます。

- [使い方](Documentation/DynamicEnum/DynamicEnum.md)

### SoundSection

BGMやSEなど、サウンドの種類ごとの再生を管理します。DynamicEnumまたはAudioClipを指定した再生、ワンショット再生、音量のフェード変更に対応しています。

- [使い方](Documentation/Sound/Sound.md)

### SceneLoader

Sceneの非同期読み込みを事前に開始し、好きなタイミングでSceneを切り替えられます。

- [使い方](Documentation/SceneLoader/SceneLoader.md)

### SingletonBehaviour

MonoBehaviour用のシングルトン基底クラスです。シーン内の既存インスタンス検索、自動生成、重複破棄、DontDestroyOnLoad、終了時の生成防止に対応しています。

- [使い方](Documentation/Common/SingletonBehaviour.md)

## 旧パッケージからの移行

旧 `com.t0m0.corekit` を使用しているプロジェクトでは、旧パッケージを削除してからCoreKit.Baseを追加してください。asmdefから `CoreKit` アセンブリを直接参照している場合は、参照先を `CoreKit.Base` に更新します。UI機能はCoreKit.UIモジュールとして追加できます。

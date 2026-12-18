# CoreKit Module Manager

`CoreKit.Base` を導入したプロジェクトでは、Unityメニューの `CoreKit > Module Manager` からモジュールを追加、更新、削除できます。操作にはUnity Package Managerを使い、プロジェクトの `Packages/manifest.json` にある依存関係を管理します。

## モジュールを追加する

1. `CoreKit > Module Manager` を開きます。
2. モジュールの `追加` を押します。
3. Unity Package Managerによる解決が終わると、モジュールが利用可能になります。

## モジュールを更新する

導入済みのGitモジュールにある `更新` を押すと、モジュールをいったん外してから登録済みGit URLを再追加し、ブランチの最新版を取得します。処理中は別の操作ができません。

## モジュールを削除する

直接依存として導入したモジュールの `削除` を押して確認すると、プロジェクトの依存関係から外します。ほかのパッケージが必要としている依存パッケージは残ります。埋め込みパッケージや別パッケージ経由で導入されたモジュールは、このWindowから操作できません。

## モジュールを追加実装する

1. `Packages` に `com.t0m0.corekit.<module>` フォルダを作り、`package.json` を追加します。
2. RuntimeコードとEditorコードを分け、それぞれに asmdef を追加します。`package.json` にはUPMパッケージ依存を書き、asmdefにはコードから参照するアセンブリを書きます。
3. リポジトリから直接導入できるようにし、パッケージ名とGit URLを `CoreKitModuleManagerWindow` の `Modules` 一覧へ登録します。Git URLは `https://github.com/TomokiSatokawa/CoreKitLibrary.git?path=/Packages/<package-folder>#main` の形式です。
4. READMEとモジュールの使い方ドキュメントに追加手順を記載します。

モジュール間の依存関係は、利用する側の `package.json` に明示します。たとえばUIモジュールは `CoreKit.Base` とInput Systemに依存します。

# CoreKit Module Manager

`CoreKit.Base` を導入したプロジェクトでは、Unityメニューの `CoreKit > Module Manager` から任意のモジュールを追加できます。追加操作にはUnity Package Managerを使い、プロジェクトの `Packages/manifest.json` に依存関係を登録します。

## モジュールを追加する

1. `CoreKit > Module Manager` を開きます。
2. 追加したいモジュールの `Add` を押します。
3. Unity Package Managerによる解決が終わると、モジュールが利用可能になります。

追加済み、または別のパッケージ経由で導入済みのモジュールには状態が表示されます。

## モジュールを追加実装する

1. `Packages` に `com.t0m0.corekit.<module>` フォルダを作り、`package.json` を追加します。
2. RuntimeコードとEditorコードを分け、それぞれに asmdef を追加します。`package.json` にはUPMパッケージ依存を書き、asmdefにはコードから参照するアセンブリを書きます。
3. リポジトリから直接導入できるようにし、パッケージ名とGit URLを `CoreKitModuleManagerWindow` の `Modules` 一覧へ登録します。Git URLは `https://github.com/TomokiSatokawa/CoreKitLibrary.git?path=/Packages/<package-folder>#main` の形式です。
4. READMEとモジュールの使い方ドキュメントに追加手順を記載します。

モジュール間の依存関係は、利用する側の `package.json` に明示します。たとえばUIモジュールは `CoreKit.Base` とInput Systemに依存します。

# SingletonBehaviour

`MonoBehaviour` 用の**シングルトン基底クラス**です。
派生クラスを作るだけで、シーン上の既存インスタンスの検索、自動生成、重複の破棄、`DontDestroyOnLoad`、アプリ終了時の生成防止が行われます。

- 名前空間: `CoreKit.Singleton`
- 構成:

| 型 | 役割 |
|---|---|
| `SingletonBehaviour<T>` | シングルトンの基底クラス（`abstract`） |
| `SingletonOptionsAttribute` | 派生クラスに付けて、永続化・自動生成の挙動を指定する属性 |
| `SingletonRuntime` | アプリ終了中かどうかを管理する内部クラス（`internal`。直接使う必要はありません） |

---

## 概要

### SingletonBehaviour<T>

| メンバー | 種類 | 説明 |
|---|---|---|
| `Instance` | 静的プロパティ | インスタンスを取得する。必要なら検索・自動生成を行う |
| `HasInstance` | 静的プロパティ | インスタンスが存在するか。**生成はしない** |
| `OnSingletonAwake()` | `virtual` メソッド | インスタンスが確定した後に、1度だけ呼ばれる初期化処理 |
| `OnSingletonDestroy()` | `virtual` メソッド | 正規のインスタンスが破棄されるときに呼ばれる後始末 |

### SingletonOptionsAttribute

| プロパティ | 初期値 | 説明 |
|---|---|---|
| `Persistent` | `false` | シーン遷移後も破棄しない（`DontDestroyOnLoad`）か |
| `AutoCreate` | `false` | シーンに存在しないとき、`Instance` の参照時に自動生成するか |

属性を付けない場合は、`Persistent = false`、`AutoCreate = false` として扱われます。

---

## 使い方

### 1. 派生クラスを作る

型パラメータ `T` には、**派生クラス自身の型**を指定します。

```csharp
using CoreKit.Singleton;
using UnityEngine;

public class ScoreManager : SingletonBehaviour<ScoreManager>
{
    public int Score { get; private set; }

    protected override void OnSingletonAwake()
    {
        Score = 0;
    }

    protected override void OnSingletonDestroy()
    {
        // 後始末（イベントの解除など）
    }

    public void AddScore(int value)
    {
        Score += value;
    }
}
```

### 2. Instance から使う

```csharp
ScoreManager.Instance.AddScore(10);
```

### 3. 挙動を属性で指定する

```csharp
using CoreKit.Singleton;

// シーン遷移後も残り、無ければ自動で生成される
[SingletonOptions(Persistent = true, AutoCreate = true)]
public class GameManager : SingletonBehaviour<GameManager>
{
    protected override void OnSingletonAwake()
    {
        // 初期化
    }
}
```

#### 設定の組み合わせ

| Persistent | AutoCreate | 動作 |
|---|---|---|
| `false` | `false`（既定） | シーンに配置したものを使う。無ければエラーログを出して `null` を返す。シーン遷移で破棄される |
| `false` | `true` | 無ければ自動生成する。シーン遷移で破棄される |
| `true` | `false` | シーンに配置したものを使う。シーン遷移後も残る |
| `true` | `true` | 無ければ自動生成する。シーン遷移後も残る |

### 4. 存在を確認する（生成しない）

`Instance` は、`AutoCreate = true` の場合、参照するだけで生成します。生成せずに、存在だけ確認したい場合は `HasInstance` を使います。

```csharp
if (GameManager.HasInstance)
{
    GameManager.Instance.Save();
}
```

### 5. 終了時の後始末で安全に参照する

アプリ終了中は、`Instance` が `null` を返します（残骸のオブジェクトを生成しないため）。`OnDestroy` などで参照する場合は、`HasInstance` で確認してください。

```csharp
private void OnDestroy()
{
    if (GameManager.HasInstance)
    {
        GameManager.Instance.Unregister(this);
    }
}
```

---

## 仕組み

### Instance の取得の流れ

| 順 | 状況 | 動作 |
|---|---|---|
| 1 | すでにインスタンスを保持している | そのまま返す |
| 2 | **エディット中**（再生していない） | シーン上のインスタンスを検索して返す（保持も生成もしない） |
| 3 | **アプリ終了中** | `null` を返す（生成しない） |
| 4 | シーン上に存在する | 非アクティブなものも含めて検索し、見つかったものを返す |
| 5 | 存在せず、`AutoCreate = false` | `Debug.LogError` を出力して `null` を返す |
| 6 | 存在せず、`AutoCreate = true` | 型名の GameObject を生成して `T` を追加し、返す |

### Awake での処理

1. すでに別のインスタンスがあれば、**重複**として `Debug.LogError` を出力し、このコンポーネントを破棄します。
2. 自分をインスタンスとして登録します。
3. `Persistent = true` なら、親から切り離して（ルートにして）`DontDestroyOnLoad` します。
4. `OnSingletonAwake()` を呼びます。

### OnDestroy での処理

- 正規のインスタンスなら、`OnSingletonDestroy()` を呼んでから、インスタンスの保持を解除します。
- **重複として破棄された側**は、何もしません。

---

## 注意点

- **`Awake` / `OnDestroy` ではなく、`OnSingletonAwake` / `OnSingletonDestroy` を使ってください。**
  基底クラスが `Awake` / `OnDestroy` でインスタンスの管理をしているためです。どうしても `Awake` / `OnDestroy` をオーバーライドする場合は、**必ず `base.Awake()` / `base.OnDestroy()` を呼んでください**。呼ばないと、インスタンスが登録されない、または破棄後も残る状態になります。
- **`T` には、派生クラス自身を指定してください。**
  `where T : SingletonBehaviour<T>` の制約があります。`class A : SingletonBehaviour<B>` のような指定はできません。
- **重複が見つかったときに破棄されるのは、コンポーネントだけです。**
  重複側の `Destroy(this)` は、そのコンポーネントだけを破棄し、GameObject は残ります。ほかのコンポーネントが付いている場合は、残る点に注意してください。
- **`Persistent = true` のとき、親から切り離されます。**
  `DontDestroyOnLoad` はルートオブジェクトにしか効かないため、親がある場合は `SetParent(null)` でルートに移動されます。親の下に置いて、位置や階層を管理している場合は、影響を受けます。
- **終了中は `Instance` が `null` になります。**
  アプリ終了時、ほかのオブジェクトの `OnDestroy` から `Instance` を参照すると `null` になることがあります。`HasInstance` で確認するか、`null` チェックをしてください。
- **非アクティブなインスタンスも、検索の対象です。**
  非アクティブなオブジェクトにあるインスタンスは、`Awake` が実行されていない状態でも `Instance` から取得されます。その間は、`OnSingletonAwake()` が呼ばれておらず、`Persistent` の処理も、行われていません。
- **`HasInstance` は、`Awake` が実行された後（または `Instance` で取得した後）に、`true` になります。**
  シーンに配置していても、まだ `Awake` が実行されていないタイミングでは、`false` を返す場合があります。
- **属性は、派生クラスに付けます。**
  属性は継承されます（`Inherited = true`）。共通の設定を持つ中間クラスを作り、そこに属性を付けることもできます。
- **`AutoCreate = false` で、シーンに無いときは、参照のたびにエラーログが出ます。**
  生成されないため、`Instance` を呼ぶたびに検索とエラーログが発生します。無い可能性がある場合は、`HasInstance` で先に確認してください。
- **エディット中の `Instance` は、検索のみです。**
  エディタ拡張などから呼んだ場合は、シーン上にあれば返し、無ければ `null` になります。生成はされません。
- **メインスレッドから使ってください。**
  Unity の API を使うため、別スレッドからは呼べません。
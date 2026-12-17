//AI
using System.Reflection;
using UnityEngine;

namespace CoreKit.Singleton
{
    /// <summary>
    /// MonoBehaviour用のシングルトン基底クラス。
    /// シーン上の既存インスタンス検索、自動生成、重複破棄、DontDestroyOnLoad、終了時の生成防止を担う。
    /// 派生クラスはAwake/OnDestroyではなく OnSingletonAwake/OnSingletonDestroy を使うこと。
    /// </summary>
    /// <typeparam name="T">派生クラス自身の型</typeparam>
    public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
    {
        private static readonly SingletonOptionsAttribute _options =
            typeof(T).GetCustomAttribute<SingletonOptionsAttribute>(true) ?? new SingletonOptionsAttribute();

        private static T _instance;

        /// <summary>
        /// インスタンス。終了中、または AutoCreate = false で未配置の場合は null を返す。
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // エディット中は生成も保持もしない
                if (!Application.isPlaying)
                {
                    return FindFirstObjectByType<T>(FindObjectsInactive.Include);
                }

                // 終了中の生成は、シーンに残骸オブジェクトを作ってしまうため禁止
                if (SingletonRuntime.IsQuitting)
                {
                    return null;
                }

                _instance = FindFirstObjectByType<T>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                if (!_options.AutoCreate)
                {
                    Debug.LogError($"[SingletonBehaviour] {typeof(T).Name}がシーンに存在せず、AutoCreateも無効です");
                    return null;
                }

                // AddComponent内でAwakeが走り、_instanceが確定する
                _instance = new GameObject(typeof(T).Name).AddComponent<T>();
                return _instance;
            }
        }

        /// <summary>インスタンスが存在するか。生成はしない</summary>
        public static bool HasInstance => _instance != null;

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Debug.LogError($"[SingletonBehaviour] {typeof(T).Name}が重複しています。既存: {_instance.name}, 重複: {name}");
                Destroy(this);
                return;
            }

            _instance = (T)this;

            if (_options.Persistent)
            {
                // DontDestroyOnLoadはルートオブジェクトにしか効かない
                if (transform.parent != null)
                {
                    transform.SetParent(null);
                }

                DontDestroyOnLoad(gameObject);
            }

            OnSingletonAwake();
        }

        protected virtual void OnDestroy()
        {
            // 重複として破棄された側は何もしない
            if (_instance != this)
            {
                return;
            }

            OnSingletonDestroy();
            _instance = null;
        }

        /// <summary>インスタンス確定後に1度だけ呼ばれる初期化処理</summary>
        protected virtual void OnSingletonAwake()
        {
        }

        /// <summary>正規インスタンスの破棄時に呼ばれる後始末</summary>
        protected virtual void OnSingletonDestroy()
        {
        }
    }
}
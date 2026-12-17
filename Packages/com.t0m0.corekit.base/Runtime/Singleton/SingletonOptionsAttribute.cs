//AI
using System;

namespace CoreKit.Singleton
{
    /// <summary>
    /// SingletonBehaviourの派生クラスに付けて、生成・永続化の挙動を指定する属性。
    /// 未指定の場合は Persistent = false, AutoCreate = false として扱う。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class SingletonOptionsAttribute : Attribute
    {
        /// <summary>シーン遷移後も破棄しない(DontDestroyOnLoad)か</summary>
        public bool Persistent { get; set; } = false;

        /// <summary>シーンに存在しないとき、Instance参照時に自動生成するか</summary>
        public bool AutoCreate { get; set; } = false;
    }
}
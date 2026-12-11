//AI
using UnityEngine;

namespace CoreKit.Singleton
{
    /// <summary>
    /// アプリ終了中かどうかを管理する。
    /// Domain Reload無効時にも状態が残らないよう、再生開始時に初期化する。
    /// </summary>
    internal static class SingletonRuntime
    {
        public static bool IsQuitting { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            IsQuitting = false;
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;
        }

        private static void OnQuitting()
        {
            IsQuitting = true;
        }
    }
}
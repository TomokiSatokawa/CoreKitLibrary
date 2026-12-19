#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace CoreKitEditor
{
    public sealed class CoreKitModuleManagerWindow : EditorWindow
    {
        private static readonly ModuleDefinition[] Modules =
        {
            new ModuleDefinition(
                "UI",
                "パネル制御、ホバー判定、選択コントローラーなどのUI機能です。",
                "com.t0m0.corekit.ui",
                "https://github.com/TomokiSatokawa/CoreKitLibrary.git?path=/Packages/com.t0m0.corekit.ui#main")
        };

        private PackageInfo[] _installedPackages = new PackageInfo[0];
        private ListRequest _listRequest;
        private AddRequest _addRequest;
        private RemoveRequest _removeRequest;
        private ModuleDefinition _activeModule;
        private ModuleAction _activeAction;
        private string _errorMessage;
        private string _statusMessage;

        private bool IsBusy
        {
            get { return _listRequest != null || _addRequest != null || _removeRequest != null; }
        }

        [MenuItem("CoreKit/Module Manager")]
        public static void Open()
        {
            GetWindow<CoreKitModuleManagerWindow>("CoreKit Modules");
        }

        private void OnEnable()
        {
            EditorApplication.update += PollRequests;
            RefreshPackages();
        }

        private void OnDisable()
        {
            EditorApplication.update -= PollRequests;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("CoreKit モジュールマネージャー", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "モジュールの追加、更新、削除を行います。操作後はUnity Package Managerが依存関係を解決します。",
                MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("モジュール", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            EditorGUI.BeginDisabledGroup(IsBusy);
            if (GUILayout.Button("Refresh", GUILayout.Width(80)))
                RefreshPackages();
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();

            if (_listRequest != null)
                EditorGUILayout.HelpBox("導入済みパッケージを確認しています...", MessageType.None);

            if (_removeRequest != null)
                EditorGUILayout.HelpBox("モジュールを削除しています...", MessageType.None);

            if (_addRequest != null)
                EditorGUILayout.HelpBox("モジュールを追加しています...", MessageType.None);

            foreach (var module in Modules)
                DrawModule(module);

            if (!string.IsNullOrEmpty(_statusMessage))
                EditorGUILayout.HelpBox(_statusMessage, MessageType.Info);

            if (!string.IsNullOrEmpty(_errorMessage))
                EditorGUILayout.HelpBox(_errorMessage, MessageType.Error);
        }

        private void DrawModule(ModuleDefinition module)
        {
            var installedPackage = FindInstalledPackage(module.PackageName);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(module.DisplayName, EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();

            if (installedPackage != null)
            {
                var status = installedPackage.source == PackageSource.Embedded
                    ? "プロジェクト内に埋め込み済み"
                    : installedPackage.isDirectDependency
                        ? "導入済み"
                        : "依存パッケージ経由で導入済み";
                EditorGUILayout.LabelField(status, EditorStyles.miniLabel, GUILayout.Width(180));

                var canManagePackage = installedPackage.isDirectDependency
                    && installedPackage.source != PackageSource.Embedded;
                EditorGUI.BeginDisabledGroup(IsBusy || !canManagePackage);

                if (installedPackage.source == PackageSource.Git
                    && GUILayout.Button("更新", GUILayout.Width(60)))
                    UpdateModule(module);

                if (GUILayout.Button("削除", GUILayout.Width(60)))
                    DeleteModule(module);

                EditorGUI.EndDisabledGroup();
            }
            else
            {
                EditorGUI.BeginDisabledGroup(IsBusy);
                if (GUILayout.Button("追加", GUILayout.Width(80)))
                    AddModule(module);
                EditorGUI.EndDisabledGroup();
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.LabelField(module.Description, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndVertical();
        }

        private UnityEditor.PackageManager.PackageInfo FindInstalledPackage(string packageName)
        {
            foreach (var package in _installedPackages)
            {
                if (package.name == packageName)
                    return package;
            }

            return null;
        }

        private void RefreshPackages(bool clearMessages = true)
        {
            if (IsBusy)
                return;

            if (clearMessages)
            {
                _errorMessage = null;
                _statusMessage = null;
            }

            _listRequest = Client.List(true, true);
            Repaint();
        }

        private void AddModule(ModuleDefinition module)
        {
            if (IsBusy)
                return;

            _errorMessage = null;
            _statusMessage = module.DisplayName + " を追加しています...";
            _activeModule = module;
            _activeAction = ModuleAction.Add;

            try
            {
                _addRequest = Client.Add(module.GitUrl);
            }
            catch (System.Exception exception)
            {
                _errorMessage = exception.Message;
                _statusMessage = null;
                ClearActiveAction();
            }

            Repaint();
        }

        private void UpdateModule(ModuleDefinition module)
        {
            if (IsBusy)
                return;

            _errorMessage = null;
            _statusMessage = module.DisplayName + " を更新しています...";
            _activeModule = module;
            _activeAction = ModuleAction.Update;

            try
            {
                // Removing and re-adding the Git dependency makes UPM fetch the current branch revision.
                _removeRequest = Client.Remove(module.PackageName);
            }
            catch (System.Exception exception)
            {
                _errorMessage = exception.Message;
                _statusMessage = null;
                ClearActiveAction();
            }

            Repaint();
        }

        private void DeleteModule(ModuleDefinition module)
        {
            if (IsBusy)
                return;

            if (!EditorUtility.DisplayDialog(
                    "CoreKit モジュールの削除",
                    module.DisplayName + " をこのプロジェクトの依存関係から削除します。続けますか？",
                    "削除",
                    "キャンセル"))
                return;

            _errorMessage = null;
            _statusMessage = module.DisplayName + " を削除しています...";
            _activeModule = module;
            _activeAction = ModuleAction.Delete;

            try
            {
                _removeRequest = Client.Remove(module.PackageName);
            }
            catch (System.Exception exception)
            {
                _errorMessage = exception.Message;
                _statusMessage = null;
                ClearActiveAction();
            }

            Repaint();
        }

        private void PollRequests()
        {
            if (_listRequest != null && _listRequest.IsCompleted)
            {
                if (_listRequest.Status == StatusCode.Success)
                {
                    var packages = new List<PackageInfo>();
                    foreach (var package in _listRequest.Result)
                        packages.Add(package);
                    _installedPackages = packages.ToArray();
                }
                else
                {
                    _errorMessage = _listRequest.Error != null
                        ? _listRequest.Error.message
                        : "導入済みパッケージを読み込めませんでした。";
                }

                _listRequest = null;
                Repaint();
            }

            if (_addRequest != null && _addRequest.IsCompleted)
            {
                if (_addRequest.Status == StatusCode.Success)
                {
                    _statusMessage = _activeAction == ModuleAction.Update
                        ? _activeModule.DisplayName + " を更新しました。"
                        : _activeModule.DisplayName + " を追加しました。";
                    _addRequest = null;
                    ClearActiveAction();
                    RefreshPackages(false);
                }
                else
                {
                    var requestError = _addRequest.Error != null
                        ? _addRequest.Error.message
                        : "モジュールを追加できませんでした。";
                    _errorMessage = _activeAction == ModuleAction.Update
                        ? _activeModule.DisplayName + " を削除した後、再追加できませんでした。 " + requestError
                        : requestError;
                    _statusMessage = null;
                    _addRequest = null;
                    ClearActiveAction();
                    Repaint();
                }
            }

            if (_removeRequest != null && _removeRequest.IsCompleted)
            {
                if (_removeRequest.Status != StatusCode.Success)
                {
                    _errorMessage = _removeRequest.Error != null
                        ? _removeRequest.Error.message
                        : "モジュールを削除できませんでした。";
                    _statusMessage = null;
                    _removeRequest = null;
                    ClearActiveAction();
                    Repaint();
                    return;
                }

                _removeRequest = null;

                if (_activeAction == ModuleAction.Update)
                {
                    try
                    {
                        _statusMessage = _activeModule.DisplayName + " を再追加しています...";
                        _addRequest = Client.Add(_activeModule.GitUrl);
                    }
                    catch (System.Exception exception)
                    {
                        _errorMessage = _activeModule.DisplayName + " を削除した後、再追加できませんでした。 " + exception.Message;
                        _statusMessage = null;
                        ClearActiveAction();
                    }
                }
                else
                {
                    _statusMessage = _activeModule.DisplayName + " を削除しました。";
                    ClearActiveAction();
                    RefreshPackages(false);
                }

                Repaint();
            }
        }

        private void ClearActiveAction()
        {
            _activeModule = null;
            _activeAction = ModuleAction.None;
        }

        private enum ModuleAction
        {
            None,
            Add,
            Update,
            Delete
        }

        private sealed class ModuleDefinition
        {
            public readonly string DisplayName;
            public readonly string Description;
            public readonly string PackageName;
            public readonly string GitUrl;

            public ModuleDefinition(string displayName, string description, string packageName, string gitUrl)
            {
                DisplayName = displayName;
                Description = description;
                PackageName = packageName;
                GitUrl = gitUrl;
            }
        }
    }
}
#endif
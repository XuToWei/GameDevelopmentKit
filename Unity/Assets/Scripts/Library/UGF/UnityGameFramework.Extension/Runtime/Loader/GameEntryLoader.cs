using System;
using System.Collections;
using GameFramework;
using UnityEngine;
using UnityGameFramework.Runtime;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine.Networking;
using Utility = GameFramework.Utility;
#if WEIXINMINIGAME || UNITY_WECHATMINIGAME
using WeChatWASM;
#endif
#endif

namespace UnityGameFramework.Extension
{
    public class GameEntryLoader : MonoBehaviour
    {
        public const string LauncherResourceGroupName = "Launcher";
        public const string LauncherResourceName = "Auto/Launcher";
        public static string GameEntryPrefabAssetPath
        {
            get
            {
                if (Application.platform == RuntimePlatform.WebGLPlayer)
                {
                    return "Assets/Res/GameEntry.WebGL.prefab";
                }
                return "Assets/Res/GameEntry.prefab";
            }
        }

        private const string LauncherResourceSavePathKey = "Setting.LauncherResourceSavePath";
        
        //注意这里需要和SettingComponent里的一致，不能后续修改
        [SerializeField]
        private SettingHelperBase m_SettingHelper;
        [SerializeField]
        private GameObject m_DefaultGameEntryPrefab;
        [SerializeField]
        private bool m_EditorResourceMode;
        [SerializeField]
        private bool m_EnableEditorCodeBytesMode;

#if UNITY_EDITOR
        private void OnValidate()
        {
            EditorApplication.delayCall += DelayRefresh;
        }

        private void DelayRefresh()
        {
            EditorApplication.delayCall -= DelayRefresh;
            if (this == null)
            {
                return;
            }

            Refresh();
        }

        /// <summary>
        /// 刷新默认 GameEntry Prefab，并同步 SettingHelper 类型后保存场景。
        /// </summary>
        public void Refresh()
        {
            m_DefaultGameEntryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GameEntryPrefabAssetPath);
            if (m_DefaultGameEntryPrefab == null)
            {
                throw new GameFrameworkException(Utility.Text.Format("Can not load GameEntry prefab '{0}'.", GameEntryPrefabAssetPath));
            }

            SettingComponent settingComponent = m_DefaultGameEntryPrefab.GetComponentInChildren<SettingComponent>(true);
            if (settingComponent == null)
            {
                throw new GameFrameworkException("Setting component is invalid.");
            }

            if (m_SettingHelper == null)
            {
                throw new GameFrameworkException("Setting helper is invalid.");
            }

            using (SerializedObject serializedObject = new SerializedObject(settingComponent))
            {
                string helperTypeName = serializedObject.FindProperty("m_SettingHelperTypeName").stringValue;
                Type helperType = Utility.Assembly.GetType(helperTypeName);
                if (helperType == null)
                {
                    throw new GameFrameworkException(Utility.Text.Format("Can not find setting helper type '{0}'.", helperTypeName));
                }

                if (m_SettingHelper.GetType() != helperType)
                {
                    GameObject helperGameObject = m_SettingHelper.gameObject;
                    DestroyImmediate(m_SettingHelper);
                    m_SettingHelper = helperGameObject.AddComponent(helperType) as SettingHelperBase;
                }
            }

            EditorUtility.SetDirty(this);
            if (gameObject.scene.IsValid())
            {
                EditorSceneManager.SaveScene(gameObject.scene);
            }
        }
#endif

        private IEnumerator Start()
        {
            m_EditorResourceMode &= Application.isEditor;
            if (m_EditorResourceMode)
            {
                Instantiate(m_DefaultGameEntryPrefab, Vector3.zero, Quaternion.identity);
            }
            else
            {
                string resourcePath = GetResourcePath();
                if (string.IsNullOrEmpty(resourcePath))
                {
                    Instantiate(m_DefaultGameEntryPrefab, Vector3.zero, Quaternion.identity);
                }
                else
                {
                    AssetBundle bundle = null;
#if UNITY_WEBGL && !UNITY_EDITOR
                    UnityWebRequest webRequest;
#if WEIXINMINIGAME || UNITY_WECHATMINIGAME
                    webRequest = WXAssetBundle.GetAssetBundle(Utility.Path.GetRemotePath(resourcePath));
#else
                    webRequest = UnityWebRequestAssetBundle.GetAssetBundle(Utility.Path.GetRemotePath(resourcePath));
#endif
                    webRequest.disposeDownloadHandlerOnDispose = false;
                    yield return webRequest.SendWebRequest();
#if WEIXINMINIGAME || UNITY_WECHATMINIGAME
                    DownloadHandlerWXAssetBundle downloadHandler = webRequest.downloadHandler as DownloadHandlerWXAssetBundle;
                    bundle = downloadHandler != null ? downloadHandler.assetBundle : null;
#else
                    bundle = string.IsNullOrEmpty(webRequest.error) ? DownloadHandlerAssetBundle.GetContent(webRequest) : null;
#endif
                    webRequest.Dispose();
#else
                    AssetBundleCreateRequest assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(resourcePath);
                    yield return assetBundleCreateRequest;
                    bundle = assetBundleCreateRequest.assetBundle;
#endif
                    UnityEngine.Object gameEntryPrefab = m_DefaultGameEntryPrefab;
                    if (bundle == null)
                    {
                        Log.Error("GameEntryLoader load asset bundle '{0}' failure.", resourcePath);
                    }
                    else
                    {
                        AssetBundleRequest assetBundleRequest = bundle.LoadAssetAsync<GameObject>(GameEntryPrefabAssetPath);
                        yield return assetBundleRequest;
                        if (assetBundleRequest.asset == null)
                        {
                            Log.Error("GameEntryLoader load asset '{0}' failure.", GameEntryPrefabAssetPath);
                        }
                        else
                        {
                            gameEntryPrefab = assetBundleRequest.asset;
                        }
#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME) && !UNITY_EDITOR
                        bundle.WXUnload(false);
#else
                        bundle.Unload(false);
#endif
                    }
                    Instantiate(gameEntryPrefab, Vector3.zero, Quaternion.identity);
                }
            }
#if UNITY_EDITOR
            GameEntry.GetComponent<BaseComponent>().EditorResourceMode = m_EditorResourceMode;
            GameEntry.GetComponent<CodeRunnerComponent>().EnableCodeBytesMode = m_EnableEditorCodeBytesMode;
#endif
            Destroy(gameObject);
        }

        private string GetResourcePath()
        {
            if (m_SettingHelper == null)
            {
                Log.Error("Setting helper is invalid.");
                return string.Empty;
            }

            m_SettingHelper.Load();
            return m_SettingHelper.GetString(LauncherResourceSavePathKey);
        }

        public static void SaveResourcePath(string resourcePath)
        {
            SettingComponent settingComponent = GameEntry.GetComponent<SettingComponent>();
            if (settingComponent == null)
            {
                throw new GameFrameworkException("Setting component is invalid.");
            }

            settingComponent.SetString(LauncherResourceSavePathKey, resourcePath);
            settingComponent.Save();
        }
    }
}

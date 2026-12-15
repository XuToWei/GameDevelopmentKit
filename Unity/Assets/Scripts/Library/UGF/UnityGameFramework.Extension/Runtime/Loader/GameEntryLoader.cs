using System.Collections;
using GameFramework;
using UnityEngine;
using UnityGameFramework.Runtime;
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
#if UNITY_WEBGL
        public const string GameEntryPrefabAssetPath = "Assets/Res/GameEntry.WebGL.prefab";
#else
        public const string GameEntryPrefabAssetPath = "Assets/Res/GameEntry.prefab";
#endif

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
                    Object gameEntryPrefab = m_DefaultGameEntryPrefab;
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

using System;
using System.IO;
using UnityGameFramework.Runtime;
#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME) && !UNITY_EDITOR
using WeChatWASM;
#endif

namespace UnityGameFramework.Extension
{
    public class SettingHelper : DefaultSettingHelper
    {
        private const string SettingStorageKey = "GameFrameworkSetting.dat";

        public override bool Load()
        {
#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME) && !UNITY_EDITOR
            try
            {
                if (!WX.StorageHasKeySync(SettingStorageKey))
                {
                    return true;
                }

                string data = WX.StorageGetStringSync(SettingStorageKey, string.Empty);
                if (string.IsNullOrEmpty(data))
                {
                    return true;
                }

                using (MemoryStream stream = new MemoryStream(Convert.FromBase64String(data)))
                {
                    Serializer.Deserialize(stream);
                    return true;
                }
            }
            catch (Exception exception)
            {
                Log.Warning("Load settings failure with exception '{0}'.", exception);
                return false;
            }
#else
            return base.Load();
#endif
        }

        public override bool Save()
        {
#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME) && !UNITY_EDITOR
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    if (!Serializer.Serialize(stream, Setting))
                    {
                        return false;
                    }

                    WX.StorageSetStringSync(SettingStorageKey, Convert.ToBase64String(stream.ToArray()));
                    return true;
                }
            }
            catch (Exception exception)
            {
                Log.Warning("Save settings failure with exception '{0}'.", exception);
                return false;
            }
#else
            return base.Save();
#endif
        }
    }
}

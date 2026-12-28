#if UNITY_EDITOR
using System.IO;
using UnityEditor;

namespace Apollo.EditorTools
{
    /// <summary>Сборка APK на GitHub Actions: завершает Unity с ошибкой, если APK не получился.</summary>
    public static class ApolloCiBuild
    {
        public static void Build()
        {
            string apk = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "ApolloShadowOfAthens.apk");
            if (File.Exists(apk)) File.Delete(apk);
            ApolloProjectBuilder.BuildAndroid(false);
            EditorApplication.Exit(File.Exists(apk) ? 0 : 1);
        }
    }
}
#endif

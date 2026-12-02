using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlcheBoom.Bootstrap
{
    [DisallowMultipleComponent]
    public sealed class BootstrapLoader : MonoBehaviour
    {
        private bool loading;
        private string error;

        private IEnumerator Start()
        {
            if (loading) yield break;
            loading = true;
            const string scenePath = "Assets/_Project/Scenes/FoundationSandbox.unity";
            if (!Application.CanStreamedLevelBeLoaded(scenePath))
            {
                error = "FoundationSandbox is missing from the build scene list. See docs/unity-setup.md.";
                Debug.LogError(error, this);
                yield break;
            }
            yield return SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(24, 24, Screen.width - 48, 100), error ?? "Alche-Boom foundation: loading sandbox...");
        }
    }
}

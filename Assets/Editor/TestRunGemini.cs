using UnityEngine;
using UnityEditor;
using Cysharp.Threading.Tasks;
using GoogleApis;
using GoogleApis.GenerativeLanguage;

public static class TestRunGemini
{
    [MenuItem("Tools/Run Gemini Test")]
    public static void RunTest()
    {
        RunTestAsync().Forget();
    }

    private static async UniTaskVoid RunTestAsync()
    {
        try
        {
            Debug.Log("Testing Gemini...");
            var settings = GoogleApiSettings.Get();
            var client = new GenerativeAIClient(settings);
            var model = client.GetModel("models/gemini-3-flash-preview");
            
            var request = new GenerateContentRequest
            {
                Contents = new[]
                {
                    new Content(Role.user, new Part { Text = "hello" })
                }
            };

            var res = await model.GenerateContentAsync(request, System.Threading.CancellationToken.None);
            
            var firstCandidate = res.Candidates?.Length > 0 ? res.Candidates[0] : null;
            var parts = firstCandidate?.Content?.Parts;
            
            if (parts != null && parts.Count > 0)
            {
                Debug.Log($"SUCCESS! Response: {parts[0].Text}");
            }
            else
            {
                Debug.Log("Response empty.");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"TEST FAILED: {e}");
        }
    }
}

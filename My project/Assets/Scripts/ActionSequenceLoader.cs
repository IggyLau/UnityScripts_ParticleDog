using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

public class ActionSequenceLoader : MonoBehaviour
{
    [Header("Server Configuration")]
    [SerializeField] public string sequenceUrl = "http://127.0.0.1:50007/get_sequence";
    [SerializeField] public string fistUrl = "http://127.0.0.1:50007/get_fist";
    [SerializeField] public string fingerSequenceUrl = "http://127.0.0.1:50007/get_Fingersequence";

    public void GetSequence(System.Action<SequenceRoot> onComplete)
    {
        StartCoroutine(DownloadData(sequenceUrl, (json) => {
            if (!string.IsNullOrEmpty(json))
            {
                SequenceRoot sequence = JsonConvert.DeserializeObject<SequenceRoot>(json);
                onComplete?.Invoke(sequence);
            }
            else
            {
                onComplete?.Invoke(null);
            }
        }));
    }

    public void GetFistStatus(System.Action<bool> onComplete)
    {
        Debug.Log($"ActionSequenceLoader: Requesting fist status from {fistUrl}");
        StartCoroutine(DownloadData(fistUrl, (json) => {
            if (!string.IsNullOrEmpty(json))
            {
                Debug.Log($"ActionSequenceLoader: Received fist response: {json}");
                FistResponse response = JsonConvert.DeserializeObject<FistResponse>(json);
                onComplete?.Invoke(response.fist_closed);
            }
            else
            {
                Debug.LogWarning("ActionSequenceLoader: No fist response received, defaulting to false");
                onComplete?.Invoke(false);
            }
        }));
    }

    public void GetFingerSequence(System.Action<FingerSequenceRoot> onComplete)
    {
        try
        {
            Debug.Log($"ActionSequenceLoader: Requesting finger sequence from {fingerSequenceUrl}");
            StartCoroutine(DownloadData(fingerSequenceUrl, (json) => {
                try
                {
                    if (!string.IsNullOrEmpty(json))
                    {
                        Debug.Log($"ActionSequenceLoader: Received finger sequence: {json}");
                        FingerSequenceRoot sequence = JsonConvert.DeserializeObject<FingerSequenceRoot>(json);
                        onComplete?.Invoke(sequence);
                    }
                    else
                    {
                        Debug.LogWarning("ActionSequenceLoader: No finger sequence received");
                        onComplete?.Invoke(null);
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"ActionSequenceLoader: Error parsing finger sequence JSON: {e.Message}");
                    Debug.LogError($"Raw JSON: {json}");
                    onComplete?.Invoke(null);
                }
            }));
        }
        catch (System.Exception e)
        {
            Debug.LogError($"ActionSequenceLoader: Error in GetFingerSequence: {e.Message}");
            Debug.LogError($"Stack trace: {e.StackTrace}");
            onComplete?.Invoke(null);
        }
    }

    private IEnumerator DownloadData(string url, System.Action<string> onComplete)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            onComplete?.Invoke(json);
        }
        else
        {
            Debug.LogError($"Server request failed for {url}: {request.error}");
            onComplete?.Invoke(null);
        }
    }
}

// Original sequence data structure
public class SequenceRoot
{
    public List<ActionStep> sequence { get; set; }
}

public class ActionStep
{
    public string action { get; set; }
    public Dictionary<string, float> emotions { get; set; }
}

// New data structures for fist and finger sequence
public class FistResponse
{
    public bool fist_closed { get; set; }
}

public class FingerSequenceRoot
{
    public List<FingerHistory> history { get; set; }
}

public class FingerHistory
{
    public string emotion { get; set; }
    public float emotion_strength { get; set; }
    public bool face_detected { get; set; }
    public string keypoint { get; set; }
    public string point_history { get; set; }
}
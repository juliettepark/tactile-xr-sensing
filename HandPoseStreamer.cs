using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;

// This class is the "envelope" for our JSON packet
[Serializable]
public class HandPosePacket
{
    public string type = "HAND_POSE";
    public long ts; // Timestamp in ms
    public List<float> data = new List<float>(); // Flattened bone Px, Py, Pz, Qx...
}

public class HandPoseStreamer : MonoBehaviour
{
    [Header("References")]
    public OVRSkeleton leftHandSkeleton;
    public OVRSkeleton rightHandSkeleton;
    public WebSocketClient webSocketClient;
    // public TextMeshProUGUI debugDisplayText;
    public DataLabelManager labelManager;

    [Header("Settings")]
    public float logInterval = 0.033f; // ~30Hz

    private bool isRecording = false;
    private float timer;
    private long startTime;

    private List<OVRBone> _leftBoneCache;
    private List<OVRBone> _rightBoneCache;

    // Bone Map
    private readonly List<(OVRSkeleton.BoneId id, string name)> boneMap = new List<(OVRSkeleton.BoneId, string)>
    {
        // Roots
        (OVRSkeleton.BoneId.XRHand_Wrist, "XRHand_Wrist"),
        (OVRSkeleton.BoneId.XRHand_Palm, "XRHand_Palm"),

        // Thumb
        (OVRSkeleton.BoneId.XRHand_ThumbMetacarpal,     "XRHand_ThumbMetacarpal"),
        (OVRSkeleton.BoneId.XRHand_ThumbProximal,       "XRHand_ThumbProximal"),
        (OVRSkeleton.BoneId.XRHand_ThumbDistal,         "XRHand_ThumbDistal"),
        (OVRSkeleton.BoneId.XRHand_ThumbTip,            "XRHand_ThumbTip"),

        // Index
        (OVRSkeleton.BoneId.XRHand_IndexMetacarpal,     "XRHand_IndexMetacarpal"),
        (OVRSkeleton.BoneId.XRHand_IndexProximal,       "XRHand_IndexProximal"),
        (OVRSkeleton.BoneId.XRHand_IndexIntermediate,   "XRHand_IndexIntermediate"),
        (OVRSkeleton.BoneId.XRHand_IndexDistal,         "XRHand_IndexDistal"),
        (OVRSkeleton.BoneId.XRHand_IndexTip,            "XRHand_IndexTip"),

        // Middle
        (OVRSkeleton.BoneId.XRHand_MiddleMetacarpal,    "XRHand_MiddleMetacarpal"),
        (OVRSkeleton.BoneId.XRHand_MiddleProximal,      "XRHand_MiddleProximal"),
        (OVRSkeleton.BoneId.XRHand_MiddleIntermediate,  "XRHand_MiddleIntermediate"),
        (OVRSkeleton.BoneId.XRHand_MiddleDistal,        "XRHand_MiddleDistal"),
        (OVRSkeleton.BoneId.XRHand_MiddleTip,           "XRHand_MiddleTip"),

        // Ring
        (OVRSkeleton.BoneId.XRHand_RingMetacarpal,      "XRHand_RingMetacarpal"),
        (OVRSkeleton.BoneId.XRHand_RingProximal,        "XRHand_RingProximal"),
        (OVRSkeleton.BoneId.XRHand_RingIntermediate,    "XRHand_RingIntermediate"),
        (OVRSkeleton.BoneId.XRHand_RingDistal,          "XRHand_RingDistal"),
        (OVRSkeleton.BoneId.XRHand_RingTip,             "XRHand_RingTip"),

        // Little
        (OVRSkeleton.BoneId.XRHand_LittleMetacarpal,    "XRHand_LittleMetacarpal"),
        (OVRSkeleton.BoneId.XRHand_LittleProximal,      "XRHand_LittleProximal"),
        (OVRSkeleton.BoneId.XRHand_LittleIntermediate,  "XRHand_LittleIntermediate"),
        (OVRSkeleton.BoneId.XRHand_LittleDistal,        "XRHand_LittleDistal"),
        (OVRSkeleton.BoneId.XRHand_LittleTip,           "XRHand_LittleTip")
    };

    // Start or stop the hand pose data streaming
    public void ToggleStreaming()
    {
        if (!isRecording) StartStreaming();
        else StopStreaming();
    }

    private void StartStreaming()
    {
        if (isRecording) return;

        // Get the data label from Manager
        string sessionLabel = labelManager.GetCurrentLabel();

        // Send a specialized START message
        // Notify Laptop to start listening to the data stream
        string startMsg = $"{{\"type\": \"START_RECORDING\", \"label\": \"{sessionLabel}\"}}";
        webSocketClient.Send(startMsg);
        
        Debug.Log($"Started recording session with label: {sessionLabel}");
        
        startTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        isRecording = true;
        Debug.Log("Streaming Started");
    }

    private void StopStreaming()
    {
        if (!isRecording) return;
        isRecording = false;
        
        // Notify Laptop to save and close the CSV
        webSocketClient.Send("{\"type\":\"STOP_RECORDING\"}");
        Debug.Log("Streaming Stopped");
    }

    // Only send data at the specified rate
    void Update()
    {
        if (!isRecording) return;

        timer += Time.deltaTime;
        if (timer >= logInterval)
        {
            SendCurrentPose();
            timer = 0f;
        }
    }

    // Create the handpose JSON packet and fill with current bone data
    void SendCurrentPose()
    {
        HandPosePacket packet = new HandPosePacket();

        // Prepare the data label
        string currentLabel = "none";
        if (labelManager != null) {
            currentLabel = labelManager.GetCurrentLabel();
        }

        // Subtract start time so we can track the time since the start of the recording
        packet.ts = DateTimeOffset.Now.ToUnixTimeMilliseconds() - startTime;

        // Pack left hand then right hand into the flat list
        PackHand(leftHandSkeleton, ref _leftBoneCache, packet.data);
        PackHand(rightHandSkeleton, ref _rightBoneCache, packet.data);

        // Convert to JSON and ship it!
        string json = JsonUtility.ToJson(packet);
        webSocketClient.Send(json);
        Debug.Log(json);
        // debugDisplayText.text = json;
    }

    // Put bone data of each joint into the data list of the latest data packet
    void PackHand(OVRSkeleton skeleton, ref List<OVRBone> boneCache, List<float> dataList)
    {
        if (skeleton.IsInitialized)
        {
            if (boneCache == null || boneCache.Count != boneMap.Count)
                RebuildBoneCache(skeleton, out boneCache);

            foreach (var bone in boneCache) {
                if (bone != null) {
                    // Location/position of bone
                    Vector3 p = bone.Transform.position;
                    // Rotation of bone
                    Quaternion r = bone.Transform.rotation;

                    // Add 7 values per bone
                    // Only include 4 decimal places
                    // Convert to float and round to 4 decimal places
                    dataList.Add((float)Math.Round(p.x, 4)); 
                    dataList.Add((float)Math.Round(p.y, 4)); 
                    dataList.Add((float)Math.Round(p.z, 4));

                    dataList.Add((float)Math.Round(r.x, 4)); 
                    dataList.Add((float)Math.Round(r.y, 4)); 
                    dataList.Add((float)Math.Round(r.z, 4)); 
                    dataList.Add((float)Math.Round(r.w, 4));
                } else { 
                    for (int i = 0; i < 7; i++) dataList.Add(0f); 
                }
            }
        } else { for (int i = 0; i < boneMap.Count * 7; i++) dataList.Add(0f); }
    }

    private void RebuildBoneCache(OVRSkeleton skeleton, out List<OVRBone> cache)
    {
        cache = new List<OVRBone>(boneMap.Count);

        // Create bone dictionary
        var tempBoneDict = new Dictionary<OVRSkeleton.BoneId, OVRBone>();
        foreach (var b in skeleton.Bones) if (!tempBoneDict.ContainsKey(b.Id)) tempBoneDict.Add(b.Id, b);
        
        // Populate list in the exact order of boneMap
        foreach (var mapItem in boneMap) {
            if (tempBoneDict.TryGetValue(mapItem.id, out OVRBone foundBone)) {
                cache.Add(foundBone);
            } else { // This shouldn't happen for a standard OpenXR hand, but handle gracefully
                cache.Add(null);
            }
        }
    }
}

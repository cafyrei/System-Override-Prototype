using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

public class CutsceneCameraRegistry : MonoBehaviour
{
    public static CutsceneCameraRegistry Instance;
    public string defaultCameraID;

    [System.Serializable]
    public class CameraEntry
    {
        public string id;
        public CinemachineCamera cam;
    }

    public List<CameraEntry> cameras;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ResetToDefault();
    }

    public void Activate(string id)
    {
        foreach (var c in cameras)
        {
            if (c != null)
            {
                c.cam.Priority = (c.id == id) ? 4 : 0;
            }
        }
    }
    public void ResetToDefault()
    {
        Activate(defaultCameraID);
    }
}
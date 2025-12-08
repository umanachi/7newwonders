using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;

public class MultipleImageManager : MonoBehaviour
{
    [SerializeField] List<GameObject> prefabsToSpawn = new List<GameObject>();
    private ARTrackedImageManager m_imageManager;
    private Dictionary<string, GameObject> m_arObjects;
    public Dictionary<string, string> WondersInfo = new Dictionary<string, string>()
    {
        {"tajmahal", "TAJ MAHAL INFO" },
        {"petra", "PETRA INFO" },
        {"machupicchu", "MACHU PICCHU INFO" },
        {"greatwall", "GREAT WALL OF CHINA INFO" },
        {"colosseum", "COLOSSEUM INFO" },
        {"christredeemer", "CHRIST THE REDEEMER INFO" },
        {"chichenitza", "CHICHEN ITZA INFO" }
    };

    private void Start()
    {
        m_imageManager = GetComponent<ARTrackedImageManager>();
        if (m_imageManager == null) return;
        m_imageManager.trackablesChanged.AddListener(OnImagesTrackedChanged);
        m_arObjects = new Dictionary<string, GameObject>();
        SetupSceneElements();
    }

    private void OnDestroy()
    {
        m_imageManager.trackablesChanged.RemoveListener(OnImagesTrackedChanged);
    }

    private void SetupSceneElements()
    {
        foreach (var prefab in prefabsToSpawn)
        {
            var arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name;
            arObject.gameObject.SetActive(false);
            m_arObjects.Add(arObject.name, arObject);
        }
    }

    private void OnImagesTrackedChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach (var trackedImage in eventArgs.removed)
        {
            UpdateTrackedImages(trackedImage.Value);
        }
    }

    private void UpdateTrackedImages(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;
        if (trackedImage.trackingState is TrackingState.Limited or TrackingState.None)
        {
            m_arObjects[trackedImage.referenceImage.name].gameObject.SetActive(false);
            return;
        }
        /*
        Pose pose = new Pose(trackedImage.transform.position, trackedImage.transform.rotation);
        var result = await _anchorManager.TryAddAnchorAsync(pose);

        if (result.status.IsSuccess())
        {
            ARAnchor anchor = result.value;
            m_arObjects[trackedImage.referenceImage.name].transform.SetParent(anchor.transform);
            m_arObjects[trackedImage.referenceImage.name].transform.localPosition = Vector3.zero;
            m_arObjects[trackedImage.referenceImage.name].transform.localRotation = Quaternion.identity;
            m_arObjects[trackedImage.referenceImage.name].gameObject.SetActive(true);
        }
        */
        //if (!(m_arObjects[trackedImage.referenceImage.name].activeSelf))
        //{
        if (!m_arObjects[trackedImage.referenceImage.name].activeSelf)
        {
            m_arObjects[trackedImage.referenceImage.name].transform.position = trackedImage.transform.position;
            m_arObjects[trackedImage.referenceImage.name].transform.rotation = trackedImage.transform.rotation;
            m_arObjects[trackedImage.referenceImage.name].transform.SetParent(null);
            m_arObjects[trackedImage.referenceImage.name].gameObject.SetActive(true);
        }
        
        //}



    }

}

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
        {"tajmahal", "- The Taj Mahal is a marble mausoleum in Uttar Pradesh, India.\n- It was commisioned in 1631 by the 5th Mughal emperor Shah Jahan to house his wife's tomb." },
        {"petra", "- Petra is an ancient city and archaeological site in southern Jordan.\n- It is famous for rock-cut architecture (notably the 1st century Al-Khazneh tomb displayed here)." },
        {"machupicchu", "- Machu Picchu is a 15th-century Inca citadel in Peru on a mountain ridge at 7,970 feet, often called the 'Lost City of the Incas'." },
        {"greatwall", "- The Great Wall of China is a series of fortification built from the 7th century as protection against nomadic groups.\n- The 'wall' spans 13,171 miles." },
        {"colosseum", "- The Colosseum is a limestone amphitheatre in the center of Rome, Italy, and was completed in 80 AD.\n- It is the largest ancient and standing amphitheatre in the world." },
        {"christredeemer", "- Christ the Redeemer is a statue of Jesus in Rio de Janeiro, Brazil, completed in 1931.\n- It is 98 ft tall, weighs 635 metric tons, and is located at the peak of the Corcovado mountain." },
        {"chichenitza", "- Chichén Itzá was a Mayan city in Yucatán, Mexico.\n- It may have had the most diverse population in the Maya world.\n- This is one of the most famous buildings, the Temple of Kukulcán." }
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

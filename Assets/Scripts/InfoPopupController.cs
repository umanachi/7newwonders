using UnityEngine;
using TMPro;

public class InfoPopupController : MonoBehaviour
{
    [SerializeField] public GameObject infoTextPrefab;

    public Vector3 textOffset = new Vector3(0, 3f, 0);

    private GameObject spawnedTextObject;
    private MultipleImageManager multiImageManager;
    private Transform mainCameraTransform;
    
    void Start()
    {
        multiImageManager = FindFirstObjectByType<MultipleImageManager>();
        mainCameraTransform = Camera.main.transform;
        string prefabName = this.gameObject.name;
        string infoText = "Info not found";
        if (multiImageManager.WondersInfo.ContainsKey(prefabName))
        {
            infoText = multiImageManager.WondersInfo[prefabName];
        }
        spawnedTextObject = Instantiate(infoTextPrefab, transform);
        spawnedTextObject.transform.localPosition = textOffset;

        TMP_Text tmpComponent = spawnedTextObject.GetComponentInChildren<TMP_Text>();
        if (tmpComponent != null)
        {
            tmpComponent.text = infoText;
        }
        spawnedTextObject.SetActive(true);
    }

    void LateUpdate()
    {
        if (spawnedTextObject != null)
        {
            spawnedTextObject.transform.rotation = mainCameraTransform.rotation;
        }
    }
}
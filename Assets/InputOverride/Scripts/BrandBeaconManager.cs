using UnityEngine;
using TMPro;
using SpatialSys.UnitySDK;

public class BrandBeaconManager : MonoBehaviour
{
    [Header("Prefab ма€чка (Canvas World Space)")]
    [SerializeField] private GameObject brandBeaconPrefab;

    private GameObject activeBeacon;

    public void ShowBeacon(Vector3 position, string brandName)
    {
        HideBeacon();

        if (brandBeaconPrefab == null)
        {
            Debug.LogWarning("BrandBeaconPrefab не назначен!");
            return;
        }

        Vector3 beaconPosition = position + Vector3.up * 2.5f;
        activeBeacon = Instantiate(brandBeaconPrefab, beaconPosition, Quaternion.identity);

        if (SpatialBridge.cameraService != null)
        {
            Vector3 camPos = SpatialBridge.cameraService.position;
            activeBeacon.transform.LookAt(camPos);
            activeBeacon.transform.Rotate(0, 180f, 0);
        }

        TMP_Text beaconText = activeBeacon.GetComponentInChildren<TMP_Text>();
        if (beaconText != null)
            beaconText.text = brandName;
    }

    public void HideBeacon()
    {
        if (activeBeacon != null)
        {
            Destroy(activeBeacon);
            activeBeacon = null;
        }
    }
}

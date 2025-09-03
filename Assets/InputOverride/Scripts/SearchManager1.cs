using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using SpatialSys.UnitySDK;

public enum BrandCategory
{
    Все,
    Мебель,
    Свет,
    Сантехника,
    Стены_Потолок,
    Пол,
    Окна_Двери,
    Кухни,
    Прочее
}

[Serializable]
public class BrandData
{
    public string brandName;
    [TextArea(2, 4)] public string description;
    public string location;
    [TextArea(2, 4)] public string additionalLocationInfo;
    public Sprite logo;
    public string websiteUrl;
    public BrandCategory category = BrandCategory.Прочее;
    public Transform brandLocation;
}

public class SearchManager1 : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_InputField searchInputField;
    [SerializeField] private RectTransform contentContainer;
    [SerializeField] private Button brandButtonPrefab;

    [Header("Brand Data")]
    [SerializeField] private List<BrandData> brands = new List<BrandData>();
    [SerializeField] private float buttonHeight = 40f;

    [Header("Info Panel")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TMP_Text infoBrandName;
    [SerializeField] private TMP_Text infoDescription;
    [SerializeField] private TMP_Text infoLocation;
    [SerializeField] private TMP_Text infoAdditionalLocationInfo;
    [SerializeField] private Image infoLogo;
    [SerializeField] private Button websiteButton;

    [Header("Buttons")]
    [SerializeField] private Button findButton;
    [SerializeField] private Button returnButton;
    [SerializeField] private Button navigationButton;
    [SerializeField] private Button closeSearchMenuButton;

    [Header("Search Menu")]
    [SerializeField] private GameObject searchMenuPanel;

    [Header("Category Dropdown")]
    [SerializeField] private TMP_Dropdown categoryDropdown;

    [Header("Brand Beacon")]
    [SerializeField] private BrandBeaconManager beaconManager;

    private List<Button> activeButtons = new List<Button>();
    private List<Button> pooledButtons = new List<Button>();
    private string _currentWebsiteUrl;
    private Transform _currentBrandLocation;
    private BrandData _currentBrandData;
    private BrandCategory currentSelectedCategory = BrandCategory.Все;

    void Start()
    {
        if (brandButtonPrefab != null && brandButtonPrefab.gameObject.activeSelf)
            brandButtonPrefab.gameObject.SetActive(false);

        if (searchInputField != null)
            searchInputField.onValueChanged.AddListener(OnSearchValueChanged);

        if (websiteButton != null)
        {
            websiteButton.onClick.AddListener(OpenWebsite);
            websiteButton.gameObject.SetActive(false);
        }

        if (findButton != null)
        {
            findButton.onClick.RemoveAllListeners();
            findButton.onClick.AddListener(OnFindButtonClicked);
            findButton.gameObject.SetActive(false);
        }

        if (returnButton != null)
        {
            returnButton.onClick.RemoveAllListeners();
            returnButton.onClick.AddListener(OnReturnButtonClicked);
            returnButton.gameObject.SetActive(false);
        }

        if (navigationButton != null)
        {
            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(ShowSearchMenu);
            navigationButton.gameObject.SetActive(true);
        }

        if (closeSearchMenuButton != null)
        {
            closeSearchMenuButton.onClick.RemoveAllListeners();
            closeSearchMenuButton.onClick.AddListener(HideSearchMenu);
        }

        if (categoryDropdown != null)
        {
            categoryDropdown.ClearOptions();
            List<string> options = new List<string>(Enum.GetNames(typeof(BrandCategory)));
            categoryDropdown.AddOptions(options);
            categoryDropdown.onValueChanged.AddListener(OnCategoryChanged);
            categoryDropdown.value = 0;
            currentSelectedCategory = BrandCategory.Все;
        }

        InitializeButtonPool();
        UpdateBrandList("");
        if (searchMenuPanel != null) searchMenuPanel.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(false);

        if (beaconManager != null)
            beaconManager.HideBeacon();

        UpdateNavigationButtonVisibility();
    }

    private void InitializeButtonPool()
    {
        for (int i = contentContainer.childCount - 1; i >= 0; i--)
        {
            Transform child = contentContainer.GetChild(i);
            if (child != null && child.gameObject != brandButtonPrefab.gameObject)
                Destroy(child.gameObject);
        }

        activeButtons.Clear();
        pooledButtons.Clear();

        int poolSize = Mathf.Max(brands.Count + 5, 10);
        for (int i = 0; i < poolSize; i++)
        {
            Button newButton = Instantiate(brandButtonPrefab, contentContainer);
            newButton.gameObject.SetActive(false);
            pooledButtons.Add(newButton);
        }
    }

    private Button GetPooledButton()
    {
        foreach (Button button in pooledButtons)
        {
            if (button != null && !button.gameObject.activeInHierarchy)
                return button;
        }
        Button newButton = Instantiate(brandButtonPrefab, contentContainer);
        newButton.gameObject.SetActive(false);
        pooledButtons.Add(newButton);
        return newButton;
    }

    private void ReturnAllButtonsToPool()
    {
        foreach (Button button in activeButtons)
            if (button != null)
                button.gameObject.SetActive(false);
        activeButtons.Clear();
    }

    private void UpdateBrandList(string searchQuery)
    {
        ReturnAllButtonsToPool();

        string cleanQuery = searchQuery.Trim().ToLower();
        List<BrandData> filteredBrands = new List<BrandData>();

        foreach (BrandData brand in brands)
        {
            bool matchesCategory = currentSelectedCategory == BrandCategory.Все || brand.category == currentSelectedCategory;
            bool matchesSearch = string.IsNullOrEmpty(cleanQuery) || (brand.brandName != null && brand.brandName.ToLower().Contains(cleanQuery));
            if (matchesCategory && matchesSearch)
                filteredBrands.Add(brand);
        }

        List<BrandData> sortedBrands = SortBrandsByRelevance(filteredBrands, cleanQuery);

        foreach (BrandData brand in sortedBrands)
        {
            Button button = GetPooledButton();
            if (button != null)
            {
                SetupButton(button, brand);
                button.gameObject.SetActive(true);
                activeButtons.Add(button);
            }
        }

        UpdateContentSize(sortedBrands.Count);
    }

    private List<BrandData> SortBrandsByRelevance(List<BrandData> brands, string query)
    {
        if (string.IsNullOrEmpty(query))
            return brands;

        List<BrandData> sortedList = new List<BrandData>(brands);
        sortedList.Sort((a, b) =>
        {
            int indexA = a.brandName.ToLower().IndexOf(query);
            int indexB = b.brandName.ToLower().IndexOf(query);

            if (indexA != -1 && indexB != -1)
                return indexA.CompareTo(indexB);
            else if (indexA != -1)
                return -1;
            else if (indexB != -1)
                return 1;

            return a.brandName.Length.CompareTo(b.brandName.Length);
        });

        return sortedList;
    }

    private void SetupButton(Button button, BrandData brand)
    {
        if (button == null) return;

        TMP_Text tmpText = button.GetComponentInChildren<TMP_Text>(true);
        if (tmpText != null)
            tmpText.text = brand.brandName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => ShowBrandInfo(brand));
    }

    private void UpdateContentSize(int itemCount)
    {
        if (contentContainer == null) return;

        float totalHeight = itemCount * buttonHeight;
        VerticalLayoutGroup layout = contentContainer.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            totalHeight += layout.padding.top + layout.padding.bottom;
            totalHeight += Mathf.Max(0, (itemCount - 1) * layout.spacing);
        }
        contentContainer.sizeDelta = new Vector2(contentContainer.sizeDelta.x, totalHeight);
    }

    private void OnSearchValueChanged(string searchQuery)
    {
        UpdateBrandList(searchInputField.text);
    }

    private void OnCategoryChanged(int index)
    {
        if (Enum.IsDefined(typeof(BrandCategory), index))
        {
            currentSelectedCategory = (BrandCategory)index;
            UpdateBrandList(searchInputField.text);
        }
    }

    private void ShowBrandInfo(BrandData brand)
    {
        if (searchMenuPanel != null)
            searchMenuPanel.SetActive(false);

        if (infoBrandName != null) infoBrandName.text = brand.brandName;
        if (infoDescription != null) infoDescription.text = brand.description;
        if (infoLocation != null) infoLocation.text = brand.location;
        if (infoAdditionalLocationInfo != null) infoAdditionalLocationInfo.text = brand.additionalLocationInfo;
        if (infoLogo != null && brand.logo != null) infoLogo.sprite = brand.logo;

        if (websiteButton != null)
        {
            bool hasWebsite = !string.IsNullOrEmpty(brand.websiteUrl);
            websiteButton.gameObject.SetActive(hasWebsite);
            _currentWebsiteUrl = brand.websiteUrl;
        }

        _currentBrandLocation = brand.brandLocation;
        _currentBrandData = brand;

        if (findButton != null)
            findButton.gameObject.SetActive(_currentBrandLocation != null);

        if (infoPanel != null) infoPanel.SetActive(true);

        if (returnButton != null)
            returnButton.gameObject.SetActive(false);

        UpdateNavigationButtonVisibility();
    }

    private void OnFindButtonClicked()
    {
        if (_currentBrandLocation == null)
        {
            Debug.LogWarning("Brand location is not set!");
            return;
        }

        if (searchMenuPanel != null)
            searchMenuPanel.SetActive(false);
        if (infoPanel != null)
            infoPanel.SetActive(false);
        if (findButton != null)
            findButton.gameObject.SetActive(false);
        if (navigationButton != null)
            navigationButton.gameObject.SetActive(false);
        if (closeSearchMenuButton != null)
            closeSearchMenuButton.gameObject.SetActive(false);

        if (returnButton != null)
            returnButton.gameObject.SetActive(true);

        // Используем SetTargetOverride для смены фокуса камеры с сохранением управления
        if (SpatialBridge.cameraService != null)
        {
            SpatialBridge.cameraService.SetTargetOverride(_currentBrandLocation, SpatialCameraMode.Actor);
        }

        if (beaconManager != null && _currentBrandData != null)
        {
            beaconManager.ShowBeacon(_currentBrandLocation.position, _currentBrandData.brandName);
        }

        UpdateNavigationButtonVisibility();
    }

    private void OnReturnButtonClicked()
    {
        if (SpatialBridge.cameraService != null)
        {
            SpatialBridge.cameraService.SetTargetOverride(null, SpatialCameraMode.Actor);
        }

        if (infoPanel != null)
            infoPanel.SetActive(true);
        if (findButton != null)
            findButton.gameObject.SetActive(_currentBrandLocation != null);
        if (closeSearchMenuButton != null)
            closeSearchMenuButton.gameObject.SetActive(true);

        if (returnButton != null)
            returnButton.gameObject.SetActive(false);

        if (beaconManager != null)
            beaconManager.HideBeacon();

        UpdateNavigationButtonVisibility();
    }

    public void OpenWebsite()
    {
        if (string.IsNullOrEmpty(_currentWebsiteUrl))
        {
            Debug.LogWarning("No website URL specified!");
            return;
        }
        if (SpatialBridge.spaceService != null)
            SpatialBridge.spaceService.OpenURL(_currentWebsiteUrl);
    }

    public void ShowSearchMenu()
    {
        if (searchMenuPanel != null)
            searchMenuPanel.SetActive(true);

        if (infoPanel != null)
            infoPanel.SetActive(false);

        if (findButton != null)
            findButton.gameObject.SetActive(false);

        _currentWebsiteUrl = null;
        _currentBrandLocation = null;

        if (beaconManager != null)
            beaconManager.HideBeacon();

        if (returnButton != null)
            returnButton.gameObject.SetActive(false);

        UpdateNavigationButtonVisibility();
    }

    public void HideSearchMenu()
    {
        if (searchMenuPanel != null)
            searchMenuPanel.SetActive(false);

        UpdateNavigationButtonVisibility();
    }

    public void HideBrandInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        if (findButton != null)
            findButton.gameObject.SetActive(false);

        _currentWebsiteUrl = null;
        _currentBrandLocation = null;
        _currentBrandData = null;

        if (searchMenuPanel != null)
            searchMenuPanel.SetActive(true);

        if (beaconManager != null)
            beaconManager.HideBeacon();

        if (returnButton != null)
            returnButton.gameObject.SetActive(false);

        if (SpatialBridge.cameraService != null)
            SpatialBridge.cameraService.SetTargetOverride(null, SpatialCameraMode.Actor);

        UpdateNavigationButtonVisibility();
    }

    private void UpdateNavigationButtonVisibility()
    {
        bool isSearchMenuActive = searchMenuPanel != null && searchMenuPanel.activeSelf;
        bool isInfoPanelActive = infoPanel != null && infoPanel.activeSelf;

        if (navigationButton != null)
            navigationButton.gameObject.SetActive(!isSearchMenuActive && !isInfoPanelActive);
    }
}

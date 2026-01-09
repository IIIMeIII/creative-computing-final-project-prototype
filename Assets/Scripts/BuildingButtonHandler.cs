using UnityEngine;
using UnityEngine.UI;

public class BuildingButtonHandler : MonoBehaviour
{
    [SerializeField] BuildingObjectBase item;
    Button button;

    BuildingCreator buildingCreator;
    private void Awake()
    {
        // initialise button variable
        button = GetComponent<Button>();
        // call ButtonPressed function when a button has been clicked
        button.onClick.AddListener(ButtonPressed);
        // initialise instance of BuildingCreator
        buildingCreator = BuildingCreator.GetInstance();
    }

    private void ButtonPressed()
    {
        Debug.Log("Button clicked:" +  item.name);
        // pass selected object to BuildingCreator class
        buildingCreator.ObjectSelected(item);
    }
}
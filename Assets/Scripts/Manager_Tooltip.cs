using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class Manager_Tooltip : MonoBehaviour
{
    public static Manager_Tooltip Instance;

    [SerializeField] private CharacterInformationPanel characterInformationPanel = default;

    private void Awake()
    {
        Instance = this;
    }

    public Coroutine Initialize()
    {
        return StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        Debug.Log("Initiative Loaded");

        yield return null;
    }

    public void SetToolTip(Tile tile)
    {
        if (tile == null)
        {
            return;
        }

        Character_World character = tile.World_Entity as Character_World;

        if (character == null)
        {
            return;
        }

        characterInformationPanel.SetupCharacterDynamic(character);
    }

    public void ClearTooltip()
    {
        characterInformationPanel.RestorePanelToDefault();
    }
}

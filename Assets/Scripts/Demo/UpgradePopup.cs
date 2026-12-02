using TMPro;
using UnityEngine.UI;

/// <summary> 데모 : Resources/Prefab/UI/PopupUI/UpgradePopup.prefab (클래스 이름 = 프리팹 이름) </summary>
public class UpgradePopup : BasePopup
{
    private enum Buttons
    {
        BuyBtn,
        CloseBtn,
    }

    private enum Texts
    {
        TitleText,
        PriceText,
    }

    private UpgradeData _data;

    protected override void OnAwake()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TMP_Text>(typeof(Texts));
    }

    protected override void OnStart()
    {
        Get<Button>(Buttons.BuyBtn).onClick.AddListener(OnClickBuy);
        Get<Button>(Buttons.CloseBtn).onClick.AddListener(OnClickClose);
    }

    protected override void OnUpdate()
    {
    }

    public override void OnInputKey()
    {
        if (Managers.Input.KeyDown_Esc)
        {
            Close();
        }
    }

    protected override void DestroyOverride()
    {
        Get<Button>(Buttons.BuyBtn)?.onClick.RemoveAllListeners();
        Get<Button>(Buttons.CloseBtn)?.onClick.RemoveAllListeners();
    }

    /// <summary> 테이블에서 한 줄을 꺼내 화면에 표시한다. </summary>
    public void SetUpgrade(int id)
    {
        _data = Managers.Table.Upgrade.Map[id];

        Get<TMP_Text>(Texts.TitleText).text = _data.Name;
        Get<TMP_Text>(Texts.PriceText).text = $"{_data.Price}G";
    }

    private void OnClickBuy()
    {
        if (Managers.Data.TrySpendGold(_data.Price))
        {
            Managers.Sound.PlaySfx(SoundKey.Name.SfxType.ChimePopup);
            Managers.UI.OpenToastMessage($"{_data.Name} 구매");
            Close();
            return;
        }

        Managers.Sound.PlaySfx(SoundKey.Name.SfxType.ChimeCancel);
        Managers.UI.OpenToastMessage("골드가 부족합니다");
    }

    private void OnClickClose()
    {
        Close();
    }
}

using TMPro;
using UnityEngine.UI;

/// <summary> 데모 : 두 번째 씬 HUD. 골드는 씬이 바뀌어도 DataManager에 남아 있다 </summary>
public class SecondHUD : BaseHUD
{
    private enum Buttons
    {
        BackBtn,
    }

    private enum Texts
    {
        GoldText,
    }

    protected override void OnAwake()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TMP_Text>(typeof(Texts));
    }

    protected override void OnStart()
    {
        Get<Button>(Buttons.BackBtn).onClick.AddListener(OnClickBack);
        Get<TMP_Text>(Texts.GoldText).text = $"두 번째 씬\n골드 {Managers.Data.GetCurrentGold()} (그대로 남아 있음)";
    }

    protected override void OnUpdate()
    {
    }

    private void OnClickBack()
    {
        Managers.Scene.LoadSceneWithLoading(SceneType.DemoScene);
    }
}

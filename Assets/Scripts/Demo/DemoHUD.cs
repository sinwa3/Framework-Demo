using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 데모 : 버튼 하나에 프레임워크 기능 하나씩 </summary>
public class DemoHUD : BaseHUD
{
    // enum 이름 = 자식 오브젝트 이름. 인스펙터 연결 없음
    private enum Buttons
    {
        PopupBtn,
        ToastBtn,
        TableBtn,
        CoinBtn,
        GoldBtn,
        SceneBtn,
    }

    private enum Texts
    {
        GoldText,
        InfoText,
    }

    private const string CoinPath = ResourceKey.Path.Misc + "Coin";

    protected override void OnAwake()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TMP_Text>(typeof(Texts));
    }

    protected override void OnStart()
    {
        Get<Button>(Buttons.PopupBtn).onClick.AddListener(OnClickPopup);
        Get<Button>(Buttons.ToastBtn).onClick.AddListener(OnClickToast);
        Get<Button>(Buttons.TableBtn).onClick.AddListener(OnClickTable);
        Get<Button>(Buttons.CoinBtn).onClick.AddListener(OnClickCoin);
        Get<Button>(Buttons.GoldBtn).onClick.AddListener(OnClickGold);
        Get<Button>(Buttons.SceneBtn).onClick.AddListener(OnClickScene);

        // 골드 숫자는 DataManager 이벤트만 듣는다
        Managers.Data.OnGoldChanged += RefreshGold;
        RefreshGold();
    }

    protected override void OnUpdate()
    {
    }

    private void OnDestroy()
    {
        if (Managers.Data != null)
        {
            Managers.Data.OnGoldChanged -= RefreshGold;
        }
    }

    private void OnClickPopup()
    {
        Managers.UI.OpenPopup<UpgradePopup>().SetUpgrade(1);
    }

    private void OnClickToast()
    {
        Managers.UI.OpenToastMessage("토스트는 한 줄로 띄웁니다");
    }

    private void OnClickTable()
    {
        StringBuilder builder = new StringBuilder("UpgradeTable.csv\n");

        foreach (UpgradeData data in Managers.Table.Upgrade.Map.Values)
        {
            builder.AppendLine($"{data.ID}  {data.Name}  {data.Price}G");
        }

        Get<TMP_Text>(Texts.InfoText).text = builder.ToString();
    }

    private void OnClickCoin()
    {
        PoolObj coin = Managers.Pool.Get(CoinPath);
        coin.transform.position = new Vector3(Random.Range(0f, 6f), Random.Range(-4f, 4f), 0f);
        coin.GetComponent<LifetimePoolObj>().SetLifetime(1.5f);

        Get<TMP_Text>(Texts.InfoText).text = "코인을 풀에서 꺼냄\n1.5초 뒤 스스로 반납\nHierarchy의 Pools 아래를 보세요";
    }

    private void OnClickGold()
    {
        Managers.Data.AddGold(100);
        Managers.Sound.PlaySfx(SoundKey.Name.SfxType.ChimeConfirm);
    }

    private void OnClickScene()
    {
        Managers.Scene.LoadSceneWithLoading(SceneType.SecondScene);
    }

    private void RefreshGold()
    {
        Get<TMP_Text>(Texts.GoldText).text = $"골드 {Managers.Data.GetCurrentGold()}";
    }
}

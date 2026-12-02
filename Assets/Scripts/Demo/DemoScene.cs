using Cysharp.Threading.Tasks;

/// <summary> 데모 : 클래스 이름 = SceneType 이름 = 씬 파일 이름 </summary>
public class DemoScene : BaseScene
{
    private static bool _isDataLoaded;

    protected override void OnAwake()
    {
        // 원래는 타이틀에서 로딩 씬을 거칠 때 LoadingScene이 읽는다
        if (!_isDataLoaded)
        {
            Managers.Data.LoadData();
            _isDataLoaded = true;
        }
    }

    protected override void OnStart()
    {
        // 로딩 씬을 안 거치고 바로 Play하면 테이블이 비어 있어서 여기서 읽는다
        if (!Managers.Table.IsLoaded)
        {
            Managers.Table.LoadAsync().Forget();
        }
    }

    protected override void OnUpdate()
    {
    }
}

/// <summary>로딩 캔버스를 씬 이동 후에도 유지하기 위한 컴포넌트.</summary>
public class LoadingCanvasManager : Singleton<LoadingCanvasManager>
{
    protected override bool Persistent => true;
}

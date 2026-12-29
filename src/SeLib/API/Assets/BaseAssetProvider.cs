namespace SeLib.API.Assets;

public abstract class BaseAssetProvider<T> where T : BaseAssetProvider<T>
{
    public static T Instance { get; private set; }

    protected BaseAssetProvider() => Instance = this as T;
}

public abstract class BaseAssetProvider
{
    private protected BaseAssetProvider()
    {
    }
}
namespace foras_core_infrastructure.Interfaces;

public interface ICloudHelper
{
    public Uri GetStorageServiceUri();
    string GetAccountName();
    string GetAccountKey();
    string GetAccountAccessKey();
}
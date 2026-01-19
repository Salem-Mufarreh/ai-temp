using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;

namespace foras_core_infrastructure;

public class CloudHelper(IConfiguration configuration): ICloudHelper
{
    public Uri GetStorageServiceUri()
    {
        var accountName = GetAccountName();
        return new Uri($"https://{accountName}.fra1.digitaloceanspaces.com");
    }

    public string GetAccountName()
    {
        return configuration[SettingsConstants.AzureStorageAccount] ?? "";
    }
    
    public string GetAccountAccessKey()
    {
        return configuration[SettingsConstants.AzureStorageAccessKey] ?? "";
    }

    public string GetAccountKey()
    {
        return configuration[SettingsConstants.AzureStorageKey] ?? "";
    }
}
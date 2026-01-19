using DotNetEnv;

namespace foras_core_worker;

public class EnvironmentHelper
{
    public static void LoadEnvironmentVariables(string envFileLocation)
    {
        try
        {
            Env.Load(envFileLocation);
        }
        catch (FileNotFoundException)
        {
            throw new FileNotFoundException($"The .env file was not found at the location: {envFileLocation}");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load the .env file at {envFileLocation}", ex);
        }
    }
}
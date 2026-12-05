using System.Security.Cryptography;

public class Program {
    public static async Task Main(string[] args)
    {
        SettingsService settingsService = new SettingsService();

        Settings settings = await settingsService.GetAsync();

        settings.ResolutionAllowed.Value = Maybe<bool>.Some(false);

        settings = await settingsService.GetAsync();

        Settings newSettings = new Settings();
        newSettings.ResolutionAllowed.Value = Maybe<bool>.Some(false);
        newSettings.ResolutionMaxRequests.Value = Maybe<int>.Some(101);
        await settingsService.SetAsync(newSettings);



        return;
    }
}
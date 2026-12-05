public class SettingsService
{
    private Settings? _settings;

    public async Task<Settings> GetAsync(bool force_update = false)
    {
        if(_settings == null || force_update)
        {

            Settings settings = new Settings();

            // Получаем названия настроек в БД
            List<string> keys = new List<string>();
            foreach(ISetting setting in settings.GetAllFields())
            {
                keys.Add(setting.GetKey());
            }

            // Получаем данные из БД
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            keyValuePairs["RA"] = "true";
            keyValuePairs["RMR"] = "151";
            keyValuePairs["VA"] = "false";
            await Task.Delay(1000);

            // Сохраняем настройки локально
            foreach(ISetting setting in settings.GetAllFields())
            {
                if(keyValuePairs.TryGetValue(setting.GetKey(), out string? value))
                {
                    setting.SetValue(value);
                }
            }

            _settings = settings;
        }

        return _settings.Clone();
    }

    public async Task SetAsync(Settings settings)
    {
        Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
        foreach(ISetting setting in settings.GetAllFields())
        {
            string? strValue = setting.GetValueStr();
            if(strValue != null)
                keyValuePairs[setting.GetKey()] = strValue;
        }


        // Устанавливаем значения в БД
        // ...

        await GetAsync(force_update: true);
    }
}
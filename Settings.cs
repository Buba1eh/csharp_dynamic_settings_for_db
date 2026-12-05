using System.Reflection;

public class Settings
{
    public Setting<bool> ResolutionAllowed = new Setting<bool>("RA", "Разрешена ли отправка уведомлений по резолюциям");
    public Setting<int> ResolutionMaxRequests = new Setting<int>("RMR", "Максимальное количество запросов по резолюциям");
    public Setting<string> VisaAllowed = new Setting<string>("VA", "Разрешена ли отправка уведомлений по визам");



    public IEnumerable<ISetting> GetAllFields()
    {
        List<ISetting> settings = new List<ISetting>();
        foreach(FieldInfo field in this.GetType().GetFields())
        {
            settings.Add((ISetting)field.GetValue(this)!);
        }

        return settings;
    }
    public Settings Clone()
    {
        Settings clone = new Settings();

        Dictionary<string, ISetting> keySettingsPairs = new Dictionary<string, ISetting>();
        foreach(FieldInfo field in this.GetType().GetFields())
        {
            ISetting setting = (ISetting)field.GetValue(this)!;
            keySettingsPairs[setting.GetKey()] = setting;
        }

        foreach(FieldInfo field in clone.GetType().GetFields())
        {
            ISetting setting = (ISetting)field.GetValue(clone)!;
            if(keySettingsPairs.TryGetValue(setting.GetKey(), out ISetting? value))
            {
                field.SetValue(clone, value.Clone());
            }
        }

        return clone;
    }

}

public interface ISetting
{
    string GetKey();
    void SetValue(string valueStr);
    string? GetValueStr();
    ISetting Clone();
}

public class Setting<T> : ISetting
{
    public string Key { get; init; }
    public string Description { get; init; }
    public Type Type { get; init; }
    public Maybe<T> Value { get; set; } = Maybe<T>.None;


    public Setting(string key, string description)
    {
        Key = key;
        Description = description;
        Type = typeof(T);
    }

    public Setting(Setting<T> setting)
    {
        Key = setting.Key;
        Description = setting.Description;
        Type = setting.Type;
        //Value = setting.Value != Maybe<T>.None ? Maybe<T>.Some(setting.Value.GetOrDefault(default!)) : Maybe<T>.None;
        Value = setting.Value;
    }

    public string GetKey()
    {
        return Key;
    }
    public void SetValue(string valueStr)
    {
        T value = (T)Convert.ChangeType(valueStr, Type);
        Value = Maybe<T>.Some(value);
    }
    public string? GetValueStr()
    {
        if(Value == Maybe<T>.None)
            return null;
        return Value.GetOrDefault(default!)!.ToString();
    }

    public ISetting Clone()
    {
        return new Setting<T>(this);
    }
}
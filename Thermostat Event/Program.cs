public class Temperature : EventArgs
{

    public int NewTemp { get; }
    public int OldTemp { get; }
    public int Diff { get; }
    public Temperature(int NewTemp, int OldTemp)
    {

        this.NewTemp = NewTemp;
        this.OldTemp = OldTemp;
        this.Diff = Math.Abs(NewTemp - OldTemp);
    }

}
public class Thermostat
{

    public int OldTemp;
    public int CurrentTemp;

    public event EventHandler<Temperature> TemperatureChangedEvent;
    public void SetTemperature(int NewTemp)
    {

        if (NewTemp != CurrentTemp)
        {
            OldTemp = CurrentTemp;
            CurrentTemp = NewTemp;
            OnRaiseEvent(OldTemp, CurrentTemp);
        }
    }
    private void OnRaiseEvent(int OldTemp, int CurrentTemp) => OnRaiseEvent(new Temperature(CurrentTemp, OldTemp));
    protected virtual void OnRaiseEvent(Temperature temperature) => TemperatureChangedEvent?.Invoke(this, temperature);

}
public class DisplayOnScreen
{
    public void Subscribe(Thermostat thermostat) => thermostat.TemperatureChangedEvent += Show;
    public void Show(object o, Temperature temperature)
    {

        Console.WriteLine($"\n\nTemperature changed:");
        Console.WriteLine($"Temperature changed from {temperature.OldTemp}");
        Console.WriteLine($"Temperature changed to {temperature.NewTemp}");
        Console.WriteLine($"Temperature differance to {temperature.Diff}");
    }
}
public class WriteOnFile
{
    public void Subscribe(Thermostat thermostat) => thermostat.TemperatureChangedEvent += Write;
    public void Write(object o, Temperature temperature)
    {

        string filePath = "temperature_log.txt";

        string logContent = $"\n\nTemperature changed:\n" +
                            $"Temperature changed from {temperature.OldTemp}\n" +
                            $"Temperature changed to {temperature.NewTemp}\n" +
                            $"Temperature difference to {temperature.Diff}";

        File.AppendAllText(filePath, logContent);

        Console.WriteLine("Added to file successfully");
    }

}

public class Program
{
    static void Main(string[] args)
    {

        Thermostat thermostat1 = new Thermostat();
        DisplayOnScreen display = new DisplayOnScreen();
        WriteOnFile write = new WriteOnFile();

        display.Subscribe(thermostat1);
        write.Subscribe(thermostat1);

        thermostat1.SetTemperature(10);
        thermostat1.SetTemperature(10);
        thermostat1.SetTemperature(20);
        thermostat1.SetTemperature(30);
        thermostat1.SetTemperature(10);
        thermostat1.SetTemperature(10);
        thermostat1.SetTemperature(10);
    }
}

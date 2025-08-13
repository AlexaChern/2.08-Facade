using System;

class GPU
{
    public void Launch() => Console.WriteLine("Видеокарта: запуск.");
    public void CheckConnection() => Console.WriteLine("Видеокарта: проверка связи с монитором.");
    public void DisplayCPUData() => Console.WriteLine("Видеокарта: вывод данных об оперативной памяти.");
    public void DisplayDiskDriveData() => Console.WriteLine("Видеокарта: вывод информации об устройстве чтения дисков.");
    public void DisplayWinchesterData() => Console.WriteLine("Видеокарта: вывод данных о винчестере.");
    public void SayGoodbye()
    {
        Console.WriteLine("Видео карта: вывести на монитор данные прощальное сообщение.");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Завершение работы...");
        Console.ResetColor();
    }
}

class CPU
{
    public void LaunchDevices() => Console.WriteLine("Оперативная память: запуск устройств.");
    public void AnalizeMemory() => Console.WriteLine("Оперативная память: анализ памяти.");
    public void ClearMemory() => Console.WriteLine("Оперативная память: очистка памяти.");
}

class Winchester
{
    public void Launch() => Console.WriteLine("Винчестер: запуск.");
    public void CheckDownloadSector() => Console.WriteLine("Винчестер: проверка загрузочного сектора.");
    public void StopDevice() => Console.WriteLine("Винчестер: остановка устройства.");
}

class OpticalDiskDrive
{
    public void Launch() => Console.WriteLine("Устройство чтения оптических дисков: запуск.");
    public void CheckDiskPresence() => Console.WriteLine("Устройство чтения оптических дисков: проверка наличия диска.");
    public void ResetPosition() => Console.WriteLine("Устройство чтения дисков: вернуть в исходную позицию.");
}

class PowerSupplyUnit
{
    public void GetPowerInGeneral() => Console.WriteLine("Блок питания: подать питание.");
    public void GetPowerToGPU() => Console.WriteLine("Блок питания: подать питание на видеокарту.");
    public void GetPowerToCPU() => Console.WriteLine("Блок питания: подать питание на оперативную память.");
    public void GetPowerToDiskDrive() => Console.WriteLine("Блок питания: подать питание на устройство чтения дисков.");
    public void GetPowerToWinchester() => Console.WriteLine("Блок питания: подать питание на винчестер.");
    public void StopPowerToDevices()
    {
        Console.WriteLine("Блок питания: прекратить питание видео карты.");
        Console.WriteLine("Блок питания: прекратить питание оперативной памяти.");
        Console.WriteLine("Блок питания: прекратить питание устройства чтения дисков.");
        Console.WriteLine("Блок питания: прекратить питание винчестера.");
    }
    public void TurnOff() => Console.WriteLine("Блок питания: выключение.");
}

class Sensors
{
    public void CheckVoltage() => Console.WriteLine("Датчики: проверить напряжение.");
    public void CheckPowerSupplyTemperature() => Console.WriteLine("Датчики: проверить температуру в блоке питания.");
    public void CheckGPUTemperature() => Console.WriteLine("Датчики: проверить температуру в видеокарте.");
    public void CheckCPUTemperature() => Console.WriteLine("Датчики: проверить температуру в оперативной памяти.");
    public void CheckAllDevicesTemperature() => Console.WriteLine("Датчики: проверить температуру всех систем.");
}


class LaptopFacade
{
    private GPU gpu;
    private CPU cpu;
    private Winchester winchester;
    private OpticalDiskDrive diskDrive;
    private PowerSupplyUnit powerSupplyUnit;
    private Sensors sensors;

    public LaptopFacade(GPU gpu, CPU cpu, Winchester winchester, OpticalDiskDrive diskDrive, PowerSupplyUnit powerSupplyUnit, Sensors sensors)
    {
        this.gpu = gpu;
        this.cpu = cpu;
        this.winchester = winchester;
        this.diskDrive = diskDrive;
        this.powerSupplyUnit = powerSupplyUnit;
        this.sensors = sensors;
    }

    public void BeginWork()
    {
        powerSupplyUnit.GetPowerInGeneral();
        sensors.CheckVoltage();
        sensors.CheckPowerSupplyTemperature();
        sensors.CheckGPUTemperature();
        powerSupplyUnit.GetPowerToGPU();

        gpu.Launch();
        gpu.CheckConnection();
        sensors.CheckCPUTemperature();
        powerSupplyUnit.GetPowerToCPU();
        cpu.LaunchDevices();

        cpu.AnalizeMemory();
        gpu.DisplayCPUData();
        powerSupplyUnit.GetPowerToDiskDrive();
        diskDrive.Launch();
        diskDrive.CheckDiskPresence();

        gpu.DisplayDiskDriveData();
        powerSupplyUnit.GetPowerToWinchester();
        winchester.Launch();
        winchester.CheckDownloadSector();
        gpu.DisplayWinchesterData();

        sensors.CheckAllDevicesTemperature();
    }

    public void FinishWork()
    {
        winchester.StopDevice();
        cpu.ClearMemory();
        cpu.AnalizeMemory();
        gpu.SayGoodbye();
        diskDrive.ResetPosition();

        powerSupplyUnit.StopPowerToDevices();
        sensors.CheckVoltage();
        powerSupplyUnit.TurnOff();
    }
}

class Program
{
    static void Main(string[] args)
    {
        GPU gpu = new GPU();
        CPU cpu = new CPU();
        Winchester winchester = new Winchester();
        OpticalDiskDrive diskDrive = new OpticalDiskDrive();
        PowerSupplyUnit powerSupplyUnit = new PowerSupplyUnit();
        Sensors sensors = new Sensors();

        LaptopFacade laptop = new LaptopFacade(gpu, cpu, winchester, diskDrive, powerSupplyUnit, sensors);
        laptop.BeginWork();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n\nSome office work...\n\n");
        Console.ResetColor();
        laptop.FinishWork();
    }
}
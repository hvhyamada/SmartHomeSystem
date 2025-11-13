using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    public interface IEnergyConsumer
    {
        string DeviceName {  get; } // назва пристрою
        int PowerConsumption { get; }
        double GetEnergyUsage(int hours);
    }
}

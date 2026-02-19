using GalaxyGadgetStore.Interfaces;

namespace GalaxyGadgetStore.Products.Samsung
{
    public class SamsungSmartWatch : IGadget
    {
        public string GetDetails()
        {
            return "Samsung SmartWatch: Galaxy Watch 5, Heart Rate Sensor, LTE";
        }
    }
}
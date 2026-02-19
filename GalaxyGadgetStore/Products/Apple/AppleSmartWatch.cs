using GalaxyGadgetStore.Interfaces;

namespace GalaxyGadgetStore.Products.Apple
{
    public class AppleSmartWatch : IGadget
    {
        public string GetDetails()
        {
            return "Apple SmartWatch: Apple Watch Series 9, Blood Oxygen Sensor";
        }
    }
}
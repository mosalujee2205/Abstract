using GalaxyGadgetStore.Interfaces;

namespace GalaxyGadgetStore.Products.Samsung
{
    public class SamsungVRHeadset : IGadget
    {
        public string GetDetails()
        {
            return "Samsung VR Headset: Gear VR, Compatible with Galaxy Phones";
        }
    }
}
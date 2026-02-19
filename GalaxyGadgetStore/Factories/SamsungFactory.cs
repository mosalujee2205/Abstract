using GalaxyGadgetStore.Interfaces;
using GalaxyGadgetStore.Products.Samsung;

namespace GalaxyGadgetStore.Factories
{
    public class SamsungFactory : IGadgetFactory
    {
        public IGadget CreateSmartWatch()
        {
            return new SamsungSmartWatch();
        }

        public IGadget CreateVRHeadset()
        {
            return new SamsungVRHeadset();
        }

        public IGadget CreateWirelessEarbuds()
        {
            return new SamsungWirelessEarbuds();
        }
    }
}
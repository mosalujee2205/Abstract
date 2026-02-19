using GalaxyGadgetStore.Interfaces;
using GalaxyGadgetStore.Products.Apple;

namespace GalaxyGadgetStore.Factories
{
    public class AppleFactory : IGadgetFactory
    {
        public IGadget CreateSmartWatch()
        {
            return new AppleSmartWatch();
        }

        public IGadget CreateVRHeadset()
        {
            return new AppleVRHeadset();
        }

        public IGadget CreateWirelessEarbuds()
        {
            return new AppleWirelessEarbuds();
        }
    }
}
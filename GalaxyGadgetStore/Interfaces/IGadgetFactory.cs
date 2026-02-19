using GalaxyGadgetStore.Interfaces;

namespace GalaxyGadgetStore.Interfaces
{
    public interface IGadgetFactory
    {
        IGadget CreateSmartWatch();
        IGadget CreateVRHeadset();
        IGadget CreateWirelessEarbuds();
    }
}
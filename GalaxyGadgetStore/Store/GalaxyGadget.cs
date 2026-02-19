using GalaxyGadgetStore.Interfaces;
using System;

namespace GalaxyGadgetStore.Store
{
    public class GalaxyGadget
    {
        private readonly IGadgetFactory _factory;

        public GalaxyGadget(IGadgetFactory factory)
        {
            _factory = factory;
        }

        public void DisplayGadgets()
        {
            IGadget watch = _factory.CreateSmartWatch();
            IGadget vr = _factory.CreateVRHeadset();
            IGadget earbuds = _factory.CreateWirelessEarbuds();

            Console.WriteLine("\nAvailable Gadgets:");
            Console.WriteLine("-------------------");
            Console.WriteLine(watch.GetDetails());
            Console.WriteLine(vr.GetDetails());
            Console.WriteLine(earbuds.GetDetails());
        }
    }
}
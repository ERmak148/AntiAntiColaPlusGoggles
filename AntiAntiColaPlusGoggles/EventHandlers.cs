using System.Linq;
using CustomPlayerEffects;
using Exiled.Events.EventArgs.Player;

namespace AntiAntiColaPlusGogglesPlugin
{
    public class EventHandlers
    {
        public void RegisterEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem += OnUsedItem;
        }

        public void UnregisterEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem -= OnUsedItem;
        }


        private void OnUsedItem(UsedItemEventArgs ev)
        {
            if ((ev.Item.Type == ItemType.SCP1344 && ev.Player.GetEffectIntensity<AntiScp207>() > 0) || (ev.Item.Type == ItemType.AntiSCP207 && ev.Player.GetEffectIntensity<Scp1344>() > 0))
            {
                ev.Player.Explode();
            }
        }
    }
}
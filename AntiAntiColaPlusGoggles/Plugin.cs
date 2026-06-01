using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Interfaces;

namespace AntiAntiColaPlusGogglesPlugin
{
    public class AntiAntiColaPlusGogglesPlugin : Plugin<Config>
    {
        public static AntiAntiColaPlusGogglesPlugin Instance;

        public override PluginPriority Priority => PluginPriority.Medium;
        public override string Author { get; } = "ermak";

        private EventHandlers _handlers;

        public override void OnEnabled()
        {
            Instance = this;
            _handlers = new EventHandlers();
            _handlers.RegisterEvents();
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            _handlers.UnregisterEvents();
            _handlers = null;
            Instance = null;
            base.OnDisabled();
        }
    }

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
    }
}
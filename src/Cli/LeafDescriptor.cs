using TheKrystalShip.KGSM.ComponentConfig;

// What the Control Panel shows about the engine's settings, declared beside the host that publishes them.
// TheKrystalShip.KGSM.ComponentConfig reads the settings sections out of the core assembly and writes
// kgsm.leaf.json from them; the binary never reads any of this. The engine is no process and has no unit:
// a change to its settings applies the next time it runs and nothing restarts.

[assembly: Leaf(
    id: "engine",
    displayName: "Engine",
    unit: "",
    role: "The command-line engine that installs, configures and manages game server instances.",
    ApplyMode = "next-invocation")]

[assembly: ConfigSectionAssembly("TheKrystalShip.KGSM.Engine")]

// The engine's actions are the `kgsm` namespace, declared on the commands that perform them. The engine
// enforces none of them: whoever calls it checks the person on whose behalf it acts. A caller names an
// action by the constants the build writes into the contracts package.
[assembly: ExtraActionNamespace("kgsm")]

// Actions with no command of the engine behind them: the node's API performs them against what the
// engine leaves on disk, and the Control Panel edits the engine's settings file through the descriptor.
[assembly: Action("kgsm:server.files.read", "Read server files", DeclaredEffect.Read, DeclaredScope.Instance)]
[assembly: Action("kgsm:server.files.write", "Change server files", DeclaredEffect.Write, DeclaredScope.Instance)]
[assembly: Action("kgsm:engine.config.write", "Change the engine's settings", DeclaredEffect.Write, DeclaredScope.Node)]

// The assistant's gate and its review, checked by the assistant's MCP server and the harness that review
// conversations, never by the engine.
[assembly: Action("kgsm:assistant.use", "Use the KGSM assistant", DeclaredEffect.Execute, DeclaredScope.Cluster)]
[assembly: Action("kgsm:assistant.review", "Review everyone's KGSM assistant conversations", DeclaredEffect.Read, DeclaredScope.Cluster)]

[assembly: ConfigGroup("libraries", "Libraries", 1)]
[assembly: ConfigGroup("instances", "Instance defaults", 2)]
[assembly: ConfigGroup("backups", "Backups", 3)]
[assembly: ConfigGroup("journal", "Event journal", 4)]
[assembly: ConfigGroup("cgroup", "Cgroup layout", 5)]
[assembly: ConfigGroup("watchdog", "Watchdog", 6)]
[assembly: ConfigGroup("firewall", "Firewall", 7)]
[assembly: ConfigGroup("downloads", "Downloads", 8)]
[assembly: ConfigGroup("logging", "Logging", 9)]

// Lowest precedence first: the settings file beside the binary declares the whole surface.
[assembly: ConfigFloorSource("appsettings", "/opt/kgsm/kgsm.settings.json")]

[assembly: ConfigFrameworkNamespace("Logging__LogLevel__",
    "per-category filtering is open-ended: any category name is a valid key")]

[assembly: ConfigFrameworkField("logLevel", "Logging__LogLevel__Default", "Log level",
    Description = "Minimum severity the engine writes to its log file.",
    Group = "logging",
    Type = ConfigType.Enum,
    Values = ["Trace", "Debug", "Information", "Warning", "Error", "Critical"])]

[assembly: ConfigFrameworkField("logMaxSizeKb", "Logging__File__MaxSizeKb", "Log rotation size",
    Description = "Size at which the engine's log file is rotated.",
    Group = "logging",
    Type = ConfigType.Int,
    Min = 1,
    Unit = "KB",
    Default = "10240")]

[assembly: ConfigFrameworkField("logMaxFiles", "Logging__File__MaxFiles", "Rotated log files",
    Description = "How many rotated log files are kept beside the current one. Zero keeps none.",
    Group = "logging",
    Type = ConfigType.Int,
    Min = 0,
    Default = "5")]

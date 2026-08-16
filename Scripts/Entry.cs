using BaseLib.Config;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Typhon.Scripts.Configurations;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts;

[ModInitializer("Init")]
public class Entry
{
	private static Harmony? _harmony;

	public static void Init()
	{
		ModConfigRegistry.Register("Typhon", new TyphonModConfig());

		_harmony = new Harmony("sts2.fimmlps.typhon");
		//SINGLE
		HuntDescriptionPatch.ApplyPatch(_harmony);

		_harmony.PatchAll();
		ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
		Log.Debug("Typhon Mod initialized!");
	}
}

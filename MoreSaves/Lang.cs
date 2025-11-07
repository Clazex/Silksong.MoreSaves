using TeamCherry.Localization;

namespace MoreSaves;

internal static class Lang {
	private const string SHEET_NAME = $"Mods.{Plugin.Id}";

	internal static string CopyIdle => Language.Get(nameof(CopyIdle), SHEET_NAME);
	internal static string CopySelect => Language.Get(nameof(CopySelect), SHEET_NAME);
	internal static string SaveIndex(int index) =>
		string.Format(Language.Get(nameof(SaveIndex), SHEET_NAME), index);
	internal static string SaveIndexWithName(int index, string saveName) =>
		string.Format(Language.Get(nameof(SaveIndexWithName), SHEET_NAME), index, saveName);
	internal static string CopySelected(string saveName) =>
		string.Format(Language.Get(nameof(CopySelected), SHEET_NAME), saveName);
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;
using static CraftManager;

namespace YotanModCore.Items
{
	/// <summary>
	/// Holds craft station recipes
	/// </summary>
	[Experimental]
	public class CraftDB : ScriptableObject
	{
		public static CraftDB Instance { get; private set; }

		/// <summary>
		/// Official benches from the game
		/// - Key is either:
		///    - the bench item name (key -> index map on OG Code, InventoryManager::SubInventoryLoad)
		///    - "@npc:<Npc Constant>" for NPC crafts (key -> index map on OG Code, UIManager::NPCMenuOpen)
		///    - "@other:" for special cases (no fixed position)
		/// - Values are the indexes of StaticGroup > CraftManager from scene
		///
		/// This is used for:
		/// 1. Understanding if we our mod needs to handle its opening or the game does it
		/// 2. Linking mod-provided recipes to those crafting stations (via YotanModCore recipes)
		/// </summary>
		private static readonly Dictionary<string, int> DefaultBenches = new()
		{
			{ "@other:hand", 0 },
			{ "campfire_01", 1 },
			{ "bench_wood", 2 },
			{ "bench_iron", 3 },
			{ "furnace_01", 4 },
			{ "bench_meat", 5 },
			{ "bench_spider", 6 },
			{ "bench_mens", 7 },
			{ "bench_plant", 8 },
			{ "bench_wing", 9 },
			{ "bench_sand", 10 },
			{ "bench_pretty", 11 },
			{ "@npc:OldWomanNative", 12 },
			{ "@npc:OldManNative", 13 },
			{ "@npc:ElderSisterNative", 14 },
			{ "@npc:ElderBrotherNative", 15 },
			{ "@npc:Cassie2", 16 },
			{ "bench_xmas", 17 },
			{ "stonemill_01", 18 },
			{ "bench_cook_01", 19 },
			{ "bench_cook_02", 20 },
			{ "@npc:Mermaid", 21 },
			{ "bench_summer", 22 },
			{ "bench_halloween", 23 },
			{ "bench_hand", 24 },
			{ "bench_workshop", 25 },
			{ "bench_chaos", 26 },
			{ "@npc:Merry", 27 },
			{ "bench_surround", 28 },
			{ "bench_spring", 29 },
			{ "bench_drink", 30 },
		};

		/// <summary>
		/// Official benches that are known to YotanModCore but do NOT have their own
		/// entry in <see cref="CraftManager.craftData"/> (dupes or special-cased by the game).
		///
		/// They are still treated as default benches (game handles opening them), but are
		/// excluded from the craftData length validation since they have no backing craftData.
		/// </summary>
		private static readonly Dictionary<string, int> VirtualBenches = new()
		{
			{ "bench_cassie", 16 }, // "Cassies Workbench" -- uses same crafts as Cassie NPC
			{ "machine_cassie", 31 }, // Uses benches added to its inventory
			{ "bench_mermaid", 21 }, // Uses same crafts as Mermaid NPC -- v0.6.0.9
		};

		/// <summary>
		/// Maps Bench IDs to Craft IDs
		/// Note that some benches does not have a linked item id, and thus we use a special prefix:
		/// - <x> -- no prefix, bench item is <x>
		/// - @other:<x> -- no special asignment (E.g. hand)
		/// - @npc:<x> -- craft from npc <x>, where <x> is a constant from YotanModCore NpcID
		/// </summary>
		private Dictionary<string, int> BenchToCraftId = new(CraftDB.DefaultBenches);

		private readonly Dictionary<string, List<CraftInfo>> RecipesForBench = [];

		private CraftInfo BuildCraftInfo(CraftRecipe recipe)
		{
			var targetItem = Managers.mn.itemMN.FindItem(recipe.ItemKey);
			if (targetItem == null)
				throw new ConstraintException($"No item with code {recipe.ItemKey}");

			var gameObj = new GameObject($"CraftInfo_{recipe.BenchItemKey}_{recipe.ItemKey}");
			GameObject.DontDestroyOnLoad(gameObj);

			gameObj.AddComponent<CustomItemData>().ShallowCopy(targetItem);

			var craftInfo = gameObj.AddComponent<CraftInfo>();
			craftInfo.name = recipe.ItemKey;
			craftInfo.category = recipe.Category;

			craftInfo.required = new CraftInfo.Required[recipe.Materials.Count];
			for (int i = 0; i < recipe.Materials.Count; i++)
			{
				var material = Managers.mn.itemMN.FindItem(recipe.Materials[i].ItemCode);
				if (material == null)
					throw new ConstraintException($"No item with code {recipe.Materials[i].ItemCode}");

				craftInfo.required[i] = new CraftInfo.Required()
				{
					itemData = material,
					count = recipe.Materials[i].Count,
				};
			}

			return craftInfo;
		}

		public bool RegisterCraft(CraftRecipe recipe)
		{
			try
			{
				var recipeList = RecipesForBench.GetValueOrDefault(recipe.BenchItemKey, null);
				if (recipeList == null)
				{
					recipeList = [];
					RecipesForBench.Add(recipe.BenchItemKey, recipeList);
				}

				recipeList.Add(this.BuildCraftInfo(recipe));
				return true;
			}
			catch (Exception e)
			{
				PLogger.LogError($"Failed to register craft {recipe?.ItemKey ?? "NULL"} for bench {recipe.BenchItemKey ?? "NULL"}");
				PLogger.LogError(e);
				return false;
			}
		}

		public int GetCraftIdForBench(string benchItemKey)
		{
			var craftId = BenchToCraftId.GetValueOrDefault(benchItemKey, -1);
			if (craftId == -1)
			{
				PLogger.LogWarning($"Unknown bench item key: {benchItemKey}");
				return -1;
			}

			return craftId;
		}

		internal void SetDefaultBenches()
		{
			this.BenchToCraftId = new Dictionary<string, int>(DefaultBenches);
			foreach (var virtualBench in VirtualBenches)
				this.BenchToCraftId[virtualBench.Key] = virtualBench.Value;
		}

		public void LoadRecipes(CraftManager craftManager)
		{
			PLogger.LogDebug("Loading recipes");

			var initialCraftDataLen = craftManager.craftData.Length;
			var knownDefaultBenches = CraftDB.DefaultBenches.Count;
			if (initialCraftDataLen != knownDefaultBenches) {
				// Detects unmapped craftData in CraftDB.DefaultBenches -- see there how to update.
				PLogger.LogWarning($"The game is providing **{initialCraftDataLen}** crafting stations, while YotanModCore has mapped **{knownDefaultBenches}**.");
				PLogger.LogWarning("Some stations may not be available for modding until YotanModCore is updated!!");
			}

			// We need to load the default benches first whenever the manager is reloaded,
			// as we mutate that afterwards
			this.SetDefaultBenches();

			foreach (var benchKey in RecipesForBench.Keys)
			{
				var craftId = BenchToCraftId.GetValueOrDefault(benchKey, -1);
				var newRecipes = RecipesForBench.GetValueOrDefault(benchKey, null);

				// Already exists, append with new crafts
				if (craftId != -1)
				{
					var craftInfo = craftManager.craftData[craftId].craftInfo;
					var startIdx = craftInfo.Length;
					Array.Resize(ref craftInfo, craftInfo.Length + newRecipes.Count);
					craftManager.craftData[craftId].craftInfo = craftInfo;

					for (int i = 0; i < newRecipes.Count; i++)
						craftInfo[startIdx + i] = newRecipes[i];
				}
				else
				{
					craftId = craftManager.craftData.Length;

					var craftData = new CraftData()
					{
						craftName = benchKey,
						craftInfo = newRecipes.ToArray(),
					};

					craftManager.craftData = craftManager.craftData.Append(craftData).ToArray();

					BenchToCraftId.Add(benchKey, craftId);
				}
			}
		}

		internal static void Init()
		{
			Assert.IsNull(Instance, "CraftDB already exists!");

			CraftDB.Instance = ScriptableObject.CreateInstance<CraftDB>();
			PLogger.LogInfo("CraftDB Initialized");
		}

		public static bool IsDefaultBench(string benchKey)
		{
			return DefaultBenches.ContainsKey(benchKey) || VirtualBenches.ContainsKey(benchKey);
		}

		/// <summary>
		/// Opens a custom, mod-provided, craftig station linked to the given object.
		///
		/// The game originally has a switch/case linking each crafting station to a craft index,
		/// YotanModCore will look into uncovered cases and handle it here.
		///
		/// Official stations are already handled by the game and should not be touched here.
		/// </summary>
		/// <param name="station"></param>
		/// <param name="tmpData"></param>
		public static void OpenCustomCraftStationForObject(InventorySlot station, ItemData tmpData) {
			string benchKey = tmpData.name;
			if (benchKey == null)
				return;

			// Default benches were handled by SubInventoryLoad already
			if (CraftDB.IsDefaultBench(benchKey))
				return; // This should have been handled by the game

			// If CraftDB doesn't know about the bench, we are not able to open it, so better do nothing.
			// Unknown benches can happen in a few cases:
			// - Something went wrong during custom data load up
			// - A new craft station was added to the game in a recent update and YotanModCore did not update its DefaultBenches list yet
			//
			// In those cases, it is better to do nothing than to break the game.
			int craftIdx = CraftDB.Instance.GetCraftIdForBench(benchKey);
			if (craftIdx == -1)
				return;

			Managers.mn.inventory.CraftOpen(craftIdx);
		}
	}
}

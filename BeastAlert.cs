using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ExileCore;
using ExileCore.PoEMemory.Components;
using ExileCore.PoEMemory.MemoryObjects;
using ExileCore.Shared.Enums;
using ImGuiNET;
using Newtonsoft.Json;

namespace BeastAlert;

public class BeastAlert : BaseSettingsPlugin<BeastAlertSettings>
{
    [DllImport("kernel32.dll")]
    private static extern bool Beep(uint dwFreq, uint dwDuration);

    // Mapa fixo: Metadata path -> DisplayName (igual ao BeastsDatabase)
    private static readonly Dictionary<string, string> PathToName = new()
    {
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestSquidT3MemoryLine_",         "Vivid Watcher" },
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestSquidT3_",                   "Vivid Watcher" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestBrambleHulkT3MemoryLine",      "Wild Brambleback" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestBrambleHulkT3",                "Wild Brambleback" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestNessaCrabT3MemoryLine_",      "Primal Crushclaw" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestNessaCrabT3",                 "Primal Crushclaw" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestGoatmanT3MemoryLine",         "Primal Cystcaller" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestGoatmanT3",                   "Primal Cystcaller" },
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestVultureParasiteT3MemoryLine","Vivid Vulture" },
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestVultureParasiteT3",          "Vivid Vulture" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestRhexT3MemoryLine",            "Primal Rhex Matriarch" },
        { "Metadata/Monsters/LeagueHarvest/Blue/HarvestRhexT3",                      "Primal Rhex Matriarch" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestHellionT3MemoryLine",          "Wild Hellion Alpha" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestHellionT3",                    "Wild Hellion Alpha" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestBeastT3MemoryLine_",           "Wild Bristle Matron" },
        { "Metadata/Monsters/LeagueHarvest/Red/HarvestBeastT3",                      "Wild Bristle Matron" },
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestPlatedScorpionT3MemoryLine", "Vivid Abberarach" },
        { "Metadata/Monsters/LeagueHarvest/Green/HarvestPlatedScorpionT3",           "Vivid Abberarach" },
        { "Metadata/Monsters/LeagueAzmeri/GullGoliathBestiary_",                     "Black Mórrigan" },
        { "Metadata/Monsters/LeagueBestiary/GemFrogBestiary",                        "Craicic Chimeral" },
        { "Metadata/Monsters/LeagueBestiary/SpiderPlagueBestiary",                   "Fenumal Plagued Arachnid" },
        { "Metadata/Monsters/LeagueBestiary/HellionBestiary2",                       "Farric Frost Hellion Alpha" },
        { "Metadata/Monsters/LeagueBestiary/BeastCaveBestiary",                      "Farric Gargantuan" },
        { "Metadata/Monsters/LeagueBestiary/TigerBestiarySpiritBoss",                "Farrul, First of the Plains" },
        { "Metadata/Monsters/LeagueBestiary/SpiderPlatedBestiarySpiritBoss",         "Fenumus, First of the Night" },
        { "Metadata/Monsters/LeagueBestiary/MarakethBirdSpiritBoss",                 "Saqawal, First of the Sky" },
        { "Metadata/Monsters/LeagueBestiary/NessaCrabBestiarySpiritBoss",            "Craiceann, First of the Deep" },
        { "Metadata/Monsters/LeagueBestiary/TigerBestiary",                          "Farric Tiger Alpha" },
        { "Metadata/Monsters/LeagueBestiary/WolfBestiary",                           "Farric Wolf Alpha" },
        { "Metadata/Monsters/LeagueBestiary/LynxBestiary",                           "Farric Lynx Alpha" },
        { "Metadata/Monsters/LeagueBestiary/HellionBestiary",                        "Farric Flame Hellion Alpha" },
        { "Metadata/Monsters/LeagueBestiary/SpiderPlatedBestiary",                   "Fenumal Hybrid Arachnid" },
        { "Metadata/Monsters/LeagueBestiary/Spider5Bestiary",                        "Fenumal Widow" },
        { "Metadata/Monsters/LeagueBestiary/CrabSpiderBestiary",                     "Craicic Spider Crab" },
        { "Metadata/Monsters/LeagueBestiary/ShieldCrabBestiary",                     "Craicic Shield Crab" },
        { "Metadata/Monsters/LeagueBestiary/SandSpitterBestiary",                    "Craicic Sand Spitter" },
        { "Metadata/Monsters/LeagueBestiary/ParasiticSquidBestiary",                 "Craicic Vassal" },
        { "Metadata/Monsters/LeagueBestiary/FrogBestiary",                           "Craicic Maw" },
        { "Metadata/Monsters/LeagueBestiary/SquidBestiary",                          "Craicic Watcher" },
        { "Metadata/Monsters/LeagueBestiary/CrabParasiteLargeBestiary_",             "Craicic Savage Crab" },
        { "Metadata/Monsters/LeagueBestiary/SeaWitchSpawnBestiary",                  "Craicic Squid" },
        { "Metadata/Monsters/LeagueBestiary/Avians/MarakethBirdBestiary",            "Saqawine Rhex" },
        { "Metadata/Monsters/LeagueBestiary/VultureBestiary",                        "Saqawine Vulture" },
        { "Metadata/Monsters/LeagueBestiary/RhoaBestiary",                           "Saqawine Rhoa" },
        { "Metadata/Monsters/LeagueBestiary/SnakeBestiary1",                         "Saqawine Cobra" },
        { "Metadata/Monsters/LeagueBestiary/SnakeBestiary2",                         "Saqawine Blood Viper" },
        { "Metadata/Monsters/LeagueBestiary/IguanaBestiary",                         "Saqawine Chimeral" },
        { "Metadata/Monsters/LeagueBestiary/KiwethBestiary",                         "Saqawine Retch" },
        { "Metadata/Monsters/LeagueBestiary/InsectSpawnerBestiary",                  "Fenumal Queen" },
        { "Metadata/Monsters/LeagueBestiary/BlackScorpionBestiary",                  "Fenumal Scorpion" },
        { "Metadata/Monsters/LeagueBestiary/SandLeaperBestiary",                     "Fenumal Scrabbler" },
        { "Metadata/Monsters/LeagueBestiary/RootSpiderBestiary_",                    "Fenumal Devourer" },
        { "Metadata/Monsters/LeagueBestiary/MonkeyBloodBestiary",                    "Farric Ape" },
        { "Metadata/Monsters/LeagueBestiary/BestiaryMonkeyChiefBlood",               "Farric Chieftain" },
        { "Metadata/Monsters/LeagueBestiary/BestiarySpiker",                         "Farric Goliath" },
        { "Metadata/Monsters/LeagueBestiary/BestiaryBull",                           "Farric Taurus" },
        { "Metadata/Monsters/LeagueBestiary/DropBearBestiary",                       "Farric Ursa" },
        { "Metadata/Monsters/LeagueBestiary/HoundBestiary",                          "Farric Magma Hound" },
        { "Metadata/Monsters/LeagueBestiary/PitbullBestiary",                        "Farric Pit Hound" },
        { "Metadata/Monsters/LeagueBestiary/GoatmanLeapSlamBestiary",                "Farric Goatman" },
    };

    // Preços em tempo real do poe.ninja: DisplayName -> chaos value
    private Dictionary<string, float> _ninjaPrices = new();
    private bool _pricesLoaded = false;
    private bool _loadingPrices = false;
    private string _statusMessage = "Aguardando preços...";
    private DateTime _lastPriceUpdate = DateTime.MinValue;
    private static readonly TimeSpan UpdateInterval = TimeSpan.FromMinutes(30);

    private readonly HashSet<uint> _alertedEntities = new();

    private class PoeNinjaLine
    {
        [JsonProperty("name")] public string Name;
        [JsonProperty("chaosValue")] public float ChaosValue;
    }

    private class PoeNinjaResponse
    {
        [JsonProperty("lines")] public List<PoeNinjaLine> Lines;
    }

    public override void OnLoad()
    {
        FetchPricesAsync();
    }

    private void FetchPricesAsync()
    {
        if (_loadingPrices) return;
        _loadingPrices = true;
        _statusMessage = "Buscando preços do poe.ninja...";

        Task.Run(async () =>
        {
            try
            {
                using var http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(15);
                var league = Settings.League.Value;
                var url = $"https://poe.ninja/api/data/itemoverview?league={league}&type=Beast";

                var response = await http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _statusMessage = $"Erro poe.ninja: {(int)response.StatusCode}";
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<PoeNinjaResponse>(json);

                var prices = data?.Lines?
                    .Where(l => l?.Name != null)
                    .ToDictionary(l => l.Name, l => l.ChaosValue)
                    ?? new Dictionary<string, float>();

                _ninjaPrices = prices;
                _pricesLoaded = true;
                _lastPriceUpdate = DateTime.Now;
                _statusMessage = $"Atualizado {DateTime.Now:HH:mm}  ({prices.Count} beasts)";
            }
            catch (Exception ex)
            {
                _statusMessage = $"Erro: {ex.Message[..Math.Min(40, ex.Message.Length)]}";
            }
            finally
            {
                _loadingPrices = false;
            }
        });
    }

    public override void Render()
    {
        if (!Settings.Enable) return;

        // Auto-atualiza a cada 30 minutos
        if (_pricesLoaded && DateTime.Now - _lastPriceUpdate > UpdateInterval)
            FetchPricesAsync();

        var nearbyValuable = GetNearbyValuableBeasts();

        // Beep ao detectar beast nova
        if (Settings.PlaySound)
        {
            foreach (var (entity, _, _) in nearbyValuable)
            {
                if (_alertedEntities.Add(entity.Id))
                {
                    var freq = (uint)Settings.BeepFrequency.Value;
                    var dur  = (uint)Settings.BeepDuration.Value;
                    Task.Run(() => Beep(freq, dur));
                }
            }
        }

        CleanupAlerted();

        // Janela ImGui
        ImGui.SetNextWindowBgAlpha(Settings.WindowAlpha.Value / 100f);
        ImGui.Begin("Beast Alert##beastalert",
            ImGuiWindowFlags.NoFocusOnAppearing |
            ImGuiWindowFlags.NoNav |
            ImGuiWindowFlags.AlwaysAutoResize);

        // Linha de status + botão de refresh
        ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1f), _statusMessage);
        ImGui.SameLine();
        if (ImGui.SmallButton("Refresh"))
            FetchPricesAsync();

        ImGui.Separator();

        if (!_pricesLoaded)
        {
            ImGui.TextColored(new Vector4(1f, 0.8f, 0f, 1f), "Carregando preços...");
        }
        else if (nearbyValuable.Count == 0)
        {
            ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1f), "Nenhuma beast valiosa perto");
        }
        else
        {
            ImGui.TextColored(new Vector4(1f, 0.3f, 0.3f, 1f), "! BEAST VALIOSA PERTO !");
            ImGui.Separator();
            foreach (var (_, name, price) in nearbyValuable)
            {
                ImGui.TextColored(GetFamilyColor(name), $"{name}  [{price:F0}c]");
            }
        }

        ImGui.End();
    }

    private List<(Entity Entity, string Name, float Price)> GetNearbyValuableBeasts()
    {
        var result = new List<(Entity, string, float)>();
        if (!_pricesLoaded) return result;

        var minPrice = (float)Settings.MinPrice.Value;
        var radius   = Settings.DetectionRadius.Value;
        var entities = GameController.EntityListWrapper.ValidEntitiesByType[EntityType.Monster];
        var playerPos = GameController.Player?.GetComponent<Positioned>()?.GridPosition;
        if (playerPos == null) return result;

        foreach (var entity in entities)
        {
            if (!entity.IsValid || !entity.IsAlive) continue;
            if (!entity.IsHostile) continue;

            var metadata = entity.Metadata;
            if (string.IsNullOrEmpty(metadata)) continue;
            if (!PathToName.TryGetValue(metadata, out var displayName)) continue;
            if (!_ninjaPrices.TryGetValue(displayName, out var price)) continue;
            if (price < minPrice) continue;

            var entityPos = entity.GetComponent<Positioned>()?.GridPosition;
            if (entityPos == null) continue;

            var dx = playerPos.Value.X - entityPos.Value.X;
            var dy = playerPos.Value.Y - entityPos.Value.Y;
            if (MathF.Sqrt(dx * dx + dy * dy) > radius) continue;

            result.Add((entity, displayName, price));
        }

        result.Sort((a, b) => b.Item3.CompareTo(a.Item3));
        return result;
    }

    private void CleanupAlerted()
    {
        var validIds = GameController.EntityListWrapper
            .ValidEntitiesByType[EntityType.Monster]
            .Where(e => e.IsValid && e.IsAlive)
            .Select(e => e.Id)
            .ToHashSet();
        _alertedEntities.RemoveWhere(id => !validIds.Contains(id));
    }

    private static Vector4 GetFamilyColor(string name)
    {
        if (name.Contains("Vivid"))    return new Vector4(1f,   0.98f, 0f,   1f);
        if (name.Contains("Wild"))     return new Vector4(1f,   0.2f,  0.9f, 1f);
        if (name.Contains("Primal"))   return new Vector4(0f,   0.96f, 1f,   1f);
        if (name.Contains("Black"))    return new Vector4(1f,   1f,    1f,   1f);
        if (name.Contains("Farric"))   return new Vector4(1f,   0.4f,  0.4f, 1f);
        if (name.Contains("Fenumal"))  return new Vector4(0.7f, 0.3f,  1f,   1f);
        if (name.Contains("Saqaw") || name.Contains("Saqawal"))
                                       return new Vector4(0.3f, 1f,    0.5f, 1f);
        if (name.Contains("Craicic") || name.Contains("Craiceann"))
                                       return new Vector4(0.3f, 0.7f,  1f,   1f);
        return new Vector4(1f, 1f, 1f, 1f);
    }
}

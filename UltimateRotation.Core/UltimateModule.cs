namespace UltimateRotation;

/// <summary>
/// The job's own rotation for an ultimate. It chooses the next weaponskill or ability
/// from that job's priority. It does not replay a log.
/// UseAction is sent only while the animation lock is clear. A weaponskill is sent in
/// the last half-second of the GCD. An ability is not sent in that half-second, so the
/// GCD can be queued. With no boss, nothing is pressed and the priority is not spent,
/// so the rotation does not drift through downtime.
/// </summary>
public static class UltimateModule
{
    public const double GcdQueueMs = 500;

    public readonly record struct Cast(uint ActionId, string Name, bool Weaponskill);

    public static bool HasRotation(string? spec)
        => JobCatalog.Find(spec) is { } job && Rotations.ContainsKey(job.SpecName);

    public static Cast? Choose(
        string? spec,
        bool hasBoss,
        double animationLockMs,
        double gcdRemainMs,
        bool casting,
        Func<uint, bool> ready)
    {
        if (!hasBoss || casting || animationLockMs > 0)
            return null;

        if (JobCatalog.Find(spec) is not { } job || !Rotations.TryGetValue(job.SpecName, out var rotation))
            return null;

        if (double.IsNaN(gcdRemainMs) || gcdRemainMs < 0)
            gcdRemainMs = 0;

        // The last half-second, and a GCD that has already finished, belong to the weaponskill.
        // Abilities wait for the weave, so a finished GCD is not replaced by an oGCD.
        if (gcdRemainMs <= GcdQueueMs)
        {
            foreach (var action in rotation.Weaponskills)
            {
                if (ready(action.ActionId))
                    return action;
            }

            return null;
        }

        foreach (var action in rotation.Abilities)
        {
            if (ready(action.ActionId))
                return action;
        }

        return null;
    }

    private sealed record Rotation(Cast[] Weaponskills, Cast[] Abilities);

    private static Rotation Job(Cast[] weaponskills, Cast[] abilities) => new(weaponskills, abilities);

    private static Cast G(uint id, string name) => new(id, name, true);

    private static Cast A(uint id, string name) => new(id, name, false);

    private static readonly Dictionary<string, Rotation> Rotations = new()
    {
        ["Paladin"] = Job(
            [
                G(25750, "Blade of Valor"), G(25749, "Blade of Truth"), G(25748, "Blade of Faith"),
                G(16459, "Confiteor"), G(36919, "Sepulchre"), G(36918, "Supplication"),
                G(16460, "Atonement"), G(3538, "Goring Blade"), G(3539, "Royal Authority"),
                G(15, "Riot Blade"), G(7384, "Holy Spirit"), G(9, "Fast Blade"),
            ],
            [
                A(20, "Fight or Flight"), A(36921, "Imperator"), A(23, "Circle of Scorn"),
                A(25747, "Expiacion"), A(36922, "Blade of Honor"),
            ]),
        ["Warrior"] = Job(
            [
                G(16465, "Inner Chaos"), G(36925, "Primal Ruination"), G(25753, "Primal Rend"),
                G(3549, "Fell Cleave"), G(45, "Storm's Eye"), G(42, "Storm's Path"),
                G(37, "Maim"), G(46, "Tomahawk"), G(31, "Heavy Swing"),
            ],
            [
                A(7389, "Inner Release"), A(52, "Infuriate"), A(7387, "Upheaval"), A(36924, "Primal Wrath"),
            ]),
        ["DarkKnight"] = Job(
            [
                G(36930, "Torcleaver"), G(36929, "Comeuppance"), G(36928, "Scarlet Delirium"),
                G(36932, "Disesteem"), G(7392, "Bloodspiller"), G(3632, "Souleater"),
                G(3623, "Syphon Strike"), G(3624, "Unmend"), G(3617, "Hard Slash"),
            ],
            [
                A(7390, "Delirium"), A(16472, "Living Shadow"), A(16470, "Edge of Shadow"),
                A(25757, "Shadowbringer"), A(3643, "Carve and Spit"), A(3639, "Salted Earth"),
                A(25755, "Salt and Darkness"), A(7393, "The Blackest Night"),
            ]),
        ["Gunbreaker"] = Job(
            [
                G(36939, "Lion Heart"), G(36938, "Noble Blood"), G(36937, "Reign of Beasts"),
                G(25760, "Double Down"), G(16150, "Wicked Talon"), G(16147, "Savage Claw"),
                G(16146, "Gnashing Fang"), G(16153, "Sonic Break"), G(16145, "Solid Barrel"),
                G(16139, "Brutal Shell"), G(16143, "Lightning Shot"), G(16137, "Keen Edge"),
            ],
            [
                A(16138, "No Mercy"), A(16164, "Bloodfest"), A(16165, "Blasting Zone"),
                A(16159, "Bow Shock"), A(16156, "Jugular Rip"), A(16157, "Abdomen Tear"), A(16158, "Eye Gouge"),
            ]),
        ["WhiteMage"] = Job(
            [G(16535, "Afflatus Misery"), G(37009, "Glare IV"), G(16532, "Dia"), G(25859, "Glare III")],
            [A(136, "Presence of Mind"), A(3571, "Assize")]),
        ["Scholar"] = Job(
            [G(16540, "Biolysis"), G(25865, "Broil IV")],
            [A(7436, "Chain Stratagem"), A(37012, "Baneful Impaction"), A(3587, "Dissipation"), A(167, "Energy Drain")]),
        ["Astrologian"] = Job(
            [G(16554, "Combust III"), G(7439, "Earthly Star"), G(25871, "Fall Malefic")],
            [
                A(16552, "Divination"), A(37023, "the Balance"), A(37026, "the Spear"),
                A(37029, "Oracle"), A(7444, "Lord of Crowns"), A(3606, "Lightspeed"), A(37018, "Umbral Draw"),
            ]),
        ["Sage"] = Job(
            [
                G(24313, "Phlegma III"), G(24314, "Eukrasian Dosis III"), G(24316, "Toxikon II"),
                G(24290, "Eukrasia"), G(24312, "Dosis III"),
            ],
            [A(37033, "Psyche")]),
        ["Monk"] = Job(
            [
                G(36948, "Elixir Burst"), G(25768, "Rising Phoenix"), G(36950, "Fire's Reply"),
                G(36949, "Wind's Reply"), G(36945, "Leaping Opo"), G(66, "Demolish"),
                G(61, "Twin Snakes"), G(74, "Dragon Kick"),
            ],
            [
                A(7395, "Riddle of Fire"), A(7396, "Brotherhood"), A(69, "Perfect Balance"),
                A(3547, "the Forbidden Chakra"), A(25766, "Riddle of Wind"),
            ]),
        ["Dragoon"] = Job(
            [
                G(36952, "Drakesbane"), G(25771, "Heavens' Thrust"), G(3554, "Fang and Claw"),
                G(3556, "Wheeling Thrust"), G(25772, "Chaotic Spring"), G(36954, "Lance Barrage"),
                G(16479, "Raiden Thrust"), G(36955, "Spiral Blow"), G(90, "Piercing Talon"), G(75, "True Thrust"),
            ],
            [
                A(85, "Lance Charge"), A(3557, "Battle Litany"), A(83, "Life Surge"), A(3555, "Geirskogul"),
                A(7400, "Nastrond"), A(16478, "High Jump"), A(96, "Dragonfire Dive"), A(16480, "Stardiver"),
                A(36956, "Starcross"), A(36953, "Rise of the Dragon"), A(25773, "Wyrmwind Thrust"), A(7399, "Mirage Dive"),
            ]),
        ["Ninja"] = Job(
            [
                G(16492, "Hyosho Ranryu"), G(25774, "Phantom Kamaitachi"), G(25778, "Fleeting Raiju"),
                G(2267, "Raiton"), G(2271, "Suiton"), G(2265, "Fuma Shuriken"),
                G(3563, "Armor Crush"), G(2242, "Gust Slash"), G(2240, "Spinning Edge"),
            ],
            [
                A(2264, "Kassatsu"), A(36957, "Dokumori"), A(16493, "Bunshin"), A(36958, "Kunai's Bane"),
                A(3566, "Dream Within a Dream"), A(7403, "Ten Chi Jin"), A(7402, "Bhavacakra"),
                A(16489, "Meisui"), A(36960, "Zesho Meppo"), A(36961, "Tenri Jindo"),
                A(2259, "Ten"), A(2261, "Chi"), A(2263, "Jin"),
            ]),
        ["Samurai"] = Job(
            [
                G(36968, "Tendo Kaeshi Setsugekka"), G(36966, "Tendo Setsugekka"), G(25781, "Ogi Namikiri"),
                G(25782, "Kaeshi: Namikiri"), G(7489, "Higanbana"), G(7481, "Gekko"),
                G(7482, "Kasha"), G(7480, "Yukikaze"), G(36963, "Gyofu"),
            ],
            [
                A(7499, "Meikyo Shisui"), A(16482, "Ikishoten"), A(16481, "Hissatsu: Senei"),
                A(36964, "Zanshin"), A(16487, "Shoha"), A(7490, "Hissatsu: Shinten"),
                A(7492, "Hissatsu: Gyoten"), A(7546, "True North"),
            ]),
        ["Reaper"] = Job(
            [
                G(24398, "Communio"), G(36973, "Perfectio"), G(24385, "Plentiful Harvest"),
                G(24395, "Void Reaping"), G(24396, "Cross Reaping"), G(36970, "Executioner's Gibbet"),
                G(36971, "Executioner's Gallows"), G(24382, "Gibbet"), G(24378, "Shadow of Death"),
                G(24380, "Soul Slice"), G(24373, "Slice"),
            ],
            [
                A(24405, "Arcane Circle"), A(24393, "Gluttony"), A(24394, "Enshroud"),
                A(36969, "Sacrificium"), A(24399, "Lemure's Slice"), A(24390, "Unveiled Gibbet"),
            ]),
        ["Viper"] = Job(
            [
                G(34631, "Ouroboros"), G(34630, "Fourth Generation"), G(34629, "Third Generation"),
                G(34628, "Second Generation"), G(34627, "First Generation"), G(34626, "Reawaken"),
                G(34633, "Uncoiled Fury"), G(34621, "Hunter's Coil"), G(34622, "Swiftskin's Coil"),
                G(34620, "Vicewinder"), G(34612, "Hindsting Strike"), G(34609, "Swiftskin's Sting"),
                G(34606, "Steel Fangs"),
            ],
            [
                A(34647, "Serpent's Ire"), A(34636, "Twinfang Bite"), A(34637, "Twinblood Bite"),
                A(34640, "First Legacy"), A(34641, "Second Legacy"), A(34642, "Third Legacy"),
                A(34643, "Fourth Legacy"), A(34644, "Uncoiled Twinfang"), A(34645, "Uncoiled Twinblood"),
                A(34634, "Death Rattle"),
            ]),
        ["Bard"] = Job(
            [
                G(3560, "Iron Jaws"), G(36977, "Radiant Encore"), G(36976, "Resonant Arrow"),
                G(7409, "Refulgent Arrow"), G(7407, "Stormbite"), G(7406, "Caustic Bite"), G(16495, "Burst Shot"),
            ],
            [
                A(101, "Raging Strikes"), A(118, "Battle Voice"), A(25785, "Radiant Finale"),
                A(3559, "the Wanderer's Minuet"), A(107, "Barrage"), A(3558, "Empyreal Arrow"),
                A(3562, "Sidewinder"), A(7404, "Pitch Perfect"), A(36975, "Heartbreak Shot"),
            ]),
        ["Machinist"] = Job(
            [
                G(36982, "Full Metal Field"), G(36981, "Excavator"), G(25788, "Chain Saw"),
                G(16500, "Air Anchor"), G(16498, "Drill"), G(36978, "Blazing Shot"),
                G(7413, "Heated Clean Shot"), G(7412, "Heated Slug Shot"), G(7411, "Heated Split Shot"),
            ],
            [
                A(2878, "Wildfire"), A(2876, "Reassemble"), A(17209, "Hypercharge"),
                A(7414, "Barrel Stabilizer"), A(16501, "Automaton Queen"),
                A(36979, "Double Check"), A(36980, "Checkmate"),
            ]),
        ["Dancer"] = Job(
            [
                G(16005, "Saber Dance"), G(36984, "Finishing Move"), G(36983, "Last Dance"),
                G(36985, "Dance of the Dawn"), G(25790, "Tillana"), G(16004, "Technical Finish"),
                G(16003, "Standard Finish"), G(15999, "Emboite"), G(15998, "Technical Step"),
                G(15997, "Standard Step"),
            ],
            [A(16011, "Devilment"), A(16013, "Flourish"), A(25791, "Fan Dance IV"), A(16009, "Fan Dance III")]),
        ["BlackMage"] = Job(
            [
                G(36989, "Flare Star"), G(16507, "Xenoglossy"), G(16505, "Despair"), G(3577, "Fire IV"),
                G(25797, "Paradox"), G(3576, "Blizzard IV"), G(36986, "High Thunder"),
                G(152, "Fire III"), G(154, "Blizzard III"),
            ],
            [
                A(3573, "Ley Lines"), A(7421, "Triplecast"), A(7561, "Swiftcast"),
                A(25796, "Amplifier"), A(158, "Manafont"), A(149, "Transpose"),
            ]),
        ["Summoner"] = Job(
            [
                G(36992, "Summon Solar Bahamut"), G(25839, "Summon Titan II"), G(25840, "Summon Garuda II"),
                G(36994, "Umbral Impulse"), G(25837, "Slipstream"), G(25824, "Topaz Rite"), G(3579, "Ruin III"),
            ],
            [
                A(25801, "Searing Light"), A(16508, "Energy Drain"), A(36998, "Enkindle Solar Bahamut"),
                A(36991, "Searing Flash"), A(36996, "Sunflare"), A(36990, "Necrotize"),
                A(25836, "Mountain Buster"), A(7561, "Swiftcast"),
            ]),
        ["RedMage"] = Job(
            [
                G(25858, "Resolution"), G(16530, "Scorch"), G(7526, "Verholy"),
                G(7529, "Enchanted Redoublement"), G(7528, "Enchanted Zwerchhau"), G(7527, "Enchanted Riposte"),
                G(37006, "Grand Impact"), G(25855, "Verthunder III"), G(25856, "Veraero III"),
                G(7510, "Verfire"), G(7511, "Verstone"),
            ],
            [
                A(7520, "Embolden"), A(7521, "Manafication"), A(7518, "Acceleration"), A(7517, "Fleche"),
                A(7519, "Contre Sixte"), A(16527, "Engagement"), A(37005, "Vice of Thorns"),
                A(37007, "Prefulgence"), A(7561, "Swiftcast"),
            ]),
        ["Pictomancer"] = Job(
            [
                G(34681, "Star Prism"), G(34663, "Comet in Black"), G(34688, "Rainbow Drip"),
                G(34680, "Polishing Hammer"), G(34679, "Hammer Brush"), G(34678, "Hammer Stamp"),
                G(34655, "Thunder in Magenta"), G(34654, "Stone in Yellow"), G(34653, "Blizzard in Cyan"),
                G(34665, "Wing Motif"), G(34650, "Fire in Red"), G(34651, "Aero in Green"),
            ],
            [
                A(34675, "Starry Muse"), A(34683, "Subtractive Palette"), A(34676, "Mog of the Ages"),
                A(34674, "Striking Muse"), A(34670, "Pom Muse"), A(34671, "Winged Muse"), A(7561, "Swiftcast"),
            ]),
    };
}

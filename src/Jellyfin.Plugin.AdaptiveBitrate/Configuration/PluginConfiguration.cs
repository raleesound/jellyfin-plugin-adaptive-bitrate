using AdaptiveBitrate.Core;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.AdaptiveBitrate.Configuration;

/// <summary>Langue de la page de configuration.</summary>
public enum UiLanguage
{
    /// <summary>Celle de l'interface Jellyfin de chacun.</summary>
    System,

    /// <summary>Français.</summary>
    French,

    /// <summary>Anglais.</summary>
    English,

    /// <summary>Allemand.</summary>
    German,

    /// <summary>Espagnol.</summary>
    Spanish,
}

/// <summary>Qui voit la surcouche de diagnostic pendant une lecture (client web).</summary>
public enum DebugOverlay
{
    /// <summary>Personne.</summary>
    Off,

    /// <summary>Les administrateurs seulement.</summary>
    Admins,

    /// <summary>Tout le monde.</summary>
    Everyone,
}

/// <summary>Réglages du plugin (bornés à l'usage par <see cref="Ladder"/>).</summary>
public sealed class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Plugin actif : coupé, Jellyfin sert ses playlists telles quelles.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Lecteurs concernés : hors du réseau local seulement, ou tous.</summary>
    public Scope Scope { get; set; } = Scope.Remote;

    /// <summary>Nombre maximal de qualités proposées sous celle de départ.</summary>
    public int MaxRungs { get; set; } = 4;

    /// <summary>Stop the previous rung's encode as soon as the player switches away. Off: Jellyfin's own idle timeout
    /// (60 s without a request) reaps it, so a player that flips back finds it still running.</summary>
    public bool StopPreviousRung { get; set; }

    /// <summary>Offer Jellyfin's own top variant (often a stream copy, cut on the source's keyframes) beside the rungs.
    /// Off: only the rungs are offered, all on the same 3 s segment grid, which AVPlayer needs to switch down.</summary>
    public bool OfferCopyVariant { get; set; } = true;

    /// <summary>Audio bitrate cap for the highest rung, in bits per second (0: keep Jellyfin's choice). Most remote
    /// playback sits on this rung, so it keeps the full surround rate by default.</summary>
    public int TopRungAudioBitrate { get; set; }

    /// <summary>Audio bitrate cap for every rung below the highest, in bits per second (0: keep Jellyfin's choice).
    /// Codec and channel count are left alone so players switch rungs without reconfiguring audio. Jellyfin otherwise
    /// gives every rung the source's audio rate (640 kb/s AC3 measured), which is about half of a 0.7 Mb/s rung and
    /// pushes the low rungs past what a player on a weak link will pick.</summary>
    public int RungAudioBitrate { get; set; } = 256_000;

    /// <summary>Écart maximal entre deux qualités voisines, en rapport de débit (0,5 : chacune a au moins la moitié du débit de celle du dessus).</summary>
    public double Step { get; set; } = 0.5;

    /// <summary>Réglages passés aux valeurs de la version en cours (migration, une seule fois).</summary>
    public int SettingsVersion { get; set; }

    /// <summary>Débit vidéo minimal d'une qualité (kb/s).</summary>
    public int MinBitrateKbps { get; set; } = 700;

    /// <summary>Qualités au-dessus de celle de départ (le réseau s'améliore après le test de début de lecture).</summary>
    public int RungsAbove { get; set; }

    /// <summary>Plafond des qualités du dessus (kb/s ; 0 = le débit du fichier).</summary>
    public int AboveCapKbps { get; set; }

    /// <summary>Applications jamais concernées (une par ligne ou séparées par des virgules ; nom contenu dans celui de l'application).</summary>
    public string ExcludedClients { get; set; } = string.Empty;

    /// <summary>
    /// Flux adaptatif (HLS, vidéo copiée en tête) plutôt que lecture directe du fichier, pour qu'une baisse du réseau fasse
    /// descendre la qualité au lieu d'arrêter l'image. Automatique par défaut : seulement quand le réseau annoncé par le
    /// lecteur a peu de marge sur le débit du fichier (<see cref="DirectHeadroom"/>).
    /// </summary>
    public AdaptiveStream AdaptiveStream { get; set; } = AdaptiveStream.Auto;

    /// <summary>Mode automatique : marge de débit (débit annoncé par le lecteur / débit du fichier) qui garde la lecture directe.</summary>
    public double DirectHeadroom { get; set; } = 2;

    /// <summary>Ancien réglage (1.1.0 et avant : case à cocher), lu une fois par la migration.</summary>
    public bool PreferAdaptive { get; set; }

    /// <summary>Langue de la page de configuration.</summary>
    public UiLanguage Language { get; set; } = UiLanguage.System;

    /// <summary>Surcouche de diagnostic pendant une lecture dans le navigateur (qualité, débit reçu, tampon…).</summary>
    public DebugOverlay DebugOverlay { get; set; } = DebugOverlay.Off;

    /// <summary>
    /// Protection du serveur : une nouvelle lecture reçoit le comportement normal de Jellyfin (ou une échelle courte)
    /// quand le serveur ne suit plus. Coupée : aucune des mesures ci-dessous.
    /// </summary>
    public bool Protection { get; set; } = true;

    /// <summary>Flux adaptatif à la place de la lecture directe seulement si le dossier des transcodages a la place.</summary>
    public bool GuardDisk { get; set; } = true;

    /// <summary>Plafond d'encodages vidéo simultanés sur le serveur.</summary>
    public bool GuardEncodes { get; set; } = true;

    /// <summary>Plafond d'encodages vidéo simultanés (0 = automatique : selon les cœurs, aucun avec accélération matérielle).</summary>
    public int MaxEncodes { get; set; }

    /// <summary>Pas de nouvelle échelle tant qu'un encodage d'une lecture adaptative ne suit plus le temps réel.</summary>
    public bool GuardSlow { get; set; } = true;

    /// <summary>Disjoncteur sur les encodages en échec.</summary>
    public bool GuardFailures { get; set; } = true;

    /// <summary>Échelle réduite à deux qualités quand il ne reste qu'une place sous le plafond.</summary>
    public bool GuardReduce { get; set; } = true;

    /// <summary>Réglages de la protection pour le moteur.</summary>
    public GuardOptions GuardOptions() => new GuardOptions
    {
        Enabled = Protection, Disk = GuardDisk, Encodes = GuardEncodes, MaxEncodes = MaxEncodes, Slow = GuardSlow, Failures = GuardFailures, Reduce = GuardReduce,
    }.Sanitized();

    /// <summary>Réglages de l'échelle pour le moteur.</summary>
    public LadderOptions LadderOptions() => new LadderOptions
    {
        MaxRungs = MaxRungs, Step = Step, MinBitrate = MinBitrateKbps * 1000, RungsAbove = RungsAbove, AboveCap = AboveCapKbps * 1000,
    }.Sanitized();
}

namespace UltimateRotation;

internal static class UiText
{
    public const string SetupTitle = "Ultimate Rotation###UltimateRotationSetup";
    public const string PageParses = "Parses";
    public const string PageActions = "Actions";
    public const string PageRotation = "Rotation";
    public const string ActionsIntro = "Bright icons may be used. Dimmed icons are skipped. Mitigations start dimmed.";
    public const string RotationIntro = "The guide for the loaded parse stays on this page. Automatic rotation stays off until you enable it.";
    public const string Working = "Asking FFLogs…";
    public const string CredentialsHint = "Create a client at fflogs.com/api/clients. The secret stays in your local Dalamud config.";
    public const string GuideOnly = "Automatic rotation is off until you enable it. It only presses your own abilities during the pull.";
    public const string OpenerTraining = "Opener training";
    public const string OpenerTrainingHint = "Shows The Balance opener for the job selected on the Parses page, in this same timeline. You practice that opener. After its first skill, pressing a later skill marks the skipped steps with an X and jumps the queue. Turn this off to return to the loaded parse.";
    public const string AutoRotation = "Automatic rotation";
    public const string AutoRotationHint = "Off by default. In the selected ultimate, the Ultimate module plays that job's rotation. It does not follow the loaded parse there. With no boss, such as between phases, it presses nothing, so cooldowns do not drift. On a striking dummy, and while opener training is on, it still plays the loaded timeline. A countdown holds the pull until the end of the 1, so targeting the boss does not start the rotation. Ninja and Samurai pre-openers run before the pull, on their log times. A key fake shows the hotbar key of each press. UseAction is sent only after the animation lock has cleared. A GCD is sent only in the last half-second of its recast. An oGCD is woven as soon as that lock opens, once its step time is reached, and does not wait for the GCD. The game keeps one queued press. A rejected press is tried again. The queue advances only when the cast happens. A step on cooldown is held until the press can succeed. Before the first skill of the pull is used, a different press is not marked. After that skill, a step with no gauge or resource is skipped. After that skill, pressing any later skill in the current part marks the skipped steps with an X and continues from that skill. This follows your presses when automatic rotation is off, too. A ground target or an action on another player is still skipped. When the Machinist oGCD on the step is Checkmate or Double Check and that action is not ready, the other is pressed if it is ready. That swap waits for the step's time, and GCDs are not swapped. It does not move you or target other players.";
    public const string QueueButtonPresses = "Queue button presses";
    public const string QueueButtonPressesHint = "On by default. The game stores one press. A GCD is queued only in the last half-second of its recast, after the animation lock has cleared. An oGCD is woven as soon as that lock opens, once its step time is reached, and does not wait for the GCD. A rejected press is tried again. The queue advances only when the cast happens. The next step does not replace a stored press. Off sends an action only when its time is reached and the lock is open.";
    public const string StartOnCountdown = "Start on countdown";
    public const string StartOnCountdownHint = "Off by default. The current step is pressed at the end of the countdown's 1, while that number is still showing. It does not wait until the number disappears. While the countdown is still above that moment, targeting the boss does not start the rotation. Cancelling before the 1 does nothing.";
    public const string ShowSkills = "Show skills";
    public const string ShowSkillsHint = "Draws each step's skill icon beside the text list. The step being used is highlighted, including while automatic rotation is on. After the first skill of the pull, a step skipped because you pressed any later skill is marked with an X, including in the detached window and when automatic rotation is off.";
    public const string SkillsWindow = "Skills###UltimateRotationSkills";
    public const string Detach = "Detach";
    public const string Attach = "Attach";
    public const string DetachHint = "Opens this icon timeline in its own window. The step being used stays highlighted, including while automatic rotation is on.";
    public const string AttachHint = "Puts the icon timeline back beside the text list.";
    public const string UseGemdraught = "Use Gemdraught";
    public const string UseGemdraughtHint = "Off by default. On a Gemdraught step, automatic rotation drinks the highest grade in your bags for this job: Strength, Dexterity, Intelligence, or Mind. Off skips that step.";
    public const string CommandHelp = "Opens this window. /guide rotation opens the Rotation page. /guide actions opens the Actions page.";
    public const string AliasHelp = "Alias of /guide. /guia rotation opens the Rotation page. /guia actions opens the Actions page.";

    public static string Kind(StepKind kind) => kind switch
    {
        StepKind.Gcd => "GCD",
        StepKind.OffGcd => "oGCD",
        _ => "action",
    };
}

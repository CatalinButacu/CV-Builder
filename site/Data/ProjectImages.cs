namespace Portfolio.Data;

// Pictures taken from the projects themselves, in wwwroot/img/projects/<slug>.webp,
// 1200 x 600. The text is the description for screen readers. A project that is
// not listed here shows its drawing from ProjectArt.
public static class ProjectImages
{
    private static readonly Dictionary<string, string> BySlug = new()
    {
        ["text2motion"] = "Five frames of a generated skeleton motion.",
        ["web-workshop"] = "The finished reference page of the workshop.",
        ["evacuation-routes"] = "The evacuation grid during a flood.",
        ["med-assist"] = "The start screen of Med Assist.",
        ["ant-colony"] = "Benchmark charts of steps needed by the ants on graphs of different sizes.",
        ["gamification-tool"] = "The sign in screen of the gamification tool.",
        ["brain-age"] = "Age distribution in the competition training set.",
        ["metaheuristics"] = "Convergence of three differential evolution variants on the Ackley function.",
        ["battleship"] = "The game screen with both boards.",
        ["board-protocols"] = "Flowchart of the communication protocol.",
        ["face-blur"] = "The window of the face blurring application.",
        ["pedometer"] = "Three screens of the Android app: activity, challenges and a new challenge.",
        ["fiicode-2022"] = "Example posts in the FiiCode demo.",
        ["it-marathon"] = "The feed page of the social media front end.",
        ["best-training-weekend"] = "The home page of BEST Training Weekend.",
    };

    public static string? Description(string slug) => BySlug.GetValueOrDefault(slug);

    public static string Path(string slug) => $"img/projects/{slug}.webp";
}

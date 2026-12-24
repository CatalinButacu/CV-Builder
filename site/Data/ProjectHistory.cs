namespace Portfolio.Data;

public sealed record HistoryEntry(int Year, string Title, string Line, string Tech, string Href);

// Every project for the home page timeline, newest first. A project with its own
// page links there; an older one links to its repository.
public static class ProjectHistory
{
    private const string GitHub = "https://github.com/CatalinButacu/";

    public static readonly HistoryEntry[] All =
    [
        new(2026, "EPasswordManager", "A password manager, in progress.", "C++ · CMake", GitHub + "EPasswordManager"),
        Page(2026, "agentos", "AgentOS", "Agents that check requirements against documents.", "Python · LangGraph"),
        Page(2026, "text2motion", "Motion generation", "MSc dissertation: text to human motion in real time.", "Python · S6/Mamba"),
        Page(2026, "smart-firewall", "Smart Firewall", "Team project. My part: traffic clusters turned into Snort rules.", "Python · DBSCAN"),

        Page(2025, "hand-gesture", "Hand Gesture", "Team project. My part: live detection on the board, CPU and NPU.", "NXP i.MX · YOLOv5n"),
        Page(2025, "med-assist", "Med Assist", "Search assistant over the Romanian drug registry.", "FastAPI · React · FAISS"),
        new(2025, "Zenith", "A map of commute times, to help choose a home.", "React · Leaflet", GitHub + "Zenith"),
        new(2025, "BEST gamification tool", "I mentored 4 students who built an internal tool for BEST Iași, an NGO.", "React · TypeScript",
            "https://github.com/bestiasi/gamification-tool-2025-react"),
        Page(2025, "brain-age", "Brain-Age", "8th place nationally, WiDS Datathon 2025 University Edition.", "ElasticNet · fMRI"),
        Page(2025, "metaheuristics", "Metaheuristic Framework", "A library of optimisation algorithms.", "Python"),

        new(2024, "Battleship expert system", "Team of three: a rule-based opponent with a graphical interface.", "CLIPS · Python", GitHub + "SBC-1404A-TEAM-6"),
        new(2024, "Board communication protocols", "Master-slave and token-based protocols on a BIG8051 board.", "C · 8051", GitHub + "CSC-1404A-Project-3"),

        new(2023, "Face detection and blurring", "Finds and blurs faces in images and live video.", "MATLAB", GitHub + "SVA-1305B-Project-32"),
        new(2023, "Pedometer app", "A step counter for Android. Team project, I was team leader.", "Java · Android", GitHub + "PIP-1305B-TEAM-4"),

        new(2022, "FiiCode 2022", "A web platform for regional administration.", "React", GitHub + "FiiCode2022"),
        new(2022, "IT Marathon", "Social media front end with a mock API.", "Vue", GitHub + "IT_Marathon__Internship_Assistance"),

        new(2021, "Best Training Weekend", "Website for an educational event of LOCAL BEST Group Iași.", "HTML · CSS", GitHub + "BTW_Apr2021"),
    ];

    private static HistoryEntry Page(int year, string slug, string title, string line, string tech) =>
        ProjectCatalog.Find(slug) is null
            ? throw new InvalidOperationException($"Timeline names unknown project '{slug}'.")
            : new(year, title, line, tech, $"projects/{slug}/");
}

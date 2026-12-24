namespace Portfolio.Data;

public sealed record HistoryEntry(int Year, string Title, string Line, string Tech, string Href, Project Card);

// Every project, newest first: the home page timeline and the Projects page both
// read this list. A project with its own page links there; the others link to
// their repository.
public static class ProjectHistory
{
    private const string GitHub = "https://github.com/CatalinButacu/";

    public static readonly HistoryEntry[] All =
    [
        Repo(2026, "EPasswordManager", "Personal project", "A password manager, in progress.", "C++ · Qt · CMake", GitHub + "EPasswordManager"),
        Page(2026, "agentos", "AgentOS", "Agents that check requirements against documents.", "Python · LangGraph"),
        Repo(2026, "BEST web workshop", "Workshop", "Workshop materials and starter kits for building a first website.", "HTML · CSS · JavaScript", GitHub + "Workshop-BEST"),
        Page(2026, "text2motion", "Motion generation", "MSc dissertation: text to human motion in real time.", "Python · S6/Mamba"),
        Page(2026, "smart-firewall", "Smart Firewall", "Team project. My part: traffic clusters turned into Snort rules.", "Python · DBSCAN"),
        Repo(2026, "Disaster evacuation routes", "University team project", "Agents that learn evacuation routes while hazards spread.", "Python · Dyna-Q", GitHub + "Disaster-Evacuation-Route-Planning"),

        Page(2025, "hand-gesture", "Hand Gesture", "Team project. My part: live detection on the board, CPU and NPU.", "NXP i.MX · YOLOv5n"),
        Repo(2025, "Ant colony simulation", "Simulation", "Ants that search for food on a graph and follow pheromone trails.", "Python · Mesa", GitHub + "Ant-Colony-Problem"),
        Page(2025, "med-assist", "Med Assist", "Search assistant over the Romanian drug registry.", "FastAPI · React · FAISS"),
        Repo(2025, "Zenith", "Personal project", "A map of commute times, to help choose a home.", "React · Leaflet", GitHub + "Zenith"),
        Repo(2025, "BEST gamification tool", "Mentoring", "I mentored 4 students who built an internal tool for BEST Iași, an NGO.", "React · TypeScript · Firebase", "https://github.com/bestiasi/gamification-tool-2025-react"),
        Page(2025, "brain-age", "Brain-Age", "Team of two. 8th place, WiDS Datathon 2025 University Edition.", "ElasticNet · fMRI"),
        Page(2025, "metaheuristics", "Metaheuristic Framework", "A library of optimisation algorithms.", "Python"),

        Repo(2024, "Bachelor thesis: robot arm control", "BSc thesis", "A model that learns robot arm actions from camera recordings.", "Python · PyTorch · RH20T", GitHub + "Bachelor_Degree_Project"),
        Repo(2024, "Battleship expert system", "University team project", "Team of three: a rule-based opponent with a graphical interface.", "CLIPS · Python", GitHub + "SBC-1404A-TEAM-6"),
        Repo(2024, "Board communication protocols", "Course project", "Master-slave and token-based protocols on a BIG8051 board.", "C · 8051", GitHub + "CSC-1404A-Project-3"),

        Repo(2023, "Face detection and blurring", "Course project", "Finds and blurs faces in images and live video.", "MATLAB", GitHub + "SVA-1305B-Project-32"),
        Repo(2023, "Pedometer app", "University team project", "A step counter for Android. Team project, I was team leader.", "Java · Android", GitHub + "PIP-1305B-TEAM-4"),

        Repo(2022, "FiiCode 2022", "Competition", "Team of three at a web contest: a platform for citizens and town halls. Back online as a demo.", "React · Cloudflare D1", GitHub + "FiiCode2022",
            "https://town-square.butacu-catalin.workers.dev/"),
        Repo(2022, "IT Marathon", "Web app", "Team of two: a social media front end with a mock API.", "Vue", GitHub + "IT_Marathon__Internship_Assistance"),

        Repo(2021, "BEST Training Weekend", "Website", "Website for an educational event of LOCAL BEST Group Iași. Back online.", "HTML · CSS", GitHub + "BTW_Apr2021",
            "https://catalinbutacu.github.io/BTW_Apr2021/"),
    ];

    private static HistoryEntry Page(int year, string slug, string title, string line, string tech)
    {
        var card = ProjectCatalog.Find(slug)
            ?? throw new InvalidOperationException($"Timeline names unknown project '{slug}'.");
        return new(year, title, line, tech, $"projects/{slug}/", card);
    }

    // A project without a page of its own. Its cover colour comes from its title.
    private static HistoryEntry Repo(int year, string title, string kind, string line, string tech, string url, string demo = "") =>
        new(year, title, line, tech, demo != "" ? demo : url,
            new Project("", title, kind, $"{year}", year, line, tech.Split(" · "), url, title.Sum(c => c) % 360, Demo: demo));
}

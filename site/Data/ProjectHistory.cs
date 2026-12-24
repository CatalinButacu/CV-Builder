namespace Portfolio.Data;

public sealed record HistoryEntry(int Year, string Title, string Line, string Tech, string Href, Project Card);

// Every project, newest first: the home page timeline and the Projects page both
// read this list. Every entry links to its project page.
public static class ProjectHistory
{
    public static readonly HistoryEntry[] All =
    [
        Page(2026, "epassword-manager", "EPasswordManager", "A password manager, in progress.", "C++ · Qt · CMake"),
        Page(2026, "agentos", "AgentOS", "Agents that check requirements against documents.", "Python · LangGraph"),
        Page(2026, "web-workshop", "BEST web workshop", "Workshop materials and starter kits for building a first website.", "HTML · CSS · JavaScript"),
        Page(2026, "text2motion", "Motion generation", "MSc dissertation: text to human motion in real time.", "Python · S6/Mamba"),
        Page(2026, "smart-firewall", "Smart Firewall", "Team project. My part: traffic clusters turned into Snort rules.", "Python · DBSCAN"),
        Page(2026, "evacuation-routes", "Disaster evacuation routes", "Agents that learn evacuation routes while hazards spread.", "Python · Dyna-Q"),

        Page(2025, "hand-gesture", "Hand Gesture", "Team project. My part: live detection on the board, CPU and NPU.", "NXP i.MX · YOLOv5n"),
        Page(2025, "ant-colony", "Ant colony simulation", "Ants that search for food on a graph and follow pheromone trails.", "Python · Mesa"),
        Page(2025, "med-assist", "Med Assist", "Search assistant over the Romanian drug registry.", "FastAPI · React · FAISS"),
        Page(2025, "zenith", "Zenith", "A map of commute times, to help choose a home.", "React · Leaflet"),
        Page(2025, "gamification-tool", "BEST gamification tool", "I mentored 4 students who built an internal tool for BEST Iași, an NGO.", "React · TypeScript · Firebase"),
        Page(2025, "brain-age", "Brain-Age", "Team of two. 8th place, WiDS Datathon 2025 University Edition.", "ElasticNet · fMRI"),
        Page(2025, "metaheuristics", "Metaheuristic Framework", "A library of optimisation algorithms.", "Python"),

        Page(2024, "bachelor-thesis", "Bachelor thesis: robot arm control", "A model that learns robot arm actions from camera recordings.", "Python · PyTorch · RH20T"),
        Page(2024, "battleship", "Battleship expert system", "Team of three: a rule-based opponent with a graphical interface.", "CLIPS · Python"),
        Page(2024, "board-protocols", "Board communication protocols", "Master-slave and token-based protocols on a BIG8051 board.", "C · 8051"),

        Page(2023, "face-blur", "Face detection and blurring", "Finds and blurs faces in images and live video.", "MATLAB"),
        Page(2023, "pedometer", "Pedometer app", "A step counter for Android. Team project, I was team leader.", "Java · Android"),

        Page(2022, "fiicode-2022", "FiiCode 2022", "Team of three at a web contest: a platform for citizens and town halls. Back online as a demo.", "React · Cloudflare D1"),
        Page(2022, "it-marathon", "IT Marathon", "Team of two: a social media front end with a mock API, built on an open-source project.", "Vue"),

        Page(2021, "best-training-weekend", "BEST Training Weekend", "Website for an educational event of LOCAL BEST Group Iași. Back online.", "HTML · CSS"),
    ];

    private static HistoryEntry Page(int year, string slug, string title, string line, string tech)
    {
        var card = ProjectCatalog.Find(slug)
            ?? throw new InvalidOperationException($"Timeline names unknown project '{slug}'.");
        return new(year, title, line, tech, $"projects/{slug}/", card);
    }

}

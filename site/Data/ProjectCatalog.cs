namespace Portfolio.Data;

public sealed record Project(
    string Slug,
    string Title,
    string Kind,
    string Year,
    int StartYear,
    string Summary,
    string[] Stack,
    string Repo,
    int Hue,
    bool InProgress = false,
    string Demo = "");

// The entries up to 2025 mirror the Projects section of resume.tex in the repo root.
// Older ones are on the site only.
// Newest first, by the date each project started. The home page shows the first three.
public static class ProjectCatalog
{
    public static readonly Project[] All =
    [
        new("agentos", "AgentOS: Agentic Compliance Checking", "Learning project", "2026", 2026,
            "A LangGraph pipeline of planner, retriever, verifier and judge agents that checks requirements against documents. Each finding cites its source spans.",
            ["Python", "LangGraph", "FastAPI", "GraphRAG", "Docker"],
            "https://github.com/CatalinButacu/AgentOS", 120),
        new("text2motion", "Real-Time Generative Motion Modeling on SMPL-X", "MSc dissertation", "2026", 2026,
            "A grouped-residual FSQ tokenizer and a token-autoregressive S6/Mamba generator for bounded-memory streaming.",
            ["Python", "SMPL-X", "Grouped FSQ", "S6/Mamba", "CLIP"],
            "https://github.com/CatalinButacu/GenAI-Text2Motion", 300, InProgress: true),
        new("smart-firewall", "IDS/IPS Smart Firewall", "University team project", "2026", 2026,
            "My part: a DBSCAN module that clusters live traffic payloads into Snort rules, reducing ML inference load. The team system adds a CNN threat classifier and an RL adversarial agent.",
            ["Python", "DBSCAN", "Snort", "CNN", "Reinforcement Learning", "Ubuntu Server", "Kali Linux"],
            "https://github.com/CatalinButacu/IDS-CyberSentinel", 25),
        new("hand-gesture", "Hand Gesture Recognition on NXP i.MX", "University team project", "2025", 2025,
            "My part: set up the NXP i.MX board and ran YOLOv5n live on both the CPU and the NPU. A teammate trained the gesture model on HaGRID.",
            ["YOLOv5n", "NXP i.MX", "NPU", "TFLite INT8", "HaGRID"],
            "https://github.com/TUIASI-AC-CTI/edge-computing-applications-benexus/", 160),
        new("med-assist", "Med Assist — Romanian Pharmacy AI Assistant", "RAG application", "2025–2026", 2025,
            "Full-stack RAG chatbot over the official Romanian ANMDM drug registry (7,555 entries) with hybrid retrieval.",
            ["React", "TypeScript", "FastAPI", "Postgres", "FAISS", "BM25", "Gemini", "Auth0", "Docker", "Terraform", "pytest"],
            "https://github.com/CatalinButacu/General-Medical-Assistant", 215),
        new("brain-age", "fMRI Brain-Age Prediction", "Competition", "2025", 2025,
            "Gender-stratified ElasticNet pipeline on ~20k fMRI features; 8th place in the WiDS Datathon 2025 University Edition.",
            ["ElasticNet", "SelectKBest", "fMRI"],
            "https://github.com/CatalinButacu/WiDS-Datathon2025-University", 340),
        new("metaheuristics", "Metaheuristic Framework", "Library", "2025", 2025,
            "Python library of genetic algorithms, differential evolution and random search, benchmarked on standard test functions.",
            ["Python", "Genetic Algorithms", "Differential Evolution", "Random Search"],
            "https://github.com/CatalinButacu/OCS_FRAMEWORK", 75),
        new("fiicode-2022", "FiiCode 2022", "Competition", "2022", 2022,
            "Team of three at a web contest: a platform for citizens and town halls. Back online as a demo.",
            ["React", "Cloudflare D1"],
            "https://github.com/CatalinButacu/FiiCode2022", 169,
            Demo: "https://town-square.butacu-catalin.workers.dev/"),
        new("best-training-weekend", "BEST Training Weekend", "Website", "2021", 2021,
            "Website for an educational event of LOCAL BEST Group Iași. Back online.",
            ["HTML", "CSS"],
            "https://github.com/CatalinButacu/BTW_Apr2021", 101,
            Demo: "https://catalinbutacu.github.io/BTW_Apr2021/"),
    ];

    public static Project? Find(string slug) => All.FirstOrDefault(project => project.Slug == slug);
}

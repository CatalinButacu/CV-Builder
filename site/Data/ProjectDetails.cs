namespace Portfolio.Data;

public sealed record ProjectSection(string Heading, string[] Points);

public sealed record ProjectDetail(string Intro, ProjectSection[] Sections);

// Long-form write-ups for the project pages, keyed by Project.Slug.
// Mirrors the Projects section of resume.tex in the repo root. The write-ups of
// projects from before 2025 are on the site only.
public static class ProjectDetails
{
    private static readonly Dictionary<string, ProjectDetail> BySlug = new()
    {
        ["text2motion"] = new(
            "A real-time generative human motion modeling pipeline on SMPL-X, built as my MSc dissertation.",
            [
                new("Core contributions",
                [
                    "A grouped-residual FSQ tokenizer that reconstructs motion better than a matched residual VQ in all six tested sizes.",
                    "A token-autoregressive S6/Mamba generator for bounded-memory streaming.",
                ]),
                new("How it is built",
                [
                    "Modular Python training and inference stack.",
                    "Differentiable soft-decode losses.",
                    "CLIP text encoder, with only its last layer trained.",
                    "Live SMPL-X visualization.",
                ]),
            ]),
        ["fiicode-2022"] = new(
            "A platform where citizens report problems to their town hall. We started it at FiiCode 2022, Web and Mobile round: Catalin, Paul and Radu. Then we forgot about it. It is not an official service of any town hall.",
            [
                new("In the online demo",
                [
                    "Anyone can post, vote, comment and report, with no sign up.",
                    "Posts can be saved as favourites and sorted by votes or date.",
                    "A town hall panel shows the demo town, where a visitor can change the status of a post.",
                    "Accounts are anonymous, links are refused and everything visitors write is removed every night.",
                ]),
                new("How it is built",
                [
                    "React and Vite for the pages.",
                    "One Cloudflare Worker for the API and Cloudflare D1 for the data.",
                    "The site turns read-only before it reaches the limits of the free plan.",
                ]),
            ]),
        ["best-training-weekend"] = new(
            "The website of BEST Training Weekend, an educational event for students in Iași with free mentoring, training sessions and workshops. I was the IT responsible for the event.",
            [
                new("My role",
                [
                    "Developed and maintained the event website with HTML, CSS and JavaScript.",
                    "Worked with the design and marketing responsibles on content, branding and technical setup.",
                ]),
            ]),
        ["epassword-manager"] = new(
            "An open-source password manager that I am building. It is in progress.",
            [
                new("How it is built",
                [
                    "A C++ core with Qt screens, built with CMake.",
                    "Separate modules for the vault, encryption, password health, sync and updates.",
                    "Windows first, with Android planned.",
                ]),
            ]),
        ["web-workshop"] = new(
            "Materials and starter kits for a BEST Iași workshop on building a first website.",
            [
                new("Starter kits",
                [
                    "A blank kit to start a site from zero.",
                    "A broken page with problems to find with Lighthouse.",
                    "A finished reference page to compare with.",
                ]),
            ]),
        ["evacuation-routes"] = new(
            "A university team project: several agents learn evacuation routes while hazards spread.",
            [
                new("How it works",
                [
                    "Dyna-Q: Q-learning plus planning with a learned model of the environment.",
                    "A custom grid environment with obstacles and exits.",
                    "Flood, fire, earthquake and tornado hazards.",
                ]),
            ]),
        ["ant-colony"] = new(
            "A simulation of ants that search for food on a graph and follow pheromone trails.",
            [
                new("What can be changed",
                [
                    "The number of places and ants.",
                    "How fast the pheromone trails fade and how often ants follow them.",
                    "Where the food is placed, with benchmark runs to compare the settings.",
                ]),
            ]),
        ["zenith"] = new(
            "A personal project: a map of commute times, to help choose a home.",
            [
                new("What it does",
                [
                    "Takes up to three places you travel to, such as work or school.",
                    "Draws travel time zones on the map for walking, cycling and public transport.",
                    "Shows time estimates for the point under the pointer.",
                ]),
            ]),
        ["gamification-tool"] = new(
            "An internal gamification tool for BEST Iași, an NGO. In the summer of 2025 I mentored the 4 students who built it.",
            [
                new("The tool",
                [
                    "A web application in React and TypeScript, with Firebase for the data.",
                    "A page for each department, with a leaderboard and a list of tasks.",
                ]),
            ]),
        ["bachelor-thesis"] = new(
            "My BSc thesis: a model that learns robot arm actions from camera recordings.",
            [
                new("How it works",
                [
                    "An Action Chunking Transformer policy, adapted from its open-source code.",
                    "Trained on recordings from the RH20T dataset, in PyTorch.",
                ]),
            ]),
        ["battleship"] = new(
            "A university team project, team of three: a Battleship game against a rule-based opponent.",
            [
                new("How it works",
                [
                    "The opponent is a set of CLIPS rules.",
                    "After a hit it searches the neighbouring squares, then follows the line of the ship.",
                    "A graphical interface in Python.",
                ]),
            ]),
        ["board-protocols"] = new(
            "A course project: communication between BIG8051 boards, written in C.",
            [
                new("Protocols",
                [
                    "Master-slave: one board asks the others in turn.",
                    "Token passing: the board that holds the token may send.",
                    "Messages in ASCII hex or binary, over RS232 or RS485.",
                ]),
            ]),
        ["face-blur"] = new(
            "A course project: a MATLAB application that finds faces and blurs them, to protect privacy.",
            [
                new("What it does",
                [
                    "Works on an image file or on live video from a camera.",
                    "Finds faces with a cascade detector from the Computer Vision Toolbox.",
                    "Blurs a square or a circle, with an adjustable strength.",
                ]),
            ]),
        ["pedometer"] = new(
            "An Android step counter built by a university team. I was the team leader.",
            [
                new("In the app",
                [
                    "Detects steps with the motion sensor of the phone, in a background service.",
                    "Works out the distance and the calories.",
                    "User profiles and challenges.",
                ]),
            ]),
        ["it-marathon"] = new(
            "A social media front end built by a team of two in 2022. It is built on the open-source social-media-frontend project by eevan7a9, and it uses a mock API.",
            [
                new("In the app",
                [
                    "View posts, comments and user profiles.",
                    "Register and sign in.",
                    "Write, edit and delete posts and comments, and star posts.",
                ]),
            ]),
        ["smart-firewall"] = new(
            "A university team project: a firewall against SQL injection, tested with an Ubuntu Server defence machine and a Kali Linux attacker. I built the module that turns live traffic into Snort rules.",
            [
                new("My contribution",
                [
                    "A DBSCAN clustering module that analyzes runtime payloads to auto-generate Snort rules, reducing ML inference load.",
                    "System architecture.",
                    "Snort rule configuration.",
                ]),
                new("Team system",
                [
                    "A CNN threat classifier.",
                    "An RL adversarial agent.",
                ]),
            ]),
        ["hand-gesture"] = new(
            "A university team project: hand gesture recognition with YOLOv5n on an NXP i.MX board. I set up the board and ran the model live.",
            [
                new("My contribution",
                [
                    "Set up the NXP i.MX board for model inference.",
                    "Ran YOLOv5n live on both the CPU and the NPU.",
                ]),
                new("Team work",
                [
                    "Training on a subset of the HaGRID dataset, with TFLite INT8 quantisation.",
                    "ReLU in place of SiLU, so that the whole model runs on the NPU.",
                ]),
            ]),
        ["agentos"] = new(
            "A solo learning project, built while preparing for the Microsoft Agentic AI Business Solutions Architect certification. Agents check requirements against source documents, and every finding stays traceable.",
            [
                new("How it works",
                [
                    "A LangGraph pipeline: planner, retriever, verifier and an independent judge agent.",
                    "Every finding cites the exact source spans. Findings below a groundedness threshold go to a human.",
                    "Graph-based retrieval: lexical and semantic seeds, then each seed's parent section, under a token budget.",
                    "Spans encrypted at rest, with role- and tenant-based access checks on every read.",
                ]),
                new("Measured",
                [
                    "On the sample documents, graph-based retrieval used 55% fewer evidence tokens than full-context input (189 against 418), with the same verdicts.",
                ]),
                new("Delivery",
                [
                    "FastAPI service with API-key authentication.",
                    "Docker image. 67 unit tests run in CI on every push.",
                    "Runs fully offline and deterministic.",
                ]),
            ]),
        ["med-assist"] = new(
            "A full-stack RAG chatbot over the Romanian official ANMDM drug registry, covering 7,555 entries.",
            [
                new("Hybrid retrieval feeding Google Gemini",
                [
                    "FAISS dense embeddings.",
                    "BM25 sparse search.",
                    "A cross-encoder reranker.",
                ]),
                new("Grounding and safety",
                [
                    "Prompt templates and evaluation checks that keep answers tied to registry data.",
                    "Fixed rules send emergencies to 112. The language model cannot override them.",
                ]),
                new("Stack",
                [
                    "React + TypeScript frontend.",
                    "Async FastAPI + Pydantic service over Postgres.",
                    "Auth0 JWT authentication.",
                    "Docker, and a Terraform recipe for Oracle Cloud.",
                    "pytest suite that runs against an in-memory database.",
                ]),
            ]),
        ["metaheuristics"] = new(
            "A Python library of metaheuristic optimisation solvers.",
            [
                new("Solvers",
                [
                    "Canonical Genetic Algorithm.",
                    "Real-Valued Genetic Algorithm.",
                    "Differential Evolution.",
                    "Random Search.",
                ]),
                new("Benchmarking",
                [
                    "Each solver is benchmarked on standard mathematical test functions.",
                    "Automated CSV reporting and convergence visualisation.",
                ]),
            ]),
        ["brain-age"] = new(
            "A competition ML pipeline predicting biological brain age from roughly 20k fMRI neuroimaging connectivity features.",
            [
                new("Approach",
                [
                    "Gender-stratified ElasticNet model.",
                    "Feature selection with SelectKBest.",
                ]),
                new("Result",
                [
                    "8th place, as a team of two, in the WiDS Datathon 2025 University Edition.",
                ]),
            ]),
    };

    public static ProjectDetail? For(string slug) => BySlug.GetValueOrDefault(slug);
}

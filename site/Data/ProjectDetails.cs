namespace Portfolio.Data;

public sealed record ProjectSection(string Heading, string[] Points);

public sealed record ProjectDetail(string Intro, ProjectSection[] Sections);

// Long-form write-ups for the project pages, keyed by Project.Slug.
// Mirrors the Projects section of resume.tex in the repo root.
public static class ProjectDetails
{
    private static readonly Dictionary<string, ProjectDetail> BySlug = new()
    {
        ["text2motion"] = new(
            "A real-time generative human motion modeling pipeline on SMPL-X, built as my MSc dissertation.",
            [
                new("Core contributions",
                [
                    "A Residual-FSQ tokenizer that outperforms MoMask.",
                    "A token-autoregressive S6/Mamba generator for bounded-memory streaming.",
                ]),
                new("How it is built",
                [
                    "Modular Python training and inference stack.",
                    "Differentiable soft-decode losses.",
                    "GloVe text encoding.",
                    "Live SMPL-X visualization.",
                ]),
            ]),
        ["smart-firewall"] = new(
            "A university team project: an intelligent firewall deployed on Ubuntu Server and Kali Linux. I built the module that turns live traffic into Snort rules.",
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
                    "CLAHE contrast preprocessing and temporal smoothing across frames to reduce false positives.",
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
                    "Prompt templates, evaluation checks and a tool-routing safety layer that ground recommendations in verified data.",
                ]),
                new("Stack",
                [
                    "React + TypeScript frontend.",
                    "Async FastAPI + Pydantic service over Postgres.",
                    "Auth0 JWT authentication.",
                    "Docker, with Terraform-managed cloud infrastructure.",
                    "pytest with mocked LLM and database layers.",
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
                    "Spectral feature selection.",
                ]),
                new("Result",
                [
                    "Ranked 8th nationally at the WiDS Datathon 2025 University Edition.",
                ]),
            ]),
    };

    public static ProjectDetail? For(string slug) => BySlug.GetValueOrDefault(slug);
}

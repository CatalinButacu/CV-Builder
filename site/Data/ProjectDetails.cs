namespace Portfolio.Data;

// A section is one paragraph of a post, or a list of points.
public sealed record ProjectSection(string Heading, string[] Points)
{
    public string Text { get; init; } = "";

    public ProjectSection(string heading, string text) : this(heading, []) => Text = text;
}

public sealed record ProjectDetail(string Intro, ProjectSection[] Sections, string Hook = "");

// Write-ups for the project pages, keyed by Project.Slug. One with a Hook is a short
// post: how we thought, the biggest challenge, what we learned. Each post rests on a
// commit or a report. Never make up a challenge or a lesson.
public static class ProjectDetails
{
    private static readonly Dictionary<string, ProjectDetail> BySlug = new()
    {
        ["text2motion"] = new(
            "For my MSc I turn text into human motion, in real time.",
            [
                new("How I thought about it", "Generate the motion token by token and decode it as a stream, so memory stays bounded."),
                new("The biggest challenge", "The decoder needs some context: tokens before, and sometimes tokens after. One function returned these two numbers in the wrong order. My causal model got 0 past tokens and 8 future ones. The live frames did not match the full decode, and the stream waited 0.8 s for a future it did not need."),
                new("Why it stayed hidden", "The quality metrics decode the whole sequence. They never ran the streaming path."),
                new("The fix", "Correct the order and add a test that fails on the old one. The stream now matches the full decode."),
                new("What I learned", "Test the path that the user runs, not only the path that the metrics run."),
            ],
            "My model scored well offline. Live, it was wrong."),
        ["fiicode-2022"] = new(
            "We started this at FiiCode 2022: Catalin, Paul and Radu. It is a demo, not an official service of any town hall.",
            [
                new("How I thought about it", "A visitor must be able to try it at once, with no sign up and no personal data."),
                new("The biggest challenge", "To put it back online, it had to stay open to everyone, stay on a free plan and be hard to abuse."),
                new("The fix", "Anonymous accounts, no links, removal after three reports, a reset every night and a read-only mode before the free limits."),
                new("What I learned", "Decide what a visitor cannot do before you open the door."),
            ],
            "A public site where anyone can write is a risk."),
        ["best-training-weekend"] = new(
            "The website of an educational event for students in Iași. I was the IT responsible.",
            [
                new("How I thought about it", "A simple static website that presents the event, the programme and the partners."),
                new("The biggest challenge", "To put it back online: some files were gone and some links led nowhere."),
                new("The fix", "Restore the files, load every file from the site itself and point the dead links to bestis.ro."),
                new("What I learned", "Keep every file with the site. What you borrow by link can disappear."),
            ],
            "Years later, the site was missing pieces."),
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
            "A simulation of ants that search for food on a graph.",
            [
                new("How I thought about it", "Draw the graph at every step, so the pheromone trails can be watched as they form."),
                new("The biggest challenge", "The program had a memory leak: every new chart stayed open after it was shown."),
                new("The fix", "Close each figure after it is drawn."),
                new("What I learned", "What you create inside a loop, you must also close."),
            ],
            "Each redraw left one more chart in memory."),
        ["zenith"] = new(
            "A map of travel times, to help choose a home.",
            [
                new("How I thought about it", "Show on the map how far you can get from the places you visit, and redraw when you change them."),
                new("The biggest challenge", "I found this when I repaired the project. Each change asks a routing service for new zones. A late reply for the old settings could arrive last and win."),
                new("The fix", "Cancel the older requests when something changes, and leave a failed zone empty instead of showing the old one."),
                new("What I learned", "Answers from a network do not arrive in the order of the questions."),
            ],
            "An old answer could replace a new one."),
        ["gamification-tool"] = new(
            "In the summer of 2025 I mentored the 4 students who built this internal tool for BEST Iași.",
            [
                new("How I thought about it", "Load each page only when someone opens it, so the first load stays small."),
                new("The biggest challenge", "After a new deploy, a tab that was already open asked for a page file that no longer existed."),
                new("The fix", "Reload once when a file is missing, and at most once in 10 seconds, so a broken deploy cannot loop."),
                new("What I learned", "A release does not end on the server. People still have the old version open."),
            ],
            "We deployed, and open tabs broke."),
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
            "A course team project: communication between BIG8051 boards, in C.",
            [
                new("How we thought about it", "Build two ways to share one line: a master that asks each board in turn, and a token that gives the right to send."),
                new("The biggest challenge", "Messages arrived incomplete because data was stored wrongly. Later the master seemed to receive nothing, but we had only commented out the line that shows the message."),
                new("What we learned", "Check how you observe a system before you change the system."),
            ],
            "The master board looked deaf. It was not."),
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
                new("How we thought about it", "Keep the sensor code, the stored data and the screens in separate parts."),
                new("The biggest challenge", "Keeping everyone's work fitting together."),
                new("The fix", "Bring work into the shared branch often, even a task that was only partly done, so that others could start on theirs."),
                new("What we learned", "Join the work early. Many small merges are easier than one large one."),
            ],
            "Seven weeks, one app, several people in the same code."),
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
            "A solo learning project: agents check requirements against documents and cite their sources.",
            [
                new("How I thought about it", "One agent verifies each claim and a separate judge can overrule it. Every finding points to the exact text that supports it."),
                new("The biggest challenge", "A claim could pass because its words matched, even when the limit or the unit was wrong."),
                new("The fix", "Compare the numbers and units themselves, and send partial matches and exceptions to a person."),
                new("What I learned", "A score on the set you tune is not proof. False approvals fell to 0 on that set, but only from 8 of 11 to 5 of 11 on claims I had held back."),
            ],
            "My checker approved 29 of 38 false claims."),
        ["med-assist"] = new(
            "A search assistant over the Romanian ANMDM drug registry, with 7,555 entries.",
            [
                new("How I thought about it", "Answers must stay tied to the registry, and the checks must pass before a change goes in."),
                new("The biggest challenge", "A rule in .gitignore for Python folders named lib/ also matched src/lib/ in the front end. Two new files were silently left out. The build worked locally only because the files were on my disk."),
                new("The fix", "Limit the rule to the top folder, then add the two files."),
                new("What I learned", "Passing on my machine says nothing about what is in the repository. Check a clean copy."),
            ],
            "Every check passed on my machine. Two files were not in the repository."),
        ["metaheuristics"] = new(
            "A Python library to compare optimisation algorithms on test functions.",
            [
                new("How I thought about it", "A random search should adapt its step size: wide while it explores, narrow when it is close."),
                new("The biggest challenge", "One version did not converge. Its update multiplied the step by a number that was never below 1."),
                new("The fix", "Base the update on the spread of the values, so that the step can also shrink."),
                new("What I learned", "Check which directions an update can move, and print the values while it runs."),
            ],
            "My search could only take bigger steps."),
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

namespace Portfolio.Data;

// A small line drawing for each project that has no picture yet, keyed by Project.Slug. No text in a drawing,
// so nothing can be cut. Class "hi" marks the one highlighted part.
public static class ProjectArt
{
    private static readonly Dictionary<string, string> BySlug = new()
    {
        ["epassword-manager"] = """<rect x="50" y="44" width="50" height="38" rx="6"/><path d="M60 44V32a15 15 0 0 1 30 0v12"/><circle class="hi" cx="75" cy="60" r="4"/><path class="hi" d="M75 64v8"/><circle cx="130" cy="50" r="12"/><path d="M142 50h28m-10 0v10m10-10v10"/>""",
        ["agentos"] = """<path d="M40 30 70 50 40 72M70 50h34"/><circle cx="40" cy="30" r="7"/><circle cx="40" cy="72" r="7"/><circle cx="70" cy="50" r="7"/><rect x="104" y="20" width="52" height="62" rx="5"/><path d="M114 34h32M114 46h32M114 58h16"/><path class="hi" d="m124 70 8 8 20-22"/>""",
        ["smart-firewall"] = """<path d="M40 30h56M40 46h56M40 62h56M40 78h56M40 30v48M96 30v48M68 30v16M54 46v16M82 46v16M68 62v16"/><path class="hi" d="M136 24l28 10v18c0 16-12 26-28 32-16-6-28-16-28-32V34z"/><path class="hi" d="m124 52 9 9 16-17"/>""",
        ["hand-gesture"] = """<path d="M58 14h-10v10m94-10h10v10M58 88h-10V78m94 10h10V78"/><path class="hi" d="M100 80 76 62 66 46m34 34L84 48l-4-22m20 54-2-38 2-26m0 64 14-36 6-24m-20 60 28-22 10-14"/><g><circle cx="100" cy="80" r="3"/><circle cx="66" cy="46" r="3"/><circle cx="80" cy="26" r="3"/><circle cx="100" cy="16" r="3"/><circle cx="120" cy="20" r="3"/><circle cx="138" cy="44" r="3"/></g>""",
        ["zenith"] = """<circle cx="100" cy="56" r="40" opacity=".35"/><circle cx="100" cy="56" r="27" opacity=".6"/><circle cx="100" cy="56" r="14"/><path class="hi" d="M100 56c-9-11-14-18-14-25a14 14 0 0 1 28 0c0 7-5 14-14 25z"/><circle class="hi" cx="100" cy="31" r="4"/>""",
        ["bachelor-thesis"] = """<path d="M44 86h44M66 86V72"/><path d="m66 66 18-34 42 8"/><circle cx="66" cy="66" r="7"/><circle cx="84" cy="32" r="6"/><circle cx="126" cy="40" r="5"/><path class="hi" d="M126 45v13m-10 0h20m-20 0v12m20-12v12"/><rect x="112" y="74" width="28" height="12" rx="2"/>""",
    };

    public static string For(string slug) => BySlug.TryGetValue(slug, out var shapes)
        ? $"""<svg viewBox="0 0 200 100" preserveAspectRatio="xMidYMid meet" focusable="false">{shapes}</svg>"""
        : throw new InvalidOperationException($"Project '{slug}' has no drawing in ProjectArt.");
}

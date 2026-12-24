namespace Portfolio.Data;

// One small line drawing per project, keyed by Project.Slug. No text in a drawing,
// so nothing can be cut. Class "hi" marks the one highlighted part.
public static class ProjectArt
{
    private static readonly Dictionary<string, string> BySlug = new()
    {
        ["epassword-manager"] = """<rect x="50" y="44" width="50" height="38" rx="6"/><path d="M60 44V32a15 15 0 0 1 30 0v12"/><circle class="hi" cx="75" cy="60" r="4"/><path class="hi" d="M75 64v8"/><circle cx="130" cy="50" r="12"/><path d="M142 50h28m-10 0v10m10-10v10"/>""",
        ["agentos"] = """<path d="M40 30 70 50 40 72M70 50h34"/><circle cx="40" cy="30" r="7"/><circle cx="40" cy="72" r="7"/><circle cx="70" cy="50" r="7"/><rect x="104" y="20" width="52" height="62" rx="5"/><path d="M114 34h32M114 46h32M114 58h16"/><path class="hi" d="m124 70 8 8 20-22"/>""",
        ["web-workshop"] = """<rect x="46" y="18" width="108" height="66" rx="6"/><path d="M46 34h108"/><circle cx="55" cy="26" r="2"/><circle cx="64" cy="26" r="2"/><path class="hi" d="m84 48-14 11 14 11m32-22 14 11-14 11m-10-26-12 30"/>""",
        ["text2motion"] = """<circle cx="48" cy="28" r="7"/><path d="M48 35v24m-12-16 12 2 12-2M48 59l-8 22m8-22 8 22"/><circle cx="100" cy="24" r="7"/><path d="M100 31v24m-16-12 16-4 16-6M100 55l-16 20m16-20 14 14-2 12"/><g class="hi"><circle cx="154" cy="20" r="7"/><path d="M154 27v24m-18-16 18-2 14-14M154 51l-18 12m18-12 16 16 4 14"/></g><path d="M30 90h142"/>""",
        ["smart-firewall"] = """<path d="M40 30h56M40 46h56M40 62h56M40 78h56M40 30v48M96 30v48M68 30v16M54 46v16M82 46v16M68 62v16"/><path class="hi" d="M136 24l28 10v18c0 16-12 26-28 32-16-6-28-16-28-32V34z"/><path class="hi" d="m124 52 9 9 16-17"/>""",
        ["evacuation-routes"] = """<path d="M50 14v72M70 14v72M90 14v72M110 14v72M130 14v72M150 14v72M50 14h100M50 32h100M50 50h100M50 68h100M50 86h100" opacity=".4"/><path class="hi" d="M60 77h20V59h40V41h20V23h22m-8-6 8 6-8 6"/><path d="M100 30c6 6 6 12 0 14-6-2-6-6-3-9 1 3 2 3 3 3z"/>""",
        ["hand-gesture"] = """<path d="M58 14h-10v10m94-10h10v10M58 88h-10V78m94 10h10V78"/><path class="hi" d="M100 80 76 62 66 46m34 34L84 48l-4-22m20 54-2-38 2-26m0 64 14-36 6-24m-20 60 28-22 10-14"/><g><circle cx="100" cy="80" r="3"/><circle cx="66" cy="46" r="3"/><circle cx="80" cy="26" r="3"/><circle cx="100" cy="16" r="3"/><circle cx="120" cy="20" r="3"/><circle cx="138" cy="44" r="3"/></g>""",
        ["ant-colony"] = """<path d="M40 70 70 30 120 26M40 70l52 8 40-16M70 30l22 48M120 26l12 36 30-26M120 26l42 10" opacity=".55"/><path class="hi" stroke-dasharray="6 6" d="M40 70 92 78l40-16 30-26"/><circle cx="40" cy="70" r="9"/><circle cx="70" cy="30" r="5"/><circle cx="92" cy="78" r="5"/><circle cx="120" cy="26" r="5"/><circle cx="132" cy="62" r="5"/><circle class="hi" cx="162" cy="36" r="8"/>""",
        ["med-assist"] = """<g transform="rotate(-35 70 52)"><rect x="40" y="40" width="60" height="24" rx="12"/><path d="M70 40v24"/></g><circle class="hi" cx="128" cy="46" r="22"/><path class="hi" d="m144 62 18 18"/><path d="M128 36v20m-10-10h20"/>""",
        ["zenith"] = """<circle cx="100" cy="56" r="40" opacity=".35"/><circle cx="100" cy="56" r="27" opacity=".6"/><circle cx="100" cy="56" r="14"/><path class="hi" d="M100 56c-9-11-14-18-14-25a14 14 0 0 1 28 0c0 7-5 14-14 25z"/><circle class="hi" cx="100" cy="31" r="4"/>""",
        ["gamification-tool"] = """<path d="M42 84V58h34v26M76 84V40h48v44M124 84V66h34v18M34 84h132"/><path class="hi" d="m100 8 5 10 11 2-8 8 2 11-10-5-10 5 2-11-8-8 11-2z"/>""",
        ["brain-age"] = """<path d="M98 24c-8-10-28-8-30 6-14 0-20 18-8 26-8 12 6 28 20 22 4 8 14 8 18 2zM102 24c8-10 28-8 30 6 14 0 20 18 8 26 8 12-6 28-20 22-4 8-14 8-18 2z"/><path d="M76 40c10 0 12 8 6 12m42-12c-10 0-12 8-6 12"/><path class="hi" d="M62 62h18l6-10 8 20 8-26 8 16h28"/>""",
        ["metaheuristics"] = """<g opacity=".55"><ellipse cx="128" cy="56" rx="54" ry="34"/><ellipse cx="128" cy="56" rx="36" ry="22"/><ellipse cx="128" cy="56" rx="18" ry="11"/></g><path class="hi" d="m34 18 30 46 22-30 20 36 22-14"/><circle cx="34" cy="18" r="3"/><circle cx="64" cy="64" r="3"/><circle cx="86" cy="34" r="3"/><circle cx="106" cy="70" r="3"/><circle class="hi" cx="128" cy="56" r="5"/>""",
        ["bachelor-thesis"] = """<path d="M44 86h44M66 86V72"/><path d="m66 66 18-34 42 8"/><circle cx="66" cy="66" r="7"/><circle cx="84" cy="32" r="6"/><circle cx="126" cy="40" r="5"/><path class="hi" d="M126 45v13m-10 0h20m-20 0v12m20-12v12"/><rect x="112" y="74" width="28" height="12" rx="2"/>""",
        ["battleship"] = """<path d="M52 12v80M72 12v80M92 12v80M112 12v80M132 12v80M152 12v80M52 12h100M52 32h100M52 52h100M52 72h100M52 92h100" opacity=".4"/><rect x="76" y="36" width="52" height="12" rx="6"/><path class="hi" d="m96 38 8 8m0-8-8 8M136 58l12 12m0-12-12 12"/><circle cx="62" cy="82" r="4"/><circle cx="82" cy="22" r="4"/>""",
        ["board-protocols"] = """<path d="M100 20c60 0 60 64 0 64s-60-64 0-64z"/><g><rect x="84" y="10" width="32" height="20" rx="3"/><rect x="39" y="42" width="32" height="20" rx="3"/><rect x="129" y="42" width="32" height="20" rx="3"/><rect x="84" y="74" width="32" height="20" rx="3"/></g><circle class="hi" cx="136" cy="29" r="7"/>""",
        ["face-blur"] = """<path d="M58 16H46v12m96-12h12v12M58 90H46V78m96 12h12V78"/><circle cx="100" cy="52" r="32"/><path d="M88 66q12 8 24 0"/><path class="hi" d="M78 34h44v22H78zM89 34v22m11-22v22m11-22v22M78 45h44"/>""",
        ["pedometer"] = """<g transform="rotate(-12 60 66)"><ellipse cx="60" cy="62" rx="10" ry="15"/><circle cx="60" cy="85" r="7"/></g><g transform="rotate(12 100 44)"><ellipse cx="100" cy="40" rx="10" ry="15"/><circle cx="100" cy="63" r="7"/></g><g class="hi" transform="rotate(-12 142 30)"><ellipse cx="142" cy="24" rx="10" ry="15"/><circle cx="142" cy="47" r="7"/></g>""",
        ["fiicode-2022"] = """<path d="M36 44 72 22l36 22M42 44h60M50 52v26m14-26v26m16-26v26m14-26v26M40 80h64M34 88h76"/><path class="hi" d="M122 24h44a6 6 0 0 1 6 6v24a6 6 0 0 1-6 6h-24l-14 12V60h-6a6 6 0 0 1-6-6V30a6 6 0 0 1 6-6z"/><path d="M130 37h30M130 47h18"/>""",
        ["it-marathon"] = """<rect x="50" y="14" width="100" height="74" rx="8"/><circle cx="68" cy="32" r="8"/><path d="M84 28h38M84 37h24M62 54h76M62 66h52"/><path class="hi" d="m136 62 4 8 9 1-6 6 2 9-9-4-8 4 1-9-6-6 9-1z"/>""",
        ["best-training-weekend"] = """<rect x="54" y="22" width="92" height="66" rx="7"/><path d="M54 40h92M74 14v16m52-16v16"/><g opacity=".6"><path d="M66 54h12m12 0h12m12 0h12M66 70h12m12 0h12"/></g><path class="hi" d="M110 62h26v18h-26zm5 9 6 5 10-10"/>""",
    };

    public static string For(string slug) => BySlug.TryGetValue(slug, out var shapes)
        ? $"""<svg viewBox="0 0 200 100" preserveAspectRatio="xMidYMid meet" focusable="false">{shapes}</svg>"""
        : throw new InvalidOperationException($"Project '{slug}' has no drawing in ProjectArt.");
}

# Writing style for the CV and the site

Scope: `resume.tex` and all visible text in `site/`. Every change follows these rules, whoever writes it.
Check: `python scripts/check_voice.py` runs in the pre-commit hook and in CI. It catches the banned words. The other rules need a human read.

## Voice

The text sounds like an experienced engineer describing their own work to another engineer.
Facts do the selling. The text does not sell.

## Rules

1. **Titles are real job titles.** Use the words a recruiter types into a search: "Software Engineer", "Machine Learning Engineer". No slogans, colons or lists of buzzwords in a title.
2. **Each claim names a fact.** A project, a tool, a number, a date or a result. If a sentence has no fact, delete it.
3. **Plain verbs, past tense for finished work.** "Built", "Ran", "Fixed", "Measured", "Led". Present tense only for current work.
4. **No claim beyond the evidence.** Write only what the repo, a certificate or a result proves. If the work was a team effort, say so and name your part.
5. **Short sentences.** One idea in each sentence. No chains of "and ... and".
6. **Numbers when known.** "7,555 entries", "8th nationally". Never invent or round up a number.
7. **The CV and the site say the same thing.** `site/Data/Profile.cs` and `site/Data/ProjectCatalog.cs` mirror `resume.tex`. Change both together.

## Banned words

The check rejects these. Use the replacement.

| Do not write                                                          | Write instead                          |
| --------------------------------------------------------------------- | -------------------------------------- |
| passionate, innovative, results-driven, detail-oriented, self-starter | Nothing. Show it through the work.     |
| cutting-edge, state-of-the-art, world-class, best-in-class            | The technique or the benchmark result. |
| end-to-end                                                            | The stages you built.                  |
| leverage, leveraging                                                  | use                                    |
| production-grade                                                      | The test, the load or the users.       |
| seamless, synergy, game-changer, thought leader                       | Nothing.                               |
| spearheaded                                                           | led, started                           |
| "take / bring X to production"                                        | What you built and where it runs.      |

## Examples

| Before                                                                    | After                                                                |
| ------------------------------------------------------------------------- | -------------------------------------------------------------------- |
| C++ Software Engineer \| AI Models to Production: Inference, Edge & Cloud | Software Engineer \| C++ \| Machine Learning                         |
| I take AI models to production.                                           | Software engineer working in C++ and machine learning.               |
| Collaborative intelligent firewall system featuring a CNN ...             | University team project. I built a DBSCAN clustering module that ... |

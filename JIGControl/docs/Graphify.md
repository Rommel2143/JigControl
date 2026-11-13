# Graphify knowledge graph
Back: [[INDEX]]

Outputs in `graphify-out/`: `graph.html` (interactive), `graph.json`, `GRAPH_REPORT.md`. Code is AST-extracted (free); `docs/` is semantically extracted, so the graph links vault notes to the code they describe. Since 2026-11-13 the graph covers only the web app and the scanner (the old WinForms app was removed).

`.graphifyignore` excludes `bin/` and `obj/`.

```bash
graphify query "how does a JIG scan get saved?"
graphify path "StickerRequestDialog" "RequestStickerHandler"
graphify explain "ScanJigHandler"
graphify update .      # after code changes (code-only = no LLM cost)
graphify explain "JIGControl.Web/Features/Scan/ScanJig.cs::ScanJigHandler"   # use path::symbol when a name is ambiguous
```

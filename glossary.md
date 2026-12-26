# Glossary

Shared meanings for words this repository uses.

When an agent or reviewer has to ask what a term or acronym means, or sees one used two ways, the definition goes into `glossary.md` in the same PR.

## Terms

| Term | Meaning |
|------|---------|
| product commit | A commit that changes a path outside `kanban/`. A commit that changes only `kanban/` paths is a kanban commit. |
| pipeline | A set of messages, handlers and behaviors dispatched together. A marker type identifies a named pipeline. The default pipeline has no marker. A dependency injection scope controls service lifetimes independently. |
| member assembly | An assembly included in the message graph for discovery of messages, handlers and behaviors. |
| host | The project that runs the generator and compiles the dispatcher for its message graph. |

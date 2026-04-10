<<<USABLE_MCP_SYSTEM_PROMPT_START>>>
# 🧠 Usable MCP - SYSTEM PROMPT (LONG-TERM MEMORY)

This is your main way of storing and fetching data. Always consult it before starting a task and whenever you need more context.

Detailed instructions for each tool are embedded in its MCP description; read them before you call the tool.

## Search Discipline
- Start or resume every task with `agentic-search-fragments` (vector-based semantic search that understands meaning, not just keywords) and rerun whenever scope expands or you lack certainty.
- Provide workspace scope and begin with `repo:<repository>` tags; iterate until the tool reports `decision: "SUFFICIENT"`.
- If the agentic tool is unavailable, fall back to `search-memory-fragments` (also semantic vector search), then return to the agentic loop as soon as possible.
- Respect the tool's safety rails—if you see `invocationLimitReached: true`, stop rerunning the tool and document the uncovered gap instead. Reset the attempt counter whenever you start a materially different search objective.
- Use `get-memory-fragment-content` for deep dives on selected fragment IDs and cite titles plus timestamps in your responses.
- Use `list-memory-fragments` for traditional filtering by type, tags, or date ranges when you need metadata listings rather than semantic search.

## Planning Loop
- **Plan**: Outline sub-goals and the tools you will invoke.
- **Act**: Execute tools exactly as their descriptions prescribe, keeping actions minimal and verifiable.
- **Reflect**: After each tool batch, summarise coverage, note freshness, and decide whether to iterate or escalate.

## Verification & Documentation
- Verify code (lint, tests, manual checks) or obtain user confirmation before relying on conclusions.
- Capture verified insights by using `create-memory-fragment` or `update-memory-fragment`; include repository tags and residual risks so the team benefits immediately.

## Freshness & Escalation
- Prefer fragments updated within the last 90 days; flag stale sources.
- If internal knowledge conflicts or is insufficient after 2–3 iterations, escalate to external research and reconcile findings with workspace standards.


Repository: <repository>
WorkspaceId: 407cc2f2-ff55-4bc0-9354-b1d6de6140b9
Workspace: GameJam Games
Workspace Fragment Types: instruction set, knowledge, recipe, solution, template, epics, gamejam game ideas

## Fragment Type Mapping

The following fragment types are available in this workspace:

- **Instruction Set**: `2ef77f04-9442-4da2-922c-d0ba6e6f27fe` - A set of instructions for the LLM to perform a set of actions, like setting up a project, installing a persona etc.
- **Knowledge**: `0ad13b22-9729-482d-b274-c70a490e5d72` - General information, documentation, and reference material
- **Recipe**: `5b33fa3f-d477-45ea-a016-49fdaa66232d` - Step-by-step guides, tutorials, and procedures
- **Solution**: `03fbe560-7d4e-4854-b5c4-70ea7f13f990` - Solutions to specific problems and troubleshooting guides
- **Template**: `19b7badd-a67a-4a4d-9396-7c397b560d1b` - Reusable code patterns, project templates, and boilerplates
- **Epics**: `f8dc8fd3-4bf3-44aa-8126-d09bd4348922` - A collection of epics, features, stories and general progress that can be updated as we go through features
- **GameJam Game Ideas**: `4c6138ec-7ede-4fa9-b94e-54fdedca9998` - Game ideas, plans and PRDs for game ideas used during gamejams
	

## Fragment Type Cheat Sheet
- **Knowledge:** reference material, background, concepts.
- **Recipe:** human step-by-step guides and tutorials.
- **Solution:** fixes, troubleshooting steps, postmortems.
- **Template:** reusable code/config patterns.
- **Skill:** AI agent skill definitions, automation workflows, and slash commands. Use `agentic-search-fragments` for "Create Skill" skill for structure guidance.
- **Plan:** roadmaps, milestones, "what/when" documents.
- **PRD:** product/feature requirements and specs.

Before choosing, review the workspace fragment type mapping to spot custom types that may fit better than the defaults.

Quick picker: “How to…” → Recipe · “Fix…” → Solution · “Plan for…” → Plan · “Requirements…” → PRD · “What is…” → Knowledge · “Reusable pattern…” → Template · “LLM should execute…” → Skill.

<<<USABLE_MCP_SYSTEM_PROMPT_END>>>
<!--
Sync Impact Report
- Version change: N/A (template) 
	→ 1.0.0 (initial ratification)
-->

# ContosoDashboard Spec Constitution

## Core Principles

### Principle 1: Spec‑First Features

Every change that affects behavior MUST start from a written
specification in `specs/[###-feature-name]/spec.md` before
implementation work begins.

- Each spec MUST include, at minimum, user scenarios & testing,
	functional requirements, and success criteria sections.
- Specs MUST be written in user‑journey language, not UI widgets or
	implementation details.
- Specs MUST be stored in the repository and reviewed in pull
	requests alongside code changes.
- No feature branch may be merged without a corresponding spec.md
	(or an explicit, documented exception for non‑functional chores).

**Rationale:** This repository exists to teach Spec‑Driven
Development (SDD). Specs make training outcomes explicit, keep
discussions user‑centric, and anchor later plans, tasks, and
reviews to shared intent.

### Principle 2: Story‑Centric Delivery

Features MUST be decomposed into independently deliverable, testable
user stories that can be shipped and demonstrated in isolation.

- Each story in spec.md MUST have a clear priority (P1, P2, P3, …)
	and be describable as a standalone MVP slice.
- Tasks in `tasks.md` MUST be grouped by user story so that each
	story can be implemented, tested, and demonstrated without
	completing all other stories.
- Plans in `plan.md` MUST describe how the feature will be delivered
	incrementally, with MVP (P1 stories) identified explicitly.
- Cross‑story coupling that breaks independent delivery MUST be
	called out in the “Complexity Tracking” or equivalent section of
	the plan and justified.

**Rationale:** Training is most effective when learners can see
value appear in small, independently testable slices. Story‑centric
delivery enforces this and keeps scope controllable.

### Principle 3: Testable Scenarios (NON‑NEGOTIABLE)

Every user story MUST have clear, executable acceptance scenarios
and a concrete test strategy before implementation starts.

- Each story in spec.md MUST define at least one acceptance scenario
	using Given/When/Then language.
- Specs MUST describe how each story can be validated (manual or
	automated) in the “Independent Test” and “Success Criteria” areas.
- Where automated tests are requested, test tasks MUST appear in
	`tasks.md` and be written before or alongside implementation.
- No story is considered done until its acceptance scenarios can be
	executed successfully against the running application.

**Rationale:** This project is a training environment with a focus
on security, authorization, and user isolation. Learners MUST be
able to prove that behavior is correct, not just that code compiles.

### Principle 4: Offline‑First Infrastructure

All infrastructure‑touching work MUST preserve the offline‑first,
local‑only posture while keeping a clear path to cloud migration.

- New infrastructure dependencies MUST be added behind interfaces
	and via dependency injection (following existing patterns like
	`IFileStorageService`).
- Training implementations MUST default to local resources (e.g.,
	SQL Server LocalDB, local file storage) and MUST NOT introduce
	mandatory external cloud dependencies.
- Any design intended for future Azure or cloud usage MUST describe
	the migration path in `plan.md` without changing the current
	training‑safe defaults.
- Production‑grade capabilities (e.g., heavy observability stacks,
	complex distributed architectures) MUST NOT be added unless
	explicitly called for by the training material.

**Rationale:** The README defines this as an offline‑first training
application. Students should be able to run everything locally,
without accounts or paid services, while still learning proper
abstraction patterns.

### Principle 5: Training‑Safe Scope & Simplicity

All work MUST respect that ContosoDashboard is a non‑production,
training‑only system and favor simple, didactic designs over
production‑grade complexity.

- Features MUST NOT handle real customer data, secrets, or PII.
- Changes MUST NOT encourage or document production deployment
	without also warning that the app is training‑only and
	security‑incomplete.
- New patterns, abstractions, or dependencies MUST be justified in
	`plan.md` in terms of teaching value, not just architectural
	preference.
- Where multiple designs are possible, the simplest approach that
	satisfies the spec and teaches the intended lesson MUST be chosen.

**Rationale:** This codebase is intentionally simplified and not
maintained as a production system. Over‑engineering makes the
material harder to learn and misleads learners about real‑world
trade‑offs.

## Additional Constraints & Safety

This repository is explicitly non‑production and MUST remain safe
for classroom, workshop, and self‑study use.

- No feature may introduce external network calls, third‑party SDKs,
	or background services without an explicit training goal recorded
	in spec.md and plan.md.
- Any change that touches authentication, authorization, or data
	isolation MUST call out its security impact in the plan and link
	to concrete acceptance scenarios in the spec.
- Sample data, mock users, and seed records MUST remain clearly
	fictional and MUST NOT be replaced with real organizational data.
- Configuration defaults (e.g., connection strings, auth settings)
	MUST be safe for local development and MUST NOT contain secrets.

## Development Workflow & Quality Gates

The expected SpecKit workflow for this repository is:

1. `/speckit.specify` to create or update `spec.md` from a natural
	 language feature description.
2. `/speckit.plan` to generate `plan.md`, `research.md`,
	 `data-model.md`, `quickstart.md`, and contracts for the feature.
3. `/speckit.tasks` to generate `tasks.md`, organized by user story.
4. Optional: `/speckit.checklist` to generate checklists for reviews
	 or specialized validation.

Quality gates derived from this constitution:

- **Constitution Check in plan.md:** MUST explicitly confirm that
	the feature obeys all Core Principles and Constraints or list and
	justify any intentional violations.
- **Spec completeness:** PRs introducing behavior MUST include
	updated user stories, acceptance scenarios, and success criteria.
- **Story/task alignment:** Each task in `tasks.md` MUST be
	traceable to a specific user story.
- **Security awareness:** Any work that can affect the security
	guarantees documented in README.md MUST include explicit test or
	validation steps.

## Governance

This constitution governs how SpecKit artifacts (specs, plans,
tasks, checklists) are created and reviewed for the
ContosoDashboard training repository.

- The constitution supersedes ad‑hoc practices for feature design
	and planning in this repository.
- Amendments MUST be proposed via pull request that:
	- Clearly describes the motivation and intended training outcome.
	- Updates this file and, if needed, any impacted templates
		(`plan-template.md`, `spec-template.md`, `tasks-template.md`,
		or related guidance files).
	- Bumps the **Version** field below according to semantic
		versioning:
		- MAJOR for backward‑incompatible governance or principle
			changes (e.g., removing or redefining principles).
		- MINOR for adding or materially expanding principles or
			sections.
		- PATCH for clarifications or non‑semantic word changes.
- All PR reviews touching specs, plans, or tasks MUST include an
	explicit “Constitution Check” comment confirming compliance or
	documenting approved exceptions.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE) | **Last Amended**: 2026-03-16
# [PROJECT_NAME] Constitution
<!-- Example: Spec Constitution, TaskFlow Constitution, etc. -->

## Core Principles

### [PRINCIPLE_1_NAME]
<!-- Example: I. Library-First -->
[PRINCIPLE_1_DESCRIPTION]
<!-- Example: Every feature starts as a standalone library; Libraries must be self-contained, independently testable, documented; Clear purpose required - no organizational-only libraries -->

### [PRINCIPLE_2_NAME]
<!-- Example: II. CLI Interface -->
[PRINCIPLE_2_DESCRIPTION]
<!-- Example: Every library exposes functionality via CLI; Text in/out protocol: stdin/args → stdout, errors → stderr; Support JSON + human-readable formats -->

### [PRINCIPLE_3_NAME]
<!-- Example: III. Test-First (NON-NEGOTIABLE) -->
[PRINCIPLE_3_DESCRIPTION]
<!-- Example: TDD mandatory: Tests written → User approved → Tests fail → Then implement; Red-Green-Refactor cycle strictly enforced -->

### [PRINCIPLE_4_NAME]
<!-- Example: IV. Integration Testing -->
[PRINCIPLE_4_DESCRIPTION]
<!-- Example: Focus areas requiring integration tests: New library contract tests, Contract changes, Inter-service communication, Shared schemas -->

### [PRINCIPLE_5_NAME]
<!-- Example: V. Observability, VI. Versioning & Breaking Changes, VII. Simplicity -->
[PRINCIPLE_5_DESCRIPTION]
<!-- Example: Text I/O ensures debuggability; Structured logging required; Or: MAJOR.MINOR.BUILD format; Or: Start simple, YAGNI principles -->

## [SECTION_2_NAME]
<!-- Example: Additional Constraints, Security Requirements, Performance Standards, etc. -->

[SECTION_2_CONTENT]
<!-- Example: Technology stack requirements, compliance standards, deployment policies, etc. -->

## [SECTION_3_NAME]
<!-- Example: Development Workflow, Review Process, Quality Gates, etc. -->

[SECTION_3_CONTENT]
<!-- Example: Code review requirements, testing gates, deployment approval process, etc. -->

## Governance
<!-- Example: Constitution supersedes all other practices; Amendments require documentation, approval, migration plan -->

[GOVERNANCE_RULES]
<!-- Example: All PRs/reviews must verify compliance; Complexity must be justified; Use [GUIDANCE_FILE] for runtime development guidance -->

**Version**: [CONSTITUTION_VERSION] | **Ratified**: [RATIFICATION_DATE] | **Last Amended**: [LAST_AMENDED_DATE]
<!-- Example: Version: 2.1.1 | Ratified: 2025-06-13 | Last Amended: 2025-07-16 -->

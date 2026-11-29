# Post-coding project completion checklist

Target submission date reported by the team: **4 December 2026**. Confirm this against the course brief. This checklist describes work after the current coding baseline; it does not claim that unchecked evidence exists.

## 1. Team review and scope decisions

- [ ] All three members review the [SRS](requirements/SRS.md), diagrams, [test plan](testing/TEST_PLAN.md), [activity diagram](phase-2/ACTIVITY-DIAGRAM.md), and [feasibility/schedule/risk draft](phase-2/FEASIBILITY-SCHEDULE-RISKS.md).
- [x] Team selected separate Administrator account management and ticket summaries; AdminForm and the corresponding service operations are implemented. Focused tests and human review remain to be completed.
- [ ] Confirm the current unrestricted status/category update policy or agree and implement transition/role restrictions.
- [ ] Agree on the single-instance, no-deletion reference-number assumption and the implemented durable sequence (including allowed gaps).
- [ ] Agree on how malformed/unwritable JSON is recovered and how failed saves affect cached data.
- [ ] Confirm each member's role and contribution evidence. Put matriculation numbers only in the team-approved report location, not public repository documentation unless explicitly required and approved.
- [ ] Update `docs/phase-2/PROJECT_LOG.md` with the other reviewers' names/dates and the final scope decisions. Member 3's Phase 2 approval and Phase 3 authorization are recorded there; they do not represent whole-team approval.

## 2. Fix and retest known issues

- [x] Clear stale success/reference feedback after a rejected submission and show the saved reference in a confirmation popup; UI-05/UI-14 pass.
- [x] Blank tracking validation and no-stale-result feedback implemented; UI-06 passes.
- [x] Six explicit grid columns, single-row selection, disabled-save state and multiline notes implemented and checked.
- [x] Useful startup/save error handling implemented; failed-save messages verified by UI-07/UI-12. Actual startup/recovery dialogs still need the final human walkthrough.
- [x] Cache-safe atomic saves and validated backup recovery implemented; 20 failure/reliability checks pass.
- [x] Reran automated checks after integration: 34 xUnit cases, 20 reliability cases and 18 UI checks pass. Final human scenarios remain in section 3.

## 3. Complete quality assurance

- [x] Ran `powershell -NoProfile -ExecutionPolicy Bypass -File scripts\Test-Backend.ps1` from the repository root on the final source revision. Review the generated [TEST_RESULTS.md](testing/TEST_RESULTS.md); keep the TRX as local evidence or put it in the team-approved evidence store.
- [ ] Repeat MAN-01 through MAN-06 as a team on the designated Windows demonstration computer. Record tester, date, exact input, expected/actual output, pass/fail, build/revision and screenshot filename.
- [ ] Run MAN-07 using an isolated disposable working directory: malformed JSON and an unwritable complaint file. Never risk the only copy of team data.
- [ ] Measure full UI load/filter/search response with 1,000 synthetic records on the designated computer; record machine/runtime details and measurements. Current evidence includes service PERF01 and a 1,000-row native UI measurement on the development host; repeat if the designated computer differs.
- [ ] Have one Customer and one Support Agent representative complete the SRS acceptance scenarios. Record their names, feedback, decision, date, and unresolved limitations. Do not treat developer/assistant exploratory checks as stakeholder acceptance.

## 4. Assemble the final report and demo

Use the lecturer's required format/template if one exists. A complete report pack normally includes:

- [ ] Cover/title page, course/project identifiers, group number, accurate member names and matriculation numbers in the approved location.
- [ ] Executive summary, problem statement, objectives, scope, assumptions and exclusions.
- [ ] Feasibility analysis, approved schedule, risk register and lifecycle/methodology.
- [ ] Validated requirements and acceptance criteria; requirements-to-test traceability.
- [ ] Architecture and reviewed UML/use-case/class/sequence/activity diagrams. Editable source and exports are in `docs/phase-2/`.
- [ ] Implementation summary, key UI screenshots, data/storage design and user instructions/demo credentials (clearly labelled as classroom-only).
- [ ] Build/test commands and fresh automated, manual, performance and stakeholder acceptance results, including environment and limitations.
- [ ] Known defects, security/privacy limitations, future improvements and conclusion.
- [ ] Individual contribution statements and references/citations required by the course.
- [x] Created an automated short screen recording showing a customer submission and tracking, an agent filter/update, and the persisted result after restart. Use synthetic data; do not expose real personal complaint information.
- [x] Prepared a 33-page PDF review copy and demo MP4 in docs/submission/ and docs/demo/. Every PDF page was rendered, and the full video decodes. Final human review and submission remain pending.
- [ ] Have every member review the final PDF, spelling, screenshots, links and contribution attributions before submission.

## 5. Repository and submission

- [ ] Review `git diff --check`, `git status`, tests and the final commit history.
- [x] Published the integrated commits to shared main and verified the remote revision, preserving all three authors' histories.
- [x] Kept generated build files, local complaint/user JSON and machine-specific artifacts out of Git.
- [ ] Submit the PDF, recording/link, repository URL and any required appendices through the lecturer's required channel before the confirmed deadline.
- [ ] Save the submission receipt/confirmation and tell all members where the final artifacts are stored.

## Current status

The published application baseline passes 34 xUnit backend tests, 20 reliability checks and 18 UI checks; the full solution builds with 0 warnings/errors. Current-host measurements are in [INTEGRATION_REVIEW.md](INTEGRATION_REVIEW.md). The design pack, report review copy, automated demo recording and screenshots are prepared. Remaining work is administrative metadata, team scope/report review, designated-PC/manual recovery verification, actual stakeholder acceptance and submission. See [current submission status](submission/SUBMISSION_STATUS.md). The earlier planning date is not a verified course deadline.

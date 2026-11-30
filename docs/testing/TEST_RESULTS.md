# Automated backend test results

Source base revision at test run: 5a05383.
Includes local uncommitted changes; results apply to the tested working tree, not the remote commit alone.
Run start (as recorded by TRX): 2026-11-30T23:39:38.5067543+01:00.
Run finish (as recorded by TRX): 2026-11-30T23:39:41.2870575+01:00.

Total: 39. Executed: 39. Passed: 39. Failed: 0. Not executed: 0.

These results were generated from actual xUnit/VSTest output. They cover backend unit/integration checks, including a filter/lookup microbenchmark. They do not measure WinForms grid rendering or establish stakeholder acceptance or phase approval.

Raw local evidence: TestResults/backend-tests.trx (ignored by Git). Reproduce with scripts/Test-Backend.ps1. Member 3 must rerun on their own machine before committing their verification record.

## Executed cases

- ComplaintManagementSystem.Tests.AdminManagementTests.ADMIN01_CreateAgentStoresHashAndSurvivesServiceRestart - **Passed**; duration 00:00:00.0449789.
- ComplaintManagementSystem.Tests.AdminManagementTests.ADMIN02_DuplicateNamesAndShortPasswordsAreRejected - **Passed**; duration 00:00:00.0209743.
- ComplaintManagementSystem.Tests.AdminManagementTests.ADMIN03_ListAndRemoveAgentKeepsAtLeastOneAgent - **Passed**; duration 00:00:00.0571670.
- ComplaintManagementSystem.Tests.AdminManagementTests.ADMIN04_NonAdminCannotUseAdministratorOperations - **Passed**; duration 00:00:00.0114450.
- ComplaintManagementSystem.Tests.AdminManagementTests.ADMIN05_TicketSummaryGroupsByStatusAndCategory - **Passed**; duration 00:00:00.1889766.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH01_SeededCredentialsReturnExpectedRole(username: "admin1", password: "admin123", role: Admin) - **Passed**; duration 00:00:00.0072862.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH01_SeededCredentialsReturnExpectedRole(username: "agent1", password: "agent123", role: SupportAgent) - **Passed**; duration 00:00:00.0079858.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH01_SeededCredentialsReturnExpectedRole(username: "customer1", password: "pass123", role: Customer) - **Passed**; duration 00:00:00.1226706.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH02_UsernameComparisonIgnoresCase - **Passed**; duration 00:00:00.0074014.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH03_InvalidCredentialsAreRejected(username: "", password: "") - **Passed**; duration 00:00:00.0077990.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH03_InvalidCredentialsAreRejected(username: "customer1", password: "PASS123") - **Passed**; duration 00:00:00.0171058.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH03_InvalidCredentialsAreRejected(username: "customer1", password: "wrong") - **Passed**; duration 00:00:00.0069670.
- ComplaintManagementSystem.Tests.AuthenticationTests.AUTH03_InvalidCredentialsAreRejected(username: "unknown", password: "pass123") - **Passed**; duration 00:00:00.0070820.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.CAT01_AllDefinedCategoriesCanBeSubmitted(category: Billing) - **Passed**; duration 00:00:00.0291172.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.CAT01_AllDefinedCategoriesCanBeSubmitted(category: GeneralFeedback) - **Passed**; duration 00:00:00.0276269.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.CAT01_AllDefinedCategoriesCanBeSubmitted(category: Service) - **Passed**; duration 00:00:00.0290010.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.CAT01_AllDefinedCategoriesCanBeSubmitted(category: Technical) - **Passed**; duration 00:00:00.0289744.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.FILTER01_CategoryStatusAndCombinedFiltersReturnMatchingRecords - **Passed**; duration 00:00:00.0939122.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.FILTER02_ListIsSortedByNewestCreationTime - **Passed**; duration 00:00:00.0247192.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.PERF01_FilterAndLookupOneThousandComplaintsWithinTwoSeconds - **Passed**; duration 00:00:00.0499358.
  Output: OS=Microsoft Windows 10.0.26300; Runtime=.NET 10.0.15; Logical CPUs=16; Filter1000Ms=0.354; Lookup1000Ms=0.070
- ComplaintManagementSystem.Tests.ComplaintServiceTests.REF01_ReferencesRemainSequentialAfterServiceRestart - **Passed**; duration 00:00:00.0825772.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.SUB01_SubmissionPersistsTrimmedDetailsAndPendingStatus - **Passed**; duration 00:00:00.0270579.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.SUB02_MissingRequiredFieldsDoNotCreateComplaint(title: "   ", description: "Details") - **Passed**; duration 00:00:00.0080829.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.SUB02_MissingRequiredFieldsDoNotCreateComplaint(title: "", description: "Details") - **Passed**; duration 00:00:00.0070835.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.SUB02_MissingRequiredFieldsDoNotCreateComplaint(title: "Title", description: "") - **Passed**; duration 00:00:00.0101976.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.SUB02_MissingRequiredFieldsDoNotCreateComplaint(title: "Title", description: "\t") - **Passed**; duration 00:00:00.0069219.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.TRACK01_ReferenceLookupTrimsInputAndIgnoresCase - **Passed**; duration 00:00:00.0162006.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.TRACK02_UnknownOrBlankReferenceHasNoMatch(reference: "   ") - **Passed**; duration 00:00:00.0070883.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.TRACK02_UnknownOrBlankReferenceHasNoMatch(reference: "") - **Passed**; duration 00:00:00.0063949.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.TRACK02_UnknownOrBlankReferenceHasNoMatch(reference: "missing") - **Passed**; duration 00:00:00.0071459.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.UPDATE01_StatusCategoryNotesAndUpdatedTimeSurviveRestart - **Passed**; duration 00:00:00.0472546.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.UPDATE02_BlankNotesKeepExistingNotes - **Passed**; duration 00:00:00.0639156.
- ComplaintManagementSystem.Tests.ComplaintServiceTests.UPDATE03_UnknownReferenceReturnsFalseWithoutChangingRecords - **Passed**; duration 00:00:00.0273328.
- ComplaintManagementSystem.Tests.StorageServiceTests.STORE01_MissingComplaintFileReturnsEmptyList - **Passed**; duration 00:00:00.0041338.
- ComplaintManagementSystem.Tests.StorageServiceTests.STORE02_UnicodeAndMultilineComplaintDetailsRoundTrip - **Passed**; duration 00:00:00.0140677.
- ComplaintManagementSystem.Tests.StorageServiceTests.STORE03_DefaultUsersArePersistedOnceWithHashedPasswords - **Passed**; duration 00:00:00.0522944.
- ComplaintManagementSystem.Tests.StorageServiceTests.STORE04_SavedUsersReplaceSeedAccounts - **Passed**; duration 00:00:00.0164831.
- ComplaintManagementSystem.Tests.StorageServiceTests.STORE05_MalformedJsonRaisesErrorAndPreservesFile - **Passed**; duration 00:00:00.0061890.
- ComplaintManagementSystem.Tests.StorageServiceTests.UNIT01_PasswordHashMatchesKnownSha256Vector - **Passed**; duration 00:00:00.0020496.

## Manual and acceptance evidence

Assisted UI observations, remaining manual scenarios, stakeholder acceptance, and evidence limitations are recorded in TEST_PLAN.md. Member 3 phase approval is recorded separately in docs/phase-2/PROJECT_LOG.md.

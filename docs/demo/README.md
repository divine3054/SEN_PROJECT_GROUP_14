# Group 14 application demonstration

[Watch/download the MP4](Group14-Demonstration.mp4).

Google Drive submission link: [Watch the video](https://drive.google.com/file/d/1sgrRPAbbLKgH-RyR1VA8cK8XxUAMvXJ-/view?usp=sharing).

This is an automated screen recording of the actual WinForms application screens, using isolated synthetic complaint data. It demonstrates invalid/valid login, required-field checks, submission with a returned reference, tracking and blank/unknown input handling, Support Agent filtering/updating, saved resolution after reopening the services, and the Admin ticket summary and agent account create/remove workflow.

The recorder hosts the existing production forms in one fixed demonstration window so only that application window is captured. Feedback messages auto-close for unattended recording; the agent removal confirmation is visibly shown and the automated demo selects Yes. The normal application continues to use its standard message boxes. The recording has visible step captions and no narration.

This artifact is a demonstration, not a signature, independent stakeholder test or claim that a human performed the walkthrough. Named human acceptance remains in docs/submission/ACCEPTANCE.md. Screenshots and recorded step timestamps are retained alongside this file. No live complaint/user data was used.

Reproduction requires Windows, .NET 10 SDK and an FFmpeg build supporting gdigrab and H.264. Build tools/DemoRecorder, then pass the absolute encoder path, output directory and a new empty data directory. The recorder refuses an occupied data directory.

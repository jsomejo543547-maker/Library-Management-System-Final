# ClickOnce publishing

The existing `ClickOnceProfile` was repaired on 2026-11-08. The application built successfully, but Visual Studio's final publishing copy failed with `0x80070003`: all 186 reported failing source paths were 260–287 characters long; the longest source path not reported as failed was 259 characters.

Only the profile's two output paths were changed:

- Staging (`PublishDir`): `C:\Users\ryrym\AppData\Local\LMS-Publish\Staging\`
- Final destination (`PublishUrl`): `C:\Users\ryrym\Documents\LMS-Publish\ClickOnce\`

These locations are intentionally separate. Visual Studio first builds the ClickOnce deployment, then copies it to the final destination. [Microsoft documents these two publishing steps](https://learn.microsoft.com/en-us/visualstudio/deployment/building-dotnet-clickonce-applications-from-the-command-line?view=vs-2022#publish-process-output).

## Publish from Visual Studio

1. Right-click the application project and choose **Publish**.
2. Select **ClickOnceProfile.pubxml**, then click **Publish**.
3. Open the final destination above. Its `setup.exe`, `.application` manifest and `Application Files` directory form the deployment. Distribute the complete folder together.

When publishing on another development computer, change both profile paths to short local folders for that user. Keep the paths separate and leave room for the application/version subdirectory and longer runtime filenames. No Windows path-policy changes are needed for this repair.

The existing Windows x64, self-contained .NET 10, disk installation, disabled automatic updates and signing settings were preserved. Visual Studio retains its normal automatic revision increment. SQL Server/database configuration is separate from the installer; see README.md.

## Executed verification

- Visual Studio reported **Publish succeeded** at 9:23 PM on 2026-11-08, including its final file-copy step.
- The final destination contains 309 files, including `setup.exe`; maximum path length is 168 characters.
- Both deployment/application manifests and all 307 referenced file sizes/hashes verified successfully.
- The package includes .NET and Windows Desktop runtime 10.0.13.
- Installation and first launch through ClickOnce were not executed during this publishing repair.

The original profile backup and detailed verification evidence are in the Codex workspace under `work/clickonce-publish-fix` and `outputs/clickonce-publish-fix`.

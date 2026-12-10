## b2.0.2.13
### Darts-Hub 2.0
- Die Brücke installiert Hub 2 Beta 76. Einzelne fehlerhafte Optionen stoppen den Umstieg nicht mehr. Die Meldung nennt angepasste und ausgelassene Einstellungen und zeigt den Pfad zum Bericht.
- The bridge installs Hub 2 Beta 76. Individual invalid options no longer stop migration. The notice lists adjusted and skipped settings and shows where to find the report.

## b2.0.2.12
### Darts-Hub 2.0
- Die Brücke installiert Hub 2 Beta 75. Der Umstieg erkennt ältere Effekt- und Sprachoptionen und erhält gleichnamige eigene Anwendungen und Webseiten als getrennte Einträge.
- Wenn der Import abgeschlossen ist und Hub 2 seinen ersten Start nicht bestätigt, zeigt die Brücke diesen Unterschied an. Bei einer fehlenden Zielinstallation kann der Umstieg erneut versucht werden. Die bisherige Protokollkonfiguration bleibt beim Brückenupdate erhalten.
- The bridge installs Hub 2 Beta 75. The upgrade recognizes older effect and voice options and preserves separate custom applications and websites with matching names.
- The bridge reports when import finished but Hub 2 could not confirm its first startup. If the destination installation is missing, migration can be retried. The bridge update preserves existing logging settings.

## b2.0.2.11
### Darts-Hub 2.0
- Der Umstieg archiviert alte Caller- und Extern-Einstellungen geschützt und nennt im Bericht die betroffenen Module und Argumente.
- The upgrade stores retired Caller and Extern settings in the protected archive and names the affected modules and arguments in the report.

## b2.0.2.10
### Darts-Hub 2.0
- Nach einem erfolgreichen Umstieg wechselt ein vorhandener Benutzer-Autostart von Hub 1 zu Hub 2.
- After a successful upgrade, an existing Hub 1 user autostart entry transfers to Hub 2.
- Beschädigte Begleitdateien stoppen den Umstieg nicht mehr. Fehler in der eigentlichen Konfiguration stehen genauer im Migrationsbericht.
- Damaged auxiliary files no longer stop migration. Configuration errors are easier to pinpoint in the migration report.

## b2.0.2.9
### Darts-Hub 2.0
- Fehlende Pfade stoppen den Umstieg nicht mehr. Ein gemeinsamer Hinweis nennt die betroffenen Einstellungen. Mitgelieferte PixelIt-Vorlagen können nach einem Ordnerumzug wiedergefunden werden.
- Missing paths no longer stop migration. A single notice lists affected settings. Bundled PixelIt templates can be found again after moving the installation folder.

## b2.0.2.8
### Darts-Hub 2.0
- Beim Umstieg kann ein vorhandener Hub 2 nach Bestätigung ersetzt werden. Die Brücke sichert die bisherigen Daten samt Schlüsseln und stellt sie bei einem fehlgeschlagenen Umstieg wieder her.
- During migration, an existing Hub 2 setup can be replaced after confirmation. The bridge backs up its data and keys and restores them if migration fails.

## b2.0.2.7
### Darts-Hub 2.0
- Betatester können unter Windows, Linux und macOS auf x64 und ARM64 beim Neustart zu Darts-Hub 2.0 wechseln. Das Update erhält die alten Dateien und bestätigt den Wechsel nach dem ersten Start.
- Beta testers on Windows, Linux and macOS x64 and ARM64 can move to Darts-Hub 2.0 on restart. The update preserves the old files and confirms the migration after the first launch.

## v2.0.2.6
### Darts-Caller
    - version Update because of autodarts domain changes.

## v2.0.2.5
### Websocket
    - new internal Caller Websocket for better performance and stability.

## v2.0.2.2
### Bugfix
    - Hardware ID issues for License activation. 

## v2.0.2.1
### Bugfix
    - Fixed problem where wled presets where not loaded in settings screen. 

## v2.0.2.0
### BUGFIX
    - Fixed the Robbel3D one click setup for WLED preset upload. It should now work with WLED v16.0.0 and upload the presets to your WLED controller.
    - Custom URL doesnt start

### Darts-Caller
    - Support for the new Autodarts device-link authentication.
        - When darts-caller prints the "Connect darts-caller to your Autodarts account" prompt, darts-hub now opens a dedicated dialog with the link code, a direct browser button and a "copy link/code" button.
        - If you cannot open a browser on the PC running the caller, the dialog also shows the local web-caller URL (`http://<pc-ip>:<port>`, default port 8079 or your configured `-HP` value) so you can approve the connection from your phone or tablet.
        - The dialog detects the successful "Connected to Autodarts" log line and closes itself automatically after 5 seconds.
        - The dialog is resizable so the instructions can be enlarged on small screens.
    - Autodarts email (`-U`) and password (`-P`) inputs are hidden everywhere (classic and new settings view, setup wizard, and Robbel3D one-click setup) because the new device-link flow replaces them. Existing values are kept but no longer required.
### Darts-Awtrix
    - Sneep Peek of Darts-Awtrix integration

### Fixes
    - Extension console output (e.g. darts-caller) is now decoded as UTF-8. Box-drawing characters, `✓`, `—`, `…` and similar symbols are no longer shown as `â”€`, `âœ"`, `â€¦`, `â€"`.
### Notifications
    - New in-app notification system (poll/ack/vote against the license server, HMAC-signed).
    - Notification bell + unread badge in the status bar; click opens a semi-transparent, tall side panel.
    - Top-right toast pop-up for new items (10 s auto-close with progress bar, hover pauses, manual close, click opens panel).
    - Warning & Critical notifications additionally open a large modal alert and play an OS warning sound (Windows/macOS/Linux).
    - Polls are interactive (single/multi-select), results rendered with bars; vote is sent to the server.
    - Markdown rendering (headings, lists, quotes, code, bold/italic/links) with HTML fallback for `body_html`.
    - Offline cache (`notifications.json`) keeps state across restarts; respects server `poll_interval` with exponential back-off on errors.
    - Validity handling: sends `client_version` on poll and honours `min_version` / `max_version` targeting plus `expires_at` (client-side re-check on cached items).

## b1.5.0.7
### New Features
    - Debug Collection: new sidebar entry that bundles logs, sanitized config and a system/security report into a single ZIP for support.
        - GUI dialog with extension multi-select, incident date picker, problem description and animated success view (Open Folder / Copy Path / Discord buttons).
        - ZIP is written to `<darts-hub>/debug/DH_debug_collection_<timestamp>_<boardId>.zip`.
        - Headless CLI variant `--debug-collect` so the bundle can be created even when the GUI does not start.
            - Options: `--description`, `--date`, `--apps`, `--profile`, `--no-license`, `--help`.
    - System / Security report inside `system_info.txt`:
        - OS, framework, hardware, time zone, culture, working set.
        - License **status only** (key never included), expiration, feature count, short hardware-ID hash.
        - Admin / root elevation detection (Windows / Linux / macOS).
        - Registered antivirus / firewall products via Windows Security Center (Defender, Avast, AVG, Bitdefender, ESET, Kaspersky, Norton, McAfee, Sophos, Webroot, Trend Micro, …).
        - Windows Defender exclusion list + cross-check whether the darts-hub directory and each selected extension are excluded.
        - Linux: `ufw` / `firewalld` / `iptables` / `nft` / ClamAV / SELinux / AppArmor.
        - macOS: Application Layer Firewall, Gatekeeper, SIP, XProtect note.
### Privacy
    - Autodarts e-mail (U) and password (P) are stripped from the bundled `apps-downloadable.json`.
    - License key is never part of the package - only the status snapshot.
### Documentation
    - README: new `DEBUG COLLECTION` section covering GUI usage, CLI usage and privacy notes.
### Darts-WLED
    - add `-DMU` argument: per-dart multiplier effects (1/2/3) and field-specific effects (e.g. t20, d25), triggered on dart1/2/3-thrown. Supports multi-endpoint targeting and random-choice. Always overridden by Score/Combo/Busted/Game-Won/Match-Won/High-Finish. Documented in Readme.md.
        - GUI configurator: Add-button per multiplier, key dropdown (generic 1/2/3 or specific s/d/t field), mode selector (Manual / WLED Effects / Presets / Color Effects), random-choice list and per-device duration slider.
### SPECIAL NOTE
    - to get acces to the new Darts-WLED features, you have to request a experience license. 
        https://license.darts-hub.i3ull3t.de/form.html
    *read the Darts WLED documentation to get more information about new features!*
    *https://github.com/Peschi90/darts-wled*

> ℹ️ **Note:** New features and full argument documentation for each extension are maintained in the extension's own README. See:
> - [darts-caller](https://github.com/Peschi90/darts-caller/blob/master/README.md)
> - [darts-extern](https://github.com/Peschi90/darts-extern/blob/master/README.md)
> - [darts-wled](https://github.com/Peschi90/darts-wled/blob/master/README.md)
> - [darts-pixelit](https://github.com/Peschi90/darts-pixelit/blob/master/README.md)
> - [darts-gif](https://github.com/Peschi90/darts-gif/blob/master/README.md)
> - [darts-voice](https://github.com/Peschi90/darts-voice/blob/master/README.md)
> - [cam-loader](https://github.com/lbormann/cam-loader/blob/master/README.md)


## b1.5.0.6
### Bugfix
    - logfiles were written in multiple forlders. Now they are all written in the darts-hub/logs folder. 
### Improvements
    - during DH closing, it now closes custom apps with SIGTERM insted of SIGKILL. If the app doesnt close after 10 sec it will use SIGKILL. 
### Darts-WLED
    - fixed some bugs where effects could overlap each other, specially when using PIDE argument. 

### Darts-Caller
    - fix bug where player specific remaining score messages were not played for the bot player.
    - reworked playback threads to avoid overlapping sounds and called scores after match is finished.
    - fix wrong language pack for NL and FR voices

### SPECIAL NOTE
    - to get acces to the new Darts-WLED features, you have to request a experience license. 
        https://license.darts-hub.i3ull3t.de/form.html
    *read the Darts WLED documentation to get more information about new features!*
    *https://github.com/Peschi90/darts-wled*

## b1.5.0.5
### UI Improvements
    - UI: Add dedicated application settings page (accessible via sidebar menu)
    - UI: Move Setup Wizard button from About page to sidebar menu
    - UI: Add Console quick action button to jump directly to an extension's console output
    - UI: License-gated arguments now shown as locked with hint instead of hidden
    - UI: New settings panels are now fully responsive to window width
    - UI: Quick action buttons wrap to next line on narrow windows
    - UI: Argument box backgrounds changed from purple to blue tones
    - UI: Section scrolling possibility with buttons in settings header
### New Features
    - avtivate Beta mode directly in DH Settings.
    - Startup splashscreen to give the pc more time to initilize Internet. 
        - time is configurable in settings 1sec is default. 0 means no splashscreen
    - Start Darts-Hub always at specific monitor (if multiple monitors are connected)
        - Monitor can be defined in settings, default is primary monitor
    - Set a specific WLED device to off or set a specific preset when Darts-Hub closes (e.g. when you want to turn off the lights when you are done playing)
        - You can configure it in Darts-Hub settings menu
        - just working if you close DH, not if you power off the pc or if it crashes.
    - Set a specific WLED device to on or set a specific preset when Darts-Hub starts (e.g. when you want to turn on the lights when you start playing)
        - You can configure it in Darts-Hub settings menu
    - FINALLY MULTIDEVICE SUPPORT FOR WLED! 
        - configuration comfortable over new enhanced settings mode just click and select
        - Darts-Wled min V1.11.0 required! 
    - add indicator and warning dialog for unsaved and incorrect changes in settings.
        - next to the extension are indicators visible, yellow for unsaved changes, red for incorrect configuration.
    - Possibility to rollback from possible defect version. 
### Improvements
    - Beta Update Channel changes. it will now automatically update to a release if its higher then the beta. 
    - autoscrolling changes if you add or remove a argument
### Darts-WLED
    - add Multidevicesupport for more then one endpoint. Documented in Readme.md
    - improved WLED Data Manager with endpoint-specific caching and automatic LED count detection
    - add SLEEP effect which can be activated after a configurable idle time. Activated with -SLE and -SLET arguments
    - add SLEPOFF to turn WLED off after a configurable Sleep time in minutes.
    - removed mirror messages out of log. 
    - add the possibility to play effects for special dart throw combinations like 26 for thrown 1 20 5 or 121 for thrown triple 20, triple 20, single 1.
    - add playername specific IDLE effects with PIDE Argument 


## v1.4.2
### New Features
    - Pixelit: Posibility to use preconfigured Templates
    - Pixelit: Easy configuration possibilitys 
    - Pixelit: Thanks to Frankomino for his command templates!
    - Pixelit: Add possibility to preview configured commands
    - Pixelit: Add possibility to live test efffects of Pixelit device
    - Pixelit: Add Player specific remain score effects
### Bugfixes
    - Pixelit: Autorefresh page after adding/removing PEPS entries
    - Pixelit: Fix Score Area

## v1.4.1
### New Features
    - Pixelit: Posibility to use preconfigured Templates
    - Pixelit: Easy configuration possibilitys 
    - Pixelit: Thanks to Frankomino for his command templates!
    - Pixelit: Add possibility to preview configured commands
    - Pixelit: Add possibility to live test efffects of Pixelit device
### Bugfixes
    - Pixelit: Autorefresh page after adding/removing PEPS entries

## v1.4.0
### New Features
    - Pixelit: Posibility to use preconfigured Templates
    - Pixelit: Easy configuration possibilitys 
    - Pixelit: Thanks to Frankomino for his command templates!
    - Pixelit: Add possibility to preview configured commands
    - Pixelit: Add possibility to live test efffects of Pixelit device

## v1.3.9
    - Robbel3D: improved WLED preset upload reliability and error handling
    - Robbel3D: add confirm upload dialog with IMPORTANT warning text!
    - Add duration slider to WLED score area effects

### BUGFIX
    - Change WLED Effect to IDs instead of Names
    
### VERSION UPDATES
    - WLED Version Update darts-wled to v1.10.4
    - Fix Bug Where Speed intensity and pallet not working for WLED Effects


## v1.3.8
    - Robbel3D: updated LED cfg merge/confirmation flow and refreshed apply/cancel buttons
    - UI: Markdown changelog rendering and styled update dialog buttons
    - UI: add warning message for textfields which are active but empty
    - Summary: Changelog dialog reliability improved (markdown fallback), Pixelit uses manual input only
    Community: New Darts-Hub Discord server for support, questions, ideas, and feedback — join us to build a great community: https://discord.gg/xt5GHJ5Z3j

### BUGFIX
    - Fixed problem where WLED Controllers broke after applying Robbel3D configuration
    - Fixes problem where WLED Controllers broke after disconnecting them from Powersupply
    - all who had this problem: please reconfigure your WLED controllers via Robbel3D one click setup.

### Darts-Hub Discord server
    - Community: New Darts-Hub Discord server for support, questions, ideas, and feedback 
    — join us to build a great community: https://discord.gg/xt5GHJ5Z3j

## v1.3.7
    - WLED Version Update darts-wled to v1.10.3
        - fix bug Effekt Brightness not working

## v1.3.6
    - Bugfix String escape problem for pixelit

## v1.3.5
    - version Update darts-wled to v1.10.2
        - fix bug Takeout effect

## v1.3.4
    - fix release build problem for linux arm64

## v1.3.2
    - version Update darts-wled to v1.10.1
        - fix bug Takeout effect
    - version Update darts-caller to v2.20.2
        - Blind support bugfix in RTW
        - Blind support calls also hit number befor busted

## v1.3.1
    - version Update darts-caller to v2.20.1
        - fix bug where lobby is closed by autodarts and caller stops working.

    - add pin configuration for robbel3d mode

## v1.3.0
    - Version Update Darts-Caller v2.20.0
        - for more information see Darts-Caller changelog
    -Version Update Darts-WLED v1.3.0
        - for more information see Darts-WLED changelog
    ### b1.2.20
    #### DEBUG
        - implement debug messages for caller

    ### b1.2.18
    #### Bugfix
        - caller changed matches endpoint 

    ### b1.2.17
    #### New Features
        - **Configuration Export/Import System** 🆕
            - Export full configuration or specific extensions
            - Export specific parameters from extensions
            - Import with merge or replace mode
            - Automatic backup before import operations
            - Metadata tracking (type, timestamp, version, description)
            - **Interactive CLI Tool (Windows)** 🆕:
                - User-friendly batch script: `config-manager.bat`
                - Menu-driven interface for all export/import operations
                - File browser for selecting exports
                - Built-in help and safety confirmations
                - Perfect for non-technical users
                - Automatic file listing and numbering
                - Safe defaults (Merge mode) with Replace mode confirmation
                - Credentials protection integrated
                - **Complete Feature Set** 🆕:
                    - Configuration Export/Import (Full, Extensions, Parameters)
                    - Backup & Restore (Full and Config-only)
                    - System Information (App, System, Profiles, Version)
                    - Backup Management (List, Restore, Cleanup)
                    - Testing Tools (Updater, Version, Retry, Logging)
                    - 15 menu options covering all CLI functionality
                    - Comprehensive help system
            - **Interactive CLI Tool (Linux/macOS)** 🆕:
                - Shell script: `config-manager.sh`
                - Complete feature parity with Windows version
                - Color-coded interface for better visibility
                - Automatic permission handling
                - All 15 menu options available
                - Same functionality across all platforms
    
    #### CLI Enhancements
        - Added `--export` / `--export-full` for complete configuration export
        - Added `--export-ext` for exporting specific extensions
        - Added `--export-params` for interactive parameter export (opens new console on Windows)
        - Added `--import` with merge/replace modes (opens new console on Windows for confirmation)
        - Added `--list-extensions` to show all available extensions
        - Added `--list-params` to show parameters for an extension
        - Added `--list-exports` to show all export files
        - Added `--export_info` to show detailed export metadata including values
        - Interactive commands properly handle input on Windows (new console window)
        - **NEW**: Interactive batch tool `config-manager.bat` for easy GUI-less operation
    


    #### Console Improvements
        - Fixed console output area scrollbar not reaching bottom
        - Improved console content display without cutoff at bottom edge
        - Auto-scrolling now only affects vertical scrolling
        - Horizontal scroll position is preserved during updates and new output
        - Enhanced console tab padding for better content visibility

    #### Bug Fixes
        - Fixed log file rotation issue where files from previous months were not deleted
        - Log files now correctly rotate when a new month begins
        - Added month and year check before appending to existing daily log files

## b1.2.20
### DEBUG
    - implement debug messages for caller

## b1.2.18
### Bugfix
    - caller changed matches endpoint 

## b1.2.17
### New Features
    - **Configuration Export/Import System** 🆕
        - Export full configuration or specific extensions
        - Export specific parameters from extensions
        - Import with merge or replace mode
        - Automatic backup before import operations
        - Metadata tracking (type, timestamp, version, description)
        - **Interactive CLI Tool (Windows)** 🆕:
            - User-friendly batch script: `config-manager.bat`
            - Menu-driven interface for all export/import operations
            - File browser for selecting exports
            - Built-in help and safety confirmations
            - Perfect for non-technical users
            - Automatic file listing and numbering
            - Safe defaults (Merge mode) with Replace mode confirmation
            - Credentials protection integrated
            - **Complete Feature Set** 🆕:
                - Configuration Export/Import (Full, Extensions, Parameters)
                - Backup & Restore (Full and Config-only)
                - System Information (App, System, Profiles, Version)
                - Backup Management (List, Restore, Cleanup)
                - Testing Tools (Updater, Version, Retry, Logging)
                - 15 menu options covering all CLI functionality
                - Comprehensive help system
        - **Interactive CLI Tool (Linux/macOS)** 🆕:
            - Shell script: `config-manager.sh`
            - Complete feature parity with Windows version
            - Color-coded interface for better visibility
            - Automatic permission handling
            - All 15 menu options available
            - Same functionality across all platforms
    
### CLI Enhancements
    - Added `--export` / `--export-full` for complete configuration export
    - Added `--export-ext` for exporting specific extensions
    - Added `--export-params` for interactive parameter export (opens new console on Windows)
    - Added `--import` with merge/replace modes (opens new console on Windows for confirmation)
    - Added `--list-extensions` to show all available extensions
    - Added `--list-params` to show parameters for an extension
    - Added `--list-exports` to show all export files
    - Added `--export_info` to show detailed export metadata including values
    - Interactive commands properly handle input on Windows (new console window)
    - **NEW**: Interactive batch tool `config-manager.bat` for easy GUI-less operation
    


### Console Improvements
    - Fixed console output area scrollbar not reaching bottom
    - Improved console content display without cutoff at bottom edge
    - Auto-scrolling now only affects vertical scrolling
    - Horizontal scroll position is preserved during updates and new output
    - Enhanced console tab padding for better content visibility

### Bug Fixes
    - Fixed log file rotation issue where files from previous months were not deleted
    - Log files now correctly rotate when a new month begins
    - Added month and year check before appending to existing daily log files


## b1.2.14
### Version Updates
    - Darts-Caller 2.19.8
        - Improved Blind Support busted announcments
        - just play a fixed busted sound to not confuse the blind player with different calls like "thrown to high"
  
## b1.2.12
### Darts-Hub Features
    - Robbel3D One-Click Setup Enhancements
        - Added prominent Quick Start button at top of Setup Wizard welcome screen
        - Improved user guidance with clear alternative to traditional wizard
    - Robbel3D Configuration Improvements
        - Implemented automatic file size check for WLED presets (30KB limit)
        - Automatic fallback to individual preset upload for large files
        - Smart trailing slash removal from media paths to prevent escape character issues
        - Enhanced "Enable at Startup" checkbox - now properly set based on auto_start_wled config
        - WLED extension auto-start after successful configuration
    - Bug Fixes
        - Fixed Media Path argument escaping issue caused by trailing backslash
        - Fixed Enable at Startup checkbox not being set from configuration
        - Improved WLED device readiness detection after config upload

## b1.2.11
### Version Updates
    - Darts-Caller b2.19.6
        - blind support: fixed wrong soundfile played for required. 
        - blind support: fixed overlapping sound files
        - blind support: stability improvements

### Darts-Hub Features
    - added new Robbel3D one click install mode. 
    - added enable on startup checkbox in newsettingsmode for all extensions

## b1.2.10
### Version Updates
    - Darts-Caller b2.19.5

## b1.2.9
### Version Updates
    - Darts-Wled b1.9.5
### Darts-WLED
    - bugfix Endpoint reconnects
## b1.2.8
### Darts-Hub Core
    - Enhanced NumericUpDown Controls with Type-Based Range Validation
        - Introduced ArgumentTypeHelper class for centralized numeric range management
        - Automatic extraction of min/max values from type definitions (e.g., int[0..1000], float[0.0..10.0])
        - Applied to all NumericUpDown controls across all settings modes:
            - New Settings Content Mode
            - Classic Settings Mode (ArgumentControlFactory)
            - All Extension Wizards (WLED, Caller, Pixelit, GIF, Generic)
        - Prevents invalid input values (e.g., negative values for BSS parameter)
        - Intelligent fallback system:
            1. Primary: Type-based ranges from argument definitions
            2. Secondary: Named parameter-specific ranges (BRI, HFO, DU, BSS, etc.)
            3. Tertiary: Safe default ranges (0-999 for int, 0-999.9 for float)
        - Automatic increment and format string configuration based on argument type
        - Enhanced debugging output for range constraint application

    - Parameter-Specific Improvements
        - DU (effect_duration) parameter: Expanded range from [0..10] to [0..1000] seconds
        - BSS (board_stop_start) parameter: Enforced [0.0..10.0] range (no negative values)
        - All float parameters: Default positive-only ranges to prevent unintended negative values
        - Automatic migration of old DU values to new range limits

### Darts-CALLER
    - Added Blind Support feature (-CBS / --call_blind_support)
        - Announces target field at the start of each player's turn (for applicable game modes)
        - Announces exact dart position after every throw with intelligent sound file usage
        - Supported game modes: X01, ATC, RTW, Bermuda, Shanghai, Count-Up, Gotcha
        - Replaces normal game mode calls when enabled to prevent duplicates
    - Smart dart position announcements:
        - Outer Single: Only number (e.g., "20")
        - Inner Single: "inside" + number (e.g., "inside 20")
        - Triple: Uses t-prefix files (e.g., "t20") with fallback to "triple 20"
        - Double: Uses d-prefix files (e.g., "d20") with fallback to "double 20"
        - Outside: Uses m-prefix files (e.g., "m20") with fallback to "outside 20"
        - Bull/Bullseye: Direct announcement
    - Corrected Bermuda rounds mapping (12-13-14-D-15-16-17-T-18-19-20-25-50)
    - Required sound files: bs_target_is, bs_single_inner, bs_any_double, bs_any_triple, plus existing t*, d*, m* files
        - the soundfiles are included in new pack versions for all googleai and openai voices. 

## b1.2.7
### Improvements
    - added new Robbel3D Mode
### Darts-WLED
    - Fixed segment handling when switching from multi-segment presets to color/effect control
        - All segments except segment 0 are now properly deactivated
        - Segment 0 is completely recreated with clean default values
        - Layout fields (grouping, spacing, offset) are explicitly reset to defaults
        - Only effect-specific fields are preserved from the command
    - Endpoint-specific LED count management
        - Each WLED controller now uses its own LED count for segment configuration
        - LED counts are cached per endpoint for improved performance
        - Automatic LED count detection on connection
    - Improved thread management and reconnect behavior
        - Old WebSocket threads are properly closed before creating new connections
        - Thread-safe reconnect mechanism prevents duplicate connection attempts
        - Daemon threads prevent zombie processes
        - Named threads for better debugging (e.g., "WLED-192.168.1.144")
    - Enhanced error handling
        - Better validation of empty effect lists to prevent IndexError
        - Improved debug output for segment operations
        - More detailed error messages showing affected configuration
### Darts-CALLER
    - Stability and Performance improvements
    - Added CustomArgumentParser class for improved error output on invalid arguments
        - Shows only relevant error messages instead of full help text
        - Provides helpful hints based on error type
    - Added Blind Support feature (-CBS / --call_blind_support)
        - New BlindSupport class in separate blind_support.py module
        - Announces target field at the start of each player's turn
        - Announces exact dart position after every throw (bed type + number)
        - Supported game modes: X01, ATC, RTW, Bermuda, Shanghai
        - Replaces normal game mode calls when enabled to prevent duplicates
        - Required sound files: bs_target_is, bs_single, bs_single_inner, bs_single_outer, bs_double, bs_triple, bs_outside, bs_any_double, bs_any_triple


## b1.2.6
### Robbel3D Mode
    - Stay Tuned for more Infos
### Darts-WLED
    - Stability and Performance improvements

## b1.2.5
### Robbel3D Mode
    - Stay Tuned for more Infos
### Darts-WLED
    - Stability and Performance improvements
### Darts-CALLER
    - Stability and Performance improvements

## b1.2.4
### Improvements
    - added enable on startup checkbox in newsettingsmode
    - remove toolbar area for custom apps
### Robbel3D Mode
    - Stay Tuned for more Infos
### Darts-WLED
    - Stability and Performance improvements

## v1.2.3
### Bug Fixes
    - custom names for Links and apps whear leading into darts-hub crash. Fixed now.
    - removed cmd window on windows at startup

## v1.2.2
### New Features
    - Command Line Interface (CLI) Support
        - Complete CLI functionality for headless operations
        - Interactive and non-interactive command execution
        - Support for PowerShell, CMD, and Bash environments
    - Comprehensive Backup & Restore System
        - Full system backups (configuration, profiles, logs)
        - Configuration-only backups for quick saves
        - Interactive backup restoration with safety confirmations
        - Automatic backup cleanup with configurable retention
        - Detailed backup manifests with version tracking
    - Enhanced Testing Framework
        - Extended CLI testing commands for all updater components
        - Interactive test menus for guided testing
        - Comprehensive logging test functionality
        - Version checking and retry mechanism testing

### Bug Fixes
    - Fixed PowerShell CLI output issues by changing from WinExe to Exe output type
    - Resolved console allocation problems for CLI operations
    - Corrected backup restoration to include all configuration files
    - Fixed CLI argument processing and command recognition

## v1.2.0
### Improvements
- Updater System Overhaul
        - New robust update checking and installation system
        - Retry mechanism with exponential backoff for network requests
    - Comprehensive logging system with daily log files
    - Improved error handling and user feedback during updates
    - Setup Wizard Enhancements
      - Improved user guidance and error handling in setup wizards

### Bug Fixes
    - fixed skip this step button in setup wizard
    - build routine bugfixes

## v1.1.10
- Setup Wizard System
  - Complete setup wizard implementation for all extensions
  - Step-by-step configuration guidance for new users
  - Automated extension detection and configuration
  - Network device scanning capabilities
  - Integrated completion steps with validation
- Improvements
    - Added viewport settings to setup wizard window for better scaling and adaptive content
    - Wizard window now properly scales and adjusts content when resized
- Bug Fixes
  - Fixed wizard navigation edge cases
  - Resolved configuration saving issues in specific scenarios
  - Corrected extension argument validation errors
  - Fixed memory leaks in wizard cleanup processes
- new ehnaced settings mode
  - test the new possibility to configure your settings especially for wled.


## b1.0.8
- Improvements
    - Added viewport settings to setup wizard window for better scaling and adaptive content
    - Wizard window now properly scales and adjusts content when resized

## b1.0.7
- Bug Fixes
    - short WLED start after connection test in wizzard

## b1.0.6
- Bug Fixes
  - Fixed wizard navigation edge cases
  - Resolved configuration saving issues in specific scenarios
  - Corrected extension argument validation errors
  - Fixed memory leaks in wizard cleanup processes

## b1.0.5
- Setup Wizard System
  - Complete setup wizard implementation for all extensions
  - Step-by-step configuration guidance for new users
  - Automated extension detection and configuration
  - Network device scanning capabilities
  - Integrated completion steps with validation

- Extension Setup Wizards
  - Caller setup wizard with essential settings, camera config, and detection steps
  - WLED setup wizard with board status, player colors, and effect configurations
  - GIF extension setup wizard with media configuration and display modes
  - Pixelit extension setup wizard with player and game animations
  - Generic extension wizard support for future extensions

- Enhanced User Experience
  - Improved argument control factories for all extensions
  - Better configuration validation and error handling
  - Streamlined extension selection process
  - Enhanced settings content provider with wizard integration

- Technical Improvements
  - Refactored wizard architecture with modular step system
  - Improved configuration management and validation
  - Enhanced network device discovery functionality
  - Better separation of concerns in wizard components

## b1.0.4
- Beta tester functionality
  - Add support for beta release checking and downloading
  - Users can opt-in to receive pre-release versions
  - Separate handling for stable and beta version checking
  - Enhanced version detection for pre-release versions

- WLED Extension
  - Updated WLED extension components
  - Improved WLED API integration
  - Enhanced color definitions and score area handling
  - Better WLED settings management

## b1.0.0
- Complete UI redesign
  - more user friendly
  - more modern
  - Tooltips for all arguments
  - viewport settings

## 0.13.19
- WLED
  - nothing new

- PIXELIT
  - nothing new

- Caller
  - reactivate possibility to use the Caller standalone via source
  - changed webcaller design
  - add new soundpacks
  - add new languages IT, RU
  - add more realistic caller behaviour arg -CRL "--caller-real-life" (just X01)
  - add if no playername soundkey avaialble play "player one, two....."

## 0.13.16
- WLED
- backend changes

- PIXELIT
- backend changes

- Caller
- implementet more detailes user Stats to debug faster
  - no personal data will be stored
- prepare for new soundpacks and languages
  - new variable voices
  - RU, IT will come in the future

- USER NEED TO UPDATE TO GET CALLER RUNNING IN THE FUTURE
- You need to Update to this version, otherwhise the caller will not run anymore after mid of Mai

## 0.13.15
- version Update for Darts-Caller

- IMPORTANT NOTE!!!!!!!
- You need to Update to this version, otherwhise the caller will not run anymore after mid of Mai

## 0.13.10
- Bugfix -Caller PCC argument was wrong typed float insted of int
- Bugfix -DU argument doesnt effect the player Idle effect anymore
- add Random Checkout to caller

## 0.13.9
- Caller - Bugfix PlayerIndex reset in Turnament mode

## 0.13.8
- Version Updates Caller and WLED
- WLED
  - improved ATC, RTW, Chricket, Bermuda, tactics support
  - add -SOFF argument to turn off the lights when WLED controller is connected!
  - IDE2 - IDE6 available now to set collors/presets for each player

  - add mac intel build

- Caller
  - add Tactics

  - add mac intel build

## 0.13.5
- Bugfix Extensions where not closed after closing Darts-Hub

## 0.13.3
- Major GUI chnages. 
  - collabsable Settings
  - new Design
  - Settings reordered

- Bugfix description Parsing

## 0.12.22
- Caller version update: Bermuda: if you dont hit the target Broadcast busted for extensions

## 0.12.21
- automatic paring of Readme.md files
  - use parsed values for tooltips
- Darts-Caller Update v2.17.7
  - Bermuda: if you dont hit the target, Broadcast Busted for extensions

## 0.12.18
- Major Caller Update in V2.17.6
  - Gamemodes
  - Soundpacks
  - Hostserver
- WLED Update v1.7.1
  -add Gamemodes
- added Tooltips for Darts-Caller configuration
- added Tooltips for Darts-WLED configuration
## 0.12.15
- Major Caller Update in V2.17.0

## 0.12.11
- Webcaller bugfix


## 0.12.10
- Checkbox removed
- IF YOU WANT TO BE A BETA TESTER YOU CAN ACTIVATE THE BETA TESTER CHECKBOX, 
  THE LATEST PRE RELEASE WILL BE DOWNLOADED AUTOMATICALLY. 
  PLEASE BE CAREFUL AND BACKUP YOUR darts-hub FOLDER COMPLETELY BEFORE YOU DO IT!!!


- update darts-pixel to version 1.2.2
- bugfix beta check

## 0.12.8
- update darts-pixel to version 1.2.2
- migration bugfix

## 0.12.6
- update darts-wled to version 1.7.0
    - div new fetures
- update darts-caller to version 2.16.1
- update darts-pixel to version 1.2.1

## 0.12.5
- update darts-wled to version 1.6.0
    - div new fetures
- update darts-caller to version 2.15.0

## 0.12.4
- update darts-wled to version 1.5.3


## 0.12.3
- update darts-wled to version 1.5.2

## 0.12.1

- adapt app versions


## 0.12.0

- rename application to darts-hub


## 0.11.2

- adapt app versions


## 0.11.1

- fix typo


## 0.11.0

- adapt app versions
- add changelog for apps
- close app on profile uncheck


## 0.10.41

- adapt app versions
- closing all apps on start


## 0.10.40

- adapt app versions


## 0.10.39

- adapt app versions


## 0.10.38

- adapt app versions
- fix callers argument resets


## 0.10.37

- adapt app versions
- fix monitor clean-up


## 0.10.36

- adapt app versions


## 0.10.35

- adapt app versions
- clear monitor logs


## 0.10.34

- adapt app versions


## 0.10.33

- adapt app versions


## 0.10.32

- add extension autodarts-pixelit
- adapt app versions


## 0.10.31

- adapt app versions


## 0.10.30

- adapt app versions


## 0.10.29

- adapt app versions


## 0.10.28

- adapt app versions


## 0.10.27

- adapt app versions


## 0.10.26

- adapt app versions


## 0.10.25

- adapt app versions


## 0.10.24

- adapt app versions


## 0.10.23

- adapt app versions


## 0.10.22

- adapt app versions


## 0.10.21

- adapt app versions


## 0.10.20

- hotfix: save configuration when needed


## 0.10.19

- hotfix: close apps + save configuration when needed


## 0.10.18

- fix possible config destroying on system shutdown
- adapt app versions


## 0.10.17

- adapt app versions


## 0.10.16

- add possibility to exclude an app for updates by placing an (empty) file with name "my_version" in respective app dir


## 0.10.15

- adapt app versions


## 0.10.14

- adapt app versions


## 0.10.13

- adapt app versions


## 0.10.12

- adapt app versions


## 0.10.11

- adapt app versions


## 0.10.10

- adapt app versions


## 0.10.9

- add button to view changelog
- adapt app versions


## 0.10.8

- adapt app versions


## 0.10.7

- open url-based apps only once
- add changelog on version-check
- add expiring messages
- adapt app versions


## 0.10.6

- fix behaviour for offline-/timeout scenarios
- run apps, ordered by custom-name


## 0.10.5

- improve app-descriptions
- fix crash on exit config-window


## 0.10.4

- fix permission-error on custom-app start
- fix start of local-app for unconfigured argument-string
- run app after an app-update
- add popup description for apps


## 0.10.3

- adapt app versions


## 0.10.2

- adapt app versions


## 0.10.1

- adapt app versions


## 0.10.0

- adapt app versions
- restart an app automatically when configuration has changed


## 0.9.23

- add CHANGELOG
- add BACKLOG
- adapt app versions
- add app-renaming-feature
- add more custom-apps options
- adjust all app-arg-names matching app ones (only avail on new version / no-migration)


## 0.0.0

- refactor setup-areas for using AppManager
- stop starting custom app multiple times
- close custom-app on exit
- fully reworked project; use custom language to manage apps and profiles and create gui dynamically
- add reinstall-option as of download can fail (e.g. this app is not available on your os)
- do not update installed apps after new release when apps are the same size
- Check at start if there are any profiles, else close app with msg
- Arguments: required field depends on other field
- prevent argument-serialization if attribute isRuntimeArgument == true
- mark required config fields on open dialog
- start installable apps after download
- find app`s executable on storage
- run as admin
- add new app: droidcam (android) + epoccam (iOS)
- recreate *.json files on error
- fixes autodarts-caller bool-arguments
- fixes arguments of type 'float'
- mark required fields in app-settings
- fixes rerun of apps fail
- fixes highlighting of required arguments in settings
- fix typo on argument required
- try to start app after user filled required argument
- cross-platform
- update images / text in Readme
- update when autostart is activated
- fix arguments-type-float without range!
- improve README description
- kill app-process on macOS
- fix Updater on macOS

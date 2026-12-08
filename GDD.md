# Frequency4 — Game Design Document

- **Title:** Frequency4
- **Genre:** First-Person Deep-Sea Psychological Thriller (PC, 12-15 min runtime)
- **Visual Style:** Dark 3D seated control room (Relay Post 9) for gameplay; 2D monochrome ink-and-charcoal sketched slideshows with voiceover for all cutscenes.
- **Core Premise:** Kael works alone 4,000m underwater near the wreck of the Vesper, where his sister Lyra vanished 6 years ago. During a blackout storm, Lyra's voice breaks through on dead emergency band Frequency 4, believing the crash happened 20 minutes ago. Kael guides her via sonar while she helps him survive an oxygen failure—until black-box logs reveal she died 6 years ago and an abyssal mimic is learning her voice to get inside his airlock.

## 5 Interactive Stations in RelayPost9_Main

1. **Center Console (Sonar Monitor):** World-Space UI showing Vesper deck map, Lyra's cyan thermal blip, and 4 clickable bulkhead override buttons.
2. **Left Console (Radio Tuner):** Toggle switch for Frequency 4 and visual audio waveform.
3. **Right Console (Black-Box Decryptor):** Secondary screen showing Vesper telemetry logs and Captain Vance's audio log trigger.
4. **Wall Panel (O2 Scrubber):** Breaker box with 3 manual bypass switches and an oxygen gauge.
5. **Bulkhead Viewport & Airlock:** Frost-rimmed porthole with cyan abyss glow outside, flanked by two guarded switches: THERMAL PURGE (Red) and CYCLE AIRLOCK (Cyan).

## 5 Core C# Scripts

1. `PlayerLookAndInteract.cs`: Seated mouse look, right-click zoom on monitors, left-click raycast interaction.
2. `SonarMonitorController.cs`: Moves Lyra's blip across waypoints when bulkheads open; stretches/distorts blip in Act 3.
3. `ScrubberMiniGame.cs`: Drains O2 during Act 2 crisis, triggers amber emergency lighting, checks 3-switch bypass sequence.
4. `DialogueUIController.cs`: Plays radio voice clips, shows subtitles, displays 2-choice dialogue buttons.
5. `CutscenePlayer.cs` & `StoryDirector.cs`: Plays 2D sketched slideshow cutscenes (Intro, Flashback, Black-Box, Ending A, Ending B) and manages Act 1 to Climax pacing.

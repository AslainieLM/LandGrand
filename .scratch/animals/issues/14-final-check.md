# 14: Final check and handover

**What to build:** All 48 Normal and Hard levels have their animals, interactions and extra traps; Easy levels are unchanged; no falling rocks; everything is rebuilt, tested and handed over.

**Blocked by:** 13, and the user's Plateaus play check

**Status:** ready-for-agent

**Rules for every ticket:** see `00-rules.md`.

- [ ] All builders run in order: LevelBuilder.BuildAll, LessonBuilder.Build, SelectionBuilder.Build, LandformMapBuilder.Build, LandformDescriptionBuilder.Build, ProfileBuilder.Build, MainMenuBuilder.Build
- [ ] All EditMode tests pass (count reported)
- [ ] Easy levels' data unchanged (diff check)
- [ ] HANDOVER.md with every changed number, everything not checked in the Editor, and the user's play checklist
- [ ] Notes updated: Decision Register, Change Log, Current Focus, Gameplay Design, Q-13 (d)

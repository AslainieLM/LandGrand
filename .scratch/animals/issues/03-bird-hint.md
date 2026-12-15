# 03: Bird hint to a hidden pickup

**What to build:** In a level with a gentle bird, one existing pickup is hidden behind leaves or grass (a faint outline, still collectable by touch). The bird lands on it every few seconds, and the pickup shows plainly while the bird sits there. Tracer: Mountains Hard 1 with its Brahminy kite.

**Blocked by:** 01

**Status:** done 2026-12-14, waiting for the user's play check

**Rules for every ticket:** see `00-rules.md`.

- [x] Hidden-pickup flag and bird perch target are level data
- [x] Rule with tests: perch timing, pickup shown only while the bird perches, collectable by touch at any time
- [x] Leaf or grass cover and bird perch pose from Tools/Art; preview approved by the user
- [x] Mountains Hard 1 uses it; Level Builder rebuilds; all EditMode tests pass (count reported)

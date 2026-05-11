# SWE-402 Worksheet 8 - Animation + VFX Practice

Open Assets/Scenes/AnimVFX_Practice.unity.

Controls:
- Hold Space to drive the Animator bool transition from Idle to Excited Loop.
- Press Return to trigger the one-shot Animator state.
- Press B to play the burst particle system.

Checklist coverage:
- LoopingMotion.anim animates position and scale with three keyframes and eased curves.
- OneShotRise.anim is a non-looping one-shot clip on a different object.
- PracticeAnimator.controller has Idle, Excited Loop, and One Shot Burst states, with Bool and Trigger parameters and immediate conditioned transitions.
- FX_Embers_Continuous is a custom continuous particle system with Box shape, prewarm, color over lifetime, noise, and assigned material.
- FX_Confetti_Burst_Triggered is non-looping, Play On Awake off, burst-only emission, color fade, size over lifetime, and script-triggered playback.

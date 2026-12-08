GLOOMBOUND — Unity 6 project upgrade
===================================

This project is based on the supplied Sharp_Shooter-main Unity project.
The original assets, scenes, prefabs, weapon data and environment have been preserved.

WHAT WAS ADDED / IMPROVED
-------------------------
- Project display name changed to GLOOMBOUND.
- ThirdPersonShooterController.cs: third-person camera, WASD movement, sprint,
  jump, dodge, mouse look and hitscan shooting.
- GloomboundSetupWizard.cs: Unity menu command to attach the new controller to
  the existing Player object and disable the old first-person controller/weapon
  handler and Cinemachine brain.
- PlayerHealth.cs: healing support, max health and safer game-over handling.
- EnemyHealth.cs: safe enemy counting, difficulty-scaled health and healing
  reward when an enemy is defeated.
- Robot.cs and Projectile.cs: safer target/collision handling.
- DifficultyDirector.cs: campaign-level difficulty scaling.
- LevelProgression.cs: ten-level campaign progress helper.

IMPORTANT: what is not finished automatically
----------------------------------------------
I cannot launch the Unity Editor in this environment, so I cannot truthfully
claim the game has been play-tested or that all scene references are wired.
The original Main scene and assets are retained. The ten bespoke maps, custom
character art, final UI, audio mix, boss encounters and complete campaign scene
transitions still need to be created/configured in Unity.

HOW TO ENABLE THIRD PERSON
--------------------------
1. Open this folder in Unity 6 (6000.0.28f1 or compatible).
2. Open Assets/Scenes/Main.unity.
3. In the Hierarchy, expand/select the Player root object.
4. Choose GLOOMBOUND > Convert Selected Player To Third Person.
5. Press Play.

Controls:
- WASD: move
- Mouse: rotate camera / aim
- Left mouse: shoot
- Space: jump
- Left Shift: sprint
- Left Ctrl: dodge
- Escape: unlock cursor; click to lock it again

If Unity reports compile errors after import, open Window > General > Console
and resolve the first error first. The project uses the packages in Packages/manifest.json.

Suggested next production milestones
-------------------------------------
1. Add/assign a visible stylized player model and animation controller.
2. Configure weapon models, muzzle flashes, impact VFX and weapon switching for
   the third-person camera.
3. Build ten hand-authored scenes and add them to File > Build Profiles.
4. Add enemy variants and boss prefabs with tuned NavMesh areas.
5. Create title, pause, settings, victory and game-over UI.
6. Add original/appropriately licensed music, sound effects and textures.
7. Test a Windows build and tune performance.

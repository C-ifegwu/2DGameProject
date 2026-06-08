2D Arcade Platformer
A fully playable 2D arcade platformer built in Unity. This project was developed by taking an incomplete, bugged codebase and restructuring it to feature a complete game loop, physics-based interactions, and polished UI systems.

Features
Custom Player Controller: Precise horizontal movement using raw axis inputs, physics-based jumping, and strict ground-detection logic to prevent infinite jumping.

Dynamic Camera System: Automated player tracking via tag detection, preserving strict access modifiers.

Environment Interactions: Interactive gold bonus blocks (utilizing downward raycasting) and fatal water hazards.

Localized Respawns: Advanced death-zone logic that teleports the player to safe platforms specific to the hazard they fell into, rather than restarting the entire level.

Complete UI/UX: Fully scaled, anchor-snapped UI. Includes a main menu with functional Settings (Master Volume audio mixing and Fullscreen toggles), a live HUD (Timer, Coins, Lives), and an End Game state flow.

Combat & Physics: Enemy collision detection, hit-flashing invulnerability frames, and custom knockback physics using rigidbodies.

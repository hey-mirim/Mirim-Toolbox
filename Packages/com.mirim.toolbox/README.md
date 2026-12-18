# Mirim Toolbox

Shared Unity tools used across Mirim games.

## Install

Add to your project's `Packages/manifest.json`:

```json
"com.mirim.toolbox": "https://github.com/hey-mirim/Mirim-Toolbox.git?path=Packages/com.mirim.toolbox#v0.1.0"
```

Always pin a version tag. Never point at `main`.

## Modules

| Assembly | Namespace | Notes |
|---|---|---|
| `Mirim.Toolbox.Core` | `Mirim.Toolbox.Core` | Singletons, managers, base utilities |
| `Mirim.Toolbox.Netcode` | `Mirim.Toolbox.Netcode` | Only compiles when Netcode for GameObjects >= 2.0 is installed (`MIRIM_NETCODE`) |
| `Mirim.Toolbox.UI` | `Mirim.Toolbox.UI` | UI Toolkit helpers and UI animations |
| `Mirim.Toolbox.Animation` | `Mirim.Toolbox.Animation` | Scene object and shader animations |
| `Mirim.Toolbox.Editor` | `Mirim.Toolbox.Editor` | Editor-only tools |

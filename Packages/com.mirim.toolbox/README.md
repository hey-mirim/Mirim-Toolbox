# Mirim Toolbox

Shared Unity tools used across Mirim games.

## Install

Add to your project's `Packages/manifest.json`:

```json
"com.mirim.toolbox": "https://github.com/hey-mirim/Mirim-Toolbox.git?path=Packages/com.mirim.toolbox#v0.1.0"
```

Always pin a version tag. Never point at `main`.

## Requirements

- Unity 6 (6000.0+)
- URP 17 (all shaders target URP; Shader Graph is pulled in as a dependency)
- NaughtyAttributes via OpenUPM. Add the scoped registry to the host project's `manifest.json`:

```json
"scopedRegistries": [
  {
    "name": "OpenUPM",
    "url": "https://package.openupm.com",
    "scopes": ["com.dbrizov.naughtyattributes"]
  }
]
```

- Netcode for GameObjects is optional: install it to enable `Mirim.Toolbox.Netcode`.

## Modules

| Assembly | Namespace | Notes |
|---|---|---|
| `Mirim.Toolbox.Core` | `Mirim.Toolbox.Core` | Singletons, managers, base utilities |
| `Mirim.Toolbox.Netcode` | `Mirim.Toolbox.Netcode` | Only compiles when Netcode for GameObjects >= 2.0 is installed (`MIRIM_NETCODE`) |
| `Mirim.Toolbox.UI` | `Mirim.Toolbox.UI` | uGUI components, UI animations, drag & drop, tooltips |
| `Mirim.Toolbox.Animation` | `Mirim.Toolbox.Animation` | Scene object and shader animations |
| `Mirim.Toolbox.Editor` | `Mirim.Toolbox.Editor` | Editor-only tools |

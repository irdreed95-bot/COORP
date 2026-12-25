import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
errors = []

manifest_path = ROOT / "Packages" / "manifest.json"
try:
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
        errors.append("URP package is missing from Packages/manifest.json")
except Exception as exc:
    errors.append(f"Invalid package manifest: {exc}")

version_path = ROOT / "ProjectSettings" / "ProjectVersion.txt"
if not version_path.exists() or "m_EditorVersion:" not in version_path.read_text(encoding="utf-8"):
    errors.append("Unity editor version is missing from ProjectSettings/ProjectVersion.txt")

required = [
    "Assets/Editor/PrototypeSceneBuilder.cs",
    "Assets/Editor/EnsurePrototypeSceneBeforeBuild.cs",
    "Assets/Scripts/Player/ThirdPersonPlayerController.cs",
    "Assets/Scripts/Player/PlayerRuntimeProfile.cs",
    "Assets/Scripts/Player/PlayerNeeds.cs",
    "Assets/Scripts/Save/LocalSaveSystem.cs",
    "Assets/Scripts/Inventory/InventorySystem.cs",
    "Assets/Scripts/Economy/Wallet.cs",
    "Assets/Scripts/Jobs/JobAssignment.cs",
    "Assets/Scripts/Factions/FactionMembership.cs",
    "Assets/Scripts/Phone/PhoneController.cs",
    "Assets/Scripts/UI/PrototypeMobileHud.cs",
]
for relative in required:
    if not (ROOT / relative).is_file():
        errors.append(f"Required project file is missing: {relative}")

def strip_comments_and_strings(source):
    source = re.sub(r'/\*.*?\*/', '', source, flags=re.S)
    source = re.sub(r'//[^\n]*', '', source)
    source = re.sub(r'@"(?:""|[^"])*"', '""', source)
    source = re.sub(r'"(?:\\.|[^"\\])*"', '""', source)
    source = re.sub(r"'(?:\\.|[^'\\])*'", "''", source)
    return source

for path in sorted((ROOT / "Assets").rglob("*.cs")):
    source = strip_comments_and_strings(path.read_text(encoding="utf-8"))
    for opening, closing, label in [("{", "}", "braces"), ("(", ")", "parentheses"), ("[", "]", "brackets")]:
        depth = 0
        for char in source:
            if char == opening:
                depth += 1
            elif char == closing:
                depth -= 1
            if depth < 0:
                errors.append(f"Unbalanced {label} in {path.relative_to(ROOT)}")
                break
        if depth != 0:
            errors.append(f"Unbalanced {label} in {path.relative_to(ROOT)}")

if errors:
    print("CORRUPT STATE source validation FAILED:")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print("CORRUPT STATE source validation passed.")
print("Note: this is a static sanity check, not a Unity compile or Android device test.")

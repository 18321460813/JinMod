import glob, io, os
for p in glob.glob(os.path.join(os.environ["TEMP"], "vfx1", "**", "*.cs"), recursive=True):
    print("===", os.path.basename(p), "===")
    for line in io.open(p, encoding="utf-8"):
        s = line.strip()
        if any(k in s for k in ("AnimPlayerAttackIfNecessary", "AnimArchitectAttackIfNecessary",
                                "GetHeavyAttackDelayIfApplicable", "SetAnimationTrigger", '"attack')):
            print("   ", s)
    print()
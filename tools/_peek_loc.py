PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
with open(PCK, "rb") as fh:
    fh.seek(0x74ee0dab - 400)
    blob = fh.read(800)
print(blob.decode("utf-8", "ignore"))
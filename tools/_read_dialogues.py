import glob, os
from docx import Document

d = r"C:\Users\冯四友\Desktop\琴恩对话"
for p in sorted(glob.glob(os.path.join(d, "*.docx"))):
    doc = Document(p)
    print("=" * 60)
    print(os.path.basename(p), f"段落 {len(doc.paragraphs)}")
    for i, para in enumerate(doc.paragraphs[:20]):
        t = para.text
        if t.strip():
            print(f"  [{i}] {t}")
    print()
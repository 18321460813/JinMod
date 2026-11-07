import imageio_ffmpeg, subprocess, os, shutil
ff = imageio_ffmpeg.get_ffmpeg_exe()
src = r"C:\Users\冯四友\Videos\Captures\Slay the Spire 2 2026-11-04 18-56-42.mp4"
out = r"C:\dev\JinMod\art_src\reference\_vid2"
if os.path.isdir(out): shutil.rmtree(out)
os.makedirs(out)
cmd = [ff, "-y", "-i", src, "-vf", "fps=10", os.path.join(out, "f_%03d.png")]
r = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
print("rc", r.returncode, "frames:", len(os.listdir(out)))
print((r.stderr or "")[-500:])
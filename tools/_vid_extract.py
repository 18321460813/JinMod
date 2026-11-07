import imageio_ffmpeg, subprocess, os, json
ff = imageio_ffmpeg.get_ffmpeg_exe()
src = r"C:\Users\冯四友\Videos\Captures\Slay the Spire 2 2026-11-04 18-46-05.mp4"
out = r"C:\dev\JinMod\art_src\reference\_vid"
os.makedirs(out, exist_ok=True)
# 取每 1/12 秒一帧，裁出角色所在区域（左侧），放大看
cmd = [ff, "-y", "-i", src, "-vf", "fps=12,crop=520:700:250:180", os.path.join(out, "f_%03d.png")]
r = subprocess.run(cmd, capture_output=True, text=True)
print("returncode", r.returncode)
print(r.stderr[-800:])
files = sorted(os.listdir(out))
print("frames:", len(files), files[:3])
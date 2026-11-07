from PIL import Image
p = r"C:\dev\JinMod\JinMod\images\charui\anim\idle_00.png"
im = Image.open(p)
print("尺寸:", im.size, im.mode)
bg = Image.new("RGB", im.size, (30,32,40))
bg.paste(im,(0,0),im)
bg.save(r"C:\dev\JinMod\art_src\reference\_idle_frame0.png")
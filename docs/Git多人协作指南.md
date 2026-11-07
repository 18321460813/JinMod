# Git 多人协作指南（新手向）

这份指南写给**没用过 Git 的人**，按顺序做就行。

---

## 一、先搞清楚：什么进仓库，什么不进

仓库只放**协作必需、体积可控**的东西。

| 进仓库 ✅ | 不进仓库 ❌ |
|---|---|
| `JinModCode/`（全部 C# 源码） | `art_src/`（299MB 参考素材） |
| `JinMod/`（图片、本地化、动画帧，33MB） | `dist/`（打包产物） |
| `docs/`（设计文档） | `backup/`（备份） |
| `tools/*.py`（工具脚本） | `tools/vgmstream/`（第三方程序，7MB） |
| 工程文件（`.csproj` / `.props` / `.sln` / `project.godot`） | `.godot/`（缓存，25MB） |
| `build.cmd` / `打包.cmd` 等脚本 | `bin/` / `obj/`（编译中间产物） |

**为什么**：Git 会保存每一次改动的完整历史，几百 MB 的素材会让仓库膨胀到几个 GB，克隆一次要几十分钟。

**参考素材怎么办**：放网盘（OneDrive / 百度网盘 / 阿里云盘）共享给协作者，需要时自己下载到本地 `art_src/`。

---

## 二、装 Git（每台电脑一次）

打开 PowerShell，执行：

```powershell
winget install --id Git.Git -e --source winget
```

装完**关掉所有终端再重开**，执行 `git --version` 能看到版本号就成了。

---

## 三、注册 GitHub 并建仓库

1. 打开 https://github.com 注册账号
2. 右上角 `+` → **New repository**
3. 填写：
   - **Repository name**：`JinMod`（或你想要的名字）
   - **Description**：随便写
   - **Private**（重要！这是 mod 项目，建议先私有）
   - **不要**勾选 "Add a README file"（我们本地已经有文件了）
4. 点 **Create repository**
5. 复制页面上给出的仓库地址，形如：
   ```
   https://github.com/你的用户名/JinMod.git
   ```

---

## 四、把本地项目变成仓库（只需做一次）

在 PowerShell 里执行（**注意第一行要 cd 到项目目录**）：

```powershell
cd C:\dev\JinMod

git init
git config user.name "你的名字"
git config user.email "你的邮箱@example.com"

git add .
git commit -m "初始提交：如月琴恩 mod 源码与素材"

git branch -M main
git remote add origin https://github.com/你的用户名/JinMod.git
git push -u origin main
```

第一次 `push` 会弹出浏览器要求登录 GitHub，按提示授权即可。

> 提交前可以先看 `git status`，确认列表里**没有** `art_src/`、`dist/` 这些目录。

---

## 五、邀请别人参与

1. 打开你的仓库页面
2. **Settings** → 左侧 **Collaborators**（GitHub 可能要求你输入密码确认）
3. **Add people** → 输入对方 GitHub 用户名或邮箱 → 选 `Write` 权限
4. 对方接受邮件邀请后就能推送代码了

---

## 六、协作者怎么参与（发给对方）

```powershell
# 1. 克隆到自己电脑
git clone https://github.com/你的用户名/JinMod.git
cd JinMod

# 2. 配置身份
git config user.name "他的名字"
git config user.email "他的邮箱"

# 3. 装依赖（编译）
dotnet build
```

---

## 七、日常工作流（记住这 5 条就够）

```powershell
# 1. 每天开工前：先拉取别人的改动
git pull

# 2. 改代码 / 改素材

# 3. 看看自己改了哪些文件
git status

# 4. 把改动存进本地仓库
git add .
git commit -m "说明你这次改了什么"

# 5. 推送到 GitHub
git push
```

**提交信息写清楚**，例如：

- `新增雪华尘卡牌`
- `修复月下冰楼冰寒叠加错误`
- `更新佩尔对话文本`

---

## 八、多人同时改同一个文件会冲突（重要！）

### 文本文件（.cs / .md / .json）冲突

Git 会提示冲突，打开文件会看到：

```
<<<<<<< HEAD
你的版本
=======
别人的版本
>>>>>>> 
```

处理方式：**手动改成最终要的样子**，删掉 `<<<<<<<` `=======` `>>>>>>>` 这三行，然后：

```powershell
git add .
git commit -m "解决冲突"
```

### 二进制文件（.png / .psd / .pck）冲突

**Git 无法合并二进制**，只能二选一。所以：

> **约定：同一个人不要在别人正在改的同一张图上同时动手。**
> 分工时按「文件归属」分，而不是按「功能」分。

---

## 九、建议的分工方式

| 谁 | 负责目录 |
|---|---|
| 你 | `JinModCode/` 里所有卡牌逻辑 + `docs/` |
| 美术 A | `JinMod/images/card_portraits/` 卡图 |
| 美术 B | `JinMod/images/charui/` 立绘与 UI |
| 剧情 C | `JinMod/localization/` 文本 + `docs/` 对话 |

按目录分工，冲突概率几乎为 0。

---

## 十、常见问题

**Q：`git push` 报错 `rejected`**
→ 别人先推了新东西。先 `git pull`，解决完冲突再 `git push`。

**Q：我改坏了，想回到上一次提交的状态**
```powershell
git checkout -- 文件名      # 只还原一个文件
git reset --hard HEAD       # 全部还原到上次提交（会丢弃未提交改动，慎用）
```

**Q：`art_src` 我确实想放进仓库**
不推荐。如果一定要，需要用 **Git LFS**（大文件存储），并且 299MB 会让每次克隆都很慢。

**Q：仓库要不要公开**
建议先 **Private**。这个 mod 用了大量 BBCF 素材，公开可能涉及版权问题；要公开前应先替换成自绘素材。

---

## 十一、给协作新人的一句话总结

> 开工先 `git pull`，改完 `git add .` + `git commit -m "说明"`，收工 `git push`。
> 别手动删 `.git` 文件夹，别直接改别人正在改的图。

# SWE303 Digital Media · Assignment 2

| 项目 | 成品或预览 | 可编辑工程 |
| --- | --- | --- |
| P1 · Trail Pulse 动态追踪 | [观看 MP4](Project%201/Export/TrailPulse.mp4) | [After Effects](Project%201/AE/) |
| P2 · TrailAR 图像识别 | [营地静态预览](Project%202/CampPreview.png) · [识别图](Project%202/TrailAR/Assets/Resources/ForestTrail.jpg) | [Unity + Vuforia](Project%202/TrailAR/) |
| P3 · First Light 原版 | [Windows 单关版](Project%203/Build/) | [North Ridge 工程](Project%203/Summit/) |
| P3 · First Light 扩展版 | [Windows 三关版](FirstLight-Three/Build/) | [三关工程](FirstLight-Three/Summit/) |

**下载与运行**　用 Code → Download ZIP 下载整个仓库并解压。在选定版本的 Build 文件夹内运行 FirstLight.exe，保留同级数据目录和运行库。Unity 工程使用 2022.3.62f1。

## P1 · 视频与素材

用 After Effects 2027 打开 TrailPulse.aep，若提示素材缺失，重新链接同目录的 second.mp4。tr.txt 保存逐帧追踪坐标，build.jsx 用于重建合成。[素材及来源链接](Project%201/Footage/) · [制作说明与署名](Project%201/AE/README.txt)

## P2 · 恢复 AR 工程

1. 从 [v1.0.0 附件](https://github.com/Raining777/SWE303-A2/releases/tag/v1.0.0) 下载 com.ptc.vuforia.engine-11.4.4.tgz，原样放进 Project 2/TrailAR/Packages/，与 manifest.json 同级。
2. 在 Unity Hub 打开 Project 2/TrailAR，按[原工程说明](Project%202/TrailAR/README.txt)配置自己的授权。密钥只保存在本机。
3. 在 Assets 下打开 CampPreview.unity 查看离线效果。实机演示用 ForestLive.unity，进入播放模式后向摄像头展示完整的横向识别图，另行录屏。

[Recording](Project%202/Recording/) 和 [AssetsSource](Project%202/AssetsSource/) 在归档时为空。静态预览不能代替实机录像。

## P3 · 版本选择

- [Project 3](Project%203/) 保留 North Ridge 单关版。
- [FirstLight-Three](FirstLight-Three/) 包含 North Ridge、Ember Pass、Glass Tide 三关。
- 两版分别打开各自的 Summit 工程。Assets/Ridge.unity 是场景，Summit.cs 是玩法脚本，Editor/RidgeBuild.cs 用于构建。项目根目录的 check 和 ridge 图片为运行截图。

## 归档范围

[Submission](Submission/) 在归档时为空。仓库记录本地工程状态，课程提交情况请以 Moodle 为准。

[文件清单](FILES.csv) 按相对路径列出文件用途、字节数、SHA-256 和存放位置。Unity 缓存、日志、用户设置、授权文件和含密钥的 VuforiaConfiguration.asset 留在本地。空目录用 .gitkeep 占位。第三方素材和 SDK 请遵循各自许可。

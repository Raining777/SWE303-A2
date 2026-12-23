TrailAR / Unity 2022.3.62f1 / Vuforia Engine 11.4.4
Local working project: open Assets/CampPreview.unity for an offline preview.
Assets/ForestLive.unity uses the webcam on Play. Use it only when ready. Exit Play Mode to stop. No automatic recording.
Show ForestTrail.jpg in landscape with all four edges visible. Nominal target width is 0.15 m. Adjust the ForestObserver width to match your physical image width before play. The model is visible on TRACKED and hides when tracking is lost.
The preview is not an AR demonstration. Live tracking, camera compatibility, and video recording are pending.
Image: frame at 8s, A Man Walking in the Mountain by Zlatin Georgiev, Pexels
https://www.pexels.com/video/a-man-walking-in-the-mountain-6719373/
Source backup only: excludes license, SDK binaries, and generated configuration. To restore, obtain the official add-vuforia-package-11-4-4.unitypackage from developer.vuforia.com. Extract its com.ptc.vuforia.engine-11.4.4.tgz to Packages beside manifest.json. Use your own Basic license in Vuforia Configuration, or put the key locally in UserSettings/TrailAR.license and run Trail > Configure live scene. Never share UserSettings or the generated VuforiaConfiguration.asset.
AI assistance: Codex scripted the model, scenes, Vuforia integration and edit-mode checks.

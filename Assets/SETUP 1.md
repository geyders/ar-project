# Налаштування в Unity з нуля

## 1. Проєкт
1. Unity Hub: встановити Unity 6 LTS з Android Build Support (SDK, NDK, OpenJDK).
2. New project з шаблону **Universal 3D**, назва ARProject.
3. Window > Package Manager: AR Foundation, Google ARCore XR Plugin, Input System.
4. Скопіювати з архіву папку Assets, а також README.md і .gitignore у корінь проєкту.
5. Window > TextMeshPro > Import TMP Essential Resources (у шрифті перевірити кирилицю).

## 2. Platform і Player Settings
- Build Profiles: Android > Switch Platform.
- XR Plug-in Management > Android: увімкнути **Google ARCore**.
- Player: Package Name `com.chnu.artour.<прізвище>`; Scripting Backend IL2CPP; ARM64.
- Graphics APIs: прибрати Vulkan, залишити OpenGLES3 (якщо ARCore-пакет не вимагає іншого).
- Minimum API Level: не нижче, ніж просить Project Validation.
- Active Input Handling: Input System Package.
- У URP Renderer (той, що для Mobile): Add Renderer Feature > **AR Background Renderer Feature**.
- Project Validation: виправити всі помилки.

## 3. Сцена Scenes/Main
- Видалити Main Camera. GameObject > XR > **AR Session** і **XR Origin (Mobile AR)**.
- На XR Origin: **AR Plane Manager** (Detection Mode: Horizontal; Plane Prefab: створити через GameObject > XR > AR Default Plane і зберегти в Prefabs) та **AR Raycast Manager**.
- На камері мають бути AR Camera Manager і AR Camera Background.
- Directional Light залишити.
- Створити порожній `AppControllers` і додати на нього всі скрипти, крім PlaceableObject.

## 4. Префаби (мінімум 3, зі свого варіанту)
Структура:

    Chair            (PlaceableObject + Box Collider; position 0, scale 1)
      Visual         (модель; підняти так, щоб низ був на y = 0)
      Marker         (плоский напівпрозорий диск під об'єктом, без Collider)

- У PlaceableObject заповнити Visual, Renderers, Material Variants (3 матеріали), Selection Marker.
- Collider має охоплювати модель.
- Матеріали: URP/Lit (Unlit не реагуватиме на освітлення).
- Реальний розмір: 1 unit = 1 м.

## 5. Індикатор
Плоский Quad (повернутий на 90° по X) з текстурою кільця всередині порожнього об'єкта `PlacementIndicator`. Collider видалити.

## 6. UI
Canvas (Screen Space - Overlay), Canvas Scaler: Scale With Screen Size, 1080x1920, Match 0.5.
EventSystem з **Input System UI Input Module**.

| Елемент | Якір | On Click |
|---|---|---|
| StateText (TMP) | зверху зліва | - |
| PlanesButton | зверху справа | PlaneController.TogglePlanes |
| DebugButton | зверху справа, нижче | LightEstimationController.ToggleDebug |
| DebugPanel з текстом | зверху зліва, нижче | - |
| ChooseButton | знизу зліва | ObjectSelectionScreen.Open |
| PlaceButton | знизу по центру | PlacementController.Place |
| FollowButton | знизу справа | CameraFollowController.ToggleFollow |
| ScanPopup «Проскануйте простір…» | центр | - |
| SelectionPanel (на весь екран) | stretch | - |
| у ній 3 картки з картинкою та назвою і кнопка «Назад» | центр | «Назад»: ObjectSelectionScreen.Close |

- У текстів і ScanPopup вимкнути **Raycast Target**, щоб вони не блокували жести.
- У SelectionPanel фон з Raycast Target увімкненим.
- SelectionPanel має бути останнім дочірнім елементом Canvas.
- Картки прив'язуються в списку Cards компонента ObjectSelectionScreen (On Click у картках не заповнювати).

## 7. Посилання в Inspector
Заповнити всі порожні поля скриптів на AppControllers. Scene Light = Directional Light.

## 8. Збірка
Увімкнути на телефоні USB debugging. Build Profiles: додати сцену Main, вимкнути Development Build, Build And Run.
Телефон має підтримувати ARCore.

## 9. Репозиторій
git init, commit, push на GitHub. Заповнити версії та джерела в README.
Разом із .meta-файлами, які створить Unity.

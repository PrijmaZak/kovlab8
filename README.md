# TrainingTrack8 — лабораторная работа № 8

Данные, оптимизация и выпуск приложения Unity: завершение «Учебной трассы» с
интерфейсом на Canvas, паузой через `Time.timeScale`, тремя независимыми слотами
сохранения (JsonUtility), миграцией данных старой версии и повторным использованием
эффектов через Object Pool, сравнение двух вариантов и сборка приложения для
Windows x86_64. Unity 6.3 LTS (6000.3.28f1), Input System 1.20.1, uGUI.

## Возможности

- **Canvas и RectTransform**: интерфейс строится `CanvasFactory` при Play;
  `CanvasScaler` в режиме Scale With Screen Size на 1280 × 720 c
  `matchWidthOrHeight = 0.5`; панели растягиваются якорями;
- **Пауза**: `GameSession.SetPaused` меняет `Paused` и `Time.timeScale`
  согласованно, управление запрещается через `CanMove`, перед переходом на другую
  сцену масштаб возвращается к единице;
- **Сохранение**: `SaveData` (JsonUtility, версия 2) — доступный уровень, два
  рекорда, громкость, эффекты, число финишей и дата записи; проверка
  `SaveRules.Validate`, снимок `SaveRules.Copy`, запись во временную копию
  `path + ".tmp"` и одна замена `File.Replace`;
- **Три слота**: `%USERPROFILE%\AppData\LocalLow\<user>\TrainingTrack8\Slots`
  (`Application.persistentDataPath/Slots`), индексы 0–2, пользователь видит 1–3;
- **Миграция**: `SaveCodec.MigrateV1` переносит сохранение версии 1
  (unlocked, bestLevel1/2) в текущий формат; будущая версия отклоняется;
- **Object Pool**: `BurstPool` (UnityEngine.Pool.ObjectPool) переиспользует
  эффект сбора: прогрев `poolWarmup`, лимит `maxRetained`, сравнение
  «пул против создания и удаления» по 20 группам по 4 эффекта;
- **Сборка**: `BuildWindows` (меню Практикум/ЛР 8) — StandaloneWindows64,
  сцены Menu, Track01, Track02 → `Builds/Windows/TrainingTrack.exe`.

## Запуск

1. Unity Hub → Add project from disk → папка `TrainingTrack8`, редактор 6000.3.28f1.
2. Откройте `Assets/Scenes/Menu` и нажмите Play: выберите слот, создайте игру,
   сохраните, запустите уровень 1.
3. Управление: WASD/стрелки; Esc — пауза/меню; R — новая попытка.
4. Пример паузы: сцена `PauseDemo` (пробел).

## Проверки

Меню **Практикум/ЛР 8**:
- «Проверить сохранения» — 41 сценарий: новая игра, версии, рекорды, миграция,
  слоты, повреждённые и будущие версии, временные копии;
- «Открыть папку сохранений», «Поместить учебную копию в слот 3»;
- «Собрать для Windows» — сборка exe и её проверка.

## Состав

```
Assets/Scenes/Menu.unity, Track01.unity, Track02.unity, PauseDemo.unity, ForceDemo.unity
Assets/Resources/TrackSettings.asset   ScriptableObject с настройками
Assets/Resources/CollectTone.wav       звук сбора
Assets/Resources/BurstMaterial.mat      материал эффекта
Assets/Scripts/GameSession.cs          общее состояние игры и пауза (TODO реализован)
Assets/Scripts/CanvasFactory.cs        построение Canvas и масштабирование (TODO реализован)
Assets/Scripts/BurstPool.cs            Object Pool эффектов (TODO реализованы)
Assets/Scripts/PooledBurst.cs          один экземпляр эффекта (готово)
Assets/Scripts/SaveData.cs             форматы версии 1 и 2
Assets/Scripts/SaveRules.cs            проверка, копия, запись результата (TODO реализован)
Assets/Scripts/SaveCodec.cs            чтение, запись и миграция (TODO реализован)
Assets/Scripts/SlotStore.cs            три слота с временной копией (TODO реализованы)
Assets/Scripts/LevelController.cs, PilotMotor.cs, Pickup.cs, Barrier.cs, RunState.cs
Assets/Scripts/SceneRouter.cs, FollowCamera.cs, TrainingSurface.cs
Assets/Scripts/RunPanel.cs             меню, HUD, пауза, настройки и подтверждения
Assets/Scripts/PauseDemo.cs            учебная сцена паузы
Assets/Editor/LabChecks.cs             проверки и сборка (меню Практикум)
docs/ЛР8_Отчет.docx                    отчёт по работе
Builds/Windows/TrainingTrack.exe       собранное приложение
```

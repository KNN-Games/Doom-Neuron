Uwagi co do diagramu: 
- jest zrobiony na podstawie wersji kodu z 21.12.2026 (do mergu refactor UI manager)
- pominąłem funkcje i fields, które nie mają związku z resztą diagramu (np. funkcje wpisywania komend do in-game konsoli w CheatsManager.cs)
- DeviceType jest wewnątrz klasy InputManager, ale na mermaid to wygląda tak samo jakby był oddzielną klasą
- UI działa na podstawie bardzo wielu małych klas (slidery opcji, wyspecjalizowane przyciski, ekrany do wyboru itp.) i dodanie ich wszystkich zrobiłoby, że diagram byłby gigantyczny i nieczytelny. Ogólnie działają w ten sposób, że większe panele (np. ekran wyboru save slota) dziedziczą od UIScreen, a mniejsze korzystają z pasującącą do nich klasą - slider opcji korzysta z SettingsService itp.
```mermaid
classDiagram
    direction TB

    class MonoBehaviour {<<UNITY COMPONENT>>}

    class Singleton~T~ {
    <<Abstract>>
    +Instance$ T
    }
    MonoBehaviour <|-- Singleton~T~

    class MusicHandler {
    +SetMusic(AudioClip clip)
    }
    Singleton~T~ <|-- MusicHandler

    class GameManager {
    +State
    +StateChanged : Action~GameState~
    -pauseSources
    +RequestPause(object source)
    +ReleasePause(object source)
    +PlayerDied()
    +PlayerRevived()
    }
    CheatsManager ..> GameManager
    UIManager ..> GameManager
    PlayerController ..> GameManager
    PlayerHealth ..> GameManager
    InputManager ..> GameManager
    
    Singleton~T~ <|-- GameManager

    class SaveManager {
    +Save()
    +Load()
    +DeleteSave()
    }
    SaveManager ..> GameManager
    SaveManager ..> PlayerController
    CheatsManager ..> SaveManager
    SaveManager ..> SaveData
    GameManager ..> SaveManager

    class SaveData {
    <<Serializable>>
    +ManyPrimitiveFields
    +CollectData()
    }
    SaveData ..> SaveManager
    SaveData ..> GameManager
    SaveData ..> PlayerController
    
    Singleton~T~ <|-- SaveManager

    class CheatsManager {
    -/IsPlayerPresent : bool
    +/IsConsoleActive : bool
    +ToggleConsole()
    }
    Singleton~T~ <|-- CheatsManager
    CheatsManager ..> PlayerController
    InputManager ..> CheatsManager

    class InputManager {
    +CurrentDeviceType
    +DeviceChanged event
    +OnConfirmPressed event
    }
    CheatsManager ..> InputManager : OnConfirmPressed
    PlayerController ..> InputManager : OnDeviceChanged, OnInputFunctions, IsGamepad
    InputManager -- DeviceType : DeviceType jest w InputManager
    InputManager ..> UIManager
    Singleton~T~ <|-- InputManager

    class UIManager {
    -openScreens : List~UIScreen~
    -settings : UISettings
    }
    UIManager ..> UISettings
    Singleton~T~ <|-- UIManager

    class DeviceType["InputManager.DeviceType"] {
    <<enumeration>>
    Keyboard
    Xbox
    PlayStation
    GenericGamepad
    }

    class GameState {
    <<enumeration>>
    MainMenu
    Loading
    Playing
    Paused
    Dead
    }
    GameManager ..> GameState

    class PlayerController {
    +moveInput
    +lookInput
    -ApplySettings(GameSettings s, bool isPreview)
    -UpdateSensitivity()
    +Teleport(Vector3 position, Vector3 rotation, bool resetVelocity = true)
    +Jump()
    }
    InputManager ..> PlayerController
    Singleton~T~ <|-- PlayerController
    class PlayerHealth {
    +/IsDead : bool
    }
    Singleton~T~ <|-- PlayerHealth

    class ScriptableObject {<<UNITY COMPONENT>>}
    
    class UISettings {
    -ReferencesToUI
    }
    ScriptableObject <|-- UISettings
    
    class UIScreen {
    +Open()
    +Close()
    }
    UIScreen ..> UIManager
    UIManager ..> UIScreen
    MonoBehaviour <|-- UIScreen
    UIManager "1" o-- "0..*" UIScreen : openScreens

    class GameSettings {
    <<Serializable>>
    +ManyPrimitiveFields
    +Validate()
    }
    SettingsService ..> GameSettings

    class SettingsApplier {
    -Apply(GameSettings setting, bool isPreview)
    }
    SettingsApplier ..> SettingsService
    MonoBehaviour <|-- SettingsApplier

    class SettingsService {
    +Instance SettingService
    + Current : GameSettings
    + Changed : event Action~GameSettings, bool~
    +Preview()
    +Save()
    +Revert()
    -WriteToDisk()
    -LoadFromDisk()
    }

    CheatsManager ..> PlayerHealth
    CheatsManager ..> SettingsService
    PlayerController ..> SettingsService : OnChanged
    SaveManager ..> InputManager

```
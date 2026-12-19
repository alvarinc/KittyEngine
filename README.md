# client-server 3D Engine in dotnet WPF

### How to use

Start `KittyEngine.SampleServer`. Then start `KittyEngine.SampleWPFClient`

For use an other map, change `KittyEngine.SampleMaps.MapNames` value in file `src\KittyEngine.SampleServer\StartupBehavior.cs`

### Commands

- Full screen is available by press `F11`

- Move with mouse and keyboard `Q`, `S`, `D`, `Z`

- Jump by press `Space`

- Quit by press `Esc` to open the in-game menu.

### Technical overview
Key concepts:
- Use `Clean Architecture` design.
- Client / Server runtime separation
- Designed for support multiple client application types (here, we have a Wfp client, and a very limited Console client)
- Multiplayer support

Future enhancements:
- Better Wpf demo application
- Minecraft like players with walking animations
- Better map management
- webapp client in React

### Screenshoots

![Logon screen](docs/sample-01.png)

![DefaultTestMap](docs/sample-02.png)

![DarkCastleM4](docs/sample-03.png)

![DarkCastleM4](docs/sample-04.png)

![DarkCastleM2](docs/sample-05.png)

![DarkCastleM2](docs/sample-06.png)

![DarkCastleM3](docs/sample-07.png)

![DarkCastleM3](docs/sample-08.png)


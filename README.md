# KROMA

KROMA is a Windows desktop lighting utility for Sony DualSense and DualSense Edge controllers connected over USB.

## Features
- Solid RGB colours
- Smooth rainbow animation
- Smooth multi-colour cycling
- Brightness and animation speed controls
- Save and load JSON lighting profiles
- Automatic USB controller detection and reconnect
- Supports DualSense (054C:0CE6) and DualSense Edge (054C:0DF2)

## Requirements
- Windows 10/11
- .NET 8 Desktop Runtime (the release build is self-contained)
- A DualSense or DualSense Edge connected by USB

## Build
Open `KROMA.sln` in Visual Studio 2022 with the .NET desktop workload, or run:

```powershell
dotnet restore
dotnet build KROMA/KROMA.csproj -c Release
```

## Run
```powershell
dotnet run --project KROMA/KROMA.csproj
```

## Controller notes
KROMA sends the documented DualSense USB output report (report ID 0x02) to control the lightbar. The controller must remain connected for animations to continue. The controller does not expose a supported way to store custom animated profiles in its firmware, so saved KROMA profiles are stored on the PC and reapplied when the controller reconnects.

The app only writes lightbar RGB values. It does not change firmware, adaptive-trigger settings, or controller button mappings.

## Safety / compatibility
This project is community software and is not affiliated with or endorsed by Sony. Hardware and firmware revisions may behave differently. Close other controller-remapping or LED-control utilities while testing to avoid competing output reports.

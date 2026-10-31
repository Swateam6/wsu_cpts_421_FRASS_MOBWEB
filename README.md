****LATEST CODE IS IN TEST BRANCH DUE TO FORKING****

# Flex Forest Cruiser

The project is an app for recording forestry data and transferring it to the wider FRASS system.

## Additional Information

The Flex Cruiser mobile app is the resutl a Spring 2026 - Fall 2026 WSU capstone project. As a team of students, we worked closely with D&D larix representative Dr. William Schlosser, culminating in a cross-platform, offline-capable data collection app for forestry.

## Installation

The app can be downloaded for android via the FRASS website, requiring a FRASS account. iOS downloads will be available after the full release.

For both Android and IOS. You must enable loading of outside apps.

## Building from Source

### Prerequisites

- dotnet 9.0

#### Android

- Android SDK

#### iOS

- Macbook with Xcode installed and an Apple Developer Account

### Steps

1. Clone the repository and switch to the `test` branch.

    ```bash
    git clone git@github.com:Swateam6/wsu_cpts_421_FRASS_MOBWEB.git
    git checkout test
    ```

2. Open the solution in your preferred IDE and select a target device.

3. Build and run the project.

#### Helpful documentation

- <https://learn.microsoft.com/en-us/dotnet/maui/android/device/setup?view=net-maui-10.0>
- <https://learn.microsoft.com/en-us/dotnet/maui/ios/cli?view=net-maui-10.0>

## Functionality

- Upload/Download Cruise Data from FRASS
- FVS Habitat Type Inference logic
- Out-of-order tree data collection
- Call trees in/out depending on limited distance
- Perform cruises entirely offline

## Known Problems

- Limited UI
- Habitat Type screen not currently connected to backend.

## Contributing

- No contributions are sought from the public currently.

## Additional Documentation

FRASS One Drive :  https://1drv.ms/f/c/8f46086e05d76bc9/IgDJa9cFbghGIICPagAAAAAAAeCNBxCHezacglTbmifTTTA?e=846y8l

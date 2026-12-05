# Sprint 6 Report (11/1-12/4)

## Video Link
https://youtu.be/xAnrj3OUQVA

## What's New (User Facing)
 * Voice dictation
 * Plot modification pickers
 * Habitat typing for plots/stand
 * Cruise builder on website
 * Cruise upload/download

## Work Summary (Developer Facing)
This sprint we focused on connecting the mobile app and website workflows while tightening up how cruise data is saved and synced. One of our biggest hurdles was fixing state carryover bugs when switching between plots or editing tree records, which we solved by isolating per-plot data in DataService and forcing UI screens to reset on load. We also had to work around platform quirks with speech-to-text permissions, align our JSON and SQLite schemas so cruises could upload and download cleanly between the app and the website, and sort out keystore signing and Git LFS issues to package a working Release APK. Overall, the main takeaway for our team was testing Release builds on physical devices earlier and keeping data boundaries strict between screens.

## Unfinished Work
Lidar-DBH Estimation, PNG plot photo HTTP POST Uploading

## Completed Issues/User Stories
Here are links to the issues that we completed in this sprint:

 * https://github.com/Swateam6/wsu_cpts_421_FRASS_MOBWEB/issues/60
 * https://github.com/Swateam6/wsu_cpts_421_FRASS_MOBWEB/issues/57
 * https://github.com/Swateam6/wsu_cpts_421_FRASS_MOBWEB/issues/55
 * https://github.com/Swateam6/wsu_cpts_421_FRASS_MOBWEB/issues/61


 
 ## Incomplete Issues/User Stories
 Here are links to issues we worked on but did not complete in this sprint:
 
 * https://github.com/Swateam6/wsu_cpts_421_FRASS_MOBWEB/issues/59 <<Feature time constraints and necessity>>
 
 


## Code Files for Review
Please review the following code files, which were actively developed during this sprint, for quality:
 * [CruisePackage.cs]https://github.com/Swateam6/FlexCruiser/blob/test/Services/CruisePackage.cs
 * [CruisePackageFormatter.cs]https://github.com/Swateam6/FlexCruiser/blob/test/Services/CruisePackageFormatter.cs
 * [TreeHeightEntryPage.xaml.cs](https://github.com/Swateam6/FlexCruiser/blob/test/Screens/DataEntrySubsystems/TreeHeightEntryPage.xaml.cs)
 * [PlotSetupPickers.xaml.cs]        https://github.com/Swateam6/FlexCruiser/blob/test/Screens/DataEntrySubsystems/PlotSetupPickers.xaml.cs
 * [PlotHabitatTypeScreen.xaml.cs]        https://github.com/Swateam6/FlexCruiser/blob/test/Screens/PlotHabitatTypeScreen.xaml.cs
 * [HabitatTypeSummaryScreen.xaml.cs]        https://github.com/Swateam6/FlexCruiser/blob/test/Screens/HabitatTypeSummaryScreen.xaml.cs
 
## Retrospective Summary
Here's what went well:
  * Feature integration
  * Debugging
  * Progress report and communication
 
Here's what we'd like to improve:
   * Planning Schedules
   * Deployment Process
   
  
Here are changes we plan to implement in the next sprint:
   * N/A
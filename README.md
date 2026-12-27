# CookBook

Sample application for the ICS and IW5 courses. Each folder contains a complete application that can be opened and run on its own.

| Folder | Content | Purpose |
|---|---|---|
| [`1-simple`](1-simple) | console and domain, data in memory | start of ICS |
| [`2-clean-services`](2-clean-services) | Clean Architecture with ordinary services, EF Core, MAUI | mandatory base of the ICS project |
| [`3-clean`](3-clean) | adds MediatR, CQRS, Gridify, AutoMapper, domain events, outbox and Web API | optional extension in ICS |
| `4-web` | MAUI and Blazor clients on top of the Web API, modules and permissions | IW5, not ready yet |

## Differences between versions 1 and 2

| | `1-simple` | `2-clean-services` |
|---|---|---|
| Broken rule | `CookBookException` is thrown | `Result` with an error is returned |
| Rules for a name or an amount | checked in the entity constructor | value object, for example `RecipeName` |
| Data | list in memory (`RecipeBook`) | database accessed by EF Core and repositories |
| Link from a recipe to an ingredient | object reference | `IngredientId` |
| User interface | console | MAUI |

To run version 1, use `dotnet run --project src/CookBook.ConsoleApp` in the `1-simple` folder.

## Differences between versions 2 and 3

| | `2-clean-services` | `3-clean` |
|---|---|---|
| Entity ids | `Guid` | separate type for each entity, for example `RecipeId` |
| Application layer | `RecipeService`, `IngredientService` | commands, queries and their handlers |
| Saving changes | the service calls `SaveChangesAsync` | `UnitOfWorkBehavior` after a successful command |
| Filter, sorting and paging | LINQ written by hand | Gridify, the fields are listed in `GridifyMapper` |
| Response from an entity | `Select` written by hand | AutoMapper, the differences are listed in `MappingProfile` |
| Reactions to changes | none | domain events and outbox |
| View models call | a service method | `IMediator` |

In version 3, a client of the Web API sends the filter as a text:

```
GET /recipe?filter=name=*soup/i,duration<=00:30:00&orderBy=duration desc&page=1&pageSize=10
```

`=*` means contains, `/i` ignores case and a comma means "and". The complete syntax is in the [Gridify documentation](https://alirezanet.github.io/Gridify/guide/filtering). An unknown field or a wrong value ends with 400.

## Running the MAUI application without building it

The workflow [Packages](.github/workflows/packages.yml) builds versions 2 and 3 for Windows, Android and the simulator of iOS. Run it by hand in the tab Actions and download the packages from the result of the run. A tag like `v1.0` creates a release with the packages for Windows and Android.

- **Windows:** unpack the folder and run `CookBook.Presentation.MauiApplication.exe`. .NET is included. Windows warns that the author is unknown, because the application is not signed.
- **Android:** copy the `.apk` file to a phone and open it. The phone asks to allow the installation. The screens are designed for a computer, so use a tablet or a phone in landscape. The menu *File* does not exist on Android, so only the recipes are reachable there.
- **iOS:** only for the simulator on a Mac with Apple Silicon and Xcode: unpack the file, drag `CookBook.app` into a running simulator. A real iPhone or iPad accepts only a signed application, which needs an Apple developer account. The layout does not fit an iPad in portrait and the numbers of pages are missing under the list.

Android and iOS are switched off in the ordinary build. You do not need their workloads, SDK, an emulator, a Mac or Visual Studio. The Release build keeps the database in the data folder of the user, the Debug build next to the source code.

To build Android on your computer, install its tools (about 4 GB) and switch it on by a property:

```sh
dotnet workload install maui-android
cd 2-clean-services
dotnet build src/CookBook.Presentation.MauiApplication -t:InstallAndroidDependencies -p:BuildAndroid=true -p:AndroidSdkDirectory=/full/path/android -p:JavaSdkDirectory=/full/path/jdk -p:AcceptAndroidSDKLicenses=True
dotnet publish src/CookBook.Presentation.MauiApplication -p:BuildAndroid=true -p:AndroidSdkDirectory=/full/path/android -p:JavaSdkDirectory=/full/path/jdk
```

iOS can be built only on a Mac. The workload needs one exact version of Xcode, the workflow shows a pair that works:

```sh
dotnet workload install maui-ios
dotnet build src/CookBook.Presentation.MauiApplication --runtime iossimulator-arm64 -p:BuildIos=true
```

## Changing the code

Version 1 is independent. A file that exists in both versions 2 and 3 should be identical. Exceptions are listed in `tools/different-files.txt`.

1. Change the shared file in `2-clean-services`.
2. Run `dotnet run tools/versions.cs -- sync` to copy it to `3-clean`.
3. Run `dotnet run tools/versions.cs` to check that the versions differ only where they should.
4. Run the tests of all affected versions.

CI runs the check and the tests for every pull request: everything except MAUI on Linux, the MAUI build and tests on Windows.

Code, comments and documentation in this repository are written in English.

## License

[GNU General Public License v3.0](LICENSE), the same as the [ICS course repository](https://github.com/nesfit/ICS).

MediatR and AutoMapper, used in version 3, are no longer released under the MIT license, but under the [Reciprocal Public License 1.5 or a commercial license](https://luckypennysoftware.com/license). Check it before you use them in your own product.

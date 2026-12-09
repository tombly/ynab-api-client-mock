# YNAB.API.Client.Mock

A mock of the [YNAB.API.Client](https://github.com/tombly/ynab-api-client). Currently includes basic support for getting a plan, a list of accounts, and a list of transactions.

## Usage

Add the nuget to your app:

```shell
dotnet add package Ynab.Api.Client.Mock
```

Import the namespace, instantiate a mock, and call a method.

```csharp
using Ynab.Api.Client.Mock;

...

var mock = new YnabApiClientMock();
var plans = mock.GetPlansAsync();
```

## Versions

The mock's major version follows the client's: 3.x mocks `Ynab.Api.Client` 3.x (YNAB API v1.95.0).

## Releasing

Push a tag that is the csproj `<Version>` with a `v` in front (`git tag v3.0.0 && git push origin v3.0.0`). `.github/workflows/release.yml` builds, seeds the mock, packs, and pushes to nuget.org with Trusted Publishing, so no API key is stored anywhere; it needs the nuget.org policy for this repo (`release.yml`, environment `nuget`) and the `NUGET_USER` repo secret.

## License

Copyright (c) 2026 Tom Bulatewicz

Licensed under the MIT license
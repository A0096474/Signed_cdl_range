# SignedCdlRange

SignedCdlRange is a lightweight cAlgo (cTrader) indicator that plots a signed histogram of candle ranges. It outputs positive histogram bars for bullish candles and negative histogram bars for bearish candles when the candle range (in pips) exceeds a configurable threshold.

## Features

- Outputs two histogram series: `Positive Range` (lime) and `Negative Range` (red).
- Only shows ranges that exceed a user-configurable threshold (in pips).
- Minimal, single-file indicator implemented in C# for cAlgo.

## Files

- `SignedCdlRange.cs` — main indicator source (placed in the `SignedCdlRange` project).

## Parameters

- `Threshold (in pips)` — default: `0.8`. Only candles where range / `Symbol.PipSize` > `Threshold` are shown.

## Build

Requirements:

- .NET 6 SDK
- cTrader / cAlgo environment to install the compiled indicator

To build from the repository root run:

```powershell
dotnet build SignedCdlRange.sln
```

Or use the provided VS Code task `build` (runs `dotnet build`).

## Install / Use

1. Build the project to produce the indicator assembly.
2. Copy the compiled DLL from `SignedCdlRange/bin/Debug/net6.0/` into your cAlgo/Indicators folder or load the project into cTrader's Automate (Indicators) and compile there.
3. Add the `SignedCdlRange` indicator to a chart; adjust the `Threshold` parameter as needed.

## How it works (brief)

For each bar the indicator calculates:

- `range = High - Low`.
- If `range / Symbol.PipSize > Threshold`, the indicator assigns `range` to `Positive Range` when `Close >= Open`, or `-range` to `Negative Range` when `Close < Open`.

This produces positive histogram bars for bullish bars above the threshold and negative bars for bearish bars.

## Contributing

Contributions and improvements are welcome. Open an issue or submit a pull request.

## License

Specify a license for the project (e.g., MIT) or contact the project owner.

## Contact

Author: project repository owner

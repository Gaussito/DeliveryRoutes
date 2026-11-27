
$ErrorActionPreference = "Stop"

Set-Location (Join-Path $PSScriptRoot "..")

$passed = 0
$failed = 0

Write-Host "========================================"
Write-Host "       DELIVERY ROUTES - TEST SUITE"
Write-Host "========================================"

# Build the project before running tests.
dotnet build

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed." -ForegroundColor Red
    exit 1
}

$tests = @(
    @{
        Name = "Original city"
        City = "city.txt"
        Packages = "packages.txt"
        Start = "D"
        ExitCode = 0
        Expected = "Recorrido total: 31.59 km"
    },
    @{
        Name = "Mini city"
        City = "city_mini.txt"
        Packages = "packages_mini.txt"
        Start = "A"
        ExitCode = 0
        Expected = "Recorrido total: 2.44 km"
    },
    @{
        Name = "Comments, spaces and unordered tasks"
        City = "Tests/city_valid.txt"
        Packages = "Tests/packages_valid.txt"
        Start = "A"
        ExitCode = 0
        Expected = "Recorrido total: 2.44 km"
    },
    @{
        Name = "Invalid city format"
        City = "Tests/city_invalid_format.txt"
        Packages = "packages_mini.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Expected four comma-separated fields"
    },
    @{
        Name = "Invalid distance"
        City = "Tests/city_invalid_distance.txt"
        Packages = "packages_mini.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Distance must be a finite positive number"
    },
    @{
        Name = "Invalid street direction"
        City = "Tests/city_invalid_direction.txt"
        Packages = "packages_mini.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Direction must be OneWay or TwoWay"
    },
    @{
        Name = "Duplicate street"
        City = "Tests/city_duplicate.txt"
        Packages = "packages_mini.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Duplicate street"
    },
    @{
        Name = "Unknown package location"
        City = "city_mini.txt"
        Packages = "Tests/packages_unknown_location.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Unknown location"
    },
    @{
        Name = "Invalid package action"
        City = "city_mini.txt"
        Packages = "Tests/packages_invalid_action.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Action must be Pickup or Delivery"
    },
    @{
        Name = "Invalid package ID"
        City = "city_mini.txt"
        Packages = "Tests/packages_invalid_id.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Package ID must be a positive integer"
    },
    @{
        Name = "Duplicate pickup"
        City = "city_mini.txt"
        Packages = "Tests/packages_duplicate_pickup.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Duplicate pickup"
    },
    @{
        Name = "Duplicate delivery"
        City = "city_mini.txt"
        Packages = "Tests/packages_duplicate_delivery.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Duplicate delivery"
    },
    @{
        Name = "Missing pickup"
        City = "city_mini.txt"
        Packages = "Tests/packages_missing_pickup.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Missing pickup"
    },
    @{
        Name = "Missing delivery"
        City = "city_mini.txt"
        Packages = "Tests/packages_missing_delivery.txt"
        Start = "A"
        ExitCode = 1
        Expected = "Missing delivery"
    },
    @{
        Name = "Unreachable task locations"
        City = "Tests/city_unreachable.txt"
        Packages = "Tests/packages_unreachable.txt"
        Start = "A"
        ExitCode = 1
        Expected = "No path exists"
    },
    @{
        Name = "Unreachable from start"
        City = "Tests/city_unreachable.txt"
        Packages = "Tests/packages_unreachable.txt"
        Start = "C"
        ExitCode = 1
        Expected = "is not reachable from"
    },
    @{
        Name = "Invalid starting location"
        City = "city.txt"
        Packages = "packages.txt"
        Start = "ZZZ"
        ExitCode = 1
        Expected = "Invalid starting location"
    },
    @{
        Name = "Case-sensitive starting location"
        City = "city.txt"
        Packages = "packages.txt"
        Start = "d"
        ExitCode = 1
        Expected = "Invalid starting location"
    },
    @{
        Name = "Missing city file"
        City = "missing_city.txt"
        Packages = "packages.txt"
        Start = "D"
        ExitCode = 1
        Expected = "City file not found"
    },
    @{
        Name = "Missing package file"
        City = "city.txt"
        Packages = "missing_packages.txt"
        Start = "D"
        ExitCode = 1
        Expected = "Package file not found"
    }
)

foreach ($test in $tests) {

    $city = $test.City
    $packages = $test.Packages
    $start = $test.Start

    # Capture standard output and error output.
    $ErrorActionPreference = "Continue"

    $output = (
        dotnet run --no-build -- $city $packages $start 2>&1 |
        Out-String
    )

    $exitCode = $LASTEXITCODE

    $ErrorActionPreference = "Stop"

    $messageMatches = $output.Contains($test.Expected)

    $exitCodeMatches = $exitCode -eq $test.ExitCode

    if ($messageMatches -and $exitCodeMatches) {

        Write-Host "[PASS] $($test.Name)" `
            -ForegroundColor Green

        $passed++
    }
    else {

        Write-Host "[FAIL] $($test.Name)" `
            -ForegroundColor Red

        Write-Host "Expected: $($test.Expected)"
        Write-Host "Expected exit code: $($test.ExitCode)"
        Write-Host "Actual exit code: $exitCode"
        Write-Host $output

        $failed++
    }
}

Write-Host ""
Write-Host "========================================"
Write-Host "              TEST SUMMARY"
Write-Host "========================================"

Write-Host "Total tests: $($tests.Count)"
Write-Host "Passed: $passed" -ForegroundColor Green
Write-Host "Failed: $failed" -ForegroundColor Red

if ($failed -eq 0) {
    Write-Host "All tests passed successfully." `
        -ForegroundColor Green
    exit 0
}

exit 1

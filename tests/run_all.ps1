# ============================================================================
# Pelny test odtworzenia bazy, SQL, aplikacji i raportow (etap 6)
# Uruchomienie z katalogu glownego projektu:
#   powershell -ExecutionPolicy Bypass -File tests\run_all.ps1
# ============================================================================
$ErrorActionPreference = 'Continue'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
$outDir = Join-Path $root 'docs\generated'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$runner = Join-Path $root 'tools\SqlRunner\SqlRunner.csproj'
$failures = New-Object System.Collections.Generic.List[string]

# Uruchamia 'dotnet' z argumentami i przekierowuje stdout+stderr do pliku przez cmd.exe,
# aby uniknac komunikatow PowerShell NativeCommandError w logach.
function Invoke-DotnetToFile {
    param(
        [string[]]$Arguments,
        [string]$LogPath
    )
    $quoted = $Arguments | ForEach-Object {
        if ($_ -match '[\s"]') { '"' + ($_ -replace '"', '\"') + '"' } else { $_ }
    }
    $cmd = 'dotnet ' + ($quoted -join ' ') + ' > "' + $LogPath + '" 2>&1'
    & cmd.exe /c $cmd
    return $LASTEXITCODE
}

function Invoke-Sql {
    param(
        [string]$SqlFile,
        [string]$LogName,
        [switch]$TxRollback,
        [switch]$IgnoreErrors,
        [switch]$Quiet
    )
    $argsList = @('run', '--project', $runner, '-c', 'Release', '--no-build', '--', '--file', $SqlFile)
    if ($TxRollback) { $argsList += @('--tx', 'rollback') }
    if ($IgnoreErrors) { $argsList += '--ignore-errors' }
    if ($Quiet) { $argsList += '--quiet' }
    $log = Join-Path $outDir $LogName
    return (Invoke-DotnetToFile -Arguments $argsList -LogPath $log)
}

Write-Host '== 1. Odtworzenie bazy od zera =='
[void](Invoke-Sql 'sql\00_reset.sql' '00_reset_wynik.txt' -IgnoreErrors -Quiet)
if ((Invoke-Sql 'sql\01_schemat.sql' '01_schemat_wynik.txt' -Quiet) -ne 0) { $failures.Add('01_schemat.sql') }
if ((Invoke-Sql 'sql\02_dane.sql' '02_dane_wynik.txt' -Quiet) -ne 0) { $failures.Add('02_dane.sql') }
if ((Invoke-Sql 'sql\06_procedury.sql' '06_procedury_wynik.txt' -Quiet) -ne 0) { $failures.Add('06_procedury.sql') }
if ((Invoke-Sql 'sql\07_wyzwalacze.sql' '07_wyzwalacze_wynik.txt' -Quiet) -ne 0) { $failures.Add('07_wyzwalacze.sql') }

Write-Host '== 2. Weryfikacja schematu i danych =='
if ((Invoke-Sql 'tests\sql\01_weryfikacja_schematu.sql' '01_weryfikacja_schematu_wynik.txt') -ne 0) { $failures.Add('weryfikacja schematu') }
if ((Invoke-Sql 'tests\sql\02_weryfikacja_danych.sql' '02_weryfikacja_danych_wynik.txt') -ne 0) { $failures.Add('weryfikacja danych') }
$dane = (Get-Content (Join-Path $outDir '02_weryfikacja_danych_wynik.txt') -Raw -Encoding UTF8)
foreach ($zero in @('pytania_zamkniete_bez_odpowiedzi | 0', 'pytania_otwarte_z_odpowiedziami | 0', 'testy_bez_pytan | 0', 'grupy_bez_studentow | 0', 'niepublikowane_testy_z_podejsciami | 0', 'wyniki_niezgodne_z_odpowiedziami | 0')) {
    if ($dane -notmatch [regex]::Escape($zero)) { $failures.Add("kontrola danych: brak $zero") }
}

Write-Host '== 3. Zapytania i sekwencje DML =='
if ((Invoke-Sql 'sql\05_zapytania.sql' '05_zapytania_wynik.txt') -ne 0) { $failures.Add('05_zapytania.sql') }
if ((Invoke-Sql 'sql\03_sekwencje_dodawanie.sql' '03_sekwencje_dodawanie_wynik.txt' -TxRollback) -ne 0) { $failures.Add('03_sekwencje_dodawanie.sql') }
if ((Invoke-Sql 'sql\04_sekwencje_modyfikacje_usuwanie.sql' '04_sekwencje_modyfikacje_usuwanie_wynik.txt' -TxRollback) -ne 0) { $failures.Add('04_sekwencje_modyfikacje_usuwanie.sql') }

Write-Host '== 4. Procedury i wyzwalacze =='
if ((Invoke-Sql 'sql\08_demo_4b.sql' '08_demo_4b_wynik.txt' -TxRollback) -ne 0) { $failures.Add('08_demo_4b.sql') }
$negCode = Invoke-Sql 'tests\sql\03_testy_4b_negatywne.sql' '03_testy_4b_negatywne_wynik.txt' -TxRollback -IgnoreErrors
if ($negCode -ne 0) { $failures.Add('testy negatywne 4b') }
$neg = (Get-Content (Join-Path $outDir '03_testy_4b_negatywne_wynik.txt') -Raw -Encoding UTF8)
foreach ($state in @('75006', '75002', '75008', '75021', '75022', '75023', '75102', '75103', '75104', '75202', '75205', '75204', '75207', '75208', '75209', '75210')) {
    if ($neg -notmatch ("ERROR \[" + $state + "\]")) { $failures.Add("brak oczekiwanego bledu $state w testach negatywnych") }
}
if ((Invoke-Sql 'tests\sql\04_weryfikacja_4b.sql' '04_weryfikacja_4b_wynik.txt') -ne 0) { $failures.Add('04_weryfikacja_4b.sql') }

Write-Host '== 5. Testy repozytoriow aplikacji =='
$appLog = Join-Path $outDir 'testy_aplikacji_wynik.txt'
$appCode = Invoke-DotnetToFile -Arguments @('run', '--project', 'tests\aplikacja\SystemGenerowaniaTestow.Testy\SystemGenerowaniaTestow.Testy.csproj', '-c', 'Release') -LogPath $appLog
if ($appCode -ne 0) { $failures.Add('testy repozytoriow aplikacji') }

Write-Host '== 6. Generowanie raportow przykladowych =='
$rapLog = Join-Path $outDir 'raporty_generacja_wynik.txt'
$rapCode = Invoke-DotnetToFile -Arguments @('run', '--project', 'tools\GeneratorRaportow\GeneratorRaportow.csproj', '-c', 'Release') -LogPath $rapLog
if ($rapCode -ne 0) { $failures.Add('generator raportow') }

Write-Host ''
if ($failures.Count -eq 0) {
    Write-Host 'WYNIK: WSZYSTKIE TESTY PRZESZLY.'
    exit 0
}
Write-Host 'WYNIK: BLEDY:'
$failures | ForEach-Object { Write-Host (' - ' + $_) }
exit 1

# Dot-source from the repository root.
# Never prints credentials.

$source = [Environment]::GetEnvironmentVariable(
    'EQUIPMENTBORROWING_CONNECTION_STRING',
    'User'
)

if ([string]::IsNullOrWhiteSpace($source)) {
    throw 'Missing User-scoped development connection configuration.'
}

$b = [System.Data.Common.DbConnectionStringBuilder]::new()

$b.set_ConnectionString($source)

$server = $null

foreach ($key in @('Host', 'Server', 'Data Source')) {
    if ($b.ContainsKey($key)) {
        $server = ([string]$b.get_Item($key)).Trim()
        break
    }
}

if ($server -notin @('localhost', '127.0.0.1', '::1')) {
    throw 'Lab 6 tests require local PostgreSQL.'
}

foreach ($key in @('Database', 'Initial Catalog')) {
    if ($b.ContainsKey($key)) {
        $b.Remove($key) | Out-Null
    }
}

$b.set_Item(
    'Database',
    'equipment_borrowing_lab6_acceptance'
)

$env:EQUIPMENTBORROWING_CONNECTION_STRING =
    $b.get_ConnectionString()

Write-Host 'Lab 6 test configuration set for this terminal only.'
Write-Host 'Dedicated database: equipment_borrowing_lab6_acceptance.'

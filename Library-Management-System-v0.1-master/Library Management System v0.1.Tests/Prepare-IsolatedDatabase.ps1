param(
    [string] $Server = '(localdb)\MSSQLLocalDB',
    [string] $Database = ('LibraryDB_Phase21_Test_' + (Get-Date -Format 'yyyyMMdd') + '_01')
)
$ErrorActionPreference = 'Stop'
if ($Database -notmatch '^LibraryDB_Phase21_Test_[0-9]{8}_[0-9]{2}$') {
    throw 'Use a new LibraryDB_Phase21_Test_YYYYMMDD_NN database name.'
}
$command = Get-Command sqlcmd.exe -ErrorAction SilentlyContinue
$sqlcmdPath = if ($command) { $command.Source } else { 'C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE' }
if (!(Test-Path -LiteralPath $sqlcmdPath)) { throw 'Install Microsoft sqlcmd before preparing the isolated database.' }
$schemaPath = Join-Path $PSScriptRoot '..\Library Management System v0.1\Database\CreateEmptySchema.sql'
if (!(Test-Path -LiteralPath $schemaPath)) { throw 'The inspected empty schema script is missing.' }
# The strict name validation makes these identifiers safe. Refuse all existing databases.
$createSql = "IF DB_ID(N'$Database') IS NOT NULL THROW 51021,'Choose a new isolated test database name. Existing databases are never reset.',1; CREATE DATABASE [$Database] COLLATE SQL_Latin1_General_CP1_CI_AS;"
& $sqlcmdPath -S $Server -E -b -d master -Q $createSql
if ($LASTEXITCODE -ne 0) { throw 'Database creation failed; no existing database was reset.' }
& $sqlcmdPath -S $Server -E -b -d $Database -i $schemaPath
if ($LASTEXITCODE -ne 0) { throw 'Schema creation failed. Inspect the new empty database; no automatic deletion is performed.' }
& $sqlcmdPath -S $Server -E -b -d $Database -Q "EXEC sys.sp_addextendedproperty @name=N'LMS_Phase21_Isolated_Test',@value=N'20261108';"
if ($LASTEXITCODE -ne 0) { throw 'The isolated-test marker could not be added.' }
Write-Output "Prepared $Database. Set LMS_TEST_CONNECTION_STRING in this shell before running the SQL tests. No existing records were copied."

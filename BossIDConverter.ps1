while ($true) {
    $id = Read-Host "`nEnter Character ID (8 hex digits, or Q to quit)"

    if ($id -eq "q") {
        break
    }

    $id = $id.Trim()

    if ($id -notmatch '^[0-9A-Fa-f]{8}$') {
        Write-Host "Invalid ID! Enter exactly 8 hexadecimal digits." -ForegroundColor Red
        continue
    }

    # Convert ID into the required text format
    $text = "c" + $id.Substring(0, 4)

    # Convert ASCII characters into UTF-16LE-style bytes
    $bytes = ($text.ToCharArray() | ForEach-Object {
        "{0:X2} 00" -f [byte][char]$_
    }) -join " "

    $output = @"
[[WorldChrMan]+1E648]+100:
  db $bytes

[[WorldChrMan]+1E648]+F0:
  dd #$id
  dd #$id
"@

    Write-Host "`n========== OUTPUT ==========" -ForegroundColor Cyan
    Write-Host $output -ForegroundColor Green
    Write-Host "===========================" -ForegroundColor Cyan

    $output | Set-Clipboard
    Write-Host "`nCopied to clipboard!" -ForegroundColor Yellow
}
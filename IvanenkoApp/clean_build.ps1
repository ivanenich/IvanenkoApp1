# Скрипт для очистки заблокированных файлов сборки

Write-Host "Очистка папок сборки..." -ForegroundColor Yellow

# Останавливаем процессы приложения, если они запущены
$processes = Get-Process | Where-Object { $_.ProcessName -like "*IvanenkoApp*" }
if ($processes) {
    Write-Host "Остановка процессов приложения..." -ForegroundColor Yellow
    $processes | Stop-Process -Force
    Start-Sleep -Seconds 2
}

# Очищаем папки obj и bin
if (Test-Path "obj") {
    Write-Host "Удаление папки obj..." -ForegroundColor Yellow
    Remove-Item -Path "obj" -Recurse -Force -ErrorAction SilentlyContinue
}

if (Test-Path "bin") {
    Write-Host "Удаление папки bin..." -ForegroundColor Yellow
    Remove-Item -Path "bin" -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "Очистка завершена! Теперь попробуйте пересобрать проект." -ForegroundColor Green


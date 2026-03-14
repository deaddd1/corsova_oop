@echo off
title Loot System RPG
color 0F

echo Перевірка файлів проекту...
dir *.csproj

echo.
echo Запускаємо гру...
dotnet run

echo.
echo ====================================
echo Програму завершено або сталася помилка!
echo ====================================
pause
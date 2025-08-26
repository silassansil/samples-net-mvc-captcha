@echo off
echo Building CaptchaPOC Docker image...

docker build -t captcha-poc .

if %errorlevel% neq 0 (
    echo Error building Docker image
    pause
    exit /b 1
)

echo.
echo Docker image built successfully!
echo.
echo To run:
echo docker run -p 8080:80 captcha-poc
echo.
echo Then access: http://localhost:8080
echo.
pause

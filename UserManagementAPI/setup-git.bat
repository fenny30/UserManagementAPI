@echo off
echo Initializing Git repository...
git init

echo Adding all files to Git...
git add .

echo Creating initial commit...
git commit -m "Initial commit: Complete User Management API with CRUD operations, authentication, and middleware"

echo.
echo Repository is ready for GitHub!
echo.
echo Next steps:
echo 1. Create a new repository on GitHub
echo 2. Run these commands to push to GitHub:
echo    git remote add origin https://github.com/yourusername/your-repo-name.git
echo    git branch -M main
echo    git push -u origin main
echo.
pause

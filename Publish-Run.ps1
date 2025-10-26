$ROOT="$HOME\Documents\WebStore"
dotnet publish "$ROOT\WebStore.Web" -c Release -o "$ROOT\publish"
cmd /c start "" powershell -NoExit -Command "$env:ASPNETCORE_URLS='http://localhost:5043;https://localhost:7043'; cd '$ROOT\publish'; .\WebStore.Web.exe"

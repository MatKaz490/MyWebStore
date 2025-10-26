$ROOT="$HOME\Documents\WebStore"; $CLIENT="$ROOT\webstore-client"
cmd /c start "" powershell -NoExit -Command "$env:ASPNETCORE_URLS='http://localhost:5043;https://localhost:7043'; cd '$ROOT\WebStore.Web'; dotnet watch run"
cmd /c start "" powershell -NoExit -Command "cd '$CLIENT'; npm run dev"

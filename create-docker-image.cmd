call cd .\MyGame.Web\
call npm run build
call cd ..\MyGame.Api\
call rmdir wwwroot /s /q
call mkdir wwwroot
call xcopy /s ..\MyGame.Web\dist\playground\browser\ .\wwwroot\
call cd ..\
call docker build . -t tbudu/mygame -f .\MyGame.Api\Dockerfile
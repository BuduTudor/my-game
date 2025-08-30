# README #

This project is a for fun implementation of the popular SIGame. It uses the same question packages,
but provides a completely different implementation and user experience.

### How do I get set up? ###

#### Folder Structure ####
Before cloning the project, I reccomend creating a parent folder which will contain the repository
as well as other folders which are required. We will assume that this folder is {RestOfThePath}/MyGame.

Clone the repository there, and also create a folder named **Storage** and **Tools**.

Under **Storage** also create two folders named **Packages** and **Avatars**.

Under **Tools** download the OS appropriate version of [ffmpeg](https://ffmpeg.org/).

The complete folder structure should look like this:

```
├── Storage
│   ├── Avatars
│   └── Packages
├── Tools
│   └── ffmpeg
└── my-game
```

#### Database ####

The database engine that is used is PostgreSQL. You can download it [here](https://www.postgresql.org/download/)
or use the [docker image](https://hub.docker.com/_/postgres/). Whatever you have chosen, make sure that it is setup properly
and that you have either pgAdmin installed as well, or another way to connect to the database. Once this is done, create
a database named **my-game** or any other name that you want.

#### Backend ####

If you have an IDE like Visual Studio or Rider, you can open the MyGame.sln file. If you do not, then use Visual Studio
Code or something similar and open the folder. Under the MyGame.Api project create a copy of **appsettings.json** and
rename it to **appsettings.Development.json**. Here you will have to replace a few values with your own.
- Replace **JwtSecret** with a random string that is not too short.
- Replace **ConnectionString** with the connection string to your database. For example: ```Server=127.0.0.1;Port=5432;Database=my-game;User Id=postgres;Password=<YourPassword>;```
- Replace **StoragePath** with the path to the Storage folder: ```{RestOfThePath}/MyGame/Storage```
- Replace **ToolsPath** with the path to the Tools folder: ```{RestOfThePath}/MyGame/Tools```

Now you can run the API with either the IDE, or by running the command ```dotnet run``` in the MyGame.Api folder.

#### Frontend ####

Open the MyGame.Web folder in Visual Studio Code or something similar. Run ```npm install``` to install the dependencies.
Then run ```npm start``` to start the development server.
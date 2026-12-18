# README #

This project is a for fun implementation of the popular SIGame. It uses the same question packages, but provides a completely different implementation and user experience.

### How do I get set up? ###

#### Folder Structure ####
Before cloning the project, I recommend creating a parent folder which will contain the repository
as well as other folders which are required. We will assume that this folder is {RestOfThePath}/MyGame.

Clone the repository there, and also create a folder named **Storage**.

Everything the app persists outside of the database lives under **Storage**: question packages
(extracted under `Packages/`, served at `/package/assets`), uploaded package sources, and player
avatars (served at `/avatars`). The app creates the subfolders it needs on startup, so you don't
have to create them manually.

You also need [ffprobe](https://ffmpeg.org/) (shipped with the ffmpeg tools) — the app uses it to
measure media durations when importing packages. Download the OS appropriate version and note the
path to the **ffprobe executable** (for example `Tools/ffmpeg/bin/ffprobe.exe` on Windows, or a
static `ffprobe` binary on Linux).

The complete folder structure should look like this:

```
├── Storage
├── Tools
│   └── ffmpeg
└── my-game
```

#### Database ####

The database engine that is used is PostgreSQL. You can download it [here](https://www.postgresql.org/download/)
or use the [docker image](https://hub.docker.com/_/postgres/). Whatever you have chosen, make sure that it is setup properly
and that you have either pgAdmin installed as well, or another way to connect to the database. Once this is done, create
a database named **my-game** or any other name that you want.

The database schema is migrated automatically when the API starts, so there is nothing else to do here.

#### Backend ####

If you have an IDE like Visual Studio or Rider, you can open the MyGame.sln file. If you do not, then use Visual Studio
Code or something similar and open the folder. Under the MyGame.Api project create a copy of **appsettings.json** and
rename it to **appsettings.Development.json**. Here you will have to replace a few values with your own.
- Replace **SecurityOptions:JwtSecret** with a random string that is not too short.
- Replace **ConnectionStrings:MyGameDatabase** with the connection string to your database. For example: ```Server=127.0.0.1;Port=5432;Database=my-game;User Id=postgres;Password=<YourPassword>;```
- Replace **StorageOptions:Path** with the path to the Storage folder: ```{RestOfThePath}/MyGame/Storage```
- Replace **StorageOptions:FfProbePath** with the path to the ffprobe executable: ```{RestOfThePath}/MyGame/Tools/ffmpeg/bin/ffprobe```

Now you can run the API with either the IDE, or by running the command ```dotnet run --project MyGame.Api```
from the repository root. It listens on http://localhost:5038.

#### Frontend ####

Open the MyGame.Web folder in Visual Studio Code or something similar. Run ```npm install``` to install the dependencies.
Then run ```npm start``` to start the development server on http://localhost:4200. The dev server proxies
```/api```, ```/hubs```, ```/avatars``` and ```/package/assets``` to the API, so just make sure the backend is running.

### How do I play? ###

Register an account and log in. From the portal you can upload a question package (it must be a
SIGame package — the importer supports versions 4 and 5) and create a game session, picking the
package, the session name and the maximum number of players (1–8). Share the session with friends
and everyone joins from the session list; the showman controls the game.
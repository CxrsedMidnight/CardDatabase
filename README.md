This is my cardDatabase project:
It allows people to keep track of their Magic The Gathering collection and individual cards.

To run the project, you will have to install docker desktop.
Afterwards run: 'docker compose up --build'. This will build the API and the database container.
Lastly, wait for the mySQL database to boot up and then run: 'dotnet ef database update --project CardCollector.Api --connection "Server=localhost;Port=3306;Database=card_database;User=root;Password=PASSWORD;"'
That command should create the tables into the database. (You only need to do this in case you alter the very SQL structure of the database itself)

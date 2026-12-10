# Project Cars

## Connecting to local postgres database
Ok för att ni ska kunna utveckla lokalt behövr ni kunna koppla upp er mot en databas, och eftersom vi inte har någon deployad eller cloud databas den här gången behöver ni sätta upp en på er egna dator. 

1. öppna pgadmin och skapa en ny databas. högerklicka på Databases och välj "Create" => Database. 
2. Döp den till carsdb
<img width="1532" height="902" alt="Skärmbild 2026-12-09 174828" src="https://github.com/user-attachments/assets/7bbdbff3-9ab3-448d-8181-d9b8b7040bb8" />

3. Nu bör ni se databasen i pgadmin:
 <img width="1520" height="881" alt="Skärmbild 2026-12-09 174928" src="https://github.com/user-attachments/assets/565ed881-7fda-4d6b-b691-1dd32f14ae77" />

4. Koppla på databasen i VS code: 
Klicka på postgres localhost:
<img width="735" height="160" alt="pg" src="https://github.com/user-attachments/assets/5025074f-358b-4818-bbaf-ccae0b96b367" />

5. sedan välj localhost
 <img width="816" height="242" alt="Skärmbild 2026-12-09 132438" src="https://github.com/user-attachments/assets/228b12ae-533e-4d13-93e1-bdad74c29f84" />

OBS om ni valde något annat namn för databas connectionen när vi satte upp den med Michael så kommer det namnet stå här istället för localhost


6. Sedan välj den nya carsdb: 

<img width="770" height="342" alt="Skärmbild 2026-12-09 132447" src="https://github.com/user-attachments/assets/dc0324bb-d31b-488c-a9e2-11fd312001b1" />


## User secrets
För att databasen ska vara kopplad måste ni initiera user secrets i Client csproj
först initiera user secrets: 
```
dotnet user-secrets init --project Client
```

Sedan Lägg in DITT username och DITT password som du satte upp i pgadmin på någon av michales lektioner: 
```
dotnet user-secrets set "ConnectionStrings:pgsql" "Host=localhost;Port=5432;Database=carsdb;Username=YOUR_USERNAME;Password=YOUR_PASSWORD" --project Client
```
OBS Byt ut YOUR_USERNAME och YOUR_PASSWORD mot dina egna, exemplvis Michael använde postgres för båda...


Kolla att det verkligen lades in: 
```
dotnet user-secrets list --project Client
```

Sedan om user secrets psql finns där borde allt fungera!

# Migrations etc
jag har skapat tabellerna i en migration så allt ni behöver göra efter att ni har pullat main är att köra : 
```
dotnet ef database update --project Infrastructure --startup-project Client --context CarsDbContext
```

kör detta från rooten så borde eran databas bli uppdaterat med alla tabellerna!

# Seeda databasen
I rooten finns det en Queries folder med en sqlfil som heter seedqueries, kör alla de kommandona så seedas databasen med mockdata

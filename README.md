![alt text](<assassin's creed.png>)
# Ubisoft backend developer role test

## A fully functional TEST project written in Asp.net Web Api Core showing how to create a REST API and deploy to Docker

This project is a test for the role at Ubisoft as backend developer role showing how the candidate is capable to create a REST API in Asp.net Core. Every part of this project is a sample code which shows how to do the following:

* Write an HTTP endpoint for players to post a new feedback for a session. 
* Write an HTTP endpoint to get the last 15 feedbacks left by players and allow filtering by rating. 
* Automatically containerize and push a Docker container to Docker hub. 

## Technologies Used :computer:
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)

![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)

![MicrosoftSQLServer](https://img.shields.io/badge/Microsoft%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoft%20sql%20server&logoColor=white)

![Visual Studio Code](https://img.shields.io/badge/Visual%20Studio%20Code-0078d7.svg?style=for-the-badge&logo=visual-studio-code&logoColor=white)

![Git](https://img.shields.io/badge/git-%23F05033.svg?style=for-the-badge&logo=git&logoColor=white)

![GitHub](https://img.shields.io/badge/github-%23121011.svg?style=for-the-badge&logo=github&logoColor=white)

![Docker](https://img.shields.io/badge/docker-%230db7ed.svg?style=for-the-badge&logo=docker&logoColor=white)

## Entity Relationship Diagram - ERD
![alt text](image-1.png)

## How to install this example Asp.Net Web API project on local machine or Docker :construction_worker:
1. Clone this project 
   ```git clone https://github.com/paulopimenta/ubisoft.git```
2. Build the project
   ```dotnet build```
3. The project should ask for ASP.NET Core HTTPS development certificate
   ```dotnet dev-certs https --trust```
4. Run the project tests to verify if everything is working accordingly
5. Modify the connection string in the appsettings.Development.json file to point to your local database.
6. Run the application.
   ```dotnet watch run```

## How to use this image Asp.Net Web API project on Docker :book:
1. Get the image docker in the docker hub repository "pjpimenta/ubisoft-web-api"
```docker pull pjpimenta/ubisoft-web-api ```
2. Run image docker
   ``docker-compose up``

## Endpoints

- Write an HTTP endpoint for players to post a new feedback for a session.
http://localhost:8080/api/v1/rate/post-feedback/2

![alt text](image-2.png) 
![alt text](image-3.png)
  
- Write an HTTP endpoint to get the last 15 feedbacks left by players and allow filtering by rating. 
http://localhost:8080/api/v1/rate/get-last-fifteen-feedback/2/3

![alt text](image.png)

## License
2001-2024 Ubisoft Entertainment. All Rights Reserved. Ubisoft, Ubi.com and the Ubisoft logo are trademarks of Ubisoft Entertainment in the U.S and/or other countriesUbisoft EMEA SAS 2, avenue Pasteur 94160 Saint Mandé, France - storeUE@ubisoft.com. Pour toute demande d’assistance concernant l’un de nos produits : support.ubi.com
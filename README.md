# DriveNow

DriveNow is a small car rental management application built with Blazor and .NET 10. It has a customer area for browsing and booking cars, and a separate area for the administrator.

## How to run the project

1. Extract the ZIP file.
2. Open `DriveNow.csproj` in Visual Studio.
3. Restore the project if Visual Studio asks you to.
4. Run the application using the HTTPS profile.
5. The local website address will appear in the browser.

You need the .NET 10 SDK and an internet connection to use the REST API.

## Demo administrator account

- Username: `admin`
- Password: `DriveNow123!`

Customers can create an account from the Register page. They can then log in, browse the available cars and make a booking.

## Main features

### Customer
- View the home page and available cars.
- Search using a pick-up location and rental dates.
- Register and log in.
- Create a booking.
- View their own bookings.

### Administrator
- Open the admin area.
- View all bookings and delete a booking.
- Add and delete cars.
- View the rental locations.

The Locations page is a list of the available branches. Customers choose a branch when they make a booking.

## REST API

The application uses the three API endpoints provided for the assignment. Their addresses are stored in `appsettings.json`.

- Cars: `https://egolance.com/api/cars/`
- Bookings: `https://egolance.com/api/bookings/`
- Locations: `https://egolance.com/api/locations/`

The API services are in the `Services` folder. The data models are in the `Models` folder.

## Notes about the demo version

Customer accounts are stored in memory, so they are cleared when the application is stopped. This is suitable for demonstrating the registration flow, but it is not a production account system.

The booking API model identifies a customer through the `CustomerName` field. The My Bookings page uses that value to show the signed-in customer's bookings. For a live service, customer accounts and booking ownership should be stored and checked securely on the server.

The project expects the API to return JSON data that matches the models in this project. The API provider must also allow the required POST and DELETE requests. If an endpoint is unavailable or returns a different format, the related page will show an error.

## Use of AI

AI tools were used as support during parts of the development process, for example to help understand errors, review code and improve some parts of the layout. The project was checked and adjusted during development, and the final implementation was adapted to the assignment requirements.


## API data note

The booking model uses numeric `CarId` and `LocationId` values because the booking API returns these identifiers as numbers. The Locations page also has a button on each branch card. Selecting it opens the car list and carries the chosen location into the booking form.

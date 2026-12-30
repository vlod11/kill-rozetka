# kill-rozetka

An ASP.NET Core 3.1 and Angular 9 e-commerce codebase based on [rahulsahay19/eCommerce-App](https://github.com/rahulsahay19/eCommerce-App). It contains an API, an Angular client and supporting projects for product and ordering workflows.

The upstream project's [README](https://github.com/rahulsahay19/eCommerce-App) contains the original author's detailed feature list and screenshots. Its demo and branch descriptions may not describe this repository. This older project and its setup have not been retested recently.

## Code layout

- [`API/`](API), [`Core/`](Core) and [`Infrastructure/`](Infrastructure): the .NET application.
- [`client/`](client): the Angular application.

## Run locally

The original setup uses the .NET Core 3.1 SDK and an Angular 9 toolchain. Install the client dependencies and start the frontend from `client/`:

```sh
cd client
npm install
npm start
```

For the API, open a second terminal and run:

```sh
cd API
dotnet restore
dotnet run
```

The original project describes a Stripe integration. Use test credentials and test cards when experimenting. Consult the upstream README for further setup details.

## Credit

Based on [rahulsahay19/eCommerce-App](https://github.com/rahulsahay19/eCommerce-App), which also credits Neil Cummings as an influence.

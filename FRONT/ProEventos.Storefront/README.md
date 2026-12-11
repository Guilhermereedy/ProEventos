# ProEventos storefront

Angular 22 storefront for the ProEventos demo. It loads the illustrative agenda from `GET {API_BASE_URL}/api/Eventos`.

## Local development

Use Node.js 24.15 or newer:

```powershell
npm install
npm start
```

The local API URL is set in `public/runtime-config.json` (`http://localhost:5000`). Start the API separately from `..\..\BACK\src\ProEventos.API`.

## Vercel

Set this folder as the project root and configure `API_BASE_URL` as the HTTPS base URL for the deployed API, without a trailing slash or `/api`. The build script validates this setting and writes it into `runtime-config.json` before the production build.

The agenda shown is illustrative and read-only; there are no registrations or payments.

# One NZ Masterton Sales Assistant

ASP.NET Core 8 Razor Pages app for a single store, with SQLite database and ASP.NET Core Identity authentication.

## First run
1. Install Visual Studio 2022 with the ASP.NET and web development workload and .NET 8 SDK.
2. Open `OneNZMasterton.csproj`.
3. Restore NuGet packages, then press F5.
4. Visit `/Setup` on first run and create the store administrator. Use a unique password (10+ characters, upper/lowercase, number and symbol).
5. Sign in. The admin can create staff accounts at `/Staff`.

The first account is the only way to complete setup; after it exists, `/Setup` redirects to login. Do not share the admin password. Staff passwords are created by admin; give them securely.

## Database and uploads
- SQLite database: `App_Data/masterton-sales.db` (Identity accounts, roles and offer metadata).
- Offer files: `wwwroot/uploads`.
- Back up both locations regularly. Protect backups as they contain account data.
- Calculator does not store customer details or quotes.
- Upload files are limited by extension and size. This is an internal prototype; add malware scanning and stricter content validation before production.

## Run on a phone over store Wi-Fi (development only)
Run from project folder:
`dotnet run --urls http://0.0.0.0:5080`
Find the PC IPv4 address with `ipconfig`, then browse on a phone connected to the same private Wi-Fi:
`http://PC-IP-ADDRESS:5080`
For this HTTP-only local test, change cookie `SecurePolicy` from `Always` to `SameAsRequest` in Program.cs, otherwise browser login cookies require HTTPS. Restore `Always` and use HTTPS for production. Allow the port only on a private network. Do not expose this development server publicly.

## Before real store use
- Deploy behind HTTPS with a trusted certificate, firewall, backups, monitoring and a supported hosting environment.
- Restrict access to authorised Masterton staff and follow Harvey Norman / One NZ IT and brand approvals.
- Add password reset, audit logging, upload malware scanning, retention policy and automatic offer OCR if required.
- Confirm current One NZ plan prices, device terms and gift-card eligibility before presenting quotes. This app implements the requested sample formula only; it does not verify live promotions.

# FreelanceFlow-Group-16-cse325

# FreelanceFlow: Client & Invoice Manager

CSE 325 Group Project (Team 16)
**Team member:** Tanner

## About
FreelanceFlow is a Blazor web app that helps freelancers and solo contractors
manage clients, projects, and invoices in one place and see what they are owed
at a glance.

**Live site:** [\[Azure URL, add after deployment\]](https://freelanceflow-tanner.azurewebsites.net/)
**Trello board:** https://trello.com/b/nHUcYMuP/freelanceflow-client-invoice-manager

## Features
- User registration, login, and logout (ASP.NET Core Identity)
- Client management: add, edit, delete
- Project management linked to clients
- Invoices with multiple line items, due dates, and statuses
- Automatic overdue flagging
- Dashboard with outstanding, paid, and overdue totals
- Invoice search and status filter
- Responsive, accessible design (WCAG 2.2 AA target)

## Tech Stack
.NET 10, Blazor Server, ASP.NET Core Identity, Entity Framework Core, SQLite, Bootstrap

## Getting Started (Run Locally)
1. Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. Clone the repo:
   `git clone https://github.com/TannerMc23/FreelanceFlow-Group-16-cse325`
3. Open the project folder: `cd FreelanceFlow-Group-16-cse325/FreelanceFlow`
4. Create the database: `dotnet ef database update`
5. Run the app: `dotnet run`
6. Open the URL shown in the terminal.

## User Guide
1. **Register** with your email and password, then log in.
2. **Clients:** open Clients and add a client. Use Edit or Delete to change them.
3. **Projects:** open Projects and add a project. Choose a client, set an hourly
   rate, and pick a status. (Add a client first.)
4. **Invoices:** click New Invoice, choose a client, set the dates, and add line
   items. The total updates as you type. Save when done.
5. **Statuses:** Draft = not yet billed. Sent = billed and waiting for payment.
   Paid = payment received. A Sent invoice past its due date shows as **Overdue**.
6. **Mark Paid:** on the Invoices page, click Mark Paid when a client pays.
7. **Search and filter:** type a client name or invoice number, or pick a status.
8. **Dashboard:** the home page shows Outstanding (Sent), Paid, and Overdue totals.
   Drafts are not counted. Your data is private: each user sees only their own.

Note: deleting a client also deletes that client's projects and invoices.

## Testing
See [QA-TESTS.md](QA-TESTS.md).
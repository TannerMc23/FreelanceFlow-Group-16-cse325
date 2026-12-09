# FreelanceFlow QA Test Cases

Tested on: [browser, e.g. Chrome] | Date: [date] | Tester: Tanner

| # | Feature | Test steps | Expected result | Result |
|---|---------|-----------|-----------------|--------|
| 1 | Register | Register with a new email and password | Account is created and user is logged in | |
| 2 | Login / Logout | Log out, then log back in | Both work; nav shows Login/Register when logged out | |
| 3 | Protected pages | Log out, then visit /clients directly | Redirected to login | |
| 4 | Client create | Add a client with a name | Client appears in list | |
| 5 | Client validation | Submit with blank name; enter invalid email | Validation messages shown, nothing saved | |
| 6 | Client edit | Edit a client's phone number and save | Change appears in list | |
| 7 | Client delete | Delete a client | Client is removed from list | |
| 8 | Project create | Add a project for a client | Project appears with correct client | |
| 9 | Project validation | Submit without choosing a client | Validation message shown | |
| 10 | Project edit/delete | Edit status, then delete a project | Changes saved; project removed | |
| 11 | Invoice create | Create an invoice with 2+ line items | Total is correct; invoice appears in list | |
| 12 | Invoice validation | Save with no line items; due date before issue date | Error message shown, nothing saved | |
| 13 | Invoice edit | Remove a line item and save | Total updates | |
| 14 | Overdue flag | Set status to Sent with a past due date | Shows "Overdue" in list and dashboard | |
| 15 | Mark Paid | Click Mark Paid on a Sent invoice | Status becomes Paid; dashboard totals update | |
| 16 | Search / filter | Search by client name; filter by status | List narrows correctly | |
| 17 | Dashboard | Compare totals to your invoices | Outstanding, Paid, Overdue are correct | |
| 18 | Data privacy | Log in as a second user | Cannot see the first user's data | |
| 19 | Responsive | View at phone width | Menu collapses; tables scroll sideways | |
| 20 | Accessibility | Tab through a form using only the keyboard | Focus visible; skip link works | |

## Audit Results
- Lighthouse (desktop): Accessibility [100]
- Lighthouse (mobile): Accessibility [91]
- axe DevTools: [number of issues found / fixed]

## Known Issues
- [List anything that failed or is unfinished, or write "None"]
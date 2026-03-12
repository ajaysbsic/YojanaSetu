# YojanaSetu Admin Dashboard

Minimal React dashboard for Phase 5B admin workflows.

## Run

```bash
npm install
npm run dev
```

Default local URL: `http://localhost:5174`

## Required setup

- API should be running on `http://localhost:5091` (or update Base URL in UI).
- Provide an admin user ID in the dashboard (`x-admin-user-id` header).
- Bootstrap behavior: first created user becomes `Admin`.

## Covered workflows

- Ingestion health and crawl failure summary
- Pending approvals list
- Manual scheme add
- Scheme edit
- Scheme approval
- Parser correction on source records
# Toolshop test automation: Playwright and C#

![Tests](https://github.com/adeniket/playwright-toolshop-tests/actions/workflows/tests.yml/badge.svg)

UI and API tests for [Practice Software Testing](https://practicesoftwaretesting.com), a demo hardware shop built for testers. It is written in C# with Playwright and NUnit.

## What is tested

**21 tests: 14 through the browser and 7 against the REST API.**

| Area | Tests |
| --- | --- |
| Search | matching results only; "no results" message for unknown terms |
| Sorting | by name (A to Z, Z to A) and by price (low to high, high to low), checked against the actual order on screen |
| Filtering | category filter shows only that category |
| Login (UI) | valid login lands on the account page; unknown account shows an error; required-field and email-format validation |
| Cart | quantity selector and cart badge; **line total equals unit price × quantity**; removing the last item empties the cart |
| Products API | paged list has required fields and positive prices; search; product by ID matches the listing; unknown ID returns 404 |
| Auth API | valid login returns a bearer token; unknown account returns 401; profile without a token returns 401 |

## Design decisions

- **Page Object Model.** `Pages/` holds one class per screen. Tests read as steps and checks, not selectors.
- **Stable selectors.** Elements are found by the app's `data-test` attributes, never by CSS layout or text that changes.
- **No fixed sleeps.** Actions that reload the product list wait for the API response that refreshes it, and checks use Playwright's auto-retrying `Expect`.
- **UI and API in one framework.** API tests use Playwright's request context, so they need no browser and run in under a second each.
- **Negative tests protect shared data.** The demo site locks an account after repeated failed logins, so failure cases use an address with no account. Using a real account would break every other test that signs in with it.
- **Traces on failure.** Every UI test records a Playwright trace, and it is kept only when the test fails, so a failure can be replayed step by step.
- **Configurable environment.** `TOOLSHOP_BASE_URL` and `TOOLSHOP_API_URL` point the suite at another deployment, for example a local Docker copy of the app.

## Project layout

```
ToolshopTests/
  Pages/        page objects: HomePage, ProductPage, LoginPage, CartPage
  Tests/UI/     browser tests: search and sort, login, cart
  Tests/Api/    REST API tests: products and authentication
  Support/      settings and the UI test base class (tracing, test-id setup)
  TestData/     demo accounts published by the site
```

## Run it

Requires the .NET 8 SDK.

```bash
dotnet build
pwsh ToolshopTests/bin/Debug/net8.0/playwright.ps1 install chromium
dotnet test                              # everything
dotnet test --filter Category=API        # API only
dotnet test --filter Category=UI         # UI only
```

To watch the browser: `HEADED=1 dotnet test --filter Category=UI`

To replay a failure: `pwsh ToolshopTests/bin/Debug/net8.0/playwright.ps1 show-trace <path-to-trace.zip>`

## CI

GitHub Actions runs the API suite on every push and pull request, and weekly to catch changes on the live site. Results are uploaded as build artefacts.

The UI suite runs locally, not in CI. The public demo site puts cloud-hosted traffic, including GitHub's runners, behind a Cloudflare bot check, so browser tests there fail at the challenge page before they reach the app. I found this from the Playwright traces of the first CI run: a 403 and a challenge request on the first page load. To run the UI tests in CI, the next step is to start the app in Docker from its [open-source repository](https://github.com/testsmith-io/practice-software-testing) and point `TOOLSHOP_BASE_URL` at it.

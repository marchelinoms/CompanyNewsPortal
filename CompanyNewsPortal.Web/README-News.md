# Company News Portal – News Feature

## URLs
- Umbraco Backoffice: `/umbraco`
- Razor list: `/news`
- Razor detail: `/news/{id}` (id = Umbraco node id)
- REST API list: `/api/news`
- REST API detail: `/api/news/{id}`
- React page (served from same origin after Vite build): `/news-react`

## Umbraco Content Setup (required)
Create a Document Type named **News** with alias **`news`** and add these properties (aliases must match):
- Title: Textstring, alias `title`
- Summary: Textarea, alias `summary`
- Content: Rich Text, alias `content`
- Publish Date: Date, alias `publishDate`
- IsFeature: True/False, alias `isFeature`

Then create and **publish** at least 3 News items.

## React (Vite) build
This repo includes a Vite+React client in `CompanyNewsPortal.Web/ClientApp`.

Prereq: install Node.js (LTS).

Commands:
- `cd CompanyNewsPortal.Web/ClientApp`
- `npm install`
- `npm run build`

The build outputs to `CompanyNewsPortal.Web/wwwroot/react` and generates `wwwroot/react/.vite/manifest.json` which is used by `/news-react`.

## Data Flow (End-to-End)

This section explains how data moves from Umbraco content → backend → UI.

### 1) Umbraco Backoffice (Source of Truth)
1. You create **News** nodes in Umbraco Backoffice under any root/content tree location.
2. The nodes must be **Published** so they exist in the *published content cache*.
3. Each node must be of content type alias `news` and use the property aliases:
	- `title`, `summary`, `content`, `publishDate`, `isFeature`

If aliases don’t match, the backend will still run, but fields may come back empty (because the query reads by alias).

### 2) Server: Data Source (Umbraco query)
Class: `UmbracoNewsDataSource` (`INewsDataSource`)

Flow:
1. Creates an Umbraco context via `IUmbracoContextFactory.EnsureUmbracoContext()`.
2. Reads from `UmbracoContext.Content` (published content cache).
3. Fetches all `news` items by traversing from `GetAtRoot()` and then `DescendantsOrSelfOfType("news")`.
4. Maps each `IPublishedContent` to a plain record `NewsData`:
	- `Title` from property `title` (fallback to node name)
	- `Summary` from `summary`
	- `ContentHtml` from `content` (Rich Text HTML)
	- `PublishDate` from `publishDate`
	- `IsFeature` from `isFeature`

### 3) Server: Service Layer (business rules + DTO mapping)
Class: `NewsService` (`INewsService`)

Flow:
1. Calls `INewsDataSource.GetAll()` / `GetById(id)`.
2. Maps `NewsData` → DTOs:
	- List: `NewsListItemDto` (Id, Title, Summary, PublishDate)
	- Detail: `NewsItemDto` (adds ContentHtml, IsFeature)
3. Applies ordering for list:
	- Sort by `PublishDate` descending
	- Then by `Id` descending

This keeps Umbraco-specific concerns in the data source, while the service stays small and testable.

### 4) REST API (JSON for external consumers + React)
Controller: `NewsApiController`

Endpoints:
- `GET /api/news`
- `GET /api/news/{id}`

Response shape (per requirement):
```json
{
  "id": 1234,
  "title": "Judul Berita",
  "summary": "Ringkasan",
  "publishDate": "2025-01-01"
}
```

Notes:
- `publishDate` is serialized as a string `yyyy-MM-dd`.
- Only the fields required by the assignment are returned (detail API does not return `content` / `isFeature`).
- `{id}` refers to the Umbraco node integer id.

### 5) MVC + Razor Views (server-rendered pages)
Controller: `NewsController`

Flow:
- `/news` → `Index()` calls `INewsService.GetAllNews()` and renders a strongly-typed model `NewsIndexViewModel`.
- `/news/{id}` → `Detail(id)` calls `INewsService.GetNewsById(id)`:
  - returns `404` if not found
  - otherwise renders `NewsDetailViewModel` and outputs `ContentHtml`.

### 6) React Page (single origin)
Route: `/news-react`

How it loads:
1. Razor view reads Vite manifest: `wwwroot/react/.vite/manifest.json`.
2. `ViteManifestService` resolves the built JS/CSS URLs under `/react/...`.
3. React app runs in the browser and fetches news from the same origin:
	- `fetch('/api/news')`

This keeps everything same-origin


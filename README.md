# Hollow Crescent Prism — Volume Calculator

A small ASP.NET Core (.NET 10) web app that computes the volume of a
**hollow crescent prism** — a prism whose cross-section is a crescent
(lune) shape with a uniformly thick wall, like a curved sliver of metal
rolled into a long bar.

The user enters five measurements in a modern lavender-themed page; the
backend does the math in C# and returns the cross-section area, volume
and an estimated outer surface area.

---

## What is a hollow crescent prism?

The **cross-section** is a crescent formed by two overlapping circles:

- An **outer disc** of radius `R₁`.
- A **cutting disc** of radius `r₁` whose center is `d` away from the
  outer disc's center.
- The cutting disc carves a lens out of the outer disc; what's left is
  the crescent (a lune).

The shape is **hollow** because a smaller, similar crescent is removed
from inside, leaving a uniform wall of thickness `t`. Extruding that
hollow crescent along a length `L` gives the prism.

Volume formula used in `VolumeCalculator.cs`:

```
A_outer = π·R₁² − A_intersection(R₁, r₁, d)
A_inner = π·(R₁−t)² − A_intersection(R₁−t, r₁+t, d)
Volume  = (A_outer − A_inner) · L
```

where `A_intersection` is the standard two-circle lens area:

```
A = R²·acos((d²+R²−r²)/(2dR))
  + r²·acos((d²+r²−R²)/(2dr))
  − ½·√((−d+R+r)(d+R−r)(d−R+r)(d+R+r))
```

---

## Project layout

```
HollowCrescentPrism/
├── Program.cs                  Minimal API + static file host
├── VolumeCalculator.cs         Pure math (lune + intersection)
├── HollowCrescentPrism.csproj  .NET 10 web project
├── Dockerfile                  Multi-stage build for Render
├── README.md                   This file
└── wwwroot/
    └── index.html              Modern lavender UI
```

---

## Run locally

You need the .NET 10 SDK installed.

```bash
dotnet run
```

Then open <http://localhost:5000> (or whatever URL is printed).

## Deploy to Render

1. Push this folder to a GitHub repo.
2. On <https://render.com> create a **new Web Service** from the repo.
3. Pick **Docker** as the runtime — Render will detect the included
   `Dockerfile` automatically.
4. Render injects a `PORT` environment variable; `Program.cs` already
   binds to it.

That's it — no extra build commands needed.

---

## API

`POST /api/calculate`

Request body:

```json
{
  "outerRadius": 10,
  "cuttingRadius": 8,
  "centerDistance": 6,
  "wallThickness": 1,
  "length": 50
}
```

Response:

```json
{
  "outerCrescentArea":  ...,
  "innerCrescentArea":  ...,
  "crossSectionArea":   ...,
  "volume":             ...,
  "surfaceAreaApprox":  ...
}
```

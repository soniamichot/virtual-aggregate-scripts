# Virtual Aggregate Scripts

Early Unity (C#) scripts from a research project on virtual aggregates (crushed stone), written in 2017–2018.

This repository contains two scripts from the early stages of the project:

| Script | What it does |
|---|---|
| `rockGeneratorSphericalandNoiseMatrix.cs` | Creates a virtual stone. It fills a 3D grid with the density values of a sphere, adds random noise to make the shape irregular, and builds the surface with the Marching Cubes algorithm. |
| `RaycastLasr.cs` | Measures a virtual stone with ray casting, in a similar way to a laser scanner. It makes a circular scan (outline and perimeter) and a linear scan (height along an axis). |

## Status

These are historical scripts from an earlier version of the code. The software changed considerably in later stages, so they are not the final software.
They are shared to show how the method started. They depend on other parts of the original Unity project (for example, lookup tables for Marching Cubes), which are not included, so they will not run on their own.

## Documentation

A code walkthrough with annotated excerpts, screenshots and explanations is available in my portfolio:
https://soniamichot.github.io/soniamichot-content-portfolio/projects/scientific-software-demo-manual.html

## Authors

Sonia Michot and Santiago Dopazo (2017–2018).

## Licence

Released under the GNU General Public License v3.0. See the `LICENSE` file.

## Note

Requires the MathNet.Numerics library

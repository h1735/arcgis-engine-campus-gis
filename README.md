# ArcGIS Engine Campus GIS Query System

A desktop GIS application for spatial data query and visualization of the Wuhan University campus, built with C# and ArcGIS Engine 10.x. Part of the GIS Engineering course (大三下 · Junior Spring 2026).

> **Note:** This project requires the ArcGIS Engine Runtime & SDK, which is licensed ESRI software. The source code is provided for reference and portfolio demonstration. It cannot be built or run without a valid ArcGIS Engine license.

## Features

- **Layer Management** — Load and manage multiple geospatial data layers
- **Spatial Query** — Point-and-click spatial feature queries
- **Attribute Query** — SQL-based attribute search and filtering
- **Map Rendering** — Custom symbology, labeling, and rendering
- **Symbol Selector** — Interactive symbol picker for feature styling
- **Advanced Rendering** — Configurable rendering rules and classification

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| UI | Windows Forms (WinForms) |
| GIS SDK | ESRI ArcGIS Engine 10.x |
| IDE | Visual Studio |

## Project Structure

```
work1/
  Program.cs                  — Application entry point
  Form1.cs                    — Main map window (core form, ~26KB logic)
  FormAdvancedRender.cs       — Advanced rendering & symbology
  FormAttribute.cs            — Attribute table viewer
  FormQuery.cs                — Spatial query dialog
  FormQueryResult.cs          — Query results display
  FormRenderFields.cs         — Render field selector
  FormSymbolSelector.cs       — Symbol picker
  FormLabelSettings.cs        — Label configuration
  Properties/                 — Assembly & resource metadata
```

## Data

Reference geodata (shapefiles for buildings, roads, water bodies, etc.) are located separately under the project's `武汉大学地图数据/` directory.

## Author

**Huang Qiongyu** (黄琼煜) · Wuhan University · School of Resource and Environmental Sciences · Geographic Information Science, Class of 2023

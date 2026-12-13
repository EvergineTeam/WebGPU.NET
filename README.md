# WebGPU.NET

## Introduction

WebGPU.NET is a lightweight, low-level wrapper built on top of the `webgpu.h` that [Dawn](https://github.com/google/dawn) publishes for Emscripten ([emdawnwebgpu](https://dawn.googlesource.com/dawn/+/refs/heads/main/src/emdawnwebgpu/pkg/README.md)). Our aim is to facilitate swift development of an adapter for Evergine, allowing for rapid testing across different browsers.

**NOTE:** This package targets .NET 11 and browsers only. The .NET SDK is coupled with a specific version of Emscripten (6.0.2 for .NET 11), which no longer ships WebGPU itself: the package compiles Dawn's implementation into your app when it links. For .NET 10, whose Emscripten (3.1.56) still carries the previous WebGPU API, use version `2026.3.31.26`.

[![CI](https://github.com/EvergineTeam/WebGPU.NET/actions/workflows/CI.yml/badge.svg)](https://github.com/EvergineTeam/WebGPU.NET/actions/workflows/CI.yml)
[![CD WebGPU](https://github.com/EvergineTeam/WebGPU.NET/actions/workflows/cd.yml/badge.svg)](https://github.com/EvergineTeam/WebGPU.NET/actions/workflows/cd.yml)
[![Nuget](https://img.shields.io/nuget/v/Evergine.Bindings.WebGPU?logo=nuget)](https://www.nuget.org/packages/Evergine.Bindings.WebGPU)

## Installation

To include `Evergine.Bindings.WebGPU` in your project, install the NuGet package:

`Install-Package Evergine.Bindings.WebGPU`

Or if you use the .NET CLI:

`dotnet add package Evergine.Bindings.WebGPU`

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

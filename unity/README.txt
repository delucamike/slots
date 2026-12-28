Unity APK analysis
==================

The normal resources/, sources/ and smali/ folders contain the Android wrapper.
This unity/ folder contains recoverable game assets and script metadata.
Nothing from the uploaded APK was executed.

Detected backend: IL2CPP
Architectures: arm64-v8a, armeabi-v7a

Assets: exported by UnityPy; see assets/_report.json for versions and counts
Scripts: recovered IL2CPP declarations, strings, addresses and dummy assemblies; wrote browsable per-class C# files with ILSpy for Assembly-CSharp-firstpass, Assembly-CSharp, Apple, ChannelPurchase, FacebookStore, JsonFx.Json, RestSharp, Security, Stores, Tizen, UnityStore, winrt; method bodies could not be reconstructed (Cpp2IL exited with code 134)

Limitations
-----------
IL2CPP converts C# to native machine code. Its original method bodies, comments,
local names and formatting cannot be restored exactly. dump.cs and DummyDll contain
recovered declarations and addresses, not the developer's original source project.
A reconstructed-csharp folder holds method bodies worked out from the machine code: approximate, with gaps.
Encrypted, custom-packed, remotely downloaded and runtime-generated assets are absent.

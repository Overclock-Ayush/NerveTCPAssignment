## Nerve TCP Assignment - C# Solution

### Requirements
- .NET 6.0 SDK or higher

### Structure
- Server/ - TCP Server project
- Client/ - TCP Client project
- Common/CryptoHelper.cs - AES-128 CBC encryption shared by both

### Run Instructions

Open two terminal windows.

Terminal 1 - Server:
  cd Server
  dotnet run

Terminal 2 - Client:
  cd Client
  dotnet run

### Inputs (all user configurable)
- Server IP (default: 127.0.0.1)
- Port (default: 9000)
- Client request string format: SetName-Key (e.g., SetA-Two)

### Server Collection
SetA: One=1, Two=2
SetB: Three=3, Four=4
SetC: Five=5, Six=6
SetD: Seven=7, Eight=8
SetE: Nine=9, Ten=10

### Part A Logic
- Client sends "SetA-Two" -> server finds SetA, fetches value of "Two" = 2
- Server sends current timestamp 2 times with 1-second intervals
- If key/set not found -> server sends "EMPTY"

### Part B - Encryption
- AES-128 CBC mode
- Client encrypts message before sending
- Server decrypts, processes, encrypts response
- Client decrypts each received message
- Key and IV are fixed in CryptoHelper.cs (can be made user-configurable by prompting at startup)

### Multiple Clients
- Server uses Thread per client - handles multiple simultaneous connections

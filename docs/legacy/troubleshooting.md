---
title: Troubleshooting
uid: legacy-troubleshooting
---

# Troubleshooting

## Running on Linux

> [!IMPORTANT]
> Legacy SampSharp does not officially support Linux, see <xref:linux-x86>. These solutions may help if you run it there anyway.

Known errors and their solutions:

### No usable version of the libssl was found
- *Error*: No usable version of the libssl was found
- *Solution*: Install the 32-bit version of libssl: (ubuntu) `sudo apt-get install libssl1.0.0:i386` or `sudo apt-get install libssl1.1:i386`

### FailFast: Couldn't find a valid ICU package installed on the system
- *Error*: FailFast: Couldn't find a valid ICU package installed on the system. Set the configuration flag System.Globalization.Invariant to true if you want to run with no globalization support.
- *Solution*: Install the 32-bit version of libicu: (ubuntu) `sudo apt-get install  libicu-dev:i386`

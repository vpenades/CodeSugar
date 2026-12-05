using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CodeSugar
{
    public readonly struct TargetFrameworkInfo
    {
        #region parse

        public static TargetFrameworkInfo Parse(string? tfm)
        {
            if (string.IsNullOrWhiteSpace(tfm))
                return default;

            // Split base TFM and optional platform (e.g., "net8.0-windows10.0.19041.0")
            int dashIndex = tfm!.IndexOf('-');
            string baseTfm = dashIndex >= 0 ? tfm.Substring(0, dashIndex) : tfm;
            string? rawPlatform = dashIndex >= 0 ? tfm.Substring(dashIndex + 1) : null;

            ParsePlatform(rawPlatform, out string? platform, out Version? platformVersion);

            // .NET Standard (e.g., "netstandard2.0")
            if (baseTfm.StartsWith("netstandard", StringComparison.OrdinalIgnoreCase))
            {
                Version.TryParse(baseTfm.Substring(11), out var ver);
                return new TargetFrameworkInfo(tfm, ".NETStandard", ver, platform, platformVersion);
            }

            // .NET Core (e.g., "netcoreapp3.1")
            if (baseTfm.StartsWith("netcoreapp", StringComparison.OrdinalIgnoreCase))
            {
                Version.TryParse(baseTfm.Substring(10), out var ver);
                return new TargetFrameworkInfo(tfm, ".NETCoreApp", ver, platform, platformVersion);
            }

            // .NET Framework (e.g., "net48", "net472", "net461")
            if (baseTfm.StartsWith("net", StringComparison.OrdinalIgnoreCase) && !baseTfm.Contains("."))
            {
                string digits = baseTfm.Substring(3);
                Version? ver = digits.Length switch
                {
                    2 => new Version(digits[0] - '0', digits[1] - '0'),
                    3 => new Version(digits[0] - '0', digits[1] - '0', digits[2] - '0'),
                    _ => null
                };
                return new TargetFrameworkInfo(tfm, ".NETFramework", ver, platform, platformVersion);
            }

            // Modern .NET 5+ (e.g., "net5.0", "net8.0", "net10.0")
            if (baseTfm.StartsWith("net", StringComparison.OrdinalIgnoreCase))
            {
                Version.TryParse(baseTfm.Substring(3), out var ver);
                return new TargetFrameworkInfo(tfm, ".NETCoreApp", ver, platform, platformVersion);
            }

            return new TargetFrameworkInfo(tfm, baseTfm, null, platform, platformVersion);
        }

        private static void ParsePlatform(string? rawPlatform, out string? platform, out Version? version)
        {
            platform = null;
            version = null;

            if (string.IsNullOrEmpty(rawPlatform))
                return;

            // Find where digits start (e.g., "windows10.0.19041.0" -> "windows" + "10.0.19041.0")
            int digitIndex = 0;
            while (digitIndex < rawPlatform!.Length && !char.IsDigit(rawPlatform[digitIndex]))
            {
                digitIndex++;
            }

            platform = rawPlatform.Substring(0, digitIndex);
            if (digitIndex < rawPlatform.Length && Version.TryParse(rawPlatform.Substring(digitIndex), out var parsedVer))
            {
                version = parsedVer;
            }
        }

        #endregion

        #region lifecycle

        private TargetFrameworkInfo(string rawTfm, string id, Version? ver, string? plat, Version? platVer)
        {
            RawTfm= rawTfm;
            Identifier = id;
            Version = ver;
            Platform = plat;
            PlatformVersion= platVer;
        }

        #endregion

        #region data

        public string RawTfm { get; }
        public string Identifier { get; }
        public Version? Version { get; }
        public string? Platform { get; }
        public Version? PlatformVersion { get; }

        #endregion

        #region properties

        public bool IsNetCoreApp => Identifier.Equals(".NETCoreApp", StringComparison.OrdinalIgnoreCase);
        public bool IsNetStandard => Identifier.Equals(".NETStandard", StringComparison.OrdinalIgnoreCase);
        public bool IsNetFramework => Identifier.Equals(".NETFramework", StringComparison.OrdinalIgnoreCase);

        #endregion

        #region API

        /// <summary>
        /// Determines whether the current target framework is compatible with (can satisfy) <paramref name="required"/>.
        /// Example: TargetFrameworkInfo.Parse("net8.0").IsCompatibleWith(TargetFrameworkInfo.Parse("netstandard2.0")) == true
        /// </summary>
        public bool IsCompatibleWith(TargetFrameworkInfo required)
        {
            if (Version is null || required.Version is null)
                return false;

            // 1. Check OS Platform compatibility (e.g. "windows", "android", "ios")
            if (!string.IsNullOrEmpty(required.Platform))
            {
                if (!string.Equals(Platform, required.Platform, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (required.PlatformVersion is not null &&
                    (PlatformVersion is null || PlatformVersion < required.PlatformVersion))
                {
                    return false;
                }
            }

            // 2. Same Framework Family (e.g. net8.0 >= net6.0, net48 >= net462, netstandard2.1 >= netstandard2.0)
            if (Identifier.Equals(required.Identifier, StringComparison.OrdinalIgnoreCase))
            {
                return Version >= required.Version;
            }

            // 3. Cross-Family: Current target is .NET / .NET Core, required is .NET Standard
            if (IsNetCoreApp && required.IsNetStandard)
            {
                // .NET 5.0+ supports up to .NET Standard 2.1
                if (Version.Major >= 5)
                    return required.Version <= new Version(2, 1);

                // .NET Core 3.0 - 3.1 supports up to .NET Standard 2.1
                if (Version.Major == 3)
                    return required.Version <= new Version(2, 1);

                // .NET Core 2.0 - 2.2 supports up to .NET Standard 2.0
                if (Version.Major == 2)
                    return required.Version <= new Version(2, 0);

                // .NET Core 1.0 - 1.1 supports up to .NET Standard 1.6
                if (Version.Major == 1)
                    return required.Version <= new Version(1, 6);
            }

            // 4. Cross-Family: Current target is .NET Framework, required is .NET Standard
            if (IsNetFramework && required.IsNetStandard)
            {
                // .NET Framework 4.6.1+ supports up to .NET Standard 2.0 (never 2.1)
                if (Version >= new Version(4, 6, 1))
                    return required.Version <= new Version(2, 0);

                if (Version >= new Version(4, 6))
                    return required.Version <= new Version(1, 3);

                if (Version >= new Version(4, 5))
                    return required.Version <= new Version(1, 2);
            }

            return false;
        }

        #endregion
    }
}

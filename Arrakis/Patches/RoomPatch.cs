/*
 * Arrakis | Patches/RoomPatch.cs
 *
 * Copyright (C) 2026 Arrakis
 * https://github.com/silent-real/Arrakis
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using HarmonyLib;

namespace Arrakis.Patches
{
    [HarmonyPatch(typeof(NetworkSystemPUN), nameof(NetworkSystemPUN.ConnectToRoom))]
    public class RoomPatch
    {
        private const string theShitValue = "PROTECTED";
        public static void Prefix(string roomName, RoomConfig opts, int regionIndex = -1)
        {
            // ok so this works
            // im gonna do a lil more testing before release v2.9.2 -nova
            opts.CustomProps["platform"] = theShitValue;
            if (opts.SearchFilter != null) // oops
            {
                opts.SearchFilter["platform"] = theShitValue;
            }
        }
    }
}
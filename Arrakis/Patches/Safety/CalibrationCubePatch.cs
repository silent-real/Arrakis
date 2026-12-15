/*
 * Arrakis | Patches/Safety/CalibrationCubePatch.cs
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

// **Credits to zlothy/hamburbur for this** - going off wat claude said i assume its anti tamper tho could be wrong
// and im lazy to read another axioms bad code - nova

using GorillaNetworking;
using HarmonyLib;

namespace Arrakis.Patches.Safety
{
    [HarmonyPatch(typeof(CalibrationCube), nameof(CalibrationCube.OnCollisionExit))]
    public class CalibrationCubePatch
    {
        private static bool Prefix()
        {
            if (GorillaComputer.instance != null)
            {
                GorillaComputer.instance.includeUpdatedServerSynchTest = 0;
            }
            return false;
        }
    }
}
/*
 * Arrakis | Patches/Patchers/GTPlayerTransformPatches.cs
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

using GorillaLocomotion;
using HarmonyLib;
using UnityEngine;

namespace Arrakis.Patches.Patchers
{
    [HarmonyPatch(typeof(GTPlayerTransform))]
    public class GTPlayerTransformPatches
    {
        [HarmonyPatch(nameof(GTPlayerTransform.ApplyGravityUpRotation))]
        [HarmonyPrefix]
        static bool BlockGravityUpRotation()
        {
            return !TorsoPatch.upsideDown;
        }

        [HarmonyPatch(nameof(GTPlayerTransform.ApplyGravityForce))]
        [HarmonyPrefix]
        static void InvertGravityWhileUpsideDown(ref Vector3 force)
        {
            if (TorsoPatch.upsideDown)
            {
                force = -Physics.gravity;
                GTPlayerTransform.IgnoreGravityForce = false;
            }
        }
    }
}
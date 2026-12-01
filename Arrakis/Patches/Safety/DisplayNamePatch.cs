/*
 * Arrakis | Patches/Safety/DisplayNamePatch.cs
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

using System;
using System.Collections.Generic;
using HarmonyLib;
using PlayFab.ClientModels;
using PlayFab;
using GorillaNetworking;

namespace Arrakis.Patches.Safety
{
    [HarmonyPatch(typeof(PlayFabClientAPI), nameof(PlayFabClientAPI.UpdateUserTitleDisplayName))]
    public class DisplayNamePatch
    {
        public static void Prefix(ref UpdateUserTitleDisplayNameRequest request, Action<UpdateUserTitleDisplayNameResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) =>
            request.DisplayName = "gorilla" + UnityEngine.Random.Range(0, 10000).ToString("D4");
    }

    [HarmonyPatch(typeof(PlayFabAuthenticator), nameof(PlayFabAuthenticator.SetDisplayName))]
    public class PlayFabAutSethDisplayName
    {
        public static void Prefix(PlayFabAuthenticator __instance, string playerName)
        {
            playerName = "gorilla" + UnityEngine.Random.Range(0, 10000).ToString("D4");
            __instance._displayName = "gorilla" + UnityEngine.Random.Range(0, 10000).ToString("D4");
        }
    }
    [HarmonyPatch(typeof(PlayFabAuthenticator), nameof(PlayFabAuthenticator.GetPlayerDisplayName))]
    public class PlayFabAutGethDisplayName
    {
        public static void Prefix(PlayFabAuthenticator __instance) =>
            __instance._displayName = "gorilla" + UnityEngine.Random.Range(0, 10000).ToString("D4");
    }
}
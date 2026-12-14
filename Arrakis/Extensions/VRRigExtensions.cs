/*
 * Arrakis | Extensions/VRRigExtensions.cs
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

using GorillaGameModes;
using Photon.Pun;
using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Arrakis.Extensions
{
    public static class VRRigExtensions
    {
        public static bool IsLocal(this VRRig rig) =>
            rig != null && rig == VRRig.LocalRig;
        public static bool IsSteam(this VRRig rig) =>
            rig.GetPlatform() != "Standalone";
        public static bool Active(this VRRig rig) =>
            rig != null && VRRigCache.ActiveRigs.Contains(rig);
        public static Photon.Realtime.Player GetPhotonPlayer(this VRRig rig) =>
            rig.Creator.GetPlayerRef();
        public static NetPlayer GetPlayer(this VRRig rig) =>
            rig.Creator;
        public static string GetNickName(this VRRig rig) =>
            rig.Creator.NickName;
        public static string GetUserID(this VRRig rig) =>
            rig.Creator.UserId;
        public static NetworkView GetNetView(this VRRig rig) =>
            rig.netView;
        public static PhotonView GetPhotonView(this VRRig rig) =>
            rig.netView.GetView;
        public static string Cosmetics(this VRRig rig) =>
            rig._playerOwnedCosmetics.Concat();
        public static string GetPlatform(this VRRig rig)
        {
            int suspiciouslySteam = 0;
            int suspiciouslyPC = 0;
            int suspiciouslyQuest = 0;
            string concatStringOfCosmeticsAllowed = rig.Cosmetics();
            if (concatStringOfCosmeticsAllowed.Contains("S. FIRST LOGIN"))
                suspiciouslySteam++;
            if (concatStringOfCosmeticsAllowed.Contains("FIRST LOGIN") || rig.GetPhotonPlayer().CustomProperties.Count >= 2)
                suspiciouslyPC++;
            if (rig.currentRankedSubTierPC > 0)
                suspiciouslyPC++;
            else if (rig.currentRankedSubTierQuest > 0)
                suspiciouslyQuest++;
            if (suspiciouslySteam > suspiciouslyPC && suspiciouslySteam > suspiciouslyQuest) return "Steam";
            if (suspiciouslyPC > suspiciouslySteam && suspiciouslyPC > suspiciouslyQuest) return "PC";
            if (suspiciouslyQuest > suspiciouslySteam && suspiciouslyQuest > suspiciouslyPC) return "Standalone";
            return "Standalone";
        }

        public static bool IsTagged(this VRRig rig)
        {
            if (rig?.Creator == null)
                return false;
            if (GameMode.IsPlaying(GameModeType.Casual) || GameMode.IsPlaying(GameModeType.SuperCasual))
                return false;
            if (GameMode.IsPlaying(GameModeType.Guardian))
            {
                if (GorillaGameManager.instance is not GorillaGuardianManager gman)
                    return false;
                return gman.IsPlayerGuardian(rig.Creator);
            }
            if (GorillaGameManager.instance is not GorillaTagManager tagManager)
                return false;
            switch (tagManager.GameType())
            {
                case GameModeType.Infection:
                case GameModeType.InfectionCompetitive:
                case GameModeType.SuperInfect:
                case GameModeType.Ambush:
                case GameModeType.FreezeTag:
                case GameModeType.Ghost:
                    return tagManager.isCurrentlyTag ? tagManager.currentIt == rig.Creator :
                        tagManager.currentInfected != null && tagManager.currentInfected.Contains(rig.Creator);
                default:
                    return false;
            }
        }

        public static int GetPing(this VRRig rig)
        {
            double ping = Math.Abs((rig.velocityHistoryList[0].time - PhotonNetwork.Time) * 1000);
            int safePing = (int)Math.Clamp(Math.Round(ping), 0, int.MaxValue);
            return safePing;
        }
        public static VRRig VRRig2(this Photon.Realtime.Player self) => // dosnt like to work if just called VRRig, name it better if you want to -sleepy
            GetVRRigFromPlayer(self);
        public static VRRig VRRig2(this NetPlayer self) => // dosnt like to work if just called VRRig, name it better if you want to -sleepy
            GetVRRigFromPlayer(self);
        public static VRRig GetVRRigFromPlayer(NetPlayer p) =>
            GorillaGameManager.StaticFindRigForPlayer(p);
        public static float Distance(this VRRig rig, Vector3 position) =>
            Vector3.Distance(rig.transform.position, position);
        public static float Distance(this VRRig rig, VRRig otherRig) =>
            rig.Distance(otherRig.transform.position);
        public static float Distance(this Vector3 point, Vector3 to) =>
            Vector3.Distance(point, to);
        public static float Distance(this VRRig rig) =>
            rig.Distance(GorillaTagger.Instance.bodyCollider.transform.position);

        public static string CreationDate(this VRRig rig) =>
            GetCreationDate(rig.Creator.UserId);

        public static readonly Dictionary<string, float> waitingForCreationDate = new Dictionary<string, float>();
        public static readonly Dictionary<string, string> creationDateCache = new Dictionary<string, string>();
        public static string GetCreationDate(string input, Action<string> onTranslated = null, string format = "MMMM dd, yyyy h:mm tt")
        {
            if (creationDateCache.TryGetValue(input, out string date))
                return date;
            if (!waitingForCreationDate.ContainsKey(input))
            {
                waitingForCreationDate[input] = Time.time + 10f;
                GetCreationCoroutine(input, onTranslated, format);
            }
            else
            {
                if (!(Time.time > waitingForCreationDate[input])) return "Loading...";
                waitingForCreationDate[input] = Time.time + 10f;
                GetCreationCoroutine(input, onTranslated, format);
            }
            return "Loading...";
        }

        public static void GetCreationCoroutine(string userId, Action<string> onTranslated = null, string format = "MMMM dd, yyyy h:mm tt")
        {
            if (creationDateCache.TryGetValue(userId, out string date))
            {
                onTranslated?.Invoke(date);
                return;
            }
            PlayFabClientAPI.GetPlayerProfile(new GetPlayerProfileRequest
            {
                PlayFabId = userId,
                ProfileConstraints = new PlayerProfileViewConstraints
                {
                    ShowCreated = true
                }
            },
            result =>
            {
                if (result.PlayerProfile?.Created == null)
                {
                    creationDateCache[userId] = "Unavailable";
                    onTranslated?.Invoke("Unavailable");
                    return;
                }
                string creationDate = result.PlayerProfile.Created.Value.ToString(format);
                creationDateCache[userId] = creationDate;
                onTranslated?.Invoke(creationDate);
            },
            error =>
            {
                creationDateCache[userId] = "Error";
                onTranslated?.Invoke("Error");
            });
        }
    }
}
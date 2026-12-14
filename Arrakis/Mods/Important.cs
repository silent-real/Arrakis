/*
 * Arrakis | Mods/Important.cs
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

using Arrakis.Extensions;
using Arrakis.Managers;
using Arrakis.Notifications;
using GorillaNetworking;
using GorillaTagScripts;
using HarmonyLib;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using static Arrakis.Menu.Main;
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace Arrakis.Mods
{
    public class Important
    {
        public static void QuitGame()
        {
            Prompt("Are you sure you want to exit Gorilla Tag.", () =>
            {
                Application.Quit();
            });
        }

        public static void UnloadMenu()
        {
            Prompt("Are you sure you want to unload the menu you wont be able to use it again unless you restart youe game", () =>
            {
                if (menu != null)
                    DestroyMenu();
            });
        }

        public static void ChangeName(string newname, bool save = true)
        {
            GorillaTagger.Instance.offlineVRRig.SetNameTagText(newname);
            PhotonNetwork.LocalPlayer.NickName = newname;
            if (save)
            {
                GorillaComputer.instance.savedName = newname;
                GorillaComputer.instance.currentName = newname;
                PlayerPrefs.SetString("playerName", newname);
                PlayerPrefs.Save();
            }
        }
        public static void CustomChangeName() =>
            KeyboardManager.Input("Enter a name", name => Prompt($"Do you want {name.ToUpper()} to save?", () => ChangeName(name.ToUpper(), true), () => ChangeName(name.ToUpper(), false)));
        public static void Disconnect() =>
            NetworkSystem.Instance.ReturnToSinglePlayer();

        public static void JoinRandomRoom() =>
            PhotonNetworkController.Instance.AttemptToJoinPublicRoom(PhotonNetworkController.Instance.currentJoinTrigger);

        public static void Reconnect()
        {
            if (NetworkSystem.Instance.InRoom)
                NetworkSystem.Instance.ReturnToSinglePlayer();
            PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(reconnectingRoomName, JoinType.Solo);
        }

        public static void DisableWindBarriers()
        {
            GameObject.Find("Environment Objects/LocalObjects_Prefab/Forest/Environment/Forest_ForceVolumes/").SetActive(false);
            GameObject.Find("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").SetActive(false);
        }
        public static void EnableWindBarriers()
        {
            GameObject.Find("Environment Objects/LocalObjects_Prefab/Forest/Environment/Forest_ForceVolumes/").SetActive(true);
            GameObject.Find("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").SetActive(true);
        }

        public static void ButtonClick()
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                Physics.Raycast(ray, out var Ray, 512f, NoInvisLayerMask());
                GorillaTagger.Instance.rightHandTriggerCollider.GetComponent<TransformFollow>().enabled = false;
                GorillaTagger.Instance.rightHandTriggerCollider.transform.position = Ray.point;
            }
            else
            {
                GorillaTagger.Instance.rightHandTriggerCollider.GetComponent<TransformFollow>().enabled = true;
            }
        }

        public static void ConnectToRegion(string region) =>
            PhotonNetwork.ConnectToRegion(region);

        public static void Reauth() =>
            MothershipAuthenticator.Instance.BeginLoginFlow();

        public static void JoinRoom(string roomCode) =>
            PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(roomCode, JoinType.Solo);
        public static void JoinCustomRoom() =>
            KeyboardManager.Input("Enter a room code", room => JoinRoom(room.ToUpper()));
        public static void DisableAFKKick() =>
            PhotonNetworkController.Instance.disableAFKKick = true;
        public static void EnsableAFKKick() =>
            PhotonNetworkController.Instance.disableAFKKick = false;

#pragma warning disable CS0618
        public static void FirstPerson()
        {
            if (TPC != null)
            {
                if (menu != null && !XRSettings.isDeviceActive)
                    return;
                TPC.fieldOfView = 90f;
                TPC.gameObject.transform.Find("CM vcam1").GetComponent<CinemachineVirtualCamera>().enabled = false;
                TPC.gameObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
                TPC.gameObject.transform.rotation = Quaternion.Lerp(TPC.transform.rotation, GorillaTagger.Instance.headCollider.transform.rotation, 0.075f);
            }
        }

        public static void DisableFirstPerson()
        {
            if (TPC != null)
            {
                TPC.fieldOfView = 60f;
                TPC.gameObject.transform.Find("CM vcam1").GetComponent<CinemachineVirtualCamera>().enabled = true;
            }
        }
#pragma warning restore CS0618

        public static void UnlockComp() =>
            GorillaComputer.instance.CompQueueUnlockButtonPress();
        public static void ChangeQueue(string queue) =>
            GorillaComputer.instance.currentQueue = queue;
        public static void ChangeGamemode(string gamemode) =>
            GorillaComputer.instance.SetGameModeWithoutButton(gamemode);
        public static void ClearNotis() =>
            NotificationManager.ClearAllNotifications();

        private static readonly HashSet<string> GoodCosmeticIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LBAAD.", "LBAAK.", "LBADE.",
            "LBAGS.", "LMAPY.", "LBANI."
        };
        public static void SavePlayerInfo()
        {
            if (!PhotonNetwork.InRoom)
                return;
            string path = Path.Combine(PluginInfo.BaseDirectory, "RoomInfo");
            Directory.CreateDirectory(path);
            string roomName = PhotonNetwork.CurrentRoom.Name;
            var info = new StringBuilder();
            info.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Players: {PhotonNetwork.CurrentRoom.PlayerCount}");
            info.AppendLine("--------------------");
            foreach (Photon.Realtime.Player plr in PhotonNetwork.PlayerList)
            {
                info.AppendLine($"PlayerName: {plr.NickName}");
                info.AppendLine($"UserId: {plr.UserId}");
                info.AppendLine($"MasterClient: {plr.IsMasterClient}");
                foreach (DictionaryEntry entry in plr.CustomProperties)
                    info.AppendLine($"[{entry.Key}] = {FormatPropValue(entry.Value)}");
                info.AppendLine("---COSMETICS---");
                var rig = GorillaGameManager.StaticFindRigForPlayer(plr);
                var cosmetics = rig?._playerOwnedCosmetics;
                if (cosmetics == null || cosmetics.Count == 0)
                {
                    info.AppendLine("Cosmetics: <none>");
                    info.AppendLine();
                    continue;
                }
                foreach (string cosmeticId in cosmetics)
                {
                    if (GoodCosmeticIds.Contains(cosmeticId))
                        info.AppendLine($"!!SPECIAL COSMETIC!! : {cosmeticId}");
                }
                info.AppendLine("Cosmetics: " + string.Join(", ", cosmetics));
                info.AppendLine();
            }
            string finalPath = Path.Combine(path, SanitizeFileName(roomName) + ".txt");
            File.AppendAllText(finalPath, info.ToString());
            NotificationManager.SendNotification("Arrakis", $"Saved player info to: {finalPath}.", 3f, Color.cyan);
        }

        private static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }

        private static string FormatPropValue(object value)
        {
            if (value == null)
                return "null";
            if (value is Hashtable ht)
            {
                StringBuilder inner = new StringBuilder("{ ");
                foreach (DictionaryEntry e in ht)
                    inner.Append($"{e.Key}={FormatPropValue(e.Value)}, ");
                inner.Append("}");
                return inner.ToString();
            }
            if (value is Array arr)
            {
                string[] parts = new string[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                    parts[i] = FormatPropValue(arr.GetValue(i));
                return $"[{string.Join(", ", parts)}]";
            }
            return $"{value} ({value.GetType().Name})";
        }

        public static async void CreatePublicLobby(string roomName)
        {
            GorillaNetworkJoinTrigger trigger = PhotonNetworkController.Instance.currentJoinTrigger;
            if (trigger == null || trigger.networkZone == "private")
            {
                float closest = float.MaxValue;
                foreach (GorillaNetworkJoinTrigger joinTrigger in GameObject.FindObjectsByType<GorillaNetworkJoinTrigger>(FindObjectsSortMode.None))
                {
                    float distance = Vector3.Distance(VRRig.LocalRig.transform.position, joinTrigger.transform.position);
                    if (distance < closest)
                    {
                        closest = distance;
                        trigger = joinTrigger;
                    }
                }
            }
            RoomConfig config = new RoomConfig
            {
                createIfMissing = true,
                isJoinable = true,
                isPublic = true,
                MaxPlayers = 10
            };
            config.CustomProps = new Hashtable
            {
                { "gameMode", trigger.GetFullDesiredGameModeString() },
                { "platform", Traverse.Create(PhotonNetworkController.Instance).Field("platformTag").GetValue<string>() },
                { "queueName", GorillaComputer.instance.currentQueue },
                { "language", LocalisationManager.CurrentLanguage.ToString() },
                { "fan_club", SubscriptionManager.IsLocalSubscribed().ToString().ToLower() }
            };
            await NetworkSystem.Instance.ConnectToRoom(roomName, config, -1);
        }
        public static string GenerateRandomString(int a = 4)
        {
            string chars = "ABCDEFGHIJKLMNPQRSTUVWXYZ123456789";
            string roomName = "";
            for (int i = 0; i < a; i++)
                roomName += chars[UnityEngine.Random.Range(0, chars.Length)];
            return roomName;
        }


        private static Dictionary<int, GameObject> triggersPool = new Dictionary<int, GameObject>();
        public static void ShowNetworkTriggers(bool isShowing)
        {
            GameObject triggers = GameObject.Find("Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab");
            for (int i = 0; i < triggers.transform.childCount; i++)
            {
                try
                {
                    Transform child = triggers.transform.GetChild(i);
                    if (child.gameObject.activeSelf)
                    {
                        if (isShowing)
                        {
                            if (!triggersPool.TryGetValue(i, out GameObject box))
                            {
                                box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                                box.transform.position = child.transform.position;
                                box.transform.rotation = child.transform.rotation;
                                box.transform.localScale = child.transform.lossyScale;
                                GameObject.Destroy(box.GetComponent<BoxCollider>());
                                triggersPool[i] = box;
                            }
                            Renderer rend = box.GetComponent<Renderer>();
                            rend.material.shader = Shader.Find("GUI/Text Shader");
                            rend.material.color = Settings.backgroundColor.GetCurrentColor();
                        }
                        else
                        {
                            foreach (var thing in triggersPool)
                            {
                                GameObject.Destroy(thing.Value);
                            }
                            triggersPool.Clear();
                        }
                    }
                }
                catch { }
            }
        }

        public static void ShowMapTriggers(bool isShowing)
        {
            GameObject triggers = GameObject.Find("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition");
            for (int i = 0; i < triggers.transform.childCount; i++)
            {
                try
                {
                    Transform child = triggers.transform.GetChild(i);
                    if (child.gameObject.activeSelf)
                    {
                        if (isShowing)
                        {
                            if (!triggersPool.TryGetValue(i, out GameObject box))
                            {
                                box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                                box.transform.position = child.transform.position;
                                box.transform.rotation = child.transform.rotation;
                                box.transform.localScale = child.transform.lossyScale;
                                GameObject.Destroy(box.GetComponent<BoxCollider>());
                                triggersPool[i] = box;
                            }
                            Renderer rend = box.GetComponent<Renderer>();
                            rend.material.shader = Shader.Find("GUI/Text Shader");
                            rend.material.color = Settings.backgroundColor.GetCurrentColor();
                        }
                        else
                        {
                            foreach (var thing in triggersPool)
                            {
                                GameObject.Destroy(thing.Value);
                            }
                            triggersPool.Clear();
                        }
                    }
                }
                catch { }
            }
        }

        public static void MutePlayer(VRRig rig, bool mute)
        {
            if (rig != null && rig != VRRig.LocalRig)
            {
                foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                {
                    if (line.linePlayer == rig.Creator)
                    {
                        line.muteButton.isOn = mute;
                        line.PressButton(line.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
                    }
                }
            }
        }

        public static void ReportPlayer(VRRig rig)
        {
            if (rig != null && rig != VRRig.LocalRig)
            {
                foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                {
                    if (line.linePlayer == rig.Creator)
                    {
                        if (!line.reportButton.isOn)
                        {
                            line.reportButton.isOn = true;
                            line.PressButton(line.reportButton.isOn, GorillaPlayerLineButton.ButtonType.Report);
                            line.PressButton(line.reportButton.isOn, GorillaPlayerLineButton.ButtonType.Cheating);
                            GorillaPlayerScoreboardLine.ReportPlayer(rig.Creator.UserId, GorillaPlayerLineButton.ButtonType.Cheating, rig.Creator.NickName);
                        }
                    }
                }
            }
        }

        public static void ReportGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;
                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (rig != null && rig != VRRig.LocalRig)
                    {
                        ReportPlayer(rig);
                    }
                }
            }
        }

        public static void ReportAll()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig != null && rig != VRRig.LocalRig)
                {
                    ReportPlayer(rig);
                }
            }
        }

        public static void MuteGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;
                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (rig != null && rig != VRRig.LocalRig)
                    {
                        foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                        {
                            if (line.linePlayer == rig.Creator)
                            {
                                if (!line.muteButton.isOn)
                                {
                                    line.muteButton.isOn = true;
                                    line.PressButton(line.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void MuteAll()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig != null && rig != VRRig.LocalRig)
                {
                    foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                    {
                        if (line.linePlayer == rig.Creator)
                        {
                            if (!line.muteButton.isOn)
                            {
                                line.muteButton.isOn = true;
                                line.PressButton(line.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
                            }
                        }
                    }
                }
            }
        }

        public static void UnMuteAll()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig != null && rig != VRRig.LocalRig)
                {
                    foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                    {
                        if (line.linePlayer == rig.Creator)
                        {
                            if (line.muteButton.isOn)
                            {
                                line.muteButton.isOn = false;
                                line.PressButton(line.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
                            }
                        }
                    }
                }
            }
        }

        public static void UnMuteGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;
                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (rig != null && rig != VRRig.LocalRig)
                    {
                        foreach (var line in GorillaScoreboardTotalUpdater.allScoreboardLines)
                        {
                            if (line.linePlayer == rig.Creator)
                            {
                                if (line.muteButton.isOn)
                                {
                                    line.muteButton.isOn = false;
                                    line.PressButton(line.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
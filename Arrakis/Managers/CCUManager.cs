/*
 * Arrakis | Managers/CCUManager.cs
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

using Newtonsoft.Json;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Arrakis.Managers
{
    public class CCUManager : MonoBehaviour
    {
        private const string UpdateURL = "https://novax.lol/arrakis/ccu/update";

        private const float HeartbeatInterval = 15f;
        public int currentCCU = 0;
        public string userId;

        private bool isSendingHeartbeat = false;

        public void Start()
        {
            userId = PhotonNetwork.LocalPlayer.UserId;
            StartCoroutine(HeartbeatLoop());
        }

        private IEnumerator HeartbeatLoop()
        {
            while (true)
            {
                if (string.IsNullOrEmpty(userId))
                    userId = PhotonNetwork.LocalPlayer.UserId;
                yield return StartCoroutine(CCURequest(userId));
                yield return new WaitForSeconds(HeartbeatInterval);
            }
        }

        public IEnumerator CCURequest(string userId)
        {
            if (isSendingHeartbeat)
                yield break;
            if (string.IsNullOrEmpty(userId))
                userId = PhotonNetwork.LocalPlayer.UserId;
            isSendingHeartbeat = true;
            string json = JsonConvert.SerializeObject(new
            {
                userid = userId
            });
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(json);
            using (UnityWebRequest request = new UnityWebRequest(UpdateURL, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bytes);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type","application/json");
                request.timeout = 5;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    CustomConsole.Log($"CCU Heartbeat failed: {request.error}", CustomConsole.LogType.Error);
                }
            }
            isSendingHeartbeat = false;
        }

        public void SendHeartbeat()
        {
            StartCoroutine(CCURequest(userId));
        }
    }
}

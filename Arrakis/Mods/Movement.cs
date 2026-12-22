/*
 * Arrakis | Mods/Movement.cs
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

using Arrakis.Classes;
using Arrakis.Extensions;
using Arrakis.Managers;
using Arrakis.Patches.Patchers;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaLocomotion;
using GorillaLocomotion.Climbing;
using Photon.Pun;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using static Arrakis.Menu.Main;
using static GorillaTag.ScienceExperimentManager;

namespace Arrakis.Mods
{
    public class Movement
    {
        public static void Fly()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * Settings.flyspeed;
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity = Vector3.zero;
            }
        }
        public static void TriggerFly()
        {
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * Settings.flyspeed;
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity = Vector3.zero;
            }
        }
        public static void HandFly()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.RightHand.controllerTransform.transform.forward * Time.deltaTime * Settings.flyspeed;
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity = Vector3.zero;
            }
        }
        public static void NoclipFly()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * Settings.flyspeed;
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity = Vector3.zero;
            }
             foreach (MeshCollider collider in GameObject.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None))
                    collider.enabled = !InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive);
        }

        public static void HoverFly()
        {
            GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
            GorillaTagger.Instance.rigidbody.useGravity = false;
            GorillaTagger.Instance.rigidbody.AddForce(-Physics.gravity, ForceMode.Acceleration);
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
                GorillaTagger.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * Time.deltaTime * 23f;
        }

        public static void BarkFly() // taken from my private client -nova
        {
            Rigidbody rb = GTPlayer.Instance.bodyCollider.attachedRigidbody;
            if (rb == null || !XRSettings.isDeviceActive)
                return;

            Vector2 left = InputManager.GetAxis(InputManager.Hand.Left);
            Vector2 right = InputManager.GetAxis(InputManager.Hand.Right);

            Transform body = GTPlayer.Instance.bodyCollider.transform;
            Vector3 forward = Vector3.ProjectOnPlane(body.forward, Vector3.up).normalized;
            Vector3 rightDir = Vector3.ProjectOnPlane(body.right, Vector3.up).normalized;

            Vector3 movement = rightDir * left.x + forward * left.y + Vector3.up * right.y;

            rb.AddForce(-Physics.gravity, ForceMode.Acceleration);
            rb.linearVelocity = Vector3.zero;

            GorillaTagger.Instance.rigidbody.transform.position += movement * 15f * Time.deltaTime;
        }

        public static int currentSpeedBoostIndex = 0;
        private static float currentSpeedboostAmount = 7.5f;
        private static string[] speedBoostNames = new string[]
        {
            "Default", "Fast", "Faster", "Extreme"
        };
        public static void SpeedBoost() =>
            GTPlayer.Instance.maxJumpSpeed = currentSpeedboostAmount;

        public static void GripSpeedBoost()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right))
            {
                GTPlayer.Instance.maxJumpSpeed = currentSpeedboostAmount;
            }
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left))
            {
                GTPlayer.Instance.maxJumpSpeed = currentSpeedboostAmount;
            }
        }

        public static void ChangeSpeedBoostAmount(bool increment = true)
        {
            if (increment)
            {
                currentSpeedBoostIndex = (currentSpeedBoostIndex + 1) % speedBoostNames.Length;
            }
            else
            {
                currentSpeedBoostIndex = (currentSpeedBoostIndex - 1 + speedBoostNames.Length) % speedBoostNames.Length;
            }

            switch (currentSpeedBoostIndex)
            {
                case 0: currentSpeedboostAmount = 7.5f; break; // Default
                case 1: currentSpeedboostAmount = 8.7f; break; // Fast
                case 2: currentSpeedboostAmount = 9.7f; break; // Faster
                case 3: currentSpeedboostAmount = 14.7f; break; // Extreme
            }
            GetIndex("Change Speedboost Amount").overlapText = $"Change Speedboost Amount <color=grey>[<color=cyan>{speedBoostNames[currentSpeedBoostIndex]}</color>]</color>";
        }

        public static void SlideControl() =>
            GTPlayer.Instance.slideControl = 1.5f;
        public static void FixSlideControl() =>
            GTPlayer.Instance.slideControl = 0.00425f;

        public static void PSA()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position += GorillaTagger.Instance.bodyCollider.transform.forward * (Time.deltaTime * 5f);
                if (!GTPlayer.Instance.IsGroundedHand)
                {
                    if (GTPlayer.Instance.transform.position.y > 1f)
                    {
                        GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x,
                            -15f,GorillaTagger.Instance.rigidbody.linearVelocity.z);
                    }
                }
                else
                {
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }
        }

        public static void ExcelFly()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity += GTPlayer.Instance.RightHand.controllerTransform.right / 2f;
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Left, !XRSettings.isDeviceActive))
                GTPlayer.Instance.bodyCollider.attachedRigidbody.linearVelocity += -GTPlayer.Instance.LeftHand.controllerTransform.right / 2f;
        }


        private static float y;
        private static float p;

        public static void WasdFly()
        {
            if (searching)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            Transform parent = GTPlayer.Instance.GetControllerTransform(false).parent;

            bool w = Keyboard.current.wKey.isPressed;
            bool a = Keyboard.current.aKey.isPressed;
            bool s = Keyboard.current.sKey.isPressed;
            bool d = Keyboard.current.dKey.isPressed;
            bool space = Keyboard.current.spaceKey.isPressed;
            bool control = Keyboard.current.leftCtrlKey.isPressed;
            bool shift = Keyboard.current.leftShiftKey.isPressed;

            rb.useGravity = false;
            rb.AddForce(-Physics.gravity, ForceMode.Acceleration);

            float speed = shift ? 20f : 10f;

            Vector3 movement = Vector3.zero;

            if (w) movement += parent.forward;
            if (s) movement -= parent.forward;
            if (a) movement -= parent.right;
            if (d) movement += parent.right;
            if (space) movement += parent.up;
            if (control) movement -= parent.up;

            Vector3 velocity = movement.normalized * speed;
            if (movement.sqrMagnitude > 0.001f)
            {
                rb.linearVelocity = movement.normalized * speed;
            }
            else
            {
                rb.linearVelocity = Vector3.zero;
            }
            if (Mouse.current.rightButton.isPressed)
            {
                Vector2 m = Mouse.current.delta.ReadValue();

                y += m.x * 0.2f;
                p -= m.y * 0.2f;
                p = Mathf.Clamp(p, -89f, 89f);
                parent.rotation = Quaternion.Euler(p, y, 0f);
            }
            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
        }


        private static GameObject platR = null;
        private static GameObject platL = null;
        private static GameObject[] platRHandCover = null;
        private static GameObject[] platLHandCover = null;
        private static GameObject CreateCoverPanel(Transform hand, Vector3 offset, Vector3 dimensions, float scale, Color color)
        {
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.transform.position = hand.TransformPoint(offset * scale);
            panel.transform.rotation = hand.rotation;
            panel.transform.localScale = dimensions * scale;
            panel.GetComponent<Renderer>().enabled = false;
            return panel;
        }

        private static GameObject[] CreateHandCover(Transform hand, float scale)
        {
            float thickness = 0.0125f;
            float width = 0.18f;
            float height = 0.16f;
            float depth = 0.22f;
            float x = width / 2f;
            float y = height / 2f;
            float z = depth / 2f;
            float t = thickness;
            Color color = Settings.backgroundColor.GetCurrentColor();
            return new GameObject[]
            {
                CreateCoverPanel(hand, new Vector3(-x + t / 2f, 0f, 0f), new Vector3(t, height, depth), scale, color),
                CreateCoverPanel(hand, new Vector3(x - t / 2f, 0f, 0f), new Vector3(t, height, depth), scale, color),
                CreateCoverPanel(hand, new Vector3(0f, y - t / 2f, 0f), new Vector3(width - 2f * t, t, depth), scale, color),
                CreateCoverPanel(hand, new Vector3(0f, -y + t / 2f, 0f), new Vector3(width - 2f * t, t, depth), scale, color),
                CreateCoverPanel(hand, new Vector3(0f, 0f, z - t / 2f), new Vector3(width - 2f * t, height - 2f * t, t), scale, color),
                CreateCoverPanel(hand, new Vector3(0f, 0f, -z + t / 2f), new Vector3(width - 2f * t, height - 2f * t, t), scale, color)
            };
        }

        private static void DestroyHandCover(ref GameObject[] cover)
        {
            if (cover == null)
                return;
            foreach (GameObject panel in cover)
            {
                if (panel != null)
                    GameObject.Destroy(panel);
            }
            cover = null;
        }

        public static void Platforms(bool trigger = false, bool invis = false)
        {
            float scale = Settings.scaleWithPlayer ? GTPlayer.Instance.scale : 1f;
            if (trigger ? InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive)
                : InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                if (platR == null)
                {
                    Transform hand = GorillaTagger.Instance.rightHandTransform;
                    platR = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platR.transform.position = hand.position;
                    platR.transform.rotation = hand.rotation;
                    platR.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f) * scale;
                    platR.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                    if (Settings.stickyplats)
                    {
                        platRHandCover = CreateHandCover(hand, scale);
                    }
                }
            }
            else
            {
                if (platR != null)
                {
                    GameObject.Destroy(platR);
                    platR = null;
                }
                DestroyHandCover(ref platRHandCover);
            }

            if (trigger ? InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Left, !XRSettings.isDeviceActive)
                : InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left, !XRSettings.isDeviceActive))
            {
                if (platL == null)
                {
                    Transform hand = GorillaTagger.Instance.leftHandTransform;

                    platL = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platL.transform.position = hand.position;
                    platL.transform.rotation = hand.rotation;
                    platL.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f) * scale;
                    platL.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                    platL.GetComponent<Renderer>().enabled = !invis;
                    if (Settings.stickyplats)
                    {
                        platLHandCover = CreateHandCover(hand, scale);
                    }
                }
            }
            else
            {
                if (platL != null)
                {
                    GameObject.Destroy(platL);
                    platL = null;
                }
                DestroyHandCover(ref platLHandCover);
            }
        }


        public static void NoClip()
        {
            foreach (MeshCollider collider in GameObject.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None))
                collider.enabled = !InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive);
        }

        public static void NoTagFreeze(bool notagfreeze) =>
            GTPlayer.Instance.disableMovement = !notagfreeze;

        public static void SteamLongArms() =>
            GTPlayer.Instance.transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
        public static void LongArms() =>
            GTPlayer.Instance.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
        public static void DisableLongArms() =>
            GTPlayer.Instance.transform.localScale = new Vector3(1f, 1f, 1f);

        private static bool tp = false;
        public static void TPGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                if (GetGunInput(true))
                {
                    if (!tp)
                    {
                        GTPlayer.Instance.TeleportTo(NewPointer.transform.position, Quaternion.identity, true);
                        tp = true;
                    }
                }
                else
                    tp = false;
            }
        }

        private static bool airstried = false;
        public static void Airstrike()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                if (GetGunInput(true))
                {
                    if (!airstried)
                    {
                        GTPlayer.Instance.TeleportTo(NewPointer.transform.position + new Vector3(0f, 70f, 0f), Quaternion.identity, true);
                        airstried = true;
                    }
                }
                else
                    airstried = false;
            }
        }

        public static GameObject lp;
        public static GameObject rp;
        public static void CreatePredThingy()
        {
            lp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(lp.GetComponent<BoxCollider>());
            lp.GetComponent<Renderer>().enabled = false;
            lp.AddComponent<GorillaVelocityTracker>();
            rp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(rp.GetComponent<BoxCollider>());
            rp.GetComponent<Renderer>().enabled = false;
            rp.AddComponent<GorillaVelocityTracker>();
        }
        public static void RemovePredThingy()
        {
            Object.Destroy(lp);
            Object.Destroy(rp);
        }
        public static void Preds()
        {
            lp.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
            rp.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
            GTPlayer.Instance.leftHand.controllerTransform.position -= lp.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0) * 0.025f;
            GTPlayer.Instance.rightHand.controllerTransform.transform.position -= rp.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0) * 0.025f;
        }
        public static void RigGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                if (GetGunInput(true))
                {
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position = NewPointer.transform.position;
                }
                else
                    VRRig.LocalRig.enabled = true;
            }
        }

        public static void GrabRig()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
            }
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left, !XRSettings.isDeviceActive))
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
            }
            if (!InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive) && !InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left, !XRSettings.isDeviceActive))
                VRRig.LocalRig.enabled = true;
        }


        public static void FixRig() =>
            VRRig.LocalRig.enabled = true;

        public static void GhostMonkey()
        {
            if (InputManager.GetInput(InputManager.InputType.Secondary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
                VRRig.LocalRig.enabled = false;
            else
                VRRig.LocalRig.enabled = true;
        }

        private static bool ghostButtonLast;
        private static bool invisButtonLast;
        public static void ToggleGhostMonkey()
        {
            bool button = InputManager.GetInput(InputManager.InputType.Secondary, InputManager.Hand.Right, !XRSettings.isDeviceActive);
            if (button && !ghostButtonLast)
                VRRig.LocalRig.enabled = !VRRig.LocalRig.enabled;
            ghostButtonLast = button;
        }

        public static void InvisMonke()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = new Vector3(3423f, 32432f, 324324f);
            }
            else
                VRRig.LocalRig.enabled = true;
        }
        public static void ToggleInvisMonkey()
        {
            bool button = InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right, !XRSettings.isDeviceActive);
            if (button && !invisButtonLast)
            {
                bool enabled = !VRRig.LocalRig.enabled;
                VRRig.LocalRig.enabled = enabled;
                if (!enabled)
                    VRRig.LocalRig.transform.position = new Vector3(3423f, 32432f, 324324f);
            }
            invisButtonLast = button;
        }

        public static float delay;
        public static void Bees()
        {
            VRRig.LocalRig.enabled = false;
            if (Time.time > delay)
            {
                VRRig target = RigManager.GetRandomVRRig(false);
                VRRig.LocalRig.transform.position = target.transform.position + Vector3.up;
                VRRig.LocalRig.head.rigTarget.transform.LookAt(target.transform.position);
                VRRig.LocalRig.leftHand.rigTarget.transform.position = target.transform.position;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = target.transform.position;
                delay = Time.time + 0.6f;
            }
        }


        public static void SpazRig()
        {
            VRRig.LocalRig.head.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
            VRRig.LocalRig.leftHand.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
            VRRig.LocalRig.rightHand.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
        }
        public static void SpazHands()
        {
            VRRig.LocalRig.leftHand.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
            VRRig.LocalRig.rightHand.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
        }
        public static void SpazHead() =>
            VRRig.LocalRig.head.rigTarget.eulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));

        public static void FixHead()
        {
            VRRig.LocalRig.head.trackingRotationOffset.x = 0f;
            VRRig.LocalRig.head.trackingRotationOffset.y = 0f;
            VRRig.LocalRig.head.trackingRotationOffset.z = 0f;
        }

        public static void UpsidedownHead() =>
            VRRig.LocalRig.head.trackingRotationOffset.z = 180f;
        public static void BackwardsHead() =>
           VRRig.LocalRig.head.trackingRotationOffset.y = 180f;
        public static void SidewaysHead() =>
            VRRig.LocalRig.head.trackingRotationOffset.y = 90f;


        private static float headSpinSpeed = 10f;
        public static void SpinHead(string axis)
        {
            if (VRRig.LocalRig.enabled)
            {
                switch (axis.ToLower())
                {
                    case "x":
                        VRRig.LocalRig.head.trackingRotationOffset.x += headSpinSpeed;
                        break;
                    case "y":
                        VRRig.LocalRig.head.trackingRotationOffset.y += headSpinSpeed;
                        break;
                    case "z":
                        VRRig.LocalRig.head.trackingRotationOffset.z += headSpinSpeed;
                        break;
                    default:
                        return;
                }
            }
            else
            {
                switch (axis.ToLower())
                {
                    case "x":
                        VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(headSpinSpeed, 0f, 0f));
                        break;
                    case "y":
                        VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(0f, headSpinSpeed, 0f));
                        break;
                    case "z":
                        VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(0f, 0f, headSpinSpeed));
                        break;
                    default:
                        return;
                }
            }
        }

        public static void Rotate(Quaternion rot) =>
            VRRig.LocalRig.transform.rotation = rot;

        public static void FakeFBT()
        {
            Rotate(Camera.main.transform.rotation);
            VRRig.LocalRig.head.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
            VRRig.LocalRig.leftHand.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
            VRRig.LocalRig.rightHand.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
        }
        public static void SpazBody() =>
            Rotate(Random.rotation);

        static Vector3 normal2;
        static Vector3 vel2;
        static float dist2;
        static int layers;
        static bool DoOnce2;
        static float maxD2;
        public static float WallWalkPower = 8.8f;
        public static void WallWalk()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                if (!DoOnce2)
                {
                    maxD2 = 1f;
                    layers = int.MaxValue;
                    DoOnce2 = true;
                }
                RaycastHit raycastHit;
                Physics.Raycast(GorillaTagger.Instance.rightHandTransform.position, -GorillaTagger.Instance.rightHandTransform.right, out raycastHit, 1f, layers);
                RaycastHit raycastHit2;
                Physics.Raycast(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.leftHandTransform.right, out raycastHit2, 1f, layers);
                if (raycastHit2.distance > raycastHit.distance)
                {
                    normal2 = raycastHit.normal;
                    dist2 = raycastHit.distance;
                }
                else
                {
                    normal2 = raycastHit2.normal;
                    dist2 = raycastHit2.distance;
                }
                if (dist2 < maxD2)
                {
                    vel2 = normal2 * (WallWalkPower * Time.deltaTime);
                    GorillaTagger.Instance.bodyCollider.attachedRigidbody.linearVelocity -= vel2;
                }
                else
                {
                    GorillaTagger.Instance.bodyCollider.attachedRigidbody.useGravity = true;
                }
            }
            else
            {
                GorillaTagger.Instance.bodyCollider.attachedRigidbody.useGravity = true;
            }
        }
        public static void AutoKayflock()
        {
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GorillaTagger.Instance.rightHandTransform.position = RandomVector3(310);
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * Settings.flyspeed;
            }
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Left, !XRSettings.isDeviceActive))
            {
                GorillaTagger.Instance.leftHandTransform.position = RandomVector3(310);
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * Settings.flyspeed;
            }
        }

        private static GameObject checkpoint = null;
        public static void CheckPoint()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                if (checkpoint == null)
                {
                    checkpoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    checkpoint.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    checkpoint.GetComponent<Renderer>().material.color = Color.white;
                    GameObject.Destroy(checkpoint.GetComponent<Collider>());
                }
                checkpoint.transform.position = VRRig.LocalRig.rightHandTransform.position;
                checkpoint.transform.rotation = VRRig.LocalRig.rightHandTransform.rotation;
            }
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GTPlayer.Instance.transform.position = checkpoint.transform.position + new Vector3(0f, 0.5f, 0f);
                GameObject.Destroy(checkpoint, 0.2f);
                checkpoint = null;
            }
        }
        public static void DisableCheckPoint()
        {
            GameObject.Destroy(checkpoint);
            checkpoint = null;
        }

        private static GameObject C4Object;
        public static void C4()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right))
            {
                if (C4Object == null)
                {
                    C4Object = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Object.Destroy(C4Object.GetComponent<SphereCollider>());
                    C4Object.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    C4Object.GetComponent<Renderer>().material.color = Color.white;
                }
                C4Object.transform.position = GorillaTagger.Instance.rightHandTransform.position;
            }
            if (C4Object != null)
            {
                if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right))
                {
                    Vector3 dir = GorillaTagger.Instance.bodyCollider.transform.position - C4Object.transform.position;
                    dir.Normalize();
                    GorillaTagger.Instance.rigidbody.linearVelocity += 25f * dir;
                    Object.Destroy(C4Object);
                    C4Object = null;
                }
                else
                    C4Object.GetComponent<Renderer>().material.color = Color.red;
            }
        }

        public static void DisableC4()
        {
            if (C4Object != null)
            {
                Object.Destroy(C4Object);
                C4Object = null;
            }
        }

        public static void PiggybackGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;

                if (lockTarget != null && gunLocked)
                {
                    GTPlayer.Instance.transform.position = lockTarget.transform.position + new Vector3(0f, 0.7f, 0f);
                }

                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (!rig.IsLocal())
                    {
                        lockTarget = rig;
                        gunLocked = true;
                    }
                }
            }
            else
            {
                lockTarget = null;
                gunLocked = false;
            }
        }

        public static void FollowPlayerGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;

                if (lockTarget != null && gunLocked)
                {
                    GTPlayer.Instance.transform.position = Vector3.Lerp(GTPlayer.Instance.transform.position, lockTarget.transform.position, Time.deltaTime * 2f);
                }

                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (!rig.IsLocal())
                    {
                        lockTarget = rig;
                        gunLocked = true;
                    }
                }
            }
            else
            {
                lockTarget = null;
                gunLocked = false;
            }
        }

        public static void RigFollowPlayerGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                RaycastHit Ray = GunData.Ray;

                if (lockTarget != null && gunLocked)
                {
                    if (!VRRig.LocalRig.enabled)
                    {
                        VRRig.LocalRig.transform.position = Vector3.Lerp(VRRig.LocalRig.transform.position, lockTarget.transform.position, Time.deltaTime * 2f);
                        VRRig.LocalRig.head.rigTarget.transform.LookAt(lockTarget.headMesh.transform.position);
                    }
                }

                if (GetGunInput(true))
                {
                    VRRig rig = Ray.collider.GetComponentInParent<VRRig>();
                    if (!rig.IsLocal())
                    {
                        VRRig.LocalRig.enabled = false;
                        lockTarget = rig;
                        gunLocked = true;
                    }
                }
            }
            else
            {
                VRRig.LocalRig.enabled = true;
                lockTarget = null;
                gunLocked = false;
            }
        }

        public static void PlatformSpam()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                GameObject.Destroy(platform.GetComponent<Collider>());
                platform.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                platform.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                platform.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f);
                platform.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                GameObject.Destroy(platform, 2f);
            }
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left, !XRSettings.isDeviceActive))
            {
                GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                GameObject.Destroy(platform.GetComponent<Collider>());
                platform.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                platform.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
                platform.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f);
                platform.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                GameObject.Destroy(platform, 2f);
            }
        }

        public static void Frozone()
        {
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                platform.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                platform.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                platform.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f);
                platform.GetOrAddComponent<GorillaSurfaceOverride>().overrideIndex = 61;
                platform.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                GameObject.Destroy(platform, 2f);
            }
            if (InputManager.GetInput(InputManager.InputType.Grip, InputManager.Hand.Left, !XRSettings.isDeviceActive))
            {
                GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                platform.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                platform.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
                platform.transform.localScale = new Vector3(0.0125f, 0.28f, 0.3825f);
                platform.GetOrAddComponent<GorillaSurfaceOverride>().overrideIndex = 61;
                platform.GetComponent<Renderer>().material.color = Settings.backgroundColor.GetCurrentColor();
                GameObject.Destroy(platform, 2f);
            }
        }
        public static void PullBoost()
        {
            if (!InputManager.GetInput(InputManager.InputType.Joystick, InputManager.Hand.Right, !XRSettings.isDeviceActive)) return;
            if (!GTPlayer.Instance.leftHand.wasColliding && !GTPlayer.Instance.rightHand.wasColliding) return;
            Vector3 moveDir = GTPlayer.Instance.bodyCollider.transform.forward;
            float currentStrength = 15f;
            RaycastHit groundHit;
            if (Physics.Raycast(GTPlayer.Instance.transform.position + Vector3.up * 0.5f, Vector3.down, out groundHit, 2f))
            {
                float angle = Vector3.Angle(groundHit.normal, Vector3.up);
                if (angle > 5f)
                {
                    Vector3 slopeDir = Vector3.ProjectOnPlane(moveDir, groundHit.normal).normalized;
                    bool goingUp = Vector3.Dot(moveDir, groundHit.normal) < 0;
                    if (goingUp)
                    {
                        currentStrength = 15f * 0.8f;
                        moveDir = slopeDir;
                    }
                    else
                    {
                        currentStrength = 15f * 1.5f;
                        moveDir = slopeDir;
                    }
                }
            }
            Rigidbody rb = GTPlayer.Instance.bodyCollider.attachedRigidbody;
            Vector3 originalVelocity = rb.linearVelocity;
            rb.linearVelocity = Vector3.zero;
            GTPlayer.Instance.transform.position += moveDir * (Time.deltaTime * currentStrength);
            rb.linearVelocity = originalVelocity;
        }

        public static bool LastTouchL;
        public static bool LastTouchR;
        public static void PullMod()
        {
            if ((!GTPlayer.Instance.IsHandTouching(true) && LastTouchL) && InputManager.GetInput(InputManager.InputType.Joystick, InputManager.Hand.Left, !XRSettings.isDeviceActive) || (!GTPlayer.Instance.IsHandTouching(false) && LastTouchR) && InputManager.GetInput(InputManager.InputType.Joystick, InputManager.Hand.Right, !XRSettings.isDeviceActive))
            {
                Vector3 velocity = GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity;
                GTPlayer.Instance.transform.position += new Vector3(velocity.x * 0.08f, 0f, velocity.z * 0.08f);
            }
            LastTouchL = GTPlayer.Instance.IsHandTouching(true);
            LastTouchR = GTPlayer.Instance.IsHandTouching(false);
        }

        public static void StopFlip()
        {
            GTPlayer.Instance.UnsetGravityOverride(GTPlayer.Instance);
            GTPlayerTransform.ApplyRotationOverride(Quaternion.identity, Time.frameCount);
        }

        public static bool flipping;
        public static float flipStart;
        public static Quaternion flipFrom;
        public static Vector3 flipAxis;
        public const float flipDuration = 1f;
        public static void Flip()
        {
            if (!flipping && (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive) || InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Left, !XRSettings.isDeviceActive)) && VRRig.LocalRig.enabled)
            {
                if (GTPlayer.Instance.playerRigidBody)
                {
                    flipping = true;
                    flipStart = Time.time;
                    flipAxis = InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right, !XRSettings.isDeviceActive) ? VRRig.LocalRig.transform.right : -VRRig.LocalRig.transform.right;
                    flipFrom = GTPlayer.Instance?.playerRigidBody?.rotation ?? Quaternion.identity;
                }
            }
            if (!flipping) return;

            float t = (Time.time - flipStart) / flipDuration;
            if (t >= 1f)
            {
                flipping = false;
                GTPlayerTransform.ApplyRotationOverride(flipFrom, Time.frameCount);

                return;
            }
            var rot = Quaternion.AngleAxis(-360f * t, flipAxis) * flipFrom;
            GTPlayerTransform.ApplyRotationOverride(rot, Time.frameCount);
        }
        public static void ToggleTorsoPatch(bool enabled, int mode = 0)
        {
            TorsoPatch.enabled = enabled;
            TorsoPatch.mode = mode;
            if (!enabled && VRRigTorso != null)
                Object.Destroy(VRRigTorso);
        }
        public static GameObject VRRigTorso;
        public static void SmoothBody()
        {
            ToggleTorsoPatch(true, 3);
            if (VRRigTorso == null)
                VRRigTorso = new GameObject("Arrakis_vrrigtorso");
            VRRigTorso.transform.rotation = Quaternion.Lerp(VRRigTorso.transform.rotation,
                Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f), Time.deltaTime * 6.5f);
        }

        private static LineRenderer lineL;
        private static LineRenderer lineR;
        public static void SpiderMan()
        {
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right))
            {
                if (lineR == null)
                {
                    lineR = new GameObject().AddComponent<LineRenderer>();
                    lineR.useWorldSpace = true;
                    lineR.startWidth = 0.02f;
                    lineR.endWidth = 0.02f;
                    lineR.startColor = Settings.backgroundColor.GetCurrentColor();
                    lineR.endColor = Settings.backgroundColor.GetCurrentColor();
                    lineR.positionCount = 2;
                }
                RaycastHit hit;
                Physics.Raycast(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.forward, out hit, 512f, NoInvisLayerMask());
                lineR.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
                lineR.SetPosition(1, hit.point);
            }

            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right))
            {
                if (lineL == null)
                {
                    lineL = new GameObject().AddComponent<LineRenderer>();
                    lineL.useWorldSpace = true;
                    lineL.startWidth = 0.02f;
                    lineL.endWidth = 0.02f;
                    lineL.startColor = Settings.backgroundColor.GetCurrentColor();
                    lineL.endColor = Settings.backgroundColor.GetCurrentColor();
                    lineL.positionCount = 2;
                }
                RaycastHit hit;
                Physics.Raycast(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.leftHandTransform.forward, out hit, 512f, NoInvisLayerMask());
                lineL.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
                lineL.SetPosition(1, hit.point);
            }
        }

        public static void DisableSpiderMan()
        {
            if (lineR != null)
            {
                GameObject.Destroy(lineR.gameObject);
                lineR = null;
            }
            if (lineL != null)
            {
                GameObject.Destroy(lineL.gameObject);
                lineL = null;
            }
        }

        public static void TeleportToMap(string map)
        {
            Vector3 targetPos;
            switch (map.ToLower())
            {
                case "stump": targetPos = new Vector3(-66.97f, 12.48f, -83.02f); break;
                case "canyons": targetPos = new Vector3(-80.89f, 12.09f, -100.46f); break;
                case "caves": targetPos = new Vector3(-73.29f, -14.52f, -39.86f); break;
                case "city": targetPos = new Vector3(-62.49f, 17.04f, -100.95f); break;
                case "beach": targetPos = new Vector3(-13.83f, 30f, -19.3f); break;
                case "clouds": targetPos = new Vector3(-76.34f, 164f, -98.04f); break;
                case "mountains": targetPos = new Vector3(-19.8f, 18.8f, -106.72f); break;
                case "mall": targetPos = new Vector3(-64.81f, 6.88f, -102.04f); break;
                default: return;
            }
            GTPlayer.Instance.TeleportTo(targetPos, GTPlayer.Instance.transform.rotation, false, true);
        }

        private static readonly Dictionary<GorillaSurfaceOverride, float> velocityArchive = new Dictionary<GorillaSurfaceOverride, float>();
        public static void SlipSlap()
        {
            foreach (var surface in GameObject.FindObjectsByType<GorillaSurfaceOverride>(FindObjectsSortMode.None))
            {
                float slidePercent = surface.slidePercentageOverride > 0f ? surface.slidePercentageOverride : GTPlayer.Instance.materialData[surface.overrideIndex].slidePercent;
                if (slidePercent > 0f)
                {
                    velocityArchive[surface] = surface.extraVelMultiplier;
                    surface.extraVelMultiplier += slidePercent;
                }
            }
        }
        public static void DisableSlipSlap()
        {
            foreach (var vel in velocityArchive)
                vel.Key.extraVelMultiplier = vel.Value;
            velocityArchive.Clear();
        }

        public static void TeleportToRandom()
        {
            if (PhotonNetwork.InRoom)
            {
                List<VRRig> rigs = VRRigCache.ActiveRigs.ToList();
                System.Random random = new System.Random();
                int rand = random.Next(0, rigs.Count);
                VRRig rig = rigs[rand];
                GTPlayer.Instance.TeleportTo(rig.transform.position - GTPlayer.Instance.bodyCollider.transform.position + GTPlayer.Instance.transform.position, new Quaternion(0, 0, 0, 0));
            }
        }

        public static void LowGravity() =>
           GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 6.55f, ForceMode.Acceleration);

        public static void ZeroGravity() =>
            GorillaTagger.Instance.rigidbody.AddForce(-Physics.gravity, ForceMode.Acceleration);

        public static void HighGravity() =>
            GorillaTagger.Instance.rigidbody.AddForce(Vector3.down * 7.66f, ForceMode.Acceleration);


        public static void LongJumpHelper()
        {
            if (InputManager.GetInput(InputManager.InputType.Primary, InputManager.Hand.Right))
            {
                GTPlayer.Instance.bodyCollider.attachedRigidbody.AddForce(Vector3.up * 3.6f, ForceMode.Acceleration);
            }
        }

        private static Vector3 driveDirec;
        private static float driveS = 10f;
        public static void CarMonkey()
        {
            Vector2 stick = InputManager.GetAxis(InputManager.Hand.Left);
            driveDirec = Vector2.Lerp(driveDirec, stick, 0.05f);
            Vector3 pos = GorillaTagger.Instance.bodyCollider.transform.forward * driveDirec.y + GorillaTagger.Instance.bodyCollider.transform.right * driveDirec.x;
            Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out var Ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);
            Vector3 velo = pos * driveS;
            if (Ray.distance < 0.2f && (Mathf.Abs(driveDirec.x) > 0.05f || Mathf.Abs(driveDirec.y) > 0.05f))
                GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(velo.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, velo.z);
        }


        private static readonly Dictionary<Transform, Vector3> lastHandPos = new();
        public static void PunchMod()
        {
            Vector3 bodyPos = VRRig.LocalRig.bodyTransform.position;
            foreach (var rig in VRRigCache.ActiveRigs)
            {
                if (!rig.IsLocal())
                {
                    Punch(rig.leftHandTransform, bodyPos);
                    Punch(rig.rightHandTransform, bodyPos);
                }
            }
        }
        private static void Punch(Transform hand, Vector3 bodyPos)
        {
            Vector3 pos = hand.position;
            if (lastHandPos.TryGetValue(hand, out var last) && Vector3.Distance(pos, bodyPos) < 0.25f)
                GorillaTagger.Instance.rigidbody.linearVelocity += (pos - last).normalized * 10f;
            lastHandPos[hand] = pos;
        }

        public static void BunnyHop()
        {
            Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out var Ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);
            if (Ray.distance < 0.15f)
                GorillaTagger.Instance.rigidbody.linearVelocity =
                    new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, GTPlayer.Instance.jumpMultiplier * 3.1212f, GorillaTagger.Instance.rigidbody.linearVelocity.z);
        }


        private static bool flipApplied;
        private static Quaternion normalRot = Quaternion.identity;
        private static Quaternion upsideDownRot = Quaternion.identity;

        public static void Upsidedown()
        {
            if (GTPlayer.Instance == null || GTPlayer.Instance.playerRigidBody == null) return;
            TorsoPatch.upsideDown = true;
            if (!flipApplied)
            {
                float yaw = GorillaTagger.Instance.mainCamera.transform.eulerAngles.y;
                Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                normalRot = GTPlayer.Instance.playerRigidBody.rotation;
                upsideDownRot = Quaternion.AngleAxis(180f, forward) * normalRot;
                flipApplied = true;
            }
            ToggleTorsoPatch(true, 4);
            GTPlayerTransform.ApplyRotationOverride(upsideDownRot, Time.frameCount);
        }

        public static void DisableUpsidedown()
        {
            TorsoPatch.upsideDown = false;
            ToggleTorsoPatch(false);
            if (!flipApplied) return;
            flipApplied = false;
            GTPlayerTransform.ApplyRotationOverride(normalRot, Time.frameCount);
        }

        public static void UpAndDown()
        {
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right))
            {
                GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * 5f * 3f);
            }
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Left))
            {
                GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * 5f * -3f);
            }
        }
        public static void LeftAndRight()
        {
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Right))
            {
                GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.right * (Time.deltaTime * 5f * 3f);
            }
            if (InputManager.GetInput(InputManager.InputType.Trigger, InputManager.Hand.Left))
            {
                GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.right * (Time.deltaTime * 5f * -3f);
            }
        }
    }
}
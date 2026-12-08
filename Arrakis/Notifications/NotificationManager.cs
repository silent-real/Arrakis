/*
 * Arrakis | Notifications/NotificationManager.cs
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

using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Arrakis.Notifications
{
    public class NotificationManager : MonoBehaviour
    {
        public static NotificationManager instance;
        public GameObject HUDObj;
        public GameObject HUDObj2;
        private GameObject MainCamera;
        private Camera mainCam;
        private Material alertMaterial;
        private Font arial;
        private RectTransform vrContainer;
        private VerticalLayoutGroup vrLayout;
        private bool HasInit;
        public static float notificationDecayTime = 1f;
        private static readonly List<Notification> activeNotifications = new List<Notification>();
        private GUIStyle pcNotificationStyle;

        private const float FadeTime = 0.2f;
        private const float RowAlpha = 0.85f;
        private const int MaxNotifications = 8;

        private const float VrDistance = 1.6f;
        private const float VrSideFraction = 0.3f;
        private const float VrDownFraction = 0.4f;
        private const float VrScale = 0.0025f;

        private const int VrFontSize = 25;
        private const float VrLineHeight = 30f;
        private const float VrRowPadY = 4f;
        private const float VrRowSpacing = 3f;
        private const float VrAccentWidth = 4f;

        public static readonly Color EnabledColor = new Color(0.2f, 0.9f, 0.3f);
        public static readonly Color DisabledColor = new Color(0.95f, 0.2f, 0.2f);
        public static readonly Color FavoriteColor = new Color(1f, 0.85f, 0.1f);
        public static readonly Color DefaultBarColor = new Color(0.6f, 0.6f, 0.6f);

        private static bool InVR => XRSettings.isDeviceActive;

        private void Start()
        {
            instance = this;
        }

        private static FontStyle NotiStyle()
        {
            FontStyle style = Settings.currentStyle;
            if (style == FontStyle.BoldAndItalic)
                return FontStyle.Bold;
            if (style == FontStyle.Italic)
                return FontStyle.Normal;
            return style;
        }

        private static Color ThemeText() => Settings.textColors != null && Settings.textColors.Length > 0 ? Settings.textColors[0] : Color.white;

        private static Color ThemeRow()
        {
            Color c = Color.black;
            if (Settings.buttonColors != null && Settings.buttonColors.Length > 0 &&
                Settings.buttonColors[0]?.colors != null && Settings.buttonColors[0].colors.Length > 0)
                c = Settings.buttonColors[0].colors[0].color;
            c.a = RowAlpha;
            return c;
        }

        private static Color ThemeAccent(int index)
        {
            var bg = Settings.backgroundColor;
            if (bg == null || bg.colors == null || bg.colors.Length == 0)
                return Color.white;
            if (bg.colors.Length == 1)
                return bg.colors[0].color;
            float t = Mathf.PingPong(Time.time * 0.5f + index * 0.08f, 1f);
            return Color.Lerp(bg.colors[0].color, bg.colors[bg.colors.Length - 1].color, t);
        }

        private static float GetAlpha(Notification n, float time)
        {
            float fadeIn = Mathf.Clamp01((time - n.StartTime) / FadeTime);
            float fadeOut = Mathf.Clamp01((n.EndTime - time) / FadeTime);
            return Mathf.Min(fadeIn, fadeOut);
        }

        private void Init()
        {
            MainCamera = Camera.main.gameObject;
            mainCam = MainCamera.GetComponent<Camera>();
            alertMaterial = new Material(Shader.Find("GUI/Text Shader"));
            arial = Resources.GetBuiltinResource<Font>("Arial.ttf");
            HUDObj2 = new GameObject("NOTI_HUD_ROOT");
            HUDObj = new GameObject("NOTI_HUD");
            HUDObj.transform.SetParent(HUDObj2.transform, false);
            Canvas canvas = HUDObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = mainCam;
            HUDObj.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 2f;
            RectTransform canvasRect = HUDObj.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(2f, 2f);
            canvasRect.localPosition = new Vector3(0f, 0f, VrDistance);
            canvasRect.localRotation = Quaternion.identity;
            canvasRect.localScale = Vector3.one;
            GameObject container = new GameObject("Notifications", typeof(RectTransform));
            vrContainer = container.GetComponent<RectTransform>();
            vrContainer.SetParent(HUDObj.transform, false);
            vrContainer.sizeDelta = new Vector2(600f, 300f);
            vrContainer.localScale = Vector3.one * VrScale;
            vrContainer.localRotation = Quaternion.identity;
            vrLayout = container.AddComponent<VerticalLayoutGroup>();
            vrLayout.spacing = VrRowSpacing;
            vrLayout.childControlWidth = true;
            vrLayout.childControlHeight = true;
            vrLayout.childForceExpandWidth = false;
            vrLayout.childForceExpandHeight = false;
            HUDObj2.transform.SetPositionAndRotation(MainCamera.transform.position, MainCamera.transform.rotation);
        }

        private void CreateVRRow(Notification n)
        {
            GameObject row = new GameObject("Notification", typeof(RectTransform));
            row.transform.SetParent(vrContainer, false);
            n.vrBackground = row.AddComponent<Image>();
            n.vrBackground.material = alertMaterial;
            n.vrRowLayout = row.AddComponent<HorizontalLayoutGroup>();
            n.vrRowLayout.childControlWidth = true;
            n.vrRowLayout.childControlHeight = true;
            n.vrRowLayout.childForceExpandWidth = false;
            n.vrRowLayout.childForceExpandHeight = true;
            n.vrRowElement = row.AddComponent<LayoutElement>();
            n.vrRowElement.flexibleWidth = 0f;
            n.vrRowElement.flexibleHeight = 0f;
            n.vrGroup = row.AddComponent<CanvasGroup>();
            GameObject textObj = new GameObject("Text", typeof(RectTransform));
            textObj.transform.SetParent(row.transform, false);
            Text txt = textObj.AddComponent<Text>();
            txt.font = arial;
            txt.fontSize = VrFontSize;
            txt.material = alertMaterial;
            txt.supportRichText = true;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.alignment = TextAnchor.MiddleLeft;
            n.vrText = txt;
            GameObject accentObj = new GameObject("Accent", typeof(RectTransform));
            accentObj.transform.SetParent(row.transform, false);
            accentObj.AddComponent<LayoutElement>().ignoreLayout = true;
            n.vrAccent = accentObj.AddComponent<Image>();
            n.vrAccent.material = alertMaterial;
            n.vrAccentRect = accentObj.GetComponent<RectTransform>();
            n.vrRow = row;
        }

        private void LateUpdate()
        {
            if (HasInit && MainCamera == null)
            {
                if (HUDObj2 != null)
                    Destroy(HUDObj2);
                HasInit = false;
            }
            if (!HasInit)
            {
                if (Camera.main == null)
                    return;
                Init();
                HasInit = true;
            }
            HUDObj2.transform.SetPositionAndRotation(MainCamera.transform.position, MainCamera.transform.rotation);
            float time = Time.time;
            for (int i = activeNotifications.Count - 1; i >= 0; i--)
            {
                if (time >= activeNotifications[i].EndTime)
                {
                    if (activeNotifications[i].vrRow != null)
                        Destroy(activeNotifications[i].vrRow);
                    activeNotifications.RemoveAt(i);
                }
            }
            bool showVR = InVR && !Settings.disableNotifications;
            vrContainer.gameObject.SetActive(showVR);
            if (!showVR)
                return;
            bool flip = Settings.flipnotifications;
            float halfHeight = Mathf.Tan(mainCam.fieldOfView * 0.5f * Mathf.Deg2Rad) * VrDistance;
            float halfWidth = halfHeight * mainCam.aspect;
            float x = halfWidth * VrSideFraction;
            float y = halfHeight * VrDownFraction;
            vrContainer.pivot = new Vector2(flip ? 1f : 0f, 0f);
            vrContainer.localPosition = new Vector3(flip ? x : -x, -y, 0f);
            vrLayout.childAlignment = flip ? TextAnchor.LowerRight : TextAnchor.LowerLeft;
            Color textColor = ThemeText();
            Color rowColor = ThemeRow();
            FontStyle style = NotiStyle();
            for (int i = 0; i < activeNotifications.Count; i++)
            {
                Notification n = activeNotifications[i];
                if (n.vrRow == null)
                    CreateVRRow(n);
                n.vrText.text = n.DisplayText;
                n.vrText.color = textColor;
                n.vrText.fontStyle = style;
                n.vrText.alignment = flip ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                n.vrBackground.color = rowColor;
                n.vrAccent.color = ThemeAccent(i);
                n.vrGroup.alpha = GetAlpha(n, time);
                float rowHeight = n.LineCount * VrLineHeight + VrRowPadY * 2f;
                n.vrRowElement.minHeight = rowHeight;
                n.vrRowElement.preferredHeight = rowHeight;
                int inner = 12, outer = 10 + (int)VrAccentWidth;
                n.vrRowLayout.padding = flip ? new RectOffset(inner, outer, 0, 0) : new RectOffset(outer, inner, 0, 0);
                n.vrRowLayout.childAlignment = flip ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                float side = flip ? 1f : 0f;
                n.vrAccentRect.anchorMin = new Vector2(side, 0f);
                n.vrAccentRect.anchorMax = new Vector2(side, 1f);
                n.vrAccentRect.pivot = new Vector2(side, 0.5f);
                n.vrAccentRect.anchoredPosition = Vector2.zero;
                n.vrAccentRect.sizeDelta = new Vector2(VrAccentWidth, 0f);
            }
        }

        private void OnGUI()
        {
            if (InVR || Settings.disableNotifications || activeNotifications.Count == 0)
                return;
            if (Event.current.type != EventType.Repaint)
                return;
            if (pcNotificationStyle == null)
            {
                pcNotificationStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    alignment = TextAnchor.MiddleLeft,
                    richText = true,
                    wordWrap = false,
                    clipping = TextClipping.Overflow,
                    padding = new RectOffset(0, 0, 0, 0),
                    margin = new RectOffset(0, 0, 0, 0)
                };
            }
            bool flip = Settings.flipnotifications;
            pcNotificationStyle.fontStyle = NotiStyle();
            pcNotificationStyle.normal.textColor = ThemeText();
            pcNotificationStyle.alignment = flip ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
            const float padX = 10f;
            const float padY = 3f;
            const float textSlack = 2f;
            const float accentWidth = 3f;
            const float margin = 25f;
            const float minRowHeight = 24f;
            const float rowSpacing = 2f;
            const float slideDistance = 30f;
            Color rowColor = ThemeRow();
            float time = Time.time;
            float y = Screen.height - margin;
            Color prev = GUI.color;
            for (int i = activeNotifications.Count - 1; i >= 0; i--)
            {
                Notification n = activeNotifications[i];
                GUIContent content = new GUIContent(n.DisplayText);
                Vector2 size = pcNotificationStyle.CalcSize(content);
                float textWidth = size.x + textSlack;
                float w = textWidth + padX * 2f;
                float h = Mathf.Max(minRowHeight, size.y + padY * 2f);
                y -= h;
                float alpha = GetAlpha(n, time);
                float slide = (1f - alpha) * slideDistance;
                float rowX = flip ? Screen.width - margin - accentWidth - w + slide : Screen.width - margin - w + slide;
                Rect row = new Rect(rowX, y, w, h);
                Rect accentRect = flip ? new Rect(row.xMax, y, accentWidth, h) : new Rect(row.x - accentWidth, y, accentWidth, h);
                Color bg = rowColor;
                bg.a *= alpha;
                GUI.color = bg;
                GUI.DrawTexture(row, Texture2D.whiteTexture);
                Color accent = ThemeAccent(i);
                accent.a = alpha;
                GUI.color = accent;
                GUI.DrawTexture(accentRect, Texture2D.whiteTexture);
                GUI.color = new Color(1f, 1f, 1f, alpha);
                GUI.Label(new Rect(row.x + padX, y, textWidth, h), content, pcNotificationStyle);
                y -= rowSpacing;
            }
            GUI.color = prev;
        }

        public static void SendNotification(string text, float duration = -1f, bool? state = null)
        {
            Color? bar = null;
            if (state.HasValue)
                bar = state.Value ? EnabledColor : DisabledColor;
            SendNotification(text, duration, bar);
        }

        public static void SendNotification(string text, float duration, Color? bar)
        {
            if (Settings.disableNotifications || string.IsNullOrEmpty(text))
                return;
            if (duration < 0)
                duration = notificationDecayTime;
            text = text.TrimEnd('\n');
            float now = Time.time;
            foreach (Notification existing in activeNotifications)
            {
                if (existing.Text == text && existing.Bar == bar)
                {
                    existing.Count++;
                    existing.EndTime = now + duration;
                    existing.UpdateDisplay();
                    return;
                }
            }
            Notification n = new Notification
            {
                Text = text,
                Bar = bar,
                Count = 1,
                StartTime = now,
                EndTime = now + duration
            };
            n.UpdateDisplay();
            activeNotifications.Add(n);
            while (activeNotifications.Count > MaxNotifications)
            {
                if (activeNotifications[0].vrRow != null)
                    Destroy(activeNotifications[0].vrRow);
                activeNotifications.RemoveAt(0);
            }
        }

        public static void ClearAllNotifications()
        {
            foreach (Notification n in activeNotifications)
                if (n.vrRow != null)
                    Destroy(n.vrRow);
            activeNotifications.Clear();
        }
    }

    class Notification
    {
        public string Text;
        public Color? Bar;
        public int Count;
        public float StartTime;
        public float EndTime;

        public string DisplayText;
        public int LineCount = 1;

        public GameObject vrRow;
        public Image vrBackground;
        public Image vrAccent;
        public RectTransform vrAccentRect;
        public Text vrText;
        public CanvasGroup vrGroup;
        public HorizontalLayoutGroup vrRowLayout;
        public LayoutElement vrRowElement;

        private const int MaxLineChars = 40;

        public void UpdateDisplay()
        {
            string body = Wrap(RemoveLeadingTag(Text), MaxLineChars);
            string hex = ColorUtility.ToHtmlStringRGB(Bar ?? NotificationManager.DefaultBarColor);
            body = $"<color=#{hex}>|</color> {body}";
            DisplayText = Count > 1 ? $"{body} <color=grey>x{Count}</color>" : body;
            LineCount = body.Split('\n').Length;
        }

        private static string RemoveLeadingTag(string text)
        {
            if (!StripTags(text).TrimStart().StartsWith("["))
                return text;
            int close = text.IndexOf(']');
            if (close < 0)
                return text;
            int after = close + 1;
            while (after < text.Length && text[after] == '<')
            {
                int end = text.IndexOf('>', after);
                if (end < 0)
                    break;
                after = end + 1;
            }
            return text.Substring(after).TrimStart();
        }

        private static string Wrap(string text, int maxChars)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = text.Split('\n');
            for (int l = 0; l < lines.Length; l++)
            {
                if (l > 0)
                    sb.Append('\n');
                int lineLen = 0;
                foreach (string word in lines[l].Split(' '))
                {
                    int len = VisibleLength(word);
                    if (lineLen > 0 && lineLen + 1 + len > maxChars)
                    {
                        sb.Append('\n');
                        lineLen = 0;
                    }
                    else if (lineLen > 0)
                    {
                        sb.Append(' ');
                        lineLen++;
                    }
                    sb.Append(word);
                    lineLen += len;
                }
            }
            return sb.ToString();
        }

        private static int VisibleLength(string s)
        {
            int count = 0;
            bool inTag = false;
            foreach (char c in s)
            {
                if (c == '<') inTag = true;
                else if (c == '>') inTag = false;
                else if (!inTag) count++;
            }
            return count;
        }

        private static string StripTags(string s)
        {
            StringBuilder sb = new StringBuilder();
            bool inTag = false;
            foreach (char c in s)
            {
                if (c == '<') inTag = true;
                else if (c == '>') inTag = false;
                else if (!inTag) sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
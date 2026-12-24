/*
 * Arrakis | Menu/Buttons.cs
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
using Arrakis.Managers;
using Arrakis.Mods;
using Arrakis.Notifications;
using Arrakis.Patches;
using Arrakis.Patches.Patchers;
using Fusion.LagCompensation;
using GorillaTagScripts;
using Photon.Pun;
using UnityEngine;
using static Arrakis.Menu.Main;
using static Arrakis.Settings;

namespace Arrakis.Menu
{
    public class Buttons
    {
        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { // Main
                new() { buttonText = "Discord", method =() => JoinDiscord(), isTogglable = false, toolTip = "Prompts you if you want to join the discord or not." },
                new() { buttonText = "Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Opens the settings page for the menu." },

                new() { buttonText = "Players", method =() => Players(), isTogglable = false, toolTip = "Opens the players page for the menu." },

                new() { buttonText = "Enabled", method =() => CurrentCategoryName = "Enabled", isTogglable = false, toolTip = "Opens the enabled page for the menu." },
                new() { buttonText = "Favorites", method =() => CurrentCategoryName = "Favorites", isTogglable = false, toolTip = "Opens the favorites page for the menu." },

                new() { buttonText = "Rooms", method =() => LoadRooms(), isTogglable = false, toolTip = "Opens the rooms page for the menu." },
                new() { buttonText = "Global", method =() => CurrentCategoryName = "Global", isTogglable = false, toolTip = "Opens the global page for the menu." },

                new() { buttonText = "Important", method =() => CurrentCategoryName = "Important", isTogglable = false, toolTip = "Opens the important page for the menu." },
                new() { buttonText = "Computer", method =() => CurrentCategoryName = "Computer", isTogglable = false, toolTip = "Opens the computer page for the menu." },
                new() { buttonText = "Safety", method =() => CurrentCategoryName = "Safety", isTogglable = false, toolTip = "Opens the safety page for the menu." },
                new() { buttonText = "Movement", method =() => CurrentCategoryName = "Movement", isTogglable = false, toolTip = "Opens the movement page for the menu." },
                new() { buttonText = "VRRig", method =() => CurrentCategoryName = "VRRig", isTogglable = false, toolTip = "Opens the vrrig page for the menu." },
                new() { buttonText = "Visual", method =() => CurrentCategoryName = "Visual", isTogglable = false, toolTip = "Opens the visual page for the menu." },
                new() { buttonText = "Advantage", method =() => CurrentCategoryName = "Advantage", isTogglable = false, toolTip = "Opens the advantage page for the menu." },
                new() { buttonText = "Sound", method =() => CurrentCategoryName = "Sound", isTogglable = false, toolTip = "Opens the sound page for the menu." },
                new() { buttonText = "Fun", method =() => CurrentCategoryName = "Fun", isTogglable = false, toolTip = "Opens the fun page for the menu." },
                new() { buttonText = "Soundboard", method =() => Soundboard.StartSoundboard(), isTogglable = false, toolTip = "Opens the soundboard page for the menu." },
                new() { buttonText = "Projectiles", method =() => CurrentCategoryName = "Projectiles", isTogglable = false, toolTip = "Opens the projectiles page for the menu." },
                new() { buttonText = "Overpowered", method =() => CurrentCategoryName = "Overpowered", isTogglable = false, toolTip = "Opens the overpowered page for the menu." },
                new() { buttonText = "Custom Maps", method =() => CurrentCategoryName = "Custom Maps", isTogglable = false, toolTip = "Opens the custom maps page for the menu." },
                new() { buttonText = "Master", method =() => CurrentCategoryName = "Master", isTogglable = false, toolTip = "Opens the master page for the menu." },
                new() { buttonText = "Experimental", method =() => CurrentCategoryName = "Experimental", isTogglable = false, toolTip = "Opens the experimental page for the menu." },
            },

            new ButtonInfo[] { // Settings
                new() { buttonText = "Exit Settings", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page of the menu." },

                new() { buttonText = "Menu Settings", method =() => CurrentCategoryName = "Menu Settings", isTogglable = false, toolTip = "Opens the settings for the menu." },
                new() { buttonText = "Movement Settings", method =() => CurrentCategoryName = "Movement Settings", isTogglable = false, toolTip = "Opens the movement settings for the menu." },
                new() { buttonText = "Visual Settings", method =() => CurrentCategoryName = "Visual Settings", isTogglable = false, toolTip = "Opens the visual settings for the menu." },
                new() { buttonText = "Advantage Settings", method =() => CurrentCategoryName = "Advantage Settings", isTogglable = false, toolTip = "Opens the advantage settings for the menu." },
                new() { buttonText = "Projectile Settings", method =() => CurrentCategoryName = "Projectile Settings", isTogglable = false, toolTip = "Opens the projectile settings for the menu." },
                new() { buttonText = "Gunlib Settings", method =() => CurrentCategoryName = "Gunlib Settings", isTogglable = false, toolTip = "Opens the gunlib settings for the menu." },
                new() { buttonText = "Safety Settings", method =() => CurrentCategoryName = "Safety Settings", isTogglable = false, toolTip = "Opens the safety settings for the menu." },
                new() { buttonText = "Plugin Settings", method =() => CurrentCategoryName = "Plugin Settings", isTogglable = false, toolTip = "Opens the plugin settings for the menu." },
            },

            new ButtonInfo[] { // Menu Settings
                new() { buttonText = "Exit Menu Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "Right Hand", enableMethod =() => rightHanded = true, disableMethod =() => rightHanded = false, toolTip = "Puts the menu on your right hand.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Float Menu", enableMethod =() => FloatMenu = true, disableMethod =() => FloatMenu = false, toolTip = "Makes the menu float infront of you.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Low Gravity Menu", enableMethod =() => lowgravitymenu = true, disableMethod =() => lowgravitymenu = false, toolTip = "Gives the menu low gravity.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Menu Drop", enableMethod =() => disablemenudrop = true, disableMethod =() => disablemenudrop = false, toolTip = "Disables the menu dropping.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Freeze Player In Menu", method =() => FreezePlayerInMenu(), isTogglable = true, toolTip = "Freezes you in the air when you have the menu open.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Freeze Rig In Menu", method =() => FreezeRigInMenu(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Freezes your rig when you have the menu open.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Change Menu Theme", overlapText = "Change Menu Theme <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeMenuTheme(), method =() => ChangeMenuTheme(), disableMethod =() => ChangeMenuTheme(false), isIncremental = true, isTogglable = false, toolTip = "Changes the menu theme.", ShowInArraylist = false },
                new() { buttonText = "Outline Menu", enableMethod =() => outlineMenu = true, disableMethod =() => outlineMenu = false, isTogglable = true, toolTip = "Gives the menu a outline.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Menu Animation", enableMethod =() => menuanimation = true, disableMethod =() => menuanimation = false, toolTip = "Makes the menu have a open and close animation.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Menu Trail", enableMethod =() => menutrail = true, disableMethod =() => menutrail = false, toolTip = "Gives the menu a trail.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Pointer Trail", enableMethod =() => pointertrail = true, disableMethod =() => pointertrail = false, toolTip = "Gives the pointer a trail.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Pointer", enableMethod =() => disablepointer = true, disableMethod =() => disablepointer = false, toolTip = "Disables the menu pointer.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Change Font Style", overlapText = "Change Font Style <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeFontStyle(), method =() => ChangeFontStyle(), disableMethod =() => ChangeFontStyle(false), isIncremental = true, isTogglable = false, toolTip = "Changes the font style of the menu text.", ShowInArraylist = false },
                new() { buttonText = "Change Font", overlapText = "Change Font <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeFont(), method =() => ChangeFont(), disableMethod =() => ChangeFont(false), isIncremental = true, isTogglable = false, toolTip = "Changes the font of the menu.", ShowInArraylist = false },
                new() { buttonText = "High Quality Text", enableMethod =() => highqualitytext = true, disableMethod =() => highqualitytext = false, toolTip = "Makes the menu text higher quality.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Lowercase Text", enableMethod =() => lowercasetext = true, disableMethod =() => lowercasetext = false, toolTip = "Makes the menu text lowercase.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Uppercase Text", enableMethod =() => uppercasetext = true, disableMethod =() => uppercasetext = false, toolTip = "Makes the menu text uppercase.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Custom Menu Title", enableMethod =() => custommenutitle = true, disableMethod =() => custommenutitle = false, toolTip = "Makes the menu use a custom menu title you can edit in files.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Animated Menu Title", enableMethod =() => animatedmenutitle = true, disableMethod =() => animatedmenutitle = false, toolTip = "Makes the menu title be animated.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Menu Title", enableMethod =() => disablemenutitle = true, disableMethod =() => disablemenutitle = false, toolTip = "Removes the menu title.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Page Number", enableMethod =() => disablepagenumber = true, disableMethod =() => disablepagenumber = false, toolTip = "Removes the page number.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Return Button", enableMethod =() => disableReturnButton = true, disableMethod =() => disableReturnButton = false, toolTip = "Disables the return button.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Search Button", enableMethod =() => disableSearchButton = true, disableMethod =() => disableSearchButton = false, toolTip = "Disables the search button.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disconnect Button", enableMethod =() => disconnectButton = true, disableMethod =() => disconnectButton = false, enabled = disconnectButton, toolTip = "Toggles the disconnect button.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Change Page Type", overlapText = "Change Page Type <color=grey>[<color=cyan>Sides</color>]</color>", enableMethod =() => ChangePageType(), method =() => ChangePageType(), disableMethod =() => ChangePageType(false), isIncremental = true, isTogglable = false, toolTip = "Changes the page type of the menu.", ShowInArraylist = false },

                new() { buttonText = "Change Click Sound", overlapText = "Change Click Sound <color=grey>[<color=cyan>buttonpress</color>]</color>", enableMethod =() => AudioManager.ChangeClickSound(), method =() => AudioManager.ChangeClickSound(), disableMethod =() => AudioManager.ChangeClickSound(false), isIncremental = true, isTogglable = false, toolTip = "Changes the click sound of the menu buttons.", ShowInArraylist = false },
                new() { buttonText = "Change Click Volume", overlapText = "Change Click Volume <color=grey>[<color=cyan>0.4f</color>]</color>", enableMethod =() => ChangeButtonClickVolume(), method =() => ChangeButtonClickVolume(), disableMethod =() => ChangeButtonClickVolume(false), isIncremental = true, isTogglable = false, toolTip = "Changes the click sound volume of the menu buttons.", ShowInArraylist = false },
                new() { buttonText = "Disable Menu Sounds", method =() => menusounds = false, disableMethod =() => menusounds = true, isTogglable = true, toolTip = "Disables the menu sounds.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Click Sounds", method =() => disablebuttonsounds = true, disableMethod =() => disablebuttonsounds = false, isTogglable = true, toolTip = "Disables the button clicks you get when you press a button.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Click Vibrations", method =() => disablevibrations = true, disableMethod =() => disablevibrations = false, isTogglable = true, toolTip = "Disables the contorller vibrations you get when you press a button.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Button Animation", method =() => buttonAnimation = true, disableMethod =() => buttonAnimation = false, isTogglable = true, toolTip = "Makes the menu buttons have animation.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Player Scale Menu", enableMethod =() => scaleWithPlayer = true, disableMethod =() => scaleWithPlayer = false, toolTip = "Makes the menu scale follow your scale." },
                new() { buttonText = "Flip Menu", enableMethod =() => flipMenu = true, disableMethod =() => flipMenu = false, toolTip = "Makes the menu flip." },

                new() { buttonText = "Notifications", enableMethod =() => disableNotifications = false, disableMethod =() => disableNotifications = true, enabled = !disableNotifications, toolTip = "Toggles the notifications.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Change Notification Delay", overlapText = "Change Notification Delay <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeNotificationDelay(), method =() => ChangeNotificationDelay(), disableMethod =() => ChangeNotificationDelay(false), isIncremental = true, isTogglable = false, toolTip = "Changes the notification delay.", ShowInArraylist = false },
                new() { buttonText = "Flip Notifications", enableMethod =() => flipnotifications = true, disableMethod =() => flipnotifications = false, toolTip = "Flips the notifications.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Clear Notifications on Disconnect", enableMethod =() => clearNotificationsOnDisconnect = true, disableMethod =() => clearNotificationsOnDisconnect = false, toolTip = "Clears notifications when you leave a room.", DontPanic = true },
                new() { buttonText = "Disable Room Notifications", enableMethod =() => disableroomnotifications = true, disableMethod =() => disableroomnotifications = false, toolTip = "Disables the room notifications.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Arraylist", method =() => Visual.Arraylist(), disableMethod =() => Visual.DisableArraylist(), toolTip = "Gives you a arraylist showing every mod you have enabled.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Flip Arraylist", enableMethod =() => fliparraylist = true, disableMethod =() => fliparraylist = false, toolTip = "Flips the array list.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "On GUI Menu", enableMethod =() => PcGui.OnGUIMenu = true, disableMethod =() => PcGui.OnGUIMenu = false, toolTip = "Makes the menu be a pc gui.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Show On Screen Stuff", enableMethod =() => PcGui.ShowOnScreenStuff = true, disableMethod =() => PcGui.ShowOnScreenStuff = false, enabled = true, toolTip = "Shows the stuff on your pc screen like arraylist/info bar.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "FPS Counter", enableMethod =() => fpsCounter = true, disableMethod =() => fpsCounter = false, enabled = fpsCounter, toolTip = "Toggles the FPS counter.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Utils GUI", method =() => utilsgui = false, disableMethod =() => utilsgui = true, isTogglable = true, toolTip = "Disables the Utils GUI.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Disable Favorites Bind", enableMethod =() => disableFavBinds = true, disableMethod =() => disableFavBinds = false, toolTip = "Disables the favorite keybind so you cant favorite mods.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Quick Actions Bind", enableMethod =() => disableQuickactionsBinds = true, disableMethod =() => disableQuickactionsBinds = false, toolTip = "Disables the quick actions keybind so you cant favorite mods.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Change Dig Size", overlapText = "Change Dig Size <color=grey>[<color=cyan>Normal</color>]</color>", enableMethod =() => ChangeDigSize(), method =() => ChangeDigSize(), disableMethod =() => ChangeDigSize(false), isIncremental = true, isTogglable = false, toolTip = "Changes the dig size for the VIM dig mod.", ShowInArraylist = false },
                new() { buttonText = "Disable Ghost View", enableMethod =() => ghostView = false, disableMethod =() => ghostView = true, toolTip = "Disables the ghost view that spawns spheres on your hands while your rig is disabled.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Stump Text", enableMethod =() => stumptext = false, disableMethod =() => stumptext = true, toolTip = "Disables the stump text that is in stump.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Move Stump Text Gun", method =() => MoveStumpTextGun(), isTogglable = true, toolTip = "Lets you move the stump text.", ShowInArraylist = true, DontPanic = true },
                new() { buttonText = "Disable Custom Boards", enableMethod =() => disablecustomboards = true, disableMethod =() => disablecustomboards = false, toolTip = "Disables the custom boards.", ShowInArraylist = false, DontPanic = true },
                //new() { buttonText = "Disable Networked Menu", method =() => disableNetworkedMenu = true, disableMethod =() => disableNetworkedMenu = false, isTogglable = true, toolTip = "Disables the menus networking.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Panic Prompt", enableMethod =() => panicPrompt = false, disableMethod =() => panicPrompt = true, toolTip = "Disables the prompt you get when you use panic.", ShowInArraylist = false, DontPanic = true },
                //new() { buttonText = "Disable Discord RPC", enableMethod =() => disablediscordrpc = true, disableMethod =() => EnableDiscordRPC(), enabled = false, toolTip = "Disables the discord rpc.", ShowInArraylist = true, DontPanic = true },

                new() { buttonText = "Smooth Menu Position", enableMethod =() => smoothMenuPosition = true, disableMethod =() => smoothMenuPosition = false, enabled = false, toolTip = "Smooths the menu position.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Smooth Menu Rotation", enableMethod =() => smoothMenuRotation = true, disableMethod =() => smoothMenuRotation = false, enabled = false, toolTip = "Smooths the menu rotation.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Furry Letters", enableMethod =() => furry = true, disableMethod =() => furry = false, toolTip = "Replaces all R's with W's.", DontPanic = true },

                new() { buttonText = "Log Photon Events", enableMethod =() => logphotonevents = true, disableMethod =() => logphotonevents = false, toolTip = "Logs all photon events to your console.", DontPanic = true },

                new() { buttonText = "Disable Room Saving", enableMethod =() => disableRoomSaving = true, disableMethod =() => disableRoomSaving = false, toolTip = "Disables the auto room file saving.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Auto Save", enableMethod =() => disableautosave = true, disableMethod =() => disableautosave = false, toolTip = "Disables the auto saving of menu settings that happen every 2 minutes.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Save Preferences", method =() => SaveSettings(), isTogglable = false, toolTip = "Saves your settings and enabled mods to a file." },
                new() { buttonText = "Load Preferences", method =() => LoadSettings(), isTogglable = false, toolTip = "Loads your settings and enabled mods from a file." },
            },

            new ButtonInfo[] { // Movement Settings
                new() { buttonText = "Exit Movement Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "Change Fly Speed", overlapText = "Change Fly Speed <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeFlySpeed(), method =() => ChangeFlySpeed(), disableMethod =() => ChangeFlySpeed(false), isIncremental = true,  isTogglable = false, toolTip = "Changes the fly speed.", ShowInArraylist = false },
                new() { buttonText = "Change Wall Walk Power", overlapText = "Change Wall Walk Power <color=grey>[<color=cyan>8.8f</color>]</color>", enableMethod =() => ChangeWallWalkAmount(), method =() => ChangeWallWalkAmount(), disableMethod =() => ChangeWallWalkAmount(false), isIncremental = true,  isTogglable = false, toolTip = "Changes the wall walk power.", ShowInArraylist = false },
                new() { buttonText = "Change Speedboost Amount", overlapText = "Change Speedboost Amount <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => Movement.ChangeSpeedBoostAmount(), method =() => Movement.ChangeSpeedBoostAmount(), disableMethod =() => Movement.ChangeSpeedBoostAmount(false), isIncremental = true,  isTogglable = false, toolTip = "Changes the speed boost amount.", ShowInArraylist = false },
                new() { buttonText = "Sticky Platforms", method =() => stickyplats = true, disableMethod =() => stickyplats = false, isTogglable = true, toolTip = "Makes the platforms sticky.", ShowInArraylist = false, DontPanic = true },
            },

            new ButtonInfo[] { // Visual Settings
                new() { buttonText = "Exit Visual Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "NameTags Follow Head", enableMethod =() => followheadmesh = true, disableMethod =() => followheadmesh = false, isTogglable = true, toolTip = "Makes the nametags follow the players head instead of there body.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Follow Menu Theme", enableMethod =() => followmenutheme = true, disableMethod =() => followmenutheme = false, isTogglable = true, toolTip = "Makes every visual mod follow the menu theme.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Change Hand Trail Color", isIncremental = true, enableMethod =() => ChangeHandTrailColor(), method =() => ChangeHandTrailColor(), disableMethod =() => ChangeHandTrailColor(false), isTogglable = false, toolTip = "Changes the color of the hand trails.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Make Butter Flies Visable Through Walls", enableMethod =() => butterFlyThginy = true, disableMethod =() => butterFlyThginy = false, isTogglable = true, toolTip = "Makes butterflies visable through walls.", ShowInArraylist = false, DontPanic = true },
            },

            new ButtonInfo[] { // Advantage Settings
                new() { buttonText = "Exit Advantage Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "Tag Aura Visualizer", method =() => TagAuraVisualizer = true, disableMethod =() => { TagAuraVisualizer = false; Advantage.ClearRings(); }, isTogglable = true, toolTip = "Lets you see how far your tag aura is.", ShowInArraylist = true },
                new() { buttonText = "Change Tag Aura Range", overlapText = "Change Tag Aura Range <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeTagAuraDistance(), method =() => ChangeTagAuraDistance(), disableMethod =() => ChangeTagAuraDistance(false), isIncremental = true,  isTogglable = false, toolTip = "Changes the tag aura range.", ShowInArraylist = false },
                new() { buttonText = "Instant Tag", enableMethod =() => instanttag = true, disableMethod =() => instanttag = false, toolTip = "Makes it so tag mods are instant.", ShowInArraylist = false , DontPanic = true},
                new() { buttonText = "Show Hitboxes", enableMethod =() => Advantage.ShowHitboxes = true, disableMethod =() => Advantage.ShowHitboxes = false, toolTip = "Shows the hitboxes in the hitbox mod.", ShowInArraylist = false , DontPanic = true},
            },

            new ButtonInfo[] { // Projectile Settings
                new() { buttonText = "Exit Projectile Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "Allow Colored Big Snowballs", enableMethod =() => allowbigsnowballcolor = true, disableMethod =() => allowbigsnowballcolor = false, isTogglable = true, toolTip = "Allows the growing snowballs to have a color.", DontPanic = true },
                new() { buttonText = "Change Projectile Color", overlapText = "Change Projectile Color <color=grey>[<color=cyan>White</color>]</color>", enableMethod =() => ChangeProjectilesColor(), method =() => ChangeProjectilesColor(), disableMethod =() => ChangeProjectilesColor(false), isIncremental = true, isTogglable = false, toolTip = "Changes the color of the projectiles." },
                new() { buttonText = "Change Projectile", overlapText = "Change Projectile <color=grey>[<color=cyan>Snowball</color>]</color>", isIncremental = true, enableMethod =() => Projectiles.ChangeProjectile(), method =() => Projectiles.ChangeProjectile(), disableMethod =() => Projectiles.ChangeProjectile(false), isTogglable = false, toolTip = "Changes the current projectile you use." },
                new() { buttonText = "Change Blind Color", overlapText = "Change Blind Color <color=grey>[<color=cyan>Black</color>]</color>", isIncremental = true, enableMethod =() => Projectiles.ChangeBlindColor(), method =() => Projectiles.ChangeBlindColor(), disableMethod =() => Projectiles.ChangeBlindColor(false), isTogglable = false, toolTip = "Changes the current color you use to blind people." },
            },
            new ButtonInfo[] { // Gunlib Settings
                new() { buttonText = "Exit Gunlib Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the main settings page for the menu." },

                new() { buttonText = "Example Gun", method =() => ExampleGun(), isTogglable = true, toolTip = "Renders the gun for a example for you to use while changing gun settings.", ShowInArraylist = false, DontPanic = true },

                new() { buttonText = "Disable Gun Pointer", method =() => gunpointer = false, disableMethod =() => gunpointer = true, isTogglable = true, toolTip = "Disables the gun pointer.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Disable Gun Line", method =() => gunline = false, disableMethod =() => gunline = true, isTogglable = true, toolTip = "Disables the gun line.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Change Gun Line", overlapText = "Change Gun Line <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeGunline(), method =() => ChangeGunline(), disableMethod =() => ChangeGunline(false), isIncremental = true, isTogglable = false, toolTip = "Changes the gun line.", ShowInArraylist = false },
                new() { buttonText = "Change Gun Pointer Size", overlapText = "Change Gun Pointer Size <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeGunPointerSize(), method =() => ChangeGunPointerSize(), disableMethod =() => ChangeGunPointerSize(false), isIncremental = true, isTogglable = false, toolTip = "Changes the gun pointer size.", ShowInArraylist = false },
                new() { buttonText = "Change Gun Line Width", overlapText = "Change Gun Line Width <color=grey>[<color=cyan>Default</color>]</color>", enableMethod =() => ChangeGunLineWidth(), method =() => ChangeGunLineWidth(), disableMethod =() => ChangeGunLineWidth(false), isIncremental = true, isTogglable = false, toolTip = "Changes the gun line width.", ShowInArraylist = false },
                new() { buttonText = "Swap Gun Hand", enableMethod =() => swapgunhand = true, disableMethod =() => swapgunhand = false, isTogglable = true, toolTip = "Swap what hand the gun is on.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Gun Pointer Trail", enableMethod =() => gunPointerTrail = true, disableMethod =() => gunPointerTrail = false, isTogglable = true, toolTip = "Gives the gun pointer a trail.", ShowInArraylist = false, DontPanic = true },
            },

            new ButtonInfo[] { // Safety Settings
                new() { buttonText = "Exit Safety Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns you back to the settings menu." },

                new() { buttonText = "Disable Anti Report Visualizer", enableMethod =() => disableAntiReportVisualizer = true, disableMethod =() => disableAntiReportVisualizer = false, isTogglable = true, toolTip = "Changes the range of the anti reports.", ShowInArraylist = false, DontPanic = true },
                new() { buttonText = "Change Anti Report Range", overlapText = "Change Anti Report Range <color=grey>[<color=cyan>Massive</color>]</color>", enableMethod =() => ChangeAntiReportRange(), method =() => ChangeAntiReportRange(), disableMethod =() => ChangeAntiReportRange(false), isIncremental = true, isTogglable = false, toolTip = "Changes the range of the anti reports.", ShowInArraylist = false },
                new() { buttonText = "Change Spoofed Fps", overlapText = "Change Spoofed Fps <color=grey>[<color=cyan>1</color>]</color>", enableMethod =() => ChangeFPS(), method =() => ChangeFPS(), disableMethod =() => ChangeFPS(false), isIncremental = true, isTogglable = false, toolTip = "Changes the spoofed fps.", ShowInArraylist = false },
                new() { buttonText = "Change Spoofed Ping", overlapText = "Change Spoofed Ping <color=grey>[<color=cyan>1</color>]</color>", enableMethod =() => ChangePing(), method =() => ChangePing(), disableMethod =() => ChangePing(false), isIncremental = true, isTogglable = false, toolTip = "Changes the spoofed ping.", ShowInArraylist = false },

            },

            new ButtonInfo[] { // Plugin Settings
                new() { buttonText = "Exit Plugin Settings", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns you back to the settings menu." },

                new() { buttonText = "Reload Plugins", method = PluginManager.ReloadPlugins, isTogglable = false, toolTip = "Reloads all of your plugins." }
            },

            new ButtonInfo[] { // Enabled
                new() { buttonText = "Exit Enabled", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },
            },

            new ButtonInfo[] { // Favorites
                new() { buttonText = "Exit Favorites", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },
            },

            new ButtonInfo[] { // Rooms
                new() { buttonText = "Exit Rooms", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },
            },

            new ButtonInfo[] { // Global
                new() { buttonText = "Exit Global", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Disable Map Triggers", enableMethod =() => GameObject.Find("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition").SetActive(false), disableMethod =() => GameObject.Find("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition").SetActive(true), toolTip = "Disables the map triggers so you can goto maps without loading them." },
                new() { buttonText = "Disable Network Triggers", enableMethod =() => NetworkTriggerPatch.enabled = true, disableMethod =() => NetworkTriggerPatch.enabled = false, toolTip = "Disables the network triggers so you can change maps without leaving/joining a room." },

                new() { buttonText = "Show Map Triggers", method =() => Important.ShowMapTriggers(true), disableMethod =() => Important.ShowMapTriggers(false), toolTip = "Shows you where the map triggers are." },
                new() { buttonText = "Show Network Triggers", method =() => Important.ShowNetworkTriggers(true), disableMethod =() => Important.ShowNetworkTriggers(false), toolTip = "Shows you where the network triggers are." },

                new() { buttonText = "Teleport To \"Stump\"", method =() => Movement.TeleportToMap("stump"), toolTip = "Teleports you to \"stump\".", isTogglable = false },
                new() { buttonText = "Teleport To \"City\"", method =() => Movement.TeleportToMap("city"), toolTip = "Teleports you to \"city\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Canyons\"", method =() => Movement.TeleportToMap("canyons"), toolTip = "Teleports you to \"canyons\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Caves\"", method =() => Movement.TeleportToMap("caves"), toolTip = "Teleports you to \"caves\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Beach\"", method =() => Movement.TeleportToMap("beach"), toolTip = "Teleports you to \"beach\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Clouds\"", method =() => Movement.TeleportToMap("clouds"), toolTip = "Teleports you to \"clouds\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Mountains\"", method =() => Movement.TeleportToMap("mountains"), toolTip = "Teleports you to \"mountains\".", isTogglable = false },
                new() { buttonText = "Teleport To \"Mall\"", method =() => Movement.TeleportToMap("mall"), toolTip = "Teleports you to \"mall\".", isTogglable = false },

                new() { buttonText = "Connect to <color=grey>[<color=cyan>EU</color>]</color>", method =() => Important.ConnectToRegion("EU"), isTogglable = false, toolTip = "Connects to EU region." },
                new() { buttonText = "Connect to <color=grey>[<color=cyan>USW</color>]</color>", method =() => Important.ConnectToRegion("USW"), isTogglable = false, toolTip = "Connects to USW region." },
                new() { buttonText = "Connect to <color=grey>[<color=cyan>US</color>]</color>", method =() => Important.ConnectToRegion("US"), isTogglable = false, toolTip = "Connects to US region." },

                new() { buttonText = "Change Queue <color=grey>[<color=cyan>Default</color>]</color>", method =() => Important.ChangeQueue("DEFAULT"), isTogglable = false, toolTip = "Changes the current queue." },
                new() { buttonText = "Change Queue <color=grey>[<color=cyan>Minigames</color>]</color>", method =() => Important.ChangeQueue("MINIGAMES"), isTogglable = false, toolTip = "Changes the current queue." },
                new() { buttonText = "Change Queue <color=grey>[<color=cyan>Competitive</color>]</color>", method =() => Important.ChangeQueue("COMPETITIVE"), isTogglable = false, toolTip = "Changes the current queue." },
                new() { buttonText = "Change Queue <color=grey>[<color=cyan>Arrakis</color>]</color>", method =() => Important.ChangeQueue("ARRAKIS"), isTogglable = false, toolTip = "Changes the current queue." },
                new() { buttonText = "Change Queue <color=grey>[<color=cyan>Modded</color>]</color>", method =() => Important.ChangeQueue("MODDED"), isTogglable = false, toolTip = "Changes the current queue." },

                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Casual</color>]</color>", method =() => Important.ChangeGamemode("CASUAL"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Infection</color>]</color>", method =() => Important.ChangeGamemode("INFECTION"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Hunt</color>]</color>", method =() => Important.ChangeGamemode("HUNTDOWW"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Paintbrawl</color>]</color>", method =() => Important.ChangeGamemode("PAINTBRAWL"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Guardian</color>]</color>", method =() => Important.ChangeGamemode("GUARDIAN"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>GhostTag</color>]</color>", method =() => Important.ChangeGamemode("GHOST"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Ambush</color>]</color>", method =() => Important.ChangeGamemode("AMBUSH"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>FreezeTag</color>]</color>", method =() => Important.ChangeGamemode("FREEZETAG"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Prop Hunt</color>]</color>", method =() => Important.ChangeGamemode("PROPHUNT"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Super Infection</color>]</color>", method =() => Important.ChangeGamemode("SUPERINFECT"), isTogglable = false, toolTip = "Changes your current gamemode." },
                new() { buttonText = "Change Gamemode <color=grey>[<color=cyan>Custom</color>]</color>", method =() => Important.ChangeGamemode("CUSTOM"), isTogglable = false, toolTip = "Changes your current gamemode." },
            },

            new ButtonInfo[] { // Important
                new() { buttonText = "Exit Important", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Quit GTAG", method =() => Important.QuitGame(), isTogglable = false, toolTip = "Quits your game." },
                new() { buttonText = "First Person", method =() => Important.FirstPerson(), disableMethod =() => Important.DisableFirstPerson(), isTogglable = true, toolTip = "Makes your pc view see what your vr sees." },
                new() { buttonText = "Unlock Comp", method =() => Important.UnlockComp(), isTogglable = false, toolTip = "Unlocks the comp queue." },
                new() { buttonText = "Clear Notifications", method =() => Important.ClearNotis(), isTogglable = false, toolTip = "Clears your notifications." },

                new() { buttonText = "Save Player Info", method =() => Important.SavePlayerInfo(), isTogglable = false, toolTip = "Saves player info to a file." },

                new() { buttonText = "Accept TOS", method =() => TOSPatches.enabled = true, disableMethod =() => TOSPatches.enabled = false, isTogglable = true, toolTip = "Acccepts the tos." },

                new() { buttonText = "Disable AFK Kick", method =() => Important.DisableAFKKick(), disableMethod =() => Important.EnsableAFKKick(), isTogglable = true, toolTip = "Disables the afk kick." },
                new() { buttonText = "Disable Quit Box", method =() => AntiQuitBox.disable = true, disableMethod =() => AntiQuitBox.disable = false, isTogglable = true, toolTip = "Disables the quit box." },

                new() { buttonText = "Mute Gun", method =() => Important.MuteGun(), isTogglable = true, toolTip = "Lets you mute someone with a gun." },
                new() { buttonText = "Mute All", method =() => Important.MuteAll(), isTogglable = false, toolTip = "Lets you mute everyone in the room." },
                new() { buttonText = "Unmute Gun", method =() => Important.UnMuteGun(), isTogglable = true, toolTip = "Lets you unmute someone with a gun." },
                new() { buttonText = "Unmute All", method =() => Important.UnMuteAll(), isTogglable = false, toolTip = "Lets you unmute everyone in the room." },
                new() { buttonText = "Report Gun", method =() => Important.ReportGun(), isTogglable = true, toolTip = "Lets you report someone with a gun for cheating." },
                new() { buttonText = "Report All", method =() => Important.ReportAll(), isTogglable = false, toolTip = "Lets you report everyone in the room for cheating." },

                new() { buttonText = "PC Button Click", method =() => Important.ButtonClick(), isTogglable = true, toolTip = "Lets you click buttons with your mouse." },
                new() { buttonText = "Reauthenticate", method =() => Important.Reauth(), isTogglable = false, toolTip = "Reauths you to gtag." },
                new() { buttonText = "Disable Wind Barriers", enableMethod =() => WindPatch.enabled = true, method =() => Important.DisableWindBarriers(), disableMethod =() => { WindPatch.enabled = false; Important.EnableWindBarriers(); }, isTogglable = true, toolTip = "Disables the wind barriers." },
                new() { buttonText = "Unload Menu", method =() => Important.UnloadMenu(), isTogglable = false, toolTip = "Unloads the menu and you wont be able to use it until you restart." },
            },

            new ButtonInfo[] { // Computer
                new() { buttonText = "Exit Computer", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Disconnect", method =() => Important.Disconnect(), isTogglable = false, toolTip = "Disconnects you from the current lobby." },
                new() { buttonText = "Join Random", method =() => Important.JoinRandomRoom(), isTogglable = false, toolTip = "Attempts to join a random room." },
                new() { buttonText = "Reconnect", method =() => Important.Reconnect(), isTogglable = false, toolTip = "Reconnects you to the room you were in." },

                new() { buttonText = "Join 'ARRAKIS'", method =() => Important.JoinRoom("ARRAKIS"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join '1'", method =() => Important.JoinRoom("1"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'MODS'", method =() => Important.JoinRoom("MODS"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'MOD'", method =() => Important.JoinRoom("MOD"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'SREN17'", method =() => Important.JoinRoom("SREN17"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'SREN18'", method =() => Important.JoinRoom("SREN18"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'DAISY09'", method =() => Important.JoinRoom("DAISY09"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'DAISY'", method =() => Important.JoinRoom("DAISY"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'ECHO'", method =() => Important.JoinRoom("ECHO"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'J3VU'", method =() => Important.JoinRoom("J3VU"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'PBBV'", method =() => Important.JoinRoom("PBBV"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'GROUND'", method =() => Important.JoinRoom("GROUND"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'LUCIO'", method =() => Important.JoinRoom("LUCIO"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'SOLAR'", method =() => Important.JoinRoom("SOLAR"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'CREATOR'", method =() => Important.JoinRoom("CREATOR"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join 'CONTENT'", method =() => Important.JoinRoom("CONTENT"), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join Custom Room", method =() => Important.JoinCustomRoom(), isTogglable = false, toolTip = "Attempts to make you join a certain room." },
                new() { buttonText = "Join Random Private Room", method =() => Important.JoinRoom(Main.GenerateRandomString(UnityEngine.Random.Range(1, 12))), isTogglable = false, toolTip = "Attempts to make you join a certain room." },

                new() { buttonText = "Create '<color=red>ARRAKIS</color>'", method =() => Important.CreatePublicLobby("<color=red>ARRAKIS</color>"), isTogglable = false, toolTip = "Attempts to make a public room." },
                new() { buttonText = "Create '❤️❤️❤️'", method =() => Important.CreatePublicLobby("<size=90><color=red>❤️❤️❤️</color></size>"), isTogglable = false, toolTip = "Attempts to make a public room." },
                new() { buttonText = $"Create '{PluginInfo.DiscordLink}'", method =() => Important.CreatePublicLobby($"<color=red>{PluginInfo.DiscordLink}</color>"), isTogglable = false, toolTip = "Attempts to make a public room." },
                new() { buttonText = "Custom Change Name", method =() => Important.CustomChangeName(), isTogglable = false, toolTip = "Lets you pick your user name without going to computer." },
            },

            new ButtonInfo[] { // Safety
                new() { buttonText = "Exit Safety", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Anti Report <color=grey>[<color=cyan>Disconnect</color>]</color>", method =() => Safety.AntiReportDisconnect(), disableMethod =() => Safety.DestroyARSphere(), isTogglable = true, toolTip = "Disconnects you from the lobby when someone tries to report you." },
                new() { buttonText = "Anti Report <color=grey>[<color=cyan>Reconnect</color>]</color>", method =() => Safety.AntiReportReconnect(), disableMethod =() => Safety.DestroyARSphere(), isTogglable = true, toolTip = "Reconnects you to the current lobby when someone tries to report you." },
                new() { buttonText = "Anti Report <color=grey>[<color=cyan>Join Random</color>]</color>", method =() => Safety.AntiReportJoinRandom(), disableMethod =() => Safety.DestroyARSphere(), isTogglable = true, toolTip = "Attempts to make you join a random room when someone tries to report you." },
                new() { buttonText = "Anti Report <color=grey>[<color=cyan>Oculus</color>]</color>", enableMethod =() => Safety.OculusEvent(), disableMethod =() => Safety.OculusEventDisable(), isTogglable = true, toolTip = "Disconnects you when someone reports you through the oculus report menu." },
                new() { buttonText = "Report Notification", method =() => Safety.ReportNotification(), isTogglable = true, toolTip = "Sends a notification when someone reports you." },

                new() { buttonText = "Flush RPC's", method =() => Safety.RPCProc(), isTogglable = false, toolTip = "Flushes all your rpc calls." },
                new() { buttonText = "No Finger Movement", method =() => Safety.NoFingerMovement(), isTogglable = true, toolTip = "Disables your finger movement." },
                new() { buttonText = "Panic", method =() => Safety.Panic(), isTogglable = false, toolTip = "Disables every mod on the menu." },

                new() { buttonText = "Bypass VC Ban", method =() => Safety.BypassVCBan(), isTogglable = false, toolTip = "Attemts to bypass the voice bans." },

                new() { buttonText = "Anti Staff", method =() => Safety.AntiModerator(), isTogglable = true, toolTip = "Disconnects you when someone with staff items joins." },
                new() { buttonText = "Anti Content Creator", method =() => Safety.AntiContentCreator(), isTogglable = true, toolTip = "Disconnects you when someone with a content creator badge joins." },
                new() { buttonText = "Anti Crash", method =() => Safety.AntiCrash(), isTogglable = true, toolTip = "Attemts to bypass laggers/crashers by clearing the rpc queue." },
                new() { buttonText = "Anti Guardian Grab", enableMethod =() => GardGrabPatch.enabled = true, disableMethod =() => GardGrabPatch.enabled = false, isTogglable = true, toolTip = "Dosnt let players pick you up in guardian." },
                new() { buttonText = "Anti Knockback", enableMethod =() => KnockbackPatch.enabled = true, disableMethod =() => KnockbackPatch.enabled = false, isTogglable = true, toolTip = "Dosnt let anything knock you back." },
                new() { buttonText = "Anti Name Warn/Ban", enableMethod =() => NameBanPatch.enabled = true, disableMethod =() => NameBanPatch.enabled = false, isTogglable = true, toolTip = "lets you set your name to anything." },
                new() { buttonText = "Anti Stump Kick", enableMethod =() => GroupPatch.enabled = true, disableMethod =() => GroupPatch.enabled = false, toolTip = "Dosnt let you get kicked from group kick." },
                new() { buttonText = "Anti Memory Leak", method =() => Safety.AntiMemoryLeak(), isTogglable = true, toolTip = "Makes it so you cant have memory leaks." },
                new() { buttonText = "Anti Overlay", method =() => Safety.AntiOverlay(), toolTip = "Makes it so you dont go invis when you open your steam dashboard." },

                new() { buttonText = "Spoof Platform", enableMethod =() => Safety.SpoofPlatform(true), disableMethod =() => Safety.SpoofPlatform(false), isTogglable = true, toolTip = "Spoofs your platform to mod checkers." },
                new() { buttonText = "Spoof Support Page", method =() => Safety.SpoofSupportPage(), isTogglable = true, toolTip = "Spoofs the support page on the computer." },
                new() { buttonText = "Board Spoof", method =() => Safety.BoardSpoof(), toolTip = "Spoofs your name and color every 30 secounds." },
                new() { buttonText = "Spoof Fps", enableMethod =() => GTPlayerStatsP.SpoofFPS = true, disableMethod =() => GTPlayerStatsP.SpoofFPS = false, isTogglable = true, toolTip = "Spoofs your fps to mod checkers."},
                new() { buttonText = "Spoof Ping", enableMethod =() => GTPlayerStatsP.SpoofPing = true, disableMethod =() => GTPlayerStatsP.SpoofPing = false, isTogglable = true, toolTip = "Spoofs your ping to mod checkers."},

                new() { buttonText = "Show AntiCheat Reports <color=grey>[<color=cyan>OTHERS</color>]</color>", enableMethod =() => showanticheatreports = true, disableMethod =() => showanticheatreports = false, toolTip = "Logs everyone elses anti cheat reports in your console." },
                new() { buttonText = "Show AntiCheat Reports <color=grey>[<color=cyan>SELF</color>]</color>", enableMethod =() => showanticheatreportself = true, disableMethod =() => showanticheatreportself = false, toolTip = "Logs your own anti cheat reports in your console." },

                new() { buttonText = "Nuke Mod Checkers", enableMethod =() => Safety.NukeModCheckers(), toolTip = "Tells mod checkers that you have alot of mods." },
            },

            new ButtonInfo[] { // Movement
                new() { buttonText = "Exit Movement", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Fly <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.Fly(), isTogglable = true, toolTip = "Lets you fly while holding <color=grey>[<color=cyan>A</color>]</color>.", isKeybind = true },
                new() { buttonText = "Hand Fly <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.HandFly(), isTogglable = true, toolTip = "Lets you fly while holding <color=grey>[<color=cyan>A</color>]</color>.", isKeybind = true },
                new() { buttonText = "Trigger Fly <color=grey>[<color=cyan>T</color>]</color>", method =() => Movement.TriggerFly(), isTogglable = true, toolTip = "Lets you fly while holding <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Noclip Fly <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.NoclipFly(), isTogglable = true, toolTip = "Lets you fly while with noclip holding <color=grey>[<color=cyan>A</color>]</color>.", isKeybind = true },
                new() { buttonText = "Hover Fly <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.HoverFly(), isTogglable = true, toolTip = "Lets you fly while keeping you in a hover mode when not holding <color=grey>[<color=cyan>A</color>]</color>.", isKeybind = true },
                new() { buttonText = "Bark Fly <color=grey>[<color=cyan>J</color>]</color>", method =() => Movement.BarkFly(), isTogglable = true, toolTip = "Lets you fly like bark using your joysticks.", isKeybind = true },
                new() { buttonText = "Iron Monkey", method =() => Movement.ExcelFly(), isTogglable = true, toolTip = "Lets you fly like iron man." },

                new() { buttonText = "Platforms", method =() => Movement.Platforms(), isTogglable = true, toolTip = "Lets you walk on air with platforms." },
                new() { buttonText = "Trigger Platforms", method =() => Movement.Platforms(true), isTogglable = true, toolTip = "Lets you walk on air with platforms." },
                new() { buttonText = "Invis Platforms", method =() => Movement.Platforms(false, true), isTogglable = true, toolTip = "Lets you walk on air with platforms." },
                new() { buttonText = "Platform Spam <color=grey>[<color=cyan>G</color>]</color>", method =() => Movement.PlatformSpam(), isTogglable = true, toolTip = "Lets you spam platforms." },
                new() { buttonText = "Frozone <color=grey>[<color=cyan>G</color>]</color>", method =() => Movement.Frozone(), isTogglable = true, toolTip = "Lets you become frozone." },

                new() { buttonText = "WASD Fly", method =() => Movement.WasdFly(), isTogglable = true, toolTip = "Lets you move around with wasd." },

                new() { buttonText = "No Clip <color=grey>[<color=cyan>T</color>]</color>", method =() => Movement.NoClip(), isTogglable = true, toolTip = "Lets you go through objects.", isKeybind = true },
                new() { buttonText = "No Tag Freeze", method =() => Movement.NoTagFreeze(true), isTogglable = true, toolTip = "Disables the tag freeze you get when you get tagged." },
                new() { buttonText = "Force Tag Freeze", method =() => Movement.NoTagFreeze(false), disableMethod =() => Movement.NoTagFreeze(true), isTogglable = true, toolTip = "Enables the tag freeze you get when you get tagged." },

                new() { buttonText = "Steam Long Arms", method =() => Movement.SteamLongArms(), disableMethod =() => Movement.DisableLongArms(), isTogglable = true, toolTip = "Makes your arms longer." },
                new() { buttonText = "Long Arms", method =() => Movement.LongArms(), disableMethod =() => Movement.DisableLongArms(), isTogglable = true, toolTip = "Makes your arms longer." },

                new() { buttonText = "TP Gun", method =() => Movement.TPGun(), isTogglable = true, toolTip = "Lets you teleport with a gun." },
                new() { buttonText = "Airstrike", method =() => Movement.Airstrike(), isTogglable = true, toolTip = "Lets you become a airstrike." },

                new() { buttonText = "PSA <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.PSA(), isTogglable = true, toolTip = "Lets you psa.", isKeybind = true },
                new() { buttonText = "Speed Boost", method =() => Movement.SpeedBoost(), isTogglable = true, toolTip = "Gives you a speed boost and lets you adjust speed in settings." },
                new() { buttonText = "Grip Speed Boost <color=grey>[<color=cyan>G</color>]</color>", method =() => Movement.GripSpeedBoost(), isTogglable = true, toolTip = "Gives you a speed boost when holding grip and lets you adjust speed in settings." },

                new() { buttonText = "Slide Control", method =() => Movement.SlideControl(), disableMethod =() => Movement.FixSlideControl(), isTogglable = true, toolTip = "Gives you more control on ice." },

                new() { buttonText = "Wall Walk <color=grey>[<color=cyan>G</color>]</color>", method =() => Movement.WallWalk(), isTogglable = true, toolTip = "Lets you walk on the walls easier." },
                new() { buttonText = "Kayflock <color=grey>[<color=cyan>T</color>]</color>", method =() => Movement.AutoKayflock(), isTogglable = true, toolTip = "Lets you automaticly kayflock." },

                new() { buttonText = "Checkpoint", method =() => Movement.CheckPoint(), disableMethod =() => Movement.DisableCheckPoint(), isTogglable = true, toolTip = "Lets you spawn a check point and teleport back to it at anytime." },
                new() { buttonText = "C4", method =() => Movement.C4(), disableMethod =() => Movement.DisableC4(), isTogglable = true, toolTip = "Places a C4 when you press <color=grey>[<color=cyan>G</color>]</color> and explode it with <color=grey>[<color=cyan>T</color>]</color>." },

                new() { buttonText = "Piggyback Gun", method =() => Movement.PiggybackGun(), isTogglable = true, toolTip = "Lets you piggyback the person who you shoot." },
                new() { buttonText = "Follow Player Gun", method =() => Movement.FollowPlayerGun(), isTogglable = true, toolTip = "Lets you follow the person who you shoot." },
                new() { buttonText = "Rig Follow Player Gun", method =() => Movement.RigFollowPlayerGun(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Lets your vrrig follow the person who you shoot." },

                new() { buttonText = "Pull Mod <color=grey>[<color=cyan>RJ</color>]</color>", method =() => Movement.PullMod(), isTogglable = true, toolTip = "Give you fake pull, bearly pass checks.", isKeybind = true },
                new() { buttonText = "Pull Boost <color=grey>[<color=cyan>RJ</color>]</color>", method =() => Movement.PullBoost(), isTogglable = true, toolTip = "Give you fake pull, might pass checks.", isKeybind = true },
                new() { buttonText = "Predictions", enableMethod =() => Movement.CreatePredThingy(), method =() => Movement.Preds(), disableMethod =() => Movement.RemovePredThingy(), isTogglable = true, toolTip = "Give you predictions, fails checks." },

                new() { buttonText = "Slip Slap", enableMethod =() => Movement.SlipSlap(), disableMethod =() => Movement.DisableSlipSlap(), isTogglable = true, toolTip = "Brings back the old glitch that let syou slip slap." },

                new() { buttonText = "Teleport To Random", method =() => Movement.TeleportToRandom(), isTogglable = false, toolTip = "Lets you teleport to a random player." },

                new() { buttonText = "Low Gravity", method =() => Movement.LowGravity(), isTogglable = true, toolTip = "Gives you low gravity." },
                new() { buttonText = "Zero Gravity", method =() => Movement.ZeroGravity(), isTogglable = true, toolTip = "Gives you zero gravity." },
                new() { buttonText = "High Gravity", method =() => Movement.HighGravity(), isTogglable = true, toolTip = "Gives you high gravity." },

                new() { buttonText = "Long Jump Helper <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.LongJumpHelper(), isTogglable = true, toolTip = "Helps you with long jumps." },

                new() { buttonText = "Car Monkey <color=grey>[<color=cyan>J</color>]</color>", method =() => Movement.CarMonkey(), isTogglable = true, toolTip = "Lets you drive using your joysticks." },

                new() { buttonText = "Up And Down", method =() => Movement.UpAndDown(), isTogglable = true, toolTip = "Lets you go up and down when using triggers." },
                new() { buttonText = "Left And Right", method =() => Movement.LeftAndRight(), isTogglable = true, toolTip = "Lets you go left and right when using triggers." },

                new() { buttonText = "Punch Mod", method =() => Movement.PunchMod(), isTogglable = true, toolTip = "Lets people punch you." },

                new() { buttonText = "Bunny Hop", method =() => Movement.BunnyHop(), isTogglable = true, toolTip = "Makes you bhop." },

                new() { buttonText = "Upsidedown", enableMethod =() => TorsoPatch.VRRigLateUpdate += Movement.Upsidedown, disableMethod =() => { TorsoPatch.VRRigLateUpdate -= Movement.Upsidedown; Movement.DisableUpsidedown(); }, isTogglable = true, toolTip = "Makes your rig and view upsidedown." },
            },

            new ButtonInfo[] { // VRRig
                new() { buttonText = "Exit VRRig", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Ghost Monkey <color=grey>[<color=cyan>B</color>]</color>", method =() => Movement.GhostMonkey(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Makes you become a ghost when holding <color=grey>[<color=cyan>B</color>]</color>.", isKeybind = true },
                new() { buttonText = "Toggle Ghost Monkey <color=grey>[<color=cyan>B</color>]</color>", method =() => Movement.ToggleGhostMonkey(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Makes you become a ghost when you press <color=grey>[<color=cyan>B</color>]</color>.", isKeybind = true },
                new() { buttonText = "Invis Monkey <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.InvisMonke(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Makes you become invis when holding <color=grey>[<color=cyan>B</color>]</color>.", isKeybind = true },
                new() { buttonText = "Toggle Invis Monkey <color=grey>[<color=cyan>A</color>]</color>", method =() => Movement.ToggleInvisMonkey(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Makes you become invis when you press <color=grey>[<color=cyan>B</color>]</color>.", isKeybind = true },

                new() { buttonText = "Bees", method =() => Movement.Bees(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Turns your rig into bees." },

                new() { buttonText = "Spaz Rig", method =() => Movement.SpazRig(), isTogglable = true, toolTip = "Makes your rig spaz out." },
                new() { buttonText = "Spaz Hands", method =() => Movement.SpazHands(), isTogglable = true, toolTip = "Makes your hands spaz out." },
                new() { buttonText = "Spaz Head", method =() => Movement.SpazHead(), isTogglable = true, toolTip = "Makes your head spaz out." },

                new() { buttonText = "Spin Head X", method =() => Movement.SpinHead("x"), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Spins your head on the x axis." },
                new() { buttonText = "Spin Head Y", method =() => Movement.SpinHead("y"), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Spins your head on the y axis." },
                new() { buttonText = "Spin Head Z", method =() => Movement.SpinHead("z"), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Spins your head on the z axis." },
                new() { buttonText = "Fix Head", method =() => Movement.FixHead(), isTogglable = false, toolTip = "Fixes your head incase any mod breaks it." },

                new() { buttonText = "Upsidedown Head", method =() => Movement.UpsidedownHead(), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Makes your head upsidedown." },
                new() { buttonText = "Backwards Head", method =() => Movement.BackwardsHead(), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Makes your head backwards." },
                new() { buttonText = "Sideways Head", method =() => Movement.SidewaysHead(), disableMethod =() => Movement.FixHead(), isTogglable = true, toolTip = "Makes your head sideways." },

                new() { buttonText = "Rig Gun", method =() => Movement.RigGun(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Moves your rig to where you shoot." },
                new() { buttonText = "Grab Rig <color=grey>[<color=cyan>G</color>]</color>", method =() => Movement.GrabRig(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Lets you grab your rig when holding <color=grey>[<color=cyan>G</color>]</color>." },
                new() { buttonText = "Smooth Rig", enableMethod =() => PhotonNetwork.SerializationRate = 35, disableMethod =() => PhotonNetwork.SerializationRate = 10, isTogglable = true, toolTip = "Makes your rig smooth to other players." },

                new() { buttonText = "Fake Full Body Tracking", enableMethod =() => TorsoPatch.VRRigLateUpdate += Movement.FakeFBT, disableMethod =() => TorsoPatch.VRRigLateUpdate -= Movement.FakeFBT, isTogglable = true, toolTip = "Makes it look like you have full body tracking." },
                new() { buttonText = "Spaz Full Body Tracking", enableMethod =() => TorsoPatch.VRRigLateUpdate += Movement.SpazBody, disableMethod =() => TorsoPatch.VRRigLateUpdate -= Movement.SpazBody, isTogglable = true, toolTip = "Spazzes the full body tracking." },

                new() { buttonText = "Flip", enableMethod =() => TorsoPatch.VRRigLateUpdate += Movement.Flip, disableMethod =() => { TorsoPatch.VRRigLateUpdate -= Movement.Flip; Movement.StopFlip(); }, isTogglable = true, toolTip = "Lets you flip when pressing your trigger." },
                new() { buttonText = "Smooth Body", method =() => Movement.SmoothBody(), disableMethod =() => Movement.ToggleTorsoPatch(false), isTogglable = true, toolTip = "Smooths your vrrigs body." },
            },

            new ButtonInfo[] { // Visual
                new() { buttonText = "Exit Visual", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Chams", method =() => Visual.Chams(0), disableMethod =() => Visual.DisableChams(), isTogglable = true, toolTip = "Lets you see everyone through walls." },
                new() { buttonText = "Chams V2", method =() => Visual.Chams(1), disableMethod =() => Visual.DisableChams(), isTogglable = true, toolTip = "Lets you see everyone through only objects and walls." },
                new() { buttonText = "Tracers", method =() => Visual.Tracers(), disableMethod =() => Visual.DisableTracers(), isTogglable = true, toolTip = "Points lines at everyone." },
                new() { buttonText = "Box ESP", method =() => Visual.BoxESP(), disableMethod =() => Visual.DisableBoxESP(), isTogglable = true, toolTip = "Gives people boxes on them." },
                new() { buttonText = "3D Box ESP", method =() => Visual.ThreeDBoxESP(), disableMethod =() => Visual.DisableThreeDBoxESP(), isTogglable = true, toolTip = "Gives people 3D boxes on them." },
                new() { buttonText = "Hollow Box ESP", method =() => Visual.HollowBoxESP(), disableMethod =() => Visual.DisableHollowBoxESP(), isTogglable = true, toolTip = "Gives people hollow boxes on them."},
                new() { buttonText = "Bone ESP", method =() => Visual.BoneESP(), disableMethod =() => Visual.DisableBoneESP(), isTogglable = true, toolTip = "Gives people bones on there body." },
                new() { buttonText = "Bone V2 ESP", method =() => Visual.Chams(2), disableMethod =() => Visual.DisableChams(), isTogglable = true, toolTip = "Gives people bones on there body that you can only see behind walls." },
                new() { buttonText = "Self Bone ESP", method =() => Visual.SelfBoneESP(), disableMethod =() => Visual.DisableSelfBoneESP(), isTogglable = true, toolTip = "Gives you bones on your body." },
                new() { buttonText = "Wireframe ESP", method =() => Visual.WireframeESP(), disableMethod =() => Visual.DisableWireframeESP(), isTogglable = true, toolTip = "Wireframe ESP on others." },
                new() { buttonText = "Self Wireframe ESP", enableMethod =() => Visual.EnableSelfWireframeMesh(), method =() => Visual.UpdateSelfWireframeColor(), disableMethod =() => Visual.DisableSelfWireframeMesh(), isTogglable = true, toolTip = "Wireframe ESP on yourself." },
                new() { buttonText = "Redact", method =() => Visual.Redact(), disableMethod =() => Visual.DisableRedact(), isTogglable = true, toolTip = "Redacts people faces with a black pixel like in the game BodyCam." },
                new() { buttonText = "ButterFlies", method =() => Visual.ButterFlies(), disableMethod =() => Visual.DisableButterFlies(), toolTip = "Creates client sided butterflies on other people.", isTogglable = true },

                new() { buttonText = "Beacons", method =() => Visual.Beacons(), disableMethod =() => Visual.DisableBeacons(), isTogglable = true, toolTip = "Puts a beacon on everyone." },
                new() { buttonText = "Hunt Target Beacon", method =() => Advantage.HuntTargetBeacon(), isTogglable = true, toolTip = "Puts a beacon on your hunt target." },
                new() { buttonText = "Hunt Target ESP", method =() => Advantage.HuntTargetESP(), disableMethod =() => Advantage.DisableHuntESP(), isTogglable = true, toolTip = "Puts esp on your hunt target." },

                new() { buttonText = "Breadcrumbs", method =() => Visual.Breadcrumbs(), disableMethod =() => Visual.DisableBreadcrumbs(), toolTip = "Puts trails on players.", isTogglable = true },
                new() { buttonText = "Ring", method =() => Visual.Ring(), disableMethod =() => Visual.DisableRing(), toolTip = "Makes other people have a ring under them.", isTogglable = true },
                new() { buttonText = "Halo", method =() => Visual.Halo(), disableMethod =() => Visual.DisableHalo(), toolTip = "Makes other people have a halo above them like an angel.", isTogglable = true },

                new() { buttonText = "Name Tags", method =() => Visual.NameTags(), disableMethod =() => Visual.DisableNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows tthey'rehere name." },
                new() { buttonText = "ID Name Tags", method =() => Visual.IdNameTags(), disableMethod =() => Visual.DisableIdNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows they're userid." },
                new() { buttonText = "Platform Name Tags", method =() => Visual.PlatformNameTags(), disableMethod =() => Visual.DisablePlatformNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows they're platform." },
                new() { buttonText = "Fps Name Tags", method =() => Visual.FpsNameTags(), disableMethod =() => Visual.DisableFpsNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows they're fps." },
                new() { buttonText = "Tagged Name Tags", method =() => Visual.TaggedNameTags(), disableMethod =() => Visual.DisableTaggedNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows if they're tagged." },
                new() { buttonText = "Distance Name Tags", method =() => Visual.DistanceNameTags(), disableMethod =() => Visual.DisableDistanceNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows there distance." },
                new() { buttonText = "Creation Date Name Tags", method =() => Visual.CreationDateNameTags(), disableMethod =() => Visual.DisableCreationDateNameTags(), isTogglable = true, toolTip = "Gives everyone a nametag that shows there creation date." },

                new() { buttonText = "Proximity Alert", method =() => Visual.ProximityAlert(), disableMethod =() => Visual.DisableProximityAlert(), isTogglable = true, toolTip = "Shows you how far or close the tagged monkeys are." },

                new() { buttonText = "Morning Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(1), toolTip = "Sets your time of day to morning." },
                new() { buttonText = "Day Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(3), toolTip = "Sets your time of day to daytime." },
                new() { buttonText = "Evening Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(7), toolTip = "Sets your time of day to evening." },
                new() { buttonText = "Night Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(0), toolTip = "Sets your time of day to night." },

                new() { buttonText = "Snowfall", enableMethod =() => Visual.Snowfall(true), disableMethod =() => Visual.Snowfall(false), toolTip = "Toggles the snow." },
                new() { buttonText = "Rain", enableMethod =() => Visual.Rain(true), disableMethod =() => Visual.Rain(false), toolTip = "Toggles the Rain." },

                new() { buttonText = "No Leaves", enableMethod =() => Visual.NoLeaves(), disableMethod =() => Visual.DisableNoLeaves(), toolTip = "Removes all the leaves in the game." },
                new() { buttonText = "Clear Weather", method =() => Visual.ClearWeather(), toolTip = "Clears the weather.", isTogglable = true },

                new() { buttonText = "Spectate Gun", method =() => Visual.SpectateGun(), disableMethod =() => Visual.FixCamera(), toolTip = "Spectates who ever you shoot.", isTogglable = true },
                new() { buttonText = "Freecam", method =() => Visual.Freecam(), disableMethod =() => Visual.FixCamera(), toolTip = "Makes it so you can see out of your body.", isTogglable = true },
                new() { buttonText = "Hand Trails", enableMethod =() => Visual.EnableHandTrails(), method =() => Visual.HandTrails(), disableMethod =() => Visual.DestroyHandTrails(), toolTip = "Puts trails on your hands.", isTogglable = true },
                new() { buttonText = "Player Info Hud", enableMethod =() => Visual.PlayerInfo(), disableMethod =() => Visual.CleanupPlayerInfo(), toolTip = "Displays info on your hud.", isTogglable = true },

                new() { buttonText = "Bug ESP", method =() => Visual.EntityESP(ThrowableBug.BugName.DougTheBug), disableMethod =() => Visual.DisableEntityESP(ThrowableBug.BugName.DougTheBug), toolTip = "Puts esp on the bug.", isTogglable = true },
                new() { buttonText = "Bat ESP", method =() => Visual.EntityESP(ThrowableBug.BugName.MattTheBat), disableMethod =() => Visual.DisableEntityESP(ThrowableBug.BugName.MattTheBat), toolTip = "Puts esp on the bat.", isTogglable = true },

                new() { buttonText = "Halloween Fog", enableMethod =() => Visual.EnableFog(), disableMethod =() => Visual.DisableFog(), toolTip = "Enables the halloween fog.", isTogglable = true },
                new() { buttonText = "Fps boost", enableMethod =() => QualitySettings.globalTextureMipmapLimit = int.MaxValue, disableMethod =() => QualitySettings.globalTextureMipmapLimit = 1, toolTip = "Makes everything low quality to boost your FPS.", isTogglable = true },

                new() { buttonText = "Full Bright", enableMethod =() => Visual.fullBright(true), disableMethod =() => Visual.fullBright(false), toolTip = "Makes everything bright.", isTogglable = true },
                new() { buttonText = "Wind", method =() => Visual.EnableWind(), disableMethod =() => Visual.DisableWind(), toolTip = "Creates client sided wind.", isTogglable = true },
            },

            new ButtonInfo[] { // Advantage
                new() { buttonText = "Exit Advantage", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Tag All", method =() => Advantage.TagAll(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Tags everyone in the current lobby." },
                new() { buttonText = "Tag Aura", method =() => Advantage.TagAura(), isTogglable = true, toolTip = "Tags the closest person." },
                new() { buttonText = "Tag Self", method =() => Advantage.TagSelf(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Tags your self if your not tagged." },
                new() { buttonText = "Tag Gun", method =() => Advantage.TagGun(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Tags the person you shoot." },
                new() { buttonText = "Flick Tag Gun", method =() => Advantage.FlickTagGun(), isTogglable = true, toolTip = "Lets you flick tag with a gun." },

                new() { buttonText = "Hitboxes", enableMethod =() => HitBoxesPatch.enabled = true, method =() => Advantage.Hitboxes(), disableMethod =() => { Advantage.DestroyHitboxes(); HitBoxesPatch.enabled = false; }, isTogglable = true, toolTip = "Gives you hitboxes that show where your hands are." },
                new() { buttonText = "No Tag On Join", method =() => Advantage.NoTagOnJoin(), disableMethod =() => Advantage.TagOnJoin(), isTogglable = true, toolTip = "Dosnt tag you when you join a room." },
                new() { buttonText = "Fake Lag", enableMethod =() => PhotonNetwork.SerializationRate = 1, disableMethod =() => PhotonNetwork.SerializationRate = 10, isTogglable = true, toolTip = "Makes your rig really laggy to other players." },
                new() { buttonText = "No Tag Limit", enableMethod =() => GorillaTagger.Instance.maxTagDistance = float.MaxValue, disableMethod =() => GorillaTagger.Instance.maxTagDistance = 2.2f, isTogglable = true, toolTip = "Makes it so flick tagging is back." },

                new() { buttonText = "Anti Tag", method =() => Advantage.AntiTag(), isTogglable = true, toolTip = "Makes it so you cant be tagged." },
                new() { buttonText = "Blink <color=grey>[<color=cyan>T</color>]</color>", method =() => Advantage.Blink(), disableMethod =() => Advantage.StopBlinking(), isTogglable = true, toolTip = "Lets you freeze other players when holding <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Lag Range", method =() => Advantage.LagRange(), disableMethod =() => PhotonNetwork.SerializationRate = 10, isTogglable = true, toolTip = "Changes how much your rig updates when you are near other players." },
            },

            new ButtonInfo[] { // Sound
                new() { buttonText = "Exit Sound", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Button Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(67), isTogglable = true, toolTip = "Spams the button sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Keyboard Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(66), isTogglable = true, toolTip = "Spams the keyboard sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Snow Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(32), isTogglable = true, toolTip = "Spams the snow sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Hand Tap Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(1), isTogglable = true, toolTip = "Spams the handtap sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Glass Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(22), isTogglable = true, toolTip = "Spams the glass sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Jman Yell Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(337), isTogglable = true, toolTip = "Spams the jman yell sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Jman Okay Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(336), isTogglable = true, toolTip = "Spams the jman okay sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Jman Slap Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(338), isTogglable = true, toolTip = "Spams the jman slap sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
                new() { buttonText = "Random Spam <color=grey>[<color=cyan>T</color>]</color>", method =() => Sound.SoundSpam(UnityEngine.Random.Range(0, GorillaLocomotion.GTPlayer.Instance.materialData.Count)), isTogglable = true, toolTip = "Spams the glass sound when you hold <color=grey>[<color=cyan>T</color>]</color>.", isKeybind = true },
            },

            new ButtonInfo[] { // Fun
                new() { buttonText = "Exit Fun", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Grab Bug", method =() => Fun.GrabBug(), isTogglable = true, toolTip = "Lets you grab the bug." },
                new() { buttonText = "Grab Bat", method =() => Fun.GrabBat(), isTogglable = true, toolTip = "Lets you grab the bat." },

                new() { buttonText = "Water Splash Self", method =() => Fun.WaterSplashSelf(), isTogglable = true, toolTip = "Lets you splash water at your self." },
                new() { buttonText = "Water Splash Gun", method =() => Fun.WaterGun(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Lets you splash water where you shoot." },
                new() { buttonText = "Water Helix Self", method =() => Fun.WaterHelixSplash(), disableMethod =() => Movement.FixRig(), isTogglable = true, toolTip = "Lets you splash a water helix." },

                new() { buttonText = "Max Quest Score", method =() => Fun.MaxQuestScore(), isTogglable = false, toolTip = "Gives you the max quest score." },

                new() { buttonText = "Open Basement Door", method =() => Fun.OpenBasementDoor(), isTogglable = false, toolTip = "Opens the basement door." },
                new() { buttonText = "Close Basement Door", method =() => Fun.CloseBasementDoor(), isTogglable = false, toolTip = "Closes the basement door." },
                new() { buttonText = "Open Elevator Door", method =() => Fun.OpenElevatorDoor(), isTogglable = false, toolTip = "Opens the elevator door." },
                new() { buttonText = "Close Elevator Door", method =() => Fun.CloseElevatorDoor(), isTogglable = false, toolTip = "Close the elevator door." },

                new() { buttonText = "Hold Gliders <color=grey>[<color=cyan>G</color>]</color>", method =() => Fun.HoldGlider(), isTogglable = true, toolTip = "Lets you hold the gliders when holding <color=grey>[<color=cyan>G</color>]</color>." },
                new() { buttonText = "Glider Gun", method =() => Fun.GliderGun(), isTogglable = true, toolTip = "Brings all the gliders to where you shoot." },

                new() { buttonText = "Board Spawn", method =() => Fun.SpawnHoverboard(), isTogglable = false, toolTip = "Spawns a hover board at you." },
                new() { buttonText = "Board Spam <color=grey>[<color=cyan>G</color>]</color>", method =() => Fun.SpawnHoverboardSpam(), isTogglable = true, toolTip = "Spam spawns hoverboards at your hand pos when holding <color=grey>[<color=cyan>G</color>]</color>." },
                new() { buttonText = "Board Gun", method =() => Fun.BoardGun(), isTogglable = true, toolTip = "Spawns a hover board to where you shoot." },

                new() { buttonText = "Unlock All Cosmetics", method =() => Fun.UnlockAllCosmetics(), isTogglable = false, toolTip = "Unlocks every cosmetic." },
                
                new() { buttonText = "Give All Resources [SI]", method =() => Fun.GiveAllResources(), isTogglable = true, toolTip = "Gives alot of every resource." },
                new() { buttonText = "Unlock All [SI]", method =() => Fun.SIUnlockAll(), isTogglable = true, toolTip = "Unlocks every super item." },

                new() { buttonText = "Flash VIM Name Tag", method =() => Fun.FlashVIMNameTag(), isTogglable = true, toolTip = "Flashes the golden nametag." },
                new() { buttonText = "Unlock VIM Subscription", enableMethod =() => Fun.UnlockSubscription(true), disableMethod =() => Fun.UnlockSubscription(false), isTogglable = true, toolTip = "Unlocks VIM." },
                new() { buttonText = "VIM Dig Gun", method =() => Fun.VIMDimGun(), isTogglable = true, toolTip = "Digs in the VIM dig map." },

                new() { buttonText = "Sticky Holdables", method =() => Fun.StickyHoldables(), isTogglable = true, toolTip = "Makes holdables stick to your hands." },
                new() { buttonText = "Spin Holdables", method =() => Fun.SpinHoldables(), isTogglable = true, toolTip = "Makes holdables spin in your hands." },
                new() { buttonText = "Juggle Holdables", method =() => Fun.JuggleHoldables(), isTogglable = true, toolTip = "Juggles your holdables like tittys." },
                new() { buttonText = "Orbit Holdables", method =() => Fun.OrbitHoldables(), isTogglable = true, toolTip = "Orbits your holdables around you." },

                new() { buttonText = "Spaz Cosmetics", method =() => Fun.SpazCosmetics(), disableMethod =() => Fun.StopSpaz(), isTogglable = true, toolTip = "Spazes your cosmetic in your inventory." },

                new() { buttonText = "Spaz Tryon Hats", method =() => Fun.SpazTryonHats(), isTogglable = true, toolTip = "Spazes the try on room with hats." },
                new() { buttonText = "Spaz Tryon Face", method =() => Fun.SpazTryonFace(), isTogglable = true, toolTip = "Spazes the try on room with face." },
                new() { buttonText = "Spaz Tryon Badges", method =() => Fun.SpazTryonBadges(), isTogglable = true, toolTip = "Spazes the try on room with badges." },
                new() { buttonText = "Spaz Tryon Holdables", method =() => Fun.SpazTryonHoldables(), isTogglable = true, toolTip = "Spazes the try on room with holdables." },

                new() { buttonText = "Grab Camera", method =() => Fun.GrabCamera(), isTogglable = true, toolTip = "Lets you grab a camera." },
                new() { buttonText = "Orbit Camera", method =() => Fun.OrbitCamera(), isTogglable = true, toolTip = "Orbits the camera around you." },
                new() { buttonText = "Destroy Camera", method =() => Fun.DestroyCamera(), isTogglable = false, toolTip = "Removes any spawned cameras." },
                new() { buttonText = "Flash Camera Recording", method =() => Fun.FlashCameraRecording(), isTogglable = true, toolTip = "Makes the camera flash recording." },

                new() { buttonText = "Grab Tablet", method =() => Fun.GrabTablet(), isTogglable = true, toolTip = "Lets you grab a tablet." },
                new() { buttonText = "Orbit Tablet", method =() => Fun.OrbitTablet(), isTogglable = true, toolTip = "Orbits the tablet around you." },
                new() { buttonText = "Destroy Tablet", method =() => Fun.DestroyTablet(), isTogglable = false, toolTip = "Removes any spawned tablets." },

                new() { buttonText = "Make Forest Gound Snow", enableMethod =() => Fun.ForestSnowGround(false), disableMethod  =() => Fun.DisableForestSnowGround(), isTogglable = true, toolTip = "Allows you to pick up snowballs from the forest ground." },
                new() { buttonText = "Make Forest Gound Big Snow", enableMethod =() => Fun.ForestSnowGround(true), disableMethod  =() => Fun.DisableForestSnowGround(), isTogglable = true, toolTip = "Allows you to pick up big snowballs from the forest ground." },
                new() { buttonText = "Random Color Snowballs", method =() => Fun.RandomColorSnowballs(), disableMethod  =() => Fun.ResetSnowball(), isTogglable = true, toolTip = "Makes snowballs gay." },

                new() { buttonText = "Get Right Bracelet", enableMethod =() => Fun.BraceletToggle(true, false),disableMethod  =() =>  Fun.BraceletToggle(false, false), isTogglable = true, toolTip = "Gives you a bracelet." },
                new() { buttonText = "Get Left Bracelet", enableMethod =() => Fun.BraceletToggle(true, true),disableMethod  =() =>  Fun.BraceletToggle(false, true), isTogglable = true, toolTip = "Gives you a bracelet." },

                new() { buttonText = "Strobe Monkey <color=grey>[<color=cyan>Wardrobes</color>]</color>", method =() => Fun.StrobeMonkey(), isTogglable = true, toolTip = "Makes you server sided strobinig at any of the wardrobes." },
                new() { buttonText = "Rainbow Monkey <color=grey>[<color=cyan>Wardrobes</color>]</color>", method =() => Fun.RainbowMonkey(), isTogglable = true, toolTip = "Makes you server sided rainbow at any of the wardrobes." },
                new() { buttonText = "Menu Theme Monkey <color=grey>[<color=cyan>Wardrobes</color>]</color>", method =() => Fun.MenuThemeMonkey(), isTogglable = true, toolTip = "Makes you server sided the menu color at any of the wardrobes." },

                new() { buttonText = "Spawn Block Gun", method =() => Master.SpawnBlockGun(), isTogglable = true, toolTip = "Spawns a random block where ever you shoot." },
                new() { buttonText = "Overlap Blocks", enableMethod =() => OverlapPatch.enabled = true, disableMethod  =() => OverlapPatch.enabled = false, isTogglable = true, toolTip = "Lets you overlap blocks in monkey blocks." },
                new() { buttonText = "Monkey Blocks Size Changer", method =() => Fun.MonkeyBlocksSizeChanger(), isTogglable = true, toolTip = "Lets you change your size in monkey blocks with your <color=cyan>TRIGGERS</color>." },
                new() { buttonText = "Build While Small", enableMethod =() => BuildPatch.enabled = true, disableMethod =() => BuildPatch.enabled = false, isTogglable = true, toolTip = "Lets you build in monkey blocks while you're small." },
                new() { buttonText = "Multi Block", method =() => Fun.MultiBlock(), isTogglable = true, toolTip = "Lets you put pick alot of blocks in your right hand." },

                new() { buttonText = "Buy All Free Cosmetics", method =() => Fun.BuyAllFree(), isTogglable = false, toolTip = "Trys to buy every cosmetic if its free." },

                new() { buttonText = "Animated Name", method =() => Fun.AnimatedName(), disableMethod =() => Fun.name = null, isTogglable = true, toolTip = "Makes your name animated." },

                new() { buttonText = "Change Name To Custom Name", method =() => Fun.CustomName(), isTogglable = false, toolTip = "Lets you input a custom name when not near a computer." },
                new() { buttonText = "Change Name To 'NOVA'", method =() => Fun.SetName("NOVA"), isTogglable = false, toolTip = "Changes your name to NOVA." },
                new() { buttonText = "Change Name To 'SILENT'", method =() => Fun.SetName("SILENT"), isTogglable = false, toolTip = "Changes your name to SILENT." },
                new() { buttonText = "Change Name To 'SLEEPY'", method =() => Fun.SetName("SLEEPY"), isTogglable = false, toolTip = "Changes your name to SLEEPY." },
                new() { buttonText = "Change Name To 'PBBV'", method =() => Fun.SetName("PBBV"), isTogglable = false, toolTip = "Changes your name to PBBV." },
                new() { buttonText = "Change Name To 'RUN'", method =() => Fun.SetName("RUN"), isTogglable = false, toolTip = "Changes your name to RUN." },
                new() { buttonText = "Change Name To 'ECHO'", method =() => Fun.SetName("ECHO"), isTogglable = false, toolTip = "Changes your name to ECHO." },
                new() { buttonText = "Change Name To 'DAISY09'", method =() => Fun.SetName("DAISY09"), isTogglable = false, toolTip = "Changes your name to DAISY09." },
                new() { buttonText = "Change Name To 'J3VU'", method =() => Fun.SetName("J3VU"), isTogglable = false, toolTip = "Changes your name to J3VU." },

                new() { buttonText = "Steal Name Gun", method =() => Fun.StealNameGun(), isTogglable = true, toolTip = "Steals the name of the person you shoot." },
                new() { buttonText = "Steal Color Gun", method =() => Fun.StealColorGun(), isTogglable = true, toolTip = "Steals the color of the person you shoot." },

                new() { buttonText = "Break Audio Gun", method =() => Fun.BreakAudioGun(), isTogglable = true, toolTip = "Attempts to break the persons audio who you shoot." },
                new() { buttonText = "Break Audio All", method =() => Fun.BreakAudioAll(), isTogglable = true, toolTip = "Attempts to break everyones audio." },

                new() { buttonText = "Get Fortune", method =() => Fun.RequestFortune(), isTogglable = false, toolTip = "Gets a fortune using the fortune teller in atrium." },

                new() { buttonText = "Critter Spam <color=grey>[<color=cyan>G</color>]</color>", method =() => Fun.SpamCritters(), isTogglable = true, toolTip = "Lets you spam critters." },
            },

            new ButtonInfo[] { // Projectiles
                new() { buttonText = "Exit Projectiles", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Projectile Spammer <color=grey>[<color=cyan>G</color>]</color>", method =() => Projectiles.ProjectileSpammer(), isTogglable = true, toolTip = "Spams a projectile whne holding <color=grey>[<color=cyan>G</color>]</color>." },
                new() { buttonText = "Projectile Launcher <color=grey>[<color=cyan>G</color>]</color>", method =() => Projectiles.ProjectileLauncher(), isTogglable = true, toolTip = "Lets you launch a projectile when holding <color=grey>[<color=cyan>G</color>]</color>." },

                new() { buttonText = "Projectile Gun", method =() => Projectiles.ProjectileGun(), isTogglable = true, toolTip = "Lets you shoot a projectile where the gun is." },

                new() { buttonText = "Projectile Aura <color=grey>[<color=cyan>G</color>]</color>", method =() => Projectiles.ProjectileAura(), isTogglable = true, toolTip = "Randomly spawns projectiles around you." },

                new() { buttonText = "Projectile Blind Gun", method =() => Projectiles.ProjectileBlindGun(), isTogglable = true, toolTip = "Lets you blind a player with the egg projectile." },
                new() { buttonText = "Projectile Blind All", method =() => Projectiles.ProjectileBlindAll(), isTogglable = true, toolTip = "Lets you blind everyone with the egg projectile." },
            },

            new ButtonInfo[] { // Overpowered
                new() { buttonText = "Exit Overpowered", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Always Guardian", method =() => Overpowered.AlwaysGuardian(), disableMethod  =() => Movement.FixRig(), isTogglable = true, toolTip = "Attempts to give you guardian all the time." },
                new() { buttonText = "Guardian Protector", method =() => Overpowered.GuardianProtector(), disableMethod  =() => Movement.FixRig(), isTogglable = true, toolTip = "Protects the guardian thing." },
                new() { buttonText = "Guardian Fling Gun", method =() => Overpowered.GuardianFlingGun(), isTogglable = true, toolTip = "Flings who ever you shoot if you are guardian." },
                new() { buttonText = "Guardian Fling All", method =() => Overpowered.GuardianFlingAll(), isTogglable = false, toolTip = "Flings everyone if you are guardian." },
                new() { buttonText = "Guardian Bring Gun", method =() => Overpowered.GuardianBringGun(), isTogglable = true, toolTip = "Brings who you shoot if you are guardian." },
                new() { buttonText = "Guardian Bring All", method =() => Overpowered.GuardianBringAll(), isTogglable = false, toolTip = "Brings everyones if you are guardian." },
                new() { buttonText = "Guardian Wall Gun", method =() => Overpowered.GuardianWallGun(), isTogglable = true, toolTip = "Brings who you shoot to death/pig wall if you are guardian." },
                new() { buttonText = "Guardian Wall All", method =() => Overpowered.GuardianWallAll(), isTogglable = true, toolTip = "Brings people to death/pig wall if you are guardian." },
                new() { buttonText = "Guardian Break Movement Gun", method =() => Overpowered.GuardianBreakMovementGun(), isTogglable = true, toolTip = "Breaks the movement of who you shoot if you are guardian." },
                new() { buttonText = "Guardian Break Movement All", method =() => Overpowered.GuardianBreakMovementAll(), isTogglable = true, toolTip = "Breaks the movement of everyone if you are guardian." },
                new() { buttonText = "Guardian Freeze Gun", method =() => Overpowered.GuardianFreezeGun(), isTogglable = true, toolTip = "Sets the person you shoot velocity to 0." },
                new() { buttonText = "Guardian Freeze All", method =() => Overpowered.GuardianFreezeAll(), isTogglable = true, toolTip = "Sets everybodys velocity to 0." },

                new() { buttonText = "Rope Fling Gun", method =() => Overpowered.RopeFlingGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },
                new() { buttonText = "Freeze Rope Gun", method =() => Overpowered.FreezeRopeGun(), isTogglable = true, toolTip = "Freezes the rope you shoot." },
                new() { buttonText = "Rope Up Gun", method =() => Overpowered.RopeUpGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },
                new() { buttonText = "Rope Forward Gun", method =() => Overpowered.RopeForwardGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },
                new() { buttonText = "Rope Left Gun", method =() => Overpowered.RopeLeftGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },
                new() { buttonText = "Rope Right Gun", method =() => Overpowered.RopeRightGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },
                new() { buttonText = "Rope Down Gun", method =() => Overpowered.RopeDownGun(), isTogglable = true, toolTip = "Flings the rope you shoot." },

                new() { buttonText = "Stump Kick All <color=grey>[<color=cyan>Private</color>]</color>", method =() => Overpowered.StumpKickAll(), isTogglable = false, toolTip = "Kicks everyone in stump to a public lobby." },
                new() { buttonText = "Elevator Kick All", method =() => Overpowered.ElevatorKickAll(), isTogglable = false, toolTip = "Kicks everyone in elevator to a map." },

                new() { buttonText = "Destroy Cache All", method =() => Overpowered.DestroyCacheAll(), isTogglable = false, toolTip = "Makes new people only see you." },

                new() { buttonText = "Schizophrenic Gun", method =() => Overpowered.SchizophrenicGun(), isTogglable = true, toolTip = "Makes who ever you shoot only see you." },
                new() { buttonText = "Schizophrenic Master", method =() => Overpowered.SchizophrenicMaster(), isTogglable = true, toolTip = "Makes the master client only see you." },
            },

            new ButtonInfo[] { // Custom Maps
                new() { buttonText = "Exit Custom Maps", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Get Custom Map Script", method =() => CustomMaps.GetCurrentScript(), isTogglable = false, toolTip = "Gets the current map script and puts it in your Arrakis folder." },

                new() { buttonText = "Slap Battles", method =() => CurrentCategoryName = "Slap Battles", isTogglable = false, toolTip = "Opens the slap battle category." },
            },

            new ButtonInfo[] { // Slap Battles
                new() { buttonText = "Exit Slap Battles", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Fling All", method =() => CustomMaps.SlapBattles.FlingAll(), isTogglable = false, toolTip = "Fling all." },
                new() { buttonText = "Fling Gun", method =() => CustomMaps.SlapBattles.FLingGun(), isTogglable = true, toolTip = "Fling gun." },
                new() { buttonText = "Bring All", method =() => CustomMaps.SlapBattles.BringAll(), isTogglable = false, toolTip = "Bring All." },
                new() { buttonText = "Give Fly Gun", method =() => CustomMaps.SlapBattles.GiveFlyGun(), isTogglable = true, toolTip = "Gives the person you shoot fly." },

                new() { buttonText = "Move All Right", method =() => CustomMaps.SlapBattles.MoveAllRight(false), isTogglable = false, toolTip = "Moves everyone to the right." },
                new() { buttonText = "Move Right Gun", method =() => CustomMaps.SlapBattles.MoveAllRight(true), isTogglable = true, toolTip = "Moves who you shoot." },
                new() { buttonText = "Move All Left", method =() => CustomMaps.SlapBattles.MoveAllLeft(false), isTogglable = false, toolTip = "Moves everyone to the left." },
                new() { buttonText = "Move Left Gun", method =() => CustomMaps.SlapBattles.MoveAllLeft(true), isTogglable = true, toolTip = "Moves who you shoot." },
                new() { buttonText = "Move All Forward", method =() => CustomMaps.SlapBattles.MoveAllForward(false), isTogglable = false, toolTip = "Moves everyone to the forward." },
                new() { buttonText = "Move Forward Gun", method =() => CustomMaps.SlapBattles.MoveAllForward(true), isTogglable = true, toolTip = "Moves who you shoot." },
                new() { buttonText = "Move All Backward", method =() => CustomMaps.SlapBattles.MoveAllBack(false), isTogglable = false, toolTip = "Moves everyone to the backwards." },
                new() { buttonText = "Move Backward Gun", method =() => CustomMaps.SlapBattles.MoveAllBack(true), isTogglable = true, toolTip = "Moves who you shoot." },
            },

            new ButtonInfo[] { // Master
                new() { buttonText = "Exit Master", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "MasterLabel", label = true },

                new() { buttonText = "Untag All", method =() => Master.UntagAll(), isTogglable = false, toolTip = "Untags everyone in the current lobby." },
                new() { buttonText = "Untag Self", method =() => Master.UntagSelf(), isTogglable = false, toolTip = "Untags your self." },
                new() { buttonText = "Untag Gun", method =() => Master.UntagGun(), isTogglable = true, toolTip = "Untags the person you shoot." },
                new() { buttonText = "Become Guardian", method =() => Master.BecomeGuardian(), isTogglable = false, toolTip = "Makes you guardian." },
                new() { buttonText = "Unguardian Self", method =() => Master.NoGuardian(), isTogglable = false, toolTip = "Removes you from being guardian." },
                new() { buttonText = "Set Guardian Gun", method =() => Master.SetGuardianGun(), isTogglable = true, toolTip = "Makes who you shoot guardian." },
                new() { buttonText = "Unguardian Gun", method =() => Master.UnGuardianGun(), isTogglable = true, toolTip = "Makes who you shoot not guardian." },
                new() { buttonText = "Find PhotonViews", method =() => Master.GetAllPhotonViews(), disableMethod =() => Master.DisableViewTracers(), isTogglable = true, toolTip = "Shows everything with a photon view." },

                new() { buttonText = "Block Crash All", method =() => Master.BlockCrashAll(), isTogglable = true, toolTip = "Crashes everyone with blocks." },
                new() { buttonText = "Block Sphere", method =() => Master.BlockSphere(), isTogglable = false, toolTip = "Makes a sphere with blocks." },
                new() { buttonText = "Block Freeze Gun", method =() => Master.BlockFreezeGun(), isTogglable = true, toolTip = "Freezes who ever you shoot with blocks." },

                new() { buttonText = "VIM Kick All", method =() => Master.VIMKickAll(), isTogglable = false, toolTip = "Kicks everybody if you are master client, the room is private and you own vim." },

                new() { buttonText = "Rise Lava", method =() => Master.ChangeLavaState(InfectionLavaController.RisingLavaState.Rising), isTogglable = false, toolTip = "Rises the lava." },
                new() { buttonText = "Fill Lava", method =() => Master.ChangeLavaState(InfectionLavaController.RisingLavaState.Full), isTogglable = false, toolTip = "Fills the lava." },
                new() { buttonText = "Drain Lava", method =() => Master.ChangeLavaState(InfectionLavaController.RisingLavaState.Draining), isTogglable = false, toolTip = "Drain the lava." },
                new() { buttonText = "Empty Lava", method =() => Master.ChangeLavaState(InfectionLavaController.RisingLavaState.Drained), isTogglable = false, toolTip = "Removes the lava." },
                new() { buttonText = "Erupt Lava", method =() => Master.ChangeLavaState(InfectionLavaController.RisingLavaState.Erupting), isTogglable = false, toolTip = "Erupts the lava." },

                new() { buttonText = "Spaz Paintbrawl", method =() => Master.SpazPaintbrawl(), isTogglable = true, toolTip = "Spazes the paintbrawl gamemode if you are master client." },

                new() { buttonText = "Water Ball Score Orange", method =() => Master.WaterBallScore(1), isTogglable = false, toolTip = "Scores in water ball in beach if you are master client." },
                new() { buttonText = "Water Ball Score Blue", method =() => Master.WaterBallScore(0), isTogglable = false, toolTip = "Scores in water ball in beach if you are master client." },
                new() { buttonText = "Water Ball Score Spaz", method =() => Master.WaterBallScoreSpaz(), isTogglable = true, toolTip = "Spazes the water ball in beach if you are master client." },
                new() { buttonText = "Water Ball End Game", method =() => Master.WaterBallEndGame(), isTogglable = false, toolTip = "Ends the water ball game if you are master client." },
                new() { buttonText = "Water Ball Break Audio All", method =() => Master.WaterBallEndGame(), isTogglable = true, toolTip = "Spam ends the water ball game if you are master client." },
                new() { buttonText = "Water Ball Reset Game", method =() => Master.WaterBallResetScores(), isTogglable = false, toolTip = "Resets the water ball game if you are master client." },
                new() { buttonText = "Water Ball Nuke", method =() => Master.WaterBallBreak(), isTogglable = false, toolTip = "Breaks/nukes the water ball game if you are master client." },
                new() { buttonText = "Water Ball Nuke V2 [forces no scoring]", method =() => Master.WaterBallBreakV2(), isTogglable = false, toolTip = "Breaks/nukes the water ball game if you are master client." },
                new() { buttonText = "Water Ball Set Scores [69 | 69]", method =() => Master.WaterBallSetScores(69, 69), isTogglable = false, toolTip = "Sets the water ball game scores if you are master client." },
            },

            new ButtonInfo[] { // Experimental
                new() { buttonText = "Exit Experimental", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Get All Tryon Cosmetics", method =() => Experimental.GetTryonCosmetics(), isTogglable = false, toolTip = "Gets all the try on cosmetics and logs in the console." },
                new() { buttonText = "Get RPC Data", method =() => Experimental.GetRPCData(), isTogglable = false, toolTip = "Gets the rpc data and logs to a file." },

                new() { buttonText = "Leave Party", method =() => FriendshipGroupDetection.Instance.LeaveParty(), isTogglable = false, toolTip = "Leaves the party you are in." },
                new() { buttonText = "Party Lag Gun", method =() => Experimental.PartyLagGun(), disableMethod =() => EventPatches.Override = null, isTogglable = true, toolTip = "Lets you lag who ever you shoot if they are in your party." },
                new() { buttonText = "Party Lag All", method =() => Experimental.PartyLagAll(), isTogglable = true, toolTip = "Lags everyone if they are in your party." },

                new() { buttonText = "Maxwell", enableMethod =() => AssetBundleLoader.LoadBundle("maxwell", VRRig.LocalRig.rightHandTransform.position, VRRig.LocalRig.rightHandTransform.rotation, "maxwell"), method =() => AssetBundleLoader.MoveObject("maxwell", VRRig.LocalRig.rightHandTransform.position, VRRig.LocalRig.rightHandTransform.rotation), disableMethod =() => AssetBundleLoader.DeleteBundle("maxwell"), isTogglable = true, toolTip = "Spawns a client sided maxwell." },
                new() { buttonText = "Zelda Sword", enableMethod =() => AssetBundleLoader.LoadBundle("zeldasword", VRRig.LocalRig.rightHandTransform.position, VRRig.LocalRig.rightHandTransform.rotation, "zeldasword"), method =() => AssetBundleLoader.MoveObject("zeldasword", VRRig.LocalRig.rightHandTransform.position, VRRig.LocalRig.rightHandTransform.rotation), disableMethod =() => AssetBundleLoader.DeleteBundle("zeldasword"), isTogglable = true, toolTip = "Spawns a client sided zeldas word." },
                new() { buttonText = "Spam Pride Cube", method =() => Experimental.SpamPrideCube(), isTogglable = true, toolTip = "Spams client sided cubes." },

                new() { buttonText = "Switch To Tcp", enableMethod =() => Experimental.SwitchToTcp(), disableMethod =() => Experimental.SwitchToUdp(), isTogglable = true, toolTip = "Swaps the networking to tcp, this is mainly used for debugging game glitches/expoits." },

                new() { buttonText = "Portal Gun", method =() => PortalManager.SpawnPortal(), isTogglable = true, toolTip = "Portal ghun." },
            },

            new ButtonInfo[] { // Soundboard
                new() { buttonText = "Exit Soundboard", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },
            },

            new ButtonInfo[] { // Admin
                new() { buttonText = "Exit Admin", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },

                new() { buttonText = "Get Menu Users", method =() => Experimental.GetMenuUsers(), isTogglable = false, toolTip = "Gets all the menu users." },

                new() { buttonText = "Admin Kick Gun", method =() => Experimental.AdminKickGun(), isTogglable = true, toolTip = "Kicks who you shoot if they are using the menu." },
                new() { buttonText = "Admin Kick All", method =() => Experimental.AdminKickAll(), isTogglable = false, toolTip = "Kicks everyone using the menu." },

                new() { buttonText = "Admin Bring Gun", method =() => Experimental.AdminBringGun(), isTogglable = true, toolTip = "Brings who you shoot if they are using the menu." },
                new() { buttonText = "Admin Bring All", method =() => Experimental.AdminBringAll(), isTogglable = false, toolTip = "Brings everyone using the menu." },

                new() { buttonText = "Admin Fling Gun", method =() => Experimental.AdminFlingGun(), isTogglable = true, toolTip = "Flings who you shoot if they are using the menu." },
                new() { buttonText = "Admin Fling All", method =() => Experimental.AdminFlingAll(), isTogglable = false, toolTip = "Flings everyone using the menu." },

                new() { buttonText = "Admin Restore Mic Gun", method =() => Experimental.AdminRestroeMicGun(), isTogglable = true, toolTip = "Restores the microphone of who you shoot." },
                new() { buttonText = "Admin Restore Mic All", method =() => Experimental.AdminRestoreMicAll(), isTogglable = false, toolTip = "Restores the microphone of everyone." },

                new() { buttonText = "Admin Lightning Strike Gun", method =() => Experimental.AdminLightningStrikeGun(), isTogglable = true, toolTip = "Lets you spawn lightning strikes where you shoot." },
            },

            new ButtonInfo[] { // Players
                new() { buttonText = "Exit Players", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page for the menu." },
            },

            new ButtonInfo[] { }, // Temporary

            new ButtonInfo[] { // Internal
                new() { buttonText = "GlobalReturn", method =() => { GlobalReturn(); }, isTogglable = false, toolTip = "Returns you to the previous category." },
                new() { buttonText = "AcceptPrompt", method =() => { NotificationManager.ClearAllNotifications(); CurrentPrompt.accept?.Invoke(); StopCurrentPrompt(); }, isTogglable = false },
                new() { buttonText = "DeclinePrompt", method =() => { NotificationManager.ClearAllNotifications(); CurrentPrompt.decline?.Invoke(); StopCurrentPrompt(); }, isTogglable = false },
                new() { buttonText = "Search", method = Search, toolTip = "Lets you search for specific mods.", isTogglable = false },
            },
        };

        public static string[] categoryNames =
        {
            "Main",

            "Settings",
            "Menu Settings",
            "Movement Settings",
            "Visual Settings",
            "Advantage Settings",
            "Projectile Settings",
            "Gunlib Settings",
            "Safety Settings",
            "Plugin Settings",

            "Enabled",
            "Favorites",
            "Rooms",
            "Global",
            "Important",
            "Computer",
            "Safety",
            "Movement",
            "VRRig",
            "Visual",
            "Advantage",
            "Sound",
            "Fun",
            "Projectiles",
            "Overpowered",

            "Custom Maps",
            "Slap Battles",

            "Master",
            "Experimental",
            "Soundboard",
            "Admin",
            "Players",

            "Temporary",
            "Internal",
        };
    }
}

// Patched mods - every mod here is removed cause one reason or another
/*

new() { buttonText = "Log Spam All", method =() => Overpowered.LogSpamAll(), isTogglable = true, toolTip = $"Spams everyones debug logs with \"ARRAKIS ON TOP + {PluginInfo.DiscordLink}\"." },
new() { buttonText = "Deafen All", method =() => Overpowered.Deafen(Photon.Realtime.ReceiverGroup.All), isTogglable = true, toolTip = "Deafens everybody." },
new() { buttonText = "Deafen Others", method =() => Overpowered.Deafen(Photon.Realtime.ReceiverGroup.Others), isTogglable = true, toolTip = "Deafens everybody but you." },
new() { buttonText = "Deafen Master", method =() => Overpowered.Deafen(Photon.Realtime.ReceiverGroup.MasterClient), isTogglable = true, toolTip = "Deafens the master client." },

new() { buttonText = "Spawn Blue Lucy", method =() => Master.SpawnBlueLucy(), isTogglable = false, toolTip = "Spawns the blue ghost Lucy in forest." },
new() { buttonText = "Spawn Red Lucy", method =() => Master.SpawnRedLucy(), isTogglable = false, toolTip = "Spawns the red ghost Lucy in forest." },
new() { buttonText = "Depawn Lucy", method =() => Master.DespawnLucy(), isTogglable = false, toolTip = "Despawns the red ghost Lucy in forest." },
new() { buttonText = "Fast Lucy", method =() => Master.FastLucy(), isTogglable = false, toolTip = "Makes the ghost Lucy become really fast." },
new() { buttonText = "Slow Lucy", method =() => Master.SlowLucy(), isTogglable = false, toolTip = "Makes the ghost Lucy become really slow." },
new() { buttonText = "Spaz Lucy", method =() => Master.SpazLucy(), isTogglable = true, toolTip = "Makes the ghost Lucy spaz out." },
new() { buttonText = "Spaz Lucy Target", method =() => Master.SpazLucyTarget(), isTogglable = true, toolTip = "Makes the ghost Lucy spaz the target." },
new() { buttonText = "Move Lucy Gun", method =() => Master.MoveLucyGun(), isTogglable = true, toolTip = "Makes the ghost Lucy go to your gun pointer." },
new() { buttonText = "Grab Lucy", method =() => Master.GrabLucy(), isTogglable = true, toolTip = "Makes the ghost Lucy go to your hand when holding your grips." },
new() { buttonText = "Lucy Float Gun", method =() => Master.LucyFloatGun(), isTogglable = true, toolTip = "Makes the ghost Lucy float who ever you shoot." },
new() { buttonText = "Break Lucy", method =() => Master.BreakLucy(), isTogglable = false, toolTip = "Makes the ghost Lucy be really far if spawned in." },

new() { buttonText = "Fast Broom Sticks", method =() => Master.ReallyFastBroomSticks(), isTogglable = false, toolTip = "Makes the broom sticks really fast." },
new() { buttonText = "Really Fast Broom Sticks", method =() => Master.FastBroomSticks(), isTogglable = false, toolTip = "Makes the broom sticks faster." },
new() { buttonText = "Slow Broom Sticks", method =() => Master.SlowBroomSticks(), isTogglable = false, toolTip = "Makes the broom sticks slower." },
new() { buttonText = "Normal Speed Broom Sticks", method =() => Master.NormalSpeedBroomSticks(), isTogglable = false, toolTip = "Makes the broom sticks normal speed." },
new() { buttonText = "Grab Broom Sticks", method =() => Master.GrabBroomSticks(), isTogglable = true, toolTip = "Makes it so you can grab the broomsticks." },

new() { buttonText = "Bug Tryon", method =() => CRunner.instance.StartCoroutine(Fun.ProcessCosmetics(0)), isTogglable = false, toolTip = "Bugs the tryon stations." },
new() { buttonText = "Fix Tryon", method =() => CRunner.instance.StartCoroutine(Fun.ProcessCosmetics(-1)), isTogglable = false, toolTip = "Fixes the tryon stations." },
new() { buttonText = "Remove All Tryon Cosmetics", method =() => CRunner.instance.StartCoroutine(Fun.ProcessCosmetics(2)), isTogglable = false, toolTip = "Removes All The Cometics In The Tryons." },
new() { buttonText = "Enable All Tryon Cosmetics", method =() => CRunner.instance.StartCoroutine(Fun.ProcessCosmetics(1)), isTogglable = false, toolTip = "Enables All The Cometics In The Tryons." },
new() { buttonText = "Enable All Holdable Tryon Cosmetics", method =() => CRunner.instance.StartCoroutine(Fun.ProcessCosmetics(3)), isTogglable = false, toolTip = "Enables All The Cometics In The Tryons." },

new() { buttonText = "Lag Master", method =() => Overpowered.LagMaster(), isTogglable = true, toolTip = "Lags the master client." },
new() { buttonText = "Lag All", method =() => Overpowered.LagAll(), isTogglable = true, toolTip = "Lags everyone." },
new() { buttonText = "Lag Gun", method =() => Overpowered.LagGun(), isTogglable = true, toolTip = "Lags who you shoot." },
 */
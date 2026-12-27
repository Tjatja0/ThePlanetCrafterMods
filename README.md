# Preparation:
You will need to install BepInEx first. The wiki has a guide for this:

https://planet-crafter.fandom.com/wiki/Modding#Installation

When installing my mods, unzip the mod into the BepInEx\Plugins directory, including the folder inside the zip file.

You'll have a directory structure like this:

BepInEx\Plugins\Tjatja - Save Sharing\SaveSharing.dll

Such organization avoids overwriting each others' files if they happen to be named the same as well as allows removing plugin files together by deleting the directory itself.

⚠️ Enabling mods became a bit more involved in 0.7 and beyond.

The new Unity version the game uses has a feature/bug that prevents all mods from running beyond their initialization phase. To work around it, find the BepInEx\config\BepInEx.cfg file, and in it, set

HideManagerGameObject = true

# Save Sharing Mod Section:

## Tested on:
V1.614, V1.617, V1.618, V2.007,

## How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.
- exit the game.
- Find BepInEx\config\Tjatja.theplanetcraftermods.savesharing.cfg
- make sure that Enabled = true
- set IPForConnection to the IP or URL of your server host.
- rename your save file of choice to Server-1.txt.
- upload "upload.php" and "Server-1.txt" to the server.
- Check if you can reach http://IPForConnection/upload.php after doing so.
- When connecting to the page it should result in an upload error.
- Run the game. 

## When inviting friends:

- Invite them like you normally would through Steam/GoG.
- If they ever want to host the game, Make sure they installed the saveSharing.dll into their BepInEx, and they set the IPForConnection.
- When the host leaves the game, so will the rest of the players, make sure to agree who will host next and re-invite like normally.

- Make sure to check if nobody is already hosting the game before starting the save file as host to prevent conflicts, if you accidentally  did host it while someone was already doing so, alt+f4 to kill the game, or simply kill your BepInEx window, and ask for an invite instead.

- Make sure to disable the mod (Enabled = false) when you are planning to play a different save, as it will patch the online save file.

## When setting up a server:

- do make sure to install the PHP service from Apache if you end up using Wamp or Xampp.

  Windows based tutorial:
  https://www.geeksforgeeks.org/websites-apps/how-to-use-apache-webserver-to-host-a-website/

  Localhost tutorial:
  https://www.wikihow.com/Install-and-Configure-Apache-Webserver-to-Host-a-Website-from-Your-Computer

  Ubuntu based tutorial:
  https://www.digitalocean.com/community/tutorials/how-to-configure-the-apache-web-server-on-an-ubuntu-or-debian-vps


# Auto Name Storage / Auto Set Demand

Tested on:
V1.617, V1.618, V2.007,

How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.

For additional options:
- Find BepInEx\config\Tjatja.theplanetcraftermods.AutoNameStorage.cfg
- Set the variables
  
# DirtBlocks / Rocks / Carousel / Decor Bundle / Perimeter Fence

Tested on:
V1.618, V2.007

How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.

For additional options:
- Find BepInEx\config\Tjatja.theplanetcraftermods.DirtBlocks.cfg
- Set the variables

DirtBlocks:
- Take tree seeds in their inventory, and will grow a singular tree.
- Allow flower spreaders to place grass/flowers on top of their surface.

Spiral Stairs:
- 2 living compartments stacked, with a neat spiral staircase.

Elevator pod:
- Trigger button on the moving platform.
- Call buttons on both floors.

Underground pod:
- Has a built in ladder, and can be connected with other pods.
- Try building a door if you accidentally disconnect pods underground
- falling out of the map respawns you back on top somehow, so there is nothing to worry about if it happens.

Roof Top Farm Pod:
- Takes Food Seeds to grow plants.

Usable Faucet:
- Has a body of water in the sink, note that you need a water filter to drink from it.

Rocks:
- Only have an aesthetic function nothing else.
- Not meant to be thrown, stop it Nicki.

Carousel:
- Displays only Animal Effigies
- Has 4 inventory slots
- Seats are located slightly in front of the center-rod.

Container Rack:
- Hangs on a wall.
- Contains 30 slots.

Rocking Chair:
- Is a chair, and it rocks when you sit down.
- Possible to set the colour.

Toilet:
- Works like a chair

Shower:
- Has working water

Rugs:
- Possible to set the colour.

Curtains:
- Possible to set the colour.

Equipment Rack
- Shows up to 9 equip-able items
  
Perimeter Fence
- Links up with other fences and foundations

# Corridors Extended
Tested on:
v2.203

How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.

For additional options:
- Find BepInEx\config\Tjatja.theplanetcraftermods.CorridorsExtended.cfg
- Set the variables.

Floating Header:
- Sort of a wall, but without that nasty middle piece. (removes corners attached to it)

Floating Header (L):
- Sort of a wall, but without that nasty middle piece. (removes corners attached to its left side)
- Note that this is seen as from the inside of a pod!

Floating Header (R):
- Sort of a wall, but without that nasty middle piece. (removes corners attached to its right side)
- Note that this is seen as from the inside of a pod!


# Expandable Pods

Tested on:
v2.203

How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.

For additional options:
- Find BepInEx\config\Tjatja.theplanetcraftermods.AttachAPod.cfg
- Set the variables.

Expandable Pod:
- Expands into others of the same type
- !Hold CTRL to deconstruct!

Expandable Pod - Deck:
- Expands into others of the same type
- Always keeps the floor parts.
- !Hold CTRL to deconstruct!

Stairs for Expandable Pod:
- Fits in between 2 Expandable Pod - Deck parts. (with a 1 pod difference)
- Note: Both sides need to be made up of Expandable Pods or Deck Pods for this to fit exactly.

Garage Door for Expandable Pod:
- Allows you to enter/exit a building with the Rover.
- Snaps to 4 pods, 2 on ground level, 2 above.

# Picture Frames

Tested on:
v2.203

How to setup:

After installing BepInEx and unzipping the file into your folder:
- run the game.

For additional options:
- Find BepInEx\config\Tjatja.theplanetcraftermods.PictureFrame.cfg
- Set the variables.

Capture Option:
- Default hotkey PrintScreen
- Saves a printscreen to the \images\ folder of this plugin.

Picture Frame:
- Shows Pictures from the Images folder inside of the plugin folder
size: ~2000 px width 1400 px height

XL Picture Frame:
- Shows Pictures from the Images folder inside of the plugin folder
size: ~4000 px width 2800 px height

Small Picture Frame:
- Shows Pictures from the Images folder inside of the plugin folder
size: ~1000 px width 1400 px height

Additional Option:
- Throw your own custom images into the Images folder, just make sure you don't overdo it.

# Special Thanks to
@Akarnokd for the great code examples,
@Nicki0 for helping me test and giving advice.
The Planet Crafter wiki contributors for the great guides on modding the game.



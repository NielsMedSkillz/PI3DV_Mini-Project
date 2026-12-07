![Screenshot of the map](/Pi3DPoster.png)

## Overview of the Game

The idea of the project is a "bad" version of a Paradox Interactive grand strategy game such as Crusader Kings 3. The player looks down at a 3D map of a fictional land divided into counties, duchies and kingdoms, and can move, rotate and zoom the camera freely across it. The player can click on the map to inspect the land and see who owns it, switch between map modes, and watch time pass. The project is an interactive prototype of the map and its interaction. It does not have a full gameplay loop with a goal or a way to win or lose.

[Link to demo video](https://youtu.be/ZRDkIujZNZE)

The main parts of the game are:

* Map – a 3D terrain made from a heightmap, with grass, sand and water. A hidden province ID map, where every county has its own unique colour, defines which county each point on the terrain belongs to.
* Camera – an RTS-style camera. Move with WASD or by dragging with the middle mouse button, rotate with Q/E or by holding the right mouse button, zoom with the mouse scroll wheel, and raise or lower the camera with R/F.
* Counties, duchies and kingdoms – counties belong to a duchy, and duchies belong to a kingdom. Each county also has an owner (a realm).
* Info panel – shows information about the selected county, duchy or kingdom, such as the owner, which duchies and counties it contains, and the ruler, with a 3D character portrait.
* Map modes – the map can be coloured by realm (F1), county (F2), duchy (F3) or kingdom (F4). M cycles through the modes.
* Time – the game date starts on 1/1/1066 and counts forward one day at a time. Space pauses and unpauses, and the keys 1–5 change the game speed.

Game features:

* The map is fully data-driven. New counties, duchies and kingdoms can be added without changing any code.
* Outlines and map colours are projected onto the 3D terrain with decals, so they follow hills and valleys.

## Running It

1. Download Unity 6 (6000.3.11f1 or newer)
2. Clone or download the project
3. Open the scene `Assets/Scenes/Merge.unity` and press Play
4. The game requires a computer with a mouse and keyboard

## Project Parts

### Scripts

* Country – ScriptableObject holding a country's name, map colour and ruler name. Used for both realms and kingdoms.
* Duchy – ScriptableObject holding a duchy's name, map colour and which kingdom it belongs to.
* Province – holds the data for one county: ID, name, owner, duchy, map colour and holding (castle, city or temple, with level and income).
* ProvinceDatabase – keeps the list of all counties and answers questions about them, such as which counties are in a duchy, or who holds a whole duchy or kingdom.
* ProvinceLookup – connects each colour on the province ID map to a county ID, and the other way around.
* ProvinceLookupEditor – custom Unity Inspector tool for setting up the province map by clicking on a colour in the map and giving it a county ID.
* MapClickTest – handles mouse clicks on the map. It finds the clicked county from the pixel colour under the mouse and controls selection between county, duchy and kingdom.
* ProvinceHighlighter – draws outlines around the selected area into a texture by finding its border pixels on the province map. The texture is projected onto the terrain with a decal.
* HighlightShader – a URP Shader Graph decal shader that projects the outline texture onto the terrain.
* CountryMapPainter – colours every county on the map according to the current map mode, projected onto the terrain with a decal.
* MapModeSwitcher – switches between map modes with the keyboard.
* MapLabelManager – creates name labels for counties, duchies and kingdoms in the middle of each area and places them on the terrain surface.
* InfoPanelManager – updates the UI panels with information about the selected county, duchy or kingdom.
* GameDate – keeps track of the in-game day, month and year.
* TimeManager – moves the date forward over time, and handles pausing and game speed.

## Logbook

### 14 September – Setup and research
- Set up a new Unity project with URP and created the GitHub repository.
- Imported Cinemachine.
- Researched how Crusader Kings 3 and other Paradox games handle their maps, and found that they use a province ID map, where every province has its own unique colour.

### 15 September – First prototype
- Imported and set up an RTS camera controller for panning, rotating and zooming over the map.
- Made a small test province ID map and wrote a script that finds the clicked province by reading the pixel colour under the mouse.
- Created the province data and a province database, and made the first info panel with TextMesh Pro.
- Added country data as ScriptableObjects, so provinces can have an owner.

### 16 September – 3D terrain
- Generated a heightmap and used it to build the terrain.
- Added grass and sand terrain layers and a water material.

### 17 September – New province map
- Made a new province map that fits the terrain.
- Turned the map manager, province database, camera and UI canvas into prefabs, so they can be reused across scenes.

### 23 September – Colour assignment and editor tool
- Improved how colours on the province map are matched to provinces.

### 24 November – Merging and highlight shader
- Merged my test scenes into a single scene and recovered a scene that was lost along the way.
- Made a highlight shader in Shader Graph and a script that highlights the selected province on the map.

### 26 November – Country colours
- Wrote a script that paints each province in its country's colour.
- Smoothed out the terrain.

### 30 November – Map modes, time and characters
- Added duchies as a new layer between provinces and countries.
- Made a map mode switcher, so the map can be coloured by country or by duchy.
- Made a game date and time system.
- Set up a separate camera and renderer that render a character portrait to a texture.
- Imported a guard character model with an idle animation from mixamo to use as the ruler portrait.

### 1 December – Interaction and labels
- Improved the info panel.
- Added more advanced clicking and improved the highlighting.
- Made a label manager that places province and country names on the map.

### 6 December – UI, documentation and readme
- Improved the UI to look more like the Crusader Kings 3 HUD.
- Documented the code.
- Wrote the readme.

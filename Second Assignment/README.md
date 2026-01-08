# VR Garden

Manuel Alves - 201906910,
Pedro Marcelino -
Rodrigo Esteves - 202403070

## Project Description

We developed VR Garden with a positive Virtual Reality user experience in mind.
The idea was to create a relaxing space that allows users to nurture and observe a living
garden through natural interactions.
We aimed for a customisable meaningful experience where the user can set the
environment they're playing on including the sky and the music playing. This experience
allows the user to make progress without any pressure or rush contributing to its relaxing
vibe.

## Instructions on How to Execute the Project

1. Connect your headset to your computer
2. Open unity editor with the project
3. Run the project with the headset attached
Make sure there is no XR Device Simulator Game Object in Hierarchy as it will not work

## Features Implemented

## Core Interaction Features

**Interactable Objects**
Seeds and tools can be physically grabbed and manipulated using XR Direct Interactors.
**Seed Planting System**
Different seed prefabs generate different plants when placed on soil tiles. Each plant
progresses through multiple growth stages. They grow faster if the soil they’re on is wet.
**Watering Mechanic**
The watering can emit water particles when tilted forward. A raycast from the watering point
detects soil beneath and marks it as watered.
**Soil State System**
Soil tiles respond to watering by switching to a “wet” state and speeding up plant growth.


## Environment & Atmosphere

**Dynamic Skybox System**
Users can change the skybox at runtime using a dropdown menu present in the scene.
**Ambient Sound System**
Multiple ambient soundscapes are available and selectable via a dropdown menu.
**Global Volume Control**
A slider allows users to adjust overall audio volume.

## User Interface

**Start Menu**
A start menu with intractable buttons to start the experience
**World-Space XR UI**
Dropdowns and sliders are implemented using world-space canvases and ray-based
interaction.

## Locomotion

```
- Teleportation Locomotion
- Snap Turning using the right joystick, we chose this over smooth turning due to
vertigo caused by smooth turning..
- We disabled moving in the start menu as it is not required and would potentially
cause the user to fall
```
## Audio & Feedback

```
- Spatial (animals and river) and ambient audio for immersion
- Visual feedback for successful interactions (watering, planting)
- Particle effects for water flow
```


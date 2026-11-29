# tilegame
built in Unity 6000.6.5f1
top-down 2d infinite sandbox.

## How do the fingers move?

**(W, A, S, D)** - Move</br>
or</br>
**(△,◁,▽,▷)** - Move

**Q** - Switch to editing background layer</br>
**E** - Switch to editing foreground layer

**I** - Toggle inventory menu</br>
**B** - Toggle tile selection menu

**F** - Run manual save</br>
<sub>the game will automatically save chunks as they're unloaded</sub></br>
<sub>the game will also run a save when quit</sub>

#### what da mouse buttons do?
**Primary-Click** - Place tile</br>
**Secondary-Click** - Destroy tile</br>
**Middle-Click** - Pick tile from current layer

**Mouse-Forward** - Cycle to next placeable tile.</br>
**Mouse-Backward** - Cycle to previous placeable tile.</br>

## Tile behaviours

#### dirt
dirt will convert into mud if it touches water next to it in the same layer.</br>
</br>

#### mud
mud will convert into clay if surrounded on all 4 sides by sand in the same layer.</br>
</br>

#### fire
fire can only be placed in the foreground.</br>
fire will only spread across tiles placed in the background.</br>
fire will spread across any burnable tiles (wood, plant, grass, straw, cloth, etc.) and convert them into ash.</br>
fire will also spread across clay tiles (not clay bricks) and convert them into ceramic.</br>
</br>

#### bush
bushes will occasionally spread to adjacent tiles under the following conditions:</br>
- the bush itself is placed in the foreground
- the adjacent tile has ash in the background
- the adjacent tile has an empty space in the foreground

bushes will sometimes consume the ash after spreading, converting the ash into dirt</br>
this process is net-positive on ash, you will produce more plant materials to produce ash-</br>
-than materials needed to make the consumed ash.</br>

bushes will sometimes grow a wood trunk instead of another bush.</br> 
</br>

#### grass bales
grass bales will occasionally grow grass on top of them under the following conditions:</br>
- the grass bale itself is placed in the background
- the grass bale has atleast 1 adjacent water tile
- there is empty space above the grass bale in the foreground

grass bales that are not placed next to water, or placed in the foreground-</br> 
-will instead dry, occasionally converting into straw.</br>
</br>

#### magma
magma that is placed in the background- will allow you to light a fire on top of it indefinitely.</br>
fire placed on top of magma does not spread, and will not extinguish.</br>
</br>

## Additional notes

### hey, windows defender, i hate you
this game is not signed (because that costs money)</br>
windows defender may or may not trust the executable</br>
<sub>it's not evil or planning to eat your computer, as far as i know D:</sub>

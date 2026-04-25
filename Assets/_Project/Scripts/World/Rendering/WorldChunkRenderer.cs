using Game.World.Biomes;
using Game.World.Core;
using Game.World.Resources;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.World.Rendering
{
    public class WorldChunkRenderer
    {
        private readonly Tilemap groundTilemap;
        private readonly Tilemap resourcesTilemap;

        private readonly TileBase oceanTile;
        private readonly TileBase beachTile;
        private readonly TileBase plainsTile;
        private readonly TileBase forestTile;
        private readonly TileBase jungleTile;
        private readonly TileBase desertTile;
        private readonly TileBase snowTile;
        private readonly TileBase mountainTile;

        private readonly Tile treeTile;
        private readonly Tile stoneTile;
        private readonly Tile ironTile;
        private readonly Tile foodTile;
        private readonly Tile waterTile;

        public WorldChunkRenderer(
            Tilemap groundTilemap,
            Tilemap resourcesTilemap,

            TileBase ocean,
            TileBase beach,
            TileBase plains,
            TileBase forest,
            TileBase jungle,
            TileBase desert,
            TileBase snow,
            TileBase mountain,

            Sprite treeSprite,
            Sprite stoneSprite,
            Sprite ironSprite,
            Sprite foodSprite,
            Sprite waterSprite
        )
        {
            this.groundTilemap = groundTilemap;
            this.resourcesTilemap = resourcesTilemap;

            oceanTile = ocean;
            beachTile = beach;
            plainsTile = plains;
            forestTile = forest;
            jungleTile = jungle;
            desertTile = desert;
            snowTile = snow;
            mountainTile = mountain;

            treeTile = CreateRuntimeTile(treeSprite);
            stoneTile = CreateRuntimeTile(stoneSprite);
            ironTile = CreateRuntimeTile(ironSprite);
            foodTile = CreateRuntimeTile(foodSprite);
            waterTile = CreateRuntimeTile(waterSprite);
        }

        public void RenderChunk(WorldChunk chunk)
        {
            foreach (var tile in chunk.Tiles)
            {
                Vector3Int pos = new Vector3Int(tile.X, tile.Y, 0);

                groundTilemap.SetTile(pos, GetBiomeTile(tile.Biome));
                groundTilemap.SetTileFlags(pos, TileFlags.None);
                groundTilemap.SetColor(pos, GetPheromoneDebugColor(tile));

                TileBase resourceTile = GetResourceTile(tile.ResourceType);
                resourcesTilemap.SetTile(pos, resourceTile);
            }
        }

        public void ClearChunk(WorldChunk chunk)
        {
            foreach (var tile in chunk.Tiles)
            {
                Vector3Int pos = new Vector3Int(tile.X, tile.Y, 0);

                groundTilemap.SetTile(pos, null);
                resourcesTilemap.SetTile(pos, null);
            }
        }

        private Tile CreateRuntimeTile(Sprite sprite)
        {
            if (sprite == null)
                return null;

            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.color = Color.white;
            tile.flags = TileFlags.None;

            return tile;
        }

        private TileBase GetBiomeTile(BiomeType biome)
        {
            return biome switch
            {
                BiomeType.Ocean => oceanTile,
                BiomeType.Beach => beachTile,
                BiomeType.Plains => plainsTile,
                BiomeType.Forest => forestTile,
                BiomeType.Jungle => jungleTile,
                BiomeType.Desert => desertTile,
                BiomeType.Snow => snowTile,
                BiomeType.Mountain => mountainTile,
                _ => plainsTile
            };
        }

        private TileBase GetResourceTile(WorldResourceType resource)
        {
            return resource switch
            {
                WorldResourceType.Tree => treeTile,
                WorldResourceType.Stone => stoneTile,
                WorldResourceType.Iron => ironTile,
                WorldResourceType.Food => foodTile,
                WorldResourceType.Water => waterTile,
                _ => null
            };
        }

        private Color GetPheromoneDebugColor(WorldTile tile)
        {
            float food = Mathf.Clamp01(tile.FoodPheromone / 100f);
            float home = Mathf.Clamp01(tile.HomePheromone / 100f);

            if (food <= 0f && home <= 0f)
                return Color.white;

            Color foodColor = Color.Lerp(Color.white, Color.yellow, food);
            Color homeColor = Color.Lerp(Color.white, Color.cyan, home);

            return Color.Lerp(foodColor, homeColor, home);
        }

    }
}
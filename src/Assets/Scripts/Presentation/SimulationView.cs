using UnityEngine;
using AlcheBoom.Contracts;

namespace AlcheBoom.Presentation
{
    public class SimulationView : MonoBehaviour
    {
        private ISimulation _sim;
        [SerializeField] private float _cellSize = 1.0f;
        [SerializeField] private Vector3 _originOffset = new Vector3(-7f, -6f, 0f);

        // Procedural Sprite Cache
        private Sprite _floorSprite;
        private Sprite _hardBlockSprite;
        private Sprite _softBlockSprite;
        private Sprite _oilSprite;
        private Sprite _waterSprite;
        private Sprite _iceSprite;
        private Sprite _fireSprite;
        private Sprite _smokeSprite;
        private Sprite _bombSprite;
        private Sprite _ignisSprite;
        private Sprite _zephyrSprite;
        private Sprite _shieldSprite;

        // Visual Instances
        private SpriteRenderer[,] _baseRenderers;
        private SpriteRenderer[,] _overlayRenderers;
        private SpriteRenderer[] _bombRenderers;
        private GameObject[] _actorObjects;
        private SpriteRenderer[] _actorRenderers;
        private SpriteRenderer[] _shieldRenderers;

        public void Bind(ISimulation simulation)
        {
            _sim = simulation;
            GenerateProceduralSprites();
            CreateSceneVisuals();
        }

        private void GenerateProceduralSprites()
        {
            _floorSprite = CreateTileSprite("Floor", new Color(0.12f, 0.13f, 0.18f), new Color(0.18f, 0.20f, 0.26f), BorderType.InwardBorder);
            _hardBlockSprite = CreateTileSprite("HardBlock", new Color(0.25f, 0.28f, 0.35f), new Color(0.40f, 0.45f, 0.55f), BorderType.BevelBlock);
            _softBlockSprite = CreateTileSprite("SoftBlock", new Color(0.65f, 0.42f, 0.20f), new Color(0.85f, 0.60f, 0.30f), BorderType.CrateCross);

            _oilSprite = CreateCircleSprite("Oil", new Color(0.20f, 0.10f, 0.30f, 0.85f), new Color(0.35f, 0.15f, 0.45f, 0.95f));
            _waterSprite = CreateCircleSprite("Water", new Color(0.10f, 0.50f, 0.90f, 0.75f), new Color(0.30f, 0.70f, 1.0f, 0.90f));
            _iceSprite = CreateTileSprite("Ice", new Color(0.65f, 0.85f, 0.95f, 0.80f), new Color(0.90f, 0.98f, 1.0f, 0.95f), BorderType.DiamondFrost);

            _fireSprite = CreateCircleSprite("Fire", new Color(1.0f, 0.25f, 0.05f, 0.95f), new Color(1.0f, 0.90f, 0.20f, 1.0f));
            _smokeSprite = CreateCircleSprite("Smoke", new Color(0.15f, 0.15f, 0.18f, 0.70f), new Color(0.25f, 0.25f, 0.30f, 0.80f));
            _bombSprite = CreateBombSprite();

            _ignisSprite = CreateCharacterSprite("Ignis", new Color(0.95f, 0.25f, 0.20f), new Color(1.0f, 0.80f, 0.20f));
            _zephyrSprite = CreateCharacterSprite("Zephyr", new Color(0.15f, 0.80f, 0.60f), new Color(0.70f, 1.0f, 0.90f));
            _shieldSprite = CreateCircleRingSprite("Shield", new Color(1.0f, 0.85f, 0.20f, 0.90f));
        }

        private void CreateSceneVisuals()
        {
            var gridRoot = new GameObject("[GridRoot]");
            gridRoot.transform.SetParent(transform);

            _baseRenderers = new SpriteRenderer[GameConstants.GridWidth, GameConstants.GridHeight];
            _overlayRenderers = new SpriteRenderer[GameConstants.GridWidth, GameConstants.GridHeight];

            for (int y = 0; y < GameConstants.GridHeight; y++)
            {
                for (int x = 0; x < GameConstants.GridWidth; x++)
                {
                    Vector3 worldPos = CellToWorld(x, y);

                    // Base Floor
                    var baseGo = new GameObject($"Cell_{x}_{y}_Base");
                    baseGo.transform.SetParent(gridRoot.transform);
                    baseGo.transform.position = worldPos;
                    var baseSr = baseGo.AddComponent<SpriteRenderer>();
                    baseSr.sprite = _floorSprite;
                    baseSr.sortingOrder = 0;
                    _baseRenderers[x, y] = baseSr;

                    // Overlay (Wall / Crate / Element / Fire / Smoke)
                    var overlayGo = new GameObject($"Cell_{x}_{y}_Overlay");
                    overlayGo.transform.SetParent(gridRoot.transform);
                    overlayGo.transform.position = worldPos;
                    var overlaySr = overlayGo.AddComponent<SpriteRenderer>();
                    overlaySr.sortingOrder = 1;
                    _overlayRenderers[x, y] = overlaySr;
                }
            }

            // Bomb Pool
            var bombRoot = new GameObject("[BombRoot]");
            bombRoot.transform.SetParent(transform);
            _bombRenderers = new SpriteRenderer[_sim.MaxBombs];
            for (int i = 0; i < _sim.MaxBombs; i++)
            {
                var bombGo = new GameObject($"Bomb_{i}");
                bombGo.transform.SetParent(bombRoot.transform);
                var sr = bombGo.AddComponent<SpriteRenderer>();
                sr.sprite = _bombSprite;
                sr.sortingOrder = 5;
                sr.enabled = false;
                _bombRenderers[i] = sr;
            }

            // Actors
            var actorRoot = new GameObject("[ActorRoot]");
            actorRoot.transform.SetParent(transform);
            _actorObjects = new GameObject[4];
            _actorRenderers = new SpriteRenderer[4];
            _shieldRenderers = new SpriteRenderer[4];

            for (int i = 0; i < 4; i++)
            {
                ref readonly var actor = ref _sim.GetActor(i);
                var actorGo = new GameObject($"Actor_{i}");
                actorGo.transform.SetParent(actorRoot.transform);
                actorGo.transform.position = CellToWorld(actor.Coord.X, actor.Coord.Y);

                var sr = actorGo.AddComponent<SpriteRenderer>();
                sr.sprite = (i == 0) ? _ignisSprite : _zephyrSprite;
                sr.sortingOrder = 10;

                // Child Shield
                var shieldGo = new GameObject("Shield");
                shieldGo.transform.SetParent(actorGo.transform);
                shieldGo.transform.localPosition = Vector3.zero;
                var shieldSr = shieldGo.AddComponent<SpriteRenderer>();
                shieldSr.sprite = _shieldSprite;
                shieldSr.sortingOrder = 11;
                shieldSr.enabled = false;

                _actorObjects[i] = actorGo;
                _actorRenderers[i] = sr;
                _shieldRenderers[i] = shieldSr;

                actorGo.SetActive(actor.Kind != ActorKind.None);
            }
        }

        private void Update()
        {
            if (_sim == null || _baseRenderers == null) return;

            // 1. Sync Grid Cells
            for (int y = 0; y < GameConstants.GridHeight; y++)
            {
                for (int x = 0; x < GameConstants.GridWidth; x++)
                {
                    ref readonly var tile = ref _sim.GetTile(x, y);
                    var overlay = _overlayRenderers[x, y];

                    if (tile.IsOnFire)
                    {
                        overlay.sprite = _fireSprite;
                        overlay.enabled = true;
                        float pulse = 0.9f + 0.2f * Mathf.Sin(Time.time * 25f + (x + y));
                        overlay.transform.localScale = Vector3.one * pulse;
                    }
                    else if (tile.Kind == TileKind.HardBlock)
                    {
                        overlay.sprite = _hardBlockSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else if (tile.Kind == TileKind.SoftBlock)
                    {
                        overlay.sprite = _softBlockSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else if (tile.IsIceFloor)
                    {
                        overlay.sprite = _iceSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else if (tile.Element == ElementKind.Water)
                    {
                        overlay.sprite = _waterSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else if (tile.Element == ElementKind.Oil)
                    {
                        overlay.sprite = _oilSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else if (tile.IsCoveredInSmoke)
                    {
                        overlay.sprite = _smokeSprite;
                        overlay.transform.localScale = Vector3.one;
                        overlay.enabled = true;
                    }
                    else
                    {
                        overlay.enabled = false;
                    }
                }
            }

            // 2. Sync Bombs
            for (int i = 0; i < _sim.MaxBombs; i++)
            {
                ref readonly var bomb = ref _sim.GetBomb(i);
                var sr = _bombRenderers[i];

                if (bomb.IsActive)
                {
                    sr.enabled = true;
                    sr.transform.position = CellToWorld(bomb.Coord.X, bomb.Coord.Y);
                    // Pulsing fuse animation
                    float pulse = 0.9f + 0.15f * Mathf.PingPong(Time.time * 8f, 1f);
                    sr.transform.localScale = Vector3.one * pulse;
                }
                else
                {
                    sr.enabled = false;
                }
            }

            // 3. Sync Actors with smooth interpolation
            for (int i = 0; i < 4; i++)
            {
                ref readonly var actor = ref _sim.GetActor(i);
                var actorGo = _actorObjects[i];

                if (actor.Kind != ActorKind.None && actor.IsAlive)
                {
                    actorGo.SetActive(true);
                    Vector3 targetPos = CellToWorld(actor.Coord.X, actor.Coord.Y);
                    actorGo.transform.position = Vector3.Lerp(actorGo.transform.position, targetPos, Time.deltaTime * 24f);

                    _shieldRenderers[i].enabled = actor.HasAegisShield;
                }
                else
                {
                    actorGo.SetActive(false);
                }
            }
        }

        public Vector3 CellToWorld(int x, int y)
        {
            return _originOffset + new Vector3(x * _cellSize, y * _cellSize, 0);
        }

        #region Procedural Pixel Art Sprite Generators

        private enum BorderType { InwardBorder, BevelBlock, CrateCross, DiamondFrost }

        private Sprite CreateTileSprite(string name, Color baseCol, Color accentCol, BorderType border)
        {
            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                name = name
            };

            var colors = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color col = baseCol;

                    switch (border)
                    {
                        case BorderType.InwardBorder:
                            if (x == 0 || x == size - 1 || y == 0 || y == size - 1)
                                col = accentCol;
                            break;

                        case BorderType.BevelBlock:
                            if (x <= 2 || y >= size - 3) col = accentCol; // Highlight top-left
                            else if (x >= size - 3 || y <= 2) col = baseCol * 0.7f; // Shadow bottom-right
                            // Rivet dots in 4 corners
                            if ((x == 4 || x == size - 5) && (y == 4 || y == size - 5)) col = Color.white;
                            break;

                        case BorderType.CrateCross:
                            if (x <= 1 || x >= size - 2 || y <= 1 || y >= size - 2)
                                col = baseCol * 0.75f; // Crate frame
                            else if (Mathf.Abs(x - y) <= 1 || Mathf.Abs((size - 1 - x) - y) <= 1)
                                col = accentCol; // X bracing
                            break;

                        case BorderType.DiamondFrost:
                            int d = Mathf.Abs(x - 16) + Mathf.Abs(y - 16);
                            if (d % 6 == 0 || x == 0 || x == size - 1 || y == 0 || y == size - 1)
                                col = accentCol;
                            break;
                    }

                    colors[y * size + x] = col;
                }
            }

            tex.SetPixels(colors);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        private Sprite CreateCircleSprite(string name, Color mainCol, Color innerCol)
        {
            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                name = name
            };

            var colors = new Color[size * size];
            float radius = size * 0.45f;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    if (dist <= radius)
                    {
                        float t = dist / radius;
                        colors[y * size + x] = Color.Lerp(innerCol, mainCol, t);
                    }
                    else
                    {
                        colors[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(colors);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        private Sprite CreateCircleRingSprite(string name, Color ringCol)
        {
            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                name = name
            };

            var colors = new Color[size * size];
            float outerR = size * 0.48f;
            float innerR = size * 0.38f;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    if (dist >= innerR && dist <= outerR)
                    {
                        colors[y * size + x] = ringCol;
                    }
                    else
                    {
                        colors[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(colors);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        private Sprite CreateBombSprite()
        {
            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                name = "Bomb"
            };

            var colors = new Color[size * size];
            Vector2 center = new Vector2(16, 14);
            float radius = 10f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist <= radius)
                    {
                        // Specular shine at top-left
                        if (x >= 12 && x <= 14 && y >= 17 && y <= 19)
                            colors[y * size + x] = Color.white;
                        else
                            colors[y * size + x] = new Color(0.12f, 0.12f, 0.14f, 1f);
                    }
                    // Cap and Wick
                    else if (x >= 14 && x <= 17 && y >= 24 && y <= 26)
                    {
                        colors[y * size + x] = new Color(0.8f, 0.65f, 0.2f, 1f); // Brass cap
                    }
                    else if (x >= 17 && x <= 20 && y >= 27 && y <= 29)
                    {
                        colors[y * size + x] = new Color(1.0f, 0.5f, 0.1f, 1f); // Burning spark
                    }
                    else
                    {
                        colors[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(colors);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        private Sprite CreateCharacterSprite(string name, Color bodyCol, Color crestCol)
        {
            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                name = name
            };

            var colors = new Color[size * size];
            Vector2 center = new Vector2(16, 16);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    // Body circle
                    if (dist <= 11f)
                    {
                        // Crest / Helmet visor at top
                        if (y >= 20 && y <= 25 && Mathf.Abs(x - 16) <= 4)
                        {
                            colors[y * size + x] = crestCol;
                        }
                        // Visor / Eyes
                        else if (y >= 14 && y <= 17 && (x == 13 || x == 19))
                        {
                            colors[y * size + x] = Color.white;
                        }
                        else
                        {
                            colors[y * size + x] = bodyCol;
                        }
                    }
                    else
                    {
                        colors[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(colors);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        #endregion
    }
}

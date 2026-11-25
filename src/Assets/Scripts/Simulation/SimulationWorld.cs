using System;
using AlcheBoom.Contracts;

namespace AlcheBoom.Simulation
{
    public sealed class SimulationWorld : ISimulation
    {
        private readonly int _width;
        private readonly int _height;
        private uint _currentTick;

        // Fixed-size pre-allocated state arrays (Zero-GC)
        private readonly TileState[] _grid;
        private readonly ActorState[] _actors;
        private readonly BombState[] _bombs;
        private readonly InputFrame[] _inputs;

        // Pre-allocated BFS buffers for explosion resolution
        private readonly CellCoord[] _bfsQueue;
        private readonly bool[] _bfsVisited;

        private bool _isGameOver;
        private int _winnerActorId = -1;

        public uint CurrentTick => _currentTick;

        public SimulationWorld(int width = GameConstants.GridWidth, int height = GameConstants.GridHeight)
        {
            _width = width;
            _height = height;
            int totalCells = width * height;

            _grid = new TileState[totalCells];
            _actors = new ActorState[4];
            _bombs = new BombState[32];
            _inputs = new InputFrame[4];

            _bfsQueue = new CellCoord[totalCells];
            _bfsVisited = new bool[totalCells];

            InitializeDefaultMap();
        }

        public void InitializeMap(int width, int height)
        {
            InitializeDefaultMap();
        }

        private void InitializeDefaultMap()
        {
            _currentTick = 0;
            _isGameOver = false;
            _winnerActorId = -1;

            // Initialize Grid (Classic Bomberman symmetry)
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    int idx = CoordToIndex(x, y);
                    _grid[idx] = default;

                    // Border hard walls
                    if (x == 0 || x == _width - 1 || y == 0 || y == _height - 1)
                    {
                        _grid[idx].Kind = TileKind.HardBlock;
                    }
                    // Pillar hard walls (alternating every 2 cells)
                    else if (x % 2 == 0 && y % 2 == 0)
                    {
                        _grid[idx].Kind = TileKind.HardBlock;
                    }
                    // Corner safe zones for spawns
                    else if (IsSpawnSafeArea(x, y))
                    {
                        _grid[idx].Kind = TileKind.Empty;
                    }
                    else
                    {
                        // Fill soft destructible blocks with deterministic pattern
                        _grid[idx].Kind = ((x + y) % 3 == 0) ? TileKind.SoftBlock : TileKind.Empty;
                    }
                }
            }

            // Sample elemental hazard zones
            SetHazard(3, 3, ElementKind.Oil);
            SetHazard(_width - 4, _height - 4, ElementKind.Oil);
            SetHazard(7, 5, ElementKind.Water);
            SetHazard(7, 7, ElementKind.Water);
            SetHazard(5, 6, ElementKind.Ice);
            SetHazard(9, 6, ElementKind.Ice);

            // Initialize Actors (P1 and P2 baseline)
            SetupActor(0, ActorKind.Player1, CharacterClass.Ignis, new CellCoord(1, 1));
            SetupActor(1, ActorKind.Player2, CharacterClass.Zephyr, new CellCoord(_width - 2, _height - 2));

            // Clear bombs
            for (int i = 0; i < _bombs.Length; i++)
            {
                _bombs[i] = default;
            }
        }

        private void SetHazard(int x, int y, ElementKind element)
        {
            if (x >= 0 && x < _width && y >= 0 && y < _height)
            {
                int idx = CoordToIndex(x, y);
                _grid[idx].Kind = TileKind.HazardPuddle;
                _grid[idx].Element = element;
                _grid[idx].ElementDurationTicks = (element == ElementKind.Ice) ? GameConstants.IceDurationTicks : 3600;
            }
        }

        private bool IsSpawnSafeArea(int x, int y)
        {
            // P1 corner (1,1), P2 corner (W-2, H-2), P3 (1, H-2), P4 (W-2, 1)
            return (x <= 2 && y <= 2) ||
                   (x >= _width - 3 && y >= _height - 3) ||
                   (x <= 2 && y >= _height - 3) ||
                   (x >= _width - 3 && y <= 2);
        }

        private void SetupActor(int slot, ActorKind kind, CharacterClass cls, CellCoord coord)
        {
            _actors[slot] = new ActorState
            {
                Id = slot,
                Kind = kind,
                Class = cls,
                Coord = coord,
                Facing = Direction.Down,
                HP = GameConstants.BaselineHP,
                MaxHP = GameConstants.BaselineMaxHP,
                MoveSubTicks = GameConstants.BaselineMoveSubTicks,
                MoveProgressTicks = 0,
                BombCapacity = GameConstants.BaselineBombCapacity,
                ActiveBombs = 0,
                BlastRange = GameConstants.BaselineBlastRange,
                SkillCooldownTicks = 0,
                MaxSkillCooldownTicks = cls switch
                {
                    CharacterClass.Ignis => GameConstants.IgnisCooldownTicks,
                    CharacterClass.Zephyr => GameConstants.ZephyrCooldownTicks,
                    CharacterClass.Terra => GameConstants.TerraCooldownTicks,
                    CharacterClass.Aqua => GameConstants.AquaCooldownTicks,
                    _ => 20 * 60
                },
                IsAlive = true
            };
        }

        public void SetInput(int actorId, in InputFrame input)
        {
            if (actorId >= 0 && actorId < _inputs.Length)
            {
                _inputs[actorId] = input;
            }
        }

        public int MaxBombs => _bombs.Length;

        public ref readonly BombState GetBomb(int index)
        {
            return ref _bombs[index];
        }

        public ref readonly TileState GetTile(int x, int y)
        {
            int idx = CoordToIndex(x, y);
            return ref _grid[idx];
        }

        public ref readonly ActorState GetActor(int actorId)
        {
            return ref _actors[actorId];
        }

        public SimulationSnapshot CaptureSnapshot()
        {
            int aliveCount = 0;
            for (int i = 0; i < _actors.Length; i++)
            {
                if (_actors[i].IsAlive) aliveCount++;
            }

            int activeBombs = 0;
            for (int i = 0; i < _bombs.Length; i++)
            {
                if (_bombs[i].IsActive) activeBombs++;
            }

            return new SimulationSnapshot
            {
                Tick = _currentTick,
                ActiveActorCount = aliveCount,
                ActiveBombCount = activeBombs,
                IsGameOver = _isGameOver,
                WinnerActorId = _winnerActorId
            };
        }

        public void Step()
        {
            if (_isGameOver) return;
            _currentTick++;

            // Step 1: Input Ingestion & Actions (Plant Bombs, Belt items, Skills)
            ProcessInputs();

            // Step 2: Cooldown & Buff Decay
            DecayBuffsAndCooldowns();

            // Step 3: Environmental Hazards Decay
            DecayHazards();

            // Step 4: Movement & Physics (Ice slide & regular movement)
            ProcessMovement();

            // Step 5: Bomb Fuse Countdown
            ProcessBombFuses();

            // Step 6: Bomb Detonation, Chain BFS & Elemental Reactions
            ProcessDetonations();

            // Step 7: Item Pickup
            ProcessItemPickups();

            // Step 8: Victory & Defeat Check
            EvaluateVictoryCondition();
        }

        private void ProcessInputs()
        {
            for (int i = 0; i < _actors.Length; i++)
            {
                if (!_actors[i].IsAlive) continue;
                var input = _inputs[i];

                // Bomb Planting
                if (input.PlantBomb && _actors[i].ActiveBombs < _actors[i].BombCapacity)
                {
                    TryPlantBomb(i, _actors[i].Coord);
                }

                // Skill Execution
                if (input.UseSkill && _actors[i].CanUseSkill)
                {
                    ExecuteSkill(ref _actors[i]);
                }
            }
        }

        private void TryPlantBomb(int ownerId, CellCoord coord)
        {
            for (int i = 0; i < _bombs.Length; i++)
            {
                if (!_bombs[i].IsActive)
                {
                    _bombs[i] = new BombState
                    {
                        Id = i + 1,
                        OwnerId = ownerId,
                        Coord = coord,
                        FuseTicks = GameConstants.DefaultFuseTicks,
                        BlastRange = _actors[ownerId].BlastRange,
                        PrimedElement = ElementKind.None,
                        IsActive = true
                    };
                    _actors[ownerId].ActiveBombs++;
                    break;
                }
            }
        }

        private void ExecuteSkill(ref ActorState actor)
        {
            actor.SkillCooldownTicks = actor.MaxSkillCooldownTicks;

            switch (actor.Class)
            {
                case CharacterClass.Ignis:
                    // Ash Siphon is passive; Active: Ignite immediate line or puddle
                    break;
                case CharacterClass.Zephyr:
                    // Wind dash: dash forward 2 cells if clear
                    var targetCoord = actor.Coord.Step(actor.Facing).Step(actor.Facing);
                    if (IsCellPassable(targetCoord)) actor.Coord = targetCoord;
                    break;
                case CharacterClass.Terra:
                    // Aegis stone skin: Grant Aegis shield for 3 seconds
                    actor.AegisShieldTicks = GameConstants.AegisDurationTicks;
                    break;
                case CharacterClass.Aqua:
                    // Purifying Tide: Cleanse puddles around 2 cells
                    CleanseArea(actor.Coord, 2);
                    break;
            }
        }

        private void DecayBuffsAndCooldowns()
        {
            for (int i = 0; i < _actors.Length; i++)
            {
                if (!_actors[i].IsAlive) continue;

                if (_actors[i].SkillCooldownTicks > 0) _actors[i].SkillCooldownTicks--;
                if (_actors[i].AegisShieldTicks > 0) _actors[i].AegisShieldTicks--;
                if (_actors[i].StunTicks > 0) _actors[i].StunTicks--;
            }
        }

        private void DecayHazards()
        {
            for (int i = 0; i < _grid.Length; i++)
            {
                if (_grid[i].ElementDurationTicks > 0)
                {
                    _grid[i].ElementDurationTicks--;
                    if (_grid[i].ElementDurationTicks <= 0)
                    {
                        _grid[i].Element = ElementKind.None;
                        if (_grid[i].Kind == TileKind.HazardPuddle) _grid[i].Kind = TileKind.Empty;
                    }
                }

                if (_grid[i].SmokeTicks > 0)
                {
                    _grid[i].SmokeTicks--;
                }

                if (_grid[i].FireTicks > 0)
                {
                    _grid[i].FireTicks--;
                }
            }
        }

        private void ProcessMovement()
        {
            for (int i = 0; i < _actors.Length; i++)
            {
                if (!_actors[i].IsAlive || _actors[i].IsStunned) continue;

                ref var actor = ref _actors[i];
                var input = _inputs[i];

                // Handle Ice slide physics
                if (actor.IsSliding)
                {
                    actor.SlideProgressTicks++;
                    if (actor.SlideProgressTicks >= GameConstants.IceSlideSubTicks)
                    {
                        actor.SlideProgressTicks = 0;
                        var nextCoord = actor.Coord.Step(actor.SlideDirection);
                        if (IsCellPassable(nextCoord))
                        {
                            actor.Coord = nextCoord;
                            int tileIdx = CoordToIndex(nextCoord.X, nextCoord.Y);
                            if (!_grid[tileIdx].IsIceFloor)
                            {
                                actor.IsSliding = false; // Left the ice floor
                            }
                        }
                        else
                        {
                            actor.IsSliding = false; // Hit wall or obstacle
                        }
                    }
                    continue;
                }

                // Regular movement
                if (input.MoveDirection != Direction.None)
                {
                    actor.Facing = input.MoveDirection;
                    actor.MoveProgressTicks++;

                    if (actor.MoveProgressTicks >= actor.MoveSubTicks)
                    {
                        actor.MoveProgressTicks = 0;
                        var target = actor.Coord.Step(input.MoveDirection);

                        if (IsCellPassable(target))
                        {
                            actor.Coord = target;
                            int tileIdx = CoordToIndex(target.X, target.Y);

                            // Enter Ice floor triggers frictionless slide
                            if (_grid[tileIdx].IsIceFloor)
                            {
                                actor.IsSliding = true;
                                actor.SlideDirection = input.MoveDirection;
                                actor.SlideProgressTicks = 0;
                            }
                        }
                    }
                }
                else
                {
                    actor.MoveProgressTicks = 0;
                }
            }
        }

        private void ProcessBombFuses()
        {
            for (int i = 0; i < _bombs.Length; i++)
            {
                if (!_bombs[i].IsActive) continue;

                // Overload reaction: if bomb is on water electrified tile, cut fuse
                int tileIdx = CoordToIndex(_bombs[i].Coord.X, _bombs[i].Coord.Y);
                if (_grid[tileIdx].Element == ElementKind.Electric)
                {
                    _bombs[i].FuseTicks = Math.Min(_bombs[i].FuseTicks, 10);
                }

                _bombs[i].FuseTicks--;
            }
        }

        private void ProcessDetonations()
        {
            for (int i = 0; i < _bombs.Length; i++)
            {
                if (_bombs[i].IsDetonating)
                {
                    DetonateBomb(i);
                }
            }
        }

        private void DetonateBomb(int bombIdx)
        {
            var bomb = _bombs[bombIdx];
            _bombs[bombIdx].IsActive = false;
            if (bomb.OwnerId >= 0 && bomb.OwnerId < _actors.Length)
            {
                _actors[bomb.OwnerId].ActiveBombs--;
            }

            // Explosion propagates in 4 cardinal directions
            SpreadExplosion(bomb.Coord, bomb.BlastRange, bomb.OwnerId);
        }

        private void SpreadExplosion(CellCoord origin, int range, int ownerId)
        {
            DamageCell(origin, ownerId);

            Span<Direction> dirs = stackalloc Direction[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
            for (int d = 0; d < dirs.Length; d++)
            {
                var dir = dirs[d];
                var curr = origin;

                for (int step = 1; step <= range; step++)
                {
                    curr = curr.Step(dir);
                    if (!curr.InBounds(_width, _height)) break;

                    int idx = CoordToIndex(curr.X, curr.Y);

                    // Hard wall stops blast immediately
                    if (_grid[idx].Kind == TileKind.HardBlock) break;

                    // Soft wall breaks, triggers Ash Siphon refund, drops items, and stops beam
                    if (_grid[idx].Kind == TileKind.SoftBlock)
                    {
                        _grid[idx].Kind = TileKind.Empty;
                        if (ownerId >= 0 && _actors[ownerId].SkillCooldownTicks > 0)
                        {
                            // Ash Siphon: Refund 1.0s (60 ticks) per crate
                            _actors[ownerId].SkillCooldownTicks = Math.Max(0, _actors[ownerId].SkillCooldownTicks - GameConstants.AshSiphonRefundTicks);
                        }
                        break;
                    }

                    // Elemental reactions
                    HandleElementalReactions(idx);

                    // Damage actors in cell
                    DamageCell(curr, ownerId);
                }
            }
        }

        private void HandleElementalReactions(int idx)
        {
            // Ice + Explosion -> Shatter
            if (_grid[idx].IsIceFloor)
            {
                _grid[idx].Element = ElementKind.Water; // Melts back to water
                _grid[idx].ElementDurationTicks = 300;
            }
            // Oil + Fire/Explosion -> Ignite & Smoke
            else if (_grid[idx].Element == ElementKind.Oil)
            {
                _grid[idx].Element = ElementKind.None;
                _grid[idx].SmokeTicks = GameConstants.SmokeDurationTicks; // Leaves smokescreen
            }
        }

        private void DamageCell(CellCoord coord, int attackerId)
        {
            if (coord.InBounds(_width, _height))
            {
                int cellIdx = CoordToIndex(coord.X, coord.Y);
                _grid[cellIdx].FireTicks = 18;
            }

            for (int i = 0; i < _actors.Length; i++)
            {
                if (!_actors[i].IsAlive) continue;
                if (_actors[i].Coord == coord)
                {
                    if (_actors[i].HasAegisShield)
                    {
                        _actors[i].AegisShieldTicks = 0; // Shield absorbs hit
                    }
                    else
                    {
                        _actors[i].HP--;
                        if (_actors[i].HP <= 0)
                        {
                            _actors[i].IsAlive = false;
                        }
                    }
                }
            }
        }

        private void CleanseArea(CellCoord center, int radius)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int x = center.X + dx;
                    int y = center.Y + dy;
                    if (x >= 0 && x < _width && y >= 0 && y < _height)
                    {
                        int idx = CoordToIndex(x, y);
                        _grid[idx].Element = ElementKind.None;
                        _grid[idx].SmokeTicks = 0;
                        if (_grid[idx].Kind == TileKind.HazardPuddle) _grid[idx].Kind = TileKind.Empty;
                    }
                }
            }
        }

        private void ProcessItemPickups()
        {
            for (int i = 0; i < _actors.Length; i++)
            {
                if (!_actors[i].IsAlive) continue;
                int idx = CoordToIndex(_actors[i].Coord.X, _actors[i].Coord.Y);

                if (_grid[idx].ContainedItem != ItemKind.None)
                {
                    ApplyItem(ref _actors[i], _grid[idx].ContainedItem);
                    _grid[idx].ContainedItem = ItemKind.None;
                }
            }
        }

        private void ApplyItem(ref ActorState actor, ItemKind item)
        {
            switch (item)
            {
                case ItemKind.SpeedBoots:
                    actor.MoveSubTicks = Math.Max(8, actor.MoveSubTicks - 2);
                    break;
                case ItemKind.BombUp:
                    actor.BombCapacity = Math.Min(GameConstants.MaxBombCapacity, actor.BombCapacity + 1);
                    break;
                case ItemKind.FireUp:
                    actor.BlastRange = Math.Min(GameConstants.MaxBlastRange, actor.BlastRange + 1);
                    break;
                case ItemKind.AlchemicalCrystal:
                    actor.CrystalsCollected++;
                    break;
                case ItemKind.AegisElixir:
                case ItemKind.SmokePotion:
                case ItemKind.ConductiveElectrolyte:
                case ItemKind.QuickFreezeCatalyst:
                    // Insert into empty belt slot
                    if (actor.BeltSlot0 == ItemKind.None) actor.BeltSlot0 = item;
                    else if (actor.BeltSlot1 == ItemKind.None) actor.BeltSlot1 = item;
                    else if (actor.BeltSlot2 == ItemKind.None) actor.BeltSlot2 = item;
                    break;
            }
        }

        private void EvaluateVictoryCondition()
        {
            int aliveCount = 0;
            int lastAliveId = -1;

            for (int i = 0; i < _actors.Length; i++)
            {
                if (_actors[i].IsAlive && _actors[i].Kind != ActorKind.None)
                {
                    aliveCount++;
                    lastAliveId = i;
                }
            }

            if (aliveCount <= 1)
            {
                _isGameOver = true;
                _winnerActorId = (aliveCount == 1) ? lastAliveId : 0; // 0 for draw
            }
        }

        public bool IsCellPassable(CellCoord coord)
        {
            if (!coord.InBounds(_width, _height)) return false;
            int idx = CoordToIndex(coord.X, coord.Y);
            if (!_grid[idx].IsPassable) return false;

            // Check if active bomb blocks passage
            for (int i = 0; i < _bombs.Length; i++)
            {
                if (_bombs[i].IsActive && _bombs[i].Coord == coord) return false;
            }

            return true;
        }

        private int CoordToIndex(int x, int y) => y * _width + x;
    }
}


public class GameSession
{
	public PlayerRegistry Players { get; } = new();
	public List<Projectile> Projectiles { get; } = new();
	public Dictionary<int, Squad> Teams { get; } = new();

	public Maze Maze { get; }
	public MazeGrid Grid { get; }
	public TankCheckpoints Checkpoints { get; } = new();

	private int _nextPlayerId = 0;

	private readonly List<Box> _boxes = new();
	private readonly BoxFactory _boxFactory = new();
	private readonly object _boxLock = new();
	private readonly object _updateLock = new();
	private readonly HealingZone _healingZone;
	private readonly DamagingZone _damagingZone;
	private readonly SpeedZone _speedZone;
	private readonly IProjectileHandler _projectileChain;
	private readonly IEnumerator<Position> _spawnPoints;

	private const int MaxBoxes = 2;

	public GameSession()
	{
		Maze = MazeDirector.Classic(new MazeBuilder()).Build();
		Grid = new MazeGrid(Maze);
		_spawnPoints = new SpawnPoints(Grid).GetEnumerator();
		_healingZone = new HealingZone(Maze);
		_damagingZone = new DamagingZone(Maze);
		_speedZone = new SpeedZone(Maze);

		ProjectileHandler expired =
			new ExpiredProjectileHandler();

		ProjectileHandler hitBeforeMove =
			new TankCollisionHandler();

		ProjectileHandler move =
			new MoveProjectileHandler();

		ProjectileHandler wallCollision =
			new WallCollisionHandler();

		ProjectileHandler hitAfterMove =
			new TankCollisionHandler();

		expired
			.SetNext(hitBeforeMove)
			.SetNext(move)
			.SetNext(wallCollision)
			.SetNext(hitAfterMove);

		_projectileChain = expired;
	}

	public List<Box> Boxes
	{
		get
		{
			lock (_boxLock)
				return _boxes.ToList();
		}
	}

	public Player AddPlayer(string name, ITankFactory factory)
	{
		Tank tank = factory.CreateTank();
		Weapon weapon = factory.CreateWeapon();
		TankAppearance appearance = factory.CreateAppearance();

		tank.EquipWeapon(weapon);
		tank.SetAppearance(appearance);

		// tank.EquipWeapon(new DamageDecorator(tank.Weapon));
		// tank.EquipWeapon(new SpeedDecorator(tank.Weapon));
		// tank.EquipWeapon(new PiercingDecorator(tank.Weapon));

		Player player = new Player(_nextPlayerId++, name, tank);

		lock (_updateLock)
		{
			Position spawn = NextSpawnPoint();
			player.Tank.PlaceOnTile(spawn.X, spawn.Y);

			Players.Add(player);
		}

		Checkpoints.Save(player, "Spawn");

		lock (_boxLock)
		{
			foreach (Box box in _boxes)
				player.AddMoveObserver(box);
		}

		return player;
	}

	private Position NextSpawnPoint()
	{
		if (!_spawnPoints.MoveNext())
		{
			_spawnPoints.Reset();
			_spawnPoints.MoveNext();
		}

		return _spawnPoints.Current;
	}

	public Player? GetPlayer(int id)
	{
		return Players.Find(id);
	}

	public Player? FindNearestEnemy(int ownerId, Position from)
	{
		Dictionary<(int X, int Y), int> distances =
			PathFinder.Distances(Maze, from);

		return Players
			.Where(p =>
				p.ID != ownerId &&
				p.Tank.IsAlive &&
				distances.ContainsKey((p.X, p.Y)))
			.OrderBy(p => distances[(p.X, p.Y)])
			.FirstOrDefault();
	}

	public Box? SpawnBox()
	{
		lock (_boxLock)
		{
			if (_boxes.Count >= MaxBoxes)
				return null;

			Box? box = _boxFactory.Create(Grid, Players, _boxes);

			if (box == null)
				return null;

			_boxes.Add(box);

			foreach (Player player in Players)
				player.AddMoveObserver(box);

			return box;
		}
	}

	public bool RemoveBox(Box box)
	{
		lock (_boxLock)
		{
			if (!_boxes.Remove(box))
				return false;

			foreach (Player player in Players)
				player.RemoveMoveObserver(box);

			return true;
		}
	}

	public bool MovePlayer(int id, int deltaX, int deltaY)
	{
		Player? player = GetPlayer(id);

		if (player == null)
			return false;

		if (!player.Tank.IsAlive)
			return false;

		int newX = player.X + deltaX;
		int newY = player.Y + deltaY;

		if (!Maze.CanMoveTo(newX, newY))
			return false;

		player.Move(deltaX, deltaY);

		return true;
	}

	public bool SetInput(int id, int drive, int turn)
	{
		Player? player = GetPlayer(id);

		if (player == null)
			return false;

		player.SetInput(drive, turn);

		return true;
	}

	public bool SetShellMovement(int id, string movement)
	{
		Player? player = GetPlayer(id);

		if (player == null)
			return false;

		return player.Tank.SetShellMovement(movement);
	}

	public void Update(double deltaSeconds)
	{
		lock (_updateLock)
		{
			UpdateTanks(deltaSeconds);
			UpdateProjectiles(deltaSeconds);
			_healingZone.Update(deltaSeconds, Players);
			_damagingZone.Update(deltaSeconds, Players, Projectiles);
			_speedZone.Update(Players, Projectiles);
		}
	}

	private void UpdateTanks(double deltaSeconds)
	{
		foreach (Player player in Players.ToList())
		{
			// if (!player.Tank.IsAlive)
			// 	continue;

			player.Update(deltaSeconds, Maze);

			if (player.Tank.AwaitingRespawn)
				Respawn(player);
		}
	}

	private void Respawn(Player player)
	{
		ITankMemento? checkpoint = Checkpoints.Latest(player.ID);

		if (checkpoint != null)
			player.Tank.Restore(checkpoint);
		else
			player.Tank.RestoreHealth();

		player.Tank.CompleteRespawn();
	}

	public void ResetTanksToCheckpoints()
	{
		lock (_updateLock)
		{
			foreach (Player player in Players)
			{
				ITankMemento? checkpoint = Checkpoints.Latest(player.ID);

				if (checkpoint != null)
					player.Tank.Restore(checkpoint);
			}
		}
	}

	public Projectile? Shoot(int playerId)
	{
		Player? player = GetPlayer(playerId);

		if (player == null || !player.Tank.IsAlive)
			return null;

		lock (_updateLock)
		{
			Projectile projectile =
				player.Tank.Shoot(player.ID, this);

			if (projectile != null) Projectiles.Add(projectile);

			return projectile;
		}
	}

	public bool SplitProjectiles(int playerId, int count = 2, double spreadAngle = 20, double speedMultiplier = 1.0)
	{
		Player? player = GetPlayer(playerId);

		if (player == null || !player.Tank.IsAlive)
			return false;

		lock (_updateLock)
		{
			
			List<Projectile> mine = Projectiles
				.Where(p => p.OwnerId == playerId && !p.HasSplit)
				.ToList();

			if (mine.Count == 0)
				return false;

			foreach (Projectile p in mine)
			{
				Projectiles.Remove(p);
				Projectiles.AddRange(p.Split(count, spreadAngle, speedMultiplier));
			}

			return true;
		}
	}
	/* Pries CoR
	private void UpdateProjectiles(double deltaSeconds)
	{
		for (int i = Projectiles.Count - 1; i >= 0; i--)
		{
			Projectile projectile = Projectiles[i];
			bool hit = TryHit(projectile);

			if (projectile.IsExpired || (TryHit(projectile) && !projectile.IsPiercing))
			{
				Projectiles.RemoveAt(i);
				continue;
			}

			projectile.Move(deltaSeconds);

			if (!Maze.CanMoveTo(projectile.TileX, projectile.TileY))
			{
				Projectiles.RemoveAt(i);
				continue;
			}

			if (TryHit(projectile) && !projectile.IsPiercing)
				Projectiles.RemoveAt(i);
		}
	}
	*/
	private void UpdateProjectiles(double deltaSeconds)
	{
		for (int i = Projectiles.Count - 1; i >= 0; i--)
		{
			ProjectileContext context =
				new ProjectileContext(
					Projectiles[i],
					this,
					deltaSeconds
				);

			_projectileChain.Handle(context);

			if (context.ShouldRemove)
				Projectiles.RemoveAt(i);
		}
	}
	internal bool TryHit(Projectile projectile)
	{
		if (!projectile.CanHit){return false;}
		double hitDistance = Tank.Radius + Projectile.Radius;
	
		Player? hitPlayer = Players.FirstOrDefault(
			player =>
				player.ID != projectile.OwnerId &&
				player.Tank.IsAlive &&
				Math.Pow(player.Tank.X - projectile.X, 2) +
				Math.Pow(player.Tank.Y - projectile.Y, 2) <
				hitDistance * hitDistance
		);

		if (hitPlayer == null)
			return false;

		hitPlayer.Tank.TakeDamage(projectile.Damage);
		projectile.StartHitCooldown();

		return true;
	}
	public void ExecuteAdminAction(Action action)
{
    lock (_updateLock)
    {
        lock (_boxLock)
        {
            action();
        }
    }
}

	public void BuildTeams(IEnumerable<Player> players)   // call when the game starts
	{
		Teams.Clear();
		foreach (var g in players.Where(p => p.TeamId > 0).GroupBy(p => p.TeamId))
		{
			var squad = new Squad(g.Key, $"Team {g.Key}");
			foreach (var p in g) squad.Add(p.Tank);
			Teams[g.Key] = squad;
		}
	}

	public ITankUnit PowerUpTarget(Player p) =>
    p.TeamId > 0 && Teams.TryGetValue(p.TeamId, out var squad) ? squad : p.Tank;

	public bool IsGameOver =>
		Teams.Count > 0
			? Teams.Values.Count(t => t.IsAlive) <= 1
			: Players.Count(p => p.Tank.IsAlive) <= 1;     

	public int? WinningTeam =>
		IsGameOver ? Teams.Values.FirstOrDefault(t => t.IsAlive)?.Id : null;
}
public class Tank : IVisitable, ITankUnit

{
	public const double Radius = 0.35;
	public double Speed { get; }
	public double TurnSpeed { get; }
	public int MaxHealth { get; }
	public const double RocketSpeed = 5.0;
	public TankAppearance? Appearance { get; private set; }
	private TankAppearance? _realAppearance { get; set; }
	public void Accept(IVisitor visitor) => visitor.Visit(this);

	public bool IsMasked => _realAppearance != null;
	public const double MaskDuration = 4.0;
	private double _maskTimeLeft;
	public int WeaponUpgradeLevel { get; private set; } = 0;

	private TankState _state = new ActiveState();

	public bool AwaitingRespawn { get; private set; }

	private double _zoneSpeed = 1.0;

	public void ModifySpeed(double factor) => _zoneSpeed *= factor;

	internal void TransitionTo(TankState state) => _state = state;


	public void Mask(TankAppearance disguise)
	{
		_realAppearance ??= Appearance;
		_maskTimeLeft = MaskDuration;
		SetAppearance(disguise);
	}

	private void Unmask()
	{
		if (_realAppearance == null) return;

		SetAppearance(_realAppearance);
		_realAppearance = null;
		_maskTimeLeft = 0;
	}

	private void UpdateMask(double deltaSeconds)
	{
		if (_realAppearance == null) return;

		_maskTimeLeft -= deltaSeconds;
		if (_maskTimeLeft <= 0)
			Unmask();
	}
	public string ColorHex => Appearance?.GetColorHex() ?? "#808080";
	public double SpriteScale => Appearance?.GetSpriteScale() ?? 1.0;
	public string TurretStyle => Appearance?.GetTurretStyle() ?? "standard";

	public static readonly string[] ShellMovements =
	{
		"Straight", "Bouncing", "Accelerating"
	};

	public double X { get; private set; }
	public double Y { get; private set; }

	public double Angle { get; private set; }

	public int Health { get; private set; }

	public int Shield { get; private set; }

	public string ShellMovement { get; private set; } = "Straight";

	public Weapon Weapon { get; private set; }

	public double DirectionX => Math.Cos(Angle * Math.PI / 180);
	public double DirectionY => Math.Sin(Angle * Math.PI / 180);

	public int TileX => (int)Math.Floor(X);
	public int TileY => (int)Math.Floor(Y);

	public Position Tile => new Position(TileX, TileY);

	public bool IsAlive => Health > 0;

	public Tank(double speed, int maxHealth, double turnspeed)
	{
		Speed = speed;
		MaxHealth = maxHealth;
		TurnSpeed = turnspeed;
		Health = MaxHealth;
		Weapon = new Weapon();
	}

	public void PlaceOnTile(int tileX, int tileY)
	{
		X = tileX + 0.5;
		Y = tileY + 0.5;
	}

	public void Move(int deltaX, int deltaY)
	{
		if (deltaX != 0 || deltaY != 0)
			Angle = Math.Atan2(deltaY, deltaX) * 180 / Math.PI;

		X += deltaX;
		Y += deltaY;
	}

	public bool Update(double deltaSeconds, int drive, int turn, Maze maze)
	{
		double zoneSpeed = _zoneSpeed;
		_zoneSpeed = 1.0;
		UpdateMask(deltaSeconds);
		_state.Update(this, deltaSeconds);
		if (_state.SpeedMultiplier == 0) return false;

		Angle = ((Angle + turn * TurnSpeed * deltaSeconds) % 360 + 360) % 360;

		if (drive == 0)
			return false;

		double distance = drive * Speed * _state.SpeedMultiplier * zoneSpeed * deltaSeconds;

		double newX = X + DirectionX * distance;
		double newY = Y + DirectionY * distance;

		bool moved = false;

		if (!CollidesWithWall(maze, newX, Y))
		{
			X = newX;
			moved = true;
		}

		if (!CollidesWithWall(maze, X, newY))
		{
			Y = newY;
			moved = true;
		}

		return moved;
	}

	private static bool CollidesWithWall(Maze maze, double x, double y)
	{
		for (int tileX = (int)Math.Floor(x - Radius); tileX <= (int)Math.Floor(x + Radius); tileX++)
		{
			for (int tileY = (int)Math.Floor(y - Radius); tileY <= (int)Math.Floor(y + Radius); tileY++)
			{
				if (maze.CanMoveTo(tileX, tileY))
					continue;

				double closestX = Math.Clamp(x, tileX, tileX + 1);
				double closestY = Math.Clamp(y, tileY, tileY + 1);

				double dx = x - closestX;
				double dy = y - closestY;

				if (dx * dx + dy * dy < Radius * Radius)
					return true;
			}
		}

		return false;
	}

	public void EquipWeapon(Weapon weapon)
	{
		Weapon = weapon;
	}

	public bool SetShellMovement(string movement)
	{
		if (!ShellMovements.Contains(movement))
			return false;

		ShellMovement = movement;

		return true;
	}

	private IMovementStrategy CreateShellMovement(Maze maze)
	{
		return ShellMovement switch
		{
			"Bouncing" => new BouncingMovement(maze),
			"Accelerating" => new AcceleratingMovement(),
			_ => new StraightMovement()
		};
	}

	public Projectile Shoot(int ownerId, GameSession game)
	{
		if (!_state.CanShoot) return null;
		
		Projectile projectile = Weapon.Shoot(
			X,
			Y,
			DirectionX,
			DirectionY,
			ownerId,
			game,
			CreateShellMovement(game.Maze)
		);

		if (Weapon.IsSingleUse)
			Weapon = new Weapon();

		return projectile;
	}

	public void Heal(int amount) => _state.Heal(this, amount);

	public void AddShield(int amount)
	{
		Shield += amount;
	}

	public void TakeDamage(int damage) => _state.TakeDamage(this, damage);
	internal void ApplyDamage(int damage)
	{
		int absorbed = Math.Min(Shield, damage);
		Shield -= absorbed;
		Health = Math.Max(0, Health - (damage - absorbed));
	}

	internal void ApplyHeal(int amount) => Health = Math.Min(MaxHealth, Health + amount);

	internal void RestoreHealth() => Health = MaxHealth;

	internal void RequestRespawn() => AwaitingRespawn = true;

	internal void CompleteRespawn()
	{
		AwaitingRespawn = false;
		TransitionTo(new RespawningState());
	}

	public ITankMemento CreateMemento(string label)
	{
		return new TankMemento(
			this,
			label,
			X,
			Y,
			Angle,
			Health,
			Shield,
			Weapon,
			WeaponUpgradeLevel,
			ShellMovement,
			_realAppearance ?? Appearance
		);
	}

	public void Restore(ITankMemento memento)
	{
		if (memento is not TankMemento saved || !ReferenceEquals(saved.Owner, this))
			throw new ArgumentException("The memento belongs to another tank.", nameof(memento));

		X = saved.X;
		Y = saved.Y;
		Angle = saved.Angle;
		Health = saved.Health;
		Shield = saved.Shield;
		Weapon = saved.Weapon;
		WeaponUpgradeLevel = saved.WeaponUpgradeLevel;
		ShellMovement = saved.ShellMovement;
		Appearance = saved.Appearance;
		_realAppearance = null;
		_maskTimeLeft = 0;
	}

	private sealed class TankMemento : ITankMemento
	{
		public string Label { get; }
		public DateTime CreatedAt { get; } = DateTime.UtcNow;

		internal Tank Owner { get; }
		internal double X { get; }
		internal double Y { get; }
		internal double Angle { get; }
		internal int Health { get; }
		internal int Shield { get; }
		internal Weapon Weapon { get; }
		internal int WeaponUpgradeLevel { get; }
		internal string ShellMovement { get; }
		internal TankAppearance? Appearance { get; }

		public TankMemento(
			Tank owner,
			string label,
			double x,
			double y,
			double angle,
			int health,
			int shield,
			Weapon weapon,
			int weaponUpgradeLevel,
			string shellMovement,
			TankAppearance? appearance)
		{
			Owner = owner;
			Label = label;
			X = x;
			Y = y;
			Angle = angle;
			Health = health;
			Shield = shield;
			Weapon = weapon;
			WeaponUpgradeLevel = weaponUpgradeLevel;
			ShellMovement = shellMovement;
			Appearance = appearance;
		}
	}
	public void SetAppearance(TankAppearance appearance)
	{
		Appearance = appearance;

	}

	public void UpgradeWeapon()
	{
		switch (WeaponUpgradeLevel)
		{
			case 0:
				EquipWeapon(new DamageDecorator(Weapon));
				break;

			case 1:
				EquipWeapon(new SpeedDecorator(Weapon));
				break;

			case 2:
				EquipWeapon(new PiercingDecorator(Weapon));
				break;

			default:
				return;
		}

		WeaponUpgradeLevel++;
	}
}

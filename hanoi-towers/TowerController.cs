using Godot;

public partial class TowerController : Node2D
{
	private int _currentTower = 0; // 0, 1, 2 para las tres torres
	private Sprite2D[] _towers;
	private Sprite2D _selector;
	private Node2D _heldDisk = null; // Disco que está siendo cargado por el selector
	private Label _victoryLabel;
	private bool _gameWon = false;

	public override void _Ready()
	{
		// Obtener referencias a las torres y el selector
		_towers = new[]
		{
			GetNode<Sprite2D>("Tower1"),
			GetNode<Sprite2D>("Tower2"),
			GetNode<Sprite2D>("Tower3")
		};
		_selector = _towers[0].GetNode<Sprite2D>("Selector");
		_victoryLabel = GetNode<Label>("VictoryLabel");

		// Asegurarse de que el nodo procesa input
		SetProcessInput(true);
	}

	public override void _Process(double delta)
	{
		if (_gameWon)
			return;

		if (Input.IsActionJustPressed("ui_right"))
		{
			MoveSelectorRight();
		}
		else if (Input.IsActionJustPressed("ui_left"))
		{
			MoveSelectorLeft();
		}
		else if (Input.IsActionJustPressed("ui_accept"))
		{
			HandleSpacePress();
		}
	}

	private void MoveSelectorRight()
	{
		// Quitar el selector de la torre actual
		_selector.Reparent(_towers[_currentTower].GetParent());

		// Mover al siguiente índice (circular)
		_currentTower = (_currentTower + 1) % 3;

		// Añadir el selector a la nueva torre
		_selector.Reparent(_towers[_currentTower]);
		_selector.Position = new Vector2(0, -253);
	}

	private void MoveSelectorLeft()
	{
		// Quitar el selector de la torre actual
		_selector.Reparent(_towers[_currentTower].GetParent());

		// Mover al índice anterior (circular)
		_currentTower = (_currentTower - 1 + 3) % 3;

		// Añadir el selector a la nueva torre
		_selector.Reparent(_towers[_currentTower]);
		_selector.Position = new Vector2(0, -253);
	}

	private void HandleSpacePress()
	{
		if (_heldDisk == null)
		{
			// El selector está vacío, intentar tomar el disco más alto de la torre actual
			TryPickUpDisk();
		}
		else
		{
			// El selector tiene un disco, intentar soltarlo
			TryDropDisk();
		}
	}

	private void TryPickUpDisk()
	{
		// Obtener todos los discos de la torre actual
		var disks = GetDisksFromTower(_currentTower);

		// Si hay al menos un disco, tomar el más alto (el último en la lista)
		if (disks.Count > 0)
		{
			_heldDisk = disks[disks.Count - 1];

			// Mover el disco al selector
			_heldDisk.Reparent(_selector);
			_heldDisk.Position = new Vector2(0, -50); // Posición relativa al selector
		}
	}

	private void TryDropDisk()
	{
		// Obtener todos los discos de la torre actual
		var disks = GetDisksFromTower(_currentTower);

		// Verificar si se puede soltar el disco
		bool canDrop = false;

		if (disks.Count == 0)
		{
			// Si la torre está vacía, siempre se puede soltar
			canDrop = true;
		}
		else
		{
			// Si hay discos, verificar que el disco del selector sea más pequeño que el último disco de la torre
			var topDisk = disks[disks.Count - 1];
			canDrop = GetDiskSize(_heldDisk) < GetDiskSize(topDisk);
		}

		if (canDrop)
		{
			// Soltar el disco en la torre actual
			_heldDisk.Reparent(_towers[_currentTower]);

			// Calcular la posición Y en la parte más alta de la pila
			// Mantener la altura original de los discos (40 píxeles entre cada disco)
			float baseY = 60; // Posición base del disco más bajo (Disk5)
			float diskSpacing = 40; // Espaciado entre discos
			// Posición más alta: restar el espaciado por cada disco existente
			_heldDisk.Position = new Vector2(0, baseY - (disks.Count * diskSpacing));

			_heldDisk = null;

			// Verificar condición de victoria
			CheckVictory();
		}
	}

	private System.Collections.Generic.List<Node2D> GetDisksFromTower(int towerIndex)
	{
		var disks = new System.Collections.Generic.List<Node2D>();

		foreach (Node child in _towers[towerIndex].GetChildren())
		{
			// Excluir el selector de la lista de discos
			if (child != _selector && child is Node2D disk)
			{
				disks.Add(disk);
			}
		}

		return disks;
	}

	private int GetDiskSize(Node2D disk)
	{
		// Extraer el número del nombre del disco (ej: "Disk1" -> 1)
		string diskName = disk.Name;
		if (diskName.StartsWith("Disk"))
		{
			string numberPart = diskName.Substring(4);
			if (int.TryParse(numberPart, out int size))
			{
				return size;
			}
		}
		return 0;
	}

	private void CheckVictory()
	{
		// Verificar si todos los discos están en Tower3 (índice 2)
		var tower3Disks = GetDisksFromTower(2);

		// Deben haber exactamente 5 discos en Tower3
		if (tower3Disks.Count == 5)
		{
			// Verificar que estén en el orden correcto (de abajo hacia arriba: 5, 4, 3, 2, 1)
			bool correctOrder = true;
			for (int i = 0; i < tower3Disks.Count; i++)
			{
				// El disco más bajo (índice 0) debe ser Disk5, el siguiente Disk4, etc.
				int expectedSize = 5 - i;
				if (GetDiskSize(tower3Disks[i]) != expectedSize)
				{
					correctOrder = false;
					break;
				}
			}

			if (correctOrder)
			{
				ShowVictory();
			}
		}
	}

	private void ShowVictory()
	{
		_gameWon = true;

		// Ocultar el selector
		_selector.Visible = false;

		// Configurar y mostrar el label de victoria
		_victoryLabel.Visible = true;
		_victoryLabel.Scale = Vector2.Zero;

		// Crear la animación de escala
		var tween = CreateTween();
		tween.TweenProperty(_victoryLabel, "scale", Vector2.One, 0.8f)
			.SetEase(Tween.EaseType.Out)
			.SetTrans(Tween.TransitionType.Back);
	}
}

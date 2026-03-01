using Godot;

public partial class TowerController : Node2D
{
	private int _currentTower = 0; // 0, 1, 2 para las tres torres
	private Sprite2D[] _towers;
	private Sprite2D _selector;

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

		// Asegurarse de que el nodo procesa input
		SetProcessInput(true);
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_right"))
		{
			MoveSelectorRight();
		}
		else if (Input.IsActionJustPressed("ui_left"))
		{
			MoveSelectorLeft();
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
}

using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public abstract class UnitFactory
    {
        public abstract Unit CreatePlayer(string name);
        public abstract Unit CreateGoblinEnemy();
    }

    public sealed class EasyUnitFactory : UnitFactory
    {
        public override Unit CreatePlayer(string name)
        {
            var player = new Player(name, 35, 35, 8);
            player.AddItemToInventory(new Weapon(12, 15, "Steel Sword"));
            player.AddItemToInventory(new RangeWeapon(8, 12, "Short Bow"));
            player.AddItemToInventory(new Armour(15, 15, "Chainmail"));
            player.AddItemToInventory(new Helmet(10, 10, "Iron Helmet"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            return player;
        }

        public override Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 15, 15, 2);
    }

    public sealed class HardUnitFactory : UnitFactory
    {
        public override Unit CreatePlayer(string name)
        {
            var player = new Player(name, 25, 25, 5);
            player.AddItemToInventory(new Weapon(8, 10, "Rusty Sword"));
            player.AddItemToInventory(new Armour(8, 10, "Leather Armour"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            return player;
        }

        public override Unit CreateGoblinEnemy() => new Goblin("Elite " + GameConstants.Goblin, 26, 26, 5);
    }
}

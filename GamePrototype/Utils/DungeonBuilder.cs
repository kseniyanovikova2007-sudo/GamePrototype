using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Utils
{
    public abstract class DungeonBuilder
    {
        protected readonly UnitFactory UnitFactory;

        protected DungeonBuilder(UnitFactory unitFactory) => UnitFactory = unitFactory;

        public abstract DungeonRoom BuildDungeon();
    }

    public sealed class EasyDungeonBuilder : DungeonBuilder
    {
        public EasyDungeonBuilder(UnitFactory unitFactory) : base(unitFactory)
        {
        }

        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactory.CreateGoblinEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var equipRoom = new DungeonRoom("Armory", new Helmet(15, 12, "Knight Helmet"));
            var lootStoneRoom = new DungeonRoom("Loot2", new Grindstone("Stone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone1"));

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, equipRoom);
            equipRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }

    public sealed class HardDungeonBuilder : DungeonBuilder
    {
        public HardDungeonBuilder(UnitFactory unitFactory) : base(unitFactory)
        {
        }

        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom1 = new DungeonRoom("Guard Post", UnitFactory.CreateGoblinEnemy());
            var monsterRoom2 = new DungeonRoom("Dark Hall", UnitFactory.CreateGoblinEnemy());
            var lootRoom = new DungeonRoom("Treasury", new RangeWeapon(14, 15, "Long Bow"));
            var lootStoneRoom = new DungeonRoom("Forge", new Grindstone("Stone"));
            var finalRoom = new DungeonRoom("Final", new Gold());

            enter.TrySetDirection(Direction.Forward, monsterRoom1);
            enter.TrySetDirection(Direction.Right, lootRoom);

            lootRoom.TrySetDirection(Direction.Forward, monsterRoom1);

            monsterRoom1.TrySetDirection(Direction.Left, lootStoneRoom);
            monsterRoom1.TrySetDirection(Direction.Forward, monsterRoom2);

            lootStoneRoom.TrySetDirection(Direction.Forward, monsterRoom2);

            monsterRoom2.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}

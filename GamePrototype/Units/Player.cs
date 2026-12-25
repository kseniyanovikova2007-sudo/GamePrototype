using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {
        }

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
            {
                return BaseDamage + weapon.Damage;
            }
            if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem) && rangeItem is RangeWeapon rangeWeapon)
            {
                return BaseDamage + rangeWeapon.Damage;
            }
            return BaseDamage;
        }

        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i] is EconomicItem economicItem && UseEconomicItem(economicItem))
                {
                    Inventory.TryRemove(items[i]);
                }
            }
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                EquipOrReplaceItem(equipItem);
                return;
            }
            base.AddItemToInventory(item);
        }

        private void EquipOrReplaceItem(EquipItem equipItem)
        {
            if (_equipment.TryGetValue(equipItem.Slot, out var oldItem))
            {
                Console.WriteLine($"Slot {equipItem.Slot} is already occupied by {oldItem.Name}. Replace with {equipItem.Name}? (Type Yes to replace)");
                var answer = Console.ReadLine();
                if (string.Equals(answer, "Yes", StringComparison.OrdinalIgnoreCase))
                {
                    _equipment[equipItem.Slot] = equipItem;
                    Console.WriteLine($"Equipment replaced: {oldItem.Name} -> {equipItem.Name}");
                }
                else
                {
                    base.AddItemToInventory(equipItem);
                }
            }
            else
            {
                _equipment.Add(equipItem.Slot, equipItem);
                Console.WriteLine($"Equipped {equipItem.Name} in slot {equipItem.Slot}");
            }
        }

        private bool UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion)
            {
                Health += healthPotion.HealthRestore;
                return true;
            }
            if (economicItem is Grindstone grindstone)
            {
                if (_equipment.TryGetValue(EquipSlot.Weapon, out var weaponItem) && weaponItem is Weapon weapon)
                {
                    weapon.Repair(grindstone.DurabilityRestore);
                    Console.WriteLine($"Weapon {weapon.Name} repaired by {grindstone.DurabilityRestore}. Durability: {weapon.Durability}");
                    return true;
                }
                if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem) && rangeItem is RangeWeapon rangeWeapon)
                {
                    rangeWeapon.Repair(grindstone.DurabilityRestore);
                    Console.WriteLine($"Range weapon {rangeWeapon.Name} repaired by {grindstone.DurabilityRestore}. Durability: {rangeWeapon.Durability}");
                    return true;
                }
            }
            return false;
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            uint totalDefence = 0;
            if (_equipment.TryGetValue(EquipSlot.Armour, out var armourItem) && armourItem is Armour armour && armour.Durability > 0)
            {
                totalDefence += armour.Defence;
            }
            if (_equipment.TryGetValue(EquipSlot.Helmet, out var helmetItem) && helmetItem is Helmet helmet && helmet.Durability > 0)
            {
                totalDefence += helmet.Defence;
            }

            if (totalDefence > 0)
            {
                if (totalDefence > 100)
                {
                    totalDefence = 100;
                }
                damage -= (uint)(damage * (totalDefence / 100f));
            }
            return damage;
        }

        protected override void DamageReceiveHandler()
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var armourItem) && armourItem is Armour armour && armour.Durability > 0)
            {
                armour.ReduceDurability(1);
                Console.WriteLine($"Armour {armour.Name} lost 1 durability. Remaining: {armour.Durability}");
            }
            if (_equipment.TryGetValue(EquipSlot.Helmet, out var helmetItem) && helmetItem is Helmet helmet && helmet.Durability > 0)
            {
                helmet.ReduceDurability(1);
                Console.WriteLine($"Helmet {helmet.Name} lost 1 durability. Remaining: {helmet.Durability}");
            }
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++)
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }
    }
}

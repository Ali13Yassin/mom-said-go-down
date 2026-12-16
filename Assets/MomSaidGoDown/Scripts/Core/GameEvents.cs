using System;

namespace MomGame
{
    /// <summary>
    /// Decoupled event bus. Systems raise string events ("interact:keys", "enter:lobby",
    /// "bought:bread_baladi", "call_end:l1_milk", ...) and level directors react to them.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<string> OnEvent;
        public static event Action MoneyChanged;
        public static event Action InventoryChanged;
        public static event Action ShoppingListChanged;
        public static event Action ObjectivesChanged;

        public static void Raise(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            OnEvent?.Invoke(id);
        }

        public static void RaiseMoney() => MoneyChanged?.Invoke();
        public static void RaiseInventory() => InventoryChanged?.Invoke();
        public static void RaiseShoppingList() => ShoppingListChanged?.Invoke();
        public static void RaiseObjectives() => ObjectivesChanged?.Invoke();
    }
}

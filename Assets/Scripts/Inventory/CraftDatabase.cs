using System.Collections.Generic;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(fileName = "CraftDatabase", menuName = "CraftDatabase", order = 0)]
    public class CraftDatabase : ScriptableObject
    {
        public List<CraftRecipe> recipes;

        private Dictionary<HashSet<Item>, CraftRecipe> recipeDict;

        private void Initialize()
        {
            recipeDict = new Dictionary<HashSet<Item>, CraftRecipe>(new HashSetComparer());

            foreach (var recipe in recipes)
            {
                recipeDict[recipe.GetKey()] = recipe;
            }
        }

        public CraftRecipe GetRecipe(Item a, Item b)
        {
            if (recipeDict == null)
                Initialize();

            var key = new HashSet<Item> { a, b };
            if (recipeDict != null && recipeDict.TryGetValue(key, out var recipe))
            {
                return recipe;
            }

            return null;
        }
        
        public (Item item, int amount) GetCombinedResult(Item a, Item b)
        {
            if (recipeDict == null)
                Initialize();

            var key = new HashSet<Item> { a, b };
            if (recipeDict != null && recipeDict.TryGetValue(key, out var recipe))
            {
                return (recipe.result, recipe.amountResult);
            }

            return (null, 0);
        }
    }
    
    public class HashSetComparer : IEqualityComparer<HashSet<Item>>
    {
        public bool Equals(HashSet<Item> x, HashSet<Item> y)
        {
            // 其实不需要
            return x != null && y != null && x.SetEquals(y);
        }

        public int GetHashCode(HashSet<Item> obj)
        {
            int hash = 0;
            foreach (var item in obj)
            {
                hash ^= item.GetInstanceID();
            }
            return hash;
        }
    }
    
    [System.Serializable]
    public class CraftRecipe
    {
        [Header("物品A")]
        public Item itemA;
        public int amountA;
        [Header("物品B")]
        public Item itemB;
        public int amountB;
        [Header("结果")]
        public Item result;
        public int amountResult;

        public HashSet<Item> GetKey()
        {
            return new HashSet<Item> { itemA, itemB };
        }
    }
}
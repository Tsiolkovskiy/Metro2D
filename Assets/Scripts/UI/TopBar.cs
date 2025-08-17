using UnityEngine;
using UnityEngine.UI;

namespace Metro.UI
{
    /// <summary>
    /// UI component that displays current resources and turn information
    /// Shows Ammo, Food, Meds, Parts, and Turn number
    /// </summary>
    public class TopBar : MonoBehaviour
    {
        [Header("Resource Display")]
        public Text ammoText;
        public Text foodText;
        public Text medsText;
        public Text partsText;
        public Text turnText;
        
        [Header("Starting Values")]
        public int startingAmmo = 100;
        public int startingFood = 50;
        public int startingMeds = 25;
        public int startingParts = 30;
        public int startingTurn = 1;
        
        // Current resource values
        private int currentAmmo;
        private int currentFood;
        private int currentMeds;
        private int currentParts;
        private int currentTurn;
        
        public int Ammo => currentAmmo;
        public int Food => currentFood;
        public int Meds => currentMeds;
        public int Parts => currentParts;
        public int Turn => currentTurn;
        
        private void Start()
        {
            InitializeResources();
        }
        
        private void InitializeResources()
        {
            currentAmmo = startingAmmo;
            currentFood = startingFood;
            currentMeds = startingMeds;
            currentParts = startingParts;
            currentTurn = startingTurn;
            
            UpdateDisplay();
            
            Debug.Log($"💰 Initialized resources: Ammo={currentAmmo}, Food={currentFood}, Meds={currentMeds}, Parts={currentParts}, Turn={currentTurn}");
        }
        
        private void UpdateDisplay()
        {
            if (ammoText != null)
                ammoText.text = $"Ammo: {currentAmmo}";
            
            if (foodText != null)
                foodText.text = $"Food: {currentFood}";
            
            if (medsText != null)
                medsText.text = $"Meds: {currentMeds}";
            
            if (partsText != null)
                partsText.text = $"Parts: {currentParts}";
            
            if (turnText != null)
                turnText.text = $"Turn: {currentTurn}";
        }
        
        public void SetAmmo(int amount)
        {
            currentAmmo = Mathf.Max(0, amount);
            UpdateDisplay();
        }
        
        public void SetFood(int amount)
        {
            currentFood = Mathf.Max(0, amount);
            UpdateDisplay();
        }
        
        public void SetMeds(int amount)
        {
            currentMeds = Mathf.Max(0, amount);
            UpdateDisplay();
        }
        
        public void SetParts(int amount)
        {
            currentParts = Mathf.Max(0, amount);
            UpdateDisplay();
        }
        
        public void SetTurn(int turn)
        {
            currentTurn = Mathf.Max(1, turn);
            UpdateDisplay();
        }
        
        public void AddAmmo(int amount)
        {
            SetAmmo(currentAmmo + amount);
        }
        
        public void AddFood(int amount)
        {
            SetFood(currentFood + amount);
        }
        
        public void AddMeds(int amount)
        {
            SetMeds(currentMeds + amount);
        }
        
        public void AddParts(int amount)
        {
            SetParts(currentParts + amount);
        }
        
        public void NextTurn()
        {
            SetTurn(currentTurn + 1);
            Debug.Log($"⏰ Advanced to turn {currentTurn}");
        }
        
        public bool CanAfford(int ammo = 0, int food = 0, int meds = 0, int parts = 0)
        {
            return currentAmmo >= ammo && 
                   currentFood >= food && 
                   currentMeds >= meds && 
                   currentParts >= parts;
        }
        
        public bool SpendResources(int ammo = 0, int food = 0, int meds = 0, int parts = 0)
        {
            if (!CanAfford(ammo, food, meds, parts))
            {
                Debug.LogWarning($"⚠️ Cannot afford: Ammo={ammo}, Food={food}, Meds={meds}, Parts={parts}");
                return false;
            }
            
            SetAmmo(currentAmmo - ammo);
            SetFood(currentFood - food);
            SetMeds(currentMeds - meds);
            SetParts(currentParts - parts);
            
            Debug.Log($"💸 Spent resources: Ammo={ammo}, Food={food}, Meds={meds}, Parts={parts}");
            return true;
        }
    }
}
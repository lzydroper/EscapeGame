using UnityEngine;

namespace Interactable
{
    public class InteractableObject : MonoBehaviour
    {
        [Header("基本")]
        public GameObject InteractUI;
        public bool inReach;
        
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                inReach = true;
                InteractUI.SetActive(true);
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                inReach = false;
                InteractUI.SetActive(false);
            }
        }
        
        void Update()
        {
            if (inReach && Input.GetButtonDown("Interact"))
            {
                InteractUI.SetActive(false);
                
                Interact();
            }
        }
        
        protected virtual void Interact() {}
    }
}
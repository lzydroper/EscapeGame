using System;
using UnityEngine;

namespace Interactable
{
    public abstract class InteractableObject : MonoBehaviour
    {
        [Header("基本")]
        public GameObject InteractUI;
        public Outline outline;
        public bool inReach;

        void Start()
        {
            if (InteractUI == null)
            {
                InteractUI = Res.I.GrabUI;
            }

            if (outline == null)
            {
                outline = gameObject.AddComponent<Outline>();
                outline.OutlineMode = Outline.Mode.OutlineAll;
                outline.OutlineColor = Color.yellow;
                outline.OutlineWidth = 5f;
            }
            outline.enabled = false;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                InteractUI.SetActive(true);
                outline.enabled = true;
                inReach = true;
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                InteractUI.SetActive(false);
                outline.enabled = false;
                inReach = false;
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
        
        protected abstract void Interact();
    }
}
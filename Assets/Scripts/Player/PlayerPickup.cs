using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

namespace TuringTest
{
    public class PlayerPickup : MonoBehaviour
    {
        [SerializeField] private LayerMask interactionLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float interactionDistance;
        [SerializeField] private TMP_Text promptText;

        private PlayerInput input;
        private Camera cam;

        private RaycastHit rayCastHit;
        private IPickable pickable;
        private bool isPicked;

        [SerializeField] private Transform attachTransform;

        private void Awake()
        {
            input = PlayerInput.GetInstance();
            cam = Camera.main;
        }

        // Update is called once per frame
        void Update()
        {
            Interact();
        }

        void Interact()
        {
            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));

            if (Physics.Raycast(ray, out rayCastHit, interactionDistance, interactionLayer) && !isPicked)
            {
                pickable = rayCastHit.transform.GetComponent<IPickable>();

                if (pickable != null)
                {
                    //Debug.Log("Hovering: " + rayCastHit.transform.name);
                    promptText.gameObject.SetActive(true);
                    promptText.text = pickable.GetPromptText();
                    pickable.OnHoverEnter();

                    if (input.InteractPressed && !isPicked)
                    {
                        pickable.OnHoverExit();
                        pickable.OnPicked(attachTransform);
                        promptText.gameObject.SetActive(false);
                        isPicked = true;
                        return;
                    }
                }

            }

            if (rayCastHit.transform == null && !isPicked && pickable != null)
            {
                pickable.OnHoverExit();
                pickable = null;
                promptText.gameObject.SetActive(false);
            }

            if (isPicked && pickable != null)
            {
                if (Physics.Raycast(ray, out rayCastHit, interactionDistance, groundLayer))
                {
                    // drop the cube
                    if (input.InteractPressed)
                    {
                        pickable.HidePreview();
                        pickable.OnHoverExit();
                        pickable.OnDropped(rayCastHit.point + new Vector3(0, .5f, 0));
                        pickable = null;
                        isPicked = false;
                        promptText.gameObject.SetActive(false);
                    }
                    // a preview of the cube at the drop position
                    else
                    { 
                        pickable.ShowPreview(rayCastHit.point + new Vector3(0, .5f, 0)); 
                    }

                }
            }
        }
    }
}
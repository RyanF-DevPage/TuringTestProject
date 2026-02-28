using TMPro;
using UnityEngine;

namespace TuringTest
{
    public class PlayerInteract : MonoBehaviour
    {


        [SerializeField] private LayerMask interactionLayer;
        [SerializeField] private float interactionDistance;
        [SerializeField] private TMP_Text promptText;

        private PlayerInput input;
        private Camera cam;

        private RaycastHit rayCastHit;
        private ISelectable selectable;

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

            if (Physics.Raycast(ray, out rayCastHit, interactionDistance, interactionLayer))
            {
                selectable = rayCastHit.transform.GetComponent<ISelectable>();

                if (selectable != null) 
                {
                    //Debug.Log("Hovering: " + rayCastHit.transform.name);
                    selectable.OnHoverEnter();
                    promptText.gameObject.SetActive(true);
                    promptText.text = selectable.GetPromptText();


                    if (input.InteractPressed)
                    {
                        selectable.OnSelect();
                    }
                }
            }

            if (rayCastHit.transform == null && selectable != null)
            {
                //Debug.Log("looking away");
                selectable.OnHoverExit();
                selectable = null;
                promptText.gameObject.SetActive(false);
            }
        }
    }
}
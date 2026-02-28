using UnityEngine;

namespace TuringTest
{
    public class PickCube : MonoBehaviour, IPickable
    {
        private Rigidbody cubeRB;

        [SerializeField] private GameObject previewMesh;

        [SerializeField] Material hoverColor;

        private MeshRenderer meshRenderer;
        private Material defaultColor;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            cubeRB = GetComponent<Rigidbody>();
            defaultColor = meshRenderer.material;

            previewMesh.SetActive(false);
        }

        public void OnPicked(Transform attachPoint)
        {
            transform.SetPositionAndRotation(attachPoint.position, attachPoint.rotation);
            transform.SetParent(attachPoint);

            cubeRB.isKinematic = true;
            cubeRB.useGravity = false;
        }

        public void OnDropped(Vector3 dropPosition)
        {
            cubeRB.transform.SetPositionAndRotation(dropPosition, Quaternion.Euler(90,0,0));
            cubeRB.isKinematic = false;
            cubeRB.useGravity = true;
            transform.SetParent(null);
        }

        public void ShowPreview(Vector3 position)
        {
            previewMesh.SetActive(true);
            previewMesh.transform.position = position;
        }

        public void HidePreview()
        {
            previewMesh.SetActive(false);
        }


        public string GetPromptText() => "Press E to pick up";

        public Material GetHoverColor() { return hoverColor; }

        public void OnHoverEnter()
        {
            meshRenderer.material = hoverColor;
        }

        public void OnHoverExit()
        {
            meshRenderer.material = defaultColor;
        }
    }
}

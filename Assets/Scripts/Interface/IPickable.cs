using UnityEngine;

namespace TuringTest
{
    public interface IPickable
    {
        public void OnPicked(Transform attachTransform);
        public void OnDropped(Vector3 dropPosition);
        public void ShowPreview(Vector3 position);
        public void HidePreview();

        public void OnHoverEnter();
        public void OnHoverExit();
        string GetPromptText();
    }

}
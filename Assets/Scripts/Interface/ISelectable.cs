using UnityEngine;

namespace TuringTest
{
    public interface ISelectable
    {
        public void OnSelect();
        public void OnHoverEnter();
        public void OnHoverExit();
        string GetPromptText();
    }
}
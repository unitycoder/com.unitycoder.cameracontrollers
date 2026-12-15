using UnityEngine;
namespace UnityCoder.CameraControllers
{
    [AddComponentMenu("Camera Controllers/Sample Instructions")]
    public sealed class SampleInstructions : MonoBehaviour
    {
        [TextArea(2, 5)] public string instructions;
        public bool visible = true;
        private void OnGUI()
        {
            if (!visible) return;
            GUI.Box(new Rect(8, 8, Mathf.Min(Screen.width - 16, 570), 76), "");
            var style = new GUIStyle(GUI.skin.label) { wordWrap = true };
            GUI.Label(new Rect(15, 12, Mathf.Min(Screen.width - 30, 550), 68), instructions, style);
        }
    }
}

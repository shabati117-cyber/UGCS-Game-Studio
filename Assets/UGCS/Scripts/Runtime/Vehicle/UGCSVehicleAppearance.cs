using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>Applies optional body/roof/stripe colors using MaterialPropertyBlock.</summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVehicleAppearance : MonoBehaviour
    {
        [SerializeField] private Renderer[] bodyRenderers;
        [SerializeField] private Renderer[] roofRenderers;
        [SerializeField] private Renderer[] stripeRenderers;
        [SerializeField] private Color bodyColor = Color.white;
        [SerializeField] private Color roofColor = Color.white;
        [SerializeField] private Color stripeColor = Color.black;
        [SerializeField] private bool useSeparateRoofColor;
        [SerializeField] private bool showSideStripe;

        private MaterialPropertyBlock block;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            Apply();
        }

        public void SetBodyColor(Color value) { bodyColor = value; Apply(); }
        public void SetRoofColor(Color value) { roofColor = value; useSeparateRoofColor = true; Apply(); }
        public void UseBodyColorForRoof() { useSeparateRoofColor = false; Apply(); }
        public void SetStripe(Color value, bool visible) { stripeColor = value; showSideStripe = visible; Apply(); }

        public void Apply()
        {
            ApplyColor(bodyRenderers, bodyColor, true);
            ApplyColor(roofRenderers, useSeparateRoofColor ? roofColor : bodyColor, true);
            ApplyColor(stripeRenderers, stripeColor, showSideStripe);
        }

        private void ApplyColor(Renderer[] renderers, Color color, bool visible)
        {
            if (renderers == null)
                return;

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                    continue;
                renderer.gameObject.SetActive(visible);
                renderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                renderer.SetPropertyBlock(block);
            }
        }
    }
}

using Strawhenge.Common.Unity.Serialization;
using Strawhenge.Common.Unity.Serialization.SerializedSource;
using UnityEngine;

namespace Strawhenge.Builder.Unity.BuildItems.Snapping
{
    public class HorizontalSlotScript : MonoBehaviour
    {
        [SerializeField] Transform _snapSlotAnchor;

        [SerializeField] SerializedSource<
            IHorizontalSlotSettings,
            SerializedHorizontalSlotSettings,
            HorizontalSlotSettingsScriptableObject> _settings;

        HorizontalSlot _slot;

        internal HorizontalSlot Slot => _slot ??= Create();

        void Awake()
        {
            var rigidBody = GetComponent<Rigidbody>();
            rigidBody.isKinematic = true;

            foreach (var collider in GetComponents<Collider>())
                collider.isTrigger = true;

            _slot ??= Create();
        }

        HorizontalSlot Create()
        {
            var anchor = _snapSlotAnchor != null
                ? _snapSlotAnchor
                : transform;

            var slideLength = transform.lossyScale.x;

            if (!_settings.TryGetValue(out var settings))
            {
                Debug.LogWarning($"Missing '{nameof(_settings)}'.",this);
                settings = NullHorizontalSlotSettings.Instance;
            }

            return new HorizontalSlot(
                anchor,
                slideLength,
                settings.CanFlip,
                settings.TiltRange);
        }
    }
}
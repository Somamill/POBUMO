namespace Pobumo
{
    // Pure input ownership; the game still owns pressed cells and animation.
    public enum TouchFrame
    {
        Mouse,
        Touch,
        Cancel
    }

    public sealed class TouchOwnership
    {
        public int FingerId { get; private set; } = -1;
        public bool HasOwner => FingerId >= 0;

        // A finger can disappear without a terminal event. Do not process a
        // different touch or a synthesized mouse release as the old gesture.
        public TouchFrame BeginFrame(bool anyTouches, bool ownerPresent)
        {
            if (HasOwner && (!anyTouches || !ownerPresent))
            {
                Clear();
                return TouchFrame.Cancel;
            }
            return anyTouches ? TouchFrame.Touch : TouchFrame.Mouse;
        }

        public bool TryCapture(int fingerId)
        {
            if (fingerId < 0 || HasOwner)
                return false;
            FingerId = fingerId;
            return true;
        }

        public bool Owns(int fingerId) => HasOwner && FingerId == fingerId;

        // A reused ID in Began is a new touch, not the old continuation.
        public bool IsContinuation(int fingerId, bool began) => Owns(fingerId) && !began;

        public void Clear() => FingerId = -1;
    }
}

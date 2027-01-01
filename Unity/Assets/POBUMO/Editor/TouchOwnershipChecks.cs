using System;

namespace Pobumo.Editor
{
    // No Unity dependencies: shared by scripts/unity check and host runner.
    public static class TouchOwnershipChecks
    {
        static void Require(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }

        public static void Run()
        {
            // Model the original activeFinger guard: it only cleared on the
            // matching terminal event, not after disappearance. This is not
            // execution of Unity's Input API.
            int legacyOwner = 7;
            bool legacyPressed = true;
            bool replacementBegan = true;
            int replacementId = 9;
            if (replacementBegan && legacyOwner == -1) legacyOwner = replacementId;
            Require(legacyOwner == 7 && legacyPressed,
                "Baseline could not take a new press after missing its terminal event.");

            var touch = new TouchOwnership();
            Require(touch.BeginFrame(false, false) == TouchFrame.Mouse, "Normal mouse path");
            Require(touch.BeginFrame(true, false) == TouchFrame.Touch, "Fresh touch path");
            Require(!touch.TryCapture(-1), "No sentinel owner");
            Require(touch.TryCapture(7) && touch.Owns(7), "Capture initial touch");
            Require(!touch.TryCapture(9) && !touch.Owns(9), "Do not transfer owner to another finger");
            Require(touch.IsContinuation(7, false) && !touch.IsContinuation(7, true) && !touch.IsContinuation(9, false), "Only an existing non-Began owner continues");
            Require(touch.BeginFrame(true, true) == TouchFrame.Touch && touch.Owns(7), "Present owner retained");
            Require(touch.BeginFrame(true, false) == TouchFrame.Cancel && !touch.HasOwner,
                "Lost owner with other touches cancels and does not inherit their events");
            Require(touch.BeginFrame(true, false) == TouchFrame.Touch && touch.TryCapture(11),
                "Next fresh press accepted after cancellation");
            Require(touch.BeginFrame(false, false) == TouchFrame.Cancel && !touch.HasOwner,
                "Missing terminal touch must not fall into synthesized mouse release");
            Require(touch.BeginFrame(false, false) == TouchFrame.Mouse, "Subsequent ordinary mouse works");
            Require(touch.TryCapture(13), "Capture after mouse path");
            touch.Clear(); // Terminal touch, pause, focus, layout reset.
            Require(!touch.HasOwner && !touch.Owns(13), "Cancel clears owner");
            touch.Clear();
            Require(touch.TryCapture(13) && touch.Owns(13), "Reused finger ID valid after explicit clear");
            Require(touch.BeginFrame(true, touch.IsContinuation(13, true)) == TouchFrame.Cancel && !touch.HasOwner, "A reused Began ID cannot complete the old gesture");

            // Replay deterministic owner loss, terminal and recapture patterns.
            var random = new Random(8129);
            for (int sample = 0; sample < 1000; sample++)
            {
                int owner = random.Next(0, 20);
                int other = (owner + 1) % 20;
                Require(touch.BeginFrame(true, false) == TouchFrame.Touch, "Fresh frame");
                Require(touch.TryCapture(owner), "Fresh owner");
                Require(!touch.TryCapture(other) && touch.Owns(owner), "Concurrent finger ignored");
                int holdFrames = random.Next(0, 6);
                for (int frame = 0; frame < holdFrames; frame++)
                    Require(touch.BeginFrame(true, true) == TouchFrame.Touch && touch.Owns(owner), "Hold owner while present");

                switch (sample % 3)
                {
                    case 0: touch.Clear(); break;
                    case 1:
                        Require(touch.BeginFrame(false, false) == TouchFrame.Cancel, "Lost owner without touches");
                        break;
                    default:
                        Require(touch.BeginFrame(true, false) == TouchFrame.Cancel, "Lost owner with replacement");
                        break;
                }
                Require(!touch.HasOwner && !touch.Owns(owner), "No stale touch");
                Require(touch.BeginFrame(false, false) == TouchFrame.Mouse, "Mouse restored on later frame");
            }
        }
    }
}

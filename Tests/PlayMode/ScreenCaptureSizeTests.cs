using NUnit.Framework;
using UnityEngine;

namespace LiveKit.PlayModeTests
{
    public class ScreenCaptureSizeTests
    {
        private sealed class ResizableScreen : ScreenVideoSource
        {
            public Vector2Int Size = new Vector2Int(64, 32);
            public override int GetWidth() => Size.x;
            public override int GetHeight() => Size.y;
        }

        [Test]
        public void PendingFrameRetainsItsDimensionsAcrossWindowResize()
        {
            using var screen = new ResizableScreen();
            var originalSize = screen.Size;
            Assert.IsTrue(screen.EnsureCaptureBuffer());

            screen.Size = new Vector2Int(96, 64);
            Assert.AreEqual(originalSize, screen.CapturedSize);

            Assert.IsTrue(screen.EnsureCaptureBuffer());
            Assert.AreEqual(screen.Size, screen.CapturedSize);
        }
    }
}

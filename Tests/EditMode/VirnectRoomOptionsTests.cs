using NUnit.Framework;

namespace LiveKit.EditModeTests
{
    public class VirnectRoomOptionsTests
    {
        [Test]
        public void DefaultOptions_ExplicitlySelectLegacySignalling()
        {
            var proto = new RoomOptions().ToProto();

            Assert.IsTrue(proto.HasSinglePeerConnection);
            Assert.IsFalse(proto.SinglePeerConnection);
        }

        [Test]
        public void SinglePeerConnection_CanBeEnabled()
        {
            var options = new RoomOptions { SinglePeerConnection = true };

            Assert.IsTrue(options.ToProto().SinglePeerConnection);
        }
    }
}

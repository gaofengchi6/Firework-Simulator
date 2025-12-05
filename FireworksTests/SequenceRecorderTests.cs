using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworkTests
{
    [TestClass]
    public class SequenceRecorderTests
    {
        private FireworkEnvironment _environment;
        private GravityWell _gravityWell;
        private SequenceRecorder _recorder;

        [TestInitialize]
        public void Setup()
        {
            _environment = new FireworkEnvironment();
            _gravityWell = new GravityWell();
            _recorder = new SequenceRecorder(_environment, _gravityWell);
        }

        [TestMethod]
        public void StartRecording_ShouldClearsPreviousSequence()
        {
            _recorder.AddEvent("circle");
            _recorder.StartRecording();
            _recorder.AddEvent("circle");
            _recorder.StopRecording();
            _recorder.StartRecording();
            Assert.AreEqual(0, _recorder.RecordedSequence.Count);
        }

        [TestMethod]
        public void SequenceRecorder_ShouldAddEventOnlyWhenRecording()
        {
            _recorder.AddEvent("circle");
            Assert.AreEqual(0, _recorder.RecordedSequence.Count);
            _recorder.StartRecording();
            _recorder.AddEvent("circle");
            Assert.AreEqual(1, _recorder.RecordedSequence.Count);
            Assert.AreEqual("circle", _recorder.RecordedSequence[0].FireworkType);
        }

        [TestMethod]
        public void Playback_ShouldLaunchFireworks()
        {
            _recorder.StartRecording();
            _recorder.AddEvent("circle");
            _recorder.AddEvent("star");
            _recorder.StopRecording();

            int initialFireworkCount = _environment.ActiveFireworks.Count;
            _recorder.StartPlayback();
            _recorder.Update(1.0f);
            Assert.AreEqual(initialFireworkCount + 1, _environment.ActiveFireworks.Count);
            _recorder.Update(1.0f);
            Assert.AreEqual(initialFireworkCount + 2, _environment.ActiveFireworks.Count);
        }

        [TestMethod]
        public void Events_ShouldHaveRandomProperties()
        {
            _recorder.StartRecording();
            _recorder.AddEvent("circle");
            var evt = _recorder.RecordedSequence[0];
            Assert.IsNotNull(evt.Color);
            Assert.IsTrue(evt.X >= 200 && evt.X <= 1000);
            Assert.AreEqual(600f, evt.Y);
        }
    }

}

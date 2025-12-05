using System;
using System.Collections.Generic;
using ShapeLibrary;

namespace Fireworks
{
    public class SequenceEvent
    {
        public string FireworkType { get; set; }
        public Colour Color { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
    }
    public class SequenceRecorder
    {
        public bool IsRecording { get; private set; }
        public bool IsPlaying { get; private set; }
        public List<SequenceEvent> RecordedSequence { get; private set; }
        private int _currentEventIndex;
        private float _timer;
        private readonly float _fixedInterval = 1.0f; 
        private FireworkEnvironment _environment;
        private Random _random;
        private readonly GravityWell _gravityWell;
        public SequenceRecorder(FireworkEnvironment environment, GravityWell gravityWell)
        {
            RecordedSequence = new List<SequenceEvent>();
            _environment = environment;
            _random = new Random();
        }

        public void StartRecording()
        {
            RecordedSequence.Clear();
            IsRecording = true;
            IsPlaying = false;
            _currentEventIndex = 0;
        }

        public void StopRecording()
        {
            IsRecording = false;
        }
        public void StartPlayback()
        {
            if (RecordedSequence.Count == 0) return;
            IsPlaying = true;
            IsRecording = false;
            _timer = 0f;
            _currentEventIndex = 0;
        }
        public void StopPlayback()
        {
            IsPlaying = false;
        }
        public void Update(float deltaTime)
        {
            if (!IsPlaying) return;
            _timer += deltaTime;
            if (_timer >= _fixedInterval)
            {
                _timer = 0f;
                var evt = RecordedSequence[_currentEventIndex];
                Launch(evt);
                _currentEventIndex++;
                if (_currentEventIndex >= RecordedSequence.Count)
                    StopPlayback();
            }
        }
        public void AddEvent(string type)
        {
            if (!IsRecording) return;
            var evt = new SequenceEvent
            {
                FireworkType = type,
                Color = Colour.RandomColour(),
                X = _random.Next(200, 1000),
                Y = 600f
            };
            RecordedSequence.Add(evt);
        }
        private void Launch(SequenceEvent evt)
        {
            IFirework firework = evt.FireworkType switch
            {
                "circle" => FireworkFactory.CreateCircleFirework(_gravityWell),
                "star" => FireworkFactory.CreateStarFirework(_gravityWell),
                "rectangle" => FireworkFactory.CreateRectangleFirework(_gravityWell),
                "spiral" => FireworkFactory.CreateSpiralExplosionFirework(_gravityWell),
                _ => FireworkFactory.CreateCircleFirework(_gravityWell)
            };
            _environment.AddFirework(firework);
        }
    }
}

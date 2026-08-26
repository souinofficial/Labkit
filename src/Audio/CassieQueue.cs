using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace LabKit.Audio
{
    public class CassieQueue
    {
        private static CassieQueue? _instance;
        public static CassieQueue Instance => _instance ??= new CassieQueue();

        public class Announcement
        {
            public string Message { get; set; }
            public string? Subtitles { get; set; }
            public bool IsHeld { get; set; }
            public bool IsNoisy { get; set; }
            public int Priority { get; set; }
            public float EstimatedDurationSeconds { get; set; }

            public Announcement(string message, string? subtitles = null, int priority = 0, bool isHeld = false, bool isNoisy = true)
            {
                Message = message;
                Subtitles = subtitles;
                Priority = priority;
                IsHeld = isHeld;
                IsNoisy = isNoisy;

                int words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                EstimatedDurationSeconds = Math.Max(2f, (words * 0.45f) + 1f);
            }
        }

        private readonly ConcurrentQueue<Announcement> _queue = new();
        private bool _isPlaying = false;
        private readonly object _lock = new();

        public Action<Announcement>? Dispatcher { get; set; }

        public void Enqueue(Announcement announcement)
        {
            _queue.Enqueue(announcement);
            ProcessNext();
        }

        public void Enqueue(CassieBuilder builder, string? subtitles = null, int priority = 0)
        {
            Enqueue(new Announcement(builder.Build(), subtitles, priority, builder.IsHeld, builder.IsNoisy));
        }

        private void ProcessNext()
        {
            lock (_lock)
            {
                if (_isPlaying || _queue.IsEmpty) return;

                if (_queue.TryDequeue(out var next))
                {
                    _isPlaying = true;
                    Dispatcher?.Invoke(next);

                    Task.Delay(TimeSpan.FromSeconds(next.EstimatedDurationSeconds)).ContinueWith(_ =>
                    {
                        lock (_lock)
                        {
                            _isPlaying = false;
                            ProcessNext();
                        }
                    });
                }
            }
        }
    }
}

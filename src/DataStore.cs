using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace DesktopWidget
{
    public class EventItem
    {
        public string Id { get; set; }
        public string Date { get; set; } // yyyy-MM-dd
        public string Time { get; set; } // optional, e.g. "14:00"
        public string Title { get; set; }
        public long CreatedAt { get; set; }
    }

    public class TodoItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool Done { get; set; }
        public string Urgency { get; set; } // "High", "Medium", "Low"
        public int Order { get; set; }
        public long CreatedAt { get; set; }

        public TodoItem()
        {
            Urgency = "Medium";
        }
    }

    public class DeadlineItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string TargetDate { get; set; } // yyyy-MM-dd
        public long CreatedAt { get; set; }
    }

    public class PomodoroSettings
    {
        public int FocusMinutes { get; set; }
        public int ShortBreakMinutes { get; set; }
        public int LongBreakMinutes { get; set; }
        public int CustomMinutes { get; set; }
        public string ActiveMode { get; set; } // "focus", "short", "long", "custom"
        public string FocusedTodoId { get; set; }
        public bool SoundEnabled { get; set; }

        public PomodoroSettings()
        {
            FocusMinutes = 25;
            ShortBreakMinutes = 5;
            LongBreakMinutes = 15;
            CustomMinutes = 40;
            ActiveMode = "focus";
            FocusedTodoId = string.Empty;
            SoundEnabled = true;
        }
    }

    public class WindowPosition
    {
        public double? Left { get; set; }
        public double? Top { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }
        public bool Visible { get; set; }

        public WindowPosition()
        {
            Visible = true;
        }
    }

    public class WidgetSettings
    {
        public WindowPosition CalendarPos { get; set; }
        public WindowPosition TodoPos { get; set; }
        public WindowPosition NotesPos { get; set; }
        public WindowPosition PomodoroPos { get; set; }
        public WindowPosition DeadlinePos { get; set; }
        public bool AlwaysOnTop { get; set; }
        public bool DesktopLayer { get; set; }
        public bool Locked { get; set; }
        public double GlassOpacity { get; set; } // 0.45 - 0.85
        public string ThemeMode { get; set; } // "Dark", "Light", "System"

        public WidgetSettings()
        {
            CalendarPos = new WindowPosition();
            TodoPos = new WindowPosition();
            NotesPos = new WindowPosition();
            PomodoroPos = new WindowPosition();
            DeadlinePos = new WindowPosition();
            AlwaysOnTop = false;
            DesktopLayer = true;
            Locked = false;
            GlassOpacity = 0.65;
            ThemeMode = "Dark";
        }
    }

    public class WidgetData
    {
        public List<EventItem> Events { get; set; }
        public List<TodoItem> Todos { get; set; }
        public List<DeadlineItem> Deadlines { get; set; }
        public PomodoroSettings Pomodoro { get; set; }
        public string Notes { get; set; }
        public WidgetSettings Settings { get; set; }

        public WidgetData()
        {
            Events = new List<EventItem>();
            Todos = new List<TodoItem>();
            Deadlines = new List<DeadlineItem>();
            Pomodoro = new PomodoroSettings();
            Notes = string.Empty;
            Settings = new WidgetSettings();
        }
    }

    public class DataStore
    {
        private readonly string _dataDir;
        private readonly string _jsonPath;
        private readonly string _notesTxtPath;
        private readonly JavaScriptSerializer _serializer;
        private readonly object _lock = new object();

        public WidgetData Data { get; private set; }
        public string DataDirectory { get { return _dataDir; } }

        public DataStore()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.Combine(baseDir, "data");
            _jsonPath = Path.Combine(_dataDir, "widget_data.json");
            _notesTxtPath = Path.Combine(_dataDir, "notes.txt");
            _serializer = new JavaScriptSerializer();
            _serializer.MaxJsonLength = int.MaxValue;
            Data = Load();
        }

        private WidgetData Load()
        {
            try
            {
                if (!Directory.Exists(_dataDir))
                {
                    Directory.CreateDirectory(_dataDir);
                }

                if (File.Exists(_jsonPath))
                {
                    string json = File.ReadAllText(_jsonPath, Encoding.UTF8);
                    WidgetData loaded = _serializer.Deserialize<WidgetData>(json);
                    if (loaded != null && loaded.Settings != null &&
                        (loaded.Events != null || loaded.Todos != null))
                    {
                        if (loaded.Events == null) loaded.Events = new List<EventItem>();
                        if (loaded.Todos == null) loaded.Todos = new List<TodoItem>();
                        for (int i = 0; i < loaded.Todos.Count; i++)
                        {
                            var t = loaded.Todos[i];
                            if (t.Urgency != "High" && t.Urgency != "Medium" && t.Urgency != "Low")
                                t.Urgency = "Medium";
                            if (t.Order == 0) t.Order = i + 1;
                        }
                        if (loaded.Deadlines == null) loaded.Deadlines = CreateDefaultDeadlines();
                        if (loaded.Pomodoro == null) loaded.Pomodoro = new PomodoroSettings();
                        if (loaded.Notes == null) loaded.Notes = string.Empty;
                        if (loaded.Settings.CalendarPos == null) loaded.Settings.CalendarPos = new WindowPosition();
                        if (loaded.Settings.TodoPos == null) loaded.Settings.TodoPos = new WindowPosition();
                        if (loaded.Settings.NotesPos == null) loaded.Settings.NotesPos = new WindowPosition();
                        if (loaded.Settings.PomodoroPos == null) loaded.Settings.PomodoroPos = new WindowPosition();
                        if (loaded.Settings.DeadlinePos == null) loaded.Settings.DeadlinePos = new WindowPosition();
                        if (loaded.Settings.GlassOpacity < 0.35 || loaded.Settings.GlassOpacity > 0.90)
                        {
                            loaded.Settings.GlassOpacity = 0.65;
                        }
                        if (loaded.Settings.ThemeMode != "Dark" && loaded.Settings.ThemeMode != "Light" && loaded.Settings.ThemeMode != "System")
                        {
                            loaded.Settings.ThemeMode = "Dark";
                        }
                        return loaded;
                    }
                }
            }
            catch
            {
                // Fall back to fresh seed data if old schema or unreadable
            }

            WidgetData seed = CreateDefaultData();
            Save(seed);
            return seed;
        }

        private static WidgetData CreateDefaultData()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            string tomorrow = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            long now = DateTime.UtcNow.Ticks;

            WidgetData data = new WidgetData();
            data.Events.Add(new EventItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Date = today,
                Time = "09:00",
                Title = "Asistensi Audio Visual",
                CreatedAt = now
            });
            data.Events.Add(new EventItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Date = tomorrow,
                Time = "14:00",
                Title = "Review progres proyek",
                CreatedAt = now + 1
            });

            data.Todos.Add(new TodoItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = "Asistensi Audio Visual",
                Done = false,
                Urgency = "High",
                Order = 1,
                CreatedAt = now
            });
            data.Todos.Add(new TodoItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = "Ngulik FL Studio",
                Done = false,
                Urgency = "Low",
                Order = 2,
                CreatedAt = now + 1
            });

            data.Deadlines = CreateDefaultDeadlines();
            data.Pomodoro = new PomodoroSettings();
            data.Notes = "Catatan cepat auto-save ke data/notes.txt.\n\n• Seret header masing-masing widget untuk memindahkan posisi.\n• Klik kanan widget atau ikon tray untuk reset posisi & startup.";
            return data;
        }

        private static List<DeadlineItem> CreateDefaultDeadlines()
        {
            long now = DateTime.UtcNow.Ticks;
            return new List<DeadlineItem>
            {
                new DeadlineItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = "Kumpul Laporan Praktikum",
                    TargetDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"),
                    CreatedAt = now
                },
                new DeadlineItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = "Presentasi Proyek",
                    TargetDate = DateTime.Today.AddDays(6).ToString("yyyy-MM-dd"),
                    CreatedAt = now + 1
                },
                new DeadlineItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = "Release Demo Track",
                    TargetDate = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd"),
                    CreatedAt = now + 2
                }
            };
        }

        public void Save()
        {
            Save(Data);
        }

        public void Save(WidgetData data)
        {
            lock (_lock)
            {
                try
                {
                    if (!Directory.Exists(_dataDir))
                    {
                        Directory.CreateDirectory(_dataDir);
                    }

                    string json = FormatJson(_serializer.Serialize(data));
                    string tmpPath = _jsonPath + ".tmp";
                    File.WriteAllText(tmpPath, json, Encoding.UTF8);
                    if (File.Exists(_jsonPath))
                    {
                        File.Replace(tmpPath, _jsonPath, null);
                    }
                    else
                    {
                        File.Move(tmpPath, _jsonPath);
                    }

                    File.WriteAllText(_notesTxtPath, data.Notes ?? string.Empty, Encoding.UTF8);
                }
                catch
                {
                    // Ignore transient IO locks during rapid typing
                }
            }
        }

        private static string FormatJson(string json)
        {
            var sb = new StringBuilder();
            bool inQuotes = false;
            int indent = 0;

            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];
                if (ch == '"' && (i == 0 || json[i - 1] != '\\'))
                {
                    inQuotes = !inQuotes;
                    sb.Append(ch);
                }
                else if (inQuotes)
                {
                    sb.Append(ch);
                }
                else if (ch == '{' || ch == '[')
                {
                    sb.Append(ch);
                    sb.AppendLine();
                    indent++;
                    sb.Append(' ', indent * 2);
                }
                else if (ch == '}' || ch == ']')
                {
                    sb.AppendLine();
                    indent = Math.Max(0, indent - 1);
                    sb.Append(' ', indent * 2);
                    sb.Append(ch);
                }
                else if (ch == ',')
                {
                    sb.Append(ch);
                    sb.AppendLine();
                    sb.Append(' ', indent * 2);
                }
                else if (ch == ':')
                {
                    sb.Append(": ");
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }
    }
}

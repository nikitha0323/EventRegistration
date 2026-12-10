using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EventRegistration.Client.Avalonia
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _api = new()
        {
            BaseAddress = new Uri("https://localhost:7048/")
        };

        private readonly ComboBox _entity = new()
        {
            ItemsSource = new[]
            {
                "Venues", "Attendees", "Events",
                "Registrations", "EventTypes", "Configurations"
            },
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        private readonly TextBox _search = new()
        {
            Watermark = "Search name, email, title, or address"
        };

        private readonly TextBlock _status = new()
        {
            TextWrapping = global::Avalonia.Media.TextWrapping.Wrap
        };

        private readonly StackPanel _editor = new() { Spacing = 6 };
        private readonly ListBox _records = new() { Height = 200 };
        private readonly Dictionary<string, TextBox> _fields = new();

        private Button _save = null!;
        private Button _delete = null!;
        private bool _busy;

        private string Entity => _entity.SelectedItem as string ?? "Venues";

        private bool ReadOnly =>
            Entity == "EventTypes" || Entity == "Configurations";

        public MainWindow()
        {
            global::Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
            Title = "Event Registration — Desktop";
            Width = 850;
            Height = 850;

            var root = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 10
            };

            root.Children.Add(new TextBlock
            {
                Text = "Event Registration",
                FontSize = 26
            });

            root.Children.Add(new TextBlock
            {
                Text = "Choose a table, load records, then select one to edit."
            });

            root.Children.Add(_entity);
            root.Children.Add(_search);

            var toolbar = new WrapPanel();
            AddButton(toolbar, "Load All", () => LoadAsync(false));
            AddButton(toolbar, "Search / Filter", () => LoadAsync(true));
            AddButton(toolbar, "Find by ID", FindAsync);
            AddButton(toolbar, "New / Clear", () =>
            {
                ClearFields();
                _records.SelectedItem = null;
                return Task.CompletedTask;
            });

            root.Children.Add(toolbar);
            root.Children.Add(_records);
            root.Children.Add(_editor);

            var actions = new WrapPanel();
            _save = AddButton(actions, "Save / Register", SaveAsync);
            _delete = AddButton(actions, "Delete / Cancel Registration", DeleteAsync);

            root.Children.Add(actions);
            root.Children.Add(_status);

            Content = new ScrollViewer { Content = root };

            _entity.SelectionChanged += (_, _) =>
            {
                BuildEditor();
                _records.ItemsSource = null;
                _search.Text = "";
                _status.Text = "Click Load All to retrieve records.";
            };

            _records.SelectionChanged += (_, _) =>
            {
                if (_records.SelectedItem is RecordRow row)
                {
                    foreach (var field in _fields)
                    {
                        field.Value.Text =
                            row.Data[field.Key]?.ToString() ?? "";
                    }
                }
            };

            _entity.SelectedIndex = 0;
            Closed += (_, _) => _api.Dispose();
        }

        private Button AddButton(
            Panel panel, string text, Func<Task> action)
        {
            var button = new Button
            {
                Content = text,
                Margin = new Thickness(0, 0, 8, 6)
            };

            button.Click += async (_, _) =>
            {
                if (_busy) return;
                _busy = true;
                IsEnabled = false;

                try
                {
                    await action();
                }
                catch (Exception ex)
                {
                    _status.Text = "Error: " + ex.Message;
                }
                finally
                {
                    IsEnabled = true;
                    _busy = false;
                }
            };

            panel.Children.Add(button);
            return button;
        }

        private void AddField(string key, string label)
        {
            _editor.Children.Add(new TextBlock { Text = label });

            var box = new TextBox { IsReadOnly = ReadOnly };
            _fields[key] = box;
            _editor.Children.Add(box);
        }

        private void BuildEditor()
        {
            _fields.Clear();
            _editor.Children.Clear();

            switch (Entity)
            {
                case "Venues":
                    AddField("venueId", "Venue ID — leave blank when adding");
                    AddField("name", "Name");
                    AddField("address", "Address");
                    break;

                case "Attendees":
                    AddField("attendeeId", "Attendee ID — leave blank when adding");
                    AddField("name", "Name");
                    AddField("email", "Email");
                    break;

                case "Events":
                    AddField("eventId", "Event ID — leave blank when adding");
                    AddField("title", "Title");
                    AddField("description", "Description");
                    AddField("date", "Date and time — example: 2027-01-15T15:00");
                    AddField("eventTypeId", "Event type ID — see EventTypes");
                    AddField("venueId", "Venue ID — see Venues");
                    break;

                case "Registrations":
                    AddField("attendeeId", "Attendee ID — see Attendees");
                    AddField("eventId", "Event ID — see Events");
                    AddField("registrationDate", "Registration date — set automatically");
                    _fields["registrationDate"].IsReadOnly = true;
                    break;

                case "EventTypes":
                    AddField("eventTypeId", "Event type ID");
                    AddField("name", "Name");
                    _fields["eventTypeId"].IsReadOnly = false;
                    break;

                case "Configurations":
                    AddField("appConfigurationId", "Configuration ID");
                    AddField("settingName", "Setting name");
                    AddField("settingValue", "Setting value");
                    _fields["appConfigurationId"].IsReadOnly = false;
                    break;
            }

            _save.IsEnabled = !ReadOnly;
            _delete.IsEnabled = !ReadOnly;
        }

        private void ClearFields()
        {
            foreach (var field in _fields.Values)
            {
                field.Text = "";
            }

            _status.Text = ReadOnly
                ? "Enter an ID and click Find by ID, or click Load All."
                : "Enter values, then click Save / Register.";
        }

        private string Value(string key) =>
            _fields[key].Text?.Trim() ?? "";

        private string PrimaryKey => Entity switch
        {
            "Venues" => "venueId",
            "Attendees" => "attendeeId",
            "Events" => "eventId",
            "EventTypes" => "eventTypeId",
            "Configurations" => "appConfigurationId",
            _ => "attendeeId"
        };

        private int PositiveId(string key)
        {
            if (!int.TryParse(Value(key), out var id) || id <= 0)
            {
                throw new InvalidOperationException(
                    "Enter a valid positive number for " + key + ".");
            }

            return id;
        }

        private string RecordPath()
        {
            if (Entity == "Registrations")
            {
                return $"api/{Entity}/{PositiveId("attendeeId")}/{PositiveId("eventId")}";
            }

            return $"api/{Entity}/{PositiveId(PrimaryKey)}";
        }

        private async Task LoadAsync(bool filter)
        {
            var url = $"api/{Entity}";

            if (filter && Entity == "Registrations")
            {
                var query = new List<string>();

                if (Value("attendeeId") != "")
                    query.Add($"attendeeId={PositiveId("attendeeId")}");

                if (Value("eventId") != "")
                    query.Add($"eventId={PositiveId("eventId")}");

                if (query.Count > 0)
                    url += "?" + string.Join("&", query);
            }
            else if (filter && !ReadOnly &&
                     !string.IsNullOrWhiteSpace(_search.Text))
            {
                url += "?search=" + Uri.EscapeDataString(_search.Text);
            }

            using var response = await _api.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(body);

            var array = JsonNode.Parse(body)!.AsArray();
            var rows = array
                .OfType<JsonObject>()
                .Select(item => new RecordRow(item))
                .ToList();

            _records.ItemsSource = rows;
            _status.Text = $"{rows.Count} record(s) loaded.";
        }

        private async Task FindAsync()
        {
            using var response = await _api.GetAsync(RecordPath());

            if (!response.IsSuccessStatusCode)
            {
                _status.Text = "Record not found or request failed.";
                return;
            }

            var body = await response.Content.ReadAsStringAsync();
            var item = JsonNode.Parse(body)!.AsObject();
            var row = new RecordRow(item);

            _records.ItemsSource = new[] { row };
            _records.SelectedItem = row;
            _status.Text = "Record retrieved by ID.";
        }

        private async Task SaveAsync()
        {
            if (ReadOnly) return;

            var payload = new JsonObject();

            foreach (var field in _fields)
            {
                var key = field.Key;

                if (key == "registrationDate") continue;
                if (Entity != "Registrations" && key == PrimaryKey) continue;

                if (key.EndsWith("Id"))
                {
                    payload[key] = PositiveId(key);
                }
                else if (key == "date")
                {
                    if (!DateTime.TryParse(
                        Value(key), CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date))
                    {
                        throw new InvalidOperationException(
                            "Enter a date such as 2027-01-15T15:00.");
                    }

                    payload[key] = date.ToString(
                        "s", CultureInfo.InvariantCulture);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(Value(key)))
                        throw new InvalidOperationException(
                            "Please complete " + key + ".");

                    payload[key] = Value(key);
                }
            }

            var adding = Entity == "Registrations" ||
                         string.IsNullOrWhiteSpace(Value(PrimaryKey));

            using var content = new StringContent(
                payload.ToJsonString(), Encoding.UTF8, "application/json");

            using var response = adding
                ? await _api.PostAsync($"api/{Entity}", content)
                : await _api.PutAsync(RecordPath(), content);

            if (!response.IsSuccessStatusCode)
            {
                _status.Text = "Save failed: " +
                    await response.Content.ReadAsStringAsync();
                return;
            }

            ClearFields();
            await LoadAsync(false);
            _status.Text = "Saved successfully.";
        }

        private async Task DeleteAsync()
        {
            if (ReadOnly) return;

            using var response = await _api.DeleteAsync(RecordPath());

            if (!response.IsSuccessStatusCode)
            {
                _status.Text = "Delete failed: " +
                    await response.Content.ReadAsStringAsync();
                return;
            }

            ClearFields();
            await LoadAsync(false);
            _status.Text = "Deleted successfully.";
        }

        private sealed class RecordRow
        {
            public JsonObject Data { get; }

            public RecordRow(JsonObject data)
            {
                Data = data;
            }

            public override string ToString()
            {
                return string.Join(" | ", Data.Select(
                    item => $"{item.Key}: {item.Value}"));
            }
        }
    }
}
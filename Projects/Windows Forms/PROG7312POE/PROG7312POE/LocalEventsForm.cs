using MaterialSkin.Controls;
using MaterialSkin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROG7312POE
{
    public partial class LocalEventsForm : MaterialForm
    {
        private List<Event> events;
        private Dictionary<string, List<Event>> categoryEventMap;
        private Queue<Event> eventQueue;
        private SortedDictionary<DateTime, List<Event>> sortedEvents;
        private HashSet<string> uniqueCategories;

        public LocalEventsForm()
        {
            InitializeComponent();
            LoadEvents();
            //Initialize MaterialSkin Manager
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;

            //customize color scheme
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Green900,        // Dark green as the primary color
                Primary.Green700,        // Slightly lighter dark green
                Primary.Green500,        // Lighter green
                Accent.Lime200,          // Lime green accent color
                TextShade.WHITE          // White text color for contrast
            );

            // Apply styles to the buttons
            materialButton1.BackColor = Color.FromArgb(46, 125, 50);  // Dark green
            materialButton1.ForeColor = Color.White;
            materialButton2.BackColor = Color.FromArgb(46, 125, 50);  // Same dark green
            materialButton2.ForeColor = Color.White;
        }

        private void LoadEvents()
        {
            events = new List<Event>
            {
                new Event { Title = "Community Cleanup", Date = DateTime.Now.AddDays(7), Category = "Community", Description = "Join us for a community cleanup." },
                new Event { Title = "Farmers Market", Date = DateTime.Now.AddDays(14), Category = "Market", Description = "Visit the local farmers market." },
                new Event { Title = "Music Festival", Date = DateTime.Now.AddDays(21), Category = "Music", Description = "Enjoy live music from local bands." },
                new Event { Title = "Art Exhibition", Date = DateTime.Now.AddDays(28), Category = "Art", Description = "Discover local artists and their works." },
                new Event { Title = "Charity Run", Date = DateTime.Now.AddDays(35), Category = "Sports", Description = "Participate in a 5k charity run for a good cause." },
                new Event { Title = "Book Fair", Date = DateTime.Now.AddDays(42), Category = "Books", Description = "Browse books from local and international authors." },
                new Event { Title = "Food Truck Festival", Date = DateTime.Now.AddDays(49), Category = "Food", Description = "Sample gourmet food from popular food trucks." },
                new Event { Title = "Tech Conference", Date = DateTime.Now.AddDays(56), Category = "Technology", Description = "Learn about the latest tech trends and innovations." },
                new Event { Title = "Film Screening", Date = DateTime.Now.AddDays(63), Category = "Film", Description = "Watch an exclusive screening of an indie film." },
                new Event { Title = "Yoga in the Park", Date = DateTime.Now.AddDays(70), Category = "Health", Description = "Join us for a relaxing yoga session in the park." }

            };

            InitializeDataStructures();
            DisplayEvents(events);
        }

        private void InitializeDataStructures()
        {
            categoryEventMap = new Dictionary<string, List<Event>>();
            eventQueue = new Queue<Event>();
            sortedEvents = new SortedDictionary<DateTime, List<Event>>();
            uniqueCategories = new HashSet<string>();

            foreach (var evt in events)
            {
                // Category Map
                if (!categoryEventMap.ContainsKey(evt.Category))
                {
                    categoryEventMap[evt.Category] = new List<Event>();
                }
                categoryEventMap[evt.Category].Add(evt);

                // Event Queue
                eventQueue.Enqueue(evt);

                // Sorted Events
                if (!sortedEvents.ContainsKey(evt.Date.Date))
                {
                    sortedEvents[evt.Date.Date] = new List<Event>();
                }
                sortedEvents[evt.Date.Date].Add(evt);

                // Unique Categories
                uniqueCategories.Add(evt.Category);
            }
        }

        private void DisplayEvents(List<Event> eventsToDisplay)
        {
            materialListView1.Items.Clear();
            foreach (var evt in eventsToDisplay)
            {
                ListViewItem item = new ListViewItem(evt.Title);
                item.SubItems.Add(evt.Date.ToShortDateString());
                item.SubItems.Add(evt.Category);
                item.SubItems.Add(evt.Description);
                materialListView1.Items.Add(item);
            }
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
                // Ensure the search term is not null and properly trimmed
                string searchTerm = materialTextBox1.Text?.ToLower().Trim();

                if (string.IsNullOrEmpty(searchTerm))
                {
                    // Optionally, display all events if no search term is entered
                    DisplayEvents(events);
                    return;
                }

                // Ensure properties are not null to avoid null reference exceptions
                var filteredEvents = events.Where(evt =>
                    (evt.Title?.ToLower().Contains(searchTerm) ?? false) ||
                    (evt.Category?.ToLower().Contains(searchTerm) ?? false) ||
                    (evt.Description?.ToLower().Contains(searchTerm) ?? false)
                ).ToList();

                DisplayEvents(filteredEvents);

                // Get and display recommendations
                var recommendations = GetRecommendations(searchTerm);
                if (recommendations != null && recommendations.Any())
                {
                    DisplayRecommendations(recommendations);
                }
        }

        private List<Event> GetRecommendations(string searchTerm)
        {
            List<Event> recommendations = new List<Event>();

            // Recommendations based on category
            foreach (var category in uniqueCategories)
            {
                if (category.ToLower().Contains(searchTerm))
                {
                    recommendations.AddRange(categoryEventMap[category]);
                }
            }

            // If no recommendations based on category, suggest upcoming events
            if (!recommendations.Any())
            {
                recommendations = eventQueue.Where(evt => evt.Date >= DateTime.Now).Take(3).ToList();
            }

            return recommendations.Distinct().ToList();
        }

        private void DisplayRecommendations(List<Event> recommendations)
        {
            if (recommendations.Any())
            {
                string message = "Recommended Events:\n";
                foreach (var evt in recommendations)
                {
                    message += $"{evt.Title} on {evt.Date.ToShortDateString()}\n";
                }
                MessageBox.Show(message, "Event Recommendations");
            }
            else
            {
                MessageBox.Show("No recommendations found.", "Event Recommendations");
            }
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

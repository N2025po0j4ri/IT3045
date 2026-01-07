using System.Windows.Forms;

namespace POOJARNA_Asychronous_Programming_Application
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Nirupama Poojari
        private void browse_btn_Click(object sender, EventArgs e)
        {
            DialogResult result = this.openFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName.Split("\\").LastOrDefault();
            }
        }

        // Nirupama Poojari
        private void browse_btn2_Click(object sender, EventArgs e)
        {
            DialogResult result2 = this.openFileDialog2.ShowDialog();

            if (result2 == DialogResult.OK)
            {
                textBox2.Text = openFileDialog2.FileName.Split("\\").LastOrDefault();
            }
        }

        // Nirupama Poojari
        private async void submit_btn_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            var file = openFileDialog1.FileName;
            var file2 = openFileDialog2.FileName;
            // We'll need to handle the listBox population ourselves
            if (!string.IsNullOrEmpty(file))
            {
                await ReadBook(file, listBox1);
            }
            if (!string.IsNullOrEmpty(file2))
            {
                await ReadBook(file2, listBox2);
            }
        }

        // Nirupama Poojari
        private async Task ReadBook(string filename, ListBox targetListBox) {

            string[] lines = await File.ReadAllLinesAsync(filename);

            var cleanedWords = lines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .SelectMany(line => line
                    .Trim()
                    .Replace(",", "")
                    .Replace(".", "")
                    .Replace("'", "")
                    .Replace("\"", "")
                    .Replace(";", "")
                    .Replace(":", "")
                    .Replace("!", "")
                    .Replace("?", "")
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Select(word => word == "I" ? "I" : word.ToLower()) // preserve capital I
                .Where(word => word.Length > 1 || word == "a" || word == "I"); // only allow a and I

            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (var word in cleanedWords)
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else
                    wordCount[word] = 1;
            }

            var top10 = wordCount
                .OrderByDescending(kv => kv.Value)
                .Take(10)
                .ToList();

            targetListBox.Items.Clear();
            foreach (var kv in top10)
            {
                targetListBox.Items.Add($"{kv.Key} - {kv.Value}");
            }
        }

        // Nirupama Poojari
        private void exit_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

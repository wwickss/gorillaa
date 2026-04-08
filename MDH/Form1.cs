using System.Text.Json.Nodes;

namespace MDH;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    
    private async void Form1_Load(object sender, EventArgs e) {
        HttpClient client = new HttpClient();

        string json = await client.GetStringAsync("https://mhd.adamhojer.cz/lines");

        JsonNode lines = JsonNode.Parse(json);
    
        foreach (var line in lines.AsArray())
        {
            comboBox2.Items.Add(line);
        }

        string dalsiJson = await client.GetStringAsync("https://mhd.adamhojer.cz/stops");

        JsonNode stops = JsonNode.Parse(dalsiJson);

        var stops_data = stops.AsArray().Select(stop => new
        {
            Id = stop["unique_id"].ToString(),
            Name = stop["stop_name"].ToString()
        }).ToList();

        zastavky.DataSource = stops_data;
    }

    private void label1_Click(object sender, EventArgs e)
    {
        
    }

    private void label2_Click(object sender, EventArgs e)
    {
        
    }

    private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        throw new System.NotImplementedException();
    }
}
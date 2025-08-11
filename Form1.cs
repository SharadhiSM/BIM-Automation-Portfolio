using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using SD = System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using TSM=Tekla.Structures.Model;
using Tekla.Structures.Plugins;
using TSG = Tekla.Structures.Geometry3d;
using TSMU=Tekla.Structures.Model.UI;
using Tekla.Structures.Model.UI;
using Tekla.Structures.ModelInternal;


// Real code is replaced with a mock for demo purposes

namespace MemberListPlugin
{
    public partial class Form1 : Form
    {
        private List<BeamData> allParts = new List<BeamData>();
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void LoadPartNames()
        {
            Model model = new Model();
            if (!model.GetConnectionStatus())
            {
                MessageBox.Show("Cannot connect to model.");
                return;
            }

            HashSet<string> partNames = new HashSet<string>();  // To avoid duplicates

            ModelObjectEnumerator allObjects = model.GetModelObjectSelector().GetAllObjects();

            while (allObjects.MoveNext())
            {
                if (allObjects.Current is Part part)
                {
                    string name = "";
                    part.GetReportProperty("NAME", ref name);
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        partNames.Add(name.Trim());
                    }
                }
            }

            // Sort and load into ComboBox
            comboPartType.Items.Clear();

        
            comboPartType.Items.Add("ALL");

            // ✅ Add "ALL" as the first option & Default
        }
        
        

        private void Form1_Load(object sender, EventArgs e)
        {
           
            LoadPartNames();

           //This part adds the unit selection, clears the grid view & gives the fresh output as per the selection

            dataGridViewBeams.MouseDown += dataGridViewBeams_MouseDown;
            checkApplyLengthFilter.CheckedChanged += checkApplyLengthFilter_CheckedChanged;
        }

        private DataGridViewRow rightClickedRow;

        private void dataGridViewBeams_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dataGridViewBeams.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dataGridViewBeams.ClearSelection();
                    rightClickedRow = dataGridViewBeams.Rows[hit.RowIndex];
                    rightClickedRow.Selected = true;
                  
                }
            }
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            string selectedPartType = comboPartType.SelectedItem?.ToString().Trim().ToUpper();

            Model model = new Model();
            List<BeamData> memberList = new List<BeamData>();

            ModelObjectEnumerator objects = model.GetModelObjectSelector().GetAllObjects();

            while (objects.MoveNext())
            {
                if (objects.Current is Part part)
                {
                    string partName = part.Name?.Trim().ToUpper();

                
                 //  Loop through model parts
	        //   Apply selected type filter
     		//   Get properties: Name, Profile, Material, Length, Weight, Volume, Position
		//   Add to list
		// Group similar items and count quantities
		// Sort list by position
		// Populate profile and material filter dropdowns

            DisplayTableWithUpdatedUnits();
        }

        List<BeamData> filteredParts = new List<BeamData>();

        private string FormatLength(double lengthInMm)
        {
          	 // Convert length in millimeters (lengthInMm) to the unit selected in comboUnits.
	 	 // Supported units:
		//   - m: meters (mm ÷ 1000)
		//   - inches: decimal inches (mm ÷ 25.4)
		//   - feet-inches: feet and inches format (e.g., 5′ 7.25″)
		//   - mm: millimeters (default)
		// Returns the converted length as a string with 2 decimal places.
        }

        private string FormatWeight(double weightInKg)
        {
            /// <summary>
		/// Formats a weight value in kilograms into the unit selected in <c>comboWeightUnits</c>.
		/// </summary>
		/// <param name="weightInKg">The weight value in kilograms.</param>
		/// <returns>
		/// A string representing the formatted weight in the selected unit:
		/// <list type="bullet">
		///   <item>
		///     <description><c>ton</c> — metric tons (kilograms divided by 1000).</description>
		///   </item>
		///   <item>
		///     <description><c>lbs</c> — pounds (kilograms multiplied by 2.20462).</description>
		///   </item>
		///   <item>
		///     <description><c>kg</c> — kilograms (default case, returns the original value).</description>
		///   </item>
		/// </list>
		/// </returns>
        }

        private string FormatVolume(double volumeInMm3)
        {
		/// <summary>
		/// Formats a volume value in cubic millimeters into the unit selected in <c>comboVolumeUnits</c>.
		/// </summary>
		/// <param name="volumeInMm3">The volume value in cubic millimeters.</param>
		/// <returns>
		/// A string representing the formatted volume in the selected unit:
		/// <list type="bullet">
		///   <item>
		///     <description><c>m3</c> — cubic meters (mm³ divided by 1,000,000,000).</description>
		///   </item>
		///   <item>
		///     <description><c>in3</c> — cubic inches (mm³ divided by 16,387.064).</description>
		///   </item>
		///   <item>
		///     <description><c>ft3</c> — cubic feet (mm³ divided by 28,316,846.6).</description>
		///   </item>
		///   <item>
		///     <description><c>mm3</c> — cubic millimeters (default case, returns the original value).</description>
		///   </item>
		/// </list>
		/// </returns>
        }

        private void DisplayTableWithUpdatedUnits()
        // Display
        {  
            dataGridViewBeams.Rows.Clear();
            dataGridViewBeams.Columns.Clear();

            // Add Position, Profile, Material, length(as per selected unit), Weight(as per selected unit), Volume(as per selected unit)

            dataGridViewBeams.Columns.Add("Qty", "Qty");

            foreach (var b in filteredParts)
            {
                int rowIndex = dataGridViewBeams.Rows.Add(
                    b.Position,
                    b.Name,
                    b.Profile,
                    b.Material,
                    FormatLength(b.Length),
                    FormatWeight(b.Weight),
                    FormatVolume(b.Volume),
                    b.Qty

);

                // 🔗 Store model object in the row's Tag (optional: use Dictionary or cache if not already available)
                Part part = FindPartByPosition(b.Position);  // You can create this helper method
                if (part != null)
                    dataGridViewBeams.Rows[rowIndex].Tag = part;

            }



            int totalQty = filteredParts.Sum(g => g.Qty);

            double totalLength = filteredParts.Sum(g => g.Length);
            string totalLengthStr = FormatLength(totalLength);

            double totalWeight = filteredParts.Sum(g => g.Weight);
            string totalWeightStr = FormatWeight(totalWeight);

            double totalVolume = filteredParts.Sum(g => g.Volume);
            string totalVolumeStr = FormatVolume(totalVolume);

            // Option 1: Add total as a summary row in the grid
            dataGridViewBeams.Rows.Add("", "", "", "Total", totalLengthStr, totalWeightStr, totalVolumeStr, totalQty);

            //lblTotalQty.Text = $"Total Quantity: {totalQty}";

            //MessageBox.Show($"Loaded {filteredParts.Count} members.");
        }

        private Part FindPartByPosition(string position)
        {
            Model model = new Model();
            if (!model.GetConnectionStatus()) return null;

            ModelObjectEnumerator allObjects = model.GetModelObjectSelector().GetAllObjects();

            while (allObjects.MoveNext())
            {
                if (allObjects.Current is Part part)
                {
                    string pos = "";
                    part.GetReportProperty("PART_POS", ref pos);

                    if (pos.Trim().Equals(position.Trim(), StringComparison.OrdinalIgnoreCase))
                        return part;
                }
            }
            return null;
        }


        public class BeamPositionComparer : IComparer<BeamData>
        {
            public int Compare(BeamData x, BeamData y)
            {
                // Compare the Position number & rearrange the rows in order 
            }
        }

        private void comboUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Re-bind the table using the new unit
            DisplayTableWithUpdatedUnits();
        }

        public class BeamData
        {
            public string Name { get; set; }
            public string Profile { get; set; }
            public string Material { get; set; }
            public double Length { get; set; }
            public double Weight { get; set; }
            public double Volume { get; set; }
            public string Position { get; set; }
            public int Qty { get; set; }
        }

        private void comboPartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyCombinedFilters();
        }

        private void dataGridViewBeams_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Get the clicked row
            DataGridViewRow row = dataGridViewBeams.Rows[e.RowIndex];

            string positionNumber = row.Cells["Position"].Value?.ToString();

            if (string.IsNullOrEmpty(positionNumber) || positionNumber == "Total")
                return;

            // Search model for matching parts
            

            ModelObjectEnumerator allObjects = model.GetModelObjectSelector().GetAllObjects();
            List<ModelObject> matchingObjects = new List<ModelObject>();

            while (allObjects.MoveNext())
            {
                if (allObjects.Current is Part part)
                {
                    string pos = "";
                    part.GetReportProperty("PART_POS", ref pos);

                    if (pos.Trim().ToUpper() == positionNumber.Trim().ToUpper())
                    {
                        matchingObjects.Add(part);
                    }
                }
            }

            if (matchingObjects.Count == 0)
            {
                MessageBox.Show($"No members found in model with position: {positionNumber}");
                return;
            }

            // Select those objects in the model
            
            MessageBox.Show($"{matchingObjects.Count} members selected in model for position: {positionNumber}");
        }

        private void ApplyProfileMaterialFilter()
        {
            //Check the selection in Position & material & rearrange the rows 

            filteredParts.Sort(new BeamPositionComparer());

            DisplayTableWithUpdatedUnits();  
        }

        private void ApplyCombinedFilters()
        {
            //Applies all the filter methods in single method to work simultaneously
            DisplayTableWithUpdatedUnits();
        }




        private void btnExport_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewBeams.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                Title = "Save Member List",
                FileName = "MemberList.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName))
                    {
                        // Write headers
                        

                        // Write rows
                        
                    }

                    MessageBox.Show("CSV exported successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting CSV: " + ex.Message);
                }
            }

        }

        private void checkApplyLengthFilter_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = checkApplyLengthFilter.Checked;
            numericMinLength.Enabled = enabled;
            numericMaxLength.Enabled = enabled;
            ApplyCombinedFilters();
        }

        private void btnApplyLengthFilter_Click(object sender, EventArgs e)
        {
            ApplyCombinedFilters();
        }

        private void comboUnits_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ApplyCombinedFilters();
        }

        private void comboWeightUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyCombinedFilters();
        }

        private void comboVolumeUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyCombinedFilters();
        }

        private void dataGridViewBeams_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}

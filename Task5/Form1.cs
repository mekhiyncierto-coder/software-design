using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CustomDescendingOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnSort_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Parse the input string into an array
                int[] originalArray = txtInput.Text.Split(',')
                                               .Select(x => int.Parse(x.Trim()))
                                               .ToArray();

                // 2. Display the Original array in the first ListBox
                listBoxResults1.Items.Clear();
                foreach (int n in originalArray)
                {
                    listBoxResults1.Items.Add(n);
                }

                // 3. Object-Oriented Approach: Create the object and sort
                // We create a copy so the 'originalArray' stays original for display
                DescendingSorter sorter = new DescendingSorter((int[])originalArray.Clone());
                sorter.ApplySort();

                // 4. Display the Sorted result in the second ListBox
                listBoxResults2.Items.Clear();

                foreach (int n in sorter.Data)
                {
                    listBoxResults2.Items.Add(n);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid integers separated by commas.", "Input Error");
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all inputs and outputs
            txtInput.Clear();
            listBoxResults1.Items.Clear();
            listBoxResults2.Items.Clear();
            txtInput.Focus();
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

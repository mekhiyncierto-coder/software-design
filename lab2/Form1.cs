namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private long Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            return n * Factorial(n - 1);
        }
        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;
            return n * RecursiveFactorial(n - 1);
        }
        //task 1 - recursive factorial
        private void btnCalculateFactorial_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFactorialInput.Text))
                {
                    MessageBox.Show("Please enter a number.", "Input Required");
                    return;
                }

                if (!int.TryParse(txtFactorialInput.Text, out int number))
                {
                    MessageBox.Show("Please enter a valid whole number.", "Invalid Input");
                    return;
                }

                if (number < 0)
                {
                    MessageBox.Show("Please enter a non-negative integer.", "Invalid Input");
                    return;
                }

                int result = RecursiveFactorial(number);
                lblResult.Text = $"Factorial: {result}";
            }
            catch (OverflowException)
            {
                MessageBox.Show("Number is too large to compute factorial.", "Overflow Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error");
            }
        }
        //task 2 - recursive sum of an array method
        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return numbers[n] + RecursiveSum(numbers, n - 1);
        }
        //task 2 - recursive sum of an array
        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArrayInput.Text))
                {
                    MessageBox.Show("Please enter at least one number.", "Input Required");
                    return;
                }

                int[] numbers = txtArrayInput.Text
                    .Split(',')
                    .Select(s => {
                        if (!int.TryParse(s.Trim(), out int val))
                            throw new FormatException($"'{s.Trim()}' is not a valid integer.");
                        return val;
                    })
                    .ToArray();

                if (numbers.Length == 0)
                {
                    MessageBox.Show("No valid numbers found.", "Input Error");
                    return;
                }

                int result = RecursiveSum(numbers, numbers.Length - 1);
                lblSumResult.Text = $"Sum: {result}";
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Invalid input: {ex.Message}\nUse comma-separated integers (e.g. 10, 5, 20, 3).", "Format Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error");
            }
        }
        //task 3.1 - recursive Fibonacci method
        private int Fibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        private void btnFindFibonacci_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtFibonacciInput.Text, out int n) && n >= 0)
            {
                int result = Fibonacci(n);
                lblFibonacciResult.Text = $"Fibonacci({n}) = {result}";
            }
            else
            {
                MessageBox.Show("Please enter a valid non-negative integer.", "Invalid Input");
            }
        }

        //task 3.2 - recursive power method
        private double Power(double baseVal, int exponent)
        {
            if (exponent == 0)
                return 1;
            if (exponent < 0)
                return 1.0 / Power(baseVal, -exponent);
            return baseVal * Power(baseVal, exponent - 1);
        }
        private void btnCalculatePower_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtBase.Text, out double baseVal) &&
                int.TryParse(txtExponent.Text, out int exp))
            {
                double result = Power(baseVal, exp);
                lblPowerResult.Text = $"Result of x^n: {result}";
            }
            else
            {
                MessageBox.Show("Please enter a valid base (decimal) and exponent (integer).", "Invalid Input");
            }
        }
    }
}


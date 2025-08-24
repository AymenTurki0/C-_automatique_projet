using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using RL_automatique.Core;

namespace RL_automatique
{
    public partial class AnalysisWindow : Window
    {
        private TransferFunction transferFunction;
        private TransferFunctionAnalyzer analyzer;
        private TransferFunctionAnalyzer.AnalysisResult analysisResult;

        public AnalysisWindow(TransferFunction tf, TransferFunctionAnalyzer tfAnalyzer)
        {
            InitializeComponent();
            transferFunction = tf;
            analyzer = tfAnalyzer;
            
            // Make window draggable
            this.MouseLeftButtonDown += (sender, e) => this.DragMove();
            
            // Perform analysis and display results
            PerformAnalysisAndDisplay();
        }

        private async void PerformAnalysisAndDisplay()
        {
            try
            {
                // Perform analysis
                analysisResult = await analyzer.AnalyzeAsync(transferFunction);
                
                // Display results
                DisplayResults();
                
                StatusText.Text = "Analysis completed successfully";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Analysis error: {ex.Message}";
                MessageBox.Show($"Error during analysis: {ex.Message}", "Analysis Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayResults()
        {
            // Transfer Function Display
            TransferFunctionText.Text = transferFunction.ToString();

            // System Properties
            var systemProps = new StringBuilder();
            systemProps.AppendLine($"System Order: {transferFunction.SystemOrder}");
            systemProps.AppendLine($"Numerator Order: {transferFunction.NumeratorOrder}");
            systemProps.AppendLine($"Denominator Order: {transferFunction.DenominatorOrder}");
            systemProps.AppendLine($"DC Gain: {analysisResult.DCGain:F4}");
            SystemPropertiesText.Text = systemProps.ToString();

            // Stability Analysis
            var stabilityInfo = new StringBuilder();
            stabilityInfo.AppendLine($"System Status: {(analysisResult.IsStable ? "✅ STABLE" : "❌ UNSTABLE")}");
            stabilityInfo.AppendLine();
            
            if (analysisResult.IsStable)
            {
                stabilityInfo.AppendLine("✓ All poles are inside the unit circle");
                stabilityInfo.AppendLine("✓ System will converge to steady state");
            }
            else
            {
                stabilityInfo.AppendLine("✗ One or more poles outside unit circle");
                stabilityInfo.AppendLine("✗ System may exhibit unstable behavior");
            }
            
            // Check for marginal stability
            bool marginallyStable = false;
            foreach (var pole in analysisResult.Poles)
            {
                if (Math.Abs(pole.Magnitude - 1.0) < 0.001)
                {
                    marginallyStable = true;
                    break;
                }
            }
            
            if (marginallyStable)
            {
                stabilityInfo.AppendLine("⚠️ Warning: Marginally stable poles detected");
            }
            
            StabilityText.Text = stabilityInfo.ToString();

            // Poles and Zeros
            var polesZeros = new StringBuilder();
            polesZeros.AppendLine($"Poles ({analysisResult.Poles.Length}):");
            for (int i = 0; i < analysisResult.Poles.Length; i++)
            {
                var pole = analysisResult.Poles[i];
                var magnitude = pole.Magnitude;
                var angle = pole.Phase * 180 / Math.PI;
                polesZeros.AppendLine($"  P{i + 1}: {pole.Real:F4} + j{pole.Imaginary:F4}");
                polesZeros.AppendLine($"       |P{i + 1}| = {magnitude:F4}, ∠P{i + 1} = {angle:F1}°");
            }
            
            polesZeros.AppendLine();
            polesZeros.AppendLine($"Zeros ({analysisResult.Zeros.Length}):");
            for (int i = 0; i < analysisResult.Zeros.Length; i++)
            {
                var zero = analysisResult.Zeros[i];
                var magnitude = zero.Magnitude;
                var angle = zero.Phase * 180 / Math.PI;
                polesZeros.AppendLine($"  Z{i + 1}: {zero.Real:F4} + j{zero.Imaginary:F4}");
                polesZeros.AppendLine($"       |Z{i + 1}| = {magnitude:F4}, ∠Z{i + 1} = {angle:F1}°");
            }
            
            PolesZerosText.Text = $"Total: {analysisResult.Poles.Length} poles, {analysisResult.Zeros.Length} zeros";
            PolesZerosDetailText.Text = polesZeros.ToString();

            // Performance Metrics
            var performance = new StringBuilder();
            performance.AppendLine("Step Response Characteristics:");
            performance.AppendLine($"• Steady-state value: {analysisResult.StepResponse.SteadyStateValue:F4}");
            performance.AppendLine($"• Overshoot: {analysisResult.StepResponse.Overshoot:F2}%");
            performance.AppendLine($"• Settling time: {analysisResult.StepResponse.SettlingTime} samples");
            performance.AppendLine();
            
            performance.AppendLine("System Classification:");
            if (transferFunction.NumeratorOrder < transferFunction.DenominatorOrder)
                performance.AppendLine("• Proper transfer function");
            else if (transferFunction.NumeratorOrder == transferFunction.DenominatorOrder)
                performance.AppendLine("• Bi-proper transfer function");
            else
                performance.AppendLine("• Improper transfer function");
                
            if (transferFunction.DenominatorOrder == 1)
                performance.AppendLine("• First-order system");
            else if (transferFunction.DenominatorOrder == 2)
                performance.AppendLine("• Second-order system");
            else
                performance.AppendLine($"• Higher-order system ({transferFunction.DenominatorOrder}th order)");
            
            PerformanceText.Text = performance.ToString();

            // Complete Summary
            SummaryText.Text = analysisResult.Summary;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = ".txt",
                    FileName = $"TransferFunction_Analysis_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var exportContent = new StringBuilder();
                    exportContent.AppendLine("TRANSFER FUNCTION ANALYSIS EXPORT");
                    exportContent.AppendLine("=================================");
                    exportContent.AppendLine($"Generated: {DateTime.Now}");
                    exportContent.AppendLine();
                    
                    exportContent.AppendLine("TRANSFER FUNCTION:");
                    exportContent.AppendLine(transferFunction.ToString());
                    exportContent.AppendLine();
                    
                    exportContent.AppendLine("ANALYSIS SUMMARY:");
                    exportContent.AppendLine(analysisResult.Summary);
                    exportContent.AppendLine();
                    
                    // Export numerical data
                    exportContent.AppendLine("NUMERICAL DATA:");
                    exportContent.AppendLine("Numerator Coefficients:");
                    exportContent.AppendLine(string.Join(", ", transferFunction.NumeratorCoefficients));
                    exportContent.AppendLine("Denominator Coefficients:");
                    exportContent.AppendLine(string.Join(", ", transferFunction.DenominatorCoefficients));
                    exportContent.AppendLine();
                    
                    exportContent.AppendLine("POLES:");
                    for (int i = 0; i < analysisResult.Poles.Length; i++)
                    {
                        var pole = analysisResult.Poles[i];
                        exportContent.AppendLine($"P{i + 1}: {pole.Real:F6}, {pole.Imaginary:F6}");
                    }
                    exportContent.AppendLine();
                    
                    exportContent.AppendLine("ZEROS:");
                    for (int i = 0; i < analysisResult.Zeros.Length; i++)
                    {
                        var zero = analysisResult.Zeros[i];
                        exportContent.AppendLine($"Z{i + 1}: {zero.Real:F6}, {zero.Imaginary:F6}");
                    }
                    
                    File.WriteAllText(saveDialog.FileName, exportContent.ToString());
                    
                    StatusText.Text = "Analysis results exported successfully";
                    MessageBox.Show("Analysis results exported successfully!", "Export Complete", 
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Export error: {ex.Message}";
                MessageBox.Show($"Error exporting results: {ex.Message}", "Export Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowPlotsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Launch plot window
                var plotWindow = new PlotWindow(analysisResult);
                plotWindow.Show();
                
                StatusText.Text = "Plot window opened";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Plot error: {ex.Message}";
                MessageBox.Show($"Error opening plots: {ex.Message}", "Plot Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Refreshing analysis...";
                
                // Re-perform analysis
                analysisResult = await analyzer.AnalyzeAsync(transferFunction);
                
                // Re-display results
                DisplayResults();
                
                StatusText.Text = "Analysis refreshed successfully";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Refresh error: {ex.Message}";
                MessageBox.Show($"Error refreshing analysis: {ex.Message}", "Refresh Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenFileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filePath = Path.Combine(Environment.CurrentDirectory, "2.cs");
                
                if (File.Exists(filePath))
                {
                    // Try to open with default text editor
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                    
                    StatusText.Text = "Opened 2.cs file";
                }
                else
                {
                    MessageBox.Show("File 2.cs not found. Please run the analysis first to generate the modular code.", 
                                   "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    StatusText.Text = "File 2.cs not found";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"File open error: {ex.Message}";
                MessageBox.Show($"Error opening file: {ex.Message}", "File Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
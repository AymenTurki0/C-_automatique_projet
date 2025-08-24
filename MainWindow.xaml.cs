using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using RL_automatique.Core;

namespace RL_automatique
{
    public partial class MainWindow : Window
    {
        private TransferFunctionAnalyzer analyzer;
        
        public MainWindow()
        {
            InitializeComponent();
            analyzer = new TransferFunctionAnalyzer();
            
            // Make window draggable
            this.MouseLeftButtonDown += (sender, e) => this.DragMove();
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Show loading animation
                LoadingGrid.Visibility = Visibility.Visible;
                StartButton.IsEnabled = false;

                // Parse input
                var numeratorCoeffs = ParseCoefficients(NumeratorTextBox.Text);
                var denominatorCoeffs = ParseCoefficients(DenominatorTextBox.Text);

                if (numeratorCoeffs == null || denominatorCoeffs == null)
                {
                    MessageBox.Show("Please enter valid coefficients (comma-separated numbers)", 
                                  "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create transfer function
                var transferFunction = new TransferFunction(numeratorCoeffs, denominatorCoeffs);

                // Simulate processing delay for visual effect
                await Task.Delay(1000);

                // Launch analysis window
                var analysisWindow = new AnalysisWindow(transferFunction, analyzer);
                analysisWindow.Show();
                
                // Execute modular analysis in file 2.cs
                await analyzer.ExecuteModularAnalysisAsync(transferFunction);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during analysis: {ex.Message}", 
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Hide loading animation
                LoadingGrid.Visibility = Visibility.Collapsed;
                StartButton.IsEnabled = true;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            NumeratorTextBox.Clear();
            DenominatorTextBox.Clear();
            NumeratorTextBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Transfer Function Files (*.tf)|*.tf|All files (*.*)|*.*",
                    DefaultExt = ".tf"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var content = $"NUMERATOR:\n{NumeratorTextBox.Text}\n\nDENOMINATOR:\n{DenominatorTextBox.Text}";
                    File.WriteAllText(saveDialog.FileName, content);
                    
                    MessageBox.Show("Transfer function saved successfully!", 
                                  "Save Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", 
                              "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openDialog = new OpenFileDialog
                {
                    Filter = "Transfer Function Files (*.tf)|*.tf|All files (*.*)|*.*"
                };

                if (openDialog.ShowDialog() == true)
                {
                    var content = File.ReadAllText(openDialog.FileName);
                    var sections = content.Split(new string[] { "DENOMINATOR:" }, StringSplitOptions.None);
                    
                    if (sections.Length >= 2)
                    {
                        var numeratorSection = sections[0].Replace("NUMERATOR:", "").Trim();
                        var denominatorSection = sections[1].Trim();
                        
                        NumeratorTextBox.Text = numeratorSection;
                        DenominatorTextBox.Text = denominatorSection;
                    }
                    
                    MessageBox.Show("Transfer function loaded successfully!", 
                                  "Load Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading file: {ex.Message}", 
                              "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private double[] ParseCoefficients(string input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return null;

                var parts = input.Split(new char[] { ',', ';', ' ' }, 
                                      StringSplitOptions.RemoveEmptyEntries);
                var coefficients = new double[parts.Length];

                for (int i = 0; i < parts.Length; i++)
                {
                    if (!double.TryParse(parts[i].Trim(), out coefficients[i]))
                        return null;
                }

                return coefficients;
            }
            catch
            {
                return null;
            }
        }
    }
}
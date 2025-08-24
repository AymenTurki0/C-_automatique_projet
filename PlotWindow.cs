using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using RL_automatique.Core;

namespace RL_automatique
{
    public partial class PlotWindow : Window
    {
        private TransferFunctionAnalyzer.AnalysisResult analysisResult;

        public PlotWindow(TransferFunctionAnalyzer.AnalysisResult result)
        {
            InitializeComponent();
            analysisResult = result;
            InitializePlots();
        }

        private void InitializeComponent()
        {
            Title = "Transfer Function Plots";
            Width = 1200;
            Height = 800;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;

            var mainGrid = new Grid();
            Content = mainGrid;

            // Background
            var background = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(26, 26, 46)),
                CornerRadius = new CornerRadius(15)
            };
            mainGrid.Children.Add(background);

            // Title bar
            var titleBar = new Border
            {
                Height = 50,
                VerticalAlignment = VerticalAlignment.Top,
                Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                CornerRadius = new CornerRadius(15, 15, 0, 0)
            };
            mainGrid.Children.Add(titleBar);

            var titleGrid = new Grid { Margin = new Thickness(20, 0, 20, 0) };
            titleBar.Child = titleGrid;

            var titleText = new TextBlock
            {
                Text = "📈 Transfer Function Visualization",
                FontFamily = new FontFamily("Segoe UI"),
                FontWeight = FontWeights.Bold,
                FontSize = 18,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleGrid.Children.Add(titleText);

            var closeButton = new Button
            {
                Content = "✕",
                Width = 30,
                Height = 30,
                Background = Brushes.Transparent,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Right,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            closeButton.Click += (s, e) => Close();
            titleGrid.Children.Add(closeButton);

            // Main content area
            var contentArea = new Grid { Margin = new Thickness(20, 70, 20, 20) };
            mainGrid.Children.Add(contentArea);

            contentArea.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            contentArea.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            contentArea.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            contentArea.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Create plot containers
            CreatePlotContainer(contentArea, "Pole-Zero Plot", 0, 0);
            CreatePlotContainer(contentArea, "Step Response", 0, 1);
            CreatePlotContainer(contentArea, "Frequency Response", 1, 0);
            CreatePlotContainer(contentArea, "Impulse Response", 1, 1);

            // Make window draggable
            MouseLeftButtonDown += (s, e) => DragMove();
        }

        private void CreatePlotContainer(Grid parent, string title, int row, int column)
        {
            var container = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(45, 55, 104)),
                CornerRadius = new CornerRadius(10),
                Margin = new Thickness(10)
            };
            Grid.SetRow(container, row);
            Grid.SetColumn(container, column);
            parent.Children.Add(container);

            var containerGrid = new Grid();
            container.Child = containerGrid;

            containerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            containerGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Title
            var titleText = new TextBlock
            {
                Text = title,
                FontFamily = new FontFamily("Segoe UI"),
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Foreground = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                Margin = new Thickness(15, 10, 15, 5)
            };
            Grid.SetRow(titleText, 0);
            containerGrid.Children.Add(titleText);

            // Plot area
            var plotCanvas = new Canvas
            {
                Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)),
                Margin = new Thickness(10, 5, 10, 10)
            };
            Grid.SetRow(plotCanvas, 1);
            containerGrid.Children.Add(plotCanvas);

            plotCanvas.Name = title.Replace(" ", "").Replace("-", "") + "Canvas";
            RegisterName(plotCanvas.Name, plotCanvas);
        }

        private void InitializePlots()
        {
            try
            {
                DrawPoleZeroPlot();
                DrawStepResponse();
                DrawFrequencyResponse();
                DrawImpulseResponse();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing plots: {ex.Message}", "Plot Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawPoleZeroPlot()
        {
            var canvas = FindName("PoleZeroPlotCanvas") as Canvas;
            if (canvas == null) return;

            canvas.SizeChanged += (s, e) =>
            {
                if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
                    RedrawPoleZeroPlot(canvas);
            };
        }

        private void RedrawPoleZeroPlot(Canvas canvas)
        {
            canvas.Children.Clear();
            
            double centerX = canvas.ActualWidth / 2;
            double centerY = canvas.ActualHeight / 2;
            double radius = Math.Min(centerX, centerY) * 0.8;

            // Draw unit circle
            var unitCircle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(160, 174, 192)),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(unitCircle, centerX - radius);
            Canvas.SetTop(unitCircle, centerY - radius);
            canvas.Children.Add(unitCircle);

            // Draw axes
            var realAxis = new Line
            {
                X1 = 20, Y1 = centerY,
                X2 = canvas.ActualWidth - 20, Y2 = centerY,
                Stroke = new SolidColorBrush(Color.FromRgb(160, 174, 192)),
                StrokeThickness = 1
            };
            canvas.Children.Add(realAxis);

            var imagAxis = new Line
            {
                X1 = centerX, Y1 = 20,
                X2 = centerX, Y2 = canvas.ActualHeight - 20,
                Stroke = new SolidColorBrush(Color.FromRgb(160, 174, 192)),
                StrokeThickness = 1
            };
            canvas.Children.Add(imagAxis);

            // Draw poles (X marks)
            foreach (var pole in analysisResult.Poles)
            {
                double x = centerX + pole.Real * radius;
                double y = centerY - pole.Imaginary * radius;

                DrawX(canvas, x, y, Brushes.Red, 8);
            }

            // Draw zeros (O marks)
            foreach (var zero in analysisResult.Zeros)
            {
                double x = centerX + zero.Real * radius;
                double y = centerY - zero.Imaginary * radius;

                DrawO(canvas, x, y, Brushes.Blue, 8);
            }

            // Add legend
            var legendX = new TextBlock
            {
                Text = "× Poles",
                Foreground = Brushes.Red,
                FontSize = 12,
                Margin = new Thickness(10)
            };
            Canvas.SetLeft(legendX, 10);
            Canvas.SetTop(legendX, 10);
            canvas.Children.Add(legendX);

            var legendO = new TextBlock
            {
                Text = "○ Zeros",
                Foreground = Brushes.Blue,
                FontSize = 12,
                Margin = new Thickness(10)
            };
            Canvas.SetLeft(legendO, 10);
            Canvas.SetTop(legendO, 30);
            canvas.Children.Add(legendO);
        }

        private void DrawX(Canvas canvas, double x, double y, Brush brush, double size)
        {
            var line1 = new Line
            {
                X1 = x - size/2, Y1 = y - size/2,
                X2 = x + size/2, Y2 = y + size/2,
                Stroke = brush,
                StrokeThickness = 3
            };
            canvas.Children.Add(line1);

            var line2 = new Line
            {
                X1 = x - size/2, Y1 = y + size/2,
                X2 = x + size/2, Y2 = y - size/2,
                Stroke = brush,
                StrokeThickness = 3
            };
            canvas.Children.Add(line2);
        }

        private void DrawO(Canvas canvas, double x, double y, Brush brush, double size)
        {
            var circle = new Ellipse
            {
                Width = size,
                Height = size,
                Stroke = brush,
                StrokeThickness = 3,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(circle, x - size/2);
            Canvas.SetTop(circle, y - size/2);
            canvas.Children.Add(circle);
        }

        private void DrawStepResponse()
        {
            var canvas = FindName("StepResponseCanvas") as Canvas;
            if (canvas == null) return;

            canvas.SizeChanged += (s, e) =>
            {
                if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
                    RedrawStepResponse(canvas);
            };
        }

        private void RedrawStepResponse(Canvas canvas)
        {
            canvas.Children.Clear();
            
            if (analysisResult.StepResponse.Time.Length == 0) return;

            var points = new PointCollection();
            double maxTime = analysisResult.StepResponse.Time[analysisResult.StepResponse.Time.Length - 1];
            double maxAmp = 0;
            double minAmp = 0;

            foreach (var amp in analysisResult.StepResponse.Amplitude)
            {
                maxAmp = Math.Max(maxAmp, amp);
                minAmp = Math.Min(minAmp, amp);
            }

            double ampRange = maxAmp - minAmp;
            if (ampRange == 0) ampRange = 1;

            for (int i = 0; i < analysisResult.StepResponse.Time.Length; i++)
            {
                double x = (analysisResult.StepResponse.Time[i] / maxTime) * (canvas.ActualWidth - 40) + 20;
                double y = canvas.ActualHeight - 20 - ((analysisResult.StepResponse.Amplitude[i] - minAmp) / ampRange) * (canvas.ActualHeight - 40);
                points.Add(new Point(x, y));
            }

            var polyline = new Polyline
            {
                Points = points,
                Stroke = new SolidColorBrush(Color.FromRgb(56, 178, 172)),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            canvas.Children.Add(polyline);

            // Add grid lines
            DrawGrid(canvas, 5, 5);
        }

        private void DrawFrequencyResponse()
        {
            var canvas = FindName("FrequencyResponseCanvas") as Canvas;
            if (canvas == null) return;

            canvas.SizeChanged += (s, e) =>
            {
                if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
                    RedrawFrequencyResponse(canvas);
            };
        }

        private void RedrawFrequencyResponse(Canvas canvas)
        {
            canvas.Children.Clear();

            if (analysisResult.FrequencyResponse.Frequencies.Length == 0) return;

            var magPoints = new PointCollection();
            double maxFreq = analysisResult.FrequencyResponse.Frequencies[analysisResult.FrequencyResponse.Frequencies.Length - 1];
            double maxMag = double.MinValue;
            double minMag = double.MaxValue;

            foreach (var mag in analysisResult.FrequencyResponse.Magnitudes)
            {
                if (!double.IsInfinity(mag) && !double.IsNaN(mag))
                {
                    maxMag = Math.Max(maxMag, mag);
                    minMag = Math.Min(minMag, mag);
                }
            }

            double magRange = maxMag - minMag;
            if (magRange == 0) magRange = 1;

            for (int i = 0; i < analysisResult.FrequencyResponse.Frequencies.Length; i++)
            {
                double x = (analysisResult.FrequencyResponse.Frequencies[i] / maxFreq) * (canvas.ActualWidth - 40) + 20;
                double mag = analysisResult.FrequencyResponse.Magnitudes[i];
                
                if (!double.IsInfinity(mag) && !double.IsNaN(mag))
                {
                    double y = canvas.ActualHeight - 20 - ((mag - minMag) / magRange) * (canvas.ActualHeight - 40);
                    magPoints.Add(new Point(x, y));
                }
            }

            var magLine = new Polyline
            {
                Points = magPoints,
                Stroke = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            canvas.Children.Add(magLine);

            DrawGrid(canvas, 5, 5);
        }

        private void DrawImpulseResponse()
        {
            var canvas = FindName("ImpulseResponseCanvas") as Canvas;
            if (canvas == null) return;

            canvas.SizeChanged += (s, e) =>
            {
                if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
                    RedrawImpulseResponse(canvas);
            };
        }

        private void RedrawImpulseResponse(Canvas canvas)
        {
            canvas.Children.Clear();

            if (analysisResult.ImpulseResponse.Time.Length == 0) return;

            double maxTime = analysisResult.ImpulseResponse.Time[analysisResult.ImpulseResponse.Time.Length - 1];
            double maxAmp = 0;
            double minAmp = 0;

            foreach (var amp in analysisResult.ImpulseResponse.Amplitude)
            {
                maxAmp = Math.Max(maxAmp, Math.Abs(amp));
                minAmp = Math.Min(minAmp, amp);
            }

            double ampRange = maxAmp - minAmp;
            if (ampRange == 0) ampRange = 1;

            // Draw stems
            for (int i = 0; i < analysisResult.ImpulseResponse.Time.Length; i++)
            {
                double x = (analysisResult.ImpulseResponse.Time[i] / maxTime) * (canvas.ActualWidth - 40) + 20;
                double yZero = canvas.ActualHeight - 20 - ((-minAmp) / ampRange) * (canvas.ActualHeight - 40);
                double y = canvas.ActualHeight - 20 - ((analysisResult.ImpulseResponse.Amplitude[i] - minAmp) / ampRange) * (canvas.ActualHeight - 40);

                var stem = new Line
                {
                    X1 = x, Y1 = yZero,
                    X2 = x, Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromRgb(255, 193, 7)),
                    StrokeThickness = 2
                };
                canvas.Children.Add(stem);

                // Add circle at the top
                var circle = new Ellipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = new SolidColorBrush(Color.FromRgb(255, 193, 7))
                };
                Canvas.SetLeft(circle, x - 3);
                Canvas.SetTop(circle, y - 3);
                canvas.Children.Add(circle);
            }

            DrawGrid(canvas, 5, 5);
        }

        private void DrawGrid(Canvas canvas, int horizontalLines, int verticalLines)
        {
            var gridBrush = new SolidColorBrush(Color.FromArgb(50, 160, 174, 192));

            // Horizontal lines
            for (int i = 1; i < horizontalLines; i++)
            {
                double y = (canvas.ActualHeight - 40) * i / horizontalLines + 20;
                var line = new Line
                {
                    X1 = 20, Y1 = y,
                    X2 = canvas.ActualWidth - 20, Y2 = y,
                    Stroke = gridBrush,
                    StrokeThickness = 1
                };
                canvas.Children.Add(line);
            }

            // Vertical lines
            for (int i = 1; i < verticalLines; i++)
            {
                double x = (canvas.ActualWidth - 40) * i / verticalLines + 20;
                var line = new Line
                {
                    X1 = x, Y1 = 20,
                    X2 = x, Y2 = canvas.ActualHeight - 20,
                    Stroke = gridBrush,
                    StrokeThickness = 1
                };
                canvas.Children.Add(line);
            }
        }
    }
}
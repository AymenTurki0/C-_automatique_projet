using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using System.IO;

namespace RL_automatique.Core
{
    public class TransferFunctionAnalyzer
    {
        public class AnalysisResult
        {
            public TransferFunction TransferFunction { get; set; }
            public Complex[] Poles { get; set; }
            public Complex[] Zeros { get; set; }
            public bool IsStable { get; set; }
            public double DCGain { get; set; }
            public FrequencyResponseData FrequencyResponse { get; set; }
            public StepResponseData StepResponse { get; set; }
            public ImpulseResponseData ImpulseResponse { get; set; }
            public DateTime AnalysisTime { get; set; }
            public string Summary { get; set; }
        }

        public class FrequencyResponseData
        {
            public double[] Frequencies { get; set; }
            public double[] Magnitudes { get; set; }
            public double[] Phases { get; set; }
            public Complex[] ComplexResponse { get; set; }
        }

        public class StepResponseData
        {
            public double[] Time { get; set; }
            public double[] Amplitude { get; set; }
            public double SettlingTime { get; set; }
            public double Overshoot { get; set; }
            public double SteadyStateValue { get; set; }
        }

        public class ImpulseResponseData
        {
            public double[] Time { get; set; }
            public double[] Amplitude { get; set; }
        }

        /// <summary>
        /// Performs comprehensive analysis of the transfer function
        /// </summary>
        public async Task<AnalysisResult> AnalyzeAsync(TransferFunction tf)
        {
            return await Task.Run(() => Analyze(tf));
        }

        public AnalysisResult Analyze(TransferFunction tf)
        {
            var result = new AnalysisResult
            {
                TransferFunction = tf,
                AnalysisTime = DateTime.Now
            };

            // Find poles and zeros
            result.Poles = tf.FindPoles();
            result.Zeros = tf.FindZeros();

            // Stability analysis
            result.IsStable = tf.IsStable();

            // DC Gain
            result.DCGain = tf.GetDCGain();

            // Frequency response analysis
            result.FrequencyResponse = AnalyzeFrequencyResponse(tf);

            // Time domain analysis
            result.StepResponse = AnalyzeStepResponse(tf);
            result.ImpulseResponse = AnalyzeImpulseResponse(tf);

            // Generate summary
            result.Summary = GenerateSummary(result);

            return result;
        }

        /// <summary>
        /// Executes modular analysis and saves results to file 2.cs
        /// </summary>
        public async Task ExecuteModularAnalysisAsync(TransferFunction tf)
        {
            await Task.Run(() =>
            {
                try
                {
                    // Perform analysis
                    var result = Analyze(tf);
                    
                    // Generate C# code file with analysis results
                    var codeContent = GenerateAnalysisCode(result);
                    
                    // Save to file 2.cs
                    var filePath = Path.Combine(Environment.CurrentDirectory, "2.cs");
                    File.WriteAllText(filePath, codeContent);
                    
                    Console.WriteLine($"Modular analysis completed and saved to: {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in modular analysis: {ex.Message}");
                    throw;
                }
            });
        }

        private FrequencyResponseData AnalyzeFrequencyResponse(TransferFunction tf)
        {
            const int numPoints = 1000;
            var frequencies = new double[numPoints];
            var magnitudes = new double[numPoints];
            var phases = new double[numPoints];
            var complexResponse = new Complex[numPoints];

            // Frequency range from 0 to π (Nyquist frequency)
            for (int i = 0; i < numPoints; i++)
            {
                frequencies[i] = Math.PI * i / (numPoints - 1);
                complexResponse[i] = tf.FrequencyResponse(frequencies[i]);
                magnitudes[i] = 20 * Math.Log10(Math.Max(complexResponse[i].Magnitude, 1e-12));
                phases[i] = complexResponse[i].Phase * 180 / Math.PI;
            }

            return new FrequencyResponseData
            {
                Frequencies = frequencies,
                Magnitudes = magnitudes,
                Phases = phases,
                ComplexResponse = complexResponse
            };
        }

        private StepResponseData AnalyzeStepResponse(TransferFunction tf)
        {
            const int numSamples = 100;
            var time = new double[numSamples];
            var amplitude = new double[numSamples];

            // Generate unit step response using inverse Z-transform simulation
            for (int n = 0; n < numSamples; n++)
            {
                time[n] = n;
                amplitude[n] = SimulateStepResponse(tf, n);
            }

            // Calculate performance metrics
            var steadyStateValue = amplitude[numSamples - 1];
            var maxValue = double.MinValue;
            var settlingIndex = numSamples - 1;

            foreach (var val in amplitude)
                if (val > maxValue) maxValue = val;

            var overshoot = Math.Max(0, (maxValue - steadyStateValue) / steadyStateValue * 100);

            // Find settling time (2% criteria)
            var tolerance = 0.02 * Math.Abs(steadyStateValue);
            for (int i = numSamples - 1; i >= 0; i--)
            {
                if (Math.Abs(amplitude[i] - steadyStateValue) > tolerance)
                {
                    settlingIndex = i;
                    break;
                }
            }

            return new StepResponseData
            {
                Time = time,
                Amplitude = amplitude,
                SettlingTime = settlingIndex,
                Overshoot = overshoot,
                SteadyStateValue = steadyStateValue
            };
        }

        private ImpulseResponseData AnalyzeImpulseResponse(TransferFunction tf)
        {
            const int numSamples = 50;
            var time = new double[numSamples];
            var amplitude = new double[numSamples];

            for (int n = 0; n < numSamples; n++)
            {
                time[n] = n;
                amplitude[n] = SimulateImpulseResponse(tf, n);
            }

            return new ImpulseResponseData
            {
                Time = time,
                Amplitude = amplitude
            };
        }

        private double SimulateStepResponse(TransferFunction tf, int sampleIndex)
        {
            // Simple simulation using difference equation
            if (sampleIndex == 0) return tf.NumeratorCoefficients[tf.NumeratorCoefficients.Length - 1];

            // This is a simplified approach - in practice, you'd use state-space or recursive methods
            double output = 0;
            
            // Simulate unit step input
            for (int k = 0; k <= sampleIndex; k++)
            {
                if (k < tf.NumeratorCoefficients.Length)
                {
                    int numIndex = tf.NumeratorCoefficients.Length - 1 - k;
                    if (numIndex >= 0)
                        output += tf.NumeratorCoefficients[numIndex];
                }
            }

            return output;
        }

        private double SimulateImpulseResponse(TransferFunction tf, int sampleIndex)
        {
            // Impulse response coefficients are the numerator coefficients (for FIR part)
            if (sampleIndex < tf.NumeratorCoefficients.Length)
            {
                int index = tf.NumeratorCoefficients.Length - 1 - sampleIndex;
                return index >= 0 ? tf.NumeratorCoefficients[index] : 0;
            }
            return 0;
        }

        private string GenerateSummary(AnalysisResult result)
        {
            var summary = new System.Text.StringBuilder();
            summary.AppendLine("=== TRANSFER FUNCTION ANALYSIS SUMMARY ===");
            summary.AppendLine($"Analysis performed at: {result.AnalysisTime}");
            summary.AppendLine();
            
            summary.AppendLine($"System Order: {result.TransferFunction.SystemOrder}");
            summary.AppendLine($"Stability: {(result.IsStable ? "STABLE" : "UNSTABLE")}");
            summary.AppendLine($"DC Gain: {result.DCGain:F4}");
            summary.AppendLine();
            
            summary.AppendLine($"Poles ({result.Poles.Length}):");
            for (int i = 0; i < result.Poles.Length; i++)
            {
                var pole = result.Poles[i];
                summary.AppendLine($"  P{i + 1}: {pole.Real:F4} + j{pole.Imaginary:F4} (|P| = {pole.Magnitude:F4})");
            }
            
            summary.AppendLine();
            summary.AppendLine($"Zeros ({result.Zeros.Length}):");
            for (int i = 0; i < result.Zeros.Length; i++)
            {
                var zero = result.Zeros[i];
                summary.AppendLine($"  Z{i + 1}: {zero.Real:F4} + j{zero.Imaginary:F4} (|Z| = {zero.Magnitude:F4})");
            }
            
            summary.AppendLine();
            summary.AppendLine("Step Response Characteristics:");
            summary.AppendLine($"  Steady-state value: {result.StepResponse.SteadyStateValue:F4}");
            summary.AppendLine($"  Overshoot: {result.StepResponse.Overshoot:F2}%");
            summary.AppendLine($"  Settling time: {result.StepResponse.SettlingTime} samples");

            return summary.ToString();
        }

        private string GenerateAnalysisCode(AnalysisResult result)
        {
            var code = new System.Text.StringBuilder();
            
            code.AppendLine("//");
            code.AppendLine("// Auto-generated Transfer Function Analysis Code");
            code.AppendLine($"// Generated on: {DateTime.Now}");
            code.AppendLine("// File: 2.cs - Modular Analysis Results");
            code.AppendLine("//");
            code.AppendLine();
            
            code.AppendLine("using System;");
            code.AppendLine("using System.Numerics;");
            code.AppendLine();
            
            code.AppendLine("namespace RL_automatique.GeneratedAnalysis");
            code.AppendLine("{");
            code.AppendLine("    public static class TransferFunctionAnalysisResults");
            code.AppendLine("    {");
            
            // Transfer function coefficients
            code.AppendLine("        // Transfer Function Coefficients");
            code.AppendLine("        public static readonly double[] NumeratorCoefficients = {");
            code.AppendLine($"            {string.Join(", ", Array.ConvertAll(result.TransferFunction.NumeratorCoefficients, x => x.ToString("F6")))}");
            code.AppendLine("        };");
            code.AppendLine();
            
            code.AppendLine("        public static readonly double[] DenominatorCoefficients = {");
            code.AppendLine($"            {string.Join(", ", Array.ConvertAll(result.TransferFunction.DenominatorCoefficients, x => x.ToString("F6")))}");
            code.AppendLine("        };");
            code.AppendLine();
            
            // Analysis results
            code.AppendLine("        // Analysis Results");
            code.AppendLine($"        public const bool IsStable = {result.IsStable.ToString().ToLower()};");
            code.AppendLine($"        public const double DCGain = {result.DCGain};");
            code.AppendLine($"        public const int SystemOrder = {result.TransferFunction.SystemOrder};");
            code.AppendLine();
            
            // Poles and zeros
            code.AppendLine("        // System Poles");
            code.AppendLine("        public static readonly Complex[] Poles = {");
            for (int i = 0; i < result.Poles.Length; i++)
            {
                var pole = result.Poles[i];
                code.AppendLine($"            new Complex({pole.Real:F6}, {pole.Imaginary:F6}),");
            }
            code.AppendLine("        };");
            code.AppendLine();
            
            code.AppendLine("        // System Zeros");
            code.AppendLine("        public static readonly Complex[] Zeros = {");
            for (int i = 0; i < result.Zeros.Length; i++)
            {
                var zero = result.Zeros[i];
                code.AppendLine($"            new Complex({zero.Real:F6}, {zero.Imaginary:F6}),");
            }
            code.AppendLine("        };");
            code.AppendLine();
            
            // Performance metrics
            code.AppendLine("        // Performance Metrics");
            code.AppendLine($"        public const double SteadyStateValue = {result.StepResponse.SteadyStateValue:F6};");
            code.AppendLine($"        public const double Overshoot = {result.StepResponse.Overshoot:F6};");
            code.AppendLine($"        public const double SettlingTime = {result.StepResponse.SettlingTime};");
            code.AppendLine();
            
            // Summary method
            code.AppendLine("        public static void PrintAnalysisSummary()");
            code.AppendLine("        {");
            code.AppendLine($"            Console.WriteLine(@\"{result.Summary.Replace("\"", "\\\"")}\");");
            code.AppendLine("        }");
            code.AppendLine();
            
            // Utility methods
            code.AppendLine("        public static void ExecuteModularAnalysis()");
            code.AppendLine("        {");
            code.AppendLine("            Console.WriteLine(\"=== EXECUTING MODULAR ANALYSIS ===\");");
            code.AppendLine("            Console.WriteLine($\"System stability: {IsStable}\");");
            code.AppendLine("            Console.WriteLine($\"DC Gain: {DCGain:F4}\");");
            code.AppendLine("            Console.WriteLine($\"Number of poles: {Poles.Length}\");");
            code.AppendLine("            Console.WriteLine($\"Number of zeros: {Zeros.Length}\");");
            code.AppendLine("            Console.WriteLine();");
            code.AppendLine("            PrintAnalysisSummary();");
            code.AppendLine("        }");
            
            code.AppendLine("    }");
            code.AppendLine("}");
            
            return code.ToString();
        }
    }
}
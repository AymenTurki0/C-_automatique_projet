using System;
using System.Numerics;
using System.Text;

namespace RL_automatique.Core
{
    /// <summary>
    /// Represents a discrete-time transfer function G(z) = N(z)/D(z)
    /// </summary>
    public class TransferFunction
    {
        public double[] NumeratorCoefficients { get; private set; }
        public double[] DenominatorCoefficients { get; private set; }
        
        public int NumeratorOrder => NumeratorCoefficients.Length - 1;
        public int DenominatorOrder => DenominatorCoefficients.Length - 1;
        public int SystemOrder => Math.Max(NumeratorOrder, DenominatorOrder);

        public TransferFunction(double[] numerator, double[] denominator)
        {
            if (numerator == null || numerator.Length == 0)
                throw new ArgumentException("Numerator coefficients cannot be null or empty");
            
            if (denominator == null || denominator.Length == 0)
                throw new ArgumentException("Denominator coefficients cannot be null or empty");
            
            if (Math.Abs(denominator[0]) < 1e-12)
                throw new ArgumentException("Leading denominator coefficient cannot be zero");

            NumeratorCoefficients = (double[])numerator.Clone();
            DenominatorCoefficients = (double[])denominator.Clone();
            
            // Normalize by leading denominator coefficient
            NormalizeCoefficients();
        }

        private void NormalizeCoefficients()
        {
            double leadingCoeff = DenominatorCoefficients[0];
            
            for (int i = 0; i < NumeratorCoefficients.Length; i++)
                NumeratorCoefficients[i] /= leadingCoeff;
                
            for (int i = 0; i < DenominatorCoefficients.Length; i++)
                DenominatorCoefficients[i] /= leadingCoeff;
        }

        /// <summary>
        /// Evaluates the transfer function at a given z value
        /// </summary>
        public Complex Evaluate(Complex z)
        {
            Complex numerator = EvaluatePolynomial(NumeratorCoefficients, z);
            Complex denominator = EvaluatePolynomial(DenominatorCoefficients, z);
            
            if (denominator.Magnitude < 1e-12)
                return new Complex(double.PositiveInfinity, 0);
                
            return numerator / denominator;
        }

        /// <summary>
        /// Evaluates the transfer function frequency response at omega
        /// </summary>
        public Complex FrequencyResponse(double omega)
        {
            Complex z = Complex.Exp(Complex.ImaginaryOne * omega);
            return Evaluate(z);
        }

        private Complex EvaluatePolynomial(double[] coefficients, Complex z)
        {
            Complex result = 0;
            Complex zPower = 1;
            
            // Evaluate from lowest to highest degree (reverse order)
            for (int i = coefficients.Length - 1; i >= 0; i--)
            {
                result += coefficients[i] * zPower;
                zPower *= z;
            }
            
            return result;
        }

        /// <summary>
        /// Finds the poles of the transfer function (roots of denominator)
        /// </summary>
        public Complex[] FindPoles()
        {
            return FindRoots(DenominatorCoefficients);
        }

        /// <summary>
        /// Finds the zeros of the transfer function (roots of numerator)
        /// </summary>
        public Complex[] FindZeros()
        {
            return FindRoots(NumeratorCoefficients);
        }

        /// <summary>
        /// Simple root finding using Newton-Raphson method for low-order polynomials
        /// For higher orders, this would need more sophisticated algorithms
        /// </summary>
        private Complex[] FindRoots(double[] coefficients)
        {
            int degree = coefficients.Length - 1;
            if (degree <= 0) return new Complex[0];
            
            Complex[] roots = new Complex[degree];
            
            if (degree == 1)
            {
                roots[0] = -coefficients[1] / coefficients[0];
            }
            else if (degree == 2)
            {
                // Quadratic formula
                double a = coefficients[0];
                double b = coefficients[1];
                double c = coefficients[2];
                
                double discriminant = b * b - 4 * a * c;
                
                if (discriminant >= 0)
                {
                    roots[0] = (-b + Math.Sqrt(discriminant)) / (2 * a);
                    roots[1] = (-b - Math.Sqrt(discriminant)) / (2 * a);
                }
                else
                {
                    double realPart = -b / (2 * a);
                    double imagPart = Math.Sqrt(-discriminant) / (2 * a);
                    roots[0] = new Complex(realPart, imagPart);
                    roots[1] = new Complex(realPart, -imagPart);
                }
            }
            else
            {
                // For higher order polynomials, use numerical methods
                // This is a simplified implementation
                for (int i = 0; i < degree; i++)
                {
                    roots[i] = FindRootNumerically(coefficients, new Complex(0.1 * i, 0.1 * (i + 1)));
                }
            }
            
            return roots;
        }

        private Complex FindRootNumerically(double[] coefficients, Complex initialGuess)
        {
            Complex z = initialGuess;
            const int maxIterations = 100;
            const double tolerance = 1e-10;
            
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                Complex f = EvaluatePolynomial(coefficients, z);
                Complex df = EvaluatePolynomialDerivative(coefficients, z);
                
                if (df.Magnitude < tolerance)
                    break;
                    
                Complex newZ = z - f / df;
                
                if ((newZ - z).Magnitude < tolerance)
                    break;
                    
                z = newZ;
            }
            
            return z;
        }

        private Complex EvaluatePolynomialDerivative(double[] coefficients, Complex z)
        {
            Complex result = 0;
            Complex zPower = 1;
            
            for (int i = coefficients.Length - 2; i >= 0; i--)
            {
                result += (coefficients.Length - 1 - i) * coefficients[i] * zPower;
                zPower *= z;
            }
            
            return result;
        }

        /// <summary>
        /// Checks if the system is stable (all poles inside unit circle)
        /// </summary>
        public bool IsStable()
        {
            var poles = FindPoles();
            foreach (var pole in poles)
            {
                if (pole.Magnitude >= 1.0)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Gets the DC gain of the transfer function
        /// </summary>
        public double GetDCGain()
        {
            Complex dcResponse = Evaluate(Complex.One);
            return dcResponse.Real;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Transfer Function G(z) = N(z)/D(z)");
            sb.AppendLine();
            
            sb.AppendLine("Numerator N(z):");
            sb.AppendLine(FormatPolynomial(NumeratorCoefficients));
            sb.AppendLine();
            
            sb.AppendLine("Denominator D(z):");
            sb.AppendLine(FormatPolynomial(DenominatorCoefficients));
            
            return sb.ToString();
        }

        private string FormatPolynomial(double[] coefficients)
        {
            var sb = new StringBuilder();
            int degree = coefficients.Length - 1;
            
            for (int i = 0; i < coefficients.Length; i++)
            {
                double coeff = coefficients[i];
                int power = degree - i;
                
                if (Math.Abs(coeff) < 1e-12) continue;
                
                if (sb.Length > 0 && coeff > 0)
                    sb.Append(" + ");
                else if (coeff < 0)
                    sb.Append(" - ");
                
                double absCoeff = Math.Abs(coeff);
                
                if (power == 0)
                    sb.Append(absCoeff.ToString("F3"));
                else if (power == 1)
                    sb.Append($"{(absCoeff == 1 ? "" : absCoeff.ToString("F3"))}z");
                else
                    sb.Append($"{(absCoeff == 1 ? "" : absCoeff.ToString("F3"))}z^{power}");
            }
            
            return sb.Length > 0 ? sb.ToString() : "0";
        }
    }
}
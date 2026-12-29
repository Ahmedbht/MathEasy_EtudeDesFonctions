using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace MathEasy.Pages.Algebre
{
    public class NombresComplexesModel : PageModel
    {
        [BindProperty]
        public double A { get; set; } = 1;

        [BindProperty]
        public double B { get; set; } = 1;

        public bool IsCalculated { get; set; }

        public double RealCoordinate { get; set; }
        public double ImaginaryCoordinate { get; set; }

        public string AlgebraicForm { get; set; } = "";
        public string RealPart { get; set; } = "";
        public string ImaginaryPart { get; set; } = "";
        public string Conjugate { get; set; } = "";
        public string Modulus { get; set; } = "";
        public string Product { get; set; } = "";
        public string ArgumentRadians { get; set; } = "";
        public string ArgumentDegrees { get; set; } = "";
        public string TrigonometricForm { get; set; } = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Calculate();
        }

        private void Calculate()
        {
            IsCalculated = true;

            // z = a + ib
            double x = A;
            double y = B;

            // Coordinates of M(x, y)
            RealCoordinate = x;
            ImaginaryCoordinate = y;

            // Algebraic form
            AlgebraicForm = FormatComplex(x, y);

            // Real and imaginary parts
            RealPart = Format(x);
            ImaginaryPart = Format(y);

            // Complex conjugate: z̄ = a - ib
            Conjugate = FormatComplex(x, -y);

            // Modulus: |z| = sqrt(a² + b²)
            double modulus = Math.Sqrt(x * x + y * y);
            Modulus = Format(modulus);

            // Product: z × z̄ = a² + b²
            Product = Format(x * x + y * y);

            // Argument and trigonometric form
            if (x == 0 && y == 0)
            {
                ArgumentRadians = "Undefined";
                ArgumentDegrees = "Undefined";
                TrigonometricForm = "Undefined (z = 0)";
            }
            else
            {
                double theta = Math.Atan2(y, x);
                double degrees = theta * 180.0 / Math.PI;

                ArgumentRadians = Format(theta);
                ArgumentDegrees = Format(degrees);

                TrigonometricForm =
                    $"{Format(modulus)} (cos({Format(theta)}) + i sin({Format(theta)}))";
            }
        }

        private static string Format(double value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static string FormatComplex(double real, double imaginary)
        {
            if (imaginary == 0)
                return Format(real);

            if (real == 0)
            {
                if (imaginary == 1) return "i";
                if (imaginary == -1) return "-i";
                return Format(imaginary) + "i";
            }

            string sign = imaginary >= 0 ? " + " : " - ";
            double absoluteImaginary = Math.Abs(imaginary);

            string imaginaryText = absoluteImaginary == 1
                ? "i"
                : Format(absoluteImaginary) + "i";

            return Format(real) + sign + imaginaryText;
        }
    }
}



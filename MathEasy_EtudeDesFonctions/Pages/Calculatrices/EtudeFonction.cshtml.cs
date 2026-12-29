using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;
using System.Text;

namespace MathEasy.Pages.Calculatrices
{
    public class EtudeFonctionModel : PageModel
    {
        [BindProperty]
        public string FunctionChoice { get; set; } = "x2";

        public string FunctionName { get; set; } = "f(x) = x²";

        public string Domaine { get; set; } = "Domaine : R";

        public string Parite { get; set; } = "";

        public string GraphSvg { get; set; } = "";

        private double F(double x)
        {
            switch (FunctionChoice)
            {
                case "x2":
                    return x * x;

                case "x3":
                    return x * x * x;

                case "x2plus1":
                    return x * x + 1;

                case "inverse":
                    return 1 / x;

                case "sqrt":
                    return Math.Sqrt(x);

                case "sin":
                    return Math.Sin(x);

                case "cos":
                    return Math.Cos(x);

                case "abs":
                    return Math.Abs(x);

                case "x2plusx":
                    return x * x + x;

                default:
                    return 0;
            }
        }

        public void OnGet()
        {
            Etudier();
        }

        public void OnPost()
        {
            Etudier();
        }

        private void Etudier()
        {
            // Etude du domaine et de la parite
            switch (FunctionChoice)
            {
                case "x2":
                    FunctionName = "f(x) = x²";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est PAIRE.";
                    break;

                case "x3":
                    FunctionName = "f(x) = x³";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est IMPAIRE.";
                    break;

                case "x2plus1":
                    FunctionName = "f(x) = x² + 1";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est PAIRE.";
                    break;

                case "inverse":
                    FunctionName = "f(x) = 1/x";
                    Domaine = "Domaine : R \\ {0}";
                    Parite = "La fonction est IMPAIRE.";
                    break;

                case "sqrt":
                    FunctionName = "f(x) = √x";
                    Domaine = "Domaine : [0, +∞[";
                    Parite = "La fonction n'est ni paire ni impaire.";
                    break;

                case "sin":
                    FunctionName = "f(x) = sin(x)";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est IMPAIRE.";
                    break;

                case "cos":
                    FunctionName = "f(x) = cos(x)";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est PAIRE.";
                    break;

                case "abs":
                    FunctionName = "f(x) = |x|";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction est PAIRE.";
                    break;

                case "x2plusx":
                    FunctionName = "f(x) = x² + x";
                    Domaine = "Domaine de définition : R";
                    Parite = "La fonction n'est ni paire ni impaire.";
                    break;
            }

            GraphSvg = DessinerGraphique();
        }

        private string DessinerGraphique()
        {
            int width = 800;
            int height = 500;

            double xmin = -10;
            double xmax = 10;
            double ymin = -12;
            double ymax = 12;

            double X(double x)
            {
                return 50 + (x - xmin) * 700 / (xmax - xmin);
            }

            double Y(double y)
            {
                return 250 - y * 200 / (ymax - ymin);
            }

            StringBuilder svg = new StringBuilder();

            svg.Append("<svg xmlns='http://www.w3.org/2000/svg' ");
            svg.Append("width='100%' viewBox='0 0 800 500'>");

            svg.Append("<rect width='800' height='500' fill='white'/>");

            // Grille
            for (int i = -10; i <= 10; i++)
            {
                double px = X(i);

                svg.Append(
                    $"<line x1='{px}' y1='30' x2='{px}' y2='470' " +
                    "stroke='#e5e7eb' stroke-width='1'/>");

                svg.Append(
                    $"<text x='{px}' y='270' font-size='11' " +
                    $"text-anchor='middle' fill='#374151'>{i}</text>");
            }

            for (int i = -10; i <= 10; i += 2)
            {
                double py = Y(i);

                svg.Append(
                    $"<line x1='50' y1='{py}' x2='750' y2='{py}' " +
                    "stroke='#e5e7eb' stroke-width='1'/>");

                svg.Append(
                    $"<text x='35' y='{py + 4}' font-size='11' " +
                    $"text-anchor='middle' fill='#374151'>{i}</text>");
            }

            // Axes
            svg.Append(
                $"<line x1='50' y1='{Y(0)}' x2='750' y2='{Y(0)}' " +
                "stroke='black' stroke-width='2'/>");

            svg.Append(
                $"<line x1='{X(0)}' y1='30' x2='{X(0)}' y2='470' " +
                "stroke='black' stroke-width='2'/>");

            svg.Append(
                "<text x='755' y='270' font-size='16'>x</text>");

            svg.Append(
                "<text x='410' y='20' font-size='16'>y = f(x)</text>");

            // Courbe
            StringBuilder path = new StringBuilder();

            bool debut = true;
            double previousY = 0;

            for (double x = -10; x <= 10; x += 0.02)
            {
                try
                {
                    if (FunctionChoice == "sqrt" && x < 0)
                    {
                        debut = true;
                        continue;
                    }

                    if (FunctionChoice == "inverse" &&
                        Math.Abs(x) < 0.02)
                    {
                        debut = true;
                        continue;
                    }

                    double y = F(x);

                    if (double.IsNaN(y) ||
                        double.IsInfinity(y) ||
                        y < ymin || y > ymax)
                    {
                        debut = true;
                        continue;
                    }

                    double px = X(x);
                    double py = Y(y);

                    if (!debut &&
                        Math.Abs(py - previousY) > 80)
                    {
                        debut = true;
                    }

                    string sx = px.ToString(
                        "0.00", CultureInfo.InvariantCulture);

                    string sy = py.ToString(
                        "0.00", CultureInfo.InvariantCulture);

                    if (debut)
                    {
                        path.Append($"M {sx} {sy} ");
                        debut = false;
                    }
                    else
                    {
                        path.Append($"L {sx} {sy} ");
                    }

                    previousY = py;
                }
                catch
                {
                    debut = true;
                }
            }

            svg.Append(
                $"<path d='{path}' fill='none' " +
                "stroke='#2563eb' stroke-width='3' " +
                "stroke-linejoin='round'/>");

            svg.Append("</svg>");

            return svg.ToString();
        }
    }
}


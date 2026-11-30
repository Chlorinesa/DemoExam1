using System;

namespace ComfortProducts
{
    public static class RawMaterialCalculator
    {
        // Сырьё = (param1 * param2 * коэффициент) * количество * (1 + потери/100).
        // При несуществующих типах или неподходящих данных возвращает -1.
        public static int Calculate(int productTypeId, int materialTypeId, int quantity,
            double param1, double param2)
        {
            try
            {
                if (quantity <= 0 || param1 <= 0 || param2 <= 0)
                    return -1;

                DatabaseHelper db = new DatabaseHelper();
                double coefficient = db.GetCoefficient(productTypeId);
                double loss = db.GetLossPercent(materialTypeId);
                if (coefficient < 0 || loss < 0)
                    return -1;

                double total = param1 * param2 * coefficient * quantity * (1 + loss / 100);
                return (int)Math.Ceiling(total);
            }
            catch
            {
                return -1;
            }
        }
    }
}
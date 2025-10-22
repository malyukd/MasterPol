using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppMasterPol
{
    internal class DopMethod
    {
        static public int function(SqlConnection conn, int product, int material, int productCount, double coefficient, double waste_percent)
        {
            if (productCount <= 0 || coefficient <= 0 || waste_percent <= 0)
                return -1;

            try
            {
                
                string checkQuery = @"
                    SELECT products_materials.quantity
                    FROM products p
                    JOIN products_materials pm ON p.id = pm.product_id
                    JOIN materials m ON m.id = pm.material_id
                    WHERE p.id = @productId AND m.id = @materialId";

                using (var cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", product);
                    cmd.Parameters.AddWithValue("@materialId", material);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return -1; 
                        int quantity = Convert.ToInt32(reader["quantity"]);

                        reader.Close();

                        double materialPerItem = quantity * coefficient;
                        double total = materialPerItem * productCount;
                        double withWaste = total * (1 + waste_percent / 100.0);
                        return (int)Math.Ceiling(withWaste);
                    }
                }
            }
            catch
            {
                return -1; 
            }
        }
    }
}

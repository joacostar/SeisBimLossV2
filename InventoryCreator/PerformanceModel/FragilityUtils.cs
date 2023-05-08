using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static InventoryCreator.PerformanceModel.InventoryItem;

namespace InventoryCreator.PerformanceModel
{
    public class FragilityUtils
    {
        public static QuantityName GetFragilityUnitOfMeasure(string? classificationCode)
        {
            switch (classificationCode)
            {
                case string code when code.ToUpper().Contains("B1031.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1031.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1031.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.05"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.06"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.07"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.10"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1033.11"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.05"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1035.06"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.05"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.06"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.07"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.08"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.09"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.10"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.11"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.12"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1041.13"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1042.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1042.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1042.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1044.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.02"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.03"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.04"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.05"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.06"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.07"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.08"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.09"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.10"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1044.11"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1049.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1049.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1049.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1049.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1049.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B1051.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1051.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1051.02"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1052.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1052.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1061.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1061.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1061.02"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1071.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1071.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1071.03"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B1071.04"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("B2011.00"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.01"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.02"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.10"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.11"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.12"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.13"): return QuantityName.NETSIDEAREA;
                case string code when code.ToUpper().Contains("B2011.20"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("B2022.00"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.01"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.02"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.03"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.04"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.05"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.06"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.07"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.08"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.09"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.10"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2022.20"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.00"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.01"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.02"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.03"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.04"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B2023.05"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B3011.01"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("B3031.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("B3041.00"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("C1011.00"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("C1011.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("C2011.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("C2011.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("C2011.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("C2011.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("C3011.00"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("C3021.00"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("C3027.00"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("C3032.00"): return QuantityName.AREA;
                case string code when code.ToUpper().Contains("C3034.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D1014.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D1014.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D2021.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2021.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2022.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2022.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2031.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2031.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2051.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2051.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2061.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D2061.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D3031.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3031.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3032.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3041.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3041.01"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D3041.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D3041.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3041.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3041.10"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3052.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D3067.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D4011.02"): return QuantityName.LENGTH;
                case string code when code.ToUpper().Contains("D4011.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D4011.04"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D4011.05"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D4011.06"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D4011.07"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5011.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5012.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5012.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5012.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5092.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5092.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("D5092.03"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.00"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.01"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.02"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.10"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.11"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("E2022.12"): return QuantityName.EACH;
                case string code when code.ToUpper().Contains("F1012.00"): return QuantityName.LENGTH;
                default: return QuantityName.EACH;
            }
        }

        /// <summary>
        /// Return the constant to normalize a components quantity according to
        /// the fragility units in the FEMA P-58 database. Length constants are in [m]
        /// and area constants are in [m^2].
        /// </summary>
        /// <param name="classificationCode"></param>
        /// <returns></returns>
        public static double GetFragilityQuantityNormalizationConstantSI(string? classificationCode)
        {
            switch (classificationCode)
            {
                case string code when code.ToUpper().Contains("B1031.00"): return 1;
                case string code when code.ToUpper().Contains("B1031.01"): return 1;
                case string code when code.ToUpper().Contains("B1031.02"): return 1;
                case string code when code.ToUpper().Contains("B1033.00"): return 1;
                case string code when code.ToUpper().Contains("B1033.01"): return 1;
                case string code when code.ToUpper().Contains("B1033.02"): return 1;
                case string code when code.ToUpper().Contains("B1033.03"): return 1;
                case string code when code.ToUpper().Contains("B1033.04"): return 1;
                case string code when code.ToUpper().Contains("B1033.05"): return 1;
                case string code when code.ToUpper().Contains("B1033.06"): return 1;
                case string code when code.ToUpper().Contains("B1033.07"): return 1;
                case string code when code.ToUpper().Contains("B1033.10"): return 1;
                case string code when code.ToUpper().Contains("B1033.11"): return 1;
                case string code when code.ToUpper().Contains("B1035.00"): return 1;
                case string code when code.ToUpper().Contains("B1035.01"): return 1;
                case string code when code.ToUpper().Contains("B1035.02"): return 1;
                case string code when code.ToUpper().Contains("B1035.03"): return 1;
                case string code when code.ToUpper().Contains("B1035.04"): return 1;
                case string code when code.ToUpper().Contains("B1035.05"): return 1;
                case string code when code.ToUpper().Contains("B1035.06"): return 1;
                case string code when code.ToUpper().Contains("B1041.00"): return 1;
                case string code when code.ToUpper().Contains("B1041.01"): return 1;
                case string code when code.ToUpper().Contains("B1041.02"): return 1;
                case string code when code.ToUpper().Contains("B1041.03"): return 1;
                case string code when code.ToUpper().Contains("B1041.04"): return 1;
                case string code when code.ToUpper().Contains("B1041.05"): return 1;
                case string code when code.ToUpper().Contains("B1041.06"): return 1;
                case string code when code.ToUpper().Contains("B1041.07"): return 1;
                case string code when code.ToUpper().Contains("B1041.08"): return 1;
                case string code when code.ToUpper().Contains("B1041.09"): return 1;
                case string code when code.ToUpper().Contains("B1041.10"): return 1;
                case string code when code.ToUpper().Contains("B1041.11"): return 1;
                case string code when code.ToUpper().Contains("B1041.12"): return 1;
                case string code when code.ToUpper().Contains("B1041.13"): return 1;
                case string code when code.ToUpper().Contains("B1042.00"): return 1;
                case string code when code.ToUpper().Contains("B1042.01"): return 1;
                case string code when code.ToUpper().Contains("B1042.02"): return 1;
                case string code when code.ToUpper().Contains("B1044.00"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.01"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.02"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.03"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.04"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.05"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.06"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.07"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.08"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.09"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.10"): return 13.3956;
                case string code when code.ToUpper().Contains("B1044.11"): return 13.3956;
                case string code when code.ToUpper().Contains("B1049.00"): return 1;
                case string code when code.ToUpper().Contains("B1049.01"): return 1;
                case string code when code.ToUpper().Contains("B1049.02"): return 1;
                case string code when code.ToUpper().Contains("B1049.03"): return 1;
                case string code when code.ToUpper().Contains("B1049.04"): return 1;
                case string code when code.ToUpper().Contains("B1051.00"): return 9.3025;
                case string code when code.ToUpper().Contains("B1051.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B1051.02"): return 9.3025;
                case string code when code.ToUpper().Contains("B1052.00"): return 9.3025;
                case string code when code.ToUpper().Contains("B1052.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B1061.00"): return 9.3025;
                case string code when code.ToUpper().Contains("B1061.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B1061.02"): return 9.3025;
                case string code when code.ToUpper().Contains("B1071.00"): return 9.3025;
                case string code when code.ToUpper().Contains("B1071.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B1071.03"): return 9.3025;
                case string code when code.ToUpper().Contains("B1071.04"): return 30.5;
                case string code when code.ToUpper().Contains("B2011.00"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.02"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.10"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.11"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.12"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.13"): return 9.3025;
                case string code when code.ToUpper().Contains("B2011.20"): return 9.15;
                case string code when code.ToUpper().Contains("B2022.00"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.01"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.02"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.03"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.04"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.05"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.06"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.07"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.08"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.09"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.10"): return 2.79075;
                case string code when code.ToUpper().Contains("B2022.20"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.00"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.01"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.02"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.03"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.04"): return 2.79075;
                case string code when code.ToUpper().Contains("B2023.05"): return 2.79075;
                case string code when code.ToUpper().Contains("B3011.01"): return 9.3025;
                case string code when code.ToUpper().Contains("B3031.00"): return 1;
                case string code when code.ToUpper().Contains("B3041.00"): return 3.05;
                case string code when code.ToUpper().Contains("C1011.00"): return 30.5;
                case string code when code.ToUpper().Contains("C1011.01"): return 30.5;
                case string code when code.ToUpper().Contains("C2011.00"): return 1;
                case string code when code.ToUpper().Contains("C2011.01"): return 1;
                case string code when code.ToUpper().Contains("C2011.02"): return 1;
                case string code when code.ToUpper().Contains("C2011.03"): return 1;
                case string code when code.ToUpper().Contains("C3011.00"): return 30.5;
                case string code when code.ToUpper().Contains("C3021.00"): return 0.093025;
                case string code when code.ToUpper().Contains("C3027.00"): return 9.3025;
                case string code when code.ToUpper().Contains("C3032.00"): return 23.25625;
                case string code when code.ToUpper().Contains("C3034.00"): return 1;
                case string code when code.ToUpper().Contains("D1014.01"): return 1;
                case string code when code.ToUpper().Contains("D1014.02"): return 1;
                case string code when code.ToUpper().Contains("D2021.01"): return 305;
                case string code when code.ToUpper().Contains("D2021.02"): return 305;
                case string code when code.ToUpper().Contains("D2022.01"): return 305;
                case string code when code.ToUpper().Contains("D2022.02"): return 305;
                case string code when code.ToUpper().Contains("D2031.01"): return 305;
                case string code when code.ToUpper().Contains("D2031.02"): return 305;
                case string code when code.ToUpper().Contains("D2051.01"): return 305;
                case string code when code.ToUpper().Contains("D2051.02"): return 305;
                case string code when code.ToUpper().Contains("D2061.01"): return 305;
                case string code when code.ToUpper().Contains("D2061.02"): return 305;
                case string code when code.ToUpper().Contains("D3031.01"): return 1;
                case string code when code.ToUpper().Contains("D3031.02"): return 1;
                case string code when code.ToUpper().Contains("D3032.01"): return 1;
                case string code when code.ToUpper().Contains("D3041.00"): return 10;
                case string code when code.ToUpper().Contains("D3041.01"): return 305;
                case string code when code.ToUpper().Contains("D3041.02"): return 305;
                case string code when code.ToUpper().Contains("D3041.03"): return 10;
                case string code when code.ToUpper().Contains("D3041.04"): return 10;
                case string code when code.ToUpper().Contains("D3041.10"): return 1;
                case string code when code.ToUpper().Contains("D3052.01"): return 1;
                case string code when code.ToUpper().Contains("D3067.01"): return 1;
                case string code when code.ToUpper().Contains("D4011.02"): return 305;
                case string code when code.ToUpper().Contains("D4011.03"): return 100;
                case string code when code.ToUpper().Contains("D4011.04"): return 100;
                case string code when code.ToUpper().Contains("D4011.05"): return 100;
                case string code when code.ToUpper().Contains("D4011.06"): return 100;
                case string code when code.ToUpper().Contains("D4011.07"): return 100;
                case string code when code.ToUpper().Contains("D5011.01"): return 1;
                case string code when code.ToUpper().Contains("D5012.01"): return 1;
                case string code when code.ToUpper().Contains("D5012.02"): return 1;
                case string code when code.ToUpper().Contains("D5012.03"): return 1;
                case string code when code.ToUpper().Contains("D5092.01"): return 1;
                case string code when code.ToUpper().Contains("D5092.02"): return 1;
                case string code when code.ToUpper().Contains("D5092.03"): return 1;
                case string code when code.ToUpper().Contains("E2022.00"): return 1;
                case string code when code.ToUpper().Contains("E2022.01"): return 1;
                case string code when code.ToUpper().Contains("E2022.02"): return 1;
                case string code when code.ToUpper().Contains("E2022.10"): return 1;
                case string code when code.ToUpper().Contains("E2022.11"): return 1;
                case string code when code.ToUpper().Contains("E2022.12"): return 1;
                case string code when code.ToUpper().Contains("F1012.00"): return 15.25;
                default: return 1;
            }
        }

        public static DemandDirectionality GetFragilityDemandDirectionality(string? classificationCode)
        {
            switch (classificationCode)
            {
                case string code when code.ToUpper().Contains("B1031.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1031.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1031.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.06"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.07"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.10"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1033.11"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1035.06"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.06"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.07"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.08"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.09"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.10"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.11"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.12"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1041.13"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1042.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1042.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1042.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.06"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.07"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.08"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.09"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.10"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1044.11"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1049.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B1049.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B1049.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B1049.03"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B1049.04"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B1051.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1051.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1051.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1052.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1052.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1061.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1061.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1061.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1071.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1071.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1071.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B1071.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.10"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.11"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.12"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.13"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2011.20"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.06"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.07"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.08"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.09"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.10"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2022.20"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.04"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B2023.05"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("B3011.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B3031.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("B3041.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("C1011.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C1011.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C2011.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C2011.01"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C2011.02"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C2011.03"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C3011.00"): return DemandDirectionality.YES;
                case string code when code.ToUpper().Contains("C3021.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("C3027.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("C3032.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("C3034.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D1014.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D1014.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2021.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2021.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2022.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2022.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2031.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2031.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2051.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2051.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2061.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D2061.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3031.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3031.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3032.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.03"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.04"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3041.10"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3052.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D3067.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.03"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.04"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.05"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.06"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D4011.07"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5011.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5012.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5012.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5012.03"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5092.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5092.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("D5092.03"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.00"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.01"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.02"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.10"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.11"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("E2022.12"): return DemandDirectionality.NO;
                case string code when code.ToUpper().Contains("F1012.00"): return DemandDirectionality.NO;
                default: return DemandDirectionality.UNKNOWN;
            }
        }

        public static FragilityDemandParameterUnit GetDemandParameterUnitOfMeasure(FragilityDemandParameter parameter)
        {
            switch (parameter)
            {
                case FragilityDemandParameter.StoreyDriftRatio : return FragilityDemandParameterUnit.Unitless;
                case FragilityDemandParameter.PeakFloorVelocity: return FragilityDemandParameterUnit.MeterPerSecond;
                case FragilityDemandParameter.PeakFloorAcceleration: return FragilityDemandParameterUnit.g;
                case FragilityDemandParameter.LinkRotationAngle: return FragilityDemandParameterUnit.Radian;
                case FragilityDemandParameter.LinkBeamChordRotation: return FragilityDemandParameterUnit.Radian;
                case FragilityDemandParameter.EffectiveDrift : return FragilityDemandParameterUnit.Unitless;
                default: throw new NotImplementedException();
            }
        }

        public enum DemandDirectionality
        {
            YES,
            NO,
            UNKNOWN
        }

        public enum FragilityDemandParameter
        {
            StoreyDriftRatio,
            PeakFloorVelocity,
            PeakFloorAcceleration,
            LinkRotationAngle,
            LinkBeamChordRotation,
            EffectiveDrift
        }

        public enum FragilityDemandParameterUnit
        {
            Unitless,
            Radian,
            MeterPerSecond,
            g
        }
    }
}

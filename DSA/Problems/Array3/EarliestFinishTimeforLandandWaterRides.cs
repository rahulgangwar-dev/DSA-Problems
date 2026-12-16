using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Array3
{
    public class EarliestFinishTimeforLandandWaterRides
    {
        public int EarliestFinishTime(int[] landStartTime, int[] landDuration, int[] waterStartTime, int[] waterDuration)
        {
            int minValue = int.MaxValue;

            for (int i = 0; i < landStartTime.Length; i++)
            {
                for (int j = 0; j < waterStartTime.Length; j++)
                {
                    int landFinish = landStartTime[i] + landDuration[i];
                    int waterFinish = Math.Max(landFinish, waterStartTime[j]) + waterDuration[j];

                    int waterFinish2 = waterStartTime[j] + waterDuration[j];

                    int landFinish2 = Math.Max(waterFinish2, landStartTime[i]) + landDuration[i];

                    minValue = Math.Min(minValue, Math.Min(waterFinish, landFinish2));

                }
            }

            return minValue;
        }
    }
}

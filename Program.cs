//*****************************************************************************
//** 1578. Minimum Time to Make Rope Colorful                       leetcode **
//*****************************************************************************
//** Two colors side by side can’t stay,                                     **
//** Bob trims the rope without delay.                                       **
//** He spares the costliest, snips the rest,                                **
//** Till every hue stands out its best.                                     **
//*****************************************************************************

int minCost(char* colors, int* neededTime, int neededTimeSize) {
    int total = 0;
    int maxTime = neededTime[0];
    
    for(int i = 1; i < neededTimeSize; i++)
    {
        if(colors[i] == colors[i - 1])
        {
            if(neededTime[i] < maxTime)
                total += neededTime[i];
            else
            {
                total += maxTime;
                maxTime = neededTime[i];
            }
        }
        else
        {
            maxTime = neededTime[i];
        }
    }

    return total;
}
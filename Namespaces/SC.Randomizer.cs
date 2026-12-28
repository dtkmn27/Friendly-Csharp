namespace SC.Randomizer{
    public class SCRandomizer : Random{
        Random random = new();
        public int RandomChoiceFromMinToMax(int min, int max){
            return this.Next(min, max);
        }
        public int RandomChoiceFromMinWithoutMax(int min){
            return this.Next(min);
        }
        public double RandomDoubleMultipliedByFactor(double factor){
            return this.NextDouble() * factor;
        }
        public bool Chance(int percent){
            int b = random.Next(0,100);
            if(b < percent){
                return true;
            }
            else{
                return false;
            }
        }
        }
    }

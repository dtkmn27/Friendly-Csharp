using System.Numerics;
using SC.Basics;
namespace SC.Maths{
    public static class SCMathematics{
    public static double SquareRoot(double num){
        if(double.IsNaN(num) || double.IsInfinity(num)){
            SCLanguage.ShowMathError();
            SCLanguage.ExecuteCode(0);
            return 0;
        }
        return Math.Sqrt(num);
    }
    public static double Power(double num, double power){
        if(double.IsNaN(num) || double.IsInfinity(num) || double.IsNaN(power) || double.IsInfinity(power)){
            SCLanguage.ShowMathError();
            SCLanguage.ExecuteCode(0);
            return 0;
        }
        return Math.Pow(num, power);
    }
    public static double CubeRoot(double num){
        if(double.IsNaN(num) || double.IsInfinity(num)){
            SCLanguage.ShowMathError();
            SCLanguage.ExecuteCode(0);
            return 0;
        }
        return Math.Cbrt(num);
    }
    public static double Round(double num){
        if(double.IsNaN(num) || double.IsInfinity(num)){
            SCLanguage.ShowMathError();
            SCLanguage.ExecuteCode(0);
            return 0;
        }
        return Math.Round(num, MidpointRounding.AwayFromZero);
    }
    public static double Floor(double num){
        if(double.IsNaN(num) || double.IsInfinity(num)){
            SCLanguage.ShowMathError();
            SCLanguage.ExecuteCode(0);
            return 0;
        }
        return Math.Floor(num);
    }
    }
    public struct BigNumber{
    internal BigInteger Value;
    public BigNumber(BigInteger value)
    {
        Value = value;
    }
    public BigNumber(long value)
    {
        Value = value;
    }
    public BigNumber(int value)
    {
        Value = value;
    }
    public BigNumber(ulong value)
    {
        Value = value;
    }
    public static implicit operator BigNumber(BigInteger v) => new(v);
    public static implicit operator BigInteger(BigNumber v) => v.Value;
    public static implicit operator BigNumber(long v) => new(v);
    public static implicit operator long(BigNumber v) => v;
    public static implicit operator BigNumber(int v) => new(v);
    public static implicit operator int(BigNumber v) => v;
    public static implicit operator BigNumber(ulong v) => new(v);
    public static implicit operator ulong(BigNumber v) => v;
    public static BigNumber operator +(BigNumber a, BigNumber b) => new(a.Value + b.Value);
    public static BigNumber operator -(BigNumber a, BigNumber b) => new(a.Value - b.Value);
    public static BigNumber operator *(BigNumber a, BigNumber b) => new(a.Value * b.Value);
    public static BigNumber operator /(BigNumber a, BigNumber b) => new(a.Value / b.Value);
    public override string ToString() => Value.ToString();
    }
}
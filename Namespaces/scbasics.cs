using SC.Generics;
namespace SC.Basics{
public class Symbols{
    // this is like string
    public static string Lower(string text){
    if(string.IsNullOrWhiteSpace(text)){
       SCLanguage.ShowTypeError();
       SCLanguage.ExecuteCode(0);
       return "";
    }
    return text.ToLower();
}
public static string Upper(string text){
    if(string.IsNullOrWhiteSpace(text)){
       SCLanguage.ShowTypeError();
       SCLanguage.ExecuteCode(0);
       return "";
    }
    return text.ToUpper();
}
    public string Value;
    public Symbols(string value){
        Value = value;
    }
    public static implicit operator Symbols(string value) => new(value);
    public static implicit operator string(Symbols value) => value.Value;
    public static Symbols operator +(Symbols value, Symbols secondValue) => new(value.Value + secondValue.Value);
}

public readonly struct Number{
    // i think you know like what this is
    internal readonly int Value;
    public Number(int value){
        Value = value;
    }
    public static implicit operator Number(int value) => new(value);
    public static implicit operator int(Number value) => value.Value;
    public static Number operator +(Number a, Number b) => new(a.Value + b.Value);
    public static Number operator -(Number a, Number b) => new(a.Value - b.Value);
    public static Number operator *(Number a, Number b) => new(a.Value * b.Value);
    public static Number operator /(Number a, Number b) => new(a.Value / b.Value);
    public static bool operator ==(Number a, Number b){if(ReferenceEquals(a, b))
    {
        return true;
    }
    return a.Value == b.Value;
    }
    public static bool operator <(Number a, Number b){
        if(a.Value < b.Value){
            return true;
        }
        else{
            return false;
        }
    }
    public static bool operator >(Number a, Number b){
        if(a.Value > b.Value){
            return true;
        }
        else{
            return false;
        }
    }
    public static bool operator !=(Number a, Number b) => !(a == b);
    public override string ToString() => Value.ToString();
    public override bool Equals(object? obj) => obj is Number other && this == other;
    public override int GetHashCode() => Value.GetHashCode();
}

public readonly struct OneSymbol{
    // this is like char
    internal readonly char Value;
    public OneSymbol(char value){
        Value = value;
    }
    public static implicit operator OneSymbol(char value) => new(value);
    public static implicit operator char(OneSymbol value) => value.Value; 
}
public readonly struct LogicalBoolean{
    internal readonly bool Value;
    public LogicalBoolean(bool value){
        Value = value;
    }
    public static implicit operator LogicalBoolean(bool value) => new(value);
    public static implicit operator bool(LogicalBoolean value) => value.Value;
}
public readonly struct DoubleNumber{
    internal readonly double Value;
    public DoubleNumber(double value){
        Value = value;
    }
    public static implicit operator DoubleNumber(double value) => new(value);
    public static implicit operator double(DoubleNumber value) => value.Value;
    public static DoubleNumber operator +(DoubleNumber a, DoubleNumber b) => new(a.Value + b.Value);
    public static DoubleNumber operator -(DoubleNumber a, DoubleNumber b) => new(a.Value - b.Value);
    public static DoubleNumber operator *(DoubleNumber a, DoubleNumber b) => new(a.Value * b.Value);
    public static DoubleNumber operator /(DoubleNumber a, DoubleNumber b) => new(a.Value / b.Value);
    public static bool operator <(DoubleNumber a, DoubleNumber b){
        if(a.Value < b.Value){
            return true;
        }
        else{
            return false;
        }
    }
    public static bool operator >(DoubleNumber a, DoubleNumber b){
        if(a.Value > b.Value){
            return true;
        }
        else{
            return false;
        }
    }
    public static bool operator ==(DoubleNumber a, DoubleNumber b)
{
    if (ReferenceEquals(a, b))
    {
        return true;
    }
    return a.Value == b.Value;
}

public static bool operator !=(DoubleNumber a, DoubleNumber b) => !(a == b);
public override string ToString() => Value.ToString();
public override bool Equals(object? obj) => obj is DoubleNumber other && this == other;
public override int GetHashCode() => Value.GetHashCode();
    // fractional numbers, precision up to 15-17 symbols summary
}
public readonly struct FloatNumber{
    internal readonly float Value;
public FloatNumber(float value)
{
    Value = value;
}

public static implicit operator FloatNumber(float value) => new(value);
public static implicit operator float(FloatNumber value) => value.Value;
public static FloatNumber operator +(FloatNumber a, FloatNumber b) => new(a.Value + b.Value);
public static FloatNumber operator -(FloatNumber a, FloatNumber b) => new(a.Value - b.Value);
public static FloatNumber operator *(FloatNumber a, FloatNumber b) => new(a.Value * b.Value);
public static FloatNumber operator /(FloatNumber a, FloatNumber b) => new(a.Value / b.Value);
public static bool operator <(FloatNumber a, FloatNumber b){
        if(a.Value < b.Value){
            return true;
        }
        else{
            return false;
        }
    }
    public static bool operator >(FloatNumber a, FloatNumber b){
        if(a.Value > b.Value){
            return true;
        }
        else{
            return false;
        }
    }
public static bool operator ==(FloatNumber a, FloatNumber b)
{
    if (ReferenceEquals(a, b))
    {
        return true;
    }
    return a.Value == b.Value;
}

public static bool operator !=(FloatNumber a, FloatNumber b) => !(a == b);
public override string ToString() => Value.ToString();
public override bool Equals(object obj) => obj is FloatNumber other && this == other;
public override int GetHashCode() => Value.GetHashCode();
    // fractional numbers, precision up to 6-9 symbols summary
}
public static class SCLanguage{
internal static void ShowTypeError(){
    // i will fix that in 1.0 (name of the method)
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("TypeError: SC21023 Cannot transform into string");
    Console.ResetColor();
}
internal static void ShowNullError(){
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("ValueError: SC20192 Value is null or whitespace");
    Console.ResetColor();
}
internal static int ExecuteCode(int code){
    if(code == 0){
        Console.ForegroundColor = ConsoleColor.Red;
    }
    if(code == 1){
        Console.ForegroundColor = ConsoleColor.Yellow;
    }
    Console.WriteLine($"Execute code: {code}");
    Console.ResetColor();
    return 0;
}
internal static void ShowWarning(string message){
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(message);
    Console.ResetColor();
}
internal static void ShowMathError(){
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("MathError: SC20312 Cannot do operations with NaN or Infinity");
    Console.ResetColor();
}
internal static void ShowIntError(){
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("TypeError: Cannot transform into int");
    Console.ResetColor();
}
internal static void ShowRangeError(){
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("RangeError: SC22131 Arguments are out of range or result is too big");
    Console.ResetColor();
}
public static string WaitForInput(){
    string? input = Console.ReadLine();
    if(input is null){
        ShowNullError();
        ExecuteCode(0);
        return "";
    }
    return input;
}
public static int IntoNumberFromInput(string thing){
    return int.Parse(thing);
}
public static int SafeIntoNumberFromInput(string thing){
    if(int.TryParse(thing, out int num)){
        return num;
    }
    else{
        ExecuteCode(0);
        return 0;
    }
}
public static int SafeWaitForNumberInput(){
    // if you enter something that isn't number you are very stupid
    string input = Console.ReadLine();
    if(int.TryParse(input, out int num)){
        return num;
    }
    else{
        ExecuteCode(0);
        return 0;
    }
}
public static int WaitForNumberInput(){
    // if you enter something that isn't number you are very stupid
    int input = int.Parse(Console.ReadLine());
    return input;
}
public static void Print<T>(T text){
    if(text is null){
        ShowWarning("Warning: SC21239 Value is null, method is stopped");
        ExecuteCode(1);
        return;
    }
    Console.Write(text + " ");
}
public static void Print<T>(SCList<T> text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.Write(t + " ");
    }
}
public static void Print<T>(IEnumerable<T> enumerable){
    if(enumerable is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in enumerable){
        Console.Write(t + " ");
    }
}
public static void Print<T>(IEnumerable<T> enumerable, bool WithoutSpaces){
    if(enumerable is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    if(WithoutSpaces == true){
        foreach(var t in enumerable){
        Console.Write(t);
    }
    }
}
public static void Print<T>(MemoryPart<T> text){
    foreach(var t in text.Va){
        Console.Write(t);
    }
}
public static void PrintWithNewLine<T>(MemoryPart<T> text){
    foreach(var t in text.Va){
        Console.WriteLine(t);
    }
}
public static void PrintWithNewLine<T>(IEnumerable<T> enumerable){
    if(enumerable is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in enumerable){
        Console.Write(t + " ");
    }
}
public static void Print<T>(List<T> text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.Write(t + " ");
    }
}
public static void Print<T>(T[] text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.Write(t);
    }
}
public static void Print<T>(ReadOnlySpan<T> text){
    foreach(var t in text){
        Console.Write(t);
    }
}
public static void Print(BigNumber text){
    Console.Write(text.Value);
}
public static void PrintWithNewLine(BigNumber text){
    Console.WriteLine(text.Value);
}
public static void Print<TKey, TValue>(Dictionary <TKey, TValue> x){
    foreach(var xx in x){
        Console.Write($"{xx.Key} : {xx.Value} ");
    }
}
public static void Print<TKey, TValue>(Dictionary <TKey, TValue> x, bool WithoutSpaces){
    if(x is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    if(WithoutSpaces == true){
    foreach(var xx in x){
        Console.Write($"{xx.Key}{xx.Value}");
    }
    return;
    }
    foreach(var xx in x){
        Console.Write($"{xx.Key} : {xx.Value} ");
    }
}
public static void Print<T>(T[] text, bool WithoutSpaces){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    if(WithoutSpaces == true){
        foreach(var t in text){
            Console.Write(t);
        }
        return;
    }
    foreach(var t in text){
        Console.Write(t + " ");
    }
}
public static void Print<T>(List<T> text, bool WithoutSpaces){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    if(WithoutSpaces == true){
        foreach(var t in text){
            Console.Write(t);
        }
        return;
    }
    foreach(var t in text){
        Console.Write(t + " ");
    }
}
public static void Print<T>(Span<T> text){
    foreach(var t in text){
        Console.Write(t);
    }
}
public static void Print<T>(SCList<T> text, bool WithoutSpaces){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    if(WithoutSpaces == true){
        foreach(var t in text){
            Console.Write(t);
        }
        return;
    }
    foreach(var t in text){
        Console.Write(t + " ");
    }
}
public static bool IsLess(float a, float b){
    if(a < b){
        return true;
    }
    return false;
}
public static bool IsLess(int a, int b){
    if(a < b){
        return true;
    }
    return false;
}
public static bool IsLess(double a, double b){
    if(a < b){
        return true;
    }
    return false;
}
public static bool IsBigger(int a, int b){
    if(a > b){
        return true;
    }
    return false;
}
public static bool IsBigger(float a, float b){
    if(a > b){
        return true;
    }
    return false;
}
public static bool IsBigger(double a, double b){
    if(a > b){
        return true;
    }
    return false;
}
public static void RepeatAndWrite<T>(T x, int count){
    Console.Write(string.Concat(Enumerable.Repeat(x, count)));
}
public static void RepeatAndWrite<T>(T x, int count, bool WithSpaces){
    if(WithSpaces == true){
        Console.Write(string.Concat(Enumerable.Repeat(x + " ", count)));
        return;
    }
    Console.WriteLine(string.Concat(Enumerable.Repeat(x, count)));
}
public static void RepeatAndWriteWithNewLine<T>(T x, int count){
    Console.WriteLine(string.Concat(Enumerable.Repeat(x, count)));
}
public static void PrintWithNewLine(string text){
    if(string.IsNullOrWhiteSpace(text)){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    Console.WriteLine(text);
}
public static void PrintWithNewLine(int text){
    Console.WriteLine(text);
}
public static void PrintWithNewLine<T>(ReadOnlySpan<T> text){
    foreach(var t in text){
        Console.WriteLine(t);
    }
}
public static void PrintWithNewLine<T>(Span<T> text){
    foreach(var t in text){
        Console.Write(t);
    }
}
public static void PrintWithNewLine(double text){
    Console.WriteLine(text);
}
public static void PrintWithNewLine(float text){
    Console.WriteLine(text);
}
public static void PrintWithNewLine(Number text){
    Console.WriteLine(text);
}
public static void PrintWithNewLine(bool text){
    Console.WriteLine(text);
}
public static void PrintWithNewLine<T>(T[] text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.WriteLine(t);
    }
}
public static void PrintWithNewLine<T>(List<T> text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.WriteLine(t);
    }
}
public static void PrintWithNewLine<T>(SCList<T> text){
    if(text is null){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    foreach(var t in text){
        Console.WriteLine(t);
    }
}
public static void PrintWithNewLine<TKey, TValue>(Dictionary <TKey, TValue> x){
    foreach(var xx in x){
        Console.WriteLine($"{xx.Key} : {xx.Value} ");
    }
}
public static void PrintType<T>(T a){
    if(a is null){
        SCLanguage.ShowNullError();
        ExecuteCode(0);
        return;
    }
    Console.Write(a.GetType());
}
public static void PrintTypeWithNewLine<T>(T a){
    if(a is null){
        SCLanguage.ShowNullError();
        ExecuteCode(0);
        return;
    }
    Console.WriteLine(a.GetType());
}
public static void OnlyStringPrint(string text){
    if(string.IsNullOrWhiteSpace(text)){
        ShowNullError();
        ExecuteCode(0);
        return;
    }
    Console.WriteLine(text);
}
}
}
# Friendly C# Docs
## Get started
To work with Friendly C#, first you must write 
```
dotnet add package FriendlyCsharp
```
without this, you won't be able to work.
> NOTE: You can use <a href = "https://github.com/dtkmn27/SCLang/raw/main/Libraries.zip" download> another installation method.</a>
## Installation instructions
1.Install <a href = "https://github.com/dtkmn27/SCLang/raw/main/Libraries.zip" download> Libraries.zip.</a>
2.Extract Libraries.zip.
3.Move the extracted files into your project.
>NOTE: That instructions are useless if you chose first option.
## SC.Basics
### SCLanguage
SCLanguage is a basic static class in the SC.Basics namespace which is usually used for simple programs or debugging.
## Main static methods of SCLanguage:
**Print()**
Writes text in the console without new line
**PrintWithNewLine()**
Writes text in the console with new line
**WaitForInput()**
Waits for input in the console
**WaitForNumberInput()**
Waits for number input in the console
**SafeWaitForNumberInput()**
Waits for number input in the console safely
**IntoNumberFromInput()**
Parses input into number 
**SafeIntoNumberFromInput()**
Parses input into number safely
## All static methods of SCLanguage:
**WaitForInput()** 
**IntoNumberFromInput()**
**SafeIntoNumberFromInput()**
**WaitForNumberInput()**
**SafeWaitForNumberInput()**
**Print()** (overloaded)
**PrintWithNewLine()** (overloaded)
**IsLess()** (overloaded)
**IsBigger()** (overloaded)
**RepeatAndWrite()** (overloaded)
**RepeatAndWriteWithNewLine()** (overloaded)
**PrintType()** 
**PrintTypeWithNewLine()**
**OnlyStringPrint()**
> NOTE: Some methods in SCLanguage can throw exceptions.
## SC.Json
### SCJson
SCJson is a static class in the SC.Json namespace which is always used for working with JSON.
## All static methods of SCJson
**ToJson()**
**FromJsonIntoObject()**
## SC.Maths
### SCMathematics
SCMathematics is a static mathematical class in the SC.Maths namespace which is always used for mathematical operations.
## All static methods of SCMathematics:
**SquareRoot()**
Calculates square root of the specified number
**Power()**
Raises the specified number to the specified power 
**CubeRoot()**
Calculates cube root of the specified number
**Round()**
Rounds the specified number
**Floor()**
Floors the specified number
## SC.Generics
### SCList
SCList is a class derived from List.
## All static methods of SCList
**ContainsValue()**
**AddToList()**
**RemoveItemInListByIndex()**
**RemoveItemInListByValue()**
### SCDictionary
SCDictionary is a class derived from Dictionary.
## All static methods of SCDictionary
**ContainsKey()**
**ContainsValue**
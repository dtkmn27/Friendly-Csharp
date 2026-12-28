using SC.Basics;
namespace SC.Generics{
public class SCList<T> : List<T>{
public bool ContainsValue(T whatcontains){
    if(whatcontains is null){
        SCLanguage.ShowNullError();
        SCLanguage.ExecuteCode(0);
        return false;
    }
    if(this.Contains(whatcontains)){
        return true;
    }
    return false;
}
public void AddToList(T adder){
    if(adder is null){
        SCLanguage.ShowNullError();
        SCLanguage.ExecuteCode(0);
        return;
    }
    this.Add(adder);
}
public void RemoveItemInListByIndex(int index){
    if(index >= this.Count || index < 0){
        SCLanguage.ShowRangeError();
        SCLanguage.ExecuteCode(0);
        return;
    }
    this.RemoveAt(index);
}
public void RemoveItemInListByValue(T value){
    if(value is null){
        SCLanguage.ShowNullError();
        SCLanguage.ExecuteCode(0);
        return;
    }
    this.Remove(value);
}
}
public class SCDictionary<TKey, TValue> : Dictionary<TKey, TValue>
where TKey : notnull
{
    public bool ContainsKey(TKey? key){
        if(key is null){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return false;
        }
        if(base.ContainsKey(key)){
            return true;
        }
        return false;
    }
    public bool ContainsValue(TValue? Value){
        if(Value is null){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return false;
        }
        if(base.ContainsValue(Value)){
            return true;
        }
        return false;
    }
}
}
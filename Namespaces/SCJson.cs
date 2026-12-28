using System.Text.Json;
namespace SC.Json{
    public static class SCJson{
        public static string ToJson<T>(T obj){
            return JsonSerializer.Serialize(obj);
        }
        public static T FromJsonIntoObject<T>(string json){
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
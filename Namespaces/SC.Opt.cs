namespace SC.Optimization{
    public ref struct MemoryPart<T>{
        internal Span<T> Va = new();
        public MemoryPart(Span<T> v){
        Va = v;
        }
        public static implicit operator MemoryPart<T>(Span<T> Va) => new MemoryPart<T>(Va);
        public override string ToString() => Va.ToString();
        public Span<T> Cut(int start, int length){
            return Va.Slice(start, length);
        }
    }
    public static class MemoryPartExtensions{
        public static MemoryPart<char> ToMemoryPart(this string vaa){
            return new MemoryPart<char>(vaa.ToCharArray());
        }
    }
    public readonly ref struct ReadOnlyMemoryPart<T>{
        internal readonly ReadOnlySpan<T> Va = new();
        public ReadOnlyMemoryPart(ReadOnlySpan<T> v){
        Va = v;
        }
        public static implicit operator ReadOnlyMemoryPart<T>(ReadOnlySpan<T> Va) => new ReadOnlyMemoryPart<T>(Va);
        public override string ToString() => Va.ToString();
        public ReadOnlySpan<T> Cut(int start, int length){
            return Va.Slice(start, length);
        }
    }
    public static class ReadOnlyMemoryPartExtensions{
        public static ReadOnlyMemoryPart<char> ToReadOnlyMemoryPart(this string vaa){
            return new ReadOnlyMemoryPart<char>(vaa);
        }
    }
    public struct StoredMemoryPart<T>{
        internal Memory<T> Va = new();
        public StoredMemoryPart(Memory<T> v){
        Va = v;
        }
        public static implicit operator StoredMemoryPart<T>(Memory<T> Va) => new StoredMemoryPart<T>(Va);
        public override string ToString() => Va.ToString();
    }
    public static class StoredMemoryPartExtensions{
        public static StoredMemoryPart<char> ToStoredMemoryPart(this string vaa){
            return new StoredMemoryPart<char>(vaa.ToCharArray());
        }
    }
    public readonly struct ReadOnlyStoredMemoryPart<T>{
        internal readonly ReadOnlyMemory<T> Va = new();
        public ReadOnlyStoredMemoryPart(ReadOnlyMemory<T> v){
        Va = v;
        }
        public static implicit operator ReadOnlyStoredMemoryPart<T>(ReadOnlyMemory<T> Va) => new ReadOnlyStoredMemoryPart<T>(Va);
        public override string ToString() => Va.ToString();
    }
    public static class ReadOnlyStoredMemoryPartExtensions{
        public static ReadOnlyStoredMemoryPart<char> ToReadOnlyStoredMemoryPart(this string vaa){
            return new ReadOnlyStoredMemoryPart<char>(vaa.ToCharArray());
        }
    }
}

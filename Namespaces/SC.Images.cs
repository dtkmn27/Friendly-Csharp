using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
namespace SC.Images{
    public enum SCFormats{
        PNG,
        JPEG,
        WEBP
    }
    public static class SCImages{
        public static void Convert(string file, string destinationPath, string destinationType){
            using Image image = Image.Load(file);
            if(destinationType.Equals("JPG", StringComparison.OrdinalIgnoreCase) || destinationType.Equals("JPEG", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new JpegEncoder());
            }
            else if(destinationType.Equals("PNG", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new PngEncoder());
            }
            else if(destinationType.Equals("WEBP", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new WebpEncoder());
            }
            else{
                throw new NotSupportedException("Unsupported format.");
            }
        }
        public static void Convert(string file, string destinationPath, string destinationType, string newName){
            using Image image = Image.Load(file);
            if(destinationType.Equals("JPG", StringComparison.OrdinalIgnoreCase) || destinationType.Equals("JPEG", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new JpegEncoder());
            }
            else if(destinationType.Equals("PNG", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new PngEncoder());
            }
            else if(destinationType.Equals("WEBP", StringComparison.OrdinalIgnoreCase)){
                image.Save(destinationPath, new WebpEncoder());
            }
            else{
                throw new NotSupportedException("Unsupported format.");
            }
            File.Move(destinationPath, newName);
        }
        public static void Convert(string file, string destinationPath, SCFormats destinationType){
            using Image image = Image.Load(file);
            if(destinationType.Equals(SCFormats.JPEG)){
                image.Save(destinationPath, new JpegEncoder());
            }
            else if(destinationType.Equals(SCFormats.PNG)){
                image.Save(destinationPath, new PngEncoder());
            }
            else if(destinationType.Equals(SCFormats.WEBP)){
                image.Save(destinationPath, new WebpEncoder());
            }
            else{
                throw new NotSupportedException("Unsupported format.");
            }
        }
        public static void Convert(string file, string destinationPath, SCFormats destinationType, string newName){
            using Image image = Image.Load(file);
            if(destinationType.Equals(SCFormats.JPEG)){
                image.Save(destinationPath, new JpegEncoder());
            }
            else if(destinationType.Equals(SCFormats.PNG)){
                image.Save(destinationPath, new PngEncoder());
            }
            else if(destinationType.Equals(SCFormats.WEBP)){
                image.Save(destinationPath, new WebpEncoder());
            }
            else{
                throw new NotSupportedException("Unsupported format.");
            }
            File.Move(destinationPath, newName);
        }
        public static void Resize(string oldName, string newPath, int width, int height){
            using Image image = Image.Load(oldName);
            image.Mutate(x => x.Resize(width, height));
            image.Save(newPath);   
        }
        public static void Resize(string oldName, string newPath, int width, int height, string newName){
            using Image image = Image.Load(oldName);
            image.Mutate(x => x.Resize(width, height));
            image.Save(newPath);
            File.Move(newPath, newName);
        }
        public static void Rotate(string file, string newPath, float degree){
            using Image image = Image.Load(file);
            image.Mutate(x => x.Rotate(degree));
            image.Save(newPath);
        }
        public static void Rotate(string file, string newPath, float degree, string newName){
            using Image image = Image.Load(file);
            image.Mutate(x => x.Rotate(degree));
            image.Save(newPath);
            File.Move(newPath, newName); 
        }
        public static void Flip(string file, string newPath, string direction){
            using Image image = Image.Load(file);
            if(direction.Equals("Horizontal", StringComparison.OrdinalIgnoreCase)){
                image.Mutate(x => x.Flip(FlipMode.Horizontal));
            }
            else if(direction.Equals("Vertical", StringComparison.OrdinalIgnoreCase)){
                image.Mutate(x => x.Flip(FlipMode.Vertical));
            }
            else{
                throw new ArgumentException($"Unknown direction : {direction}.");
            }
            image.Save(newPath);
        }
        public static void Flip(string file, string newPath, string direction, string newName){
            using Image image = Image.Load(file);
            if(direction.Equals("Horizontal", StringComparison.OrdinalIgnoreCase)){
                image.Mutate(x => x.Flip(FlipMode.Horizontal));
            }
            else if(direction.Equals("Vertical", StringComparison.OrdinalIgnoreCase)){
                image.Mutate(x => x.Flip(FlipMode.Vertical));
            }
            else{
                throw new ArgumentException($"Unknown direction : {direction}.");
            }
            image.Save(newPath);
            File.Move(newPath, newName);
        }
        public static void Crop(string file, string newPath, int x, int y, int width, int height){
            using Image image = Image.Load(file);
            image.Mutate(z => z.Crop(new Rectangle(x, y, width, height)));
            image.Save(newPath);
        }
        public static void Crop(string file, string newPath, int x, int y, int width, int height, string newName){
            using Image image = Image.Load(file);
            image.Mutate(z => z.Crop(new Rectangle(x, y, width, height)));
            image.Save(newPath);
            File.Move(newPath, newName);
        }
    }
}
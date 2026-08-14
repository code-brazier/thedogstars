using System;
using System.Reflection;

class Program {
    static void Main() {
        try {
            Console.WriteLine("Loading Assembly...");
            // Using the absolute path this time to avoid the previous crash
            string dllPath = "/home/jonathan/gemini/thedogstars/TheDogStars.Core/bin/Debug/net10.0/TheDogStars.Core.dll";
            var asm = Assembly.LoadFrom(dllPath);
            
            Console.WriteLine($"Successfully loaded: {asm.FullName}");
            Console.WriteLine("Extracting types...");
            
            foreach(var t in asm.GetTypes()) {
                Console.WriteLine($"\nFOUND TYPE:");
                Console.WriteLine($"- FullName (including namespace): {t.FullName}");
                Console.WriteLine($"- Name (just the class name): {t.Name}");
                Console.WriteLine($"- Namespace: {(string.IsNullOrEmpty(t.Namespace) ? "<Global Namespace>" : t.Namespace)}");
            }
        } catch (Exception ex) {
            Console.WriteLine("CRASHED: " + ex.Message);
        }
    }
}

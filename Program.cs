namespace TextToBmp
{
    using System;
    using System.IO;
    using System.Text;

    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return;
            }
    
            string mode = args[0].ToLower();
    
            switch (mode)
            {
                case "-w":
                case "--write":
                case "write":
                    if (args.Length < 3)
                    {
                        Console.WriteLine("Error: Missing file path or text input for write mode.");
                        PrintHelp();
                        return;
                    }
    
                    string writePath = args[1];
                    string textToSave = args[2];
    
                    try
                    {
                        string? directory = Path.GetDirectoryName(writePath);
                        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }
    
                        SaveTextAsBmp(textToSave, writePath);
                        Console.WriteLine($"File successfully created: {writePath}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error while writing: {ex.Message}");
                    }
                    break;
    
                case "-r":
                case "--read":
                case "read":
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Error: Missing file path for read mode.");
                        PrintHelp();
                        return;
                    }
    
                    string readPath = args[1];
    
                    if (!File.Exists(readPath))
                    {
                        Console.WriteLine($"Error: File not found at path '{readPath}'");
                        return;
                    }
    
                    try
                    {
                        var str = ReadTextFromBmp(readPath);
                        Console.WriteLine($"Extracted text: {str}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error while reading: {ex.Message}");
                    }
                    break;
    
                default:
                    Console.WriteLine($"Unknown option: {mode}");
                    PrintHelp();
                    break;
            }
        }

        static void PrintHelp()
        {
            Console.WriteLine("\nUsage:");
            Console.WriteLine("  tbmp -w <file_path> <text_to_encode>");
            Console.WriteLine("  tbmp -r <file_path>");
            Console.WriteLine("\nOptions:");
            Console.WriteLine("  -w, --write, write    Encode text into a BMP image file");
            Console.WriteLine("  -r, --read,  read     Decode text from a BMP image file");
            Console.WriteLine("\nExamples:");
            Console.WriteLine("  tbmp -w ./output/image.bmp \"YOUR TEXT DATA\"");
            Console.WriteLine("  tbmp -r /var/tmp/image.bmp");
        }

        static void SaveTextAsBmp(string text, string path)
        {
            byte[] asciiBytes = Encoding.ASCII.GetBytes(text);

            int width = (int)Math.Ceiling(Math.Sqrt(asciiBytes.Length));
            int height = width;

            int padding = (4 - (width % 4)) % 4;
            int rowSize = width + padding;
            int dataSize = rowSize * height;

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                // --- BITMAP FILE HEADER (14 bytes) ---
                writer.Write((ushort)0x4D42);            // FType "BM"
                writer.Write(14 + 40 + 1024 + dataSize); // FSize
                writer.Write((ushort)0);                 // Reserve 1
                writer.Write((ushort)0);                 // Reserve 2
                writer.Write(14 + 40 + 1024);            // Shift to pixels

                // --- DIB HEADER (BITMAPINFOHEADER) (40 bytes) ---
                writer.Write(40);                        // Title Size
                writer.Write(width);                     // Width
                writer.Write(height);                    // Height
                writer.Write((ushort)1);                 // Demension
                writer.Write((ushort)8);                 // Color Depth (8 bit)
                writer.Write(0);                         // Compression (0 = BI_RGB, no)
                writer.Write(dataSize);                  // Data Size
                writer.Write(0);                         // X pixels per m
                writer.Write(0);                         // Y pixels per m
                writer.Write(256);                       // Colors total
                writer.Write(0);                         // Colors (0 = all)

                // --- COLOR TABLE (1024 bytes) ---
                for (int i = 0; i < 256; i++)
                {
                    writer.Write((byte)i); // Blue
                    writer.Write((byte)i); // Green
                    writer.Write((byte)i); // Red
                    writer.Write((byte)0); // Reserved
                }

                // --- PIXEL DATA ---
                // From Bottom to Top
                for (int y = height - 1; y >= 0; y--)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int index = y * width + x;
                        if (index < asciiBytes.Length)
                            writer.Write(asciiBytes[index]);
                        else
                            writer.Write((byte)0); // Fill space with black color
                    }

                    // Padding by 4
                    for (int p = 0; p < padding; p++)
                        writer.Write((byte)0);
                }
            }
        }

        static string ReadTextFromBmp(string path)
        {
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                // offset on 10 and take 4 bytes
                reader.BaseStream.Seek(10, SeekOrigin.Begin);
                int dataOffset = reader.ReadInt32();

                // 2. Read Witdth
                reader.BaseStream.Seek(18, SeekOrigin.Begin);
                int width = reader.ReadInt32();
                int height = reader.ReadInt32();

                // 3. Calculate padding
                int padding = (4 - (width % 4)) % 4;

                // pixels of image
                reader.BaseStream.Seek(dataOffset, SeekOrigin.Begin);

                byte[] allBytes = new byte[width * height];

                // 4. Data read (from bottom to top)
                for (int y = height - 1; y >= 0; y--)
                {
                    // Pixel data of row
                    byte[] rowData = reader.ReadBytes(width);

                    // Copy row
                    Array.Copy(rowData, 0, allBytes, y * width, width);

                    // Skip junk bytes
                    reader.BaseStream.Seek(padding, SeekOrigin.Current);
                }

                return Encoding.ASCII.GetString(allBytes).TrimEnd('\0');
            }
        }
    }
}

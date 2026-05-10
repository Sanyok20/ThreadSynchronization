using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace ThreadSynchronization
{
    class Statistics
    {
        private int words;
        private int lines;
        private int punctuation;

        public int Words => words;
        public int Lines => lines;
        public int Punctuation => punctuation;

        public void AddWords(int count)
        {
            Interlocked.Add(ref words, count);
        }

        public void AddLines(int count)
        {
            Interlocked.Add(ref lines, count);
        }

        public void AddPunctuation(int count)
        {
            Interlocked.Add(ref punctuation, count);
        }
    }

    class Program
    {
        static readonly char[] punctuationMarks =
        {
            '.', ',', ';', ':', '-', '—', '‒', '…',
            '!', '?', '"', '\'',
            '«', '»', '(', ')',
            '{', '}', '[', ']',
            '<', '>', '/'
        };

        static Statistics stats = new Statistics();

        static void AnalyzeFile(object pathObj)
        {
            string path = (string)pathObj;

            string text = File.ReadAllText(path);

            int wordCount = text
                .Split(new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries)
                .Length;

            int lineCount = File.ReadAllLines(path).Length;

            int punctuationCount = text.Count(c => punctuationMarks.Contains(c));

            stats.AddWords(wordCount);
            stats.AddLines(lineCount);
            stats.AddPunctuation(punctuationCount);

            Console.WriteLine($"File : {Path.GetFileName(path)}");
            Console.WriteLine($"Words : {wordCount}");
            Console.WriteLine($"Lines : {lineCount}");
            Console.WriteLine($"Punctuation marks : {punctuationCount}");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            string directoryPath = @"C:\Files";

            string[] files = Directory.GetFiles(directoryPath, "*.txt");

            Thread[] threads = new Thread[files.Length];

            for (int i = 0; i < files.Length; i++)
            {
                threads[i] = new Thread(AnalyzeFile);
                threads[i].Start(files[i]);
            }

            foreach (Thread t in threads)
            {
                t.Join();
            }

            Console.WriteLine("----- TOTAL STATISTICS -----");
            Console.WriteLine($"Total words : {stats.Words}");
            Console.WriteLine($"Total lines : {stats.Lines}");
            Console.WriteLine($"Total punctuation marks : {stats.Punctuation}");
        }
    }
}
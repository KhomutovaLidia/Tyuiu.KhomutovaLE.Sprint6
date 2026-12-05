using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KhomutovaLE.Sprint6.Task6.V1.Lib
{
    public class DataService : ISprint6Task6V1
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] array = text.Split(new char[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string[] res = new string[array.Length];
            int i = 0;
            foreach (string s in array)
            {
                foreach (string line in s.Split(" "))
                {
                    res[i] = line;
                    break;
                }
                i++;
                continue;
            }
            return string.Join(" ", res);
        }
    }
}

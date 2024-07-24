using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HrOutput
{
    class TextFileAppender
    {
        private string filePath;
        private int maxLines = 1000;
        private int deleteLineCount = 100;

        public TextFileAppender(string filePath)
        {
            this.filePath = filePath;
            if (!File.Exists(filePath))
            {

                try
                {
                    File.Create(filePath).Close();
                }
                catch
                {
                    MessageBox.Show("Error creating license log file");
                }
            }

        }

        public void AppendLine(string line)
        {
            if (!File.Exists(filePath))
            {
                try
                {
                    File.Create(filePath).Close();
                }
                catch
                {
                    MessageBox.Show("Error creating license log file");
                    return;
                }
            }

            var lines = File.ReadAllLines(filePath).ToList();
            if (lines.Count > maxLines)
            {
                lines.RemoveRange(0, deleteLineCount);
                File.WriteAllLines(filePath, lines);
            }

            using (StreamWriter writer = File.AppendText(filePath))
            {
                writer.WriteLine(line);
                writer.Close();
            }
        }
    }
}

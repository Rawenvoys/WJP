using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.BLL.Services
{
    public class FileService
    {
        public string CombineFilePath(string contentPath)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var filePath = Path.Combine(baseDir, contentPath);
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Cannot find file: {contentPath}. ");

                return filePath;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string GetFileContent(string contentPath)
        {
            try
            {
                var filePath = CombineFilePath(contentPath);
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

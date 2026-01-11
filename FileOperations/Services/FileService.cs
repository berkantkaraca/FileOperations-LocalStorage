using FileOperations.Operations;

namespace FileOperations.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FileService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<bool> CopyFileAsync(string path, IFormFile file)
        {
            try
            {
                await using FileStream fileStream = new(path, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024, useAsync: false);

                await file.CopyToAsync(fileStream);
                await fileStream.FlushAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private Task<string> FileRenameAsync(string path, string fileName)
        {
            string extension = Path.GetExtension(fileName);
            string baseName = NameOperation.CharacterRegulatory(
                Path.GetFileNameWithoutExtension(fileName)
            );

            string newFileName = $"{baseName}{extension}";
            int counter = 1;

            while (File.Exists(Path.Combine(path, newFileName)))
            {
                newFileName = $"{baseName}-{counter}{extension}";
                counter++;
            }

            return Task.FromResult(newFileName);
        }

        public async Task<List<(string fileName, string path)>> UploadAsync(string path, IFormFileCollection files)
        {
            //wwwroot/path
            string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, path);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            List<(string fileName, string path)> datas = new();
            List<bool> results = new();

            foreach (IFormFile file in files)
            {
                string fileNewName = await FileRenameAsync(uploadPath, file.FileName);

                bool result = await CopyFileAsync($"{uploadPath}\\{fileNewName}", file);
                datas.Add((fileNewName, $"{path}\\{fileNewName}"));
                results.Add(result);
            }

            if (results.All(r => r.Equals(true)))
                return datas;

            //todo: eğerki yukarıdaki if geçerli değilse sunucuda bir hata olduğuna dair bir exception fırlatılacak

            return null;
        }
    }
}

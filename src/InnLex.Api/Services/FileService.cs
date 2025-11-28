namespace InnLex.Api.Services
{
    public interface IFileService
    {
        public string? SaveImage(IFormFile imageFile);

        public Dictionary<int, string?> SaveImages(IList<IFormFile> imageFiles);

        public bool DeleteImage(string imageFileName);

        public bool DeleteImages(string[] imageFileNames);

        public bool HasError();

        public string ErrorMessages();
    }

    public class FileService : IFileService
    {
        private readonly string _uploadPath;

        private readonly string _uploadImagePath;

        private readonly string[] _allowedImageExtensions = new string[] { ".jpg", ".jpeg", ".png", ".gif" };

        private readonly List<string> _errors = new();

        private readonly List<string> _successfulUploads = new();

        public FileService()
        {
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            _uploadImagePath = Path.Combine(_uploadPath, "images");
        }

        private bool CheckDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
            }
            catch { return false; }

            return true;
        }

        public string? SaveImage(IFormFile imageFile)
        {
            try
            {
                if (!CheckDirectory(_uploadImagePath))
                {
                    _errors.Add($"Não foi possível realizar o upload da imagem! ({imageFile.FileName})");
                    return null;
                }

                var extension = Path.GetExtension(imageFile.FileName);

                if (!_allowedImageExtensions.Contains(extension))
                {
                    _errors.Add($"Apenas as extensões {string.Join(", ", _allowedImageExtensions)} são permitidas.");
                    return null;
                }

                var newFileName = $"{Guid.NewGuid().ToString()}{extension}";

                var destinyPath = Path.Combine(_uploadImagePath, newFileName);

                var stream = new FileStream(destinyPath, FileMode.Create);

                imageFile.CopyTo(stream);

                stream.Close();

                _successfulUploads.Add(destinyPath);

                return newFileName;
            }
            catch
            {
                _errors.Add($"Um erro ocorreu ao realizar o upload da imagem! ({imageFile.FileName})");
                return null;
            }
        }

        public Dictionary<int, string?> SaveImages(IList<IFormFile> imageFiles)
        {
            var images = new Dictionary<int, string?>();

            for (var i = 0; i < imageFiles.Count; i++)
                images.Add(i, SaveImage(imageFiles[i]));

            if (images.Any(x => x.Value == null))
                foreach (var path in _successfulUploads)
                {
                    DeleteFile(path);
                    _successfulUploads.Clear();
                }

            return images;
        }

        public bool DeleteImage(string imageFileName)
        {
            try
            {
                var imagePath = Path.Combine(_uploadImagePath, imageFileName);

                DeleteFile(imagePath);
            }
            catch
            {
                _errors.Add($"Um erro ocorreu ao realizar a exclusão da imagem! ({imageFileName})");
                return false;
            }

            return true;
        }

        public bool DeleteImages(string[] imageFileNames)
        {
            var success = true;

            foreach (var imageFileName in imageFileNames)
                if (!DeleteImage(imageFileName))
                    success = false;

            return success;
        }

        private void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { throw new Exception(); }
        }

        public bool HasError() => _errors.Count() > 0;

        public string ErrorMessages() => string.Join("\n", _errors);
    }
}

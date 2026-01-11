using FileOperations.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileOperations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;

        public FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Upload()
        {
            await _fileService.UploadAsync("resource/files", Request.Form.Files);

            return Ok();
        }
    }
}

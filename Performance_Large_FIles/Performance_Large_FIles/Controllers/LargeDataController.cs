using Microsoft.AspNetCore.Mvc;

namespace Performance_Large_FIles.Controllers
{
    public class LargeDataController : Controller
    {
        public async Task<IActionResult> UploadFileBad()
        {
            using var reader = new StreamReader(Request.Body);
            reader.ReadToEndAsync();
        }

        [DisableRequestSizeLimit] //Allows larger files than default limit
        public async Task<IActionResult> UploadFileGood(string fileName = "uploaded_file.bin")
        {

            var filePath = Path.Combine(Path.GetTempPath, filename);

            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                await Request.Body.CopyToAsync(fileStream);
            }

        }
    }
}

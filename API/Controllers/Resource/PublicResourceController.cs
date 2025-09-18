using API.Data;
using API.Models;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace API.Controllers.Resource
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicResourceController : ControllerBase
    {
        private readonly ARSDBContext ctx;
        private readonly IWebHostEnvironment env;
        private const string UPLOAD_FOLDER = "Upload";

        public PublicResourceController(ARSDBContext ctx, IWebHostEnvironment env)
        {
            this.ctx = ctx;
            this.env = env;
        }

        [HttpGet]
        [Route("img/{img}")]
        public async Task<ActionResult> GetImage(string img)
        {

            try
            {
                // Kết nối tới Azure Blob Storage
                var blobContainerClient = new BlobContainerClient(
                    "DefaultEndpointsProtocol=https;AccountName=imagestorage00;AccountKey=UdqOR2oHYT5Y/Ljb7mGbIxHSO2DB13ZJztAxXRdGAQ/sR98Ct5P4eYPZKDxbwHCnim4/K4yh4czq+AStbqD1Jg==;EndpointSuffix=core.windows.net;",
                    "storageimage"
                );

                var blobClient = blobContainerClient.GetBlobClient(img);

                if (await blobClient.ExistsAsync())
                {
                    var blobStream = await blobClient.OpenReadAsync();

                    new FileExtensionContentTypeProvider().TryGetContentType(img, out var contentType);

                    return File(blobStream, contentType ?? "application/octet-stream");
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest("Error occurred: " + ex.Message);
            }
        }

        [HttpPost]
        [Route("Create/img")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> CreateImage([FromForm] string Name, [FromForm] string Location,
            [FromForm] string Title, [FromForm] string Context, [FromForm] string Description,
            [FromForm] bool Status, [FromForm] string Owner, [FromForm] string URLConnection,
            [FromForm] IFormFile file)
        {
            if (file == null)
            {
                return BadRequest("No file to Create");
            }

            var blobContainerClient = new BlobContainerClient(
       "DefaultEndpointsProtocol=https;AccountName=imagestorage00;AccountKey=UdqOR2oHYT5Y/Ljb7mGbIxHSO2DB13ZJztAxXRdGAQ/sR98Ct5P4eYPZKDxbwHCnim4/K4yh4czq+AStbqD1Jg==;EndpointSuffix=core.windows.net;",
       "storageimage"  // Tên container trong Blob Storage
   );

            // Tạo tên tệp duy nhất cho ảnh
            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var blobClient = blobContainerClient.GetBlobClient(uniqueFileName);

            // Upload ảnh lên Blob Storage
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            // Lấy URL của ảnh sau khi upload
            var imageUrl = blobClient.Uri.ToString();

            // Tạo đối tượng PublicResource
            PublicResource publicResource = new PublicResource
            {
                Name = Name,
                Location = Location,
                Type = Path.GetExtension(file.FileName),  // Lấy phần mở rộng của tệp
                Title = Title,
                Context = Context,
                Description = Description,
                Status = Status,
                Owner = Owner,
                URLConnetion = imageUrl,
            };

            try
            {
                ctx.Add(publicResource);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest("Create Failed :" + ex.Message);
            }

            return Ok();
        }
    }
}

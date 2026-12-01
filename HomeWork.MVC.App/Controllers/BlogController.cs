using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HomeWork.MVC.App.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [ActionName("Index")]
        public async Task<IActionResult> BlogIndex()
        {
            List<BlogModel> lst = await _blogService.blogList();
            return View("BlogIndex",lst);
        }

        [ActionName("Create")]

        public async Task<IActionResult> BlogCreate()
        {
            return View("BlogCreate");
        }

        [HttpPost]

        [ActionName("Save")]

        public async Task<IActionResult> BlogSave(BlogRequestModel requestModel)
        {
            var result=await _blogService.blogSave(requestModel);
            string message = result ? "Blog saved successfully" : "Failed to save the blog";
            return Json(new
            {
                IsSuccess = result,
                Message = message
            });
        }


        [HttpGet]
        [ActionName("Edit")]
        public async Task<IActionResult> BlogGetById(int id)
        {
            var result=await _blogService.blogById(id);
            if(result is null)
            {
                return NotFound();
            }
            return View("BlogEdit", result);
        }


        [HttpPatch]
        [ActionName("Update")]

        public async Task<IActionResult> BlogUpdate(BlogRequestModel requestModel)
        {
            var result=await _blogService.blogUpdate(requestModel);
            string message = result ? "Updated!" : "Failed to update";
            return Json(new
            {
                IsSuccess = result,
                Message = message
            });
        }

       

        [HttpGet]
        [ActionName("Delete")]

        public async Task<IActionResult> BlogDeleted(int id)
        {
           var result=await _blogService.blogDelete(id);
            string message = result ? "Deleted!" : "Failed to delete";
            return Json(new
            {
                IsSuccess = result,
                Message = message
            });
        }


    }

    public class BlogService : IBlogService 
    {
        private readonly IConfiguration _configuration;

        private readonly string _connectionString;

        public BlogService(IConfiguration configuration)
        {
            _configuration = configuration;

            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }

        
        public async Task<List<BlogModel>> blogList()
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var lst = await db.QueryAsync<BlogModel>("select * from Tbl_Blog where DeleteFlag=@DeleteFlag", new
            {
                DeleteFlag = false
            });
            return lst.ToList();
        }

        public async Task<bool> blogSave(BlogRequestModel reqestModel)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var result=await db.ExecuteAsync("insert into Tbl_Blog (BlogTitle,BlogAuthor,BlogContent,DeleteFlag) values(@BlogTitle,@BlogAuthor,@BlogContent,@DeleteFlag)",new 
            {
                BlogTitle = reqestModel.BlogTitle,
                BlogAuthor = reqestModel.BlogAuthor,
                BlogContent = reqestModel.BlogContent,
                DeleteFlag = false
            });
            return result > 0;
        }

        public async Task<BlogModel> blogById(int id)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var lst=await db.QueryFirstOrDefaultAsync<BlogModel>("select * from Tbl_Blog where BlogId=@BlogId", new
            {
                BlogId = id
            });
            return lst;
        }


        public async Task<bool> blogUpdate(BlogRequestModel requestModel)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
           var result=await db.ExecuteAsync(@"UPDATE Tbl_Blog
                                              SET BlogTitle = COALESCE(@BlogTitle, BlogTitle),
                                                  BlogAuthor = COALESCE(@BlogAuthor, BlogAuthor),
                                                  BlogContent = COALESCE(@BlogContent, BlogContent)
                                              WHERE BlogId = @BlogId", new
                                                {
                                                                    requestModel.BlogId,
                                                                       requestModel.BlogTitle,
                                                                       requestModel.BlogAuthor,
                                                                       requestModel.BlogContent

                                                });
            return result > 0;
        }

        public async Task<bool> blogDelete(int id)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            
            var result=await db.ExecuteAsync("update Tbl_Blog set DeleteFlag=@DeleteFlag where BlogId=@BlogId", new
            {
                DeleteFlag = true,
                BlogId = id
            });

            return result > 0;
        }
    }

    public interface IBlogService
    {
        Task<List<BlogModel>> blogList();
        Task<bool> blogSave(BlogRequestModel reqestModel);

        Task<BlogModel> blogById(int id);

        Task<bool> blogUpdate(BlogRequestModel reqestestModel);

        Task<bool> blogDelete(int id);
    }

    public class BlogModel
    {
        public int BlogId { get; set; }

        public string BlogTitle { get; set; }

        public string BlogAuthor { get; set; }

        public string BlogContent { get; set; }

        public int DeleteFlag { get; set; }

     
    }

    public class BlogRequestModel
    {
        public int BlogId { get; set; }
        public string BlogTitle { get; set; }
        public string BlogAuthor { get; set; }
        public string BlogContent { get; set; }
    }
}

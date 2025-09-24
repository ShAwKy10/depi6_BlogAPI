using Blog.Core_1st_.DTos;
using Blog.Core_1st_.Interfaces;
using Blog.Core_1st_.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Blog.APIs_1st_.Controllers
{
    // root URL => https://localhost:7226
    // Base URL => Root + Route -> https://localhost:7226/api/Categories
    // spatial URL => https://localhost:7226/api/Categories/MyPosts/3
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        // DI
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Request Method
        [HttpGet] // https://localhost:7226/api/Categories
        public async Task<IActionResult> Get()
        {
            try
            {
                var Categories = await _categoryService.GetAllAsync();
                if (Categories is null || !Categories.Any())
                    return NotFound(new {
                        Message = "No Categories found",
                        Data = new List<Category>(),
                        StatusCode = StatusCodes.Status404NotFound
                    });
                return Ok(new
                {
                    Message = "Categories retrieved successfully",
                    Data = Categories,
                    StatusCode = StatusCodes.Status200OK
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = "An Error Occures while retriving Categories!",
                    Error = ex.Message,
                    StatusCode = StatusCodes.Status400BadRequest
                });
            }
        }
        [HttpGet("{id}")] // https://localhost:7226/api/Categories/{id}
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Category = await _categoryService.GetByIdAsync(id);
                if (Category is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With Id {id} Not Found"
                    });
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Categry Retrived Successfully!",
                    Data = Category
                });

            } catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Occures while retriving Categories!",
                    Error = ex.Message,
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(CategoryDTo category)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new 
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Category Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                    });
                await _categoryService.CreateAsync(category);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Category Creared Successfully"
                });


            }catch(Exception ex)
            {
                return BadRequest(new 
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Occures while Creating Categories!",
                    Error = ex.Message,
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryDTo catgory)
        {
            try
            {
                var OldCategory = await _categoryService.GetByIdAsync(id);
                if (OldCategory is null)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Category Id Missmatch"
                    });

                var result = await _categoryService.UpdateAsync(id, catgory);
                if (result)
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Updated Successfully"
                    });
                else
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Not Updated"
                    });

            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Occures while Updating Categories!",
                    Error = ex.Message,
                });
                
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(CategoryDTo catgory)
        {
            try
            {
                var OldCategory = await _categoryService.GetByIdAsync(catgory.CatId);
                if (OldCategory is null)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Category Id Missmatch"
                    });

                var result = await _categoryService.UpdateAsync(catgory);
                if (result)
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Updated Successfully"
                    });
                else
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Not Updated"
                    });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Occures while Updating Categories!",
                    Error = ex.Message,
                });

            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _categoryService.DeleteAsync(id);
                if (result)
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Deleted Successfully"
                    });
                else
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With Id {id} Not Found"
                    });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Occures while Deleting Categories!",
                    Error = ex.Message,
                });

            }
        }
    }
}
